using System;
using System.Collections.Generic;
using System.IO;
using GameLibrary;

namespace Game;

public class WorkshopJob
{
	public string WorkshopID;

	public CraftableItem CraftableItem;

	public List<string> MaterialIDs;

	public bool Repeat;

	public uint CraftTo;

	public ItemQuality Quality;

	public bool AtMostQuality;

	public bool mAutoQueue;

	private uint mParentWorkshopID;

	private Job mParentJob;

	private int mParentJobIndex;

	private WorkshopJob mChildJob;

	private uint mChildJobWorkshopID;

	private int mChildJobIndex;

	private uint mWorkshopID;

	public bool AutoQueue
	{
		get
		{
			return mAutoQueue;
		}
		set
		{
			SetAutoQueue(value);
		}
	}

	public bool HasParent => mParentJob != null || mParentWorkshopID != uint.MaxValue;

	public uint ParentWorkshop => mParentWorkshopID;

	public Job ParentJob => mParentJob;

	public bool HasChildJob => mChildJob != null;

	public WorkshopJob ChildJob => mChildJob;

	public uint Workshop => mWorkshopID;

	public WorkshopJob(Workshop workshop, CraftableItem craftableItem, List<string> materialIDs, ItemQuality quality, bool atMostQuality)
	{
		WorkshopID = workshop.WorkshopID;
		CraftableItem = craftableItem;
		MaterialIDs = materialIDs;
		Repeat = false;
		CraftTo = 0u;
		Quality = quality;
		AtMostQuality = atMostQuality;
		mAutoQueue = GnomanEmpire.Instance.Settings.AutoGenerateJobs;
		mParentWorkshopID = uint.MaxValue;
		mParentJob = null;
		mChildJob = null;
		mWorkshopID = workshop.ID;
	}

