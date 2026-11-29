Shader "Lab8/Light Crystal"
{
    Properties
    {
        _CrystalColor ("Цвет кристалла", Color) = (0.20, 0.85, 1.0, 1)
        _GlowColor ("Внутреннее свечение", Color) = (0.35, 0.90, 1.0, 1)
        _GlowStrength ("Сила свечения", Range(0, 5)) = 2
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200
        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows
        #pragma target 3.0
        fixed4 _CrystalColor;
        fixed4 _GlowColor;
        half _GlowStrength;
        struct Input { float3 viewDir; };
        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            half edge = pow(1.0 - saturate(dot(normalize(IN.viewDir), o.Normal)), 2.0);
            o.Albedo = _CrystalColor.rgb * 0.45;
            o.Metallic = 0.55;
            o.Smoothness = 0.9;
            o.Emission = _GlowColor.rgb * (_GlowStrength * (0.35 + edge));
        }
        ENDCG
    }
    FallBack "Standard"
}
