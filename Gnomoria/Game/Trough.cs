using System.Collections.Generic;
using System.IO;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class Trough : Construction
{
	private FillTroughJob mFillTroughJob;

	private List<Item> mContainedResources;

	private List<uint> mContainedResourcesIDs;

	private string mFoodID;

	private string mFoodMaterial;

	public bool HasJob => mFillTroughJob != null;

	public List<Item> ContainedResources => mContainedResources;

	public string FoodItemID => mFoodID;

	public string FoodMaterial => mFoodMaterial;

	public Trough(Vector3 position, string constructionID, List<Item> components)
		: base(position, constructionID, components)
	{
		mFillTroughJob = null;
		mContainedResources = new List<Item>();
		mFoodID = "ITEMID_NONE";
		mFoodMaterial = "MATERIALID_NONE";
	}

	public Trough(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
		int num = reader.ReadInt32();
		mContainedResourcesIDs = new List<uint>(num);
		mContainedResources = new List<Item>(num);
		for (int i = 0; i < num; i++)
		{
			mContainedResourcesIDs.Add(reader.ReadUInt32());
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 74)
		{
			mFoodID = Item.ConvertItemID(reader.ReadInt32());
		}
		else
		{
			mFoodID = reader.ReadString();
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 75)
		{
			mFoodMaterial = Map.ConvertMaterialID(reader.ReadInt32());
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 76)
		{
			mFoodMaterial = Map.ConvertMaterialID_Pre76(reader.ReadString());
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 78)
		{
			mFoodMaterial = Map.ConvertMaterialID_Pre78(reader.ReadString());
		}
		else
		{
			mFoodMaterial = reader.ReadString();
		}
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		foreach (uint mContainedResourcesID in mContainedResourcesIDs)
		{
			if (entityManager.Entity(mContainedResourcesID) is Item item && (item.Parent == this || item.ParentID == ID))
			{
				mContainedResources.Add(item);
			}
		}
		mContainedResourcesIDs = null;
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mContainedResources.Count);
		foreach (Item mContainedResource in mContainedResources)
		{
			writer.Write(mContainedResource.ID);
		}
		writer.Write(mFoodID);
		writer.Write(mFoodMaterial);
	}

	public override int TypeID()
	{
		return 43;
	}

	public override void Deconstruct()
	{
		base.Deconstruct();
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(Position);
		if (cell.Designation is Pasture pasture)
		{
			pasture.RemoveTrough(this);
		}
		CancelJob();
		DropAllItems();
	}

	public override string Name()
	{
		ConstructionDef constructionDef = GnomanEmpire.Instance.GameDefs.ConstructionDef(base.ConstructionID);
		return $"{base.Name()} ({mContainedResources.Count}/{constructionDef.EffectAmount(ItemEffectType.Storage)})";
	}

	public override void ShowDetailsUI()
	{
#if ANDROID
		if (Game.GUI.Mobile.MobileUI.Instance?.OpenObjectDetail(this) == true) return;
#endif
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new ViewTroughUI(GnomanEmpire.Instance.GuiManager.Manager, this));
	}

	public bool IsFull()
	{
		ConstructionDef constructionDef = GnomanEmpire.Instance.GameDefs.ConstructionDef(base.ConstructionID);
		return (float)mContainedResources.Count >= constructionDef.EffectAmount(ItemEffectType.Storage);
	}

	public void SetFoodSource(string itemID, string materialID)
	{
		bool flag = false;
		if (mFoodID != itemID || (mFoodMaterial != materialID && materialID != "MATERIALID_NONE"))
		{
			CancelJob();
			flag = true;
		}
		mFoodID = itemID;
		mFoodMaterial = materialID;
		if (flag)
		{
			DropMismatchedItems();
		}
	}

	public void AddItem(Item item)
	{
		mContainedResources.Add(item);
		item.Parent = this;
	}

	public bool EatFromTrough()
	{
		if (mContainedResources.Count > 0)
		{
			Item item = mContainedResources[mContainedResources.Count - 1];
			mContainedResources.RemoveAt(mContainedResources.Count - 1);
			item.Destroy();
			return true;
		}
		return false;
	}

	private void DropAllItems()
	{
		Fortress fortress = GnomanEmpire.Instance.Fortress;
		foreach (Item mContainedResource in mContainedResources)
		{
			mContainedResource.Parent = null;
			mContainedResource.MoveTo(Position);
			fortress.AddItem(mContainedResource);
		}
		mContainedResources.Clear();
	}

	private void DropMismatchedItems()
	{
		Fortress fortress = GnomanEmpire.Instance.Fortress;
		int num = 0;
		while (num < mContainedResources.Count)
		{
			Item item = mContainedResources[num];
			if (item.ItemID != mFoodID || (mFoodMaterial != "MATERIALID_NONE" && item.MaterialID != mFoodMaterial))
			{
				item.Parent = null;
				item.MoveTo(Position);
				fortress.AddItem(item);
				mContainedResources.RemoveAt(num);
			}
			else
			{
				num++;
			}
		}
	}

	public void SetCurrentJob(FillTroughJob job)
	{
		if (job != null && mFillTroughJob == null)
		{
			mFillTroughJob = job;
		}
	}

	public void JobCompleted(FillTroughJob job)
	{
		if (mFillTroughJob == job)
		{
			mFillTroughJob = null;
		}
	}

	public void CancelJob()
	{
		if (mFillTroughJob != null)
		{
			mFillTroughJob.Cancel();
		}
	}
}
