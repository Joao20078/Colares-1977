Shader "Colares/Rastro de maré"
{
 SubShader
 {
  Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+8" "RenderType"="Transparent" }
  Pass
  {
   Blend One One
   Cull Off
   ZWrite Off
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   struct V { float4 position:SV_POSITION; float2 uv:TEXCOORD0; half4 color:COLOR; };
   V vert(float4 p:POSITION, float2 uv:TEXCOORD0, half4 tint:COLOR)
   {
    V v;
    v.position=TransformObjectToHClip(p.xyz);
    v.uv=uv;
    v.color=tint;
    return v;
   }
   half4 frag(V i):SV_Target
   {
    float d=i.uv.y*2-1;
    float haze=exp2(-d*d*6);
    float thread=exp2(-abs(d)*26);
    float tide=.66+.34*cos(18.84956*i.uv.x+1.35*_Time.y);
    float4 signal=i.color;
    return half4((haze*.28+thread)*tide*signal.a*signal.rgb,0);
   }
   ENDHLSL
  }
 }
}
