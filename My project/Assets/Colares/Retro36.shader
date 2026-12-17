Shader "Colares/Retro36" {
Properties { _MainTex("Image",2D)="white"{} _Levels("Levels",Float)=31 _Dither("Dither",Float)=1 }
SubShader { Tags {"RenderType"="Opaque"} Pass { ZTest Always ZWrite Off Cull Off
CGPROGRAM
#pragma vertex vert_img
#pragma fragment frag
#include "UnityCG.cginc"
sampler2D _MainTex; float4 _MainTex_TexelSize; float _Levels,_Dither;
fixed4 frag(v2f_img i):SV_Target {
float2 p=floor(i.uv*abs(_MainTex_TexelSize.zw));
float2 q=fmod(p,4); float d=fmod(q.x*2+q.y*3,4)*4+fmod(q.x+q.y*2,4);
float3 c=tex2D(_MainTex,i.uv).rgb;
c=floor(saturate(c+(d/16-.5)*_Dither/_Levels)*_Levels+.5)/_Levels;
return float4(c,1);
}
ENDCG
} } }