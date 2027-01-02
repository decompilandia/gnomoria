using System.IO;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class GuardStation : MilitaryStation
{
	public GuardStation(int level)
		: base(level)
	{
		mType = MilitaryStationType.GuardArea;
		mColor = new Color(0.75f, 0f, 0f, 0.25f);
	}

	public GuardStation(BinaryReader reader)
		: base(reader)
	{
		if (GnomanEmpire.Instance.LoadingSaveVersion < 8)
		{
			mType = MilitaryStationType.GuardArea;
		}
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
	}

	protected override bool CanDesignateCell(MapCell cell, Vector3 pos)
	{
		return GnomanEmpire.Instance.Map.IsWalkable(pos) && !cell.HasWall() && cell.ProposedJob == null && !cell.HasDesignation();
	}

	protected override void FinishedDividingAreas()
	{
	}

	protected override void AddingCell(MapCell cell)
	{
	}

	public override void RemoveFromManager()
	{
		GnomanEmpire.Instance.Fortress.Military.RemoveGuardStation(this);
	}

	protected override void RemovingCell(MapCell cell)
	{
	}

	protected override bool ShouldDraw()
	{
		return mMouseHovered || GnomanEmpire.Instance.Region.TileSelectionManager.NextJob == JobType.CreateGuardArea || GnomanEmpire.Instance.Settings.ShowGuardArea;
	}

	protected override string GenerateName()
	{
		return "Guard Station";
	}

	public DefendOrder FindGuardPost()
	{
		float num = 0f;
		foreach (Rectangle mArea in mAreas)
		{
			num += (float)((mArea.Width + 1) * (mArea.Height + 1));
		}
		float num2 = (float)GnomanEmpire.Instance.Rand.NextDouble() * num;
		float num3 = 0f;
		foreach (Rectangle mArea2 in mAreas)
		{
			num3 += (float)((mArea2.Width + 1) * (mArea2.Height + 1));
			if (num2 < num3)
			{
				Vector3 pos = new Vector3(mArea2.X + GnomanEmpire.Instance.Rand.Next(mArea2.Width + 1), mArea2.Y + GnomanEmpire.Instance.Rand.Next(mArea2.Height + 1), mLevel);
				return new DefendOrder(pos);
			}
		}
		return null;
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
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new GuardStationUI(GnomanEmpire.Instance.GuiManager.Manager, this));
	}
}
