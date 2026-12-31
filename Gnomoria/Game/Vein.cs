using System;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class Vein
{
	private Vector3 mDirection;

	private Vector3 mCurrentPos;

	private string mTerrainType;

	private Random mRand;

	public Vein(int seed)
	{
		mRand = new Random(seed);
	}

	public void Generate(Vector3 startPos, int minSize, int maxSize, string materialID)
	{
		int num = mRand.Next(minSize, maxSize);
		mTerrainType = materialID;
		mDirection = new Vector3((float)mRand.NextDouble(), (float)mRand.NextDouble(), 0f);
		mDirection.Normalize();
		mCurrentPos = startPos;
		for (int i = 0; i < num; i++)
		{
			if (!NextStep())
			{
				mCurrentPos = startPos;
			}
		}
	}

	private bool NextStep()
	{
		if (mRand.NextDouble() > 0.95)
		{
			mCurrentPos.Z += ((mRand.NextDouble() > 0.5) ? 1 : (-1));
			return true;
		}
		float radians = ((float)mRand.NextDouble() - 0.5f) * 2f * ((float)Math.PI / 4f);
		mDirection = Vector3.Transform(mDirection, Matrix.CreateRotationZ(radians));
		Vector3 vector = Vector3.Cross(mDirection, Vector3.UnitZ);
		int num = mRand.Next(2, 6);
		Vector3 vector2 = mCurrentPos + mDirection * num;
		Vector3 startPoint = mCurrentPos + vector;
		Vector3 endPoint = vector2 + vector;
		return DrawLine(ref mCurrentPos, vector2) && DrawLine(ref startPoint, endPoint);
	}

	private bool DrawLine(ref Vector3 startPoint, Vector3 endPoint)
	{
		int num = (int)startPoint.X;
		int num2 = (int)startPoint.Y;
		int num3 = (int)endPoint.X;
		int num4 = (int)endPoint.Y;
		int num5 = Math.Abs(num3 - num);
		int num6 = Math.Abs(num4 - num2);
		int num7 = ((num < num3) ? 1 : (-1));
		int num8 = ((num2 < num4) ? 1 : (-1));
		int num9 = num5 - num6;
		int guard = 0;
		int maxSteps = num5 + num6 + 8;
		while (num != num3 || num2 != num4)
		{
			if (++guard > maxSteps)
			{
				FreezeWatchdog.BoundHit("Vein.DrawLine", guard, "start=" + startPoint + " end=" + endPoint);
				return false;
			}
			startPoint.X = num;
			startPoint.Y = num2;
			if (!SetTile(startPoint))
			{
				return false;
			}
			int num10 = 2 * num9;
			if (num10 > -num6)
			{
				num9 -= num6;
				num += num7;
			}
			if (num10 < num5)
			{
				num9 += num5;
				num2 += num8;
			}
		}
		return true;
	}

	private bool SetTile(Vector3 pos)
	{
		Map map = GnomanEmpire.Instance.Map;
		if (map.InBounds(pos))
		{
			MapCell cell = map.GetCell(pos);
			MaterialProperty materialProperty = GnomanEmpire.Instance.GameDefs.MaterialDef(cell.Wall);
			if (materialProperty.Type != MaterialType.Stone)
			{
				return false;
			}
			if (!cell.HasEmbeddedWall())
			{
				GnomanEmpire.Instance.EntityManager.SpawnEntityImmediate(new Mineral(pos, mTerrainType));
			}
			return true;
		}
		return false;
	}
}
