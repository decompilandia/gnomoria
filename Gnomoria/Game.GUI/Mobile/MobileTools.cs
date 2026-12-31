#if ANDROID
using System;
using System.Collections.Generic;
using Game.GUI.Controls;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game.GUI.Mobile;

public sealed class MobileTool
{
	public string Label;

	public Rectangle Icon;

	public Action Perform;
}

public sealed class MobileToolCategory
{
	public string Label;

	public Rectangle Icon;

	public List<MobileTool> Tools = new List<MobileTool>();
}

public sealed class MobileAction
{
	public string Label;

	public string Subtitle;

	public List<MobileAction> Children;

	public Action Perform;

	public bool IsSubmenu => Children != null && Children.Count > 0;
}

public static class MobileTools
{
	private static List<MobileToolCategory> sCategories;

	public static List<MobileToolCategory> Categories
	{
		get
		{
			if (sCategories == null)
			{
				sCategories = BuildCategories();
			}
			return sCategories;
		}
	}

	private static Game.GUI.Controls.EventHandler Handler(Action<object, Game.GUI.Controls.EventArgs> action)
	{
		return new Game.GUI.Controls.EventHandler(action);
	}

	private static MobileTool Tool(string label, int sx, int sy, Game.GUI.Controls.EventHandler handler)
	{
		return new MobileTool
		{
			Label = label,
			Icon = new Rectangle(sx, sy, 32, 32),
			Perform = delegate
			{
				handler(null, new Game.GUI.Controls.EventArgs());
			}
		};
	}

