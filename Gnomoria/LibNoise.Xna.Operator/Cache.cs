namespace LibNoise.Xna.Operator;

public class Cache : ModuleBase
{
	private double m_value = 0.0;

	private bool m_cached = false;

	private double m_x = 0.0;

	private double m_y = 0.0;

	private double m_z = 0.0;

	public override ModuleBase this[int index]
	{
		get
		{
			return base[index];
		}
		set
		{
			base[index] = value;
			m_cached = false;
		}
	}

	public Cache()
		: base(1)
	{
	}

	public Cache(ModuleBase input)
		: base(1)
	{
		m_modules[0] = input;
	}

	public override double GetValue(double x, double y, double z)
	{
		if (!m_cached || m_x != x || m_y != y || m_z != z)
		{
			m_value = m_modules[0].GetValue(x, y, z);
			m_x = x;
			m_y = y;
			m_z = z;
		}
		m_cached = true;
		return m_value;
	}
}
