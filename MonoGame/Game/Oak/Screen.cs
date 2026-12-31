using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Graphics;
using Skuodas;
using static Skuodas.Data;
using Vec = System.Numerics.Vector2;
namespace Velnio;

public sealed partial class CrossingGame
{
    void Meter(int x, int y, int w, int h, float ratio, Color col)
    {
        Box(x, y, w, h, Ink); Box(x + 2, y + 2, Round((w - 4) * Math.Clamp(ratio, 0, 1)), h - 4, col); Border(new(x, y, w, h), Bronze);
    }
    void DisplayRun(Run s)
    {
        foreach (var f in s.Fx) if (f.Text != "")
            {
                var at = Screen(f.P) * 2; float age = (s.Tick - f.Start) / (float)f.Life;
                int x = (int)at.X, y = (int)at.Y - 70 - (int)(age * 42); float fade = Math.Min(1, 3 - 3 * age);
                int face = f.Id == "number" ? 0 : 2;
                // The strip from the hero's head to the ring at his feet belongs to him. Damage he deals is written beside it.
                if (f.Id == "number")
                {
                    var hero = Screen(s.P) * 2; int clear = 30 + Width(f.Text, 0, 1) / 2;
                    if (at.Y - 112 < hero.Y + 16 && at.Y - 70 > hero.Y - 96 && Math.Abs(at.X - hero.X) < clear) x = (int)hero.X + (at.X < hero.X ? -clear : clear);
                }
                Text(f.Text, x + 1, y + 2, face, Ink * fade, 1); Text(f.Text, x, y, face, (f.Id == "hurt" ? Warn : f.Id == "heal" ? Green : Paper) * fade, 1);
            }
        Box(19, 17, 313, 80, Ink * .9f); Box(19, 17, 3, 80, Gold);
        Text(s.Hero.Name, 34, 36, Width(s.Hero.Name, 2) > 190 ? 0 : 2, Paper);
        Text($"{s.Hp} / {s.MaxHp}", 317, 36, 0, Paper, 2);
        Meter(34, 54, 283, 14, s.Hp / (float)s.MaxHp, Red);
        Text("LV " + s.Level, 34, 81, 0, Gold);
        string xp = $"{s.Xp} / {s.Need}"; Meter(103, 76, Math.Min(80, 140 - Width(xp, 0)), 10, s.Xp / (float)s.Need, Green); Text(xp, 251, 81, 0, Sand, 2);
        Purse(0, new(91, 90)); Purse(1, new(268, 89)); Text(s.Amber.ToString(), 317, 81, 0, Gold, 2);
        Box(532, 14, 216, 72, Ink * .87f);
        Text(Clock(Math.Max(0, s.TimeLeft) + 59), 640, 39, 3, Paper, 1);
        Label(Site(s.SiteIndex), 640, 68, Gold, 1);
        Box(977, 17, 284, 80, Ink * .88f); Box(1258, 17, 3, 80, Bronze);
        string sky = s.Night ? "Night" : s.Hour >= 17 ? "Dusk" : s.Hour < 8 ? "Dawn" : "Day";
        Label($"{(int)s.Hour:00}:{(int)(s.Hour % 1 * 60):00}    {sky}   /   " + (s.Rain ? "Rain" : "Clear"), 1118, 36, Ice, 1);
        string bonus = (s.Sun > 0 ? $"Fire +{s.Sky("fire"):0.#}%   " : "") + (s.Sun < 1 ? $"Spirit +{s.Sky("spirit"):0.#}%" : "");
        Text(bonus.Trim(), 1118, 60, 0, Paper, 1);
        Text(s.Rain ? "Cold and lightning +10%" : $"{s.Kills} slain   ·   " + (s.Long ? $"Wave {s.Wave} / {Skuodas.Run.AllWaves}" : $"Patrol {s.WaveIndex} / {s.Arrivals.Length}"), 1118, 82, 0, Sand, 1);
        string status = s.Quarry != null ? "Giltinė    " + Clock(s.RescueUntil - s.Tick) : s.Sick > s.Tick ? "Sickness" : s.Nightmare > s.Tick ? "Nightmare" : s.Slow > s.Tick ? "Slowed" : s.Shield > 0 ? "Shield  +" + s.Shield :
            s.Is("rider") && s.Momentum >= (s.Mastery == 0 ? 4 : 6) ? "Thrust primed" : s.Is("priest") ? "Auka   " + s.Auka + (People["priest"].Steps!.FirstOrDefault(x => x.At > s.Auka) is { } next ? " / " + next.At : "") : s.Is("seer") ? "Omen   " + s.Primary % 5 + " / 5" : s.CanEat ? "E   Eat bread" : "";
        if (status != "") { Box(20, 101, 222, 31, Ink * .83f); Label(status, 34, 117, Gold); }
        for (int i = 0; i < s.Slots.Count; i++)
        {
            int x = 22 + 64 * i; var slot = s.Slots[i];
            Box(x, 640, 56, 59, Ink * .9f); Border(new(x, 640, 56, 59), Bronze); TileIcon(slot.Id, x + 6, 641, 44);
            if (slot.Level > 1 && !slot.Joined) { Box(x + 40, 641, 15, 16, Ink * .9f); Text(slot.Level.ToString(), x + 47, 649, 0, Gold, 1); }
            for (int j = 0; j < slot.Links.Count; j++) Diamond(new(x + 8 + j * 10, 685), 2 + slot.Rank(slot.Links[j]), Gold);
            Meter(x + 3, 691, 50, 6, s.Ready(slot), slot.Joined ? Gold : Green);
        }
        int cx = 33 + 64 * s.Slots.Count;
        Box(cx, 654, 170, 44, Ink * .88f);
        Text(s.Dash > s.Tick ? $"Dash    {(s.Dash - s.Tick) / 60f:0.0} s" : "Space    Break Away", cx + 85, 670, 0, s.Dash > s.Tick ? Sand : Paper, 1);
        Meter(cx + 10, 684, 150, 8, 1 - (s.Dash - s.Tick) / (float)s.DashWait, Teal);
        string tip = s.NoticeUntil > s.Tick ? s.Notice : s.Tick < 680 ? "Walk through pots and barrels to break them" : s.Tick < 1000 ? "Acorns give XP. Amber buys redraws. What is left pays for the skill smithy." : s.Tick is > 1200 and < 1560 && !s.Showcase ? "Slay the marshal under the large gold mark for a choice of three weapons." : "";
        if (tip != "" && s.Mode == State.Fight)
        {
            int w = Width(tip, 0) + 44;
            Box(640 - w / 2, 589, w, 34, Ink * .85f);
            Text(tip, 640, 606, 0, Paper, 1);
        }
        FerrySign(s); WeaponSign(s);
        // A harder stage of the long fight announces itself for four seconds.
        if (s.Long && s.Mode == State.Fight && s.Stage.From > 0 && s.Tick - s.Stage.From * 60 is >= 0 and < 240 and var shown)
        {
            float a = Math.Clamp(Math.Min(shown / 20f, (240 - shown) / 40f), 0, 1);
            Text(s.Stage.Name, 640, 136, 3, Gold * a, 1); Label("Stronger from now on", 640, 166, Paper * a, 1);
        }
        if (!overview)
        {
            Box(972, 656, 288, 40, Ink * .84f);
            // Under the pause and the choices the same corner belongs to other buttons.
            if (s.Mode == State.Fight && !pausedOak) Hints(1116, 676, 1, ("Tab   Map", Keys.Tab), ("V   Edges", Keys.V), ("P   Build", Keys.P));
        }
        else { MapPanel(s); if (chart && s.Mode == State.Fight && !pausedOak) spots.Add((new(803, 347, 464, 350), Keys.Tab)); }
        if (pausedOak) PauseOak(s); else if (s.Mode == State.Draft) Draft(s); else if (s.Mode != State.Fight && !Falling(s)) Debrief(s);
    }
    void MapPanel(Run s)
    {
        var r = new Rectangle(820, 390, 430, 290);
        // ChatGPT's map: a sheet of birch bark around it, the seven places inked in, and one sign for each kind of mark. The plain map stands in for it.
        var marks = Sheet("Chart/marks"); bool drawn = false;
        if (marks != null && Sheet("Chart/sheet") is { } sheet && Sheet("Chart/map") is { } chart)
        {
            drawn = true; batch.Draw(sheet, new Vector2(803, 347), Color.White); batch.Draw(chart, r, Color.White);
        }
        else { Box(813, 383, 444, 304, Ink * .93f); batch.Draw(mapTexture, r, Color.White * .92f); Border(r, Bronze); }
        Vec Marker(Vec p) => new(r.Left + 2.15f * (p.X + .5f), r.Top + 2.15f * (p.Y + .5f));
        // The cells of the marks: hero, soldier, box, marshal, weapon, ferryman.
        void Sign(int cell, Vec at) => batch.Draw(marks, new Rectangle((int)MathF.Round(at.X) - 8, (int)MathF.Round(at.Y) - 8, 16, 16), new Rectangle(cell * 16, 0, 16, 16), Color.White);
        if (!drawn) for (int j = 0; j < Map.Sites.Length; j++) Diamond(Marker(Pos(j)), 5, Gold);
        foreach (var c in s.Caches) if (drawn) Sign(2, Marker(c.P)); else Dot(Marker(c.P), Sand, 3);
        foreach (var e in s.Mobs) if (drawn) Sign(1, Marker(e.P)); else Dot(Marker(e.P), Red, 4);
        foreach (var e in s.Mobs) if (e.Bearer) { if (drawn) Sign(3, Marker(e.P)); else Diamond(Marker(e.P), 6, Gold, 2); }
        foreach (var d in s.Drops) if (d.Weapon) { Ring(Marker(d.P), 11 + 2 * Sin(clock * .1f), Gold, 1, 24, width: 2); if (drawn) Sign(4, Marker(d.P)); else Diamond(Marker(d.P), 5, Green, 2); }
        if (s.Calling) { if (drawn) Sign(5, new(r.Left + 68, r.Top + 154)); else Diamond(Marker(Skuodas.Run.Landing), 8, Ochre, 3); }
        if (drawn) Sign(0, Marker(s.P)); else Diamond(Marker(s.P), 8, Paper, 3);
        if (!drawn) { Box(813, 347, 444, 36, Ink * .9f); Text("Sand dots   Caches     /     Gold   Marshal     /     Green   Weapons", 1035, 365, 0, Sand, 1); return; }
        (int Cell, string Name)[] legend = [(3, "Marshal"), (4, "Weapon"), (2, "Box"), (5, "Ferryman")];
        for (int j = 0, x = 838; j < legend.Length; x += 38 + Width(legend[j].Name, 0) + 24, j++) { Sign(legend[j].Cell, new(x, 369)); Text(legend[j].Name, x + 14, 369, 0, Sand); }
    }
    static string Rank(Run s, string id)
    {
        int next = s.TrainingRanks.GetValueOrDefault(id) + 1, most = T.Training.Single(t => t.Id == id).Most;
        return most == 0 ? $"Rank {next}" : $"{next} of {most}";
    }
    void Draft(Run s)
    {
        Box(0, 0, 1280, 720, Ink * .84f);
        Label($"Level {s.Level}    /    {s.Hp} health    /    {s.Kills} slain", 640, 106, Gold, 1);
        Text(s.Trading ? "The ferryman holds out his hand" : s.Joining ? s.Options[0].Kind == "join" ? "Two weapons can become one" : "One support has no place" : s.Arming ? s.Options[0].Kind == "level" ? "Improve a weapon" : s.Options[^1].Kind == "level" ? "A new weapon, or a better one" : "Choose a weapon" : "Choose a gift", 640, 159, 4, Paper, 1);
        for (int j = 0; j < s.Options.Count; j++)
        {
            var o = s.Options[j]; var r = ChoiceCard(j); Panel(r, j == roll);
            int x = r.X + 25;
            if (o.Kind == "join") { JoinCard(s, o, r, j); continue; }
            Label((j + 1) + "    /    " + (o.Kind == "weapon" ? $"Weapon {s.Slots.Count + 1} of 4" : o.Kind == "level" ? $"Your weapon   /   Level {s.Slots[o.Slot].Level + 1} of {B.Weapons.Top}" : o.Kind == "swap" ? "For " + s.Slots[o.Slot].Skill.Name : o.Kind == "keep" ? "Stay on this bank" : o.Kind == "later" ? "Wait" : o.Kind == "part" ? "In place of " + Arts[o.Old].Name : o.Kind == "exchange" ? "For " + s.Slots[o.Slot].Skill.Name : o.Kind == "link" ? "For " + s.Slots[o.Slot].Skill.Name : o.Kind == "rise" ? $"Level {s.Slots[o.Slot].Rank(o.Id) + 1} of {Links[o.Id].Top}" : o.Kind == "trait" ? "For the hero   /   " + Rank(s, o.Id) : "Provision"), x, r.Y + 32, Gold);
            if (o.Kind is "link" or "rise" or "weapon" or "level" or "swap" or "part" or "exchange") TileIcon(o.Id, x, r.Y + 58, 53);
            else { Diamond(new(x + 26, r.Y + 83), 23, Gold, 2); Diamond(new(x + 26, r.Y + 83), 17, Bronze); if (o.Kind is not ("keep" or "later")) Text("+", x + 26, r.Y + 83, 3, o.Id == "life" ? Warn : Green, 1); }
            if (o.Kind is "link" or "rise" or "swap" or "exchange") TileIcon(s.Slots[o.Slot].Id, r.Right - 45, r.Y + 14, 32); else if (o.Kind == "part") TileIcon(o.Old, r.Right - 45, r.Y + 14, 32);
            if (o.Kind == "exchange") Text("Instead of  " + Links[o.Old].Name, x + 67, r.Y + 111, 0, Warn);
            if (o.Kind == "swap") Text("He takes  " + Links[o.Old].Name, x + 67, r.Y + 111, 0, Warn);
            Text(o.Name, x + 67, r.Y + 83, Width(o.Name, 3) > 240 ? 2 : 3, Paper);
            Box(x, r.Y + 126, r.Width - 50, 1, Bronze);
            Wrap(o.Detail, x, r.Y + 157, 316, 1, Paper, 24);
            string example = s.InNumbers(o); if (example != "") Wrap(example, x, r.Y + 294, 318, 0, Green, 17);
            if (o.Excludes != "") Wrap(o.Excludes, x, r.Y + (example == "" ? 294 : 332), 318, 0, Warn, 17);
            // A weapon that belongs to one he carries is marked, and with what it can become.
            if (o.Kind is "weapon" or "level" && s.Matches(o.Id).FirstOrDefault() is { } made)
            {
                TileIcon(made.Id, r.Right - 52, r.Bottom - 46, 32); Box(x, r.Bottom - 54, r.Width - 50, 1, Bronze);
                Wrap($"With {Arts[made.Partner(o.Id)].Name}, both at level {B.Weapons.Top}: {made.Art.Name}", x, r.Bottom - 34, 270, 0, Green, 16);
            }
            Wrap(o.Cost, x, r.Y + (o.Kind == "weapon" ? 278 : 254), 318, 0, Gold, 19);
        }
        if (s.Joining) Text(s.Options[0].Kind == "join" ? "Both old weapons are gone then, and a place for a new weapon is free." : "The weapons are too full for it. Take one of these instead.", 640, 194, 1, Sand, 1);
        else if (s.Trading) Text($"His toll is {T.Ferry.Price} amber.   You have {s.Amber}.", 640, 602, 2, Gold, 1);
        else ChoiceTools(s);
        Label($"1 – {s.Options.Count}    Choose    /    Arrows and Enter", 640, 666, Sand, 1);
    }
    // Two weapons and what becomes of them, and where the supports of both go.
    void JoinCard(Run s, Option o, Rectangle r, int j)
    {
        Unpack(o.Id); var e = Joins[o.Id]; int x = r.X + 25, wide = r.Width - 50;
        Label($"{j + 1}   /   {Arts[e.From[0]].Name} + {Arts[e.From[1]].Name}", x, r.Y + 32, Gold);
        TileIcon(o.Id, x, r.Y + 50, 64); TileIcon(e.From[0], r.Right - 91, r.Y + 78, 32); Text("+", r.Right - 52, r.Y + 95, 1, Gold, 1); TileIcon(e.From[1], r.Right - 45, r.Y + 78, 32);
        Text(o.Name, x + 76, r.Y + 72, Width(o.Name, 3) > 236 ? 2 : 3, Paper); Text("A new weapon", x + 76, r.Y + 98, 0, Green);
        Box(x, r.Y + 126, wide, 1, Bronze);
        int y = Wrap(o.Detail, x, r.Y + 150, wide, 1, Paper, 21);
        y = Wrap(o.Cost, x, y + 5, wide, 0, Gold, 17);
        if (o.Excludes != "") Wrap(o.Excludes, x, y + 7, wide, 0, Sand, 16);
    }
    // The rarer values, shown once the hero has them.
    static string Extras(Run s) => string.Concat(new[] { (s.Mend, "Healing {0} HP a minute"), (s.Keen, "Double hits {0}%"), (s.Ward, "Damage taken -{0}%"), (s.Wisdom, "XP +{0}%"), (s.Fortune, "Amber +{0}%") }
        .Where(v => v.Item1 > 0).Select(v => "    ·    " + string.Format(v.Item2, v.Item1)));
    void PauseOak(Run s)
    {
        Box(0, 0, 1280, 720, Ink * .95f);
        Text(s.Hero.Name, 61, 58, 4, Paper); Label("Paused   /   " + s.Stage.Name + "    ·    " + Clock(s.Tick), 1216, 46, Gold, 2);
        Label($"Seed {s.Seed}   ·   {s.Kills} slain   ·   {s.Hits} hits taken", 1216, 72, Fog, 2);
        Text($"{s.Hp} / {s.MaxHp} HP     ·     {s.Armour} armour     ·     " + string.Join("     ", s.Hero.Resist.Select(k => k.Key + " " + k.Value + "%")), 64, 116, 1, Sand);
        Text($"Walk {s.Stats.Walk}%    ·    Attack {s.Stats.Speed}%    ·    Area {s.Stats.Area}%    ·    Pickup {s.Stats.Reach:0.0} tiles    ·    Lifesteal {s.Lifesteal:0.#}%   ({s.Leached} HP)" + Extras(s) + $"    ·    {s.Amber} amber", 64, 139, 0, Green);
        var links = AllLinks();
        for (int j = 0; j < s.Slots.Count; j++)
        {
            var a = s.Slots[j]; int x = 61 + j * 293;
            Panel(new(x, 155, 278, 316)); TileIcon(a.Id, x + 9, 171, 47);
            Text((j + 1) + "   " + a.Skill.Name, x + 62, 186, 2, Paper);
            Text((a.Joined ? "Joined" : $"Level {a.Level}") + $"  ·  {a.Skill.Raw * s.Power(a):0.#}  ·  {s.Interval(a):0.##} s", x + 62, 213, 0, Gold);
            for (int i = 0; i < a.Links.Count; i++)
            {
                string id = a.Links[i]; int y = 255 + i * 39;
                var row = LinkRow(j, i);
                if (links[swap].id == id) Box(row.X, row.Y, row.Width, row.Height, new Color(72, 64, 43)); else if (row.Contains(pointerX, pointerY)) Border(row, Bronze);
                TileIcon(id, x + 15, y - 13, 27); Text(Links[id].Name, x + 53, y, 1, Paper);
                if (a.Rank(id) > 1) Text(a.Rank(id).ToString(), x + 262, y, 1, a.Grown(id) ? Gold : Sand, 1);
            }
        }
        // What each weapon can become. The missing partner is dark. Its story stands below while the pointer is on it.
        string story = "";
        for (int j = 0; j < s.Slots.Count && s.Made == ""; j++)
        {
            int x = 61 + j * 293 + 15; var own = s.Slots[j]; Text("Joins with", x, 450, 0, Fog); x += 84;
            foreach (var e in Skuodas.Run.Futures(own.Id))
            {
                string mate = e.Partner(own.Id); var held = s.Slots.Find(z => z.Id == mate); var spot = new Rectangle(x, 436, 28, 28);
                TileIcon(mate, x, 436, 28); if (held == null) Box(x, 436, 28, 28, Ink * .62f); else Border(spot, held.Full && own.Full ? Gold : Bronze);
                if (spot.Contains(pointerX, pointerY)) story = $"{own.Skill.Name} and {Arts[mate].Name}, both at level {B.Weapons.Top}, can become {e.Art.Name}. " + e.Art.Effect;
                x += 42;
            }
        }
        if (story != "") Wrap(story, 64, 500, 890, 1, Paper, 23);
        else if (links.Length > 0)
        {
            var v = links[swap]; var item = Links[v.id];
            Text(item.Name, 64, 488, 3, Paper);
            int rank = s.Slots[v.slot].Rank(v.id);
            Wrap(item.Effect + " " + item.Cost + (rank > 1 ? $" At level {rank}: {item.Grows(1, rank)}" : ""), 64, 522, 890, 1, Sand, 23);
            var targets = Enumerable.Range(0, s.Slots.Count).Where(i => s.MoveLink(v.slot, v.index, i, false)).ToArray();
            (string, Keys)[] help = [("Arrows or click   Inspect", Keys.None), .. targets.Length == 0 ? [("No other compatible slot", Keys.None)] : targets.Select(i => ($"{i + 1}   Move to {s.Slots[i].Skill.Name}", Keys.D1 + i))];
            if (s.God == "devil" && v.slot == 0 && v.index is 1 or 2) help = [.. help, ("Costs 5 maximum HP", Keys.None)];
            Hints(64, 603, 0, help);
        }
        else Wrap(Describe(s.Slots[0].Skill) + (s.Slots[0].Full && !s.Slots[0].Joined ? " " + s.Slots[0].Skill.Peak?.Text : ""), 64, 510, 900, 2, Sand, 26);
        Button(ResumeButton, "ESC    RESUME", !parting);
        Button(RetryButton, "R    RETRY SEED");
        if (s.Ripe.Length > 0 && !parting) Button(JoinButton, "J    JOIN", true);
        Button(LeaveButton, parting ? "ENTER    END IT" : "TAB    END THE RUN", parting);
        if (parting) Text(!Counts(s) ? "This run ends here. Esc takes it back." : "This run ends here. Its amber and experience come home. Esc takes it back.", 64, 705, 0, Warn);
        SoundPanel();
    }
    void Debrief(Run s)
    {
        Box(0, 0, 1280, 720, Ink * .85f);
        bool rest = s.Mode == State.Rest, lost = s.Mode == State.Lost; var scene = Ending(s); bool picture = scene != null;
        int cx = EndCentre(s); string gap = picture ? "   ·   " : "     ·     ";
        // A defeat also shows the last blows. Everything else moves together for them.
        bool blows = lost && s.Blows.Count > 0; int Row(int plain, int tight) => blows ? tight : plain;
        if (picture)
        {
            var r = new Rectangle(64, 172, 540, 360);
            Art(scene!, r, Color.White); Border(r, Bronze);
            Text(lost ? "“Same bank?”" : "“And who is that one?”", r.Center.X, 566, 2, Sand, 1);
        }
        Label(Upper(s.Stage.Name) + "   /   " + Clock(s.Tick) + "   /   SEED " + s.Seed, cx, 113, Gold, 1);
        Text(lost ? "The river takes its due" : rest ? "A moment by the fire" : "The ferryman calls", cx, Row(187, 163), 4, Paper, 1);
        Rule(cx - 280, Row(248, 209), 560);
        Text(lost ? s.Result : rest ? "Next   /   " + T.Phases[s.Room + 1].Name : s.Hero.Name + " survived the crossing", cx, Row(295, 245), 3, lost ? Warn : Green, 1);
        Wrap(lost ? s.Source : rest ? "Carry your build forward. Recover 30% of max HP and gain 12% of base weapon power." : "The boatman counts his passengers twice. There is one more than he took on.", cx, Row(351, 286), picture ? 570 : 664, 2, Sand, Row(28, 25), 1);
        if (blows)
        {
            Label("The last blows", cx, 375, Gold, 1);
            for (int j = 0; j < s.Blows.Count; j++)
            {
                var b = s.Blows[j]; int y = 398 + j * 20;
                Text(Clock(b.Tick), cx - 280, y, 0, Fog); Text(b.Who + "   /   " + b.What, cx - 226, y, 0, Paper);
                Text("-" + b.Damage, cx + 190, y, 0, Warn, 2); Text(b.Saved ? "Giltinė" : b.Left + " HP left", cx + 280, y, 0, Sand, 2);
            }
        }
        Label($"Level {s.Level}    /    {s.Kills} slain    /    {s.Hits} hits taken    /    {s.ArmourBreaks} breaks", cx, Row(455, 487), Paper, 1);
        Text(string.Join(gap, $"{s.Collected} XP collected", $"{s.Amber} amber left", $"{s.Broken} caches broken", $"{s.Leached} HP stolen"), cx, Row(481, 507), 0, Fog, 1);
        Text(s.Showcase ? "Build trial    ·    Nothing is kept" : s.Practice ? "Try-out of a new weapon    ·    Nothing is kept" : rest ? "The road continues." : FormattableString.Invariant($"+{earned:N0} amber") + gap + FormattableString.Invariant($"+{grown:N0} lasting experience") + (ripe == 0 ? "" : gap + (ripe == 1 ? "1 new point for the grove" : $"{ripe} new points for the grove")), cx, Row(507, 527), 1, Gold, 1);
        if (rest) Button(new(444, 546, 392, 59), "ENTER    CONTINUE", true);
        else { Button(EndButton(s, 0), "R    RETRY SEED", true); Button(EndButton(s, 1), "ENTER    NEW SEED", true); }
        if (rest) Hints(cx, 650, 1, ("Tab   Return to heroes", Keys.Tab));
        else { Button(EndButton(s, 2), "TAB    HEROES"); Button(EndButton(s, 3), "ESC    MAIN MENU"); }
    }
}
