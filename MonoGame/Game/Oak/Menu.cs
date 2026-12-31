using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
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
        batch.End(); BeginArt();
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
        Label(examples ? $"Build trials   /   {example + 1} of {Plan.Builds.Length}" : $"Choose a hero   /   {pick + 1:00} of {B.Heroes.Length}", 56, 42, Gold);
        string name = examples ? Demo.Name : h.Name;
        Text(name, 53, 94, Width(name, 5) <= 640 ? 5 : Width(name, 4) <= 660 ? 4 : 3, Paper);
        Rule(56, 136, 491);
        if (!examples)
        {
            var a = Aptitude.Of(h.Id); var strong = h.Resist.MaxBy(x => x.Value);
            Label($"{h.Hp} health     /     {h.Armour} armour     /     {strong.Key} {strong.Value}%", 56, 162, Fog);
            TileIcon(h.Starter, 53, 174, 64);
            Text(skill.Name, 130, 196, 3, Paper);
            Text($"{skill.Raw} {skill.Type}   ·   {skill.Period * 100 / a.Speed:0.##} s", 131, 223, 1, Gold);
            string[] stats = ["Walk", "Attack speed", "Area", "Pickup"];
            string[] values = [a.Walk + "%", a.Speed + "%", a.Area + "%", $"{a.Reach:0.0} tiles"];
            for (int i = 0; i < 4; i++) { Text(values[i], 356 + i * 104, 200, 2, Paper); Text(stats[i], 356 + i * 104, 221, 0, Fog); }
            // What only this hero can do. If it grows, its stages stand below in a row.
            var g = GiftCard; Panel(g);
            Label($"Only {h.Name.Split(' ').First(w => w is not ("Ferryman" or "Beekeeper" or "Seer" or "The" or "Huntress"))}   /   {person.Gift}", g.X + 18, g.Y + 22, Gold);
            Wrap(person.Passive, g.X + 18, g.Y + 46, g.Width - 36, 1, Paper, 21);
            if (person.Steps is { } steps)
                for (int i = 0, wide = (g.Width - 36) / steps.Length; i < steps.Length; i++)
                {
                    Text(string.Format(person.Mark!, steps[i].At), g.X + 18 + i * wide, g.Y + 92, 0, Green);
                    Wrap(steps[i].Says, g.X + 18 + i * wide, g.Y + 108, wide - 10, 0, Sand, 15);
                }
            // What the hero takes along: a patron for everybody, and a mastery of his own.
            var god = Plan.Blessings[memory.Patron]; var face = new Rectangle(PactCard.X + 13, PactCard.Y + 16, 64, 64);
            Panel(PactCard); if (PactCard.Contains(pointerX, pointerY)) Border(PactCard, Sand);
            if (memory.Patron > 0 && Sheet("Patrons/" + god.Id + "-card") is { } card) Art(card, face, Color.White);
            else for (int j = 6; j <= 22; j += 8) Diamond(new(face.Center.X, face.Center.Y), j, Bronze, 2);
            Label("G   Patron", PactCard.X + 94, PactCard.Y + 35, Gold); Text(god.Name, PactCard.X + 94, PactCard.Y + 62, 2, Paper);
            int own = memory.Spec[pick]; var mastery = own < 0 ? null : person.Masteries[own];
            Panel(MasteryPick); if (Points > 0 && MasteryPick.Contains(pointerX, pointerY)) Border(MasteryPick, Sand);
            Label("H   Mastery" + (own < 0 ? "" : $"   /   {own + 1} of {person.Masteries.Length}"), MasteryPick.X + 16, MasteryPick.Y + 18, Gold);
            Text(mastery?.Name ?? "No mastery", MasteryPick.X + 16, MasteryPick.Y + 41, 2, Points > 0 ? Paper : Fog);
            Wrap(mastery?.Effect ?? (Points > 0 ? $"Press H to look through the {person.Masteries.Length}. Each comes at a cost." : "Earn a first point for the grove to open the masteries."), MasteryPick.X + 16, MasteryPick.Y + 62, 410, 0, Sand, 16);
        }
        else
        {
            Text(h.Name + "    /    " + person.Masteries[Demo.Choice].Name, 56, 172, 2, Gold);
            Wrap(Demo.Demo, 56, 214, 600, 1, Paper, 24);
            Wrap(Demo.Risk, 56, 366, 600, 0, Warn, 20);
            Label("Patron   /   " + Plan.Blessings[Array.FindIndex(Plan.Blessings, z => z.Id == Demo.God)].Name + "    ·    Nothing is kept", 56, 462, Fog);
        }
        HeroRow();
        Button(StartButton, "ENTER     INTO THE FOREST", true);
        if (warning != "") Text(warning, 54, 705, 0, Warn);
        else Hints(54, 705, 0, ("Move with WASD or arrows", Keys.None), ("Space to dash", Keys.None), ("P to pause", Keys.None), ("J   Field guide", Keys.J), ("M   Sound " + (muted ? "off" : "on"), Keys.M), ("F11   Fullscreen", Keys.F11));
    }
    // The ten heroes and the three lengths of a run, at the foot of the page.
    void HeroRow()
    {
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
        if (examples || secret) return;
        // How hard the run is. Every further step has to be opened by surviving the one before it.
        int hard = memory.Harder; Label("N   Harder nights", NightCard.X + 4, 624, Fog);
        Panel(NightCard, hard > 0); if (hard == 0 && Nights > 0 && NightCard.Contains(pointerX, pointerY)) Border(NightCard, Sand);
        Text(Nights == 0 ? "Still closed" : hard == 0 ? "An ordinary night" : $"Step {hard} of {T.Harder.Steps}", NightCard.X + 14, NightCard.Y + 16, 1, hard > 0 ? Gold : Nights > 0 ? Paper : Fog);
        Text(Nights == 0 ? "Survive a long run to open them" : hard == 0 ? $"{Nights} of {T.Harder.Steps} steps open" : $"Enemy health +{T.Harder.Hp * hard}%   Amber +{T.Harder.Amber * hard}%", NightCard.X + 14, NightCard.Y + 35, 0, hard > 0 ? Sand : Fog);
    }
    void PatronScreen()
    {
        // The painting of the patron being looked at fills the screen. Each keeps its left half dark for the text.
        var god = Plan.Blessings[vow]; var wide = vow > 0 ? Sheet("Patrons/" + god.Id) : null;
        batch.End(); BeginArt();
        batch.Draw(wide ?? Picture("grove"), new Rectangle(0, 0, 1280, 720), Color.White * (wide != null ? 1 : .4f));
        batch.End(); Begin();
        for (int i = 0; i < 760; i += 4) Box(i, 0, 4, 720, Ink * (.8f * Math.Clamp((760 - i) / 300f, 0, 1)));
        for (int i = 480; i < 720; i += 4) Box(0, i, 1280, 4, Ink * (.92f * Math.Clamp((i - 480) / 90f, 0, 1)));
        Label("Choose a patron   /   " + god.Domain, 56, 42, Gold);
        Text(god.Name, 53, 94, 5, Paper);
        Rule(56, 136, 491);
        Button(new(1050, 38, 190, 49), "ESC   CANCEL");
        Label(vow == 0 ? "What it means" : "What you get", 56, 170, Gold);
        int y = Wrap(god.Gives, 56, 204, 600, 3, Paper, 31);
        Label("What it costs", 56, y + 6, Warn);
        Wrap(god.Asks, 56, y + 36, 600, 2, Sand, 25);
        Button(PledgeButton, vow == memory.Patron ? "ENTER    STAY WITH THIS" : vow == 0 ? "ENTER    GO WITHOUT A PATRON" : "ENTER    MAKE THE BARGAIN", true);
        for (int i = 0; i < Plan.Blessings.Length; i++)
        {
            var a = Plan.Blessings[i]; var r = VowCard(i); bool on = vow == i;
            Panel(r, on); if (!on && r.Contains(pointerX, pointerY)) Border(r, Sand);
            var face = new Rectangle(r.X + 13, r.Y + 13, 64, 64);
            if (i > 0 && Sheet("Patrons/" + a.Id + "-card") is { } card) Art(card, face, Color.White);
            else for (int j = 6; j <= 22; j += 8) Diamond(new(face.Center.X, face.Center.Y), j, Bronze, 2);
            Border(new(face.X - 1, face.Y - 1, 66, 66), on ? Gold : Bronze);
            Text(a.Name, r.X + 92, r.Y + 34, 2, on ? Gold : Paper);
            Text(i == memory.Patron ? $"{i + 1}   Chosen now" : (i + 1).ToString(), r.X + 92, r.Y + 60, 0, i == memory.Patron ? Green : Fog);
        }
        Text("Arrows, 1 – 5 or click to look    ·    Enter or a second click to choose", 56, 692, 0, Fog);
    }
}
