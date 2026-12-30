// PartialTint reconstruido do bytecode ps_2_0 original (XNB).
// Magenta opaco (255,0,255,255) = cor-chave transparente (alfa 0).
// Demais pixels: tex * input.Color (tint por material); alfa 0 vira opaco
// com rgb da textura (comportamento exato do bytecode original).
#if OPENGL
	#define SV_POSITION POSITION
	#define VS_SHADERMODEL vs_3_0
	#define PS_SHADERMODEL ps_3_0
#else
	#define VS_SHADERMODEL vs_4_0_level_9_1
	#define PS_SHADERMODEL ps_4_0_level_9_1
#endif

Texture2D SpriteTexture;

sampler2D SpriteTextureSampler = sampler_state
{
	Texture = <SpriteTexture>;
};

struct VertexShaderOutput
{
	float4 Position : SV_POSITION;
	float4 Color : COLOR0;
	float2 TextureCoordinates : TEXCOORD0;
};

float4 MainPS(VertexShaderOutput input) : COLOR
{
	float4 tex = tex2D(SpriteTextureSampler, input.TextureCoordinates);
	if (tex.r == 1.0 && tex.g == 0.0 && tex.b == 1.0 && tex.a == 1.0)
	{
		return float4(0.0, 0.0, 0.0, 0.0);
	}
	if (tex.a == 0.0)
	{
		return float4(tex.rgb, 1.0);
	}
	return tex * input.Color;
}

technique Technique1
{
	pass Pass1
	{
		PixelShader = compile PS_SHADERMODEL MainPS();
	}
}
