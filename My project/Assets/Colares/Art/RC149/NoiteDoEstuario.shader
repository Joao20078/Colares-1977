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
            float4 _ColaresNight; // twilight, cloud cover, stillness, inside
            float4 _ColaresMoon;  // xyz direction and attenuation
            half4 Frag(Output i) : SV_Target
            {
                float3 ray=normalize(i.direction);
                float altitude=saturate(ray.y);
                float2 dome=ray.xz/(.45+altitude);
                float2 cloudUV=dome*float2(3,6)+_Time.y*float2(.003,.0007);
                float clouds=smoothstep(.38,.72,.68*Noise(cloudUV)+.32*Noise(cloudUV*2.8));
                float alignment=saturate(dot(ray,normalize(float3(-.4,.34,.6))));
                float3 sky=lerp(float3(.028,.054,.058),float3(.004,.009,.023),sqrt(altitude));
                if(_ColaresNight.x>.001){
                    float wet=_ColaresNight.y;
                    float2 sheet=ray.xz/(.18+altitude);
                    sheet=floor(sheet*255)*.00392157;
                    float2 drift=float2(.012,-.004)*_Time.y;
                    float high=.62*Noise(sheet*1.77+drift)+.25*Noise(sheet*4.7+drift)+.13*Noise(sheet*13.2);
                    float banks=Noise(sheet*float2(1.4,3.2)-drift*.71)*.69+Noise(sheet*7.1-drift)*.31;
                    float dark=smoothstep(.39,.718,banks+wet*.171);
                    float gauze=smoothstep(.27,.702,high+wet*.14);
                    float3 deep=lerp(float3(.026,.047,.057),float3(.005,.009,.016),smoothstep(0,.65,altitude));
                    float2 starUV=dome*121;
                    float key=Hash(floor(starUV));
                    float star=step(.98,key)*(1-smoothstep(.05,.22,length(frac(starUV)-.5)));
                    float belt=1-smoothstep(0,.3,abs(dot(ray,float3(.54,.69,-.49))));
                    float3 stars=(star*(.23+.37*belt)+belt*high*high*.048)*float3(.72,.91,1)*smoothstep(.03,.48,altitude);
                    float3 moon=_ColaresMoon.xyz;
                    float3 east=normalize(cross(float3(0,1,0),moon));
                    float2 disc=float2(dot(ray,east),dot(ray,cross(moon,east)))/.038;
                    float r2=dot(disc,disc);
                    float d=saturate(dot(ray,moon));
                    float rock=Noise(floor(disc*18)/4);
                    float disk=(1-smoothstep(.88,1.07,r2))*step(.95,d);
                    float phase=1-smoothstep(.28,.87,disc.x+disc.y*.19);
                    float3 silver=float3(.58,.84,1);
                    float3 halo=silver*(.048*pow(d,19)+.18*pow(d,135)+.34*pow(d,730));
                    float3 face=lerp(float3(.11,.16,.23),float3(.91,.89,.68)*(.73+rock*.45),phase);
                    float rim=4*gauze*(1-gauze)*pow(d,26);
                    float3 vapor=float3(.052,.085,.136)*(.54+high*.64)+.064*silver*rim;
                    float3 veil=lerp(deep+stars,vapor,gauze*.89);
                    veil+=halo*(1-.6*gauze)+face*disk*(1-.83*gauze);
                    veil=lerp(veil,float3(.009,.02,.037)+halo*.08,dark*.91);
                    veil+=float3(.028,.031,.021)*pow(1-altitude,12);
                    sky=lerp(sky,veil,_ColaresNight.x);
                }else{
                    float2 starsUV=dome*140;
                    sky+=step(.985,Hash(floor(starsUV)))*(1-smoothstep(.035,.18,length(frac(starsUV)-.5)))*altitude*(1-clouds)*.28;
                    sky+=float3(.58,.68,.72)*(smoothstep(.99980,.99992,alignment)+.08*pow(alignment,85));
                }
                float dusk=smoothstep(0,1,1-abs(_ColaresDay-.52)*3.57);
                float noon=saturate(1-abs(_ColaresDay-.79)*4.76);
                float3 horizon=lerp(lerp(float3(.59,.635,.57),float3(.44,.536,.56),noon),float3(.78,.385,.195),dusk);
                float3 zenith=lerp(lerp(float3(.163,.247,.319),float3(.107,.179,.239),noon),float3(.133,.104,.152),dusk);
                float3 daylight=lerp(horizon,zenith,sqrt(altitude));
                // Fade the direct sun below the cloud bank before the moon resolves.
                daylight+=float3(1,.71,.39)*(.96*smoothstep(.40,.56,_ColaresDay)*smoothstep(.9993,.9997,alignment)+.30*pow(alignment,44));
                daylight=lerp(daylight,lerp(float3(.58,.67,.74),float3(.34,.212,.196),dusk),saturate(clouds*.72+_ColaresNight.y*.24));
                float3 color=lerp(lerp(sky,float3(.018,.030,.041),clouds*.64*(1-_ColaresNight.x)),daylight,smoothstep(0,.88,_ColaresDay));
                // Mangroves across the open channel. Quantize the tree line, not camera rotation.
                if(ray.y<.086 && ray.x<-.18){
                    float2 edge=floor(ray.xz*647.)/647.;
                    float bank=Noise(edge*4.8);
                    float crowns=Noise(edge*69.)*.65+Hash(floor(edge*227.))*.35;
                    float ridge=.006+.045*bank*bank+.011*crowns;
                    float gap=smoothstep(.21,.41,bank);
                    float nearer=1-smoothstep(ridge-.003,ridge+.0015,ray.y);
                    float behind=1-smoothstep(ridge+.002,ridge+.014,ray.y);
                    float3 distant=lerp(float3(.026,.055,.063),float3(.187,.328,.296),_ColaresDay);
                    float haze=(.21*behind+.53*nearer)*gap*smoothstep(.18,.48,-ray.x)*(1-.46*_ColaresNight.y);
                    color=lerp(color,distant,haze);
                }
                return half4(color,1);
            }
            ENDHLSL
        }
    }
}
