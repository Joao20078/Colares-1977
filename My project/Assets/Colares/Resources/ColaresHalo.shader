Shader "Colares/Clarao"
{
 Properties { _BaseColor("Cor",Color)=(.53,.88,1,1) }
 SubShader
 {
  Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+10" "RenderType"="Transparent" }
  Pass
  {
   Blend One One
   ZWrite Off
   Cull Off
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   CBUFFER_START(UnityPerMaterial)
    float4 _BaseColor;
   CBUFFER_END
   struct Varyings { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; };
   Varyings vert(float4 vertex:POSITION, float2 uv:TEXCOORD0)
   {
    Varyings o;
    float3 origin=TransformObjectToWorld(float3(0,0,0));
    float size=length(mul((float3x3)unity_ObjectToWorld,float3(1,0,0)));
    float3 eye=TransformWorldToView(origin);
    eye.xy+=vertex.xy*size*4.8;
    o.pos=mul(UNITY_MATRIX_P,float4(eye,1));
    o.uv=uv*2-1;
    return o;
   }
   half4 frag(Varyings i):SV_Target
   {
    float2 p=i.uv;
    float d=dot(p,p);
    float axis=p.x*p.x+2.1*p.y*p.y;
    float hot=exp2(-axis*185);
    float veil=.56*exp2(-axis*46)+.14*exp2(-d*7);
    float streak=.23*exp2(-abs(p.y)*150-abs(p.x)*5);
    float3 c=hot*float3(1,.98,.87)+(veil+streak)*_BaseColor.rgb;
    // Two faint returns diverge from the main light, with no hard flash.
    float drift=.5+.5*sin(_Time.y*.72);
    float2 q=p-float2(.26+.29*drift,.044+.071*drift);
    float2 r=p+float2(.57-.18*drift,.083-.069*drift);
    float echo=exp2(-dot(q,q)*1600)+.73*exp2(-dot(r,r)*2100);
    float rim=length(p*float2(1,2.6))-.29-.065*drift;
    c+=_BaseColor.rgb*(echo*.64+.084*exp2(-rim*rim*1350));
    return half4(c*_BaseColor.a*saturate((1-d)*3),1);
   }
   ENDHLSL
  }
 }
}
