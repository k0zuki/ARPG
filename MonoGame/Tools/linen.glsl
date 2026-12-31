// Woven linen on a single picture: the paintings and portraits of the menus. Decisions 127 and 129.
// The weave is the one of look.glsl. Here the threads lie on the screen, because nothing in a menu moves with a map.
#ifdef GL_ES
precision highp float;
#endif
uniform sampler2D ps_s0;
// linen[0].x: how strong the weave is, from 0 to 1.
uniform vec4 linen[1];
varying vec4 vFrontColor;
varying vec4 vTexCoord0;

const float THREAD = 3.0;

float light(vec3 c) { return dot(c, vec3(0.299, 0.587, 0.114)); }
float hash(vec2 p) { p = fract(p * vec2(123.34, 456.21)); p += dot(p, p + 45.32); return fract(p.x * p.y); }
float noise(vec2 p)
{
    vec2 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), f.x), mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), f.x), f.y);
}
void main()
{
    vec4 c = texture2D(ps_s0, vTexCoord0.xy) * vFrontColor;
    vec2 cell = floor(gl_FragCoord.xy / THREAD), f = fract(gl_FragCoord.xy / THREAD);
    bool over = mod(cell.x + cell.y, 2.0) < 1.0;
    float along = over ? f.x : f.y, across = over ? f.y : f.x;
    float bend = 1.0 - pow(abs(across - 0.5) * 2.0, 2.0) * 0.42, dip = 1.0 - pow(abs(along - 0.5) * 2.0, 3.0) * 0.20;
    float yarn = 0.92 + 0.16 * noise(over ? vec2(cell.x * 0.12, cell.y) : vec2(cell.x + 90.0, cell.y * 0.12));
    // The colours come multiplied by their own opacity, so the light of the cloth is too.
    vec3 y = mix(vec3(light(c.rgb)), c.rgb, 1.12) * 1.18 + vec3(0.040, 0.034, 0.024) * c.a;
    y *= bend * dip * yarn * (over ? 1.05 : 0.95);
    gl_FragColor = vec4(clamp(mix(c.rgb, y, linen[0].x), 0.0, c.a), c.a);
}
