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
        // The licence of the music asks for this credit. All pieces are listed in THIRD-PARTY.txt.
        if (music?.Playing is { } piece) Text($"Music    {piece.Name}    ·    {piece.By}    ·    CC BY 4.0", 1024, 44, 0, Fog, 2);
        Button(new(1048, 23, 195, 43), "C    OLD CROSSING");
        Button(new(1048, 76, 195, 43), "J    FIELD GUIDE");
        var pactBtn = new Rectangle(1048, 129, 195, 53);
        Panel(pactBtn, true);
        Label("G   Patron", 1145, 144, Gold, 1);
        Text(Plan.Blessings[examples ? Array.FindIndex(Plan.Blessings, z => z.Id == Demo.God) : memory.Patron].Name, 1145, 165, 1, Paper, 1);
        Label(examples ? "Build trials    /    " + (example + 1) + " of 8" : "Forest near Skuodas    /    " + (pick + 1).ToString("00") + " of 10", 56, 184, Gold);
        string title = examples ? Demo.Name : h.Name;
        Text(title, 53, 228, Width(title, 4) > 660 ? 3 : 4, Paper);
        if (!examples)
        {
            var a = Aptitude.Of(h.Id);
            Box(1048, 201, 195, 162, Ink * .84f);
            Label("Base traits", 1065, 221, Gold);
            string[] stats = ["Walk", "Attack speed", "Area", "Pickup"];
            string[] values = [a.Walk + "%", a.Speed + "%", a.Area + "%", $"{a.Reach:0.0} tiles"];
            for (int i = 0; i < 4; i++) { Text(stats[i], 1065, 252 + i * 28, 0, Fog); Text(values[i], 1226, 252 + i * 28, 0, Paper, 2); }
            Label(h.Hp + " health     /     " + h.Armour + " armour     /     " + (h.Resist.MaxBy(x => x.Value).Key) + " " + h.Resist.Max(x => x.Value) + "%", 56, 269, Fog);
            TileIcon(h.Starter, 53, 294, 57);
            Text(skill.Name, 127, 307, 3, Paper);
            Text($"{skill.Raw} {skill.Type}   ·   {skill.Period * 100 / a.Speed:0.##} s", 128, 338, 1, Gold);
            Wrap(person.Passive, 56, 380, 548, 1, Paper, 24);
            string mastery = memory.Spec[pick] < 0 ? "No mastery" : person.Masteries[memory.Spec[pick]].Name;
            Text(mastery + "    ·    " + Plan.Blessings[memory.Patron].Name + "    ·    " + memory.Learned.Count + " steps in the grove", 56, 460, 0, Fog);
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
            Cell(hero.Id, Rest(on ? clock : 0), new(r.Center.X, r.Bottom - 11), false, on ? Color.White : new Color(205, 205, 205));
            if (on) Diamond(new(r.Center.X, r.Y), 5, Gold, 2);
        }
        if (examples) Wrap("Use left and right to change builds.", 1015, 527, 180, 1, Sand, 23);
        Button(new(51, 623, 231, 53), "T    GROVE   " + (memory.Points > memory.Learned.Count ? $"{memory.Points - memory.Learned.Count} FREE" : FormattableString.Invariant($"{memory.Amber:N0} AMBER")));
        Button(new(291, 623, 219, 53), examples ? "B    HEROES" : "B    BUILD TRIALS");
        Button(new(520, 623, 309, 53), span switch { 0 => "TAB    SPLIT OAK   ·   15 MIN", 1 => "TAB    FOUR FIGHTS   ·   16 MIN", _ => "TAB    SPLIT OAK   ·   4 MIN" });
        Button(new(850, 619, 378, 62), "ENTER     INTO THE FOREST", true);
        Text(warning != "" ? warning : "Move with WASD or arrows    ·    Space to dash    ·    P to pause    ·    F11 fullscreen    ·    M sound", 54, 700, 0, Fog);
        Text(flashes ? "F   LIGHTNING FLASH ON" : "F   LIGHTNING FLASH OFF", 1226, 700, 0, Fog, 2);
    }
    void PatronScreen()
    {
        // The painting of the patron being looked at fills the screen. Each keeps its left half dark for the text.
        var god = Plan.Blessings[vow]; var wide = vow > 0 ? Sheet("Patrons/" + god.Id) : null;
        batch.End(); batch.Begin(samplerState: SamplerState.LinearClamp);
        batch.Draw(wide ?? Picture("grove"), new Rectangle(0, 0, 1280, 720), Color.White * (wide != null ? 1 : .4f));
        batch.End(); Begin();
        for (int i = 0; i < 760; i += 4) Box(i, 0, 4, 720, Ink * (.62f * Math.Clamp((760 - i) / 260f, 0, 1)));
        for (int i = 560; i < 720; i += 4) Box(0, i, 1280, 4, Ink * (.85f * Math.Clamp((i - 560) / 60f, 0, 1)));
        Text("Choose a patron", 80, 59, 4, Paper);
        Label("One bargain for the road", 82, 109, Gold);
        Button(new(1050, 38, 190, 49), "ESC   CANCEL");
        string[] names = ["Unbound", "Thunder", "Debt", "Earth", "Death"];
        for (int i = 0; i < 5; i++)
        {
            var a = Plan.Blessings[i]; var r = VowCard(i); bool on = vow == i;
            Panel(r, on);
            Diamond(new(r.X + 39, r.Center.Y), 18, on ? Gold : Bronze, 2);
            Text((i + 1).ToString(), r.X + 39, r.Center.Y, 1, Paper, 1);
            var face = new Rectangle(r.X + 67, r.Y + 9, 64, 64);
            if (i > 0 && Sheet("Patrons/" + a.Id + "-card") is { } card) batch.Draw(card, face, Color.White);
            else for (int j = 6; j <= 22; j += 8) Diamond(new(face.Center.X, face.Center.Y), j, Bronze, 2);
            Border(new(face.X - 1, face.Y - 1, 66, 66), on ? Gold : Bronze);
            Text(a.Name, r.X + 154, r.Y + 29, 3, on ? Gold : Paper);
            Label(names[i] + (i == memory.Patron ? "   /   Current" : ""), r.X + 154, r.Y + 59, Fog);
        }
        Wrap(god.Effect, 82, 632, 760, 1, Paper, 23);
        Text("Arrows or mouse to inspect    ·    Enter to pledge    ·    1 – 5 or click to choose", 1198, 700, 0, Fog, 2);
    }
    void Disc(Vec p, int r, Color color)
    {
        for (int y = -r; y <= r; y++) { int w = (int)MathF.Sqrt(r * r - y * y); Box((int)p.X - w, (int)p.Y + y, 2 * w + 1, 1, color); }
    }
    void GroveScreen()
    {
        var web = Grove.Web; var n = Grove.Steps[step]; var list = memory.Learned; int free = memory.Points - list.Count;
        var road = Grove.Road(memory.Gate, list, step); int cost = Grove.Cost(memory.Points, list.Count + road.Count);
        batch.Draw(Picture("grove"), new Rectangle(0, 0, 1280, 720), Color.White * .24f);
        Text("The sacred grove", 42, 48, 4, Paper);
        Label("One tree for all heroes", 42, 82, Gold);
        Label(FormattableString.Invariant($"{memory.Amber:N0} amber"), 850, 52, Gold);
        Label(free > 0 ? $"{free} paid steps free" : $"{list.Count} of {web.Points} steps", 850, 78, Fog);
        Button(new(1050, 38, 190, 49), "ESC   RETURN");
        bool Own(string k) => k == memory.Gate || list.Contains(k);
        bool Ahead(string k) => Own(k) || road.Contains(k);
        foreach (var a in web.Nodes) foreach (string k in a.Links)
            {
                // Roads from the other gates are closed.
                var b = Grove.Steps[k]; if (a.Kind == "Start" && a.Id != memory.Gate) continue;
                bool own = Own(a.Id) && Own(k), ahead = !own && Ahead(a.Id) && Ahead(k);
                Line(new(a.X, a.Y), new(b.X, b.Y), own ? Green : ahead ? Gold : Bronze * .62f, own || ahead ? 3 : 2);
            }
        foreach (var region in web.Regions) Label(region.Name, region.X, region.Y, Fog, 1);
        foreach (var a in web.Nodes)
        {
            Vec at = new(a.X, a.Y); int r = StepSize(a); bool own = Own(a.Id), focus = a.Id == step;
            if (a.Kind == "Start")
            {
                Disc(at, r, Ink); if (own) Glow(at, 34, Gold * .3f);
                Diamond(at, 6, own ? Gold : Bronze, 2);
                Ring(at, r, focus ? Paper : own ? Gold : Bronze * .7f, 1, 24, width: own ? 3 : 1);
                continue;
            }
            var color = own ? Green : road.Contains(a.Id) ? Gold : a.Kind switch { "Keystone" => Warn, "Notable" => Sand, "Crossing" => Teal, _ => Fog * .8f };
            Disc(at, r, own ? new Color(45, 76, 58) : Ink);
            Ring(at, r, color, 1, a.Kind == "Small" ? 12 : 24, width: 2);
            if (a.Kind == "Keystone") { Ring(at, r - 5, color * .8f, 1, 20); Diamond(at, 5, color, 2); }
            else if (a.Needs == null && a.Kind != "Small") Diamond(at, 4, color, 2);
            if (focus) Ring(at, r + 4, Paper, 1, 28, width: 2);
        }
        Panel(new(850, 100, 378, 336));
        Label(n.Branch + "   /   " + n.Kind, 874, 131, Gold);
        Text(n.Name, 874, 168, Width(n.Name, 3) > 325 ? 2 : 3, Paper);
        Rule(875, 192, 325);
        Wrap(n.Effect, 874, 222, 330, 1, Sand, 23);
        if (n.Needs != null) Wrap("Only works with: " + Grove.Wants(n), 874, 341, 330, 0, Paper, 18);
        string hint = n.Kind == "Start" ? n.Id == memory.Gate ? "Your road begins here" : list.Count == 0 ? "Enter to begin here" : "Clear the tree to begin here" :
            list.Contains(step) ? Grove.Connected(memory.Gate, [.. list.Where(k => k != step)]) ? "Enter to give it back" : "Other steps hang on this one" :
            n.Kind == "Keystone" && Grove.Keystones(list) >= web.Keystones ? $"{web.Keystones} keystones are the limit" :
            list.Count + road.Count > web.Points ? $"{road.Count} steps away. {web.Points} are the limit" :
            cost > memory.Amber ? (road.Count == 1 ? "" : $"{road.Count} steps away. ") + FormattableString.Invariant($"Costs {cost:N0} amber") :
            cost == 0 ? road.Count == 1 ? "Enter to learn" : $"Enter to learn {road.Count} steps" :
            (road.Count == 1 ? "Enter to learn for " : $"Learn {road.Count} steps for ") + FormattableString.Invariant($"{cost:N0} amber");
        Text(hint, 874, 415, 1, Gold);
        var spec = memory.Spec[pick] < 0 ? null : People[Chosen.Id].Masteries[memory.Spec[pick]];
        var god = Plan.Blessings[memory.Patron];
        Panel(MasteryCard); Panel(PatronCard);
        Label("H    " + (spec?.Name ?? "No mastery"), 868, 469, Gold);
        Text(Chosen.Name, 868, 487, 0, Fog);
        Label("G    Patron    /    " + god.Name, 868, 573, Gold);
        Wrap(memory.Points > 0 ? spec?.Effect ?? "Cycle this hero’s three masteries. Each comes at a cost." : "Learn a first step in the grove to unlock masteries.", 868, 507, 345, 0, Paper, 18);
        Wrap(god.Effect, 868, 598, 345, 0, Paper, 18);
        Text("Arrows or mouse   Inspect    ·    Enter or click   Learn or give back    ·    X   Clear", 640, 705, 0, Fog, 1);
    }
}
