using System;
using Microsoft.Xna.Framework;

namespace Game;

public class PlantCluster
{
	private Random mRand;

	private string mTerrainType;

	private bool mIsTree;

	public PlantCluster(int seed, bool isTree)
	{
		mRand = new Random(seed);
		mIsTree = isTree;
	}

	public void Generate(Vector3 startPos, int minSize, int maxSize, string material)
	{
		int size = mRand.Next(minSize, maxSize);
		mTerrainType = material;
		NextStep(new Vector3(startPos.X + (float)RandomOffset(), startPos.Y, startPos.Z), startPos, size);
		NextStep(new Vector3(startPos.X - (float)RandomOffset(), startPos.Y, startPos.Z), startPos, size);
		NextStep(new Vector3(startPos.X, startPos.Y + (float)RandomOffset(), startPos.Z), startPos, size);
		NextStep(new Vector3(startPos.X, startPos.Y - (float)RandomOffset(), startPos.Z), startPos, size);
	}

	private void NextStep(Vector3 pos, Vector3 ignorePos, int size)
	{
		Vector3 tile = FindGroundPos(pos);
		if (mRand.NextDouble() > 0.5 || size == 0 || !SetTile(tile))
		{
			return;
		}
		Vector3[] array = new Vector3[4]
		{
			new Vector3(pos.X - (float)RandomOffset(), pos.Y, pos.Z),
			new Vector3(pos.X + (float)RandomOffset(), pos.Y, pos.Z),
			new Vector3(pos.X, pos.Y + (float)RandomOffset(), pos.Z),
			new Vector3(pos.X, pos.Y - (float)RandomOffset(), pos.Z)
		};
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != ignorePos)
			{
				NextStep(array[i], pos, size - 1);
			}
		}
	}

	private int RandomOffset()
	{
		return mRand.Next(4) + 1;
	}

	private Vector3 FindGroundPos(Vector3 pos)
	{
		Map map = GnomanEmpire.Instance.Map;
		Vector3 vector = new Vector3(pos.X, pos.Y, 0f);
		MapCell cell = map.GetCell(vector);
		int maxSteps = map.mMapDepth + 8;
		int guard = 0;
		while (cell != null && !cell.HasNaturalFloor())
		{
			if (++guard > maxSteps)
			{
				FreezeWatchdog.BoundHit("PlantCluster.FindGroundPos", guard, "pos=" + pos);
				break;
			}
			vector.Z += 1f;
			cell = map.GetCell(vector);
		}
		if (cell == null)
		{
			vector.Z -= 1f;
		}
		return vector;
	}

	private bool SetTile(Vector3 pos)
	{
		Map map = GnomanEmpire.Instance.Map;
		Vector3 vector = FindGroundPos(pos);
		MapCell cell = map.GetCell(vector);
		if (cell != null && !cell.HasEmbeddedWall() && cell.Liquid == null)
		{
			GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
			GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
			if (cell.HasRamp() && cell.Floor == gameDefs.IndexOfMaterial(gameDefs.GrassSettings.GrownOnMaterialID))
			{
				MapCell cell2 = map.GetCell(new Vector3(vector.X, vector.Y, vector.Z - 1f));
				entityManager.DeleteEntityImmediate(cell.Ramp);
				entityManager.SpawnEntityImmediate(new Grass(vector));
			}
			if (mIsTree)
			{
				if (cell.Floor == gameDefs.IndexOfMaterial(gameDefs.DesignationSettings.GroveMaterialID))
				{
					entityManager.SpawnEntityImmediate(new Tree(vector, mTerrainType));
				}
			}
			else if (cell.Floor == gameDefs.IndexOfMaterial(gameDefs.DesignationSettings.FarmMaterialID))
			{
				entityManager.SpawnEntityImmediate(new Crop(vector, mTerrainType, wild: true));
			}
			return true;
		}
		return false;
	}
}
