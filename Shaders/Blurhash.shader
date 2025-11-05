Shader "Aries/Blurhash"
{
  SubShader
  {
    Tags { "RenderType" = "Opaque" }
    LOD 100
    
    Pass
    {
      CGPROGRAM
      #pragma vertex vert
      #pragma fragment frag
      
      #include "UnityCG.cginc"
      
      struct appdata
      {
        float4 vertex : POSITION;
        float2 uv : TEXCOORD0;
      };
      
      struct v2f
      {
        float4 vertex : SV_POSITION;
        float2 uv : TEXCOORD0;
      };

      float2 _Size;
      float _MaximumValue;
      float _Punch;
      float4 _Colors[32];
      
      float SRGBToLinear(float value)
      {
        float v = value / 255.0;
        return v <= 0.04045 ? v / 12.92 : pow((v + 0.055) / 1.055, 2.4);
      }
      
      float SignPow(float val, float exp)
      {
        return sign(val) * pow(abs(val), exp);
      }
      
      float3 DecodeDC(int value)
      {
        int intR = value >> 16;
        int intG = (value >> 8) & 255;
        int intB = value & 255;
        
        return float3(SRGBToLinear(intR), SRGBToLinear(intG), SRGBToLinear(intB));
      }
      
      float3 DecodeAC(int value, float maximumValue)
      {
        int quantR = floor(value / (19 * 19));
        int quantG = floor(value / 19) % 19;
        int quantB = value % 19;
        
        return float3(
          SignPow((quantR - 9) / 9.0, 2.0) * maximumValue,
          SignPow((quantG - 9) / 9.0, 2.0) * maximumValue,
          SignPow((quantB - 9) / 9.0, 2.0) * maximumValue
        );
      }
      
      v2f vert(appdata v)
      {
        v2f o;
        o.vertex = UnityObjectToClipPos(v.vertex);
        o.uv = v.uv;
        return o;
      }
      
      fixed4 frag(v2f i) : SV_Target
      {
        float2 uv = i.uv;
        int numX = (int)_Size.x;
        int numY = (int)_Size.y;
        
        float r = 0.0;
        float g = 0.0;
        float b = 0.0;
        
        for (int j = 0; j < min(numY, 9); j++)
        {
          float basisY = cos((UNITY_PI * uv.y * j));
          for (int i = 0; i < min(numX, 9); i++)
          {
            float basis = cos((UNITY_PI * uv.x * i)) * basisY;
            
            float3 color = _Colors[i + j * numX].rgb;

            r += color.x * basis;
            g += color.y * basis;
            b += color.z * basis;
          }
        }
        
        return fixed4(r, g, b, 1.0);
      }
      ENDCG
    }
  }
}