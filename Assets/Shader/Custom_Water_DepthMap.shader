Shader "Custom/Water_DepthMap" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_DepthMap ("Depth (A)", 2D) = "white" {}
		_WaterIntensity ("Water Intensity", Range(0, 0.1)) = 0.03
		_WaterContrast ("Water Contrast", Range(0.5, 15)) = 4
		_WaterMid ("Water Contrast MiddlePoint", Range(0, 1)) = 0.6
		_Exposure ("Exposure", Range(0.1, 10)) = 1
		_DeepColor ("Deep Color", Vector) = (0,0,1,1)
		_FarDeepColor ("Far Deep Color", Vector) = (0,0,1,1)
		_DeepRange ("Deep Range", Range(0.001, 0.8)) = 0.1
		_DepthMax ("Depth Max", Range(0, 2)) = 0.001
		_DepthContrast ("Depth Contrast", Range(0.5, 20)) = 9
		[NoScaleOffset] _FoamGradient ("Foam gradient ", 2D) = "white" {}
		_FoamStrength ("Foam strength", Range(0, 10)) = 1
		_FoamIntensity ("Foam intensity", Range(0, 2)) = 1
		_FoamContrast ("Foam contrast", Range(0.5, 30)) = 9
		_FoamShine ("Foam shine", Range(-1, 1)) = -0.1
	}
	//DummyShaderTextExporter
	SubShader{
		Tags { "RenderType"="Opaque" }
		LOD 200

		Pass
		{
			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment frag

			float4x4 unity_ObjectToWorld;
			float4x4 unity_MatrixVP;
			float4 _MainTex_ST;

			struct Vertex_Stage_Input
			{
				float4 pos : POSITION;
				float2 uv : TEXCOORD0;
			};

			struct Vertex_Stage_Output
			{
				float2 uv : TEXCOORD0;
				float4 pos : SV_POSITION;
			};

			Vertex_Stage_Output vert(Vertex_Stage_Input input)
			{
				Vertex_Stage_Output output;
				output.uv = (input.uv.xy * _MainTex_ST.xy) + _MainTex_ST.zw;
				output.pos = mul(unity_MatrixVP, mul(unity_ObjectToWorld, input.pos));
				return output;
			}

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			struct Fragment_Stage_Input
			{
				float2 uv : TEXCOORD0;
			};

			float4 frag(Fragment_Stage_Input input) : SV_TARGET
			{
				return _MainTex.Sample(sampler_MainTex, input.uv.xy);
			}

			ENDHLSL
		}
	}
}