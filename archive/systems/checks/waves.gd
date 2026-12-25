extends SceneTree
# Standalone microbenchmark. Run with godot --headless --script waves.gd
# This deliberately scans every pair. No GPU, AI, renderer, audio, object creation,
# pathfinding, broad phase, hit stop or attack trigger graph is measured.
const WARM := 240
const STEPS := 1800
const LIFE := 135 # 9 tiles at 4 tiles/s, 60 Hz
var coords := PackedVector2Array()
var moves := PackedVector2Array()
var centers := PackedVector2Array()
var last := PackedInt32Array()
var dmg := PackedInt32Array()
var count := 0

func trial(n: int, waves: int) -> void:
    var gen := RandomNumberGenerator.new()
    gen.seed = 1259
    coords.resize(n)
    moves.resize(n)
    centers.resize(waves)
    last.resize(n * waves)
    last.fill(-1)
    dmg.resize(n)
    dmg.fill(0)
    count = 0
    for i in n:
        coords[i] = Vector2(gen.randf_range(-18,18),gen.randf_range(-10,10))
        moves[i] = Vector2.from_angle(gen.randf()*TAU) * 0.035
    for j in waves:
        centers[j] = Vector2(gen.randf_range(-6,6),gen.randf_range(-4,4))
    var times := PackedInt64Array()
    for tick in WARM + STEPS:
        if tick == WARM:
            count = 0
        var start := Time.get_ticks_usec()
        for i in n:
            var p := coords[i] + moves[i]
            var v := moves[i]
            if absf(p.x) > 18:
                v.x = -v.x
            if absf(p.y) > 10:
                v.y = -v.y
            moves[i] = v
            coords[i] = p
        for j in waves:
            var phase := tick + floori(j * float(LIFE) / waves)
            var cast := floori(float(phase)/LIFE)
            var radius := (phase % LIFE + 1) / 15.0
            var lower := maxf(0, radius - 0.40)
            var upper := radius + 0.40
            var small := lower*lower
            var big := upper*upper
            var offset := j*n
            var center := centers[j]
            for i in n:
                var dist := coords[i].distance_squared_to(center)
                if dist < small or dist > big or last[offset+i] == cast:
                    continue
                last[offset+i] = cast
                dmg[i] += 60
                count += 1
        var elapsed := Time.get_ticks_usec()-start
        if tick >= WARM:
            times.append(elapsed)
    times.sort()
    print(JSON.stringify({"foes":n,"fronts":waves,"steps":STEPS,"hits":count,"p50_us":times[899],"p95_us":times[1709],"p99_us":times[1781]}))

func _initialize() -> void:
    for repeat in 3:
        trial(300,4)
        trial(600,12)
        trial(1200,24)
    quit()
