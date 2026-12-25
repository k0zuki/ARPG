using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Skuodas;
using static Skuodas.Data;
using Vec = System.Numerics.Vector2;

namespace Velnio;

public sealed partial class CrossingGame
{
    static readonly Color Bark = new(17, 26, 26), Fog = new(160, 177, 170);
    static string Upper(string s) => s.ToUpperInvariant();
    void Rule(int x, int y, int w) { Box(x, y, w, 1, Bronze * .8f); Diamond(new(x + w / 2, y), 4, Gold); }
    void Label(string str, int x, int y, Color c, int align = 0) => Text(Upper(str), x, y, 0, c, align, 1);
    void Button(Rectangle r, string caption, bool hot = false)
    {
        bool over = r.Contains(pointerX, pointerY);
        Box(r.X, r.Y, r.Width, r.Height, hot ? (over ? Paper : Gold) : over ? new Color(41, 52, 47) : Bark);
        Border(r, hot || over ? Gold : Bronze);
        Text(caption, r.Center.X, r.Center.Y, hot ? 2 : 0, hot ? Ink : Paper, 1, 1);
    }
    void HeroMenu()
    {
        if (journal) { Journal(); return; }
        var h = Displayed; var person = People[h.Id]; var skill = Arts[h.Starter];
        var art = Picture(portraitFiles[Array.IndexOf(B.Heroes, h)]);
        batch.End(); batch.Begin(samplerState: SamplerState.LinearClamp);
        batch.Draw(art, new Rectangle(0, 0, 1280, 720), Color.White);
        batch.End(); Begin();
        for (int i = 0; i < 960; i += 4) Box(i, 0, 4, 720, Ink * (.95f * Math.Clamp((930 - i) / 445f, 0, 1)));
        for (int i = 325; i < 585; i += 3) Box(0, i, 1280, 3, Ink * ((i - 325) / 260f));
        Box(0, 585, 1280, 135, Ink);
        for (int j = 0; j < 68; j++) { Vec p = new((j * 471 + 100000 - clock % 60000) % 1280, (j * 153 + clock * 4) % 490); Line(p, p + new Vec(-4, 12), Sand * .1f); }
        Label("Žemaitija   /   1259", 55, 38, Gold);
        Text("VELNIO NEŠTI", 51, 100, 5, Paper, 0, 3);
        Rule(56, 154, 491);
        Button(new(1048, 23, 195, 43), "C    OLD CROSSING");
        Button(new(1048, 76, 195, 43), "J    FIELD GUIDE");
        Label(examples ? "Build trials    /    " + (example + 1) + " of 8" : "Forest near Skuodas    /    " + (pick + 1).ToString("00") + " of 10", 56, 184, Gold);
        string title = examples ? Demo.Name : h.Name;
        Text(title, 53, 228, Width(title, 4) > 660 ? 3 : 4, Paper);
        if (!examples)
        {
            Label(h.Hp + " health     /     " + h.Armour + " armour     /     " + (h.Resist.MaxBy(x => x.Value).Key) + " " + h.Resist.Max(x => x.Value) + "%", 56, 269, Fog);
            TileIcon(h.Starter, 53, 294, 57);
            Text(skill.Name, 127, 307, 3, Paper);
            Text($"{skill.Raw} {skill.Type}   ·   {skill.Period:0.##} s", 128, 338, 1, Gold);
            Wrap(person.Passive, 56, 380, 548, 1, Paper, 24);
            string mastery = memory.Spec[pick] < 0 ? "No mastery" : person.Masteries[memory.Spec[pick]].Name;
            Text(mastery + "    ·    " + Plan.Blessings[memory.Patron].Name + "    ·    " + memory.Nodes.Count + " talents", 56, 460, 0, Fog);
        }
        else
        {
            Text(h.Name + "    /    " + person.Masteries[Demo.Choice].Name, 56, 273, 2, Gold);
            Wrap(Demo.Demo, 56, 309, 630, 1, Paper, 22);
            Wrap(Demo.Risk, 56, 411, 610, 0, Warn, 20);
            Label("Prebuilt    ·    No grove rewards", 56, 466, Fog);
        }
        for (int j = 0; j < (examples ? 8 : 10); j++)
        {
            var r = HeroCard(j); bool on = j == (examples ? example : pick);
            var hero = examples ? B.Heroes.Single(z => z.Id == Plan.Builds[j].Hero) : B.Heroes[j];
            Box(r.Left, r.Y, r.Width, r.Height, on ? new Color(53, 50, 37) : Bark * .92f);
            Border(r, on ? Gold : r.Contains(pointerX, pointerY) ? Sand : Bronze * .67f, on ? 2 : 1);
            Text(((j + 1) % 10).ToString(), r.X + 9, r.Y + 14, 0, on ? Gold : Fog);
            if (on) Glow(new(r.Center.X, r.Center.Y), 48, Gold * .17f);
            int offset = hero.Starter switch { "fork" or "spear" or "sweep" or "hammer" => 15, "song" => 0, _ => 6 };
            Character(hero, new(r.Center.X - offset, r.Bottom - 11), 0, false, 2.02f, on ? Color.White : Color.White * .8f, hero.Starter, on ? clock : 0, false);
            if (on) Diamond(new(r.Center.X, r.Y), 5, Gold, 2);
        }
        if (examples) Wrap("Use left and right to change builds.", 1015, 527, 180, 1, Sand, 23);
        Button(new(51, 623, 231, 53), $"T    GROVE   {memory.Points - memory.Nodes.Count} / 12");
        Button(new(291, 623, 219, 53), examples ? "B    HEROES" : "B    BUILD TRIALS");
        Button(new(520, 623, 309, 53), fullRoad ? "TAB    FOUR FIGHTS   ·   16 MIN" : "TAB    SPLIT OAK   ·   4 MIN");
        Button(new(850, 619, 378, 62), "ENTER     INTO THE FOREST", true);
        Text(warning != "" ? warning : "Move with WASD or arrows    ·    Space to dash    ·    P to pause    ·    F11 fullscreen    ·    M sound", 54, 700, 0, Fog);
        Text(flashes ? "F   LIGHTNING FLASH ON" : "F   LIGHTNING FLASH OFF", 1226, 700, 0, Fog, 2);
    }
    void GroveScreen()
    {
        var hero = People[Chosen.Id]; var list = memory.Nodes;
        batch.Draw(Picture("grove"), new Rectangle(0, 0, 1280, 720), Color.White * .29f);
        Text("The sacred grove", 61, 53, 4, Paper); Label($"{memory.Points - list.Count} unspent    /    {memory.Points} earned    /    12 max", 524, 57, Gold);
        Button(new(1050, 38, 190, 49), "ESC   RETURN");
        for (int j = 0; j < 6; j++) Button(BranchRect(j), Upper(Plan.Branches[j]), j == branch);
        for (int j = 1; j < 10; j++)
        {
            var r = TalentRect(j); var a = TalentRect(j == 9 || j == 5 ? 0 : j - 1);
            Line(new(a.Center.X, a.Center.Y), new(r.Center.X, r.Center.Y), Bronze, 2);
        }
        for (int j = 0; j < 10; j++)
        {
            var r = TalentRect(j); var q = Plan.Nodes[branch * 10 + j]; bool owned = list.Contains(q.Id);
            Box(r.X, r.Y, r.Width, r.Height, owned ? new Color(62, 77, 56) : Bark);
            Border(r, j == node ? Gold : owned ? Green : Bronze, j == node ? 2 : 1);
            if (Width(q.Name, 0) > 147) Wrap(q.Name, r.Center.X, r.Center.Y - 9, 143, 0, owned ? Green : Paper, 18, 1);
            else Text(q.Name, r.Center.X, r.Center.Y, 0, owned ? Green : Paper, 1);
            if (owned || q.Kind == "Keystone") Diamond(new(r.Center.X, r.Y), 6, owned ? Green : Gold, 2);
        }
        var n = Plan.Nodes[branch * 10 + node];
        Label(n.Kind, 975, 218, Gold);
        Text(n.Name, 975, 255, Width(n.Name, 3) > 270 ? 2 : 3, Paper);
        Wrap(n.Effect, 975, 297, 246, 1, Sand, 23);
        string hint = list.Contains(n.Id) ? list.Any(k => Talents[k].Parents.Contains(n.Id)) ? "Refund children first" : "Enter to refund" :
            !n.Parents.All(list.Contains) ? "Needs " + string.Join(" + ", n.Parents.Where(a => !list.Contains(a)).Select(k => Talents[k].Name)) :
            list.Count >= memory.Points ? "Earn another point" : n.Kind == "Keystone" && list.Count(k => Talents[k].Kind == "Keystone") >= 2 ? "Two keystones equipped" : "Enter to learn";
        Wrap(hint, 975, 455, 250, 0, Gold, 21);
        var spec = memory.Spec[pick] < 0 ? null : hero.Masteries[memory.Spec[pick]];
        var god = Plan.Blessings[memory.Patron];
        Panel(new(62, 526, 560, 137)); Panel(new(647, 526, 560, 137));
        Label("H    " + (spec?.Name ?? "No mastery") + "    /    " + Chosen.Name, 80, 551, Gold);
        Label("G    " + god.Name, 667, 551, Gold);
        Wrap(memory.Points > 0 ? spec?.Effect ?? "Cycle this hero’s three masteries. Each comes at a cost." : "Reach level 3 in a regular run to unlock masteries.", 80, 588, 519, 1, Paper, 22);
        Wrap(memory.Points > 0 ? god.Effect : "Earn your first grove point to choose a patron.", 667, 588, 512, 1, Paper, 22);
        Text("Up / down   branch     ·     Left / right   talent     ·     Enter   learn or refund     ·     X   clear tree     ·     Gain a point at levels 3, 7, 11 and every fourth level.", 640, 695, 0, Fog, 1);
    }
}