	private static List<MobileToolCategory> BuildCategories()
	{
		List<MobileToolCategory> list = new List<MobileToolCategory>();
		MobileToolCategory terrain = new MobileToolCategory
		{
			Label = "Terrain",
			Icon = new Rectangle(0, 0, 32, 32)
		};
		terrain.Tools.Add(Tool("Mine Wall", 64, 0, HUD.OnMine));
		terrain.Tools.Add(Tool("Mine Stairs Up", 96, 0, HUD.OnMineStairsUp));
		terrain.Tools.Add(Tool("Mine Ramp Up", 128, 0, HUD.OnMineRampUp));
		terrain.Tools.Add(Tool("Dig Hole", 192, 0, HUD.OnDigFloor));
		terrain.Tools.Add(Tool("Dig Stairs Down", 224, 0, HUD.OnDigStairsDown));
		terrain.Tools.Add(Tool("Dig Ramp Down", 256, 0, HUD.OnDigRampDown));
		terrain.Tools.Add(Tool("Remove Floor", 288, 0, HUD.OnRemoveFloor));
		terrain.Tools.Add(Tool("Remove Ramp", 320, 0, HUD.OnFlatten));
		terrain.Tools.Add(Tool("Replace Wall", 352, 0, HUD.OnReplaceWall));
		terrain.Tools.Add(Tool("Replace Floor", 384, 0, HUD.OnReplaceFloor));
		terrain.Tools.Add(Tool("Fill Hole", 0, 64, HUD.OnFillHole));
		terrain.Tools.Add(Tool("Hide", 0, 64, HUD.OnHide));
		list.Add(terrain);

		MobileToolCategory agriculture = new MobileToolCategory
		{
			Label = "Farm",
			Icon = new Rectangle(0, 32, 32, 32)
		};
		agriculture.Tools.Add(Tool("Farm", 32, 32, HUD.OnFarm));
		agriculture.Tools.Add(Tool("Underground Farm", 32, 32, HUD.OnUndergroundFarm));
		agriculture.Tools.Add(Tool("Pasture", 64, 32, HUD.OnPasture));
		agriculture.Tools.Add(Tool("Grove", 96, 32, HUD.OnGrove));
		agriculture.Tools.Add(Tool("Plant Trees", 96, 32, HUD.OnPlantTree));
		agriculture.Tools.Add(Tool("Fell Trees", 128, 32, HUD.OnFellTree));
		agriculture.Tools.Add(Tool("Take Clipping", 160, 32, HUD.OnTakeClipping));
		agriculture.Tools.Add(Tool("Forage", 192, 32, HUD.OnForage));
		list.Add(agriculture);

		MobileToolCategory build = new MobileToolCategory
		{
			Label = "Build",
			Icon = new Rectangle(224, 32, 32, 32)
		};
		build.Tools.Add(Tool("Workshop", 256, 32, HUD.OnBuild_Workshops));
		build.Tools.Add(Tool("Mechanism", 288, 32, HUD.OnBuild_Mechanisms));
		build.Tools.Add(Tool("Furniture", 320, 32, HUD.OnBuild_Furniture));
		build.Tools.Add(Tool("Storage", 352, 32, HUD.OnBuild_Containers));
		build.Tools.Add(Tool("Wall", 0, 64, HUD.OnBuild_Wall));
		build.Tools.Add(Tool("Floor", 32, 64, HUD.OnBuild_Floor));
		build.Tools.Add(Tool("Stairs Up", 64, 64, HUD.OnBuild_StairsUp));
		build.Tools.Add(Tool("Stairs Down", 96, 64, HUD.OnBuild_StairsDown));
		build.Tools.Add(Tool("Ramp Up", 128, 64, HUD.OnBuild_RampUp));
		build.Tools.Add(Tool("Ramp Down", 160, 64, HUD.OnBuild_RampDown));
		build.Tools.Add(Tool("Scaffolding", 0, 64, HUD.OnBuild_Scaffolding));
		build.Tools.Add(Tool("Well", 384, 32, HUD.OnBuild_Well));
		list.Add(build);

		MobileToolCategory zone = new MobileToolCategory
		{
			Label = "Zone",
			Icon = new Rectangle(192, 64, 32, 32)
		};
		zone.Tools.Add(Tool("Stockpile", 224, 64, HUD.OnStockpile));
		zone.Tools.Add(Tool("Farm", 256, 64, HUD.OnFarm));
		zone.Tools.Add(Tool("Underground Farm", 32, 32, HUD.OnUndergroundFarm));
		zone.Tools.Add(Tool("Pasture", 288, 64, HUD.OnPasture));
		zone.Tools.Add(Tool("Grove", 96, 32, HUD.OnGrove));
		zone.Tools.Add(Tool("Personal Quarters", 320, 64, HUD.OnBedroom));
		zone.Tools.Add(Tool("Dormitory", 352, 64, HUD.OnDormitory));
		zone.Tools.Add(Tool("Dining Room", 384, 64, HUD.OnDiningRoom));
		zone.Tools.Add(Tool("Hospital", 384, 64, HUD.OnHospital));
		zone.Tools.Add(Tool("Guard Area", 0, 96, HUD.OnSquadStation));
		zone.Tools.Add(Tool("Patrol Route", 32, 96, HUD.OnPatrolRoute));
		list.Add(zone);

		MobileToolCategory jobs = new MobileToolCategory
		{
			Label = "Jobs",
			Icon = new Rectangle(0, 64, 32, 32)
		};
		jobs.Tools.Add(Tool("Suspend Job", 0, 64, HUD.OnSuspendJob));
		jobs.Tools.Add(Tool("Resume Job", 0, 64, HUD.OnResumeJob));
		jobs.Tools.Add(Tool("Cancel Job", 128, 96, HUD.OnCancelJob));
		jobs.Tools.Add(Tool("Clean Floor", 352, 32, HUD.OnClearTile));
		jobs.Tools.Add(Tool("Deconstruct", 64, 96, HUD.OnDeconstruct));
		jobs.Tools.Add(Tool("Remove Designation", 96, 96, HUD.OnRemoveDesignation));
		list.Add(jobs);
		return list;
	}

	public static string ActiveToolName()
	{
		TileSelectionManager selection = GnomanEmpire.Instance.Region?.TileSelectionManager;
		if (selection == null || selection.NextJob == JobType.Invalid)
		{
			return null;
		}
		string name = selection.NextJob.ToString();
		List<MobileToolCategory> categories = Categories;
		foreach (MobileToolCategory category in categories)
		{
			foreach (MobileTool tool in category.Tools)
			{
				if (string.Equals(tool.Label.Replace(" ", ""), name, StringComparison.OrdinalIgnoreCase))
				{
					return tool.Label;
				}
			}
		}
		// split PascalCase for readability
		return AddSpaces(name);
	}

