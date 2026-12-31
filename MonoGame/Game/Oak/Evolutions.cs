using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Skuodas;
using static Skuodas.Data;
using Vec = System.Numerics.Vector2;
namespace Velnio;

// How the twelve joined weapons look. What they do is in Core/Oak/Works.cs, and nothing here changes it. The sheets come from Tools/evolutions.py,
// their cells, anchors and columns from Assets/Oak/Evolutions/sheets.json. A sheet that is missing is replaced by a plain shape.
// Headings are counted as in the art: east, south-east, south, south-west, west, north-west, north, north-east.
public sealed partial class CrossingGame
{
    record Cells(int[] Tile, int[] Anchor, int Columns);
    record JoinedArt(Dictionary<string, Cells> Sheets, int[][] Tow, int[][] Tips);
    JoinedArt joined = new([], [], []);
    // The beginnings of the sheet names of each weapon.
    static readonly Dictionary<string, string[]> JoinedSheets = new()
    {
        ["mead"] = ["cask", "mead", "bubbles", "spill"], ["more"] = ["more"], ["cuckoo"] = ["cuckoo"], ["wolf"] = ["wolf", "grey"], ["palisade"] = ["palisade"], ["ferry"] = ["boat", "channel"],
        ["wheel"] = ["wheel", "kick"], ["procession"] = ["drummers", "rise", "echo", "breath"], ["aitvaras"] = ["flight", "coil", "aitvaras"], ["sash"] = ["wool", "sash", "parting"], ["net"] = ["net", "towline"], ["plough"] = ["root", "clasp"]
    };
    readonly HashSet<string> unpacked = [];
    // These sheets are large, so they are read only when the weapon is offered. The fight stands still then.
    void Unpack(string id)
    {
        if (!unpacked.Add(id) || !JoinedSheets.TryGetValue(id, out var own)) return;
        foreach (string key in joined.Sheets.Keys) if (own.Any(key.StartsWith)) Sheet("Evolutions/" + key);
        // The threads around the drummers also show the curses of the other spirit weapons.
        if (id is "cuckoo" or "sash") foreach (string key in new[] { "breath-back", "breath-front" }) Sheet("Evolutions/" + key);
    }
    // Wood, iron, straw, wool and water grow dark with the night and the rain like everything else in the forest (152). Fire and spirit light shine by themselves.
    // Which kind of thing a sheet shows, by the beginning of its name. The first that fits counts. How much each kind takes on is in figures.json under "air".
    static readonly (string Name, string Kind)[] Stuff =
    [
        ("boat-", "water"), ("spill", "water"), ("mead", "water"), ("channel", "water"), ("boat", "joined"), ("cask", "joined"), ("more-lure", "joined"), ("cuckoo", "joined"), ("wolf", "joined"),
        ("palisade", "joined"), ("wool", "joined"), ("sash", "joined"), ("parting", "joined"), ("net", "joined"), ("towline", "joined"), ("root", "joined"), ("clasp", "joined"),
        ("grey", "spirit"), ("drummers", "spirit"), ("rise", "spirit"), ("kick-lift", "embers")
    ];
    readonly Dictionary<string, string> stuff = [];
    Color Shaded(string key)
    {
        if (!stuff.TryGetValue(key, out string? kind))
            // The wood of the wheel glows in its own fire. All its other sheets are flames.
            stuff[key] = kind = key == "wheel-burn" || key.StartsWith("wheel-") && (key.EndsWith("-roll") || key.EndsWith("-tip")) ? "embers" : Stuff.FirstOrDefault(v => key.StartsWith(v.Name)).Kind ?? "";
        return kind == "" || oak == null ? Color.White : Dimmed(oak, kind);
    }
    // One cell of a sheet, counted from left to right and then down. False when there is no such picture.
    bool Put(string key, int index, Vec at, bool flip = false, float z = 1, float alpha = 1, Color? tint = null, float angle = 0)
    {
        if (!joined.Sheets.TryGetValue(key, out var c) || Sheet("Evolutions/" + key) is not { } sheet) return false;
        int w = c.Tile[0], h = c.Tile[1];
        batch.Draw(sheet, P(at), new Rectangle(index % c.Columns * w, index / c.Columns * h, w, h), (tint ?? Shaded(key)) * alpha, angle,
            new Vector2(flip ? w - c.Anchor[0] : c.Anchor[0], c.Anchor[1]), z, flip ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0);
        return true;
    }
    static int Heading(Vec d) => (int)MathF.Round(Angle(d) / (MathF.PI / 4)) & 7;
    // The five drawn ways of a wheel or a wolf. The other three are mirrored.
    static (string Way, bool Flip) Drawing(int heading) => heading switch { 0 => ("right", false), 1 => ("down-right", false), 2 => ("down", false), 3 => ("down-right", true), 4 => ("right", true), 5 => ("up-right", true), 6 => ("up", false), _ => ("up-right", false) };
    static readonly string[] KickRows = ["right", "down-right", "down", "up", "up-right"];
    // The frame of something that plays at so many pictures a second.
    static int Film(int ticks, int fps, int frames, bool loop = false) { int i = Math.Max(0, ticks) * fps / 60; return loop ? i % frames : Math.Min(frames - 1, i); }

