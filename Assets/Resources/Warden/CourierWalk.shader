Shader "Regrow/Courier Walk"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        [HideInInspector] _RendererColor ("Renderer Color", Color) = (1,1,1,1)
        [HideInInspector] _Flip ("Flip", Vector) = (1,1,1,1)
        [PerRendererData] _StepPose ("Stride", Vector) = (0,0,0,0)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "CanUseSpriteAtlas"="False" }
        Cull Off
        Lighting Off
        ZWrite Off
        Blend One OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex SpriteVert
            #pragma fragment WalkFragment
            #include "UnitySprites.cginc"

            float4 _StepPose;

            fixed4 WalkFragment(v2f input) : SV_Target
            {
                float2 uv = input.texcoord;
                // Opposed boot steps taper out beneath the cape; the face stays undistorted.
                float lowerLeg = (1 - smoothstep(.08, .29, uv.y)) * _StepPose.z;
                float foot = smoothstep(.47, .54, uv.x) * 2 - 1;
                uv.x -= lowerLeg * foot * _StepPose.x * .057;
                uv.y -= lowerLeg * max(0, foot * _StepPose.y) * .032;
                fixed4 c = SampleSpriteTexture(uv) * input.color;
                c.a *= step(0, uv.y);
                c.rgb *= c.a;
                return c;
            }
            ENDCG
        }
    }
    Fallback "Sprites/Default"
}
