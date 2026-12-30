using System.Collections.Generic;
using System.IO;
using GameLibrary;

namespace Game;

public class RebuildAutomotonWorkshopJob : WorkshopJob
{
	public AutomatonCore Core;

	private uint mCoreID;

	public RebuildAutomotonWorkshopJob(Workshop workshop, CraftableItem craftableItem, List<string> materialIDs, AutomatonCore core)
		: base(workshop, craftableItem, materialIDs, ItemQuality.Legendary, atMostQuality: true)
	{
		Core = core;
		Core.Workshop = workshop;
	}

	public RebuildAutomotonWorkshopJob(BinaryReader reader, GameEntityManager entMan, Workshop workshop)
		: base(reader, entMan, workshop)
	{
		mCoreID = reader.ReadUInt32();
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(Core.ID);
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
		Core = GnomanEmpire.Instance.EntityManager.Entity(mCoreID) as AutomatonCore;
	}

	public override void JobComplete()
	{
		base.JobComplete();
		Core.Workshop = null;
	}

	public override void RemoveJob()
	{
		base.RemoveJob();
		Core.Workshop = null;
	}
}
