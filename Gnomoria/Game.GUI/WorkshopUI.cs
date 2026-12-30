using System.Collections.Generic;
using System.Text;
using Game.GUI.Controls;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class WorkshopUI : TabbedWindow
{
	private static int mWidth = 750;

	private static int mHeight = 500;

	private static Vector2 mPosition = new Vector2(-1f);

	public static int DefaultWidth
	{
		get
		{
			return mWidth;
		}
		set
		{
			mWidth = value;
		}
	}

	public static int DefaultHeight
	{
		get
		{
			return mHeight;
		}
		set
		{
			mHeight = value;
		}
	}

	public static Vector2 DefaultPosition
	{
		get
		{
			return mPosition;
		}
		set
		{
			mPosition = value;
		}
	}

	public WorkshopUI(Manager manager, Workshop workshop)
		: base(manager)
	{
		MinimumWidth = 750;
		MinimumHeight = 500;
		Width = 750;
		Height = 500;
		Resizable = true;
		StringBuilder stringBuilder = new StringBuilder(workshop.Name());
		float num = workshop.Efficiency();
		if (num == 0f)
		{
			stringBuilder.Append(" (Production Halted - No Room)");
		}
		else if (num < 1f)
		{
			stringBuilder.AppendFormat(" (Efficiency: {0:##0%})", num);
		}
		Text = stringBuilder.ToString();
		AddPage("Overview", new WorkshopOverviewUI(Manager, workshop));
		AddPage("Craft", new WorkshopCraftUI(Manager, workshop));
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		AutomatonSettings automatonSettings = gameDefs.AutomatonSettings;
		if (workshop.WorkshopID == automatonSettings.RepairWorkshopID)
		{
			BlueprintManager blueprintManager = GnomanEmpire.Instance.Fortress.BlueprintManager;
			Dictionary<string, List<CraftableItem>> dictionary = GnomanEmpire.Instance.World.AIDirector.FindCraftableItems(automatonSettings.AutomatonItemID, "MATERIALID_NONE");
			bool flag = false;
			foreach (KeyValuePair<string, List<CraftableItem>> item in dictionary)
			{
				foreach (CraftableItem item2 in item.Value)
				{
					if (blueprintManager.UnlockedBlueprint(item2.BlueprintID))
					{
						AddPage("Rebuild Automaton", new WorkshopRebuildAutomatonUI(Manager, workshop));
						flag = true;
						break;
					}
				}
				if (flag)
				{
					break;
				}
			}
		}
		mTabControl.SelectedIndex = 1;
		OnActivate();
		Center();
		if (mWidth < MinimumWidth)
		{
			mWidth = MinimumWidth;
		}
		if (mHeight < MinimumHeight)
		{
			mHeight = MinimumHeight;
		}
		if (mPosition.X < 0f || mPosition.Y < 0f || mPosition.X + (float)mWidth >= (float)Manager.ScreenWidth || mPosition.Y + (float)mHeight >= (float)Manager.ScreenHeight)
		{
			mWidth = Width;
			mHeight = Height;
			mPosition.X = Left;
			mPosition.Y = Top;
		}
		Width = mWidth;
		Height = mHeight;
		Left = (int)mPosition.X;
		Top = (int)mPosition.Y;
		base.Resize += delegate
		{
			mWidth = Width;
			mHeight = Height;
			mPosition.X = Left;
			mPosition.Y = Top;
		};
		base.Move += delegate
		{
			mPosition.X = Left;
			mPosition.Y = Top;
		};
		WorkshopDef workshopDef = GnomanEmpire.Instance.GameDefs.WorkshopDef(workshop.WorkshopID);
		if (workshopDef.AudioEventClick != "")
		{
			GnomanEmpire.Instance.AudioManager.FireSFXEvent2D(workshopDef.AudioEventClick);
		}
	}

	public override void Close()
	{
		base.Close();
		GnomanEmpire.Instance.Settings.ApplyUIChanges();
	}
}
