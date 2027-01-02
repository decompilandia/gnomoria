using System.Collections.Generic;
using System.IO;
using Game.GUI;
using GameLibrary;

namespace Game;

public class CommunityRoom : Room
{
	protected List<Construction> mAdditionalFurniture;

	public List<Construction> AdditionalFurniture => mAdditionalFurniture;

	public CommunityRoom(RoomType type, int level)
		: base(type, level)
	{
		mAdditionalFurniture = new List<Construction>();
	}

	public CommunityRoom(BinaryReader reader)
		: base(reader)
	{
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		int num = reader.ReadInt32();
		mAdditionalFurniture = new List<Construction>(num);
		for (int i = 0; i < num; i++)
		{
			if (entityManager.Entity(reader.ReadUInt32()) is Construction item)
			{
				mAdditionalFurniture.Add(item);
			}
		}
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mAdditionalFurniture.Count);
		foreach (Construction item in mAdditionalFurniture)
		{
			writer.Write(item.ID);
		}
	}

	protected override bool ShouldDraw()
	{
		if (mMouseHovered)
		{
			return true;
		}
		if (base.RoomType == RoomType.DiningRoom)
		{
			if (GnomanEmpire.Instance.Region.TileSelectionManager.NextJob == JobType.CreateDiningRoom || GnomanEmpire.Instance.Settings.ShowDiningRoom)
			{
				return true;
			}
		}
		else if (base.RoomType == RoomType.Dormitory)
		{
			if (GnomanEmpire.Instance.Region.TileSelectionManager.NextJob == JobType.CreateDormitory || GnomanEmpire.Instance.Settings.ShowDormitory)
			{
				return true;
			}
		}
		else if (base.RoomType == RoomType.Hospital && (GnomanEmpire.Instance.Region.TileSelectionManager.NextJob == JobType.CreateHospital || GnomanEmpire.Instance.Settings.ShowHospital))
		{
			return true;
		}
		return false;
	}

	public override void Remove()
	{
		if (GnomanEmpire.Instance.Fortress.RoomManager.GreatHall == this)
		{
			GnomanEmpire.Instance.Fortress.RoomManager.SetGreatHall(null);
		}
		mAdditionalFurniture.Clear();
		base.Remove();
	}

	public override void ShowUI()
	{
#if ANDROID
		if (Game.GUI.Mobile.MobileUI.Instance != null)
		{
			Game.GUI.Mobile.MobileUI.Instance.OpenDesignation(this);
			return;
		}
#endif
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new CommunityRoomUI(GnomanEmpire.Instance.GuiManager.Manager, this));
	}

	public override bool AddFurniture(Construction furniture)
	{
		ConstructionDef constructionDef = GnomanEmpire.Instance.GameDefs.ConstructionDef(furniture.ConstructionID);
		switch (mType)
		{
		case RoomType.Dormitory:
			if (constructionDef.HasEffect(ItemEffectType.Sleep) && !mFurniture.Contains(furniture))
			{
				mFurniture.Add(furniture);
				CalculateWorth();
				return true;
			}
			break;
		case RoomType.DiningRoom:
			if ((constructionDef.HasEffect(ItemEffectType.Sit) || constructionDef.HasEffect(ItemEffectType.Surface)) && !mFurniture.Contains(furniture))
			{
				mFurniture.Add(furniture);
				CalculateWorth();
				return true;
			}
			break;
		case RoomType.Hospital:
			if (constructionDef.HasEffect(ItemEffectType.Sleep) && !mFurniture.Contains(furniture))
			{
				mFurniture.Add(furniture);
				CalculateWorth();
				return true;
			}
			break;
		}
		if (!mAdditionalFurniture.Contains(furniture))
		{
			mAdditionalFurniture.Add(furniture);
			CalculateWorth();
			return true;
		}
		return false;
	}

	public override bool RemoveFurniture(Construction furniture)
	{
		if (mFurniture.Remove(furniture))
		{
			CalculateWorth();
			return true;
		}
		if (mAdditionalFurniture.Remove(furniture))
		{
			CalculateWorth();
			return true;
		}
		return false;
	}

	protected override void CalculateWorth()
	{
		base.CalculateWorth();
		foreach (Construction item in mAdditionalFurniture)
		{
			mTotalWorth += item.Value();
		}
	}
}
