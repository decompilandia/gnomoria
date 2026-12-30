using Microsoft.Xna.Framework;

namespace LibNoise.Xna.Generator;

public abstract class Fractal : ModuleBase
{
	protected double m_frequency = 1.0;

	protected double m_lacunarity = 2.0;

	protected QualityMode m_quality = QualityMode.Medium;

	protected int m_octaveCount = 6;

	protected int m_seed = 0;

	public double Frequency
	{
		get
		{
			return m_frequency;
		}
		set
		{
			m_frequency = value;
		}
	}

	public double Lacunarity
	{
		get
		{
			return m_lacunarity;
		}
		set
		{
			m_lacunarity = value;
		}
	}

	public QualityMode Quality
	{
		get
		{
			return m_quality;
		}
		set
		{
			m_quality = value;
		}
	}

	public int OctaveCount
	{
		get
		{
			return m_octaveCount;
		}
		set
		{
			m_octaveCount = (int)MathHelper.Clamp(value, 1f, 30f);
		}
	}

	public int Seed
	{
		get
		{
			return m_seed;
		}
		set
		{
			m_seed = value;
		}
	}

	public Fractal()
		: base(0)
	{
	}

	public Fractal(double frequency, double lacunarity, int octaves, int seed, QualityMode quality)
		: base(0)
	{
		Frequency = frequency;
		Lacunarity = lacunarity;
		OctaveCount = octaves;
		Seed = seed;
		Quality = quality;
	}
}
