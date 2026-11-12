// The greybox maps' sky (2026-11-12): a plain gradient from the horizon colour (the scene's haze colour, so the far town
// melts into it) up to the zenith, the same haze below the horizon, warmer toward the sun, and a sun disc with a soft
// glow where the scene's sun is. Unity's procedural sky put a green band on the horizon behind the players.
Shader "ProjectHotfix/GreyboxSky"
{
    Properties
    {
        _Zenith("Zenith",Color)=(.24,.44,.80,1)
        _Horizon("Horizon",Color)=(.66,.75,.87,1)
        _HorizonSun("Horizon toward the sun",Color)=(.66,.75,.87,1)
        _Exponent("Horizon height",Float)=.55
        _SunColor("Sun",Color)=(1,.96,.86,1)
        _SunDirection("Direction to the sun",Vector)=(0,1,0,0)
        _SunSize("Sun radius (rad)",Float)=.035
    }
    SubShader
    {
        Tags{"Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox"}
        Cull Off ZWrite Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct v2f{float4 pos:SV_POSITION;float3 dir:TEXCOORD0;};
            fixed4 _Zenith,_Horizon,_HorizonSun,_SunColor;float4 _SunDirection;float _Exponent,_SunSize;
            v2f vert(float4 vertex:POSITION){v2f o;o.pos=UnityObjectToClipPos(vertex);o.dir=vertex.xyz;return o;}
            fixed4 frag(v2f i):SV_Target
            {
                float3 d=normalize(i.dir);
                float3 sun=normalize(_SunDirection.xyz);float s=dot(d,sun);
                // The haze is warm on the sun's side of the horizon and fades to the plain horizon colour away from it.
                float toward=saturate(dot(normalize(float3(d.x,0,d.z)+1e-5),normalize(float3(sun.x,0,sun.z)+1e-5)));
                fixed3 horizon=lerp(_Horizon.rgb,_HorizonSun.rgb,toward*toward*toward*(1-saturate(d.y*3)));
                fixed3 c=lerp(horizon,_Zenith.rgb,pow(saturate(d.y),_Exponent));
                c+=_SunColor.rgb*(smoothstep(cos(_SunSize),cos(_SunSize*.8),s)+.35*pow(saturate(s),48));
                return fixed4(c,1);
            }
            ENDCG
        }
    }
}
