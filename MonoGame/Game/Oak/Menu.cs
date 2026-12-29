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
        if (!Framed(hot ? "button-chosen" : "button", r, 16))
        {
            Box(r.X, r.Y, r.Width, r.Height, hot ? (over ? Paper : Gold) : over ? new Color(41, 52, 47) : Bark);
            Border(r, hot || over ? Gold : Bronze);
        }
        else if (over) Border(r, hot ? Paper : Gold);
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
        for (int i = 400; i < 585; i += 3) Box(0, i, 1280, 3, Ink * ((i - 400) / 185f));
        Box(0, 585, 1280, 135, Ink);
        for (int j = 0; j < 68; j++) { Vec p = new((j * 471 + 100000 - clock % 60000) % 1280, (j * 153 + clock * 4) % 490); Line(p, p + new Vec(-4, 12), Sand * .1f); }
        int free = Points - memory.Learned.Count;
        Button(TitleButton, "ESC    MAIN MENU");
        Button(GroveButton, free > 0 ? $"T    GROVE   {free} FREE" : "T    SACRED GROVE");
        Button(SmithyButton, "E    SKILL SMITHY");
        Button(TrialsButton, examples ? "B    ALL HEROES" : "B    BUILD TRIALS");
        Label(examples ? $"Build trials   /   {example + 1} of {Plan.Builds.Length}" : $"Choose a hero   /   {pick + 1:00} of {B.Heroes.Length}", 56, 42, Gold);
        string name = examples ? Demo.Name : h.Name;
        Text(name, 53, 94, Width(name, 5) <= 640 ? 5 : Width(name, 4) <= 660 ? 4 : 3, Paper);
        Rule(56, 136, 491);
        if (!examples)
        {
            var a = Aptitude.Of(h.Id); var strong = h.Resist.MaxBy(x => x.Value);
            Label($"{h.Hp} health     /     {h.Armour} armour     /     {strong.Key} {strong.Value}%", 56, 162, Fog);
            TileIcon(h.Starter, 53, 180, 64);
            Text(skill.Name, 130, 202, 3, Paper);
            Text($"{skill.Raw} {skill.Type}   ·   {skill.Period * 100 / a.Speed:0.##} s", 131, 229, 1, Gold);
            Wrap(person.Passive, 56, 270, 560, 1, Paper, 24);
            string[] stats = ["Walk", "Attack speed", "Area", "Pickup"];
            string[] values = [a.Walk + "%", a.Speed + "%", a.Area + "%", $"{a.Reach:0.0} tiles"];
            for (int i = 0; i < 4; i++) { Text(values[i], 56 + i * 142, 350, 2, Paper); Text(stats[i], 56 + i * 142, 371, 0, Fog); }
            // What the hero takes along: a patron for everybody, and a mastery of his own.
            var god = Plan.Blessings[memory.Patron]; var face = new Rectangle(PactCard.X + 13, PactCard.Y + 13, 64, 64);
            Panel(PactCard); if (PactCard.Contains(pointerX, pointerY)) Border(PactCard, Sand);
            if (memory.Patron > 0 && Sheet("Patrons/" + god.Id + "-card") is { } card) batch.Draw(card, face, Color.White);
            else for (int j = 6; j <= 22; j += 8) Diamond(new(face.Center.X, face.Center.Y), j, Bronze, 2);
            Label("G   Patron", PactCard.X + 94, PactCard.Y + 32, Gold); Text(god.Name, PactCard.X + 94, PactCard.Y + 59, 2, Paper);
            int own = memory.Spec[pick]; var mastery = own < 0 ? null : person.Masteries[own];
            Panel(MasteryPick); if (Points > 0 && MasteryPick.Contains(pointerX, pointerY)) Border(MasteryPick, Sand);
            Label("H   Mastery" + (own < 0 ? "" : $"   /   {own + 1} of {person.Masteries.Length}"), MasteryPick.X + 16, MasteryPick.Y + 18, Gold);
            Text(mastery?.Name ?? "No mastery", MasteryPick.X + 16, MasteryPick.Y + 42, 2, Points > 0 ? Paper : Fog);
            Wrap(mastery?.Effect ?? (Points > 0 ? $"Press H to look through the {person.Masteries.Length}. Each comes at a cost." : "Earn a first point for the grove to open the masteries."), MasteryPick.X + 16, MasteryPick.Y + 63, 410, 0, Sand, 15);
        }
        else
        {
            Text(h.Name + "    /    " + person.Masteries[Demo.Choice].Name, 56, 172, 2, Gold);
            Wrap(Demo.Demo, 56, 214, 600, 1, Paper, 24);
            Wrap(Demo.Risk, 56, 366, 600, 0, Warn, 20);
            Label("Patron   /   " + Plan.Blessings[Array.FindIndex(Plan.Blessings, z => z.Id == Demo.God)].Name + "    ·    Nothing is kept", 56, 462, Fog);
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
        if (examples) Wrap("Left and right change the build.", 1015, 527, 180, 1, Sand, 23);
        Label("Tab   Length of the run", 56, 624, Fog);
        for (int j = 0; j < 3; j++)
        {
            var r = SpanCard(j); bool on = j == span; Panel(r, on);
            if (!on && r.Contains(pointerX, pointerY)) Border(r, Sand);
            Text(Spans[j].Name, r.X + 16, r.Center.Y, 1, on ? Gold : Paper); Text(Spans[j].Length, r.Right - 14, r.Center.Y, 0, Fog, 2);
        }
        Button(StartButton, "ENTER     INTO THE FOREST", true);
        Text(warning != "" ? warning : "Move with WASD or arrows    ·    Space to dash    ·    P to pause    ·    J   Field guide    ·    M   Sound    ·    F11   Fullscreen", 54, 705, 0, warning != "" ? Warn : Fog);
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
    // The symbols of the grove and the smithy lie side by side in two sheets, 24 pixels for the map and the rows, 64 for the panel. Written by Tools/symbols.py.
    record SymbolBook(string[] Ids);
    string[] symbols = [];
    // False if there is no such picture. Then the plain shapes stand in for it.
    bool Symbol(string id, int x, int y, Color tint, bool large = false)
    {
        int at = Array.IndexOf(symbols, id), size = large ? 64 : 24;
        if (at < 0 || Sheet(large ? "Symbols/large" : "Symbols/small") is not { } sheet) return false;
        batch.Draw(sheet, new Rectangle(x - size / 2, y - size / 2, size, size), new Rectangle(at * size, 0, size, size), tint); return true;
    }
    void SmithyScreen()
    {
        var lines = Smithy.Book.Lines; int top = Smithy.Top; string amber = FormattableString.Invariant($"{memory.Amber:N0} amber");
        batch.Draw(Picture("grove"), new Rectangle(0, 0, 1280, 720), Color.White * .24f);
        Text("The skill smithy", 42, 48, 4, Paper);
        Label("Training for all heroes", 42, 82, Gold);
        Button(PageButton, "Q    SACRED GROVE"); Button(new(1050, 38, 190, 49), "ESC   RETURN");
        Purse(1, new(800, 77)); Text(amber, 828, 69, 2, Gold);
        for (int i = 0; i < lines.Length; i++)
        {
            var l = lines[i]; var r = CraftRow(i); int level = Smithy.Level(memory.Smithy, l.Id), price = Smithy.Price(memory.Smithy, l.Id); bool on = i == craft;
            Panel(r, on);
            if (!on && r.Contains(pointerX, pointerY)) Border(r, Sand);
            Text((i + 1).ToString(), r.X + 20, r.Center.Y + 5, 0, on ? Gold : Fog);
            Symbol("smithy." + l.Id, r.X + 50, r.Center.Y, on ? Gold : Sand);
            Text(l.Name, r.X + 72, r.Center.Y + 6, 2, Paper);
            for (int j = 0; j < top; j++)
            {
                Vec at = new(r.X + 230 + j * 27, r.Center.Y); bool own = j < level;
                Diamond(at, 9, own ? Green : j == level && on ? Gold : Bronze, 2); if (own) Diamond(at, 4, Green, 4);
            }
            Text(level == 0 ? "No training yet" : l.Says(level), r.X + 366, r.Center.Y + 5, 0, level == 0 ? Fog : Green);
            if (price == 0) Text("Complete", r.Right - 24, r.Center.Y + 5, 0, Fog, 2);
            else { Purse(1, new(r.Right - 96, r.Center.Y + 12)); Text(FormattableString.Invariant($"{price:N0}"), r.Right - 24, r.Center.Y + 6, 1, price <= memory.Amber ? Gold : Fog, 2); }
        }
        var line = lines[craft]; int have = Smithy.Level(memory.Smithy, line.Id), cost = Smithy.Price(memory.Smithy, line.Id), left = memory.Amber - cost;
        Panel(new(850, 112, 378, 552));
        Label($"Level {have} of {top}", 874, 146, Gold);
        Text(line.Name, 874, 181, 3, Paper); Symbol("smithy." + line.Id, 1172, 159, Gold, true);
        Rule(875, 203, 325);
        Label("Now", 874, 240, Fog);
        Wrap(have == 0 ? "No training yet" : line.Says(have), 874, 265, 330, 1, Sand, 22);
        if (cost > 0)
        {
            Label("With the next level", 874, 322, Fog);
            Wrap(line.Says(have + 1), 874, 347, 330, 1, Green, 22);
            Label("Price", 874, 404, Fog);
            Text(FormattableString.Invariant($"{cost:N0} amber"), 874, 429, 1, Gold);
            Text(left >= 0 ? FormattableString.Invariant($"You keep {left:N0}.") : FormattableString.Invariant($"You need {-left:N0} more."), 874, 454, 0, left >= 0 ? Fog : Warn);
        }
        else Text("This line is complete.", 874, 322, 1, Green);
        Wrap("Training is for good and cannot be given back. It does not count in the build trials.", 874, 505, 330, 0, Fog, 18);
        if (cost > 0) Button(BuyButton, left >= 0 ? "ENTER    TRAIN" : "NOT ENOUGH AMBER", left >= 0);
        Text("Arrows, 1 – 8 or click   Choose    ·    Enter   Train    ·    Amber left after a run comes home", 640, 708, 0, Fog, 1);
    }
    void GroveScreen()
    {
        var web = Grove.Web; var n = Grove.Steps[step]; var list = memory.Learned; int points = Points, free = points - list.Count; var merit = Merit;
        var road = Grove.Road(memory.Gate, list, step); string against = Grove.Against(memory.Gate, list, step, merit);
        batch.Draw(Picture("grove"), new Rectangle(0, 0, 1280, 720), Color.White * .24f);
        Text("The sacred grove", 42, 48, 4, Paper);
        Label("One tree for all heroes", 42, 82, Gold);
        // The lasting experience on its way to the next point.
        Label(free > 0 ? $"{free} free    /    {list.Count} learned" : $"{list.Count} of {web.Points} steps", 790, 46, free > 0 ? Green : Gold);
        if (points < web.Points)
        {
            int have = memory.Xp - Grove.Total(points), need = Grove.Price(points + 1);
            Box(790, 57, 236, 5, Bronze * .5f); Box(790, 57, (int)(236L * have / need), 5, Green);
            Text(FormattableString.Invariant($"{have:N0} / {need:N0} to the next point"), 790, 80, 0, Fog);
        }
        else Text("Every point is earned", 790, 80, 0, Fog);
        Button(PageButton, "E    SKILL SMITHY"); Button(new(1050, 38, 190, 49), "ESC   RETURN");
        Color Tint(string branch) { var c = web.Regions.First(r => branch.StartsWith(r.Name)).Tint; return new Color(c[0], c[1], c[2]); }
        bool Own(string k) => k == memory.Gate || list.Contains(k);
        bool Ahead(string k) => Own(k) || road.Contains(k);
        foreach (var a in web.Nodes) foreach (string k in a.Links)
            {
                // Roads from the other gates are closed.
                var b = Grove.Steps[k]; if (a.Kind == "Gate" && a.Id != memory.Gate) continue;
                bool own = Own(a.Id) && Own(k), ahead = !own && Ahead(a.Id) && Ahead(k);
                Line(new(a.X, a.Y), new(b.X, b.Y), own ? Green : ahead ? Gold : Bronze * .62f, own || ahead ? 3 : 2);
            }
        foreach (var region in web.Regions) Label(region.Name, region.X, region.Y, Tint(region.Name), 1);
        foreach (var a in web.Nodes)
        {
            Vec at = new(a.X, a.Y); int r = StepSize(a); bool own = Own(a.Id), focus = a.Id == step, open = Grove.Open(a, merit), closed = a.Rival != null && list.Contains(a.Rival);
            if (a.Kind == "Gate")
            {
                Disc(at, r, Ink); if (own) Glow(at, 34, Gold * .3f);
                Diamond(at, 6, own ? Gold : Bronze, 2);
                Ring(at, r, focus ? Paper : own ? Gold : Bronze * .7f, 1, 24, width: own ? 3 : 1);
                continue;
            }
            var color = own ? Green : road.Contains(a.Id) ? Gold : Tint(a.Branch) * (closed ? .35f : a.Kind is "Small" or "Road" ? .7f : 1);
            // A learned symbol is dark on green, all others have the colour of their region.
            bool drawn = symbols.Contains(a.Id);
            Disc(at, r, own ? drawn ? Green : new Color(45, 76, 58) : open ? Ink : new Color(58, 28, 24));
            if (drawn) { Ring(at, r, color, 1, 28, width: a.Kind == "Keystone" ? 3 : 1); Symbol(a.Id, a.X, a.Y, own ? Ink : color); }
            else if (a.Kind is "Dash" or "Crossing") Diamond(at, r + 2, color, 2);
            else Ring(at, r, color, 1, a.Kind is "Small" or "Road" ? 12 : 24, width: 2);
            if (a.Kind == "Road" && own) Diamond(at, 2, color, 2);
            if (!drawn && a.Kind == "Named") Diamond(at, 3, color, 2);
            if (!drawn && a.Kind == "Keystone" && open) { Ring(at, r - 4, color * .8f, 1, 20); Diamond(at, 4, color, 2); }
            if (!open && drawn && Sheet("Symbols/lock") is { } bolt) { Disc(at + new Vec(13, 11), 9, Ink); batch.Draw(bolt, new Rectangle(a.X + 1, a.Y - 1, 24, 24), Warn); }
            else if (!open) { Box(a.X - 4, a.Y - 1, 9, 7, Warn); Ring(new(a.X, a.Y - 2), 4, Warn, 1, 12, width: 1); }
            if (focus) Ring(at, r + 4, Paper, 1, 28, width: 2);
        }
        Panel(new(850, 100, 378, 336));
        string kind = n.Kind switch { "Road" => "Road step", "Dash" => "Dash step", "Small" => "Small step", "Named" => "Named step", _ => n.Kind };
        // A step with a symbol shows it large, and its words move aside.
        bool pictured = Symbol(n.Id, 901, 146, Own(n.Id) ? Green : Gold, true); int left = pictured ? 946 : 874, wide = pictured ? 268 : 325;
        Label(n.Branch + (n.Wheel == "" ? "" : "   /   " + n.Wheel) + (pictured && n.Kind == "Named" ? "" : "   /   " + kind), left, 131, Gold);
        Text(n.Name, left, 164, Width(n.Name, 3) <= wide ? 3 : Width(n.Name, 2) <= wide ? 2 : 1, Paper);
        Rule(875, 184, 325);
        int y = Wrap(n.Effect, 874, 212, 330, 1, Sand, 22);
        if (n.Cost != "") y = Wrap("Price: " + n.Cost, 874, y, 330, 1, Warn, 22);
        if (n.Kind == "Road")
        {
            string[] gives = ["Damage", "Speed", "Area"]; string chosen = memory.Roads.GetValueOrDefault(step, memory.Road);
            for (int j = 0; j < gives.Length; j++) { var card = RoadCard(j); bool on = Grove.Choices[j] == chosen; Panel(card, on); Text($"{j + 1}   {Upper(gives[j])}", card.Center.X, card.Center.Y + 3, 0, on ? Gold : Sand, 1); }
            Text($"+{web.Road}%. You can change it at any time.", 874, 330, 0, Fog);
        }
        if (n.Needs != null) y = Wrap("Only works with: " + Grove.Wants(n), 874, y + 4, 330, 0, Paper, 17);
        if (n.Rival != null) y = Wrap("One or the other: " + Grove.Steps[n.Rival].Name, 874, y + 2, 330, 0, Paper, 17);
        if (!Grove.Open(n, merit)) Wrap("Opens for good: " + n.Deed!.Text, 874, y + 2, 330, 0, Warn, 17);
        if (n.Soon) Text("Not in the game yet. It does nothing for now.", 874, 394, 0, Warn);
        string hint = n.Kind == "Gate" ? step == memory.Gate ? "Your road begins here" : list.Count == 0 ? "Enter to begin here" : "Clear the tree to begin here" :
            list.Contains(step) ? Grove.Connected(memory.Gate, [.. list.Where(k => k != step)]) ? "Enter to give it back" : "Other steps hang on this one" :
            against != "" ? against : road.Count == 1 ? "Enter to learn" : $"Enter to learn {road.Count} steps";
        Text(hint, 874, 418, 1, Gold);
        var spec = memory.Spec[pick] < 0 ? null : People[Chosen.Id].Masteries[memory.Spec[pick]];
        var god = Plan.Blessings[memory.Patron];
        Panel(MasteryCard); Panel(PatronCard);
        Label("H    " + (spec?.Name ?? "No mastery"), 868, 469, Gold);
        Text(Chosen.Name, 868, 487, 0, Fog);
        Label("G    Patron    /    " + god.Name, 868, 573, Gold);
        Wrap(points > 0 ? spec?.Effect ?? "Cycle this hero’s three masteries. Each comes at a cost." : "Earn a first point for the grove to unlock masteries.", 868, 507, 345, 0, Paper, 18);
        Wrap(god.Effect, 868, 594, 345, 0, Paper, 17);
        Text("Arrows or mouse   Inspect    ·    Enter or click   Learn or give back    ·    X   Clear    ·    E   Skill smithy", 640, 708, 0, Fog, 1);
    }
}
