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
float4 _CanoeFlow[8]; // waterline centre, underway flag, projection radius
float _CanoeCutCount, _ColaresDay;
float4 _Batel;
float4 _ColaresGlimmer, _ColaresMoon, _ColaresNight, _ColaresWake;
struct A {float4 positionOS:POSITION;};
struct V {float4 positionCS:SV_POSITION;float3 world:TEXCOORD0;float fog:TEXCOORD1;};
V vert(A a){V o; o.world=TransformObjectToWorld(a.positionOS.xyz);o.world.y+=.035*sin(o.world.x*1.3+_Time.y*1.1)+.025*sin(o.world.z*2.1-_Time.y*.8)+.014*sin(dot(o.world.xz,float2(.58,-.93))+_Time.y*.74);o.positionCS=TransformWorldToHClip(o.world);o.fog=ComputeFogFactor(o.positionCS.z);return o;}
half4 frag(V i):SV_Target {
float2 p=i.world.xz;float t=_Time.y;
// Clip halfway through the RC99 double shell, including the narrow bow stations.
float foam=0,shade=0;
[loop]for(int k=0;k<(int)min(8.0,_CanoeCutCount);k++){
    float4 boat=_CanoeFlow[k];
    float2 delta=p-boat.xy;
    if(boat.w>0 && dot(delta,delta)>boat.w*boat.w)continue;
    float3 local=mul(_WorldToCanoe[k],float4(i.world,1)).xyz;
    float2 q=abs(local.xz);
    if(q.y<=2.70 && q.x<1.44){
        // Interpolate the same 32 cross sections as the mesh. A continuous
        // power curve overshoots the last two chords and cuts outside the stem.
        float station=q.y*(16.0/2.70);
        float2 u=(floor(station)+float2(0,1))*.0625;
        float2 radii=.651*pow(max(.025,cos(u*1.5707963)),.65);
        float2 sheer=.24*u*u*u;
        float f=frac(station);
        float radius=lerp(radii.x,radii.y,f);
        float depth=max(0,lerp(sheer.x,sheer.y,f)-local.y)/.39;
        float halfBeam=radius*sqrt(saturate(1-depth*depth));
        clip(q.x-halfBeam);
        float edge=q.x-halfBeam;
        shade=max(shade,1-smoothstep(.01,.52,edge));
        float wash=sin(31*edge+local.z*4-t*2.7);
        foam+=saturate(wash)*(1-smoothstep(.035,.41,edge))*(.14+boat.z*.36);
    }
    if(boat.z>0 && local.z<1.65){
        float aft=1.65-local.z;
        float wake=q.x-(.49+.29*aft);
        float waves=sin(wake*13+t*3.2+sin(local.z*4.1));
        foam+=smoothstep(.28,.91,waves)*(1-smoothstep(.01,.19+.092*aft,abs(wake)))
            *smoothstep(0,.82,aft)*(1-smoothstep(2,9,aft))*.64;
    }
}
float a=p.x*1.3+t*1.1,b=p.y*2.1-t*.8,c=dot(p,float2(4.2,2.8))+t*1.7;
float slope=cos(dot(p,float2(.58,-.93))+t*.74);
float3 n=normalize(float3(-.046*cos(a)-.045*cos(c)-.008*slope,1,-.053*cos(b)-.03*cos(c)+.013*slope));
float3 view=normalize(_WorldSpaceCameraPos-i.world);
float fres=pow(1-saturate(dot(n,view)),4);
float3 reflection=reflect(-view,n);
float3 lightDir=lerp(normalize(float3(-.4,.34,.6)),_ColaresMoon.xyz,_ColaresNight.x);
float sparkle=pow(saturate(dot(reflection,lightDir)),58);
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
// Tea-coloured eddies mixing with the cooler channel. Discrete pigment bands.
float eddy=sin(p.x*.71+sin(flow*.4)+t*.125)*sin(flow*.39+sin(p.x*.41));
float silt=floor(4*saturate(.48+.37*eddy+.1*fine+.04*crest))*.25;
// Reflection broken by the tide at the southern jetty. No second camera.
if (abs(p.x)<22 && abs(p.y+95)<6.8) {
 float along=abs(p.x);
 float fade=(1-smoothstep(14,22,along))*(1-smoothstep(4.7,6.8,abs(p.y+95)))*reach;
 float pile=length(float2(along-1.42,p.y+95.21-2.62*clamp(round((p.y+95.21)/2.62),-1,1)));
 float rings=smoothstep(.64,.98,sin(22*pile-t*3.2+.65*fine))*(1-smoothstep(.18,1.3,pile));
 float band=abs(p.x+.81+.28*eddy+.08*fine);
 float ray=(1-smoothstep(.07,.45,band))*smoothstep(.54,.96,sin(flow*8+fine));
 col*=1-.29*fade*(1-smoothstep(1.32,1.87,along+.12*eddy));
 col+=fade*(rings*float3(.071,.084,.075)*(.28+.72*_ColaresDay)+ray*float3(.41,.21,.048)*(1-_ColaresDay));
}
float channel=smoothstep(-102,-54,p.x+4*eddy);
col=lerp(col,col*float3(1.32,.85,.63),silt*channel*(.45+.45*_ColaresDay));
if(_ColaresNight.x>.001){
 // A narrow, broken silver path through the dark channel. Fade the bands before aliasing.
 float facing=dot(normalize(-view.xz+float2(0,.0001)),normalize(_ColaresMoon.xz));
 float lane=smoothstep(.974,1,facing+.004*fine);
 float facets=smoothstep(.21,.91,sin(flow*6+t*.71+sin(b)+fine*.72)+.58*fine);
 float wash=smoothstep(.88,1,dot(reflection,_ColaresMoon.xyz));
 float glaze=lane*(.034+.43*facets*reach)*wash;
 col=lerp(col,col*float3(.43,.55,.66)+float3(.38,.564,.672)*glaze*_ColaresMoon.w,_ColaresNight.x);
}
// The igarapé runs N–S. Break the reflection of the trees and the bridge
// into bands of open sky and shade. Both water meshes share these coordinates.
if(abs(p.x-194.5)<4.5 && abs(p.y)<76){
 float across=abs(p.x-194.5+.16*eddy+.038*fine);
 float shore=smoothstep(1.64,3.59,across);
 float bridge=1-smoothstep(1.43,2.41,abs(p.y-8+.087*fine));
 float mirror=sin(p.y*.83+2*reflection.x+.48*eddy+.33*fine);
 float opening=smoothstep(.1,.62,reflection.y+.23*mirror-.39*shore);
 float3 leaf=float3(.038,.076,.048)*(.5+.37*mirror+.15*fine);
 float3 sky=lerp(float3(.164,.25,.252),float3(.32,.183,.092),dusk);
 float3 canopy=lerp(leaf,sky*(.74+.27*ripple),opening);
 float3 creek=lerp(float3(.061,.047,.027),canopy,.43+.49*fres);
 creek+=float3(.055,.067,.055)*crest*(.39+opening);
 creek*=lerp(float3(.17,.24,.34),float3(1,1,1),_ColaresDay);
 creek+=.27*col;
 creek*=1-.52*bridge-.28*shore;
 col=lerp(col,creek,(1-smoothstep(3.49,4.47,across))*(1-smoothstep(72,76,abs(p.y))));
}
if(_ColaresWake.w>.001){
 float radius=length(p-_ColaresWake.xy)+.23*fine;
 float bands=.5+.5*cos(radius*5-_ColaresWake.z);
 float rings=pow(bands,5)*smoothstep(.12,1.9,radius)*(1-smoothstep(2,10,radius));
 col+=float3(.16,.69,.60)*rings*_ColaresWake.w*(.65+.35*fine);
}
// Rings centred on the answering light, and its reflection seen from either shore.
if(_Batel.w>.001){
 float2 rel=p-_Batel.xy;
 float2 toward=_WorldSpaceCameraPos.xz-_Batel.xy;
 toward*=rsqrt(max(.01,dot(toward,toward)));
 float dist=dot(rel,toward);
 float stepWave=length(rel)+.16*fine;
 float band=abs(stepWave-_Batel.z*2.95);
 float fringe=1-smoothstep(.055,.25,min(band,abs(band-.58)));
 float width=abs(dot(rel,float2(-toward.y,toward.x))+.22*fine+.21*sin(b));
 float path=(1-smoothstep(.02,.76+.098*max(0,dist),width))*smoothstep(-.93,.46,dist)*(1-smoothstep(3,16,dist));
 float facet=smoothstep(.02,.84,sin(dist*6.2+t*.81+fine*2)+fine);
 col+=float3(1,.475,.11)*(_Batel.w*(path*(.2+facet)+fringe*(.39+.37*fine)));
}
// Small, staggered rain crowns. Limit their screen frequency beyond the bow.
if(_ColaresNight.y>.26&&dot(p-_WorldSpaceCameraPos.xz,p-_WorldSpaceCameraPos.xz)<256){
 float2 cell=p*2.08;
 float seed=frac(dot(frac(floor(cell)*float2(.117,.371)),float2(23.33,14.71)));
 float age=frac(t*1.41+seed*3.94);
 float2 uv=frac(cell)-.5+.19*float2(seed-.5,frac(seed*6)-.5);
 float rim=1-smoothstep(.015,.049,abs(length(uv)-age*.39));
 col+=float3(.18,.26,.285)*rim*(1-age)*smoothstep(.26,1,_ColaresNight.y)*step(seed,_ColaresNight.y);
}
col*=1-.48*shade;
col+=float3(.43,.52,.42)*foam*(.76+.24*fine)*(.18+.82*_ColaresDay);
// Break the light paths from the four posts into ripples as seen from the boat.
if(p.x>-92 && p.x<-39 && abs(p.y+33.5)<25 && _ColaresDay<.95){
 float strips=0;
 [unroll]for(int j=0;j<4;j++){
    float2 lamp=float2(-50-5*j,-33.5);
    float2 dir=_WorldSpaceCameraPos.xz-lamp;
    dir*=rsqrt(max(.001,dot(dir,dir)));
    float2 rel=p-lamp;
    float progress=dot(rel,dir);
    float streak=abs(dot(rel,float2(dir.y,-dir.x))+.24*fine+.12*sin(b));
    float fade=smoothstep(-.36,.65,progress)*(1-smoothstep(1.2,11,progress));
    strips+=fade*(1-smoothstep(.014,.22+.086*max(0,progress),streak));
 }
 float sparks=smoothstep(.12,.91,sin(length(p-_WorldSpaceCameraPos.xz)*8.9+t+fine*1.5)+fine);
 col+=float3(.94,.42,.114)*strips*(.054+.47*sparks)*(1-_ColaresDay)*reach;
}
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
