Shader "Lab8/Magical Stone"
{
    Properties
    {
        _StoneColor ("Колір каменю", Color) = (0.20, 0.30, 0.55, 1)
        _GlowColor ("Магічні прожилки", Color) = (0.10, 0.65, 1.0, 1)
        _GlowStrength ("Сила сяйва", Range(0, 3)) = 0.7
        _Scale ("Масштаб візерунка", Range(1, 30)) = 12
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200
        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows
        #pragma target 3.0
        fixed4 _StoneColor;
        fixed4 _GlowColor;
        half _GlowStrength;
        half _Scale;
        struct Input { float3 worldPos; float3 worldNormal; };
        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            float3 p = IN.worldPos * _Scale;
            float veins = saturate(1.0 - abs(sin(p.x + sin(p.y * 0.7) + p.z * 0.35)) * 18.0);
            o.Albedo = _StoneColor.rgb * (0.8 + veins * 0.35);
            o.Metallic = 0.28;
            o.Smoothness = 0.7;
            o.Emission = _GlowColor.rgb * veins * _GlowStrength;
        }
        ENDCG
    }
    FallBack "Standard"
}
