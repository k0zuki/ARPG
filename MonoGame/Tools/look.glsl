// Firelight on woven linen: the look over the whole forest. Decision 115.
// Tools/look.py packs this text for MonoGame. The strengths are in Game/Assets/Oak/Look/look.json.
#ifdef GL_ES
precision highp float;
#endif
uniform sampler2D ps_s0;
// look[0]: the camera's place on the map, then the middle of the light on the screen, all in pixels.
// look[1]: how strong the firelight is, then the linen, from 0 to 1.
// look[2]: how much brighter the day makes red, green and blue. 1 changes nothing.
uniform vec4 look[3];
varying vec4 vFrontColor;
varying vec4 vTexCoord0;

const vec2 SIZE = vec2(1280.0, 720.0);
const float THREAD = 3.0;

vec3 at(vec2 p) { return texture2D(ps_s0, clamp(p, vec2(0.5), SIZE - 0.5) / SIZE).rgb; }
float light(vec3 c) { return dot(c, vec3(0.299, 0.587, 0.114)); }
float hash(vec2 p) { p = fract(p * vec2(123.34, 456.21)); p += dot(p, p + 45.32); return fract(p.x * p.y); }
float noise(vec2 p)
{
    vec2 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), f.x), mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), f.x), f.y);
}
// 1 for the strong small colours: warnings, fire, amber, blood.
float loud(vec3 c)
{
    float most = max(c.r, max(c.g, c.b)), least = min(c.r, min(c.g, c.b));
    return smoothstep(0.20, 0.42, (most - least) * smoothstep(0.12, 0.45, most) * 1.25);
}
// The warm light that reaches a point from the fires, amber and warnings around it.
vec3 glow(vec2 p, float reach)
{
    vec3 sum = vec3(0.0);
    for (int i = 0; i < 32; i++)
    {
        float f = float(i) + 0.5, a = f * 2.39996, d = sqrt(f / 32.0) * reach;
        vec3 c = at(p + d * vec2(cos(a), sin(a)));
        sum += c * smoothstep(0.30, 0.75, c.r) * smoothstep(0.18, 0.5, c.r - c.b);
    }
    return sum / 32.0;
}
// The threads lie on the ground, so they move with the map and not with the screen.
vec3 linen(vec2 p, vec3 c)
{
    vec2 q = p + look[0].xy, cell = floor(q / THREAD), f = fract(q / THREAD);
    vec3 y = mix(at((cell + 0.5) * THREAD - look[0].xy), c, 0.55);
    bool over = mod(cell.x + cell.y, 2.0) < 1.0;
    float along = over ? f.x : f.y, across = over ? f.y : f.x;
    float bend = 1.0 - pow(abs(across - 0.5) * 2.0, 2.0) * 0.42, dip = 1.0 - pow(abs(along - 0.5) * 2.0, 3.0) * 0.20;
    float yarn = 0.92 + 0.16 * noise(over ? vec2(cell.x * 0.12, cell.y) : vec2(cell.x + 90.0, cell.y * 0.12));
    y = mix(vec3(light(y)), y, 1.12) * 1.18 + vec3(0.040, 0.034, 0.024);
    return y * bend * dip * yarn * (over ? 1.05 : 0.95);
}
vec3 firelight(vec2 p, vec3 c)
{
    float near = 1.0 - smoothstep(150.0, 690.0, length((p - look[0].zw) * vec2(1.0, 1.25)));
    float l = light(c), k = loud(c);
    vec3 o = mix(vec3(l), c, 0.62) * mix(vec3(0.50, 0.66, 0.92), vec3(1.32, 1.12, 0.86), near);
    o = mix(o, c * 1.08, k * 0.75) * (mix(0.62, 1.16, near) + k * 0.25);
    vec3 warm = glow(p, 26.0) * 0.95 + glow(p, 80.0) * 1.5;
    return o + warm * vec3(1.05, 0.62, 0.28) * 0.8 * (1.0 - 0.75 * smoothstep(0.45, 0.85, l));
}
void main()
{
    vec2 p = vTexCoord0.xy * SIZE;
    vec3 c = at(p);
    // Warnings, fire and amber keep their colour in bright daylight.
    float strong = loud(c);
    if (look[1].y > 0.0) c = mix(c, linen(p, c), look[1].y);
    if (look[1].x > 0.0) c = mix(c, clamp(firelight(p, c), 0.0, 1.0), look[1].x);
    c *= mix(look[2].rgb, vec3(1.0), strong * 0.85);
    gl_FragColor = vec4(clamp(c, 0.0, 1.0), 1.0);
}
