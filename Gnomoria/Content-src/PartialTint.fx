// PartialTint reconstruido do bytecode ps_2_0 original (XNB).
// Mascara = r^2 * (1-g)^2 * b^2 * a^2  (pixel magenta opaco = area tintavel)
// Saida = lerp(tex * color, float4(color.rgb, tex.a), mascara)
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
	float mask = tex.r * (1.0 - tex.g) * tex.b * tex.a;
	mask *= mask;
	float4 tinted = float4(input.Color.rgb, tex.a);
	return lerp(tex * input.Color, tinted, mask);
}

technique Technique1
{
	pass Pass1
	{
		PixelShader = compile PS_SHADERMODEL MainPS();
	}
}
