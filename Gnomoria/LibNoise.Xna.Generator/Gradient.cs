using Microsoft.Xna.Framework;

namespace LibNoise.Xna.Generator;

public class Gradient : ModuleBase
{
	private Vector3 mPoint;

	private Vector3 mDir;

	private float mLength;

	public Gradient()
		: base(0)
	{
	}

	public Gradient(Vector3 point1, Vector3 point2)
		: base(0)
	{
		mPoint = point1;
		mDir = point2 - point1;
		mLength = mDir.Length();
	}

	public override double GetValue(double x, double y, double z)
	{
		double num = x - (double)mPoint.X;
		double num2 = y - (double)mPoint.Y;
		double num3 = z - (double)mPoint.Z;
		float num4 = Vector3.Dot(new Vector3((float)num, (float)num2, (float)num3), mDir);
		num4 = MathHelper.Clamp(num4 / mLength, 0f, 1f);
		return MathHelper.Lerp(num4, 1f, -1f);
	}
}
