using System;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class Cluster
{
	private Random mRand;

	private string mTerrainType;

	public Cluster(int seed)
	{
		mRand = new Random(seed);
	}

	public void Generate(Vector3 startPos, int minSize, int maxSize, string materialID)
	{
		int size = mRand.Next(minSize, maxSize);
		mTerrainType = materialID;
		NextStep(new Vector3(startPos.X + 1f, startPos.Y, startPos.Z), startPos, size);
		NextStep(new Vector3(startPos.X - 1f, startPos.Y, startPos.Z), startPos, size);
		NextStep(new Vector3(startPos.X, startPos.Y + 1f, startPos.Z), startPos, size);
		NextStep(new Vector3(startPos.X, startPos.Y - 1f, startPos.Z), startPos, size);
	}

	private void NextStep(Vector3 pos, Vector3 ignorePos, int size)
	{
		if (mRand.NextDouble() > 0.5 || size == 0 || !SetTile(pos))
		{
			return;
		}
		Vector3[] array = new Vector3[4]
		{
			new Vector3(pos.X - 1f, pos.Y, pos.Z),
			new Vector3(pos.X + 1f, pos.Y, pos.Z),
			new Vector3(pos.X, pos.Y + 1f, pos.Z),
			new Vector3(pos.X, pos.Y - 1f, pos.Z)
		};
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != ignorePos)
			{
				NextStep(array[i], pos, size - 1);
			}
		}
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
