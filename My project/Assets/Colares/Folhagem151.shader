Shader "Colares/Folhagem151"
{
    Properties { _BaseColor("Folha",Color)=(.23,.42,.14,1) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #pragma target 3.5
            #pragma multi_compile_fog
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
            CBUFFER_END
            float _ColaresSnap, _ColaresWind;
            float4 _ColaresNight;
            struct Input { float4 p:POSITION; float2 uv:TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Output { float4 p:SV_POSITION; float2 uv:TEXCOORD0; float fog:TEXCOORD1; float3 world:TEXCOORD2; };
            Output Vert(Input v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                Output o;
                float3 w=TransformObjectToWorld(v.p.xyz);
                float phase=_Time.y*1.62+dot(w.xz,float2(.44,.27));
                float front=smoothstep(.22,.98,sin(dot(w.xz,float2(.21,-.113))-_Time.y*.81));
                float flex=v.uv.y*v.uv.y*(1-.91*_ColaresNight.z);
                w.xz+=(float2(sin(phase),cos(phase*.71))*(.043+.115*_ColaresWind)
                    +float2(.17,-.113)*front*_ColaresWind)*flex;
                w.y-=front*flex*.071*_ColaresWind;
                o.world=w;
                o.p=TransformWorldToHClip(w);
                if(o.p.w>1 && _ColaresSnap>.5)
                {
                    float2 grid=float2(427,240);
                    float2 ndc=o.p.xy/o.p.w;
                    o.p.xy=lerp(ndc,round(ndc*grid)/grid,.64*(1-smoothstep(14,54,o.p.w)))*o.p.w;
                }
                o.uv=v.uv;o.fog=ComputeFogFactor(o.p.z);
                return o;
            }
            float4 _ColaresShadow;
            half4 Frag(Output i):SV_Target
            {
                Light sun=GetMainLight();
                float3 normal=normalize(cross(ddy(i.world),ddx(i.world)));
                float rib=1-smoothstep(.01,.055,abs(i.uv.x-.5));
                float stripes=frac((i.uv.y-.09*abs(i.uv.x-.5))*17);
                half3 pigment=_BaseColor.rgb*(.72+.37*i.uv.y+.16*step(.75,stripes)+.65*rib);
                half3 col=pigment*(SampleSH(float3(0,1,0))+.5*sun.color*(.18+abs(dot(normal,sun.direction))));
                // Illuminate nearby leaves with the actual torch, lanterns and apparitions.
                #if defined(_ADDITIONAL_LIGHTS) || USE_CLUSTER_LIGHT_LOOP
                float3 d = i.world - _WorldSpaceCameraPos;
                float distance2 = dot(d,d);
                UNITY_BRANCH if(distance2 < 1024.0)
                {
                    InputData inputData = (InputData)0;
                    inputData.positionWS = i.world;
                    inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.p);
                    half3 local = 0;
                    uint count = GetAdditionalLightsCount();
                    LIGHT_LOOP_BEGIN(count)
                        Light lamp = GetAdditionalLight(lightIndex,i.world,half4(1,1,1,1));
                        half scatter = .27 + .73 * abs(dot(normal,lamp.direction));
                        local += lamp.color * (scatter * lamp.distanceAttenuation * lamp.shadowAttenuation);
                    LIGHT_LOOP_END
                    col += pigment * min(local, 3.0) * (1-smoothstep(540,1024,distance2));
                }
                #endif
                // Wet leaf tips catch the moon only on the edge facing the river.
                float rim=saturate(dot(normal,float3(-.76,.58,.27)));
                col=col*(1-.12*_ColaresNight.y)+half3(.064,.112,.101)*rim*rim*rim*_ColaresNight.x*_ColaresNight.y;
                float2 shadow=(i.world.xz-_ColaresShadow.xz)*float2(.34,.119);
                col*=1-.81*_ColaresShadow.w*(1-smoothstep(.12,1,dot(shadow,shadow)));
                return half4(MixFog(col,i.fog),1);
            }
            ENDHLSL
        }
    }
}
