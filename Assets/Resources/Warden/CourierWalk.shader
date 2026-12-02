Shader "Regrow/Courier Walk"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        [HideInInspector] _RendererColor ("Renderer Color", Color) = (1,1,1,1)
        [HideInInspector] _Flip ("Flip", Vector) = (1,1,1,1)
        [PerRendererData] _ArtSize ("Sprite dimensions", Vector) = (1,1,0,0)
        [PerRendererData] _StepPose ("Stride", Vector) = (0,0,0,0)
        [PerRendererData] _LimbPose ("Hips and shoulders", Vector) = (0,0,0,0)
        [PerRendererData] _KneePose ("Knees", Vector) = (0,0,0,0)
        [PerRendererData] _ClothPose ("Fabric and head", Vector) = (0,0,0,0)
        [PerRendererData] _SurfaceLight ("Water wind and facing", Vector) = (0,0,1,0)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent"
               "CanUseSpriteAtlas"="False" "DisableBatching"="True" }
        Cull Off
        Lighting Off
        ZWrite Off
        Blend One OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex CourierVertex
            #pragma fragment CourierFragment
            #include "UnitySprites.cginc"

            float4 _ArtSize, _StepPose, _LimbPose, _KneePose, _ClothPose, _SurfaceLight;
            float4 _MainTex_TexelSize;

            float2 Turn(float2 positionUV, float2 pivot, float angle)
            {
                float2 offset = (positionUV - pivot) * _ArtSize.xy;
                float s, c;
                sincos(angle, s, c);
                return pivot + float2(offset.x * c - offset.y * s, offset.x * s + offset.y * c) / _ArtSize.xy;
            }

            v2f CourierVertex(appdata_t input)
            {
                float2 uv = input.texcoord, p = uv;
                // Bind the boots to the shins and the shins to the hips. The centre
                // between the two boots is transparent in every costume.
                float nearSide = smoothstep(.46, .52, uv.x);
                float2 hip = float2(lerp(.423, .568, nearSide), .223);
                float2 knee = float2(lerp(.382, .586, nearSide), .132);
                float leg = 1 - smoothstep(.175, .257, uv.y);
                float shin = 1 - smoothstep(.099, .156, uv.y);
                p = Turn(p, knee, lerp(_KneePose.x, _KneePose.y, nearSide) * shin);
                p = Turn(p, hip, lerp(_LimbPose.x, _LimbPose.y, nearSide) * leg);

                // The brooch and belt anchor the fabric. The hanging sleeves, cloak
                // edges and hands travel together around their respective shoulders.
                float sleeve = smoothstep(.09, .25, abs(uv.x - .50)) *
                    smoothstep(.16, .242, uv.y) * (1 - smoothstep(.462, .535, uv.y));
                float right = step(.50, uv.x);
                float2 shoulder = float2(lerp(.39, .61, right), .49);
                p = Turn(p, shoulder, lerp(_LimbPose.z, _LimbPose.w, right) * sleeve);
                float hem = smoothstep(.09, .27, abs(uv.x - .50)) *
                    smoothstep(.155, .225, uv.y) * (1 - smoothstep(.29, .48, uv.y));
                p.x += hem * (.039 * _ClothPose.x + .012 * _ClothPose.w);
                p.y += hem * (.033 * _ClothPose.y + .007 * _StepPose.y * (right * 2 - 1));

                // Hair tips and sprout follow the skull a fraction of a beat later.
                float tips = smoothstep(.17, .37, abs(uv.x - .53)) *
                    smoothstep(.493, .56, uv.y) * (1 - smoothstep(.68, .82, uv.y));
                float sprout = smoothstep(.87, .97, uv.y);
                p.x += (tips * .051 + sprout * .051) * _ClothPose.x;
                p.y += tips * (.024 * _ClothPose.y + .005 * _StepPose.x);
                p = Turn(p, float2(.53, .528), _ClothPose.z * smoothstep(.50, .585, uv.y));
                input.vertex.xy += p - uv;
                return SpriteVert(input);
            }

            fixed4 CourierFragment(v2f input) : SV_Target
            {
                float2 uv = input.texcoord;
                fixed4 c = SampleSpriteTexture(uv) * input.color;
                float facing = _SurfaceLight.z;
                float litSide = saturate(.5 - (uv.x - .5) * facing);
                // A cool fill below the collar and a warm grazing edge preserve the
                // brushwork. The edge keeps its world direction when the courier turns.
                float fill = saturate(.56 * uv.y + .44 * litSide);
                c.rgb *= lerp(float3(.75,.83,.92), float3(1.10,1.05,.98), fill);
                float2 edgeOffset = max(_MainTex_TexelSize.xy, fwidth(uv) * .72);
                float border = saturate(c.a - SampleSpriteTexture(uv + edgeOffset * float2(-facing,1)).a);
                c.rgb += border * lerp(float3(.23,.19,.10), float3(.15,.29,.31), _SurfaceLight.x);
                float belowCape = 1 - smoothstep(.15,.25,uv.y);
                float footDepth = smoothstep(.44,.53,uv.x) * .06 + .055 * _StepPose.x * sign(uv.x-.49) * _StepPose.z;
                c.rgb *= 1 - belowCape * (.065 + footDepth);
                float waterBand = sin(uv.y * 24 + sin(uv.x * 11 + _Time.y * 2.1) - _Time.y * 3.0);
                c.rgb += _SurfaceLight.x * (float3(0,.028,.045) + float3(.009,.058,.064) * smoothstep(.52,1,waterBand));
                c.rgb += _SurfaceLight.y * float3(.055,.031,.078) * smoothstep(.46,.90,uv.y);
                c.rgb *= c.a;
                return c;
            }
            ENDCG
        }
    }
    Fallback "Sprites/Default"
}
