Shader "Custom/PortalDoor"
{
    SubShader
    {
        Tags { "Queue"="Geometry-10" }
        ColorMask 0
        ZWrite Off
        Stencil
        {
            Ref 1
            Comp always
            Pass replace
        }
        Pass {}
    }
}