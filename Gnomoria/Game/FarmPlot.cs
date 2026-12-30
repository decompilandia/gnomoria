using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public abstract class FarmPlot : GameEntity
{
	protected Item mPlantedSeed;

	private uint mPlantedSeedID;

	protected float mTimeToGrow;

	public Item PlantedSeed => mPlantedSeed;

	protected FarmPlot(Vector3 position)
		: base(position)
	{
		mPlantedSeed = null;
		mTimeToGrow = 0f;
	}

	protected FarmPlot(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
		mPlantedSeed = null;
		mPlantedSeedID = reader.ReadUInt32();
		mTimeToGrow = reader.ReadSingle();
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
		if (mPlantedSeedID != uint.MaxValue)
		{
			GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
			mPlantedSeed = entityManager.Entity(mPlantedSeedID) as Item;
		}
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		if (mPlantedSeed != null)
		{
			writer.Write(mPlantedSeed.ID);
		}
		else
		{
			writer.Write(uint.MaxValue);
		}
		writer.Write(mTimeToGrow);
	}

	public void PlantSeed(Item item)
	{
		mPlantedSeed = item;
		PlantDef plantDef = GnomanEmpire.Instance.GameDefs.PlantDefFromMaterial(item.MaterialID);
		mTimeToGrow = GnomanEmpire.Instance.RandomInRange(plantDef.GrowTimeMin, plantDef.GrowTimeMax) * 600f;
		GnomanEmpire.Instance.EntityManager.AddToUpdateList(this);
	}

	protected abstract void Grow();
}
