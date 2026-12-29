using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Skuodas;
using static Skuodas.Data;
namespace Velnio;

public sealed partial class CrossingGame
{
    record Faction(string Name, string Hours, string Field, int[] Order);
    record FieldBook(Faction[] Factions);
    readonly FieldBook guide = Data.Read<FieldBook>("roster");
    Run? shelfTest;
    bool journal, arsenal;
    int company, enemy, tool, seal;
    static Rectangle FactionCell(int i) => new(52 + 295 * i, 112, 280, 52);
    static Rectangle RankCell(int i) => new(60 + 80 * i, 563, 70, 83);
    static Rectangle ToolCell(int i) => new(55 + i % 6 * 86, 136 + i / 6 * 86, 77, 76);
    static Rectangle SealCell(int i) => new(648 + i % 8 * 71, 132 + i / 8 * 47, 66, 43);
    static readonly int[][] cuts = [[0, 330, 718, 1110, 1536], [0, 353, 621, 941, 1374, 1774], [0, 379, 716, 1124, 1536], [0, 768, 1536]];
    void Journal()
    {
        Text(arsenal ? "Arsenal" : "Those who walk after Skuodas", 52, 59, 4, Paper);
        Button(new(1050, 38, 190, 49), "ESC   RETURN");
        Button(new(787, 38, 234, 49), arsenal ? "TAB   ENEMIES" : "TAB   ARSENAL");
        if (arsenal) { Shelf(); return; }
        for (int j = 0; j < 4; j++) Button(FactionCell(j), guide.Factions[j].Name, company == j);
        var side = guide.Factions[company]; var rank = B.Enemies.Where(d => d.Faction == new[] { "livonian", "teutonic", "night", "plague" }[company]).ToArray();
        var e = rank[enemy]; var a = e.Attack; var role = Roles[e.Role];
        int id = side.Order[enemy]; int n = id < 4 ? 0 : id < 9 ? 1 : id < 13 ? 2 : 3;
        var art = Picture(new[] { "levies", "command", "night", "plague" }[n]);
        int col = id - new[] { 0, 4, 9, 13 }[n], x = cuts[n][col], top = id is 11 or 12 ? 594 : 0;
        var src = new Rectangle(x, top, cuts[n][col + 1] - x, art.Height - top);
        float zoom = Math.Min(365f / src.Width, 450f / src.Height);
        Glow(new(1000, 407), 285, Bronze * .34f);
        batch.End(); batch.Begin(samplerState: SamplerState.LinearClamp);
        batch.Draw(art, new Vector2(1002, 635), src, Color.White, 0, new Vector2(src.Width / 2, src.Height), zoom, SpriteEffects.None, 0);
        batch.End(); Begin();
        Label(side.Hours + "    /    " + e.Amber + " acorn XP", 60, 202, Gold);
        Text(e.Name, 57, 250, 4, Paper);
        // Spirits grow stronger with the minutes. The page shows them as they are when the run begins.
        bool heavy = e.Faction == "night"; int hp = heavy ? Round(e.Hp * T.Night.Hp) : e.Hp, raw = heavy ? Round(a.Raw * T.Night.Hit) : a.Raw;
        Text($"{hp} HP    ·    {e.Armour} armour    ·    {a.Name}    {raw} {a.Type}    ·    {a.Period:0.##} s", 61, 297, 1, Paper);
        Text(string.Join("     ", e.Resist.Select(q => q.Key + " " + q.Value + "%")), 61, 330, 1, Fog);
        Rule(61, 359, 656);
        Label($"Warning    /    {a.Tell:0.##} s", 61, 385, Gold);
        Wrap(e.Role switch
        {
            "bow" => company == 0 ? "Two bolts fan out along the pale lanes. Stay in the gap or cross both lines early." : "The chalk mantles fire a single fast bolt. Cut across the lane after the aim settles.",
            "shield" => "The bright edge of his shield stops arrows and thrusts, and most of any blow from the front. He turns slowly. A Teutonic shield shoves farther.",
            "banner" => "Everyone within seven tiles of his cloth runs faster and is harder to stagger. He keeps behind them.",
            "levy" => "Each footman heads for his own side of you, until the circle is closed.",
            "marshal" => "An iron mace points down a single lane. Under a large gold mark he carries a choice of weapons, and each time he returns he is stronger.",
            _ => role.Cue
        }, 61, 420, 667, 1, Paper, 24);
        Label("Counterplay", 61, 480, Green);
        Wrap(role.Answer, 61, 514, 685, 1, Paper, 23);
        for (int j = 0; j < rank.Length; j++)
        {
            var r = RankCell(j); Panel(r, j == enemy);
            // The middle of his first pose, at its real size. The tops of the tallest are cut off.
            if (Sheet("Figures/" + rank[j].Id) is { } figure) batch.Draw(figure, new Rectangle(r.X + 2, r.Y + 2, r.Width - 4, r.Height - 5), new Rectangle(FootX - 31, 99 - r.Height + 5, r.Width - 4, r.Height - 5), Color.White);
        }
        Text("Up / down    Faction     ·     Left / right    Enemy     ·     Tab    Weapons and supports", 61, 689, 0, Sand);
        var hero = Displayed; var starter = Arts[hero.Starter];
        int dealt = Packet(starter.Raw, starter.Type, e), taken = Packet(a.Raw, a.Type, hero, power: e.Role == "levy" ? .76 : 1);
        Text($"{starter.Name}    {dealt} dealt    ·    {taken} taken", 1013, 665, 1, Paper, 1);
        Text("One hit from the flank    /    Neutral sky", 1013, 691, 0, Fog, 1);
    }
    static string Describe(Art skill) => skill.Id switch
    {
        "song" => FormattableString.Invariant($"A {skill.Reach} tile front. From your second level, answer after 1 s at {T.Waves.Answer * 100:0}% power. Each front weakens past {T.Waves.FullTargets} victims. Crossing voices stagger."),
        "drum" => FormattableString.Invariant($"Two fronts 1 s apart. Each adds {skill.Stagger} stagger. The answer deals {T.Waves.Answer * 100:0}% damage. A crowd weakens both the damage and the stagger past {T.Waves.FullTargets} victims."),
        _ => skill.Effect
    };
    void Shelf()
    {
        for (int i = 0; i < B.Skills.Length; i++)
        {
            var r = ToolCell(i); Panel(r, i == tool); TileIcon(B.Skills[i].Id, r.X + 10, r.Y + 10, 55);
        }
        for (int i = 0; i < B.Supports.Length; i++)
        {
            var r = SealCell(i); Panel(r, i == seal); TileIcon(B.Supports[i].Id, r.X + 14, r.Y + 3, 37);
        }
        var a = B.Skills[tool]; var l = B.Supports[seal];
        Text(a.Name, 55, 359, 4, Paper);
        Label($"{a.Raw} {a.Type}    ·    {a.Period:0.##} s    ·    {a.Stagger} stagger", 57, 407, Gold);
        Wrap(Describe(a), 57, 456, 499, 2, Sand, 28);
        if (a.Peak != null) Wrap($"Level {B.Weapons.Top}: {a.Peak.Text}", 57, 622, 499, 1, Gold, 24);
        Text(l.Name, 650, 455, 3, Paper); Label(l.Family, 1202, 455, Gold, 2);
        Wrap(l.Effect, 650, 498, 541, 1, Paper, 24); Wrap(l.Cost, 650, 580, 545, 1, Gold, 24);
        if (l.Top > 1) Wrap($"Level {l.Top}: {l.Grows(1, l.Top)}", 650, 630, 545, 0, Sand, 17);
        var test = shelfTest ??= new Run(1); test.Slots.Clear(); test.Slots.Add(new(a.Id));
        bool suits = l.Suits(Forms[a.Id].Tags), alone = test.Fits(0, l.Id);
        Text(alone ? "Fits this weapon" : suits ? "Fits, with help from another support or weapon" : "Not for this weapon", 650, 655, 1, alone ? Green : suits ? Gold : Warn);
        Text("Left / right    Skill     ·     Up / down    Support     ·     Tab    Enemies", 55, 688, 0, Fog);
    }
}