    // What lies on the ground, under all figures. False for everything that is not from a joined weapon.
    bool Soil(Run s, Skuodas.Area a, Vec at, float fade)
    {
        int age = s.Tick - a.Start; float r = a.Radius * 32;
        switch (a.Kind)
        {
            // Drawn at little more than half its strength, so that everyone's feet stay clear (decision 108).
            case "mead": if (!Put("mead", age / 8 % 8, at, z: r / 96, alpha: .6f * fade)) { Glow(at, r, Ochre * (.4f * fade)); Ring(at, r, Gold * fade, width: 3); } return true;
            case "channel":
                var way = Feet(a.End) - at; float length = way.Length(); var dir = Unit(way.LengthSquared() > 1 ? way : new(1, 0));
                float left = Math.Clamp((a.Until - s.Tick) / 40f, 0, 1);
                var water = joined.Sheets.TryGetValue("channel", out var bed) ? Sheet("Evolutions/channel") : null; int film = Film(s.Tick, 12, 8, true); var shade = Shaded("channel"); const int Slice = 8;
                if (water == null) { Line(at, at + dir * length, Ice * (.3f * left), 2 * r); return true; }
                // Laid in thin slices, so that it runs out softly at both ends and gives way softly to a warning.
                for (float x = 0; x < length; x += Slice)
                {
                    float end = Math.Clamp(Math.Min(x, length - x) / 80, 0, 1), there = Quiet(a.P + (a.End - a.P) * (x / Math.Max(1, length)), 1.5f, .35f); var spot = at + dir * x;
                    if (spot.X < -80 || spot.X > 1360 || spot.Y < -80 || spot.Y > 800) continue;
                    batch.Draw(water, new Vector2(spot.X, spot.Y), new Rectangle(film % bed!.Columns * bed.Tile[0] + (int)x % bed.Tile[0], film / bed.Columns * bed.Tile[1], Slice, bed.Tile[1]), shade * (.85f * left * end * there), Angle(dir), new Vector2(0, bed.Anchor[1]), new Vector2(1.01f, r / 32), SpriteEffects.None, 0);
                }
                return true;
            case "cinders":
                for (int j = 0; j < 3; j++)
                {
                    var spot = at + Dir(a.P.X * 5 + j * 2.1f) * new Vec(r * .55f, r * .4f);
                    Glow(spot, 22, Warn * (.3f * fade)); if (!Put("wheel-coals", Film(s.Tick + j * 17 + (int)a.P.Y * 5, 15, 12, true), spot, z: 1.4f, alpha: fade)) Dot(spot, Warn * fade, 6);
                }
                return true;
            case "altar" when a.C is { Slot.Joined: true }:
                // A bed of embers with a clear edge: whoever stands inside burns. The straw woman or the wheel stands in the middle of it.
                Glow(at, r * 1.15f, Warn * (.5f * fade)); Ring(at, r, Warn * (.75f * fade), 1, 48, width: 2);
                int bits = (int)(r * r / 420);
                for (int j = 0; j < bits; j++)
                {
                    var spot = at + Dir(j * 2.39996f) * (MathF.Sqrt((j + .5f) / bits) * r * .94f); string key = j % 3 == 0 ? "wheel-coals" : "aitvaras-embers";
                    if (!Put(key, Film(s.Tick + j * 13, 12, key == "wheel-coals" ? 12 : 8, true), spot, j % 2 == 0, alpha: fade) && j % 3 == 0) Dot(spot, Warn * fade, 5);
                }
                return true;
        }
        return false;
    }
    // Roots, and the rings that go out from the drummers.
    void Growth(Run s)
    {
        foreach (var w in s.Works)
        {
            if (w.Kind != "root") continue;
            int age = s.Tick - w.Start, left = w.Until - s.Tick; var at = Feet(w.P); if (at.X < -60 || at.X > 1340 || at.Y < -60 || at.Y > 790) continue;
            int frame = left <= 25 ? 32 + Math.Clamp((25 - left) * 12 / 25, 0, 11) : age < 40 ? age / 2 : 20 + Film(age - 40, 21, 12, true);
            if (!Put("root", w.Number % 5 * 44 + frame, at, w.Number % 2 == 0, alpha: Quiet(w.P, .8f))) for (int j = -1; j < 2; j++) Line(at + new Vec(j * 9, 4), at + new Vec(j * 15, -16), Fog, 4);
        }
        foreach (var v in s.Fx)
        {
            if (v.Id == "ash") { Put("wheel-burn", 11, Feet(v.P), alpha: Quiet(v.P, 1.5f) * (1 - (s.Tick - v.Start) / (float)v.Life), tint: Shaded("cask")); continue; }
            // How far the cuckoo's call reaches. It lies on the ground, so whatever stands in front of it covers it.
            if (v.Id == "cuckoo-call")
            {
                float far = Arts["cuckoo"].Radius * 32, part = (s.Tick - v.Start) / (float)v.Life; var bird = Feet(v.P);
                Ring(bird, far * MathF.Sqrt(part), Hues["spirit"] * ((1 - part) * Quiet(v.P, 2)), 1, 48, width: 3); Ring(bird, far, Hues["spirit"] * (.35f * (1 - part)), 1, 48, width: 2); continue;
            }
            if (v.Id != "echo") continue;
            float t = (s.Tick - v.Start) / (float)v.Life, z = v.Size * 2.4f * 32 / 66; var at = Feet(v.P);
            if (!Put("echo", v.Start % 2 * 14 + Math.Min(13, (int)(t * 14)), at, z: z, alpha: Quiet(v.P, 2))) Ring(at, 77 * v.Size * t, Ice * (1 - t), width: 3);
        }
    }

