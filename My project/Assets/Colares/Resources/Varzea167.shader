Shader "Colares/Varzea" {
 Properties { [HideInInspector] _Radial ("Margem", Float) = 1 }
 SubShader {
  Tags {"Queue"="Transparent-20" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline"}
  Pass {
   ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_fog
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   CBUFFER_START(UnityPerMaterial)
    float _Radial;
   CBUFFER_END
   float4 _ColaresNight, _ColaresBeam, _BeamTarget;
   struct A { float3 position:POSITION; float2 uv:TEXCOORD0; };
   struct V { float4 clip:SV_POSITION; float3 world:TEXCOORD0; float2 ring:TEXCOORD1; half fog:TEXCOORD2; };
   V vert(A a) {
    V v;
    v.world=TransformObjectToWorld(a.position);
    v.clip=TransformWorldToHClip(v.world);
    v.ring=a.uv*2-1;
    v.fog=ComputeFogFactor(v.clip.z);
    return v;
   }
   float seed(float2 p) {
    float3 v=frac(float3(p.xyx)*float3(.1031,.103,.0973));
    v+=dot(v,v.yzx+33.33);
    return frac((v.x+v.y)*v.z);
   }
   half4 frag(V v):SV_Target {
    // The landing is one world-space mesh. The street pools have individual polar UVs.
    float2 p=floor(v.world.xz*42)/42;
    float grain=seed(floor(p*float2(6,11)));
    float bank=dot(v.ring,v.ring)*_Radial;
    float rim=smoothstep(.26,.91,bank+.19*(grain-.4));
    float3 eye=GetWorldSpaceNormalizeViewDir(v.world);
    float horizon=saturate(1.06-abs(eye.y)*1.34);
    float dark=_ColaresNight.x, rain=_ColaresNight.y;
    float ripple=sin(p.y*41+p.x*9+sin(p.x*6)+_Time.y*1.3);
    float canopy=sin(p.x*4.5+p.y*2.2+ripple*.26)+sin(p.y*7-p.x*1.7);
    float sky=horizon*(.39+.26*smoothstep(-1.2,.68,canopy)+.05*ripple);
    half3 earth=half3(.114,.068,.032)*(.8+.31*grain);
    half3 pool=lerp(earth,half3(.205,.254,.238),sky*(1-rim));
    pool=lerp(pool,pool*half3(.076,.123,.207),dark);
    // One broken silver edge per rain ring, snapped to the same texels as the bank.
    float2 cell=p*2;
    float age=frac(_Time.y*.87+seed(floor(cell)));
    float ring=abs(length(frac(cell)-.5)-age*.42);
    pool+=half3(.082,.091,.09)*rain*(1-age)*step(ring,.04)*(1-rim)*(1-.78*dark);
    float3 beam=_BeamTarget.xyz-_ColaresBeam.xyz;
    float3 at=v.world-_ColaresBeam.xyz;
    float along=dot(at,beam)*rsqrt(max(.0001,dot(beam,beam)));
    float glint=smoothstep(.89,.99,along*rsqrt(max(.001,dot(at,at))));
    glint*=_ColaresBeam.w*saturate(_BeamTarget.w+.2-along)/(1+.095*dot(at,at));
    pool+=half3(.19,.144,.078)*glint*(1-.58*rim);
    return half4(MixFog(pool,v.fog),(.68+.18*rain)*(1-rim*.9));
   }
   ENDHLSL
  }
 }
}
