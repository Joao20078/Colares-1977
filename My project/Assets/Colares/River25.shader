Shader "Colares/River25" {
Properties { _Deep("Deep water",Color)=(.035,.09,.10,1) _Shallow("Surface",Color)=(.16,.25,.24,1) _Moon("Moon reflection",Color)=(.48,.60,.72,1) }
SubShader { Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry"}
Pass { HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_fog
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
CBUFFER_START(UnityPerMaterial)
float4 _Deep,_Shallow,_Moon;
CBUFFER_END
float4 _CanoeCuts[8];
float _CanoeCutCount;
struct A {float4 positionOS:POSITION;};
struct V {float4 positionCS:SV_POSITION;float3 world:TEXCOORD0;float fog:TEXCOORD1;};
V vert(A a){V o; o.world=TransformObjectToWorld(a.positionOS.xyz);o.world.y+=.035*sin(o.world.x*1.3+_Time.y*1.1)+.025*sin(o.world.z*2.1-_Time.y*.8);o.positionCS=TransformWorldToHClip(o.world);o.fog=ComputeFogFactor(o.positionCS.z);return o;}
half4 frag(V i):SV_Target {
float2 p=i.world.xz;float t=_Time.y;
for(int k=0;k<8;k++){if(k>=_CanoeCutCount)break;float4 cut=_CanoeCuts[k];float2 d=p-cut.xy;float s=sin(cut.z),co=cos(cut.z);float x=d.x*co-d.y*s,z=d.x*s+d.y*co;float w=.59*pow(max(.025,cos(clamp(z/2.65,-1,1)*1.5707963)),.65);if(abs(z)<2.60&&abs(x)<w)discard;}
float a=p.x*1.3+t*1.1,b=p.y*2.1-t*.8,c=dot(p,float2(4.2,2.8))+t*1.7;
float3 n=normalize(float3(-.046*cos(a)-.045*cos(c),1,-.053*cos(b)-.03*cos(c)));
float3 view=normalize(_WorldSpaceCameraPos-i.world);
float fres=pow(1-saturate(dot(n,view)),4);
float sparkle=pow(saturate(dot(reflect(-view,n),normalize(float3(-.35,.65,.4)))),45);
float fine=sin(dot(p,float2(7.1,3.4))+t*2.3)*sin(dot(p,float2(2.2,-5.7))-t*1.4);float ripple=.5+.5*sin(a+sin(b)*.8+fine*.35);
float3 col=lerp(_Deep.rgb,_Shallow.rgb,.18+ripple*.18+fres*.5)+_Moon.rgb*sparkle*.45;
col+=_Moon.rgb*pow(saturate(sparkle),.35)*.08;return half4(MixFog(col,i.fog),1);
}
ENDHLSL } } }