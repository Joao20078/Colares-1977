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
                float3 dusk=raw*float3(.19,.22,.23)+y*float3(.019,.083,.138);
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
                float2 border=(uv-float2(.61,.52))*float2(1.13,1.58);
                dusk*=saturate(1.09-dot(border,border));
                float grain=frac(52.982*frac(dot(floor(uv*float2(960,540)),float2(.06711056,.00583715))));
                dusk=saturate(floor(dusk*49+grain)/49);
                #ifndef UNITY_COLORSPACE_GAMMA
                    dusk*=dusk;
                #endif
                return half4(dusk,1);
            }
            ENDHLSL
        }
    }
}
