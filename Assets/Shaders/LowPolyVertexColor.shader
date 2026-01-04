// LowPoly Vertex Color Shader - Genshin Impact inspired
// Use for terrain with per-vertex colors and flat shading
Shader "InvisibleScars/LowPolyVertexColor"
{
    Properties
    {
        _Glossiness ("Smoothness", Range(0,1)) = 0.1
        _Metallic ("Metallic", Range(0,1)) = 0.0
        _Brightness ("Brightness", Range(0,2)) = 1.0
        _Saturation ("Saturation", Range(0,2)) = 1.0
    }
    
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200
        
        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows vertex:vert
        #pragma target 3.0
        
        struct Input
        {
            float4 vertexColor;
        };
        
        half _Glossiness;
        half _Metallic;
        half _Brightness;
        half _Saturation;
        
        void vert(inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o);
            o.vertexColor = v.color;
        }
        
        void surf(Input IN, inout SurfaceOutputStandard o)
        {
            // Apply vertex color
            float3 color = IN.vertexColor.rgb;
            
            // Apply brightness
            color *= _Brightness;
            
            // Apply saturation
            float grey = dot(color, float3(0.299, 0.587, 0.114));
            color = lerp(grey.xxx, color, _Saturation);
            
            o.Albedo = color;
            o.Metallic = _Metallic;
            o.Smoothness = _Glossiness;
            o.Alpha = IN.vertexColor.a;
        }
        ENDCG
    }
    
    FallBack "Diffuse"
}
