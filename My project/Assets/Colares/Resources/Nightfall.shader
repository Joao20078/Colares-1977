Shader "Colares/Ar do estuario" {
 SubShader {
  Tags {"Queue"="Transparent-5" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline"}
  Pass {
   ZWrite Off Cull Off Blend One OneMinusSrcAlpha
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   float4 _ColaresNight; // dark, rain, hush, indoors
   float4 _ColaresVigil;
   float4 _NightShaft;   // base in world space and intensity
   float _ColaresDay;
   float4 _NightSpread;  // width, height, horizontal lean
   float4 _ColaresBeam, _BeamTarget;
   struct A {float3 anchor:POSITION;float2 corner:TEXCOORD0;float4 settings:TEXCOORD1;};
   struct V {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float3 data:TEXCOORD1;};
   V vert(A a){
    V o;
    float3 p=a.anchor;
    float t=_Time.y,k=a.settings.z,s=a.settings.w;
    float2 scale=a.settings.xy;
    float opacity=_ColaresNight.x;
    if(k>3.5){
     float part=a.settings.x;
     float3 axis=_BeamTarget.xyz-_ColaresBeam.xyz;
     float radius=.033+part*length(axis)*.29;
     float3 right=UNITY_MATRIX_I_V._m00_m10_m20;
     float3 up=UNITY_MATRIX_I_V._m01_m11_m21;
     p=_ColaresBeam.xyz+part*axis+(right*a.corner.x+up*a.corner.y)*radius;
     opacity*=_ColaresBeam.w*(.016+.011*_ColaresNight.y)*(1-.45*part);
     o.pos=opacity>.0002?TransformWorldToHClip(p):float4(0,0,0,1);
     o.uv=a.corner;o.data=float3(k,s,opacity);
     return o;
    }
    if(k<.5){
     p.xz+=float2(sin(t*.117+s),cos(t*.155+2*s))*1.5;
     float band=1-smoothstep(.2,1,abs(_ColaresDay-.91)*2.9);
     opacity=(.076+.075*band+.135*opacity+.18*_ColaresNight.y)*(1-.73*_ColaresNight.w);
    }else if(k<1.5){
     p+=float3(.83*sin(t*.73+s),.31*sin(t*1.28+3*s),.64*cos(t*.83+2*s));
     float pulse=saturate(.5+.5*sin(t*(1.28+frac(s)*1.9)+s));
     opacity*=pulse*pulse*(1-_ColaresNight.z)*(1-_ColaresNight.y*.8);
    }else if(k<2.5){
     opacity*=1-.78*_ColaresNight.z;
     if(_ColaresVigil.w>0){
      float radius=length(p.xz-_ColaresVigil.xy);
      float lag=_ColaresVigil.z-2.47*(1-saturate(radius/35.));
      opacity*=1-_ColaresVigil.w*smoothstep(0,.67,lag)*smoothstep(0,1.36,3.44-lag)*(1-saturate((radius-34)/13));
     }
    }else{
     p=_NightShaft.xyz;
     opacity*=_NightShaft.w;
     scale=_NightSpread.xy;
     p.y+=scale.y*.5;
    }
    float3 dir=_WorldSpaceCameraPos-p;
    float dist=length(dir);
    if(k<.5)opacity*=smoothstep(4,13,dist)*(1-smoothstep(51,91,dist));
    else if(k<1.5)opacity*=smoothstep(1,3,dist)*(1-smoothstep(13,28,dist));
    else if(k<2.5)opacity*=smoothstep(.7,1.8,dist)*(1-smoothstep(26,51,dist));
    float3 right=normalize(float3(-dir.z,0,dir.x)+float3(.0001,0,0));
    float2 delta=a.corner*scale*.5;
    if(k>2.5)delta.x+=_NightSpread.z*(a.corner.y*.5+.5);
    // Match the point of the flame, but keep the halo in front of the glass.
    if(k>1.5&&k<2.5)p+=dir/max(.01,dist)*.14;
    p+=right*delta.x+float3(0,delta.y,0);
    o.pos=opacity>.002?TransformWorldToHClip(p):float4(0,0,0,1);
    o.uv=a.corner;o.data=float3(k,s,opacity);
    return o;
   }
   float hash(float2 p){float3 a=frac(p.xyx*float3(.129,.131,.123));a+=dot(a,a.yzx+19.19);return frac((a.x+a.y)*a.z);}
   float noise(float2 p){
    float2 i=floor(p),f=frac(p);f=f*f*(3-2*f);
    return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);
   }
   half4 frag(V i):SV_Target{
    float2 p=i.uv;
    float d=dot(p,p),k=i.data.x,s=i.data.y,a=i.data.z;
    if(k<.5){
     float2 uv=floor(p*float2(192,43))/float2(192,43);
     float2 roll=uv*float2(4,1.4)+float2(s+_Time.y*.086,s);
     float v=noise(roll)*.7+noise(2.9*roll-_Time.y*.16)*.3;
     float edge=saturate(1-p.x*p.x)*(1-smoothstep(.12,1,abs(p.y+(v-.5)*.42)));
     float opacity=a*edge*smoothstep(.13,.83,v);
     return half4(lerp(float3(.074,.128,.148),float3(.305,.361,.325),_ColaresDay)*opacity,opacity);
    }
    if(k<1.5){
     float glow=exp2(-d*188)+.095*exp2(-d*11);
     return half4(float3(.76,1,.22)*a*glow,0);
    }
    if(k<2.5)return half4(float3(1,.41,.092)*a*(.37*exp2(-d*19)+.086*exp2(-d*5)),0);
    if(k>3.5){
     float haze=exp2(-d*6)*saturate(1-d);
     return half4(float3(.94,.77,.49)*haze*a,0);
    }
    float u=p.y*.5+.5;
    float width=lerp(.86,.24,u);
    float q=p.x/width;
    float ribs=.65+.35*sin(29*q+_Time.y*.64+1.4*sin(7*q));
    float ray=exp2(-q*q*5)*(.5*ribs+.8*exp2(-q*q*35));
    float edge=smoothstep(0,.22,u)*(1-smoothstep(.83,1,u));
    return half4(float3(.24,.8,.9)*ray*a*edge*(.19+u*.65),0);
   }
   ENDHLSL
  }
 }
}
