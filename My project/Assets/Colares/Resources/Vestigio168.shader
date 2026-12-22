Shader "Colares/Reflexos no papel" {
 Properties { _Trace("Capítulo, tempo, exposição, movimento", Vector) = (0,0,1,1)
              _Hue("Luz",Color)=(1,.74,.45,1) }
 SubShader {
  Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+4" "RenderType"="Transparent" }
  Pass {
   Blend One One
   Cull Off ZWrite Off
   HLSLPROGRAM
   #pragma vertex Vert
   #pragma fragment Frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   CBUFFER_START(UnityPerMaterial)
   float4 _Trace;
   half4 _Hue;
   CBUFFER_END
   struct Out {float4 positionCS:SV_POSITION;float2 uv:TEXCOORD0;};
   Out Vert(float4 positionOS:POSITION,float2 uv:TEXCOORD0){
    Out o;o.positionCS=TransformObjectToHClip(positionOS.xyz);o.uv=uv;return o;
   }
   float band(float x,float width){return 1-smoothstep(width,width+.023,abs(x));}
   half4 Frag(Out i):SV_Target {
    float2 p=(floor(i.uv*float2(96,72))+.5)/float2(96,72)-.5;
    float t=(_Trace.y-.5)*_Trace.w;
    float x=p.x-.38*t,y=p.y;
    float edge=1-smoothstep(.29,.49,max(abs(p.x),abs(y)));
    float grain=frac(52.982*frac(dot(floor(i.uv*float2(96,72)),float2(.06711,.00583))));
    float v;
    if(_Trace.x<.5){ // Blades of a shutter
     v=band(frac((x+.52*y)*5.3)-.5,.079)*band(y,.274);
    }else if(_Trace.x<1.5){
     v=band(frac((y+.07*sin(16*x+6*t)+t*.35)*6)-.5,.054)
       +.7*band(frac((y-.06*sin(x*9)+x*.22-t*.3)*4)-.5,.046);
    }else if(_Trace.x<2.5){
     v=band(y,.102)*(band(frac(x*19)-.5,.043)+band(x-.42*t,.014))+.22*band(y,.013);
    }else if(_Trace.x<3.5){
     float bank=.05+.035*cos(18*x)+.012*sin(39*x);
     float trail=band(x+.058*sin(67*y-12*t),.058+.18*abs(y));
     v=y>bank?(.24+band(length(float2(x,y-.155)),.052)):trail*grain;
    }else if(_Trace.x<4.5){
     v=band(frac((y+.1*x)*11)-.5,.074)*band(y,.215)*(1-band(x-.7*t,.073));
    }else if(_Trace.x<5.5){
     v=band(x,.126)*band(max(y,0)+abs(x),.278)*(.22+.7*band(x+.018*sin(y*9+6*t),.016));
    }else if(_Trace.x<6.5){
     float leaf=y+x*.65+.06*sin(9*x+4*t);
     v=band(frac(leaf*4)-.5,.08)*band(x,.24)+band(abs(x)-.08,.017)*band(y,.08);
    }else{
     float2 cell=frac(float2(x*12,y*7))-.5;
     v=band(cell.x,.24)*band(cell.y,.14)*step(x,.14-1.22*t)*band(y,.18)*(.4+grain);
    }
    return half4(_Hue.rgb*(_Trace.z*edge*(.012+.48*v)*(.55+.45*grain)),0);
   }
   ENDHLSL
  }
 }
}
