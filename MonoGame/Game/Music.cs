using System.Text.Json;
using Microsoft.Xna.Framework.Media;
namespace Velnio;

// The music. One piece plays at a time. When the scene changes it fades out, and the next one fades in after a pause.
// Which pieces belong to a scene, and every loudness and time in seconds, is in Assets/Music/music.json. The files are made by Tools/music.py.
sealed class Music : IDisposable
{
    public record Piece(string Name, string By, float Volume = 1);
    // Paused, Choosing and Hushed are shares of the usual loudness. Between is the pause between two pieces, AfterFight the one before the result screen's piece.
    record Score(float Volume, float Paused, float Choosing, float Hushed, float FadeOut, float FadeIn, float Between, float AfterFight, Dictionary<string, string[]> Scenes, Dictionary<string, Piece> Pieces);
    static readonly JsonSerializerOptions Loose = new() { PropertyNameCaseInsensitive = true };
    const float Step = 1f / 60;
    readonly Score? score;
    readonly Dictionary<string, Song> songs = new();
    readonly Dictionary<string, int> turn = new(); // Where each scene is in its list. A new day continues with the next piece.
    // The slider of the player, 0 to 1. It lies over every loudness of the table.
    public float Gain = 1;
    string scene = "", current = "";
    float fade, share = 1, wait;
    // The piece that is playing now, for its credit on the title screen.
    public Piece? Playing => current == "" ? null : score!.Pieces[current];
    // A missing or broken piece is left out. The game plays on without it.
    public Music(Func<string, string> path)
    {
        try
        {
            score = JsonSerializer.Deserialize<Score>(File.ReadAllText(path(Path.Combine("Music", "music.json"))), Loose)!;
            foreach (string id in score.Pieces.Keys)
            {
                try { songs[id] = Song.FromUri(id, new Uri(path(Path.Combine("Music", id + ".ogg")))); }
                catch (Exception ex) { Console.Error.WriteLine("Music missing: " + id + "   /   " + ex.Message); }
            }
        }
        catch (Exception ex) { score = null; Console.Error.WriteLine("Music unavailable: " + ex.Message); }
    }
    // Called 60 times a second. An empty scene is silence. "silent" holds the piece where it is, for a muted game or a window in the background.
    public void Tick(string wanted, bool silent, bool paused = false, bool choosing = false, bool hushed = false)
    {
        if (score == null || songs.Count == 0) return;
        try
        {
            if (silent) { if (MediaPlayer.State == MediaState.Playing) MediaPlayer.Pause(); return; }
            if (MediaPlayer.State == MediaState.Paused) MediaPlayer.Resume();
            if (current != "" && MediaPlayer.State == MediaState.Stopped) { current = ""; wait = score.Between; }
            if (wanted != scene)
            {
                scene = wanted; wait = wanted is "won" or "lost" ? score.AfterFight : 0;
            }
            if (current != "" && !Belongs(current))
            {
                fade -= Step / score.FadeOut;
                if (fade <= 0) { MediaPlayer.Stop(); current = ""; }
            }
            else if (current != "") fade = Math.Min(1, fade + Step / score.FadeIn);
            else if ((wait -= Step) <= 0) Next();
            if (current == "") return;
            float goal = hushed ? score.Hushed : paused ? score.Paused : choosing ? score.Choosing : 1;
            share += (goal - share) * .04f;
            MediaPlayer.Volume = Math.Clamp(score.Volume * score.Pieces[current].Volume * Math.Max(0, fade) * share * Gain, 0, 1);
        }
        catch (Exception ex) { songs.Clear(); current = ""; Console.Error.WriteLine("Music stopped: " + ex.Message); }
    }
    string[] List => score!.Scenes.TryGetValue(scene, out var list) ? list : [];
    bool Belongs(string id) => Array.IndexOf(List, id) >= 0;
    void Next()
    {
        var list = List.Where(songs.ContainsKey).ToArray(); if (list.Length == 0) return;
        int n = turn.GetValueOrDefault(scene); turn[scene] = n + 1;
        current = list[n % list.Length]; fade = 0;
        MediaPlayer.Volume = 0; MediaPlayer.IsRepeating = false; MediaPlayer.Play(songs[current]);
    }
    public void Dispose()
    {
        try { MediaPlayer.Stop(); foreach (var song in songs.Values) song.Dispose(); }
        catch (Exception ex) { Console.Error.WriteLine("Music did not close: " + ex.Message); }
        songs.Clear(); current = "";
    }
}