	private static string AddSpaces(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return value;
		}
		System.Text.StringBuilder builder = new System.Text.StringBuilder();
		for (int i = 0; i < value.Length; i++)
		{
			if (i > 0 && char.IsUpper(value[i]) && !char.IsUpper(value[i - 1]))
			{
				builder.Append(' ');
			}
			builder.Append(value[i]);
		}
		return builder.ToString();
	}

	public static List<MobileAction> BuildRightClickActions()
	{
		List<MobileAction> result = new List<MobileAction>();
		RightClickMenuSettings settings = GnomanEmpire.Instance.GameDefs?.RightClickMenuSettings;
		if (settings == null || settings.MenuItems == null)
		{
			return result;
		}
		BuildMenuItems(settings.MenuItems, result);
		return result;
	}

	private static void BuildMenuItems(List<RightClickMenuSettings.MenuItem> source, List<MobileAction> target)
	{
		foreach (RightClickMenuSettings.MenuItem item in source)
		{
			MobileAction action = BuildAction(item);
			if (action != null)
			{
				target.Add(action);
			}
		}
	}

	private static MobileAction BuildAction(RightClickMenuSettings.MenuItem item)
	{
		if (item.Children != null && item.Children.Count > 0)
		{
			List<MobileAction> children = new List<MobileAction>();
			BuildMenuItems(item.Children, children);
			if (children.Count == 0)
			{
				return null;
			}
			return new MobileAction
			{
				Label = item.Text,
				Subtitle = item.ToolTip,
				Children = children
			};
		}
		if (item.Action == null)
		{
			return null;
		}
		return BuildJobAction(item.Text, item.ToolTip, item.Action);
	}

	private static MobileAction BuildJobAction(string text, string tooltip, RightClickMenuSettings.Action action)
	{
		GameDefs defs = GnomanEmpire.Instance.GameDefs;
		switch (action.Type)
		{
		case JobType.BuildWorkshop:
		{
			WorkshopDef def = defs.WorkshopDef(action.ID);
			if (def == null)
			{
				return null;
			}
			string id = action.ID;
			return new MobileAction
			{
				Label = def.Name,
				Subtitle = def.Description,
				Perform = delegate
				{
					GnomanEmpire.Instance.Region.TileSelectionManager.SetMouseAction(JobType.BuildWorkshop, new BuildWorkshopJobData(id), multiselect: false, rotatable: true, groundSelect: true);
				}
			};
		}
		case JobType.BuildConstruction:
		case JobType.BuildContainer:
		case JobType.BuildTrough:
		{
			ConstructionDef def2 = defs.ConstructionDef(action.ID);
			if (def2 == null)
			{
				return null;
			}
			string id2 = action.ID;
			JobType type = action.Type;
			return new MobileAction
			{
				Label = Construction.GroupName(id2),
				Subtitle = def2.ToolTip,
				Perform = delegate
				{
					TileSelectionManager selection = GnomanEmpire.Instance.Region.TileSelectionManager;
					ConstructionDef def3 = defs.ConstructionDef(id2);
					if (type == JobType.BuildTrough)
					{
						selection.SetMouseAction(JobType.BuildTrough, new BuildConstructionJobData(id2), multiselect: false, rotatable: def3.Rotates, groundSelect: def3.RequiresFloor);
					}
					else if (type == JobType.BuildContainer)
					{
						selection.SetMouseAction(JobType.BuildContainer, new BuildConstructionJobData(id2), multiselect: true, rotatable: false, groundSelect: true);
					}
					else
					{
						selection.SetMouseAction(JobType.BuildConstruction, new BuildConstructionJobData(id2), multiselect: false, rotatable: def3.Rotates, groundSelect: def3.RequiresFloor);
					}
				}
			};
		}
		case JobType.BuildMechanism:
		{
			MechanismDef mechanism = defs.MechanismDef(action.ID);
			if (mechanism == null)
			{
				return null;
			}
			ConstructionDef cdef = defs.ConstructionDef(mechanism.ConstructionID);
			if (cdef == null || !GnomanEmpire.Instance.Fortress.BlueprintManager.UnlockedBlueprint(cdef.BlueprintID))
			{
				return null;
			}
			string id3 = action.ID;
			return new MobileAction
			{
				Label = Construction.GroupName(mechanism.ConstructionID),
				Subtitle = cdef.ToolTip,
				Perform = delegate
				{
					MechanismDef mechanismDef2 = defs.MechanismDef(id3);
					ConstructionDef cdef2 = defs.ConstructionDef(mechanismDef2.ConstructionID);
					GnomanEmpire.Instance.Region.TileSelectionManager.SetMouseAction(JobType.BuildMechanism, new BuildMechanismJobData(id3), multiselect: false, rotatable: cdef2.Rotates, groundSelect: !mechanismDef2.RequiresAir() && mechanismDef2.RequiresFloor);
				}
			};
		}
		default:
		{
			Game.GUI.Controls.EventHandler handler = SelectCallback(action.Type);
			if (handler == null)
			{
				return null;
			}
			return new MobileAction
			{
				Label = text,
				Subtitle = tooltip,
				Perform = delegate
				{
					handler(null, new Game.GUI.Controls.EventArgs());
				}
			};
		}
		}
	}

	private static Game.GUI.Controls.EventHandler SelectCallback(JobType actionType)
	{
		switch (actionType)
		{
		case JobType.Mine: return HUD.OnMine;
		case JobType.MineStairsUp: return HUD.OnMineStairsUp;
		case JobType.MineRampUp: return HUD.OnMineRampUp;
		case JobType.DigHole: return HUD.OnDigFloor;
		case JobType.DigStairsDown: return HUD.OnDigStairsDown;
		case JobType.DigRampDown: return HUD.OnDigRampDown;
		case JobType.RemoveFloor: return HUD.OnRemoveFloor;
		case JobType.RemoveRamp: return HUD.OnFlatten;
		case JobType.ReplaceWall: return HUD.OnReplaceWall;
		case JobType.ReplaceFloor: return HUD.OnReplaceFloor;
		case JobType.FillHole: return HUD.OnFillHole;
		case JobType.CreateFarm: return HUD.OnFarm;
		case JobType.CreateUndergroundFarm: return HUD.OnUndergroundFarm;
		case JobType.CreatePasture: return HUD.OnPasture;
		case JobType.CreateGrove: return HUD.OnGrove;
		case JobType.PlantTree: return HUD.OnPlantTree;
		case JobType.FellTree: return HUD.OnFellTree;
		case JobType.CutClipping: return HUD.OnTakeClipping;
		case JobType.Forage: return HUD.OnForage;
		case JobType.BuildDoor: return HUD.OnBuild_Door;
		case JobType.BuildWall: return HUD.OnBuild_Wall;
		case JobType.BuildFloor: return HUD.OnBuild_Floor;
		case JobType.BuildStairsUp: return HUD.OnBuild_StairsUp;
		case JobType.BuildStairsDown: return HUD.OnBuild_StairsDown;
		case JobType.BuildInclineUp: return HUD.OnBuild_InclineUp;
		case JobType.BuildInclineDown: return HUD.OnBuild_InclineDown;
		case JobType.BuildRampUp: return HUD.OnBuild_RampUp;
		case JobType.BuildRampDown: return HUD.OnBuild_RampDown;
		case JobType.BuildScaffolding: return HUD.OnBuild_Scaffolding;
		case JobType.CreateStockpile: return HUD.OnStockpile;
		case JobType.CreatePersonalQuarters: return HUD.OnBedroom;
		case JobType.CreateDormitory: return HUD.OnDormitory;
		case JobType.CreateDiningRoom: return HUD.OnDiningRoom;
		case JobType.CreateHospital: return HUD.OnHospital;
		case JobType.CreateGuardArea: return HUD.OnSquadStation;
		case JobType.CreatePatrolRoute: return HUD.OnPatrolRoute;
		case JobType.CleanFloor: return HUD.OnClearTile;
		case JobType.Deconstruct: return HUD.OnDeconstruct;
		case JobType.RemoveDesignation: return HUD.OnRemoveDesignation;
		case JobType.CancelJob: return HUD.OnCancelJob;
		case JobType.BuildWell: return HUD.OnBuild_Well;
		case JobType.Hide: return HUD.OnHide;
		case JobType.SuspendJob: return HUD.OnSuspendJob;
		case JobType.ResumeJob: return HUD.OnResumeJob;
		default: return null;
		}
	}

	public static void CancelActiveTool()
	{
		TileSelectionManager selection = GnomanEmpire.Instance.Region?.TileSelectionManager;
		if (selection == null)
		{
			return;
		}
		if (selection.NextJob != JobType.Invalid)
		{
			selection.ClearOrCancel();
			if (selection.NextJob != JobType.Invalid)
			{
				selection.ClearOrCancel();
			}
		}
	}
}
#endif
