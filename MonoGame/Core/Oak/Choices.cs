using static Skuodas.Data;
namespace Skuodas;

// What the second page of the skill smithy gives: more say in what is offered (decision 113). Without training nothing here changes a run.
public sealed partial class Run
{
    // How often each can still be used in this run.
    public int Redraws { get; private set; }
    public int Burns { get; private set; }
    public int Keeps { get; private set; }
    public int Words { get; private set; }
    // The amber he began with. What is left of it does not come home.
    public int Purse { get; private set; }
    // The weapon ordered in the smithy, and from which visit on the marshal brings it. Zero if none is ordered.
    readonly string ordered;
    int orderedFrom;
    // The card set aside for the next choice, and the one that came from the last.
    public Option? Aside { get; private set; }
    public Option? Saved { get; private set; }
    // The choice of supports before the first enemy comes: still to come, and on the table now.
    bool gift, opening;
    readonly HashSet<string> burned = [];
    static string Card(Option o) => o.Kind + ":" + o.Id;

    void Pack()
    {
        Redraws = Round(Learned("redraw")); Burns = Round(Learned("burn")); Keeps = Round(Learned("keep")); Words = Round(Learned("word"));
        orderedFrom = Round(Learned("order")); gift = Learned("gift") > 0; Amber = Purse = Round(Learned("purse"));
    }
    bool Loose(int i) => Mode == State.Draft && !Arming && !Trading && i >= 0 && i < Options.Count && Options[i].Kind is "link" or "rise" or "trait";
    public bool CanBurn(int i) => Burns > 0 && Loose(i);
    public bool CanKeep(int i) => Loose(i) && (Aside == Options[i] || Aside == null && Keeps > 0);
    // Another card takes the place of the one thrown away, the others stay.
    public void Burn(int i)
    {
        if (!CanBurn(i)) return;
        var gone = Options[i]; var rest = Options.Where((_, j) => j != i).ToList();
        if (Aside == gone) { Aside = null; Keeps++; }
        if (Saved == gone) Saved = null;
        Burns--; burned.Add(Card(gone)); Deal(true);
        var next = Options.FirstOrDefault(o => rest.All(r => Card(r) != Card(o)));
        Options.Clear(); Options.AddRange(rest); if (next != null) Options.Insert(i, next);
    }
    // Setting the same card aside again puts it back.
    public void Keep(int i)
    {
        if (!CanKeep(i)) return;
        if (Aside != null) { Aside = null; Keeps++; } else { Aside = Options[i]; Keeps--; }
    }
    // Whether the card still makes sense, with its present numbers. A support may have found another place since, or have grown.
    Option? Fresh(Option o) => o.Kind switch
    {
        "link" when Fits(o.Slot, o.Id) => o with { Excludes = Excludes(o.Slot, o.Id) },
        "rise" when Slots[o.Slot].Has(o.Id) && !Slots[o.Slot].Grown(o.Id) => Growth(o.Slot, o.Id),
        "trait" when T.Training.Single(t => t.Id == o.Id) is var t && (t.Most == 0 || Stock(t.Id) < t.Most) => o,
        _ => null
    };
    // The card set aside takes the last place at the next choice, and stays there when the others are redrawn.
    void Bring(bool shuffle)
    {
        if (!shuffle) { Saved = Aside; Aside = null; }
        if (Saved == null) return;
        Saved = Fresh(Saved); if (Saved == null) return;
        int at = Options.FindIndex(o => Card(o) == Card(Saved)); if (at < 0) at = Options.Count - 1;
        Options[at] = Saved;
    }
    // Three supports for the weapon he starts with.
    void Present()
    {
        Mode = State.Draft; Options.Clear(); opening = true;
        foreach (var l in B.Supports.Where(l => Fits(0, l.Id) && !burned.Contains("link:" + l.Id)).OrderBy(_ => draft.Next()).Take(3))
            Options.Add(new("link", l.Id, 0, l.Name, l.Effect, l.Cost, Excludes(0, l.Id)));
    }
    // What the marshal left is drawn again. What lay there comes last, so with enough others all three are new.
    public bool CanWord => Arming && !Offering && Words > 0 && (Slots.Count < 4 || Slots.Count(s => !s.Full) > Options.Count);
    public void Word()
    {
        if (!CanWord) return;
        Words--; Arm(Options.Select(Card).ToHashSet());
    }
    bool Promised(string weapon) => weapon == ordered && orderedFrom > 0 && Bearers >= orderedFrom;
}
