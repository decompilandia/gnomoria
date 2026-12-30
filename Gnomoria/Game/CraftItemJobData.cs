using System.IO;
using GameLibrary;

namespace Game;

public class CraftItemJobData : JobData
{
	private uint mWorkshopID;

	private CraftableItem mCraftableItem;

	public uint WorkshopID => mWorkshopID;

	public CraftableItem CraftableItem => mCraftableItem;

	public CraftItemJobData(uint workshopID, CraftableItem craftableItem)
	{
		mWorkshopID = workshopID;
		mCraftableItem = craftableItem;
	}

	public CraftItemJobData(BinaryReader reader)
	{
		mWorkshopID = reader.ReadUInt32();
		int num = reader.ReadInt32();
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		Workshop workshop = entityManager.Entity(mWorkshopID) as Workshop;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		WorkshopDef workshopDef = gameDefs.WorkshopDef(workshop.WorkshopID);
		if (GnomanEmpire.Instance.LoadingSaveVersion < 10 && workshop.WorkshopID == GameLibrary.WorkshopID.Stonecarver.ToString() && num >= 1)
		{
			num++;
		}
		num = WorkshopJob.ConvertRecipeIndex(workshop.WorkshopID, num);
		if (num >= 0 && num < workshopDef.CraftableItems.Length)
		{
			mCraftableItem = workshopDef.CraftableItems[num];
		}
		else if (num == -1)
		{
			if (GnomanEmpire.Instance.LoadingSaveVersion < 74)
			{
				mCraftableItem = CraftableItem.Construct_Pre74(reader);
			}
			else if (GnomanEmpire.Instance.LoadingSaveVersion < 75)
			{
				mCraftableItem = CraftableItem.Construct_Pre75(reader);
			}
			else if (GnomanEmpire.Instance.LoadingSaveVersion < 79)
			{
				mCraftableItem = CraftableItem.Construct_Pre79(reader);
			}
			else if (GnomanEmpire.Instance.LoadingSaveVersion < 81)
			{
				mCraftableItem = CraftableItem.Construct_Pre81(reader);
			}
			else if (GnomanEmpire.Instance.LoadingSaveVersion < 83)
			{
				mCraftableItem = CraftableItem.Construct_Pre83(reader);
			}
			else if (GnomanEmpire.Instance.LoadingSaveVersion < 88)
			{
				mCraftableItem = CraftableItem.Construct_Pre88(reader);
			}
			else
			{
				mCraftableItem = CraftableItem.Construct(reader);
			}
		}
	}

	public override void Serialize(BinaryWriter writer)
	{
		writer.Write(mWorkshopID);
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		Workshop workshop = entityManager.Entity(mWorkshopID) as Workshop;
		bool flag = false;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		WorkshopDef workshopDef = gameDefs.WorkshopDef(workshop.WorkshopID);
		for (int i = 0; i < workshopDef.CraftableItems.Length; i++)
		{
			if (workshopDef.CraftableItems[i] == CraftableItem)
			{
				writer.Write(i);
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			writer.Write(-1);
			CraftableItem.Serialize(writer);
		}
	}
}
