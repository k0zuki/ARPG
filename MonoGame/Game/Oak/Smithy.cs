using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Skuodas;
using static Skuodas.Data;
using Vec = System.Numerics.Vector2;

namespace Velnio;

// The pages of the skill smithy, reached from the grove. The rules and prices are in Core/Oak/Smithy.cs and smithy.json.
public sealed partial class CrossingGame
{
    // Which of its pages lies open, and the line looked at.
    bool smithy; int bench, craft;
    // Whether the button for taking the amber back was pressed once.
    bool undoing;
    static readonly Rectangle PageButton = new(546, 38, 214, 49), OrderButton = new(874, 488, 330, 50), BuyButton = new(874, 551, 330, 47), UndoButton = new(874, 610, 330, 40);
    static Rectangle CraftRow(int j) => new(42, 151 + j * 65, 786, 57);
    static Rectangle BenchTab(int j) => new(42 + j * 397, 104, 389, 38);
    Craft[] Bench => Smithy.Book.Lines.Where(l => l.Page == bench).ToArray();
    // The next level of the line looked at, if there is enough amber.
    void Buy()
    {
        string id = Bench[craft].Id; int price = Smithy.Price(memory.Smithy, id);
        if (price == 0 || price > memory.Amber) return;
        memory.Amber -= price; memory.Smithy[id] = Smithy.Level(memory.Smithy, id) + 1; Save();
        if (!muted) audio.Cue("menu-choose");
    }
    // Everything that was paid comes back. The first press only asks, because buying it all again takes a while.
    void TakeBack()
    {
        int paid = Smithy.Paid(memory.Smithy); if (paid == 0) return;
        if (!undoing) { undoing = true; return; }
        memory.Amber += paid; memory.Smithy.Clear(); undoing = false; Save();
    }
    void SmithyInput(Func<Keys, bool> tap, Func<Buttons, bool> press, Func<Rectangle, bool> at, bool ok, bool leave, int vert, int delta, int digit)
    {
        bool settled = Settled();
        if (tap(Keys.X) || press(Buttons.X) || at(UndoButton)) { TakeBack(); return; }
        if (tap(Keys.Q) || tap(Keys.E) || press(Buttons.LeftShoulder) || at(PageButton)) { smithy = undoing = false; return; }
        if (leave || at(new(1050, 38, 190, 49))) { smithy = grove = undoing = false; kept = ""; return; }
        int turned = Cycle(bench + delta, Smithy.Book.Pages.Length);
        for (int j = 0; j < Smithy.Book.Pages.Length; j++) if (at(BenchTab(j))) turned = j;
        if (turned != bench) { bench = turned; craft = 0; undoing = false; return; }
        int was = craft; craft = Cycle(craft + vert, Bench.Length); if (vert != 0) kept = Bench[craft].Id;
        // Pointing at a line shows it, and one click trains it. All the amber can be taken back, so a wrong click costs nothing.
        bool moved = Moved();
        for (int j = 0; j < Bench.Length; j++)
        {
            bool over = CraftRow(j).Contains(pointerX, pointerY), hit = at(CraftRow(j));
            if (digit == j || hit || moved && over) craft = j;
            if (over && craft == j) Linger(Bench[j].Id, hit);
            ok |= hit && settled;
        }
        int back = Array.FindIndex(Bench, l => l.Id == kept);
        if (moved && pointerX >= OrderButton.X - 24 && back >= 0) craft = back;
        if (was != craft) undoing = false;
        if (Bench[craft].Id == "order" && (tap(Keys.C) || press(Buttons.Y) || at(OrderButton)))
        {
            memory.Ordered = B.Skills[(Array.FindIndex(B.Skills, a => a.Id == memory.Ordered) + 1) % B.Skills.Length].Id; Save();
        }
        else if (ok || at(BuyButton)) { undoing = false; Buy(); }
    }
    void SmithyScreen()
    {
        var lines = Bench; string amber = FormattableString.Invariant($"{memory.Amber:N0} amber");
        Art(Picture("grove"), new Rectangle(0, 0, 1280, 720), Color.White * .24f);
        Text("The skill smithy", 42, 48, 4, Paper);
        Label("Training for all heroes", 42, 82, Gold);
        Button(PageButton, "Q    SACRED GROVE"); Button(new(1050, 38, 190, 49), "ESC   RETURN");
        Purse(1, new(800, 77)); Text(amber, 828, 69, 2, Gold);
        for (int j = 0; j < Smithy.Book.Pages.Length; j++) Button(BenchTab(j), Upper(Smithy.Book.Pages[j]), j == bench);
        for (int i = 0; i < lines.Length; i++)
        {
            var l = lines[i]; var r = CraftRow(i); int level = Smithy.Level(memory.Smithy, l.Id), price = Smithy.Price(memory.Smithy, l.Id); bool on = i == craft;
            Panel(r, on);
            if (!on && r.Contains(pointerX, pointerY)) Border(r, Sand);
            Text((i + 1).ToString(), r.X + 20, r.Center.Y + 5, 0, on ? Gold : Fog);
            if (!Symbol("smithy." + l.Id, r.X + 50, r.Center.Y, on ? Gold : Sand)) Diamond(new(r.X + 50, r.Center.Y), 8, on ? Gold : Sand, 2);
            Text(l.Name, r.X + 72, r.Center.Y + 6, 2, Paper);
            for (int j = 0; j < l.Top; j++)
            {
                Vec at = new(r.X + 230 + j * 27, r.Center.Y); bool own = j < level;
                Diamond(at, 9, own ? Green : j == level && on ? Gold : Bronze, 2); if (own) Diamond(at, 4, Green, 4);
            }
            Text(level == 0 ? "No training yet" : l.Says(level), r.X + 366, r.Center.Y + 5, 0, level == 0 ? Fog : Green);
            if (price == 0) Text("Complete", r.Right - 24, r.Center.Y + 5, 0, Fog, 2);
            else { Purse(1, new(r.Right - 96, r.Center.Y + 12)); Text(FormattableString.Invariant($"{price:N0}"), r.Right - 24, r.Center.Y + 6, 1, price <= memory.Amber ? Gold : Fog, 2); }
        }
        var line = lines[craft]; int have = Smithy.Level(memory.Smithy, line.Id), cost = Smithy.Price(memory.Smithy, line.Id), left = memory.Amber - cost, paid = Smithy.Paid(memory.Smithy);
        Carved(new(850, 104, 378, 560));
        Label($"Level {have} of {line.Top}", 874, 138, Gold);
        Text(line.Name, 874, 173, 3, Paper); Symbol("smithy." + line.Id, 1172, 151, Gold, true);
        Rule(875, 195, 325);
        if (line.About != "") Wrap(line.About, 874, 222, 330, 0, Paper, 18);
        Label("Now", 874, 284, Fog);
        Wrap(have == 0 ? "No training yet" : line.Says(have), 874, 307, 330, 1, Sand, 22);
        if (cost > 0)
        {
            Label("With the next level", 874, 345, Fog);
            Wrap(line.Says(have + 1), 874, 368, 330, 1, Green, 22);
            Label("Price", 874, 418, Fog);
            Text(FormattableString.Invariant($"{cost:N0} amber"), 874, 441, 1, Gold);
            Text(left >= 0 ? FormattableString.Invariant($"You keep {left:N0}.") : FormattableString.Invariant($"You need {-left:N0} more."), 874, 463, 0, left >= 0 ? Fog : Warn);
            Button(BuyButton, left >= 0 ? "ENTER    TRAIN" : "NOT ENOUGH AMBER", left >= 0);
        }
        else Text("This line is complete.", 874, 345, 1, Green);
        if (line.Id == "order") { Button(OrderButton, "C    " + Upper(Arts[memory.Ordered].Name)); TileIcon(memory.Ordered, OrderButton.X + 7, OrderButton.Y + 7, 36); }
        else Wrap("Training does not count in the build trials.", 874, 515, 330, 0, Fog, 18);
        if (paid > 0) Button(UndoButton, undoing ? "X    AGAIN TO TAKE IT ALL BACK" : FormattableString.Invariant($"X    TAKE BACK {paid:N0} AMBER"));
        Hints(640, 708, 1, ("Arrows or mouse   Look", Keys.None), ("Click or Enter   Train", Keys.None), ("Left and right   Page", Keys.None), ("X   Take everything back", Keys.X));
    }
}
