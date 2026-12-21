Shader "Colares/Elenco158"
{
 Properties { [HideInInspector] _Cull("Cull",Float)=0 }
 SubShader
 {
  Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
  Pass {
   Name "Portrait"
   Tags { "LightMode"="UniversalForwardOnly" }
   Cull Off
   HLSLPROGRAM
   #pragma target 3.5
   #pragma vertex Vert
   #pragma fragment Frag
   #pragma multi_compile_fog
   #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
   #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
   #pragma multi_compile _ _ADDITIONAL_LIGHTS
   #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
   #pragma multi_compile_fragment _ _SHADOWS_SOFT
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
   struct Attributes { float4 p:POSITION;float3 n:NORMAL;float4 color:COLOR;float2 cloth:TEXCOORD0; };
   struct Varyings { float4 clip:SV_POSITION;float3 w:TEXCOORD0;half3 n:TEXCOORD1;half3 color:COLOR;float2 st:TEXCOORD2;half fog:TEXCOORD3; };
   float _ColaresSnap;
   Varyings Vert(Attributes v){
    Varyings o;
    o.w=TransformObjectToWorld(v.p.xyz);
    o.clip=TransformWorldToHClip(o.w);
    o.n=TransformObjectToWorldNormal(v.n);
    o.color=v.color.rgb;
    #ifndef UNITY_COLORSPACE_GAMMA
     o.color=SRGBToLinear(o.color);
    #endif
    o.st=v.cloth;
    o.fog=ComputeFogFactor(o.clip.z);
    if(_ColaresSnap>.5&&o.clip.w>1.25){
      float2 grid=float2(427,240);
      float2 ndc=o.clip.xy/o.clip.w;
      o.clip.xy=lerp(ndc,round(ndc*grid)/grid,.39*smoothstep(1.25,4.6,o.clip.w))*o.clip.w;
    }
    return o;
   }
   half4 Frag(Varyings i):SV_Target{
    half3 V=GetWorldSpaceNormalizeViewDir(i.w);
    half3 N=normalize(i.n);
    N=dot(N,V)<0?-N:N;
    Light key=GetMainLight(TransformWorldToShadowCoord(i.w));
    half daylight=saturate(.35*dot(N,key.direction)+.45);
    half3 ambient=max(half3(.045,.056,.065),SampleSH(N));
    half3 light=ambient*.92+daylight*key.color*lerp(.28,1,key.shadowAttenuation);
    half3 nearby=0;
    #if defined(_ADDITIONAL_LIGHTS) || USE_CLUSTER_LIGHT_LOOP
    InputData inputData=(InputData)0;
    inputData.positionWS=i.w;
    inputData.normalizedScreenSpaceUV=GetNormalizedScreenSpaceUV(i.clip);
    uint count=GetAdditionalLightsCount();
    LIGHT_LOOP_BEGIN(count)
      Light lamp=GetAdditionalLight(lightIndex,i.w,half4(1,1,1,1));
      nearby+=lamp.color*(lamp.distanceAttenuation*lamp.shadowAttenuation*saturate(.21+.79*dot(N,lamp.direction)));
    LIGHT_LOOP_END
    #endif
    // Soft shoulder on the highlight keeps the local beam from blowing out a face.
    light+=nearby/(1+.61*nearby);
    half edge=1-saturate(dot(V,N));
    light+=edge*edge*half3(.08,.113,.108);
    // Fixed to the rest pose so the weave follows the skin and clothing.
    float2 pixel=floor(i.st*142);
    float noise=frac(52.982*frac(dot(pixel,float2(.06711,.00584))));
    half weave=lerp(1,.905+.18*noise+.036*frac(pixel.y*.5),1-smoothstep(2.2,6.7,distance(i.w,_WorldSpaceCameraPos)));
    half3 lit=i.color*light*weave;
    lit=lit/(1+.19*lit);
    return half4(MixFog(lit,i.fog),1);
   }
   ENDHLSL
  }
  UsePass "Universal Render Pipeline/Lit/ShadowCaster"
  UsePass "Universal Render Pipeline/Lit/DepthOnly"
 }
}
