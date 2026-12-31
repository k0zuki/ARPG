using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Skuodas;
namespace Velnio;

// Upcoming maps: a page of the title page that only shows concept art, by day and by night. Nothing on it can be played.
// The texts, and how far each painting is moved so that the list on the left does not cover what matters, are in Core/Oak/places.json.
// The pictures come from ChatGPT's map studies through Tools/pictures.py.
public sealed partial class CrossingGame
{
    record Sight(string Id, string Name, string About, int X, int Y);
    record Country(string Name, string Kind, string About, Sight[] Places);
    static readonly Country[] countries = Data.Read<Country[]>("places");
    static readonly (Country Land, Sight At)[] sights = [.. countries.SelectMany(c => c.Places.Select(p => (c, p)))];
    static readonly Rectangle LeavePlaces = new(1050, 38, 190, 49), DayOrNight = new(787, 38, 234, 49);
    // The cards stand in one row, with a wider gap where another map begins.
    static Rectangle SightCard(int j) => new(52 + j * 194 + 16 * Array.IndexOf(countries, sights[j].Land), 582, 184, 104);
    bool beyond, moonlit;
    int sight;
    // How far the night has come over the page, 0 to 1.
    float nightfall;
    void PlacesInput(int step, int digit, bool ok, bool back, bool tab, Func<Keys, bool> tap, Func<Rectangle, bool> at)
    {
        if (back || tap(Keys.U) || at(LeavePlaces)) { beyond = false; return; }
        sight = Cycle(digit >= 0 && digit < sights.Length ? digit : sight + step, sights.Length);
        for (int j = 0; j < sights.Length; j++) if (at(SightCard(j))) sight = j;
        if (ok || tab || tap(Keys.Space) || tap(Keys.N) || at(DayOrNight)) moonlit = !moonlit;
    }
    void PlacesPage()
    {
        var (land, now) = sights[sight]; float to = moonlit ? 1 : 0;
        nightfall = capture != null || Math.Abs(to - nightfall) < .01f ? to : nightfall + (to - nightfall) * .07f;
        batch.End(); BeginArt();
        var place = new Vector2(now.X, now.Y);
        if (nightfall < 1 && Sheet($"Places/{now.Id}-day") is { } day) batch.Draw(day, place, Color.White);
        if (nightfall > 0 && Sheet($"Places/{now.Id}-night") is { } night) batch.Draw(night, place, Color.White * nightfall);
        batch.End(); Begin();
        for (int i = 0; i < 660; i += 4) Box(i, 0, 4, 720, Ink * Math.Clamp((660 - i) / 330f, 0, 1));
        for (int i = 490; i < 720; i += 4) Box(0, i, 1280, 4, Ink * Math.Clamp((i - 490) / 66f, 0, 1));
        Label("Upcoming maps   /   Concept art", 56, 42, Gold);
        Text(land.Name, 53, 94, 5, Paper); Rule(56, 136, 380);
        Label(land.Kind, 56, 164, Gold);
        int y = Wrap(land.About, 56, 194, 360, 1, Paper, 24);
        Label(now.Name, 56, y + 14, Gold); Wrap(now.About, 56, y + 44, 360, 1, Sand, 24);
        Text("Not playable yet. Everything here can still change.", 56, 526, 0, Warn);
        Button(LeavePlaces, "ESC   RETURN"); Button(DayOrNight, moonlit ? "SPACE   BY DAY" : "SPACE   BY NIGHT");
        for (int j = 0; j < sights.Length; j++)
        {
            var r = SightCard(j); bool on = j == sight;
            if (j == 0 || sights[j].Land != sights[j - 1].Land) Label(sights[j].Land.Name, r.X, 562, sights[j].Land == land ? Gold : Fog);
            Box(r.X, r.Y, r.Width, r.Height, Bark);
            if (Sheet("Places/cards") is { } cards)
            {
                batch.Draw(cards, r, new Rectangle(j * r.Width, 0, r.Width, r.Height), on ? Color.White : new Color(205, 205, 205));
                if (nightfall > 0) batch.Draw(cards, r, new Rectangle(j * r.Width, r.Height, r.Width, r.Height), (on ? Color.White : new Color(205, 205, 205)) * nightfall);
            }
            Box(r.X, r.Bottom - 24, r.Width, 24, Ink * .8f);
            Text($"{j + 1}   {sights[j].At.Name}", r.X + 10, r.Bottom - 12, 0, on ? Gold : Paper);
            Border(r, on ? Gold : r.Contains(pointerX, pointerY) ? Sand : Bronze, on ? 2 : 1);
        }
        Text("Arrows, 1 – 6 or click to look around", 56, 704, 0, Fog);
    }
}