    // The room a picture takes up on the map, in pixels, turned to either side. Every tree that touches it and stands in front of it covers its part of it.
    Rectangle Extent(Vec p, string key, float z = 1)
    {
        var at = p * 32; if (!joined.Sheets.TryGetValue(key, out var c)) return Body(at);
        float half = Math.Max(c.Anchor[0], c.Tile[0] - c.Anchor[0]) * z;
        return new(Round(at.X - half), Round(at.Y - c.Anchor[1] * z), Round(2 * half), Round(c.Tile[1] * z));
    }
    // Whatever stands among the soldiers, each at its own depth. The nearer ones cover the ones behind.
    IEnumerable<(float Y, Vec At, Rectangle Room, Action Draw)> Standing(Run s)
    {
        foreach (var w in s.Works)
        {
            if (w.Kind == "palisade")
            {
                // The row is as wide as its blow. Several drawn rows stand side by side for that, each at its own depth.
                float wide = Arts["palisade"].Width * 32 * s.Width(w.C!.Slot); int rows = Math.Max(1, (int)MathF.Ceiling(wide / 118)); var side = Skuodas.Run.Cross(w.Dir);
                for (int i = 0; i < rows; i++)
                {
                    var off = side * ((i - (rows - 1) / 2f) * (rows == 1 ? 0 : (wide - 110) / (rows - 1))); var spot = w.P + off / 32;
                    yield return (spot.Y - 1, spot, Extent(spot, "palisade-rise"), () => Stakes(s, w, off));
                }
                continue;
            }
            float far = w.Kind == "net" ? -1.1f : w.Kind == "more" ? 1.1f : 0; // The straw woman stands in front of most who crowd around her.
            string size = w.Kind switch { "more" => "more-lure", "wolf" or "grey" => "wolf-run", "ferry" => "boat-wake", "wheel" => "kick-rear", "stake" => "palisade-pin-break", "net" => "net-near", _ => "rise" };
            var room = Extent(w.P, size, w.Kind == "net" ? w.C!.Slot.Skill.Radius * 32 * s.Width(w.C.Slot) / 76 : 1);
            if (w.Kind is not ("root" or "cuckoo" or "aitvaras" or "sash")) yield return (w.P.Y + far, w.P, room, () => Stand(s, w));
            if (w.Kind != "net") continue;
            yield return (w.P.Y + 1.2f, w.P, room, () => Mesh(s, w, "net-near"));
            if (w.Phase == 2) continue;
            // The rope, from the hero's hand to the knot of the net, piece by piece, so that trees and soldiers in between cover their part of it.
            int cell = NetCell(w, s.Tick); float z = w.Phase == 0 ? 1 : w.C!.Slot.Skill.Radius * 32 * s.Width(w.C.Slot) / 76;
            var knot = Feet(w.P) + (joined.Tow.Length > cell ? new Vec(joined.Tow[cell][0], joined.Tow[cell][1]) * z : Vec.Zero); var hand = Feet(s.P) - new Vec(0, 34); var way = knot - hand; float length = way.Length(); var dir = Unit(way);
            for (float x = 0; x < length; x += 32)
            {
                var from = hand + dir * x; var to = hand + dir * Math.Min(length, x + 32); var under = Vec.Lerp(s.P, w.P, x / length); var ground = under * 32;
                yield return (under.Y, under, new Rectangle(Round(ground.X) - 34, Round(ground.Y) - 68, 68, 104), () => { if (!Put("towline", 0, from, alpha: .95f, angle: Angle(dir))) Line(from, to, Sand, 2); });
            }
        }
        foreach (var v in s.Fx)
        {
            if (v.Id is not ("spill" or "depart" or "boat-impact")) continue;
            int age = s.Tick - v.Start; var at = Feet(v.P); float quiet = Quiet(v.P, 1);
            if (v.Id == "spill")
            {
                int cell = Film(age, 30, 18);
                yield return (v.P.Y - 1, v.P, Extent(v.P, "spill-far", v.Size), () => { if (!Put("spill-far", cell, at, z: v.Size, alpha: quiet)) Ring(at, 96 * v.Size * age / v.Life, Gold * (1 - age / (float)v.Life), width: 6); });
                yield return (v.P.Y + 1.5f, v.P, Extent(v.P, "spill-near", v.Size), () => Put("spill-near", cell, at, z: v.Size, alpha: quiet));
            }
            else if (v.Id == "boat-impact") yield return (v.P.Y + .6f, v.P, Extent(v.P, "boat-impact"), () => Put("boat-impact", Heading(Dir(v.Angle)) * 12 + Film(age, 24, 12), at, alpha: quiet));
            else yield return (v.P.Y, v.P, Extent(v.P, "rise"), () => { Put("breath-back", 16 - Film(age, 30, 17), at); Put("rise", (int)v.Size * 5 + Math.Max(0, 4 - age / 6), at, MathF.Cos(v.Angle) < 0, alpha: .85f); });
        }
    }
    // One drawn row of the palisade.
    void Stakes(Run s, Work w, Vec off)
    {
        int age = s.Tick - w.Since, heading = Heading(w.Dir); float quiet = Quiet(w.P, 1); var at = Feet(w.P) + off; var side = Skuodas.Run.Cross(w.Dir);
        bool there = w.Phase switch { 0 => Put("palisade-rise", heading * 7 + Math.Min(6, age * 7 / 8), at, alpha: quiet), 1 => Put("palisade-rush", heading * 12 + Film(s.Tick, 18, 12, true), at, alpha: (w.Again ? .55f : 1) * quiet), _ => Put("palisade-break", heading * 9 + Math.Min(8, age * 9 / 24), at, alpha: quiet) };
        if (!there) for (int j = -2; j <= 2; j++) Line(at + side * (j * 20), at + side * (j * 20) + w.Dir * 40, Sand, 6);
    }
    void Stand(Run s, Work w)
    {
        int tick = s.Tick, age = tick - w.Since, life = tick - w.Start; var at = Feet(w.P); float quiet = Quiet(w.P, 1); int heading = Heading(w.Dir);
        switch (w.Kind)
        {
            case "more":
                Shadow(at / 2); var fire = w.Fire!; bool drawn;
                if (w.Phase == 1) drawn = Put("more-fall", age < 10 ? 0 : age < 20 ? 1 : 2, at, alpha: quiet * Math.Clamp((w.Until - tick) / 30f, 0, 1), tint: Color.Lerp(Color.White, Shaded("more-lure"), Math.Min(1, age / 40f)));
                else if (tick >= fire.Start)
                {
                    Glow(at - new Vec(0, 50), 110, Warn * .55f);
                    drawn = Put("more-standing-fire", Math.Clamp((tick - fire.Start) * 45 / Math.Max(1, fire.Until - fire.Start), 0, 44), at, alpha: quiet, tint: Color.Lerp(Shaded("more-lure"), Color.White, Math.Min(1, (tick - fire.Start) / 20f))); // Her own fire lights her.
                }
                else
                {
                    // She rises, turns to and fro, and in the last moments her hem begins to smoke.
                    int left = fire.Start - tick; drawn = Put("more-lure", left <= 42 ? 7 + Math.Clamp((42 - left) / 6, 0, 6) : life < 30 ? life / 6 : 5 + life / 18 % 2, at, alpha: quiet);
                }
                if (!drawn) { Line(at, at - new Vec(0, 90), Sand, 8); Line(at + new Vec(-40, -62), at + new Vec(40, -62), Sand, 8); }
                break;
            case "wolf": Wolf("wolf", w, at, tick, quiet); break;
            case "grey": Wolf("grey", w, at, tick, .85f * quiet * Math.Clamp(Math.Min(life, w.Until - tick) / 14f, 0, 1)); break;
            case "stake":
                var body = Feet(w.Prey!.P) - new Vec(0, 34);
                // The rest of the row bursts at the first one caught. Then one stake stays in each of them.
                if (life < 20 && s.Works.First(x => x.Kind == "stake" && x.C == w.C) == w && joined.Tips.Length > 0) { var tip = joined.Tips[heading]; Put("palisade-pin-break", heading * 9 + Film(life, 24, 9), body - new Vec(tip[0], tip[1]), alpha: quiet); }
                else if (!Put("palisade-peg", 0, body - new Vec(w.Dir.X < 0 ? -30 : 30, -10), w.Dir.X < 0)) Line(body - w.Dir * 34, body + w.Dir * 20, Sand, 7);
                break;
            case "ferry":
                float seen = quiet * Math.Clamp(Math.Min(life / 10f, (Dist(w.From, w.To) - w.Way) / 2.5f), 0, 1) * (w.Again ? .55f : 1); int phase = heading * 16 + Film(tick, 16, 16, true);
                Put("boat-wake", phase, at, alpha: seen);
                if (!Put("boat", phase, at, alpha: seen)) Line(at - w.Dir * 70, at + w.Dir * 70, Ink * seen, 40);
                Put("boat-bow", phase, at, alpha: seen); break;
            case "wheel": Wheel(w, at, tick, age, heading, quiet); break;
            case "drummer":
                int row = w.Number % 3; bool turned = w.Dir.X < 0;
                if (life < 34) Put("breath-back", Film(life, 30, 17), at, turned);
                // The one whose turn comes next has already raised his stick.
                bool next = w.Number % 2 != w.C!.Slot.Count % 2; int pose = age < 9 ? w.Number % 4 < 2 ? 3 : 4 : age < 18 ? 5 : next ? 1 : 0;
                Glow(at - new Vec(0, 30), 46, Ice * (age < 9 ? .4f : .14f));
                if (life < 30 ? !Put("rise", row * 5 + life / 6, at, turned, alpha: .9f * quiet) : !Put("drummers", row * 6 + pose, at, turned, alpha: .9f * quiet)) { Line(at, at - new Vec(0, 60), Ice * (.6f * quiet), 18); Dot(at - new Vec(6, 40), Paper, 12); }
                if (life < 34) Put("breath-front", Film(life, 30, 17), at, turned);
                break;
            case "net": Mesh(s, w, "net-far"); break;
        }
    }
    void Wolf(string sheet, Work w, Vec at, int tick, float alpha)
    {
        var (way, flip) = Drawing(Heading(w.Dir)); int age = tick - w.Since;
        if (sheet == "wolf") Shadow(at / 2);
        bool drawn;
        if (w.Phase == 2) drawn = Put("wolf-howl", age < 6 ? 0 : age < 12 ? 1 : age < 40 ? 2 : age < 45 ? 3 : 4, at, w.Dir.X < 0, alpha: alpha);
        else if (w.Phase == 1) drawn = Put("wolf-bite", Math.Min(2, age / 4), at, w.Dir.X < 0, alpha: alpha);
        else if (sheet == "wolf" && w.To == w.P) drawn = Put("wolf-howl", 4, at, w.Dir.X < 0, alpha: alpha);
        else drawn = Put(sheet + "-run" + (way == "right" ? "" : "-" + way), ((int)(w.Way * 8 / 3.5f) + w.Number % 8) % 8, at, flip, alpha: alpha);
        if (!drawn) { Line(at - w.Dir * 34 - new Vec(0, 26), at + w.Dir * 34 - new Vec(0, 26), Fog * alpha, 22); Dot(at + w.Dir * 40 - new Vec(4, 38), Paper * alpha, 8); }
    }
    void Wheel(Work w, Vec at, int tick, int age, int heading, float alpha)
    {
        var (way, flip) = Drawing(heading); string own = "wheel-" + way + "-"; bool drawn;
        Glow(at - new Vec(0, 28), 78, Warn * (.45f * alpha * (w.Phase == 1 ? 1 - w.Number / 12f : 1)));
        if (w.Phase == 2)
        {
            int cell = Array.IndexOf(KickRows, way) * 12 + Film(age, 30, 12);
            Put("kick-rear", cell, at, flip, alpha: alpha); drawn = Put("kick-lift", cell, at, flip, alpha: alpha); Put("kick-front", cell, at, flip, alpha: alpha);
        }
        else if (w.Phase == 1 && age < 18)
        {
            int cell = age / 2; Put(own + "under", cell, at, flip, alpha: alpha); drawn = Put(own + "tip", cell, at, flip, alpha: alpha); Put(own + "over", cell, at, flip, alpha: alpha);
            // The slanted ways have no flames of their own for the fall. The flames of the lying wheel come up instead.
            if (way.Contains('-')) Put("wheel-fallen-licks", Film(tick, 20, 12, true), at, alpha: alpha * age / 18f);
        }
        else if (w.Phase == 1)
        {
            // It chars, breaks and sinks into ash. The full flames give way to the low ones, and those die before the end.
            float t = Math.Clamp((age - 18) / (float)Math.Max(1, w.Until - w.Since - 18), 0, 1), full = Math.Clamp((.735f - t) / .65f, 0, 1), low = (1 - full) * Math.Clamp((.915f - t) / .195f, 0, 1); int cell = Film(tick, 20, 12, true);
            void Fire(string layer) { Put("wheel-fallen-" + layer, cell, at, alpha: alpha * full, z: 1.25f); Put("wheel-burn-" + layer, cell, at, alpha: alpha * low, z: 1.25f); }
            Fire("fire"); drawn = Put("wheel-burn", w.Number, at, alpha: alpha, tint: Color.Lerp(Shaded("wheel-burn"), Shaded("cask"), w.Number / 11f)) || Put(own + "tip", 8, at, flip, alpha: alpha); Fire("licks");
        }
        else
        {
            int turn = (int)(w.Way * 32 * 96 / (MathF.Tau * 29)), cell = turn % (way == "right" ? 96 : 12), flame = Film(tick, 20, 12, true);
            // Rolling sideways it wobbles by a point, and its flames with it.
            var lift = at + new Vec(0, way != "right" ? 0 : cell is >= 9 and <= 37 ? 1 : cell is >= 59 and <= 87 ? -1 : 0);
            Put(own + "fire", flame, lift, flip, alpha: alpha); drawn = Put(own + "roll", cell, at, flip, alpha: alpha); Put(own + "licks", flame, lift, flip, alpha: alpha);
        }
        if (!drawn) { Ring(at - new Vec(0, 28), 28, Warn * alpha, w.Phase == 1 ? .4f : 1, 24, width: 7); }
    }
    // Which cell of the net this is: cast, settling, drawn tight, towed, torn.
    static int NetCell(Work w, int tick)
    {
        int age = tick - w.Since, flight = Math.Max(1, Frames(w.C!.Slot.Part("throw")));
        return Heading(w.Dir) * 48 + (w.Phase == 0 ? Math.Min(11, age * 12 / flight) : w.Phase == 2 ? 36 + Film(age, 24, 12) : age < 15 ? 12 + age * 6 / 15 : age < 40 ? 18 + (age - 15) * 10 / 25 : 28 + Film(age - 40, 24, 8, true));
    }
    void Mesh(Run s, Work w, string key)
    {
        var at = Feet(w.P); int cell = NetCell(w, s.Tick); float r = w.C!.Slot.Skill.Radius * 32 * s.Width(w.C.Slot), z = w.Phase == 0 ? 1 : r / 76, quiet = Quiet(w.P, 2, .6f); bool far = key == "net-far";
        if (!Put(key, cell, at, z: z, alpha: quiet) && far) Ring(at, r, Sand, .6f, 24, width: 2);
    }

