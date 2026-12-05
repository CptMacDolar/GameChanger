#ifndef ODKRECTO_SPRITE_HIGHLIGHT_INCLUDED
#define ODKRECTO_SPRITE_HIGHLIGHT_INCLUDED

half OutlineSampleAlpha(float2 uv)
{
    // Clamp sampling alone would repeat opaque pixels at the texture edge.
    float inside = step(0.0, uv.x) * step(uv.x, 1.0)
                 * step(0.0, uv.y) * step(uv.y, 1.0);
    return SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, saturate(uv)).a * inside;
}

half4 ApplySpriteOutline(half4 spriteColor, float2 uv, half tintAlpha)
{
    if (_OutlineEnabled <= 0.0 || _OutlineWidth <= 0.0)
        return spriteColor;

    // Query the bound sprite texture; avoids per-material texel-size data
    // that disables Unity 6.3's 2D SRP batching.
    uint textureWidth, textureHeight;
    _MainTex.GetDimensions(textureWidth, textureHeight);
    float2 texel = rcp(float2(textureWidth, textureHeight));
    half neighborAlpha = 0.0;
    // Fill each radius, rather than sampling only a distant ring, so thin
    // sprite features still produce a continuous outline at larger widths.
    [unroll]
    for (int radius = 1; radius <= 8; ++radius)
    {
        if (radius > ceil(_OutlineWidth)) break;
        float2 offset = texel * min((float)radius, _OutlineWidth);
        neighborAlpha = max(neighborAlpha, OutlineSampleAlpha(uv + float2(offset.x, 0)));
        neighborAlpha = max(neighborAlpha, OutlineSampleAlpha(uv - float2(offset.x, 0)));
        neighborAlpha = max(neighborAlpha, OutlineSampleAlpha(uv + float2(0, offset.y)));
        neighborAlpha = max(neighborAlpha, OutlineSampleAlpha(uv - float2(0, offset.y)));
        float2 diagonal = offset * 0.70710678;
        neighborAlpha = max(neighborAlpha, OutlineSampleAlpha(uv + diagonal));
        neighborAlpha = max(neighborAlpha, OutlineSampleAlpha(uv - diagonal));
        neighborAlpha = max(neighborAlpha, OutlineSampleAlpha(uv + float2(diagonal.x, -diagonal.y)));
        neighborAlpha = max(neighborAlpha, OutlineSampleAlpha(uv + float2(-diagonal.x, diagonal.y)));
    }

    half outlineAlpha = step(_OutlineThreshold, neighborAlpha)
                      * _OutlineColor.a * _OutlineEnabled * saturate(tintAlpha);
    half behindAlpha = outlineAlpha * (1.0h - spriteColor.a);
    half combinedAlpha = spriteColor.a + behindAlpha;
    half3 rgb = (spriteColor.rgb * spriteColor.a + _OutlineColor.rgb * behindAlpha)
              / max(combinedAlpha, 0.0001h);
    return half4(rgb, combinedAlpha);
}

#endif