	public WorkshopJob(BinaryReader reader, GameEntityManager entMan, Workshop workshop)
	{
		if (GnomanEmpire.Instance.LoadingSaveVersion < 74)
		{
			WorkshopID = ((WorkshopID)reader.ReadInt32()).ToString();
		}
		else
		{
			WorkshopID = reader.ReadString();
		}
		int num = reader.ReadInt32();
		if (GnomanEmpire.Instance.LoadingSaveVersion < 10 && WorkshopID == GameLibrary.WorkshopID.Stonecarver.ToString() && num >= 1)
		{
			num++;
		}
		num = ConvertRecipeIndex(WorkshopID, num);
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		WorkshopDef workshopDef = gameDefs.WorkshopDef(WorkshopID);
		if (num >= 0 && num < workshopDef.CraftableItems.Length)
		{
			CraftableItem = workshopDef.CraftableItems[num];
		}
		else if (num == -1)
		{
			if (GnomanEmpire.Instance.LoadingSaveVersion < 74)
			{
				CraftableItem = CraftableItem.Construct_Pre74(reader);
			}
			else if (GnomanEmpire.Instance.LoadingSaveVersion < 75)
			{
				CraftableItem = CraftableItem.Construct_Pre75(reader);
			}
			else if (GnomanEmpire.Instance.LoadingSaveVersion < 79)
			{
				CraftableItem = CraftableItem.Construct_Pre79(reader);
			}
			else if (GnomanEmpire.Instance.LoadingSaveVersion < 81)
			{
				CraftableItem = CraftableItem.Construct_Pre81(reader);
			}
			else if (GnomanEmpire.Instance.LoadingSaveVersion < 83)
			{
				CraftableItem = CraftableItem.Construct_Pre83(reader);
			}
			else if (GnomanEmpire.Instance.LoadingSaveVersion < 88)
			{
				CraftableItem = CraftableItem.Construct_Pre88(reader);
			}
			else
			{
				CraftableItem = CraftableItem.Construct(reader);
			}
		}
		int num2 = reader.ReadInt32();
		MaterialIDs = new List<string>(num2);
		if (GnomanEmpire.Instance.LoadingSaveVersion < 75)
		{
			for (int i = 0; i < num2; i++)
			{
				MaterialIDs.Add(Map.ConvertMaterialID(reader.ReadInt32()));
			}
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 76)
		{
			for (int i = 0; i < num2; i++)
			{
				MaterialIDs.Add(Map.ConvertMaterialID_Pre76(reader.ReadString()));
			}
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 78)
		{
			for (int i = 0; i < num2; i++)
			{
				MaterialIDs.Add(Map.ConvertMaterialID_Pre78(reader.ReadString()));
			}
		}
		else
		{
			for (int i = 0; i < num2; i++)
			{
				MaterialIDs.Add(reader.ReadString());
			}
		}
		Repeat = reader.ReadBoolean();
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 16)
		{
			CraftTo = reader.ReadUInt32();
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 26)
		{
			Quality = (ItemQuality)reader.ReadInt32();
			AtMostQuality = reader.ReadBoolean();
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 29)
		{
			mAutoQueue = reader.ReadBoolean();
		}
		else
		{
			mAutoQueue = GnomanEmpire.Instance.Settings.AutoGenerateJobs;
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 28)
		{
			mParentWorkshopID = reader.ReadUInt32();
			mParentJobIndex = reader.ReadInt32();
			mChildJobWorkshopID = reader.ReadUInt32();
			if (mChildJobWorkshopID != uint.MaxValue)
			{
				mChildJobIndex = reader.ReadInt32();
			}
		}
		else
		{
			mParentWorkshopID = uint.MaxValue;
			mParentJobIndex = -1;
			mChildJobWorkshopID = uint.MaxValue;
			mChildJobIndex = -1;
		}
		mWorkshopID = workshop.ID;
	}

	public virtual void Serialize(BinaryWriter writer)
	{
		writer.Write(WorkshopID);
		bool flag = false;
		WorkshopDef workshopDef = GnomanEmpire.Instance.GameDefs.WorkshopDef(WorkshopID);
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
		writer.Write(MaterialIDs.Count);
		foreach (string materialID in MaterialIDs)
		{
			writer.Write(materialID);
		}
		writer.Write(Repeat);
		writer.Write(CraftTo);
		writer.Write((int)Quality);
		writer.Write(AtMostQuality);
		writer.Write(mAutoQueue);
		writer.Write(mParentWorkshopID);
		if (mParentJob != null)
		{
			writer.Write(GnomanEmpire.Instance.Fortress.JobBoard.OpenIndex(mParentJob));
		}
		else
		{
			writer.Write(-1);
		}
		if (mChildJob != null)
		{
			Workshop workshop = GnomanEmpire.Instance.EntityManager.Entity(mChildJob.Workshop) as Workshop;
			writer.Write(mChildJob.Workshop);
			writer.Write(workshop.JobQueue.IndexOf(mChildJob));
		}
		else
		{
			writer.Write(uint.MaxValue);
		}
	}

	public virtual void OnSerializationComplete()
	{
		if (mParentJobIndex != -1)
		{
			mParentJob = GnomanEmpire.Instance.Fortress.JobBoard.Jobs[mParentJobIndex];
		}
		else
		{
			mParentJob = null;
		}
		if (mChildJobWorkshopID != uint.MaxValue)
		{
			Workshop workshop = GnomanEmpire.Instance.EntityManager.Entity(mChildJobWorkshopID) as Workshop;
			if (mChildJobIndex > -1 && mChildJobIndex < workshop.JobQueue.Count)
			{
				mChildJob = workshop.JobQueue[mChildJobIndex];
			}
			else
			{
				Console.WriteLine("Invalid mChildJob index");
			}
		}
	}

	public void SetWorkshopParent(Workshop workshop)
	{
		mParentWorkshopID = workshop.ID;
	}

	public void SetJobParent(Job job)
	{
		mParentJob = job;
	}

	public void SetChildJob(WorkshopJob job)
	{
		if (!HasChildJob)
		{
			mChildJob = job;
		}
	}

	public void ChildJobComplete()
	{
		mChildJob = null;
	}

	public virtual void JobComplete()
	{
		if (mParentWorkshopID != uint.MaxValue)
		{
			if (!(GnomanEmpire.Instance.EntityManager.Entity(mParentWorkshopID) is Workshop workshop))
			{
				return;
			}
			foreach (WorkshopJob item in workshop.JobQueue)
			{
				if (item.mChildJob == this)
				{
					item.ChildJobComplete();
					return;
				}
			}
		}
		if (mParentJob != null)
		{
			mParentJob.ChildJobComplete();
		}
	}

	public virtual void RemoveJob()
	{
		if (mWorkshopID != uint.MaxValue)
		{
			if (!(GnomanEmpire.Instance.EntityManager.Entity(mWorkshopID) is Workshop workshop))
			{
				return;
			}
			mWorkshopID = uint.MaxValue;
			workshop.CancelJob(this);
		}
		if (mChildJob != null)
		{
			mChildJob.RemoveJob();
		}
	}

	public string ParentName()
	{
		if (!HasParent)
		{
			return "";
		}
		if (mParentJob != null)
		{
			return "build job";
		}
		if (!(GnomanEmpire.Instance.EntityManager.Entity(mParentWorkshopID) is Workshop workshop))
		{
			return "";
		}
		foreach (WorkshopJob item in workshop.JobQueue)
		{
			if (item.mChildJob == this)
			{
				return Item.GroupName(item.CraftableItem.ItemID);
			}
		}
		return "";
	}

	public string ChildName()
	{
		if (mChildJob == null)
		{
			return "";
		}
		return Item.GroupName(mChildJob.CraftableItem.ItemID);
	}

	private void SetAutoQueue(bool autoQueue)
	{
		if (autoQueue != mAutoQueue)
		{
			mAutoQueue = autoQueue;
			if (!mAutoQueue && mChildJob != null)
			{
				mChildJob.RemoveJob();
				ChildJobComplete();
			}
		}
	}

	public static int ConvertRecipeIndex(string workshopID, int index)
	{
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 61)
		{
			return index;
		}
		if (!Enum.TryParse<WorkshopID>(workshopID, out var result))
		{
			return index;
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 22)
		{
			index = ConvertRecipeIndex22(result, index);
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 24)
		{
			index = ConvertRecipeIndex24(result, index);
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 25)
		{
			index = ConvertRecipeIndex25(result, index);
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 34)
		{
			index = ConvertRecipeIndex34(result, index);
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 35)
		{
			index = ConvertRecipeIndex35(result, index);
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 38)
		{
			index = ConvertRecipeIndex38(result, index);
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 49)
		{
			index = ConvertRecipeIndex49(result, index);
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 50)
		{
			index = ConvertRecipeIndex50(result, index);
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 50)
		{
			index = ConvertRecipeIndex58(result, index);
		}
		return ConvertRecipeIndex61(result, index);
	}

	private static int ConvertRecipeIndex61(WorkshopID workshopID, int index)
	{
		if (workshopID == GameLibrary.WorkshopID.Kiln)
		{
			if (index == 1)
			{
				return 2;
			}
		}
		return index;
	}

	private static int ConvertRecipeIndex58(WorkshopID workshopID, int index)
	{
		switch (workshopID)
		{
		case GameLibrary.WorkshopID.Carpenter:
			switch (index)
			{
			case 20:
				return 21;
			case 21:
				return 22;
			case 22:
				return 23;
			case 23:
				return 24;
			}
			break;
		case GameLibrary.WorkshopID.Tailor:
			switch (index)
			{
			case 1:
				return 2;
			case 2:
				return 3;
			case 3:
				return 4;
			case 4:
				return 5;
			case 5:
				return 6;
			}
			break;
		}
		return index;
	}

	private static int ConvertRecipeIndex50(WorkshopID workshopID, int index)
	{
		if (workshopID == GameLibrary.WorkshopID.Smelter)
		{
			switch (index)
			{
			case 23:
				return 25;
			case 24:
				return 26;
			case 25:
				return 27;
			case 26:
				return 28;
			case 27:
				return 29;
			case 28:
				return 30;
			case 29:
				return 31;
			case 30:
				return 32;
			case 31:
				return 33;
			case 32:
				return 34;
			case 33:
				return 35;
			case 34:
				return 36;
			case 35:
				return 37;
			case 36:
				return 38;
			case 37:
				return 39;
			case 38:
				return 40;
			case 39:
				return 41;
			case 40:
				return 42;
			case 41:
				return 43;
			case 42:
				return 44;
			case 43:
				return 45;
			case 44:
				return 46;
			case 45:
				return 47;
			case 46:
				return 48;
			case 47:
				return 49;
			case 48:
				return 50;
			case 49:
				return 51;
			case 50:
				return 52;
			case 51:
				return 53;
			case 52:
				return 54;
			case 53:
				return 55;
			}
		}
		return index;
	}

	private static int ConvertRecipeIndex49(WorkshopID workshopID, int index)
	{
		switch (workshopID)
		{
		case GameLibrary.WorkshopID.Carpenter:
			switch (index)
			{
			case 20:
				return 21;
			case 21:
				return 22;
			case 22:
				return 23;
			}
			break;
		case GameLibrary.WorkshopID.Stonemason:
			switch (index)
			{
			case 11:
				return 14;
			case 12:
				return 15;
			}
			break;
		}
		return index;
	}

	private static int ConvertRecipeIndex38(WorkshopID workshopID, int index)
	{
		if (workshopID == GameLibrary.WorkshopID.Carpenter)
		{
			switch (index)
			{
			case 19:
				return 20;
			case 20:
				return 21;
			case 21:
				return 22;
			}
		}
		return index;
	}

	private static int ConvertRecipeIndex35(WorkshopID workshopID, int index)
	{
		if (workshopID == GameLibrary.WorkshopID.Stonemason)
		{
			switch (index)
			{
			case 10:
				return 11;
			case 11:
				return 12;
			}
		}
		return index;
	}

	private static int ConvertRecipeIndex34(WorkshopID workshopID, int index)
	{
		if (workshopID == GameLibrary.WorkshopID.Smelter)
		{
			switch (index)
			{
			case 30:
				return 43;
			case 31:
				return 44;
			case 32:
				return 45;
			case 33:
				return 46;
			case 34:
				return 47;
			case 35:
				return 48;
			case 36:
				return 49;
			case 37:
				return 50;
			case 38:
				return 51;
			case 39:
				return 52;
			case 40:
				return 53;
			}
		}
		return index;
	}

	private static int ConvertRecipeIndex25(WorkshopID workshopID, int index)
	{
		if (workshopID == GameLibrary.WorkshopID.MachineShop)
		{
			switch (index)
			{
			case 5:
				return 10;
			case 6:
				return 5;
			case 7:
				return 6;
			case 8:
				return 7;
			case 9:
				return 8;
			case 10:
				return 9;
			}
		}
		return index;
	}

	private static int ConvertRecipeIndex24(WorkshopID workshopID, int index)
	{
		switch (workshopID)
		{
		case GameLibrary.WorkshopID.Carpenter:
			switch (index)
			{
			case 8:
				return 10;
			case 9:
				return 11;
			case 10:
				return 12;
			case 11:
				return 13;
			case 12:
				return 14;
			case 13:
				return 15;
			case 14:
				return 16;
			case 15:
				return 17;
			case 16:
				return 18;
			case 17:
				return 19;
			case 18:
				return 20;
			case 19:
				return 21;
			}
			break;
		case GameLibrary.WorkshopID.MachineShop:
			switch (index)
			{
			case 5:
				return 6;
			case 6:
				return 7;
			case 7:
				return 8;
			case 8:
				return 9;
			case 9:
				return 10;
			}
			break;
		}
		return index;
	}

	private static int ConvertRecipeIndex22(WorkshopID workshopID, int index)
	{
		switch (workshopID)
		{
		case GameLibrary.WorkshopID.Stonemason:
			switch (index)
			{
			case 3:
				return 10;
			case 4:
				return 11;
			}
			break;
		case GameLibrary.WorkshopID.Carpenter:
			switch (index)
			{
			case 0:
				return 2;
			case 1:
				return 3;
			case 2:
				return 4;
			case 3:
				return 6;
			case 4:
				return 7;
			case 5:
				return 8;
			case 6:
				return 9;
			case 7:
				return 10;
			}
			break;
		case GameLibrary.WorkshopID.Blacksmith:
			switch (index)
			{
			case 0:
				return 1;
			case 1:
				return 3;
			}
			break;
		case GameLibrary.WorkshopID.MachineShop:
			switch (index)
			{
			case 0:
				return 1;
			case 1:
				return 2;
			case 2:
				return 3;
			case 3:
				return 5;
			case 4:
				return 7;
			}
			break;
		case GameLibrary.WorkshopID.Tailor:
			if (index != 2)
			{
				break;
			}
			return 5;
		case GameLibrary.WorkshopID.Leatherworker:
			switch (index)
			{
			case 0:
				return 2;
			case 1:
				return 3;
			case 2:
				return 4;
			case 3:
				return 5;
			case 4:
				return 6;
			case 5:
				return 7;
			case 6:
				return 8;
			}
			break;
		case GameLibrary.WorkshopID.Weaponsmith:
			switch (index)
			{
			case 0:
				return 1;
			case 1:
				return 3;
			case 2:
				return 5;
			case 3:
				return 7;
			case 4:
				return 9;
			case 5:
				return 11;
			case 6:
				return 14;
			}
			break;
		case GameLibrary.WorkshopID.Armorer:
			switch (index)
			{
			case 0:
				return 1;
			case 1:
				return 2;
			case 2:
				return 3;
			case 3:
				return 4;
			case 4:
				return 5;
			case 5:
				return 6;
			}
			break;
		case GameLibrary.WorkshopID.Engineer:
			switch (index)
			{
			case 1:
				return 2;
			case 2:
				return 3;
			case 3:
				return 5;
			case 4:
				return 6;
			case 5:
				return 7;
			case 6:
				return 8;
			case 7:
				return 9;
			case 8:
				return 11;
			case 9:
				return 12;
			case 10:
				return 13;
			case 11:
				return 14;
			}
			break;
		}
		return index;
	}
}
