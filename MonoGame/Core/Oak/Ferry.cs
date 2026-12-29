using System.Numerics;
using static Skuodas.Data;
namespace Skuodas;

// The ferryman at Alder Ford. Once in the long fight he calls, waits a minute, and changes one support for another if he is paid.
public sealed partial class Run
{
    public static Vector2 Landing => new(T.Ferry.X, T.Ferry.Y);
    // When the bell rang, -1 before that, and until when he waits.
    public int Bell = -1, FerryUntil;
    public bool Calling => FerryUntil > Tick;
    public bool Trading => Mode == State.Draft && Options.Any(o => o.Kind == "keep");
    Random barter = null!;
    // Every exchange that leaves a legal build: one support comes off, and another that fits this weapon takes its place.
    IEnumerable<(int Slot, int Index, Link Link)> Trades()
    {
        for (int i = 0; i < Slots.Count; i++) for (int j = 0; j < Slots[i].Links.Count; j++)
            {
                var links = Slots[i].Links; string old = links[j];
                foreach (var l in B.Supports)
                {
                    if (l.Id == old || burned.Contains("link:" + l.Id)) continue;
                    links[j] = l.Id; bool ok = Legal(); links[j] = old;
                    if (ok) yield return (i, j, l);
                }
            }
    }
    // Calls when the time and the distance are right, and opens the offer when the hero stands at the landing. True when it has opened.
    bool Board()
    {
        if (!Long || Showcase) return false;
        var f = T.Ferry;
        if (Bell < 0)
        {
            // With nothing to trade or nothing to pay there is no bell. He tries again a second later.
            if (Tick % 60 != 0 || Tick < f.From * 60 || Tick > f.Until * 60 || Amber < f.Price || Dist(P, Landing) > f.Within || !Trades().Any()) return false;
            Bell = Tick; FerryUntil = Tick + f.Wait * 60; barter = new Random(Seed ^ 60317);
            Cue("ferry-bell"); Notify($"A bell at Alder Ford   /   The ferryman waits {f.Wait} seconds"); return false;
        }
        if (Tick == FerryUntil) Notify("The ferryman has pushed off");
        if (!Calling || Dist(P, Landing) > f.Reach) return false;
        if (Amber < f.Price) { if (Tick >= NoticeUntil) Notify($"The ferryman wants {f.Price} amber   /   You have {Amber}"); return false; }
        var pool = Trades().ToArray(); if (pool.Length == 0) return false;
        barter.Shuffle(pool);
        // Two offers, if possible for two different supports of the build.
        List<(int Slot, int Index, Link Link)> picked = [];
        foreach (var t in pool.DistinctBy(t => (t.Slot, t.Index)).OrderBy(t => barter.Next()).Concat(pool))
            if (picked.Count < 2 && picked.All(q => q.Link != t.Link)) picked.Add(t);
        Mode = State.Draft; Options.Clear();
        foreach (var t in picked)
        {
            var links = Slots[t.Slot].Links; string old = links[t.Index];
            links.RemoveAt(t.Index); string excludes = Excludes(t.Slot, t.Link.Id); links.Insert(t.Index, old);
            Options.Add(new("swap", t.Link.Id, t.Slot, t.Link.Name, t.Link.Effect + (Slots[t.Slot].Rank(old) > 1 ? $" It takes over level {Slots[t.Slot].Rank(old)}." : ""), t.Link.Cost, excludes, old));
        }
        Options.Add(new("keep", "", 0, "Keep what you have", "He nods, and pushes off without you.", "No toll."));
        return true;
    }
    void Trade(Option b)
    {
        if (b.Kind == "swap")
        {
            var links = Slots[b.Slot].Links; links[links.IndexOf(b.Old)] = b.Id; Amber -= T.Ferry.Price;
            if (Slots[b.Slot].Raised.Remove(b.Old, out int level)) Slots[b.Slot].Raised[b.Id] = Math.Min(level, Links[b.Id].Top);
            History.Add($"Ferry  {Links[b.Old].Name} for {b.Name}"); Notify($"{Links[b.Old].Name} for {b.Name}");
        }
        FerryUntil = Tick; Options.Clear(); Mode = State.Fight;
    }
}
