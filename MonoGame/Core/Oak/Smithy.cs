using System.Globalization;
namespace Skuodas;

// One line of the skill smithy. Every level adds Step to a number of the hero, the same number that the steps of the tree use, or one that Choices.cs asks for.
// Text says what the levels give together, {0} is the sum. One is the text for a sum of one. From: where a line begins that counts down.
// Page 0 trains the body, page 1 the player's choices. Prices, if the line has its own.
public record Craft(string Id, string Name, string Text, double Step, int Page = 0, string About = "", string? One = null, double From = 0, int[]? Prices = null)
{
    public double Sum(int level) => level == 0 ? 0 : Math.Round(From + Step * level, 2);
    public string Says(int level) => Sum(level) == 1 && One != null ? One : string.Format(CultureInfo.InvariantCulture, Text, Sum(level));
    // What each level costs in amber.
    public int[] Costs => Prices ?? Smithy.Book.Prices;
    public int Top => Costs.Length;
}
public record Forge(string[] Pages, int[] Prices, Craft[] Lines);

// The skill smithy: lasting training for all heroes, paid with the amber that comes home (decisions 105 and 113). The numbers are in smithy.json.
public static class Smithy
{
    public static readonly Forge Book = Data.Read<Forge>("smithy");
    static Craft Line(string id) => Book.Lines.Single(l => l.Id == id);
    public static int Level(IReadOnlyDictionary<string, int> levels, string id) => Math.Clamp(levels.GetValueOrDefault(id), 0, Line(id).Top);
    // The price of the next level. Zero when the line is complete.
    public static int Price(IReadOnlyDictionary<string, int> levels, string id) => Level(levels, id) is var n && n < Line(id).Top ? Line(id).Costs[n] : 0;
    // All the amber that lies in these levels. It can be taken back at any time.
    public static int Paid(IReadOnlyDictionary<string, int> levels) => Book.Lines.Sum(l => l.Costs.Take(Level(levels, l.Id)).Sum());
    // What all levels give the hero of a run.
    public static Dictionary<string, double> Body(IReadOnlyDictionary<string, int> levels) => Book.Lines.ToDictionary(l => l.Id, l => l.Sum(Level(levels, l.Id)));
}
