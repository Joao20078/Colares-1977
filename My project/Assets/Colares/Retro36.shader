Shader "Colares/Retro36" {
Properties { _Strength("Strength",Float)=1  _MainTex("Image",2D)="white"{} _Levels("Levels",Float)=31 _Dither("Dither",Float)=1 _Analog("Analog",Float)=0 _Signal("Signal",Float)=0 _Clock("Clock",Float)=0 }
SubShader { Tags {"RenderType"="Opaque"} Pass { ZTest Always ZWrite Off Cull Off
CGPROGRAM
#pragma vertex vert_img
#pragma fragment frag
#include "UnityCG.cginc"
sampler2D _MainTex; float4 _MainTex_TexelSize; float _Strength,_Levels,_Dither,_Analog,_Signal,_Clock,_Exposure176,_Warp176;
float noise(float2 p){return frac(sin(dot(p,float2(12.9898,78.233)))*43758.5453); }
fixed4 frag(v2f_img i):SV_Target {
float2 p=floor(i.uv*abs(_MainTex_TexelSize.zw));
// Ordered 4x4 Bayer threshold in source pixels. Center the offsets to avoid a dark bias.
float2 lo=fmod(p,2),hi=fmod(floor(p*.5),2);
float d=4*(2*abs(lo.x-lo.y)+lo.y)+2*abs(hi.x-hi.y)+hi.y;
float2 uv=i.uv;
float row=floor(uv.y*48);
float drift=sin(uv.y*19+_Clock*1.5)*.0015*_Warp176;
float band=smoothstep(.75,.98,noise(float2(row,floor(_Clock*2))));
uv.x+=drift+band*_Signal*.009;
float offset=(.0015*_Warp176+.003*_Signal);
float3 c=float3(tex2D(_MainTex,saturate(uv+float2(offset,0))).r,tex2D(_MainTex,saturate(uv)).g,tex2D(_MainTex,saturate(uv-float2(offset,0))).b);
// This pass presents the linear camera texture through IMGUI in display space.
#ifndef UNITY_COLORSPACE_GAMMA
c=LinearToGammaSpace(max(c,0));
#endif
float grain=noise(p+floor(_Clock*12))-.5;
c+=grain*(.035*_Analog+.025*_Signal);
c*=1-.045*_Analog*fmod(p.y,2);
float2 edge=i.uv*2-1;c*=1-.12*_Analog*dot(edge,edge);
float luma=dot(c,float3(.299,.587,.114));
float amount=_Dither*lerp(.45,1,smoothstep(.015,.18,luma))*(1-.38*smoothstep(.72,.97,luma));
c=lerp(c,floor(saturate(c+((d+.5)/16-.5)*amount/_Levels)*_Levels+.5)/_Levels,_Strength);
return float4(c*_Exposure176,1);
}
ENDCG
} } }