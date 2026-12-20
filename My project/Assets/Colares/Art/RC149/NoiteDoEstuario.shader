Shader "Colares/Noite do estuario"
{
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Input { float4 positionOS : POSITION; };
            struct Output { float4 positionCS : SV_POSITION; float3 direction : TEXCOORD0; };
            Output Vert(Input input)
            {
                Output o;
                o.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                o.direction = input.positionOS.xyz;
                return o;
            }
            float Hash(float2 p)
            {
                float3 q = frac(p.xyx * float3(.1031,.11369,.13787));
                q += dot(q,q.yzx + 19.19);
                return frac((q.x + q.y)*q.z);
            }
            float Noise(float2 p)
            {
                float2 uv = frac(p);
                uv = uv*uv*(3-2*uv);
                float2 i = floor(p);
                return lerp(lerp(Hash(i),Hash(i+float2(1,0)),uv.x),
                            lerp(Hash(i+float2(0,1)),Hash(i+1),uv.x),uv.y);
            }
            float _ColaresDay;
            half4 Frag(Output i) : SV_Target
            {
                float3 ray = normalize(i.direction);
                float altitude = saturate(ray.y);
                float3 sky = lerp(float3(.028,.054,.058),float3(.004,.009,.023),sqrt(altitude));
                float2 dome = ray.xz / (.45 + altitude);
                float2 cloudUV = dome*float2(3,6) + _Time.y*float2(.003,.0007);
                float clouds = smoothstep(.38,.72,.68*Noise(cloudUV)+.32*Noise(cloudUV*2.8));
                float2 starsUV = dome*140;
                float star = step(.985,Hash(floor(starsUV)))*(1-smoothstep(.035,.18,length(frac(starsUV)-.5)));
                sky += star*altitude*(1-clouds)*.28;
                float alignment = saturate(dot(ray,normalize(float3(-.4,.34,.6))));
                sky += float3(.58,.68,.72)*(smoothstep(.99980,.99992,alignment)+.08*pow(alignment,85));
                float dusk=saturate(1-abs(_ColaresDay-.52)*2.1);
                float3 horizon=lerp(float3(.41,.55,.58),float3(.85,.34,.12),dusk);
                float3 zenith=lerp(float3(.10,.24,.39),float3(.09,.06,.15),dusk);
                float3 daylight=lerp(horizon,zenith,sqrt(altitude));
                daylight+=float3(1,.71,.39)*(.96*smoothstep(.9993,.9997,alignment)+.30*pow(alignment,44));
                daylight=lerp(daylight,lerp(float3(.58,.67,.74),float3(.34,.18,.18),dusk),clouds*.68);
                return half4(lerp(lerp(sky,float3(.018,.030,.041),clouds*.64),daylight,smoothstep(0,.88,_ColaresDay)),1);
            }
            ENDHLSL
        }
    }
}
