using System;
using System.Collections.Generic;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class Room : Designation
{
	protected RoomType mType;

	protected List<Construction> mFurniture;

	protected List<Construction> mBorderingConstructions;

	protected bool mHasPrivacy;

	protected uint mTotalWorth;

	public RoomType RoomType => mType;

	public List<Construction> Furniture => mFurniture;

	public List<Construction> BorderingConstructions => mBorderingConstructions;

	public bool HasPrivacy => mHasPrivacy;

	public Room(RoomType type, int level)
		: base(level)
	{
		mType = type;
		mFurniture = new List<Construction>();
		mBorderingConstructions = new List<Construction>();
		mColor = new Color(0f, 0.75f, 0.75f, 0.25f);
		mAllowConstructions = true;
		mTotalWorth = 0u;
	}

	public Room(BinaryReader reader)
		: base(reader)
	{
		mType = (RoomType)reader.ReadInt32();
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		int num = reader.ReadInt32();
		mFurniture = new List<Construction>(num);
		for (int i = 0; i < num; i++)
		{
			if (entityManager.Entity(reader.ReadUInt32()) is Construction item)
			{
				mFurniture.Add(item);
			}
		}
		num = reader.ReadInt32();
		mBorderingConstructions = new List<Construction>(num);
		for (int i = 0; i < num; i++)
		{
			if (entityManager.Entity(reader.ReadUInt32()) is Construction item2)
			{
				mBorderingConstructions.Add(item2);
			}
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 53)
		{
			UpdatePrivacyStatus();
		}
		else
		{
			mHasPrivacy = reader.ReadBoolean();
		}
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
		CalculateWorth();
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write((int)mType);
		writer.Write(mFurniture.Count);
		foreach (Construction item in mFurniture)
		{
			writer.Write(item.ID);
		}
		writer.Write(mBorderingConstructions.Count);
		foreach (Construction mBorderingConstruction in mBorderingConstructions)
		{
			writer.Write(mBorderingConstruction.ID);
		}
		writer.Write(mHasPrivacy);
	}

	protected override bool ShouldDraw()
	{
		return mMouseHovered;
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 pos, float visibility)
	{
		base.Draw(spriteBatch, pos, visibility);
	}

	public override void Remove()
	{
		mFurniture.Clear();
		mBorderingConstructions.Clear();
		base.Remove();
	}

	public override void RemoveFromManager()
	{
		GnomanEmpire.Instance.Fortress.RoomManager.RemoveRoom(this);
	}

	protected override void FinishedDividingAreas()
	{
		mBorderingConstructions.Clear();
		foreach (Rectangle mArea in mAreas)
		{
			AddBorderingConstructions(mArea);
		}
		CalculateWorth();
		UpdatePrivacyStatus();
	}

	protected virtual void AddBorderingConstructions(Rectangle area)
	{
		Vector3 pos = new Vector3(area.Left - 1, area.Top - 1, mLevel);
		Vector3 pos2 = new Vector3(area.Left + area.Width + 1, area.Top - 1, mLevel);
		Map map = GnomanEmpire.Instance.Map;
		for (int i = -1; i <= area.Height + 1; i++)
		{
			pos.Y = area.Top + i;
			pos2.Y = area.Top + i;
			MapCell cell = map.GetCell(pos);
			if (cell != null && cell.Designation == null && (cell.EmbeddedWall is ConstructedTerrain || cell.EmbeddedWall is Door))
			{
				AddBorderingConstruction(cell.EmbeddedWall as Construction, updatePrivacy: false);
			}
			cell = map.GetCell(pos2);
			if (cell != null && cell.Designation == null && (cell.EmbeddedWall is ConstructedTerrain || cell.EmbeddedWall is Door))
			{
				AddBorderingConstruction(cell.EmbeddedWall as Construction, updatePrivacy: false);
			}
		}
		pos = new Vector3(area.Left, area.Top - 1, mLevel);
		pos2 = new Vector3(area.Left, area.Top + area.Height + 1, mLevel);
		for (int i = 0; i <= area.Width; i++)
		{
			pos.X = area.Left + i;
			pos2.X = area.Left + i;
			MapCell cell = map.GetCell(pos);
			if (cell != null && cell.Designation == null && (cell.EmbeddedWall is ConstructedTerrain || cell.EmbeddedWall is Door))
			{
				AddBorderingConstruction(cell.EmbeddedWall as Construction, updatePrivacy: false);
			}
			cell = map.GetCell(pos2);
			if (cell != null && cell.Designation == null && (cell.EmbeddedWall is ConstructedTerrain || cell.EmbeddedWall is Door))
			{
				AddBorderingConstruction(cell.EmbeddedWall as Construction, updatePrivacy: false);
			}
		}
	}

	protected override void AddingCell(MapCell cell)
	{
		if (cell.EmbeddedWall is Construction)
		{
			AddFurniture(cell.EmbeddedWall as Construction);
		}
		if (cell.EmbeddedFloor is Construction)
		{
			AddFurniture(cell.EmbeddedFloor as Construction);
		}
	}

	protected override void RemovingCell(MapCell cell)
	{
		if (cell.ProposedJob != null)
		{
			cell.ProposedJob.RemoveJob();
		}
	}

	public virtual bool AddFurniture(Construction furniture)
	{
		if (!mFurniture.Contains(furniture))
		{
			mFurniture.Add(furniture);
			CalculateWorth();
			return true;
		}
		return false;
	}

	public virtual bool RemoveFurniture(Construction furniture)
	{
		if (mFurniture.Remove(furniture))
		{
			CalculateWorth();
			return true;
		}
		return false;
	}

	public virtual bool AddBorderingConstruction(Construction furniture, bool updatePrivacy = true)
	{
		if (updatePrivacy)
		{
			UpdatePrivacyStatus();
		}
		if (!mBorderingConstructions.Contains(furniture))
		{
			mBorderingConstructions.Add(furniture);
			CalculateWorth();
			return true;
		}
		return false;
	}

	public virtual bool RemoveBorderingConstruction(Construction furniture, bool updatePrivacy = true)
	{
		if (updatePrivacy)
		{
			UpdatePrivacyStatus();
		}
		if (mBorderingConstructions.Remove(furniture))
		{
			CalculateWorth();
			return true;
		}
		return false;
	}

	protected override string GenerateName()
	{
		switch (mType)
		{
		case RoomType.PersonalQuarters:
			return "pesonal quarters";
		case RoomType.Dormitory:
			return "dormitory";
		case RoomType.DiningRoom:
			if (this == GnomanEmpire.Instance.Fortress.RoomManager.GreatHall)
			{
				return "Great Hall";
			}
			return "dining room";
		case RoomType.Hospital:
			return "hospital";
		default:
			return "room";
		}
	}

	protected override bool CanDesignateCell(MapCell cell, Vector3 pos)
	{
		return !cell.HasNaturalWall() && !(cell.EmbeddedWall is ConstructedTerrain) && !cell.HasRamp() && cell.ProposedJob == null && !cell.HasDesignation();
	}

	public override void ShowUI()
	{
	}

	public virtual bool HasBed()
	{
		foreach (Construction item in mFurniture)
		{
			if (item.EffectAmount(ItemEffectType.Sleep) > 0f)
			{
				return true;
			}
		}
		return false;
	}

	public virtual void UpdatePrivacyStatus()
	{
		foreach (Rectangle mArea in mAreas)
		{
			if (!AreaHasPrivacy(mArea))
			{
				mHasPrivacy = false;
				return;
			}
		}
		mHasPrivacy = true;
	}

	protected virtual bool AreaHasPrivacy(Rectangle area)
	{
		Vector3 pos = new Vector3(area.Left - 1, area.Top - 1, mLevel);
		Vector3 pos2 = new Vector3(area.Left + area.Width + 1, area.Top - 1, mLevel);
		Map map = GnomanEmpire.Instance.Map;
		for (int i = 0; i <= area.Height; i++)
		{
			pos.Y = area.Top + i;
			pos2.Y = area.Top + i;
			if (!CheckCellForPrivacy(map.GetCell(pos)) && !CheckCellForPrivacy(map.GetCell(new Vector3(area.Left, pos.Y, pos.Z))))
			{
				return false;
			}
			if (!CheckCellForPrivacy(map.GetCell(pos2)) && !CheckCellForPrivacy(map.GetCell(new Vector3(area.Left + area.Width, pos2.Y, pos2.Z))))
			{
				return false;
			}
		}
		pos = new Vector3(area.Left, area.Top - 1, mLevel);
		pos2 = new Vector3(area.Left, area.Top + area.Height + 1, mLevel);
		for (int i = 0; i <= area.Width; i++)
		{
			pos.X = area.Left + i;
			pos2.X = area.Left + i;
			if (!CheckCellForPrivacy(map.GetCell(pos)) && !CheckCellForPrivacy(map.GetCell(new Vector3(pos.X, area.Top, pos.Z))))
			{
				return false;
			}
			if (!CheckCellForPrivacy(map.GetCell(pos2)) && !CheckCellForPrivacy(map.GetCell(new Vector3(pos2.X, area.Top + area.Height, pos2.Z))))
			{
				return false;
			}
		}
		return true;
	}

	protected bool CheckCellForPrivacy(MapCell cell)
	{
		if (cell == null)
		{
			return false;
		}
		if (cell.Designation == this)
		{
			return true;
		}
		if (cell.HasNaturalWall() || cell.EmbeddedWall is ConstructedTerrain || cell.EmbeddedWall is Door)
		{
			return true;
		}
		return false;
	}

	public uint TotalWorth()
	{
		return mTotalWorth;
	}

	protected virtual void CalculateWorth()
	{
		mTotalWorth = 0u;
		foreach (Construction item in mFurniture)
		{
			mTotalWorth += item.Value();
		}
		foreach (Construction mBorderingConstruction in mBorderingConstructions)
		{
			mTotalWorth += mBorderingConstruction.Value();
		}
	}

	public override Vector3 RandomPosition()
	{
		Map map = GnomanEmpire.Instance.Map;
		Random rand = GnomanEmpire.Instance.Rand;
		if (rand.NextDouble() > 0.25)
		{
			List<Construction> list = new List<Construction>(mFurniture);
			while (list.Count > 0)
			{
				int index = rand.Next(list.Count);
				if (list[index].EffectAmount(ItemEffectType.Sit) > 0f && map.GetCell(list[index].Position).Characters.Count == 0)
				{
					return list[index].Position;
				}
				list.RemoveAt(index);
			}
		}
		return base.RandomPosition();
	}
}
