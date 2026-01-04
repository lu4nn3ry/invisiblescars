// Water Shader - Stylized Genshin Impact style
// Simple animated water with transparency
Shader "InvisibleScars/StylizedWater"
{
    Properties
    {
        _Color ("Color", Color) = (0.2, 0.6, 0.9, 0.8)
        _WaveSpeed ("Wave Speed", Range(0, 5)) = 1.0
        _WaveAmount ("Wave Amount", Range(0, 1)) = 0.1
        _Glossiness ("Smoothness", Range(0,1)) = 0.9
        _FresnelPower ("Fresnel Power", Range(1, 10)) = 3
    }
    
    SubShader
    {
        Tags 
        { 
            "RenderType"="Transparent" 
            "Queue"="Transparent"
        }
        LOD 200
        
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        
        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows alpha:fade vertex:vert
        #pragma target 3.0
        
        struct Input
        {
            float3 worldPos;
            float3 viewDir;
            float3 worldNormal;
        };
        
        fixed4 _Color;
        half _Glossiness;
        half _WaveSpeed;
        half _WaveAmount;
        half _FresnelPower;
        
        void vert(inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o);
            
            // Simple wave animation
            float wave = sin(_Time.y * _WaveSpeed + v.vertex.x * 2 + v.vertex.z * 2) * _WaveAmount;
            v.vertex.y += wave;
        }
        
        void surf(Input IN, inout SurfaceOutputStandard o)
        {
            // Base color
            o.Albedo = _Color.rgb;
            
            // Fresnel effect for edge highlighting
            float fresnel = pow(1.0 - saturate(dot(IN.viewDir, IN.worldNormal)), _FresnelPower);
            
            o.Metallic = 0;
            o.Smoothness = _Glossiness;
            
            // Alpha with fresnel
            o.Alpha = _Color.a + fresnel * 0.3;
        }
        ENDCG
    }
    
    FallBack "Transparent/Diffuse"
}
