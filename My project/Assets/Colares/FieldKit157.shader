Shader "Colares/Equipamento157"
{
 Properties
 {
  _BaseMap("Acabamento",2D)="white"{}
  _BaseColor("Tinta",Color)=(1,1,1,1)
  [HideInInspector] _VertexPaint("Pigmento",Float)=0
  _Polish("Reflexo",Range(0,1))=0.2
 }
 SubShader
 {
  Tags{"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry+20"}
  Pass
  {
   Tags{"LightMode"="SRPDefaultUnlit"}
   Cull Off
   HLSLPROGRAM
   #pragma vertex Vert
   #pragma fragment Frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
   TEXTURE2D(_BaseMap);
   SAMPLER(sampler_BaseMap);
   CBUFFER_START(UnityPerMaterial)
    half4 _BaseColor;
    float _Polish;
    float _VertexPaint;
   CBUFFER_END
   struct Input { float4 vertex:POSITION; float3 normal:NORMAL; float2 uv:TEXCOORD0; half4 tint:COLOR; };
   struct Varyings { float4 pos:SV_POSITION; half3 light:TEXCOORD0; float2 uv:TEXCOORD1; half glint:TEXCOORD2; half3 tint:COLOR; };
   Varyings Vert(Input v)
   {
    Varyings o;
    o.pos=TransformObjectToHClip(v.vertex.xyz);
    o.uv=v.uv;
    half3 paint=v.tint.rgb;
    #ifndef UNITY_COLORSPACE_GAMMA
     paint=SRGBToLinear(paint);
    #endif
    o.tint=lerp(half3(1,1,1),paint,_VertexPaint);
    // The short-range player spotlight must not illuminate its own body.
    half3 n=TransformObjectToWorldNormal(v.normal);
    half3 nv=TransformWorldToViewDir(n);
    half3 ambient=clamp(SampleSH(n),0,.49);
    half key=saturate(dot(nv,half3(-.47,.81,.35)));
    half curve=.52*key+.13;
    o.light=half3(1,.87,.71)*curve+ambient*.52;
    o.glint=pow(saturate(dot(nv,normalize(half3(-.67,.68,.23)))),14)*_Polish;
    return o;
   }
   half4 Frag(Varyings i):SV_Target
   {
    half3 paint=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv).rgb*_BaseColor.rgb;
    return half4(paint*i.tint*i.light+i.glint*half3(.67,.58,.42),1);
   }
   ENDHLSL
  }
 }
}
