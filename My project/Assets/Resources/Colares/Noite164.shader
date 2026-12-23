Shader "Colares/Porto ao anoitecer"
{
    Properties { [PerRendererData] _MainTex("Vila", 2D) = "white" {} }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off ZWrite Off ZTest [unity_GUIZTestMode]
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            // Only the menu's camera texture passes through this material.
            sampler2D _MainTex;
            float4 _Pier; // lamp and vanishing point in camera UVs
            float _Clock;
            struct Varyings { float4 clip : SV_POSITION; float2 uv : TEXCOORD0; };
            Varyings vert(float4 position : POSITION, float2 uv : TEXCOORD0)
            {
                Varyings o;
                o.clip = UnityObjectToClipPos(position);
                o.uv = uv;
                return o;
            }
            float rain(float2 uv,float t,float n){
                float2 p=float2((uv.x+.039*uv.y)*n,(uv.y+t*.71)*9);
                float column=floor(p.x);
                p.y+=frac(sin(column*3.71)*629.1)*31;
                float a=frac(sin(column*22.47+floor(p.y)*17.13)*429.9);
                return (1-smoothstep(.03,.24,abs(frac(p.x)-.5)))*smoothstep(.83,.99,a)*(1-frac(p.y));
            }
            float halo(float2 p, float falloff) { return exp2(-dot(p,p)*falloff); }
            half4 frag(Varyings i) : SV_Target
            {
                float2 uv=i.uv;
                float3 raw=tex2D(_MainTex,uv).rgb;
                #ifndef UNITY_COLORSPACE_GAMMA
                    raw=sqrt(max(0,raw));
                #endif
                float y=dot(raw,float3(.24,.62,.14));
                float sky=smoothstep(.4,.71,raw.b)*smoothstep(-.04,.04,raw.b-raw.r+.035);
                float2 scale=float2(1.77778,1);
                float2 road=(uv-_Pier.zw)*scale;
                float2 lamp=(uv-_Pier.xy)*scale;
                float t=_Clock;
                // A narrow bank of moving mist behind the stalls.
                float wind=sin(road.x*21+t*.41)+.4*sin(road.x*44-t*.33);
                float vapour=halo(float2(road.x*.25,road.y+.011*wind),108);
                float3 dusk=raw*float3(.31,.298,.253)+y*float3(.019,.083,.138);
                dusk=lerp(dusk,float3(.092,.17,.208)+float3(.18,.265,.32)*saturate(y*2.6-1.38),sky);
                dusk+=float3(.054,.09,.096)*vapour*smoothstep(.18,.8,y);
                // The light moves behind leaf silhouettes. No flashes or hard cuts.
                float2 glint=road-float2(.027+.084*sin(t*.19),.179+.016*cos(t*.41));
                float visible=sky*(.64+.36*cos(t*.45));
                float glow=halo(glint,78)*.21+halo(glint,2040)*.39+halo(glint,64000)*1.6;
                dusk+=float3(.62,.94,1)*visible*glow;
                float wick=.947+.031*sin(t*3.9)+.022*sin(t*7.3);
                float3 amber=float3(1,.526,.18);
                dusk+=amber*wick*(raw*(halo(lamp,21)*.76+halo(lamp,86)*.32)
                    +halo(lamp,129)*.11+halo(lamp,2320)*.49+halo(lamp,38000)*1.39);
                dusk+=amber*raw*halo(road+float2(.06,.25),15)*.24;
                // Reflected lantern streaks taper into the river below the pier.
                float stripe=sin(uv.y*451+t*2.4+sin(uv.y*143+t));
                float2 rf=lamp+float2(.021*stripe,.235);
                float river=smoothstep(.07,.31,-lamp.y)*smoothstep(.86,.93,1-abs(uv.x-.61));
                dusk+=amber*river*halo(float2(rf.x,rf.y*.21),114)*(.095+.071*stripe);
                float grey=dot(dusk,float3(.27,.6,.13));
                dusk=lerp(dusk,grey*float3(1.19,1.01,.88),.48)+float3(.031,.018,.011);
                dusk+=.092*rain(uv,t,301)+.065*rain(uv,t*1.31,178);
                float2 border=(uv-float2(.61,.52))*float2(1.13,1.58);
                dusk*=saturate(1.09-dot(border,border));
                float grain=frac(52.982*frac(dot(floor(uv*float2(960,540)),float2(.06711056,.00583715))));
                dusk=saturate(floor(dusk*55+grain*1.29)/55);
                #ifndef UNITY_COLORSPACE_GAMMA
                    dusk*=dusk;
                #endif
                return half4(dusk,1);
            }
            ENDHLSL
        }
    }
}
