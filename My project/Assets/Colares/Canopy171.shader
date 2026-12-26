Shader "Colares/Mata171" {
 Properties {
  _Mode("Estrato", Float)=0
 }
 SubShader {
  Tags {"RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry"}
  Cull Off
  HLSLINCLUDE
  #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
  CBUFFER_START(UnityPerMaterial)
   float _Mode;
  CBUFFER_END
  float _ColaresWind, _ColaresDay, _ColaresSnap;
  float4 _ColaresNight;
  struct V {
   float4 pos:POSITION;
   float3 normal:NORMAL;
   half4 ink:COLOR;
   UNITY_VERTEX_INPUT_INSTANCE_ID
  };
  float3 Sway(V v){
   float3 p=TransformObjectToWorld(v.pos.xyz);
   if(_Mode<1.5){
    float k=_Mode>.5 ? saturate(v.pos.y*1.3) : saturate((v.pos.y-2)*.135);
    // A slow front rolls across the treetops. Sway is shared with the shadow pass.
    float phase=p.z*.19+p.x*.23;
    float gust=.72+.28*sin(_Time.y*.61-phase*.54);
    float t=_Time.y*(1.04+_ColaresWind*.9)+phase;
    p.xz+=float2(sin(t)+.25*sin(2.17*t+p.y),cos(t*.74))*(.024+.23*_ColaresWind*gust)*k*k*(_Mode>.5?.36:1);
   }
   return p;
  }
  ENDHLSL
  Pass {
   Name "Várzea"
   Tags {"LightMode"="UniversalForwardOnly"}
   HLSLPROGRAM
   #pragma target 3.5
   #pragma vertex Vert
   #pragma fragment Frag
   #pragma multi_compile_instancing
   #pragma multi_compile_fog
   #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
   #pragma multi_compile _ _ADDITIONAL_LIGHTS
   #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
   struct F {float4 clip:SV_POSITION;float3 p:TEXCOORD0;half3 n:TEXCOORD1;half4 ink:COLOR;half fog:TEXCOORD2;};
   F Vert(V v){
    UNITY_SETUP_INSTANCE_ID(v);
    F o;
    o.p=Sway(v);o.n=TransformObjectToWorldNormal(v.normal);
    o.clip=TransformWorldToHClip(o.p);o.fog=ComputeFogFactor(o.clip.z);
    o.ink=v.ink;
    #ifndef UNITY_COLORSPACE_GAMMA
     o.ink.rgb=SRGBToLinear(o.ink.rgb);
    #endif
    if(_ColaresSnap>.5&&_Mode<1.5&&o.clip.w>1.4){
     float2 grid=float2(427,240),ndc=o.clip.xy/o.clip.w;
     o.clip.xy=lerp(ndc,round(ndc*grid)/grid,.31*smoothstep(2,6,o.clip.w))*o.clip.w;
    }
    return o;
   }
   half grain(float2 p){
    float3 v=frac(p.xyx*float3(.1031,.11369,.13787));
    v+=dot(v,v.yzx+19.19);
    return frac((v.x+v.y)*v.z);
   }
   half4 Frag(F f):SV_Target {
    float3 w=f.p;
    half3 n=normalize(f.n);
    half3 view=GetWorldSpaceNormalizeViewDir(w);
    if(dot(n,view)<0)n=-n;
    bool soil=_Mode>1.5;
    Light key=GetMainLight(TransformWorldToShadowCoord(w));
    half woodlight=saturate(dot(n,key.direction));
    half exposure=soil?woodlight:.26+.74*abs(dot(n,key.direction));
    half3 lit=SampleSH(normalize(lerp(n,half3(0,1,0),.47)))*.84;
    lit+=key.color*(exposure*lerp(.25,1.,key.shadowAttenuation)*.59);
    #ifdef _ADDITIONAL_LIGHTS
     InputData inputData=(InputData)0;
     inputData.positionWS=w;
     inputData.normalizedScreenSpaceUV=GetNormalizedScreenSpaceUV(f.clip);
     uint count=GetAdditionalLightsCount();
     LIGHT_LOOP_BEGIN(count)
      Light l=GetAdditionalLight(lightIndex,w);
      lit+=l.color*l.distanceAttenuation*saturate(.12+dot(n,l.direction));
     LIGHT_LOOP_END
    #endif
    float2 plane=w.xz+float2(.34,.68)*w.y;
    half fine=grain(floor(plane*19.));
    half broad=grain(floor(plane*3.24));
    half shade=smoothstep(-.16,.26,sin(plane.x*1.72+sin(w.z*3.3))*.48+sin(w.z*1.57+w.x*.59)*.29+.33*broad);
    half dappling=lerp(.67+.33*shade,1,smoothstep(2.,8.,w.y));
    half3 c=f.ink.rgb*lit*dappling*(.81+.27*fine+.13*broad);
    if(soil){
     half wet=1-f.ink.a;
     c*=1-.19*_ColaresNight.y*(1-wet)*(.41+.59*shade);
     half wave=sin(w.z*27+w.x*8+_Time.y*1.5)*.025;
     half rim=pow(1.-saturate(view.y+wave),3);
     c=lerp(c,c*.33+unity_FogColor.rgb*(.13+rim*.83)+.016*fine,wet);
    }
    else {
     // Cool undersides and warm new growth. Rain picks out the ridges.
     half crown=saturate(w.y*.118);
     half sky=saturate(.21+.79*n.y);
     c*=lerp(half3(.73,.86,.91),half3(1.12,1.05,.81),.56*sky+.44*crown);
     // Translucent leaf edges, strongest where the sky is behind a crown.
     half edge=1-saturate(dot(n,view));
     half back=saturate(dot(-view,key.direction));
     c+=f.ink.rgb*half3(.96,.85,.36)*key.color*key.shadowAttenuation*
        (edge*edge*back*back*sky*crown*.38);
     half coat=saturate(dot(reflect(-view,n),key.direction));
     coat*=coat; coat*=coat; coat*=coat;
     c+=key.color*key.shadowAttenuation*coat*_ColaresNight.y*(.019+.064*broad)*sky;
    }
    return half4(MixFog(c,f.fog),1);
   }
   ENDHLSL
  }
  Pass {
   Name "ShadowCaster"
   Tags {"LightMode"="ShadowCaster"}
   ZWrite On ColorMask 0
   HLSLPROGRAM
   #pragma target 3.5
   #pragma vertex Shadow
   #pragma fragment Depth
   #pragma multi_compile_instancing
   float3 _LightDirection;
   float4 Shadow(V v):SV_POSITION{
    UNITY_SETUP_INSTANCE_ID(v);
    float3 p=ApplyShadowBias(Sway(v),TransformObjectToWorldNormal(v.normal),_LightDirection);
    return TransformWorldToHClip(p);
   }
   half4 Depth():SV_Target{return 0;}
   ENDHLSL
  }
 }
}