    // What flies above everyone's heads.
    IEnumerable<(float Y, Action Draw)> Soaring(Run s)
    {
        foreach (var w in s.Works)
        {
            if (w.Kind == "cuckoo") yield return (w.P.Y + .5f, () =>
            {
                var at = Feet(w.P); batch.Draw(halo, new Rectangle((int)at.X - 12, (int)at.Y - 4, 24, 8), Color.Black * .6f);
                bool called = s.Tick - w.Since is < 14 or >= 24 and < 38; Glow(at - new Vec(0, 46), called ? 60 : 34, Ice * (called ? .6f : .3f));
                int[] beat = [0, 0, 1, 2, 3, 4, 4, 5, 2, 1, 0];
                if (!Put("cuckoo", beat[s.Tick / 3 % beat.Length], at - new Vec(0, 46), w.Dir.X < 0)) Diamond(at - new Vec(0, 46), 12, Ice, 5);
            });
            if (w.Kind == "aitvaras") yield return (w.P.Y, () =>
            {
                var at = Feet(w.P) - new Vec(0, 26); int h = Heading(w.Dir), age = s.Tick - w.Since; string half = h < 4 ? "-a" : "-b"; float quiet = Quiet(w.P, 1, .6f);
                Glow(at, 95, Warn * (.6f * quiet)); bool turning = w.Phase is 0 or 2;
                bool drawn = turning && w.Phase == 2 ? Put("coil" + half, h % 4 * 24 + Math.Min(23, age * 24 / 16), at, alpha: quiet) : Put("flight" + half, h % 4 * 16 + Film(s.Tick, 20, 16, true), at, alpha: quiet * (w.Phase == 0 ? age / 14f : 1));
                if (!drawn) { Line(at - w.Dir * 80, at, Warn, 14); Dot(at - new Vec(8, 8), Gold, 16); }
            });
            if (w.Kind == "sash") foreach (var piece in Sash(s, w)) yield return piece;
        }
    }
    // Piece by piece, because one end may hang behind a tree and the other in front of it.
    IEnumerable<(float Y, Action Draw)> Sash(Run s, Work w)
    {
        var hand = Feet(s.P) - new Vec(0, 36); var there = Feet(w.P) - new Vec(0, 34); int age = s.Tick - w.Since;
        // Snapped, its loose end runs back to the hand, wherever the hero has walked meanwhile.
        float part = w.Phase == 1 ? age / 28f : 0; var end = Vec.Lerp(there, hand, part * .9f);
        var way = end - hand; float length = way.Length(); if (length < 6) yield break; var last = Vec.Lerp(w.P, s.P, part * .9f);
        float ready = Math.Clamp((s.Tick - w.Start) / (float)Math.Max(1, w.Until - w.Start), 0, 1), slack = w.Phase == 1 ? 0 : 60 * (1 - ready) * (1 - ready) * Math.Min(1, length / 200), alpha = w.Phase == 1 ? 1 - part * .5f : 1;
        // It hangs in a curve and is pulled straight before it snaps.
        Vec Hang(float u) => hand + way * u + new Vec(0, slack * 4 * u * (1 - u));
        if (!joined.Sheets.TryGetValue("wool", out var c) || Sheet("Evolutions/wool") is not { } wool) { yield return (last.Y, () => { for (int j = 0; j < 12; j++) Line(Hang(j / 12f), Hang((j + 1) / 12f), Warn * alpha, 7); }); yield break; }
        int n = Math.Max(1, (int)MathF.Round(length / 16)); float twist = (s.Tick - w.Start) / 70f % 1.6f - .3f; var shade = Shaded("wool");
        for (int j = 0; j < n; j++)
        {
            Vec a = Hang(j / (float)n), b = Hang((j + 1f) / n); var step = b - a; float u = (j + .5f) / n;
            // Half a turn travels along the band.
            int cell = slack < 1 ? 0 : (int)(Math.Clamp((u - twist) / .3f, 0, 1) * 12);
            var strip = new Rectangle(cell % c.Columns * 48 + j % 3 * 16, cell / c.Columns * c.Tile[1], 16, c.Tile[1]);
            yield return (s.P.Y + (last.Y - s.P.Y) * u, () => batch.Draw(wool, P(a), strip, shade * alpha, Angle(step), new Vector2(0, c.Anchor[1]), new Vector2(step.Length() / 16 + .04f, 1.35f), SpriteEffects.None, 0));
        }
        yield return (last.Y, () => { if (w.Phase == 0) Put("sash-fringes", Film(s.Tick, 12, 12, true), there, way.X < 0); else Put("parting", Heading(w.Dir) * 14 + Math.Min(13, age / 2), end); });
    }

