using LibNoise.Xna.Generator;

namespace LibNoise.Xna.Operator;

public class Turbulence : ModuleBase
{
	private const double X0 = 0.189422607421875;

	private const double Y0 = 0.99371337890625;

	private const double Z0 = 0.4781646728515625;

	private const double X1 = 0.4046478271484375;

	private const double Y1 = 0.276611328125;

	private const double Z1 = 0.9230499267578125;

	private const double X2 = 0.82122802734375;

	private const double Y2 = 0.1710968017578125;

	private const double Z2 = 0.6842803955078125;

	private double m_xPower = 1.0;

	private double m_yPower = 1.0;

	private double m_zPower = 1.0;

	private ModuleBase m_xDistort = null;

	private ModuleBase m_yDistort = null;

	private ModuleBase m_zDistort = null;

	public double XPower
	{
		get
		{
			return m_xPower;
		}
		set
		{
			m_xPower = value;
		}
	}

	public double YPower
	{
		get
		{
			return m_yPower;
		}
		set
		{
			m_yPower = value;
		}
	}

	public double ZPower
	{
		get
		{
			return m_zPower;
		}
		set
		{
			m_zPower = value;
		}
	}

	public Turbulence()
		: base(1)
	{
		m_xDistort = new Perlin();
		m_yDistort = new Perlin();
		m_zDistort = new Perlin();
	}

	public Turbulence(double power, ModuleBase input)
		: this(new Perlin(), new Perlin(), new Perlin(), power, power, power, input)
	{
	}

	public Turbulence(ModuleBase x, ModuleBase y, ModuleBase z, double xPower, double yPower, double zPower, ModuleBase input)
		: base(1)
	{
		m_xDistort = x;
		m_yDistort = y;
		m_zDistort = z;
		m_modules[0] = input;
		XPower = xPower;
		YPower = yPower;
		ZPower = zPower;
	}

	public override double GetValue(double x, double y, double z)
	{
		double x2 = x + ((m_xDistort != null) ? (m_xDistort.GetValue(x + 0.189422607421875, y + 0.99371337890625, z + 0.4781646728515625) * m_xPower) : 0.0);
		double y2 = y + ((m_yDistort != null) ? (m_yDistort.GetValue(x + 0.4046478271484375, y + 0.276611328125, z + 0.9230499267578125) * m_yPower) : 0.0);
		double z2 = z + ((m_zDistort != null) ? (m_zDistort.GetValue(x + 0.82122802734375, y + 0.1710968017578125, z + 0.6842803955078125) * m_zPower) : 0.0);
		return m_modules[0].GetValue(x2, y2, z2);
	}
}
