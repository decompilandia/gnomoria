using System.Collections.Generic;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class Golem : Character
{
	protected List<Item> mGolemParts;

	private List<uint> mGolemPartIDs;

	public Golem(Vector3 position, List<Item> parts, RaceClassDef raceClass, uint factionID)
		: base(position, raceClass, factionID)
	{
		mGolemParts = new List<Item>();
		ConsolidateParts(parts);
	}

	public Golem(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 60)
		{
			int num = reader.ReadInt32();
			mGolemPartIDs = new List<uint>(num);
			for (int i = 0; i < num; i++)
			{
				mGolemPartIDs.Add(reader.ReadUInt32());
			}
		}
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
		if (GnomanEmpire.Instance.LoadingSaveVersion < 60)
		{
			FixVersion59SaveBug();
			return;
		}
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		mGolemParts = new List<Item>(mGolemPartIDs.Count);
		foreach (uint mGolemPartID in mGolemPartIDs)
		{
			if (entityManager.Entity(mGolemPartID) is Item item)
			{
				mGolemParts.Add(item);
			}
		}
		mGolemPartIDs = null;
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mGolemParts.Count);
		foreach (Item mGolemPart in mGolemParts)
		{
			writer.Write(mGolemPart.ID);
		}
	}

	public override int TypeID()
	{
		return 51;
	}

	public override void LostLimb(BodySection section)
	{
		ReleaseParts((int)section.TemplatePartsQuantity(includeMissing: true));
	}

	public override BodyPartItem Killed()
	{
		Faction faction = GnomanEmpire.Instance.World.AIDirector.Faction(base.FactionID);
		if (faction != null && !faction.DeceasedMembers.ContainsKey(ID))
		{
			faction?.MemberDied(this);
			ReleaseParts(0, SpawnCore());
			LeaveCombat();
			GnomanEmpire.Instance.EntityManager.DeleteEntity(this);
		}
		return null;
	}

	protected void ConsolidateParts(List<Item> parts)
	{
		Fortress fortress = GnomanEmpire.Instance.Region.Fortress;
		foreach (Item part in parts)
		{
			fortress.RemoveItem(part);
			part.Cell().RemoveObject(part);
			if (part.Parent != null && part.Parent is StorageContainer)
			{
				StorageContainer storageContainer = part.Parent as StorageContainer;
				storageContainer.RemoveItem(part);
			}
			part.Parent = this;
			mGolemParts.Add(part);
		}
	}

	protected void ReleaseParts(int amount = 0, bool coreSpawned = false)
	{
		if (mGolemParts.Count == 0)
		{
			return;
		}
		Fortress fortress = GnomanEmpire.Instance.Region.Fortress;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		string materialID = mGolemParts[0].MaterialID;
		MaterialProperty materialProperty = gameDefs.MaterialDef(materialID);
		int num = (int)(0.1f * (float)((amount == 0) ? mGolemParts.Count : amount));
		string text = Prospector.Prospect(materialProperty.Type);
		if (!coreSpawned && text == "MATERIALID_NONE")
		{
			num = 0;
		}
		int num2 = 0;
		int num3 = mGolemParts.Count - amount;
		int releaseGuard = 0;
		while (mGolemParts.Count > num3 || (amount == 0 && mGolemParts.Count > 0))
		{
			if (++releaseGuard > 4096)
			{
				FreezeWatchdog.BoundHit("Golem.ReleaseParts", releaseGuard, "remaining=" + mGolemParts.Count);
				break;
			}
			int index = mGolemParts.Count - 1;
			Item item = mGolemParts[index];
			if (num2 >= num)
			{
				item.Parent = null;
				item.MoveTo(Position);
				fortress.AddItem(item);
			}
			else
			{
				num2++;
				item.Parent = null;
				item.Destroy();
			}
			mGolemParts.RemoveAt(index);
		}
		if (!coreSpawned && text != "MATERIALID_NONE")
		{
			ProspectorSettings prospectorSettings = gameDefs.ProspectorSettings;
			fortress.CreateItem(new Item(Position, prospectorSettings.MetalSliverItemID, text));
		}
	}

	protected bool SpawnCore()
	{
		if (GnomanEmpire.Instance.Rand.NextDouble() > 0.125)
		{
			return false;
		}
		GolemSettings golemSettings = GnomanEmpire.Instance.GameDefs.GolemSettings;
		Item item = new Item(Position, golemSettings.CoreItemID, TemplateMaterialIDs[0]);
		GnomanEmpire.Instance.Fortress.CreateItem(item);
		return true;
	}

	private void FixVersion59SaveBug()
	{
		string text = TemplateMaterialIDs[0];
		string text2 = "ITEMID_NONE";
		text2 = ((!(text == Material.Dirt.ToString()) && !(text == Material.Clay.ToString())) ? ItemID.RawStone.ToString() : ItemID.RawSoil.ToString());
		AIDirector aIDirector = GnomanEmpire.Instance.World.AIDirector;
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		BodyDef bodyDef = gameDefs.BodyDef(gameDefs.RaceDef(GameLibrary.RaceID.Golem.ToString()).BodyID);
		uint num = bodyDef.MainBody.RecursivePartsQuantity();
		mGolemParts = new List<Item>();
		for (uint num2 = 0u; num2 < num; num2++)
		{
			Item item = aIDirector.GenerateItem(Position, text2, text);
			entityManager.SpawnEntityImmediate(item);
			mGolemParts.Add(item);
		}
	}
}