    // What joined weapons do to a soldier, before and behind his figure.
    void Clasped(Run s, Soldier e, Vec q, bool front)
    {
        if (e.Mired <= s.Tick || !s.Slots.Any(a => a.Id == "plough")) return;
        Put(front ? "clasp-front" : "clasp-rear", 12 + Film(s.Tick + e.Id * 7, 24, 12, true), q, e.Left, alpha: Quiet(e.P));
    }
    static readonly Dictionary<string, Color> Hues = new() { ["fire"] = new(255, 128, 52), ["cold"] = new(140, 205, 255), ["lightning"] = new(190, 205, 255), ["spirit"] = new(140, 235, 215), ["poison"] = new(165, 225, 95), ["wet"] = new(120, 175, 225) };
    // The element of a joined weapon colours him for three seconds, and his body shows it twice as strongly as for any other weapon.
    Color Coloured(Run s, Soldier e, Color plain)
    {
        if (e.Lit <= s.Tick || !Hues.TryGetValue(e.Element, out var hue)) return plain;
        float left = Math.Min(1, (e.Lit - s.Tick) / 40f), beat = e.Element == "lightning" ? (s.Tick + e.Id * 5) % 11 < 4 ? .9f : .25f : (e.Element == "spirit" ? .62f : .5f) + .15f * Sin((s.Tick + e.Id * 9) * .2f);
        return Color.Lerp(plain, hue, left * beat);
    }
    // In a crowd the lights of all of them would melt into one pale cloud, so each shines less.
    int shining, counted = -1;
    float Among(Run s)
    {
        if (counted != s.Tick) { counted = s.Tick; shining = s.Mobs.Count(e => e.Lit > s.Tick || e.Burn > s.Tick); }
        return Math.Min(1, 4f / Math.Max(1, shining));
    }
    void Kindled(Run s, Soldier e, Vec q, bool left, float yield, bool behind)
    {
        if (e.Lit <= s.Tick || !Hues.TryGetValue(e.Element, out var hue)) return;
        float fade = Math.Min(1, (e.Lit - s.Tick) / 40f) * (1 - .6f * yield); int tick = s.Tick + e.Id * 11, side = left ? -1 : 1;
        var middle = q - new Vec(0, 38); if (behind) Glow(middle, e.Elite ? 74 : 56, hue * ((e.Element == "lightning" ? tick % 11 < 4 ? .8f : .3f : .6f) * fade * Among(s)));
        void Flames(string key, Vec at, float z, float alpha, bool flip)
        {
            if (!Drawn(key)) return;
            var a = figures.Effects[key]; int w = a.Tile[0];
            batch.Draw(Sheet("Effects/" + key)!, P(at), new Rectangle(Turn(key, tick + (behind ? 17 : 0)) * w, 0, w, a.Tile[1]), Color.White * alpha, 0, new Vector2(flip ? w - a.Anchor[0] : a.Anchor[0], a.Anchor[1]), z, flip ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0);
        }
        float size = e.Boss ? 1.9f : e.Elite ? 1.7f : 1.45f;
        // The fire of Aitvaras lies on nobody but the men he passed, so it leaps up on them as he goes by.
        if (e.Element == "fire" && e.Wound?.Id == "aitvaras") size *= 1.15f + .4f * Math.Clamp((e.Lit - s.Tick - 140) / 40f, 0, 1);
        switch (e.Element)
        {
            case "fire" when e.Burn > s.Tick: if (behind) Flames("body-fire", q + new Vec(0, 2), size * 1.2f, fade, !left); else Flames("body-fire", q, size, fade, left); break;
            case "cold": Flames("body-cold", q, behind ? size * 1.15f : size, fade, behind ? !left : left); break;
            case "lightning":
                if (behind) { Flames("body-lightning", q, size, fade, !left); break; }
                for (int j = 0; j < 2 && Drawn("arc"); j++) { var a = q + Dir(tick / 6 * 2.4f + j * 3) * new Vec(20, 8) - new Vec(0, 8); var b = q + Dir(tick / 6 * 1.7f + j * 2) * new Vec(16, 8) - new Vec(0, 66); Bolt(a, b, tick, fade * (tick % 6 < 4 ? 1 : .3f)); }
                break;
            case "spirit":
                Put(behind ? "breath-back" : "breath-front", Film(tick, 24, 17, true), q + new Vec(0, 4), left, z: 1.4f, alpha: fade);
                // Pale threads that wind up around him, half of them behind his back.
                for (int j = 0, many = (int)(14 * Math.Max(.35f, Among(s))); j < many; j++)
                {
                    float t = (tick / 70f + j / (float)many) % 1, turn = tick * .09f + t * 9; if (Sin(turn) < 0 != behind) continue;
                    var a = q + new Vec(24 * MathF.Cos(turn), -4 - 72 * t + 5 * Sin(turn)); Dot(a, hue * (fade * Math.Min(1, 3 * (1 - t))), 5); Dot(a + new Vec(0, 5), hue * (.5f * fade * (1 - t)), 3);
                }
                break;
            case "poison":
                Flames("body-poison", q, size, fade, behind ? !left : left);
                if (!behind) for (int j = 0; j < 5; j++) { float t = (tick / 50f + j * .21f) % 1; Dot(q + new Vec(((j * 13 + e.Id * 7) % 34 - 17) + 3 * Sin(t * 9 + j), -10 - 66 * t), hue * (fade * (1 - t)), j % 2 == 0 ? 6 : 4); }
                break;
            case "wet":
                if (!behind) for (int j = 0; j < 7; j++) { float t = (tick / 26f + j * .15f) % 1; var a = q + new Vec((j * 11 + e.Id * 5) % 36 - 18, -62 + 58 * t); Line(a, a + new Vec(0, 9), hue * (fade * (1 - t * .5f)), 3); }
                break;
        }
    }
    // Drink and the notches of the cuckoo, over his head.
    void Tallies(Run s, Soldier e, Vec q, int bar)
    {
        if (e.Drunk > s.Tick && !Put("bubbles", Film(s.Tick + e.Id * 9, 8, 4, true), new(q.X + (e.Left ? -10 : 10), q.Y + bar + 22), z: 1)) Ring(new(q.X, q.Y + bar + 10), 9, Gold, .5f, 12, width: 2);
        for (int j = 0; j < e.Notches; j++) Line(new(q.X - 4 * e.Notches + 8 * j + 1, q.Y + bar - 16), new(q.X - 4 * e.Notches + 8 * j + 5, q.Y + bar - 7), Hues["spirit"], 3);
    }
    // Short pictures of the joined weapons that belong neither to the ground nor among the figures. True when this was one of them.
    bool Novel(Skuodas.Effect v, Vec p, float t)
    {
        switch (v.Id)
        {
            case "cuckoo-call" or "ash" or "spill" or "echo" or "depart" or "boat-impact" or "notch": return true;
        }
        return false;
    }
}
