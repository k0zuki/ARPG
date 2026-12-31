using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Skuodas;
using static Skuodas.Data;
namespace Velnio;

// The hidden page behind the duck of the title page: joined weapons chosen from a list, and a run that begins with them (148). Nothing of it is kept.
public sealed partial class CrossingGame
{
    static readonly Rectangle Duck = new(782, 112, 76, 74), SecretBack = new(1050, 38, 190, 49);
    static Rectangle SecretCard(int j) => new(52 + j % 4 * 297, 146 + j / 4 * 105, 285, 97);
    bool secret;
    readonly List<string> chosen = [];
    void SecretInput(int delta, int digit, bool ok, bool back, bool tab, bool click, Func<Keys, bool> tap, Func<Rectangle, bool> at)
    {
        if (back || at(SecretBack)) { secret = false; title = true; entry = 0; return; }
        // A click takes a weapon or lays it back. A run holds four.
        for (int j = 0; j < Evolutions.Length; j++) if (at(SecretCard(j)) && !chosen.Remove(Evolutions[j].Id) && chosen.Count < 4) chosen.Add(Evolutions[j].Id);
        pick = digit >= 0 ? digit : Cycle(pick + delta, 10);
        for (int j = 0; j < 10; j++) if (at(HeroCard(j))) pick = j;
        if (tab) span = Cycle(span + 1, 3);
        for (int j = 0; j < 3; j++) if (at(SpanCard(j))) span = j;
        if (chosen.Count > 0 && (ok || tap(Keys.Space) || at(StartButton))) StartOak();
    }
    void SecretPage()
    {
        batch.End(); BeginArt(); batch.Draw(Picture("grove"), new Rectangle(0, 0, 1280, 720), Color.White * .4f); batch.End(); Begin();
        Box(0, 0, 1280, 720, Ink * .55f);
        Label("What the duck knows", 56, 42, Gold); Text("Joined weapons", 53, 90, 4, Paper);
        Text($"Choose up to four.   {chosen.Count} of 4", 430, 94, 1, chosen.Count > 0 ? Gold : Sand); Text("Nothing of this run comes home.", 700, 94, 0, Fog);
        Button(SecretBack, "ESC   BACK");
        for (int j = 0; j < Evolutions.Length; j++)
        {
            var e = Evolutions[j]; var r = SecretCard(j); int place = chosen.IndexOf(e.Id); Panel(r, place >= 0);
            if (place < 0 && r.Contains(pointerX, pointerY)) Border(r, Sand);
            TileIcon(e.Id, r.X + 14, r.Y + 17, 64);
            Text(e.Art.Name, r.X + 90, r.Y + 28, Width(e.Art.Name, 2) > 180 ? 1 : 2, place >= 0 ? Gold : Paper);
            Text(Arts[e.From[0]].Name + " and", r.X + 90, r.Y + 52, 0, Fog); Text(Arts[e.From[1]].Name, r.X + 90, r.Y + 70, 0, Fog);
            if (place >= 0) Text((place + 1).ToString(), r.Right - 14, r.Bottom - 16, 1, Gold, 2);
        }
        Label("Hero   /   " + B.Heroes[pick].Name, 56, 478, Gold);
        HeroRow();
        Button(StartButton, chosen.Count > 0 ? "ENTER     INTO THE FOREST" : "CHOOSE A WEAPON FIRST", chosen.Count > 0);
    }
}
