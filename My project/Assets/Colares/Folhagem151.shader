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
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
            CBUFFER_END
            float _ColaresSnap, _ColaresWind;
            struct Input { float4 p:POSITION; float2 uv:TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Output { float4 p:SV_POSITION; float2 uv:TEXCOORD0; float fog:TEXCOORD1; float3 world:TEXCOORD2; };
            Output Vert(Input v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                Output o;
                float3 w=TransformObjectToWorld(v.p.xyz);
                float phase=_Time.y*1.62+dot(w.xz,float2(.44,.27));
                w.xz+=float2(sin(phase),cos(phase*.71))*v.uv.y*v.uv.y*(.05+.13*_ColaresWind);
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
                float2 shadow=(i.world.xz-_ColaresShadow.xz)*float2(.34,.119);
                col*=1-.81*_ColaresShadow.w*(1-smoothstep(.12,1,dot(shadow,shadow)));
                return half4(MixFog(col,i.fog),1);
            }
            ENDHLSL
        }
    }
}
