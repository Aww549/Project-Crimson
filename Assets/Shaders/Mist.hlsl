// Soft drifting noise for the mist on the road and on the results.
float MistHash(float2 p)
{
    p = frac(p * float2(123.34, 345.45));
    p += dot(p, p + 34.345);
    return frac(p.x * p.y);
}

float MistNoise(float2 p)
{
    float2 cell = floor(p), f = frac(p);
    f = f * f * (3.0 - 2.0 * f);
    return lerp(lerp(MistHash(cell), MistHash(cell + float2(1, 0)), f.x), lerp(MistHash(cell + float2(0, 1)), MistHash(cell + float2(1, 1)), f.x), f.y);
}

// 0 to 1, large shapes with smaller ones on them. The seed keeps layers apart.
float Mist(float2 p, float seed, float time)
{
    p += seed * 17.3;
    float2 drift = float2(time * 0.35, time * -0.08);
    return MistNoise(p + drift) * 0.62 + MistNoise(p * 2.3 - drift * 1.4) * 0.38;
}
