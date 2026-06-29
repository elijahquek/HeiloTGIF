Shader "Custom/VignetteIris"
{
    Properties
    {
        _Radius      ("Iris Radius",   Float)      = 1.1
        _Softness    ("Edge Softness", Float)      = 0.04
        _AspectRatio ("Aspect Ratio",  Float)      = 1.777

        // Required by Unity UI masking system
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _StencilComp     ("Stencil Comparison", Float) = 8
        _Stencil         ("Stencil ID",         Float) = 0
        _StencilOp       ("Stencil Operation",  Float) = 0
        _StencilWriteMask("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask",  Float) = 255
        _ColorMask       ("Color Mask",         Float) = 15
    }

    SubShader
    {
        Tags
        {
            "Queue"           = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType"      = "Transparent"
            "PreviewType"     = "Plane"
        }

        Stencil
        {
            Ref       [_Stencil]
            Comp      [_StencilComp]
            Pass      [_StencilOp]
            ReadMask  [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull     Off
        Lighting Off
        ZWrite   Off
        ZTest    [unity_GUIZTestMode]
        Blend    SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            CGPROGRAM
            #pragma vertex   vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            struct appdata_t
            {
                float4 vertex : POSITION;
                float2 uv     : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex        : SV_POSITION;
                float2 uv            : TEXCOORD0;
                float4 worldPosition : TEXCOORD1;
            };

            float  _Radius;
            float  _Softness;
            float  _AspectRatio;
            float4 _ClipRect;

            v2f vert(appdata_t v)
            {
                v2f o;
                o.vertex        = UnityObjectToClipPos(v.vertex);
                o.uv            = v.uv;
                o.worldPosition = v.vertex;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                // UV centred at (0,0); x scaled by aspect ratio so the iris is circular
                float2 uv  = i.uv - 0.5;
                uv.x      *= _AspectRatio;
                float dist = length(uv);

                // dist < _Radius  → inside the iris window → transparent (shows scene)
                // dist >= _Radius → outside the iris window → black vignette
                float alpha = smoothstep(_Radius - _Softness, _Radius + _Softness, dist);

                // Respect UI clip rect
                alpha *= UnityGet2DClipping(i.worldPosition.xy, _ClipRect);

                return fixed4(0.0, 0.0, 0.0, alpha);
            }
            ENDCG
        }
    }
}
