Shader "Hidden/FlyingFree/Estanque"
{
    SubShader
    {
        Tags {"Queue"="Transparent" "RenderType"="Transparent"}
        Cull Back ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float TiempoEstanque360;
            struct v2f {float4 p:SV_POSITION;float3 w:TEXCOORD0;UNITY_VERTEX_OUTPUT_STEREO};
            v2f vert(appdata_base v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                v2f o;
                UNITY_INITIALIZE_OUTPUT(v2f, o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.p=UnityObjectToClipPos(v.vertex);
                o.w=mul(unity_ObjectToWorld,v.vertex).xyz;
                return o;
            }
            fixed4 frag(v2f i):SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float angle=abs(normalize(_WorldSpaceCameraPos-i.w).y);
                float t=TiempoEstanque360*.86;
                float ola=pow(saturate(.5+.5*sin(i.w.x*3.1+i.w.z*1.7+sin(i.w.z*1.35-t)+t)),17);
                float3 agua=lerp(float3(.12,.53,.48),float3(.58,.79,.73),ola*.65);
                return fixed4(agua, .34 + .29*saturate(1-angle) + .19*ola);
            }
            ENDCG
        }
    }
}
