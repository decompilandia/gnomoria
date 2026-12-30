using System;
using Microsoft.Xna.Framework;

namespace Game;

public class MidPointDisplacement
{
	private int mWidth;

	private int mHeight;

	private float mRoughness;

	private Random mRand;

	private float[,] mPoints;

	public int Width => mWidth;

	public int Height => mHeight;

	public float Roughness => mRoughness;

	public Random Rand => mRand;

	public float[,] Points => mPoints;

	public MidPointDisplacement(int width, int height, int seed)
	{
		mWidth = width;
		mHeight = height;
		mRoughness = 0f;
		mRand = new Random(seed);
		mPoints = new float[width, height];
	}

	public void Generate(float roughness)
	{
		Rectangle rectangle = new Rectangle(0, 0, mWidth, mHeight);
		Vector4 corners = default(Vector4);
		mRoughness = roughness;
		corners.X = (float)mRand.NextDouble();
		corners.Y = (float)mRand.NextDouble();
		corners.Z = (float)mRand.NextDouble();
		corners.W = (float)mRand.NextDouble();
		DivideGrid(rectangle, corners);
	}

	private void DivideGrid(Rectangle rectangle, Vector4 corners)
	{
		int num = rectangle.Width / 2;
		int num2 = rectangle.Height / 2;
		if (rectangle.Width > 1 || rectangle.Height > 1)
		{
			float value = (corners.X + corners.Y + corners.Z + corners.W) * 0.25f + Displace(mRand, num + num2, mWidth + mHeight, mRoughness);
			Vector4 vector = default(Vector4);
			vector.X = (corners.X + corners.Y) / 2f;
			vector.Y = (corners.Y + corners.Z) / 2f;
			vector.Z = (corners.Z + corners.W) / 2f;
			vector.W = (corners.W + corners.X) / 2f;
			value = MathHelper.Clamp(value, 0f, 1f);
			vector.X = MathHelper.Clamp(vector.X, 0f, 1f);
			vector.Y = MathHelper.Clamp(vector.Y, 0f, 1f);
			vector.Z = MathHelper.Clamp(vector.Z, 0f, 1f);
			vector.W = MathHelper.Clamp(vector.W, 0f, 1f);
			DivideGrid(new Rectangle(rectangle.X, rectangle.Y, num, num2), new Vector4(corners.X, vector.X, value, vector.W));
			DivideGrid(new Rectangle(rectangle.X + num, rectangle.Y, rectangle.Width - num, num2), new Vector4(vector.X, corners.Y, vector.Y, value));
			DivideGrid(new Rectangle(rectangle.X + num, rectangle.Y + num2, rectangle.Width - num, rectangle.Height - num2), new Vector4(value, vector.Y, corners.Z, vector.Z));
			DivideGrid(new Rectangle(rectangle.X, rectangle.Y + num2, num, rectangle.Height - num2), new Vector4(vector.W, value, vector.Z, corners.W));
		}
		else
		{
			float num3 = Vector4.Dot(corners * 0.25f, Vector4.One);
			mPoints[rectangle.X, rectangle.Y] = num3;
			if (rectangle.Width == 2)
			{
				mPoints[rectangle.X + 1, rectangle.Y] = num3;
			}
			if (rectangle.Height == 2)
			{
				mPoints[rectangle.X, rectangle.Y + 1] = num3;
			}
			if (rectangle.Width == 2 && rectangle.Height == 2)
			{
				mPoints[rectangle.X + 1, rectangle.Y + 1] = num3;
			}
		}
	}

	private float Displace(Random rand, float smallSize, float bigSize, float roughNess)
	{
		return ((float)rand.NextDouble() - 0.5f) * (smallSize / bigSize * roughNess);
	}
}
