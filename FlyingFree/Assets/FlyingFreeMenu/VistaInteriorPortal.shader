Shader "Flying Free/Vista interior del portal"
{
    Properties
    {
        _MainTex ("Vista del destino", 2D) = "white" {}
        _VistaDerecha ("Vista del ojo derecho", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "Queue"="AlphaTest+5" "RenderType"="Opaque" }
        Cull Off ZWrite On
        Pass
        {
            CGPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"
            sampler2D _MainTex, _VistaDerecha;
            struct Varying { float4 pos:SV_POSITION; float4 pantalla:TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO };
            Varying Vert(appdata_base v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                Varying o;
                UNITY_INITIALIZE_OUTPUT(Varying,o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos=UnityObjectToClipPos(v.vertex);
                o.pantalla=ComputeNonStereoScreenPos(o.pos);
                return o;
            }
            fixed4 Frag(Varying i):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                #if defined(UNITY_STEREO_INSTANCING_ENABLED) || defined(UNITY_STEREO_MULTIVIEW_ENABLED)
                if (unity_StereoEyeIndex == 1) return tex2Dproj(_VistaDerecha, UNITY_PROJ_COORD(i.pantalla));
                #endif
                return tex2Dproj(_MainTex, UNITY_PROJ_COORD(i.pantalla));
            }
            ENDCG
        }
    }
}
