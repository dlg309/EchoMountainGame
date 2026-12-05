Shader "Echo Mountain/Alpine UI Blur"
{
    Properties { _MainTex ("Scene", 2D) = "white" {} }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float4 _BlurStep;
            fixed4 frag(v2f_img input) : SV_Target
            {
                float2 uv = input.uv, step = _BlurStep.xy;
                return tex2D(_MainTex, uv) * 0.40
                    + (tex2D(_MainTex, uv - step) + tex2D(_MainTex, uv + step)) * 0.24
                    + (tex2D(_MainTex, uv - 2 * step) + tex2D(_MainTex, uv + 2 * step)) * 0.06;
            }
            ENDCG
        }
    }
}
