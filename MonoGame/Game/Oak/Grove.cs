using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Skuodas;
using static Skuodas.Data;
using Vec = System.Numerics.Vector2;

namespace Velnio;

// The page of the sacred grove. The rules are in Core/Oak/Grove.cs, the pictures are drawn by Tools/grove.py after ChatGPT's drawings of it.
public sealed partial class CrossingGame
{
    // One road: the steps it joins, its place on the screen, and its piece of the picture.
    record WebRoad(string A, string B, int[] At, int[] From);
    record WebWheel(string Id, int X, int Y);
    // Kinds are the columns of the medallions. Deep is the height of one state of the roads.
    record GroveBook(string[] Kinds, int Deep, WebWheel[] Wheels, WebRoad[] Roads);
    GroveBook? groveBook;
    static readonly Rectangle ToSmithy = new(850, 16, 184, 40), LeaveGrove = new(1044, 16, 184, 40);
    // The radius of a step for the mouse, the same as in Tools/grove.py.
    static int StepSize(Step n) => n.Kind switch { "Small" => 7, "Road" => 8, "Dash" or "Named" => 15, "Crossing" => 19, _ => 17 };
    // What the pointer rests on, for how long, and what stays shown when it goes over to the panel. Steps and lines that it only crosses on the way there do not count.
    string resting = "", kept = ""; int rested, seen = -1000, opened;
    const int Lingers = 15, Settles = 20;
    void Linger(string id, bool click) { if (id != resting) { resting = id; rested = 0; } if (click || ++rested >= Lingers) kept = id; }
    bool Moved() { bool moved = pointerX != hoverX || pointerY != hoverY; hoverX = pointerX; hoverY = pointerY; return moved; }
    // For a moment after the grove or the smithy opens, a click changes nothing. It may be the second half of a double click on the page before.
    bool Settled() { if (clock - seen > 1) opened = clock; seen = clock; return clock - opened >= Settles; }
    // A panel with a second line inside and cut corners.
    void Carved(Rectangle r)
    {
        // A drawn frame has its own second line.
        if (Framed("panel", r, 24)) return;
        Panel(r); Border(new(r.X + 5, r.Y + 5, r.Width - 10, r.Height - 10), new Color(90, 75, 53));
        foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 })
            {
                Vec at = new(a > 0 ? r.Right - 6 : r.X + 5, b > 0 ? r.Bottom - 6 : r.Y + 5);
                Line(at - new Vec(a * 17, 0), at - new Vec(0, b * 17), Bronze); Diamond(at, 4, Gold); Box((int)at.X - 1, (int)at.Y - 1, 3, 3, Gold);
            }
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
    void GroveScreen()
    {
        var web = Grove.Web; var n = Grove.Steps[step]; var list = memory.Learned; int points = Points, free = points - list.Count; var merit = Merit;
        var road = Grove.Road(memory.Gate, list, step); string against = Grove.Against(memory.Gate, list, step, merit);
        Art(Picture("grove"), new Rectangle(0, 0, 1280, 720), Color.White * .24f);
        Text("The sacred grove", 36, 34, 3, Paper);
        // The lasting experience on its way to the next point.
        Label(free > 0 ? $"{free} free    /    {list.Count} learned" : $"{list.Count} of {web.Points} steps", 850, 72, free > 0 ? Green : Gold);
        if (points < web.Points)
        {
            int have = memory.Xp - Grove.Total(points), need = Grove.Price(points + 1), gone = (int)(378L * have / need);
            Text(FormattableString.Invariant($"{have:N0} / {need:N0} XP"), 1228, 72, 0, Fog, 2);
            Box(850, 82, 378, 5, Bronze * .5f); Box(850, 82, gone, 5, Green); Diamond(new(850 + gone, 84), 3, Green, 2);
        }
        else Text("Every point is earned", 1228, 72, 0, Fog, 2);
        Button(ToSmithy, "E    SKILL SMITHY"); Button(LeaveGrove, "ESC   RETURN");
        Color Tint(string branch) { var c = web.Regions.First(r => branch.StartsWith(r.Name)).Tint; return new Color(c[0], c[1], c[2]); }
        bool Own(string k) => k == memory.Gate || list.Contains(k);
        bool Ahead(string k) => Own(k) || road.Contains(k);
        if (groveBook is { } book && Sheet("Grove/map") is { } ground && Sheet("Grove/roads") is { } ways && Sheet("Grove/medals") is { } medals && Sheet("Grove/emblems") is { } emblems)
        {
            Art(ground, new Rectangle(0, 0, ground.Width, ground.Height), Color.White);
            // Roads lie three times below each other: learned, about to be learned, and as they are. The map shows the last one already, except at the gates.
            void Lane(WebRoad w, int row) => batch.Draw(ways, new Vector2(w.At[0], w.At[1]), new Rectangle(w.From[0], w.From[1] + row * book.Deep, w.From[2], w.From[3]), Color.White);
            foreach (int row in new[] { 2, 1, 0 }) foreach (var w in book.Roads)
                {
                    bool gate = Grove.Steps[w.A].Kind == "Gate"; if (gate && w.A != memory.Gate) continue;
                    bool own = Own(w.A) && Own(w.B), ahead = !own && Ahead(w.A) && Ahead(w.B);
                    if (row == (own ? 0 : ahead ? 1 : gate ? 2 : 3)) Lane(w, row);
                }
            for (int j = 0; j < book.Wheels.Length; j++)
            {
                var w = book.Wheels[j]; int e = emblems.Height;
                batch.Draw(emblems, new Vector2(w.X - e / 2, w.Y - e / 2), new Rectangle(j * e, 0, e, e), Own(w.Id) ? Green : Tint(Grove.Steps[w.Id].Branch));
            }
            foreach (var a in web.Nodes)
            {
                bool own = Own(a.Id), open = Grove.Open(a, merit), closed = a.Rival != null && list.Contains(a.Rival), gate = a.Kind == "Gate";
                bool near = gate ? list.Count == 0 : !closed && (road.Contains(a.Id) || Grove.Next[a.Id].Any(Own));
                int column = Array.IndexOf(book.Kinds, a.Kind); const int cell = 64;
                void Medal(int row, Color color) => batch.Draw(medals, new Vector2(a.X - cell / 2, a.Y - cell / 2), new Rectangle(column * cell, row * cell, cell, cell), color);
                var color = own ? Green : !open ? Warn : Tint(a.Branch) * (closed ? .4f : gate && !near ? .5f : 1);
                Medal(own ? 2 : !open ? 3 : near ? 1 : 0, Color.White); Medal(4, color);
                if (!open && Sheet("Symbols/lock") is { } bolt) batch.Draw(bolt, new Rectangle(a.X - 12, a.Y - 12, 24, 24), color);
                else if (!Symbol(a.Id, a.X, a.Y, color) && a.Kind is "Dash" or "Named" or "Keystone" or "Crossing") Diamond(new(a.X, a.Y), 5, color, 2);
                if (a.Id == step) Medal(5, Color.White);
            }
            Label("Inner", 424, 358, Gold, 1); Label("road", 424, 375, Gold, 1);
        }
        else PlainWeb(list, road, merit, Tint);
        foreach (var region in web.Regions)
        {
            Text(region.Name, region.X, region.Y, 3, Tint(region.Name), region.Side + 1);
            for (int j = 0; j < region.About.Length; j++) Text(region.About[j], region.X, region.Y + 18 + j * 15, 0, Sand, region.Side + 1);
        }
        Carved(new(850, 100, 378, 336));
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
        string hint = n.Kind == "Gate" ? step == memory.Gate ? "Your road begins here" : list.Count == 0 ? "Click or Enter to begin here" : "Clear the tree to begin here" :
            list.Contains(step) ? Grove.Connected(memory.Gate, [.. list.Where(k => k != step)]) ? "Click or Enter to give it back" : "Other steps hang on this one" :
            against != "" ? against : road.Count == 1 ? "Click or Enter to learn" : $"Click or Enter to learn {road.Count} steps";
        Text(hint, 874, 418, 1, Gold);
        var spec = memory.Spec[pick] < 0 ? null : People[Chosen.Id].Masteries[memory.Spec[pick]];
        var god = Plan.Blessings[memory.Patron];
        Carved(MasteryCard); Carved(PatronCard);
        Label("H    " + (spec?.Name ?? "No mastery"), 868, 469, Gold);
        Text(Chosen.Name, 868, 486, 0, Fog);
        Label("G    Patron    /    " + god.Name, 868, 580, Gold);
        Wrap(points > 0 ? spec?.Effect ?? "Cycle this hero’s three masteries. Each comes at a cost." : "Earn a first point for the grove to unlock masteries.", 868, 506, 345, 0, Paper, 17);
        Wrap(god.Effect, 868, 601, 345, 0, Paper, 17);
        Hints(1228, 700, 2, ("Click or Enter   Learn or give back", Keys.None), (clearing ? "X   Again to clear" : "X   Clear", Keys.X));
    }
    // The same web in plain lines, if the pictures of the grove are missing.
    void PlainWeb(HashSet<string> list, List<string> road, Merits merit, Func<string, Color> Tint)
    {
        bool Own(string k) => k == memory.Gate || list.Contains(k);
        bool Ahead(string k) => Own(k) || road.Contains(k);
        foreach (var a in Grove.Web.Nodes) foreach (string k in a.Links)
            {
                // Roads from the other gates are closed.
                var b = Grove.Steps[k]; if (a.Kind == "Gate" && a.Id != memory.Gate) continue;
                bool own = Own(a.Id) && Own(k), ahead = !own && Ahead(a.Id) && Ahead(k);
                Line(new(a.X, a.Y), new(b.X, b.Y), own ? Green : ahead ? Gold : Bronze * .62f, own || ahead ? 3 : 2);
            }
        foreach (var a in Grove.Web.Nodes)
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
    }
}
