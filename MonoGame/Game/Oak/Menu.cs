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
        Button(new(51, 623, 231, 53), $"T    GROVE   {memory.Points - memory.Nodes.Count} / 18");
        Button(new(291, 623, 219, 53), examples ? "B    HEROES" : "B    BUILD TRIALS");
        Button(new(520, 623, 309, 53), span switch { 0 => "TAB    SPLIT OAK   ·   15 MIN", 1 => "TAB    FOUR FIGHTS   ·   16 MIN", _ => "TAB    SPLIT OAK   ·   4 MIN" });
        Button(new(850, 619, 378, 62), "ENTER     INTO THE FOREST", true);
        Text(warning != "" ? warning : "Move with WASD or arrows    ·    Space to dash    ·    P to pause    ·    F11 fullscreen    ·    M sound", 54, 700, 0, Fog);
        Text(flashes ? "F   LIGHTNING FLASH ON" : "F   LIGHTNING FLASH OFF", 1226, 700, 0, Fog, 2);
    }
    void PatronScreen()
    {
        batch.Draw(Picture("grove"), new Rectangle(0, 0, 1280, 720), Color.White * .4f);
        Text("Choose a patron", 80, 59, 4, Paper);
        Label("One bargain for the road", 82, 109, Gold);
        Button(new(1050, 38, 190, 49), "ESC   CANCEL");
        string[] names = ["Unbound", "Thunder", "Debt", "Earth", "Death"];
        for (int i = 0; i < 5; i++)
        {
            var god = Plan.Blessings[i]; var r = VowCard(i); bool on = vow == i;
            Panel(r, on);
            Diamond(new(r.X + 39, r.Center.Y), 18, on ? Gold : Bronze, 2);
            Text((i + 1).ToString(), r.X + 39, r.Center.Y, 1, Paper, 1);
            Text(god.Name, r.X + 78, r.Y + 29, 3, on ? Gold : Paper);
            Label(names[i] + (i == memory.Patron ? "   /   Current" : ""), r.X + 78, r.Y + 59, Fog);
            Wrap(god.Effect, r.X + 285, r.Y + 22, 806, 1, Sand, 21);
        }
        Text("Arrows to inspect    ·    Enter to pledge    ·    1 – 5 or click to choose", 640, 664, 1, Paper, 1);
    }
    void GroveScreen()
    {
        var hero = People[Chosen.Id]; var list = memory.Nodes;
        batch.Draw(Picture("grove"), new Rectangle(0, 0, 1280, 720), Color.White * .28f);
        Text("The sacred grove", 42, 48, 4, Paper);
        Label($"{memory.Points - list.Count} unspent    /    {memory.Points} earned    /    18 max", 477, 52, Gold);
        Button(new(1050, 38, 190, 49), "ESC   RETURN");
        Label("Body", 42, 87, Fog); Label("Roots", 249, 87, Fog);
        Label("Talents", 378, 87, Fog); Label("Keystones", 721, 87, Fog);
        Vec Center(int b, int j) { var pt = TalentRect(b, j).Center; return new(pt.X, pt.Y); }
        for (int b = 0; b < 6; b++)
        {
            for (int j = 1; j <= 11; j++)
            {
                var a = Center(b, j is 1 or 5 or 9 or 10 ? 0 : j - 1); var w = Center(b, j);
                var color = list.Contains(Plan.Nodes[TreeIndex(b, j)].Id) ? Green : Bronze;
                Line(a, w, color, 2);
                if (j == 9 && b < 5) Line(w, Center(b + 1, 0), color, 2);
                if (j == 9 && b == 5)
                {
                    Line(w, new(239, w.Y), color, 2);
                    Line(new(239, w.Y), new(239, 131), color, 2);
                    Line(new(239, 131), Center(0, 0), color, 2);
                }
            }
        }
        string[] shortNames = ["Area I", "Area II", "Attack I", "Attack II", "Walk I", "Walk II", "Health", "Dash", "Pickup I", "Pickup II", "Lifesteal I", "Lifesteal II"];
        string[] compact = ["Breath","Harmony","Second Row","Hold Still","Wrong Choir","Long Note","Flax Thread","Hard Refrain","Empty Chair","",
            "Temper","Deep Dent","Crooked Nail","Good Blow","All Nails","Burr","Split Rivet","Anvil","Penny Mint","",
            "Shoes","Canal","Keel","Low Bridge","All Aboard","Silt","Ford","Oarlock","Inland Sea","",
            "Ring","Two Prongs","Tall Pine","Storm Cell","Bad Weather","Cold Iron","White Sky","Copper Wire","Wrong Rod","",
            "Smoke","Pollen","Full Comb","Wax Seal","Walking Hive","Smoker","Warm Wax","Drone","Last Rites","",
            "Linen","Shroud","Old Names","Pallbearer","Open Graves","Undertow","Short Wake","Heavy Purse","Parish Dues",""];
        for (int b = 0; b < 6; b++) for (int j = 0; j < 12; j++)
            {
                int id = TreeIndex(b, j);
                var r = TalentRect(b, j); var q = Plan.Nodes[id]; bool owned = list.Contains(q.Id), focus = b == branch && j == node;
                Color color = focus ? Gold : owned ? Green : r.Contains(pointerX, pointerY) ? Paper : Bronze;
                if (j == 9)
                {
                    var pos = Center(b, j);
                    Box(r.X + 4, r.Y + 3, 20, 20, Ink);
                    Diamond(pos, 11, color, 2); Diamond(pos, 4, owned ? Green : Gold);
                    if (focus) Diamond(pos, 15, Paper);
                    continue;
                }
                Box(r.X, r.Y, r.Width, r.Height, focus ? Gold : owned ? new Color(45, 76, 58) : Bark);
                Border(r, color, focus || owned ? 2 : 1);
                var name = j == 0 ? Upper(Plan.Branches[b]) : j >= 10 ? shortNames[id - 60] : compact[id];
                Text(name, r.Center.X, r.Center.Y, 0, focus ? Ink : owned ? Green : j == 0 || q.Kind == "Keystone" ? Gold : Paper, 1);
            }
        var n = Plan.Nodes[TreeIndex(branch, node)];
        Panel(new(850, 103, 378, 412));
        Label(n.Branch + "   /   " + n.Kind, 874, 139, Gold);
        Text(n.Name, 874, 182, Width(n.Name, 3) > 325 ? 2 : 3, Paper);
        Rule(875, 215, 325);
        Wrap(n.Effect, 874, 245, 325, 1, Sand, 23);
        if (n.With != null) Wrap("Only works with: " + n.With, 874, 360, 325, 0, Paper, 19);
        string hint = list.Contains(n.Id) ? list.Any(k => Talents[k].Parents.Contains(n.Id)) ? "Refund children first" : "Enter to refund" :
            !n.Parents.All(list.Contains) ? "Needs " + string.Join(" + ", n.Parents.Where(a => !list.Contains(a)).Select(k => Talents[k].Kind == "Root" ? Talents[k].Branch + " root" : Talents[k].Name)) :
            list.Count >= memory.Points ? "Earn another point" : n.Kind == "Keystone" && list.Count(k => Talents[k].Kind == "Keystone") >= 2 ? "Two keystones equipped" : "Enter to learn";
        Wrap(hint, 874, 425, 318, 1, Gold, 21);
        Text("Gain a point at levels 3, 7, 11 and onward.", 874, 488, 0, Fog);
        var spec = memory.Spec[pick] < 0 ? null : hero.Masteries[memory.Spec[pick]];
        var god = Plan.Blessings[memory.Patron];
        Panel(new(62, 538, 560, 125)); Panel(new(647, 538, 560, 125));
        Label("H    " + (spec?.Name ?? "No mastery") + "    /    " + Chosen.Name, 80, 560, Gold);
        Label("G    Patron    /    " + god.Name, 667, 560, Gold);
        Wrap(memory.Points > 0 ? spec?.Effect ?? "Cycle this hero’s three masteries. Each comes at a cost." : "Reach level 3 in a regular run to unlock masteries.", 80, 589, 521, 0, Paper, 19);
        Wrap(god.Effect, 667, 589, 511, 0, Paper, 19);
        Text("Arrows   Inspect    ·    Enter   Learn or refund    ·    X   Clear tree    ·    Diamonds join two roots    ·    Equip up to two keystones", 640, 694, 0, Fog, 1);
    }
}

