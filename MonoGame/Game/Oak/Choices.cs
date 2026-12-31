using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Skuodas;

namespace Velnio;

// The buttons under the cards of a choice: draw again, throw one away, set one aside (Core/Oak/Choices.cs).
public sealed partial class CrossingGame
{
    // After a click on a button the next card clicked is meant for it: 1 to throw away, 2 to set aside. The keys act at once on the card that is lit.
    int hand;
    (char Key, string Caption, bool Hot)[] Tools(Run s)
    {
        if (s.Hailing) return [];
        if (s.Arming) return s.CanWord ? [('R', $"      R    WORD WITH HIM   /   {s.Words}", false)] : [];
        List<(char, string, bool)> list = [('R', s.RollCost > 0 ? $"R    {s.RollCost} AMBER    /    {s.Amber} HELD" : s.Shuffled ? $"R    REDRAW   /   {s.Redraws} FREE" : "R    REDRAW   /   FREE", false)];
        if (s.Burns > 0) list.Add(('X', hand == 1 ? "CLICK A CARD" : $"X    THROW AWAY   /   {s.Burns}", hand == 1));
        if (s.Keeps > 0 || s.Aside != null) list.Add(('C', hand == 2 ? "CLICK A CARD" : s.Aside != null ? "C    ONE IS SET ASIDE" : $"C    SET ASIDE   /   {s.Keeps}", hand == 2));
        return [.. list];
    }
    static Rectangle ToolButton(int j, int count) => new(640 - (count * 306 - 12) / 2 + j * 306, 578, 294, 49);
    void ChoiceTools(Run s)
    {
        var tools = Tools(s);
        for (int j = 0; j < tools.Length; j++)
        {
            var b = ToolButton(j, tools.Length); Button(b, tools[j].Caption, tools[j].Hot);
            Symbol(tools[j].Key == 'X' ? "smithy.burn" : tools[j].Key == 'C' ? "smithy.keep" : s.Arming ? "smithy.word" : "smithy.redraw", b.X + 24, b.Center.Y, tools[j].Hot ? Ink : Gold);
        }
        for (int j = 0; j < s.Options.Count; j++)
        {
            var o = s.Options[j]; var r = ChoiceCard(j);
            if (s.Aside == o) Label("Set aside for the next choice", r.Center.X, r.Y - 10, Gold, 1);
            else if (s.Saved == o) Label("You set this aside", r.Center.X, r.Y - 10, Green, 1);
        }
    }
    // The marshal's find before it is opened, for a hero who knows a call (Core/Oak/Marshals.cs). One line for each call, and the last one opens it without.
    void CallPage(Run s)
    {
        Text("Call before you look?", 640, 159, 4, Paper, 1);
        Text("Once in a run. The weapon you call for then lies among the cards.", 640, 199, 1, Sand, 1);
        for (int j = 0; j < s.Options.Count; j++)
        {
            var o = s.Options[j]; var r = ChoiceCard(j); Panel(r, j == roll);
            Label($"{j + 1}   /", r.X + 18, r.Center.Y, Gold);
            if (o.Kind == "call") Symbol(o.Id, r.X + 70, r.Center.Y, Gold);
            Text(o.Name, r.X + 98, r.Center.Y, 1, Paper); Text(o.Detail, r.Right - 18, r.Center.Y, 0, Sand, 2);
        }
        Label($"1 – {s.Options.Count}    Choose    /    Arrows and Enter", 640, 666, Sand, 1);
    }
    // True if the choice itself has nothing more to do in this step.
    bool ChoiceInput(Run s, Func<Keys, bool> tap, Func<Buttons, bool> press, Func<Rectangle, bool> at, bool back)
    {
        if (s.Trading || s.Joining || s.Hailing) return false;
        if (back && hand > 0) { hand = 0; return true; }
        var tools = Tools(s);
        for (int j = 0; j < tools.Length; j++)
        {
            bool click = at(ToolButton(j, tools.Length)); char key = tools[j].Key;
            if (!click && !tap((Keys)key) && !press(key == 'R' ? Buttons.X : key == 'X' ? Buttons.LeftShoulder : Buttons.RightShoulder)) continue;
            if (key == 'R') { hand = 0; if (s.Arming) s.Word(); else s.Reroll(); roll = 0; }
            else if (click) hand = hand == (key == 'X' ? 1 : 2) ? 0 : key == 'X' ? 1 : 2;
            else { hand = 0; if (key == 'X') s.Burn(roll); else s.Keep(roll); }
            return true;
        }
        return false;
    }
    // Whether the card was meant for one of the buttons. Then it is not chosen.
    bool Handed(Run s, int card)
    {
        if (hand == 0) return false;
        if (hand == 1) s.Burn(card); else s.Keep(card);
        hand = 0; return true;
    }
}
