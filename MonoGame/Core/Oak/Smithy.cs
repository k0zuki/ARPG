using System.Globalization;
namespace Skuodas;

// One line of the skill smithy. Every level adds Step to a number of the hero, the same number that the steps of the tree use. Text says what the levels give together, {0} is the sum.
public record Craft(string Id, string Name, string Text, double Step)
{
    public double Sum(int level) => Math.Round(Step * level, 2);
    public string Says(int level) => string.Format(CultureInfo.InvariantCulture, Text, Sum(level));
}
// Prices are in amber, one for each level, the same for every line.
public record Forge(int[] Prices, Craft[] Lines);

// The skill smithy: lasting training of the body for all heroes, paid with the amber that comes home (decision 105). The numbers are in smithy.json.
public static class Smithy
{
    public static readonly Forge Book = Data.Read<Forge>("smithy");
    public static int Top => Book.Prices.Length;
    public static int Level(IReadOnlyDictionary<string, int> levels, string id) => Math.Clamp(levels.GetValueOrDefault(id), 0, Top);
    // The price of the next level. Zero when the line is complete.
    public static int Price(IReadOnlyDictionary<string, int> levels, string id) => Level(levels, id) is var n && n < Top ? Book.Prices[n] : 0;
    // What all levels give the hero of a run.
    public static Dictionary<string, double> Body(IReadOnlyDictionary<string, int> levels) => Book.Lines.ToDictionary(l => l.Id, l => l.Sum(Level(levels, l.Id)));
}
