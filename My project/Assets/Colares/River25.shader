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
float4x4 _WorldToCanoe[8];
float _CanoeCutCount, _ColaresDay;
float4 _ColaresGlimmer;
struct A {float4 positionOS:POSITION;};
struct V {float4 positionCS:SV_POSITION;float3 world:TEXCOORD0;float fog:TEXCOORD1;};
V vert(A a){V o; o.world=TransformObjectToWorld(a.positionOS.xyz);o.world.y+=.035*sin(o.world.x*1.3+_Time.y*1.1)+.025*sin(o.world.z*2.1-_Time.y*.8)+.014*sin(dot(o.world.xz,float2(.58,-.93))+_Time.y*.74);o.positionCS=TransformWorldToHClip(o.world);o.fog=ComputeFogFactor(o.positionCS.z);return o;}
half4 frag(V i):SV_Target {
float2 p=i.world.xz;float t=_Time.y;
// Clip between the inside and outside skins of the RC99 hull, following the rocking boat.
for(int k=0;k<8;k++){
    if(k>=_CanoeCutCount)break;
    float3 local=mul(_WorldToCanoe[k],float4(i.world,1)).xyz;
    if(abs(local.z)>2.70 || abs(local.x)>.69)continue;
    float u=abs(local.z)/2.70;
    float radius=.662*pow(max(.025,cos(u*1.5707963)),.65);
    float depth=max(0,.24*u*u*u-local.y)/.402;
    if(local.x*local.x < radius*radius*(1-depth*depth))discard;
}
float a=p.x*1.3+t*1.1,b=p.y*2.1-t*.8,c=dot(p,float2(4.2,2.8))+t*1.7;
float slope=cos(dot(p,float2(.58,-.93))+t*.74);
float3 n=normalize(float3(-.046*cos(a)-.045*cos(c)-.008*slope,1,-.053*cos(b)-.03*cos(c)+.013*slope));
float3 view=normalize(_WorldSpaceCameraPos-i.world);
float fres=pow(1-saturate(dot(n,view)),4);
float sparkle=pow(saturate(dot(reflect(-view,n),normalize(float3(-.4,.34,.6)))),58);
float fine=sin(dot(p,float2(7.1,3.4))+t*2.3)*sin(dot(p,float2(2.2,-5.7))-t*1.4);float ripple=.5+.5*sin(a+sin(b)*.8+fine*.35);
float3 col=lerp(_Deep.rgb,_Shallow.rgb,.18+ripple*.18+fres*.5)+_Moon.rgb*sparkle*.45;
float shimmer=.72+.28*fine;
col+=_Moon.rgb*pow(saturate(sparkle),.35)*.13*shimmer;
float dusk=saturate(1-abs(_ColaresDay-.52)*2.1);
float3 surface=lerp(float3(.17,.28,.29),float3(.35,.17,.09),dusk);
col+=surface*(.37+.28*ripple+fres*.75)*_ColaresDay;
// Narrow ripples carried along the bank. Suppress subpixel glints at the horizon.
float flow=p.y-t*.51+.23*sin(a)+.18*sin(p.x*.62-p.y*.52);
float reach=1-smoothstep(15,50,length(_WorldSpaceCameraPos-i.world));
float crest=smoothstep(.67,.97,sin(flow*13+fine))*smoothstep(.34,.88,slope+fine*.3);
float bank=smoothstep(-68,-51,p.x+.45*sin(b));
col=lerp(col,col*float3(1.24,.96,.71),bank);
col+=lerp(_Moon.rgb,float3(.96,.75,.54),dusk)*crest*(.038+.153*fres)*reach;
float3 toSignal=_ColaresGlimmer.xyz-i.world;
float spec=saturate(dot(reflect(-view,n),normalize(toSignal+float3(0,.001,0))));
col+=float3(.18,.56,.52)*_ColaresGlimmer.w*pow(spec,36)*(.65+.35*fine);
// Break the projected path into short bands on the wave crests.
if(_ColaresGlimmer.w>.001){
 float2 ray=_ColaresGlimmer.xz-_WorldSpaceCameraPos.xz;
 float2 offset=p-_WorldSpaceCameraPos.xz;
 float along=dot(offset,ray)/max(.1,dot(ray,ray));
 float width=1.25+5*saturate(along);
 float crossTrack=length(offset-ray*along)+fine*.63+sin(b)*.35;
 float streak=saturate(1-abs(crossTrack)/width)*smoothstep(.02,.3,along)*(1-smoothstep(.86,1.04,along));
 float facets=smoothstep(.26,.88,sin(length(offset)*5.3+t*1.8+fine*1.5)+fine*.62);
 col+=float3(.33,.81,.9)*streak*streak*(.13+facets)*_ColaresGlimmer.w;
}
col+=float3(.013,.019,.018)*fres*ripple;return half4(MixFog(col,i.fog),1);
}
ENDHLSL } } }