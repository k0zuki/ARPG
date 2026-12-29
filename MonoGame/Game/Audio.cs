using System.Text.Json;
using Microsoft.Xna.Framework.Audio;
using Crossing;
namespace Velnio;

sealed class Audio : IDisposable
{
    readonly Dictionary<string, SoundEffect> sounds = new();
    readonly List<SoundEffectInstance> playing = new();
    readonly Dictionary<string, SoundEffectInstance> bed = new();
    // How a new sound is played. The tables and the files are made by Tools/sounds.py and Tools/recordings.py.
    // For wind, rain and embers, the volume multiplies what Forest asks for.
    record Effect(int Takes, float Volume, float Gap, float Below = 0);
    readonly Dictionary<string, Effect> effects = new();
    readonly Dictionary<string, (int Take, long At)> heard = new();
    static readonly JsonSerializerOptions Loose = new() { PropertyNameCaseInsensitive = true };
    // The heartbeat starts below this share of full health.
    public float LowHealth => effects.TryGetValue("heartbeat", out var beat) ? beat.Below : 0;
    // The slider of the player, 0 to 1. It lies over the volumes of the table.
    public float Gain = 1;
    public Action<string, float>? Record;
    public bool Enabled { get; private set; } = true;
    public Audio(Func<string, string> path)
    {
        try
        {
            foreach (var key in "impact arc hurt bolt start dash crack drop v0 v1 v2 v3 v4 v5 wind rain embers rumble roar".Split(' '))
            {
                using var f = File.OpenRead(path(key + ".wav"));
                sounds[key] = SoundEffect.FromStream(f);
            }
        }
        catch (Exception ex) { Enabled = false; Console.Error.WriteLine("Audio unavailable: " + ex.Message); }
        if (!Enabled) return;
        Load(path, "Sounds", "sounds.json"); Load(path, "Recordings", "recordings.json");
    }
    // A missing or broken new sound leaves that moment to the older sound, or silent. Everything else still plays.
    void Load(Func<string, string> path, string folder, string table)
    {
        try
        {
            foreach (var (id, effect) in JsonSerializer.Deserialize<Dictionary<string, Effect>>(File.ReadAllText(path(Path.Combine(folder, table))), Loose)!)
            {
                try
                {
                    for (int take = 1; take <= effect.Takes; take++)
                    {
                        using var f = File.OpenRead(path(Path.Combine(folder, $"{id}-{take}.wav")));
                        sounds[$"{id}-{take}"] = SoundEffect.FromStream(f);
                    }
                    effects[id] = effect;
                }
                catch (Exception ex) { Console.Error.WriteLine("Sound missing: " + id + "   /   " + ex.Message); }
            }
        }
        catch (Exception ex) { Console.Error.WriteLine($"{folder} unavailable: " + ex.Message); }
    }
    // Plays a moment of the current game. Takes follow one another, and the same sound keeps a short distance to itself.
    public bool Knows(string id) => effects.ContainsKey(id);
    // How many moments were asked for, also silent ones.
    public int Cued { get; private set; }
    public void Cue(string id)
    {
        Cued++; if (!Enabled) return;
        // Until the sounds of the pages are chosen, a decision keeps its older sound.
        if (id == "menu-choose" && !effects.ContainsKey(id)) id = "choose";
        if (!effects.TryGetValue(id, out var effect))
        {
            if (id == "thunder") Play("rumble", .54f);
            else if (sounds.ContainsKey(id)) Play(id, id == "bolt" ? .13f : .25f);
            return;
        }
        long now = Environment.TickCount64;
        bool again = heard.TryGetValue(id, out var last);
        if (again && now - last.At < effect.Gap * 1000) return;
        int take = again ? last.Take % effect.Takes + 1 : 1;
        heard[id] = (take, now);
        Play($"{id}-{take}", effect.Volume);
    }
    public void Play(string id, float volume = .35f, float pitch = 0)
    {
        if (Record != null) { Record(id, volume); return; }
        if (!Enabled || Gain <= 0) return;
        for (int i = playing.Count - 1; i >= 0; i--)
        {
            var p = playing[i]; if (p.State != SoundState.Stopped) continue;
            p.Dispose(); playing.RemoveAt(i);
        }
        if (playing.Count >= 32) return;
        var a = sounds[id].CreateInstance(); a.Volume = volume * Gain; a.Pitch = pitch; a.Play(); playing.Add(a);
    }
    public void Tick(Arena s)
    {
        if (!Enabled) return;
        int seen = 0;
        foreach (var q in s.Effects)
        {
            int bit = 1 << (int)q.Kind;
            if (q.Born != s.Tick || (seen & bit) != 0) continue;
            seen |= bit;
            switch (q.Kind)
            {
                case Fx.Slam: Play("impact", .46f); break;
                case Fx.Thunder: Play("arc", .28f); break;
                case Fx.Chord: case Fx.Burst: Play("start", .26f); break;
                case Fx.Call:
                case Fx.Answer:
                    int part = (q.Number - 1) % 6;
                    Play("v" + part, .29f);
                    if (s.Level >= 3) Play("v" + ((part + 2) % 6), .14f);
                    if (s.Level >= 6) Play("v" + ((part + 3) % 6), .08f);
                    break;
                case Fx.Crack: case Fx.Fire: Play("crack", .23f); break;
                case Fx.Bolt: Play("bolt", .19f); break;
                case Fx.Rush: Play("dash", .26f); break;
                case Fx.Hurt: if (q.Size > .7f) Play("hurt", .55f); break;
                case Fx.Collect: if (s.Tick % 5 == 1) Play("drop", .12f); break;
            }
        }
        if (s.State != Phase.Fighting) Stop();
    }
    public void Forest(float wind, float rain, float fire)
    {
        if (!Enabled) return;
        void Set(string name, float gain)
        {
            var recording = effects.GetValueOrDefault(name);
            if (recording != null) gain *= recording.Volume;
            if (!bed.TryGetValue(name, out var loop))
            {
                bed[name] = loop = sounds[recording != null ? name + "-1" : name].CreateInstance();
                loop.IsLooped = true; loop.Volume = 0;
            }
            if (loop.State != SoundState.Playing) loop.Play();
            loop.Volume += (Math.Min(1, gain * Gain) - loop.Volume) * .12f;
        }
        Set("wind", wind); Set("rain", rain); Set("embers", fire);
    }
    public void Stop()
    {
        foreach (var loop in bed.Values) { loop.Stop(); loop.Volume = 0; }
        foreach (var a in playing) { a.Stop(); a.Dispose(); }
        playing.Clear();
    }
    public void Dispose() { Stop(); foreach (var a in bed.Values) a.Dispose(); foreach (var s in sounds.Values) s.Dispose(); }
}

