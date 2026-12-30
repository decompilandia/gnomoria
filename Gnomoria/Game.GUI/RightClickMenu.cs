using System.Collections.Generic;
using Game.GUI.Controls;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class RightClickMenu
{
	private ContextMenu mFloorMenu;

	private Vector3 mClickPos;

	public void Show(Vector2 mousePos)
	{
		GnomanEmpire.Instance.GuiManager.HUD.CloseWindow();
		BuildFloorMenuFromSettings();
		Camera camera = GnomanEmpire.Instance.Camera;
		mClickPos = camera.PickCellToGround();
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(mClickPos);
		if (cell == null)
		{
			mFloorMenu.Show(null, (int)mousePos.X - 8, (int)mousePos.Y - 8);
		}
		else if (cell.HasEmbeddedWall() && cell.EmbeddedWall is Workshop workshop)
		{
			workshop.ShowBuildMenu();
		}
		else if (cell.HasDesignation())
		{
			Designation designation = cell.Designation;
			designation.ShowUI();
		}
		else
		{
			mFloorMenu.Show(null, (int)mousePos.X - 8, (int)mousePos.Y - 8);
		}
	}

	private MenuItem CreateMenuItem(string text, string toolTip, EventHandler onClick)
	{
		MenuItem menuItem = new MenuItem();
		menuItem.Text = text;
		if (toolTip != null)
		{
			menuItem.CreateToolTip(mFloorMenu.Manager);
			menuItem.ToolTip.Text = toolTip;
		}
		if (onClick != null)
		{
			menuItem.Click += onClick;
		}
		return menuItem;
	}

	private void BuildFloorMenuFromSettings()
	{
		if (mFloorMenu == null)
		{
			mFloorMenu = new ContextMenu(GnomanEmpire.Instance.GuiManager.Manager);
			mFloorMenu.Init();
			mFloorMenu.VisibleChanged += VisibleChanged;
		}
		else
		{
			mFloorMenu.Items.Clear();
		}
		RightClickMenuSettings rightClickMenuSettings = GnomanEmpire.Instance.GameDefs.RightClickMenuSettings;
		RecursiveBuildMenu(rightClickMenuSettings.MenuItems, mFloorMenu.Items);
		MenuItem menuItem = CreateMenuItem("Debug", null, null);
		if (GnomanEmpire.Instance.Settings.DebugMode)
		{
			menuItem.Items.Add(CreateMenuItem("Spawn Item", "Spawn Item", OnSpawnItem));
			menuItem.Items.Add(CreateMenuItem("Remove Items", "Remove Items", OnRemoveItems));
			menuItem.Items.Add(CreateMenuItem("Spawn Character", "Spawn Character", OnSpawnCharacter));
			menuItem.Items.Add(BuildSpawnLiquidMenuItem());
			menuItem.Items.Add(CreateMenuItem("Remove Liquid", "Remove Liquid", OnRemoveLiquid));
			mFloorMenu.Items.Add(menuItem);
		}
	}

	private void RecursiveBuildMenu(List<RightClickMenuSettings.MenuItem> menuSettings, List<MenuItem> menuItems)
	{
		foreach (RightClickMenuSettings.MenuItem menuSetting in menuSettings)
		{
			if (menuSetting.Children.Count > 0)
			{
				MenuItem menuItem = CreateMenuItem(menuSetting.Text, menuSetting.ToolTip, null);
				RecursiveBuildMenu(menuSetting.Children, menuItem.Items);
				if (menuItem.Items.Count == 0)
				{
					menuItem.Enabled = false;
				}
				menuItems.Add(menuItem);
			}
			else if (menuSetting.Action != null)
			{
				MenuItem menuItem2 = BuildMenuItem(menuSetting);
				if (menuItem2 != null)
				{
					menuItems.Add(menuItem2);
				}
			}
		}
	}

	private MenuItem BuildMenuItem(RightClickMenuSettings.MenuItem menuSetting)
	{
		switch (menuSetting.Action.Type)
		{
		case JobType.BuildWorkshop:
			return BuildWorkshopMenuItem(menuSetting.Action.ID);
		case JobType.BuildConstruction:
		case JobType.BuildContainer:
		case JobType.BuildTrough:
			return BuildConstructionMenuItem(menuSetting.Action);
		case JobType.BuildMechanism:
			return BuildMechanismMenuItem(menuSetting.Action.ID);
		default:
			return CreateMenuItem(menuSetting.Text, menuSetting.ToolTip, SelectCallback(menuSetting.Action.Type));
		}
	}

	private EventHandler SelectCallback(JobType actionType)
	{
		return actionType switch
		{
			JobType.Mine => HUD.OnMine, 
			JobType.MineStairsUp => HUD.OnMineStairsUp, 
			JobType.MineRampUp => HUD.OnMineRampUp, 
			JobType.DigHole => HUD.OnDigFloor, 
			JobType.DigStairsDown => HUD.OnDigStairsDown, 
			JobType.DigRampDown => HUD.OnDigRampDown, 
			JobType.RemoveFloor => HUD.OnRemoveFloor, 
			JobType.RemoveRamp => HUD.OnFlatten, 
			JobType.ReplaceWall => HUD.OnReplaceWall, 
			JobType.ReplaceFloor => HUD.OnReplaceFloor, 
			JobType.FillHole => HUD.OnFillHole, 
			JobType.CreateFarm => HUD.OnFarm, 
			JobType.CreateUndergroundFarm => HUD.OnUndergroundFarm, 
			JobType.CreatePasture => HUD.OnPasture, 
			JobType.CreateGrove => HUD.OnGrove, 
			JobType.PlantTree => HUD.OnPlantTree, 
			JobType.FellTree => HUD.OnFellTree, 
			JobType.CutClipping => HUD.OnTakeClipping, 
			JobType.Forage => HUD.OnForage, 
			JobType.BuildDoor => HUD.OnBuild_Door, 
			JobType.BuildWall => HUD.OnBuild_Wall, 
			JobType.BuildFloor => HUD.OnBuild_Floor, 
			JobType.BuildStairsUp => HUD.OnBuild_StairsUp, 
			JobType.BuildStairsDown => HUD.OnBuild_StairsDown, 
			JobType.BuildInclineUp => HUD.OnBuild_InclineUp, 
			JobType.BuildInclineDown => HUD.OnBuild_InclineDown, 
			JobType.BuildRampUp => HUD.OnBuild_RampUp, 
			JobType.BuildRampDown => HUD.OnBuild_RampDown, 
			JobType.BuildScaffolding => HUD.OnBuild_Scaffolding, 
			JobType.CreateStockpile => HUD.OnStockpile, 
			JobType.CreatePersonalQuarters => HUD.OnBedroom, 
			JobType.CreateDormitory => HUD.OnDormitory, 
			JobType.CreateDiningRoom => HUD.OnDiningRoom, 
			JobType.CreateHospital => HUD.OnHospital, 
			JobType.CreateGuardArea => HUD.OnSquadStation, 
			JobType.CreatePatrolRoute => HUD.OnPatrolRoute, 
			JobType.CleanFloor => HUD.OnClearTile, 
			JobType.Deconstruct => HUD.OnDeconstruct, 
			JobType.RemoveDesignation => HUD.OnRemoveDesignation, 
			JobType.CancelJob => HUD.OnCancelJob, 
			JobType.BuildWell => HUD.OnBuild_Well, 
			JobType.Hide => HUD.OnHide, 
			JobType.SuspendJob => HUD.OnSuspendJob, 
			JobType.ResumeJob => HUD.OnResumeJob, 
			_ => null, 
		};
	}

	private MenuItem BuildConstructionMenuItem(RightClickMenuSettings.Action action)
	{
		string iD = action.ID;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		ConstructionDef constructionDef = gameDefs.ConstructionDef(iD);
		if (constructionDef == null)
		{
			return null;
		}
		MenuItem menuItem = new MenuItem();
		menuItem.Text = Construction.GroupName(iD);
		menuItem.Tag = iD;
		if (constructionDef.ToolTip != null)
		{
			menuItem.CreateToolTip(mFloorMenu.Manager);
			menuItem.ToolTip.Text = constructionDef.ToolTip;
		}
		menuItem.Click += delegate
		{
			string constructionID = (string)menuItem.Tag;
			ConstructionDef constructionDef2 = gameDefs.ConstructionDef(constructionID);
			TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
			if (action.Type == JobType.BuildTrough)
			{
				tileSelectionManager.SetMouseAction(JobType.BuildTrough, new BuildConstructionJobData(constructionID), multiselect: false, constructionDef2.Rotates, constructionDef2.RequiresFloor);
			}
			else if (action.Type == JobType.BuildContainer)
			{
				tileSelectionManager.SetMouseAction(JobType.BuildContainer, new BuildConstructionJobData(constructionID), multiselect: true, rotatable: false, groundSelect: true);
			}
			else
			{
				tileSelectionManager.SetMouseAction(JobType.BuildConstruction, new BuildConstructionJobData(constructionID), multiselect: false, constructionDef2.Rotates, constructionDef2.RequiresFloor);
			}
		};
		return menuItem;
	}

	private MenuItem BuildWorkshopMenuItem(string workshopID)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		WorkshopDef workshopDef = gameDefs.WorkshopDef(workshopID);
		if (workshopDef == null)
		{
			return null;
		}
		MenuItem menuItem = new MenuItem();
		menuItem.Text = workshopDef.Name;
		menuItem.CreateToolTip(mFloorMenu.Manager);
		menuItem.ToolTip.Text = workshopDef.Description;
		menuItem.Tag = workshopID;
		menuItem.Click += delegate
		{
			TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
			tileSelectionManager.SetMouseAction(JobType.BuildWorkshop, new BuildWorkshopJobData((string)menuItem.Tag), multiselect: false, rotatable: true, groundSelect: true);
		};
		return menuItem;
	}

	private MenuItem BuildMechanismMenuItem(string mechanismID)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		MechanismDef mechanismDef = gameDefs.MechanismDef(mechanismID);
		if (mechanismDef == null)
		{
			return null;
		}
		ConstructionDef constructionDef = gameDefs.ConstructionDef(mechanismDef.ConstructionID);
		BlueprintManager blueprintManager = GnomanEmpire.Instance.Fortress.BlueprintManager;
		if (!blueprintManager.UnlockedBlueprint(constructionDef.BlueprintID))
		{
			return null;
		}
		MenuItem menuItem = new MenuItem();
		menuItem.Text = Construction.GroupName(mechanismDef.ConstructionID);
		if (constructionDef.ToolTip != null)
		{
			menuItem.CreateToolTip(mFloorMenu.Manager);
			menuItem.ToolTip.Text = constructionDef.ToolTip;
		}
		menuItem.Tag = mechanismID;
		menuItem.Click += delegate
		{
			MechanismDef mechanismDef2 = gameDefs.MechanismDef(menuItem.Tag.ToString());
			ConstructionDef constructionDef2 = gameDefs.ConstructionDef(mechanismDef2.ConstructionID);
			TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
			tileSelectionManager.SetMouseAction(JobType.BuildMechanism, new BuildMechanismJobData(menuItem.Tag.ToString()), multiselect: false, constructionDef2.Rotates, !mechanismDef2.RequiresAir() && mechanismDef2.RequiresFloor);
		};
		return menuItem;
	}

	private MenuItem BuildSpawnLiquidMenuItem()
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		MenuItem menuItem = CreateMenuItem("Spawn Liquid", null, null);
		foreach (KeyValuePair<string, LiquidDef> liquidDef in gameDefs.LiquidDefs)
		{
			MenuItem spawnLiquid = CreateMenuItem($"Spawn {liquidDef.Value.LiquidID}", null, null);
			spawnLiquid.Tag = liquidDef.Value.LiquidID;
			spawnLiquid.Click += delegate
			{
				TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
				tileSelectionManager.SetMouseAction(JobType.SpawnLiquid, multiselect: true);
				tileSelectionManager.SetJobMaterial(spawnLiquid.Tag.ToString());
			};
			menuItem.Items.Add(spawnLiquid);
		}
		return menuItem;
	}

	private void VisibleChanged(object sender, EventArgs e)
	{
		if (mFloorMenu.Visible)
		{
			GnomanEmpire.Instance.Region.TileSelectionManager.RightClickMenuWasVisible = true;
		}
	}

	public void Dispose()
	{
		if (mFloorMenu != null)
		{
			mFloorMenu.Dispose();
			mFloorMenu = null;
		}
	}

	private void OnSpawnItem(object sender, EventArgs eventArgs)
	{
		InGameHUD hUD = GnomanEmpire.Instance.GuiManager.HUD;
		bool flag = !(hUD.ActiveWindow is StockUI);
		hUD.CloseWindow();
		if (flag)
		{
			hUD.ShowWindow(new SpawnItemUI(GnomanEmpire.Instance.GuiManager.Manager, mClickPos));
		}
	}

	private void OnRemoveItems(object sender, EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.RemoveItems, multiselect: true);
	}

	private void OnSpawnCharacter(object sender, EventArgs eventArgs)
	{
		InGameHUD hUD = GnomanEmpire.Instance.GuiManager.HUD;
		bool flag = !(hUD.ActiveWindow is StockUI);
		hUD.CloseWindow();
		if (flag)
		{
			hUD.ShowWindow(new SpawnCharacterUI(GnomanEmpire.Instance.GuiManager.Manager, mClickPos));
		}
	}

	private void OnRemoveLiquid(object sender, EventArgs eventArgs)
	{
		TileSelectionManager tileSelectionManager = GnomanEmpire.Instance.Region.TileSelectionManager;
		tileSelectionManager.SetMouseAction(JobType.RemoveLiquid, multiselect: true);
	}
}
