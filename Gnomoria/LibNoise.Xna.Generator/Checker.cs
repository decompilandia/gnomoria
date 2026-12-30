using System;

namespace LibNoise.Xna.Generator;

public class Checker : ModuleBase
{
	public Checker()
		: base(0)
	{
	}

	public override double GetValue(double x, double y, double z)
	{
		int num = (int)Math.Floor(Utils.MakeInt32Range(x));
		int num2 = (int)Math.Floor(Utils.MakeInt32Range(y));
		int num3 = (int)Math.Floor(Utils.MakeInt32Range(z));
		return ((((uint)num & (true ? 1u : 0u)) ^ ((uint)num2 & (true ? 1u : 0u)) ^ ((uint)num3 & (true ? 1u : 0u))) != 0) ? (-1.0) : 1.0;
	}
}
