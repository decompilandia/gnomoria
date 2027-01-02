#if ANDROID
using System;
using System.Collections.Generic;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game.GUI.Mobile;

/// <summary>Touch settings for zones created with the shared area tool.</summary>
public sealed class DesignationPage : MobilePage
{
	private readonly Designation mZone;
	private readonly List<string> mStockItems = new List<string>();
	public override string Key => "zone-settings";

	public DesignationPage(MobileUI ui, Designation zone) : base(ui, string.IsNullOrEmpty(zone.Name) ? zone.GetType().Name : zone.Name)
	{
		mZone = zone;
		if (zone is Stockpile) CollectStockItems(GnomanEmpire.Instance.GameDefs.StockMenuSettings.MenuItems);
	}

	private void CollectStockItems(List<StockMenuSettings.MenuItem> items)
	{
		foreach (StockMenuSettings.MenuItem item in items)
			if (item.Children.Count > 0) CollectStockItems(item.Children);
			else if (!mStockItems.Contains(item.ItemID)) mStockItems.Add(item.ItemID);
	}

	private void Priority(int value, Action<int> set)
	{
		StepperRow("Priority", value.ToString(), () => set(Math.Max(1, value - 1)), () => set(Math.Min(100, value + 1)));
	}

	private void PlantPicker(string label, string itemID, string current, Action<string> set, bool? underground = null)
	{
		GameDefs defs = GnomanEmpire.Instance.GameDefs;
		string name = current == "MATERIALID_NONE" ? "Choose" : defs.MaterialDef(current)?.Name ?? current;
		PickerRow(label, name, delegate
		{
			List<string> ids = new List<string> { "MATERIALID_NONE" };
			List<string> names = new List<string> { "None" };
			Dictionary<string, List<Item>> stock = GnomanEmpire.Instance.Fortress.StockManager.ItemsByItemID(itemID);
			if (stock != null)
				foreach (KeyValuePair<string, List<Item>> pair in stock)
				{
					PlantDef plant = defs.PlantDefFromMaterial(pair.Key);
					if (underground.HasValue && (plant == null || plant.Underground != underground.Value)) continue;
					ids.Add(pair.Key);
					names.Add((defs.MaterialDef(pair.Key)?.Name ?? pair.Key) + " (" + pair.Value.Count + ")");
				}
			UI.OpenPicker(label, names.ToArray(), ids.IndexOf(current), index => set(ids[index]));
		});
	}

	protected override void DrawContent(Rectangle body)
	{
		GameDefs defs = GnomanEmpire.Instance.GameDefs;
		Section(mZone.GetType().Name);
		int cells = 0;
		foreach (Rectangle area in mZone.Areas) cells += (area.Width + 1) * (area.Height + 1);
		InfoRow("Area", cells + " tiles");
		if (mZone is Farm farm)
		{
			InfoRow("Type", farm.Underground ? "Underground farm" : "Surface farm");
			PlantPicker("Crop", defs.DesignationSettings.FarmSeedItemID, farm.SeedMaterialID, value => farm.SeedMaterialID = value, farm.Underground);
			Priority(farm.Priority, value => farm.Priority = value);
			ToggleRow("Suspended", farm.Suspended, value => farm.Suspended = value);
		}
		else if (mZone is Grove grove)
		{
			PlantPicker("Tree", defs.DesignationSettings.GroveClippingItemID, grove.ClippingMaterialID, value => grove.ClippingMaterialID = value);
			Priority(grove.Priority, value => grove.Priority = value);
			ToggleRow("Plant saplings", grove.Plant, value => grove.Plant = value);
			ToggleRow("Take clippings", grove.Clip, value => grove.Clip = value);
			ToggleRow("Pick fruit", grove.Harvest, value => grove.Harvest = value);
			ToggleRow("Fell trees", grove.Fell, value => grove.Fell = value);
			ToggleRow("Suspended", grove.Suspended, value => grove.Suspended = value);
		}
		else if (mZone is Pasture pasture)
		{
			PickerRow("Animal", defs.RaceDef(pasture.AnimalID)?.Name ?? "Choose", delegate
			{
				List<string> ids = new List<string>();
				List<string> names = new List<string>();
				foreach (KeyValuePair<string, RaceDef> pair in defs.RaceDefs)
					if (pair.Value.Livestock) { ids.Add(pair.Key); names.Add(pair.Value.Name); }
				UI.OpenPicker("Animal", names.ToArray(), ids.IndexOf(pasture.AnimalID), index => pasture.AnimalID = ids[index]);
			});
			Priority(pasture.Priority, value => pasture.Priority = value);
			StepperRow("Max males", pasture.MaxMales.ToString(), () => pasture.MaxMales = Math.Max(0, pasture.MaxMales - 1), () => pasture.MaxMales++);
			StepperRow("Max females", pasture.MaxFemales.ToString(), () => pasture.MaxFemales = Math.Max(0, pasture.MaxFemales - 1), () => pasture.MaxFemales++);
			if (pasture.AnimalID != "RACEID_NONE")
				PlantPicker("Feed", pasture.FoodItemID, pasture.FoodMaterial, pasture.SetFoodMaterial);
			ToggleRow("Suspended", pasture.Suspended, value => pasture.Suspended = value);
		}
		else if (mZone is Stockpile pile)
		{
			Priority(pile.Priority, value => pile.Priority = value);
			ToggleRow("Suspended", pile.Suspended, value => pile.Suspended = value);
			Section("Allowed items");
			foreach (string itemID in mStockItems)
			{
				string captured = itemID;
				ToggleRow(Item.GroupName(itemID), pile.AllowedItems.IsItemAllowed(itemID), delegate(bool allowed)
				{
					if (allowed) { pile.AddAllowedItem(captured); pile.AddAllowedItems(); }
					else { pile.RemoveAllowedItem(captured); pile.RemoveDisallowedItems(); }
				});
			}
		}
		else
		{
			if (mZone is MilitaryStation station)
			{
				for (int shift = 0; shift < 3; shift++)
				{
					int capturedShift = shift;
					PickerRow("Shift " + (shift + 1), station.GetAssignedSquad(shift)?.Name ?? "None", delegate
					{
						List<Squad> squads = new List<Squad>(GnomanEmpire.Instance.Fortress.Military.Squads);
						List<string> names = new List<string> { "None" };
						foreach (Squad squad in squads) names.Add(squad.Name);
						UI.OpenPicker("Assign squad", names.ToArray(), squads.IndexOf(station.GetAssignedSquad(capturedShift)) + 1,
							index => station.AssignSquad(index == 0 ? null : squads[index - 1], capturedShift));
					});
				}
				if (station is PatrolRoute route) ToggleRow("Loop route", route.Loop, value => route.Loop = value);
			}
			if (mZone is PersonalQuarters quarters)
			{
				PickerRow("Owner", quarters.Owner?.Name() ?? "Unclaimed", delegate
				{
					List<Character> characters = new List<Character>();
					List<string> names = new List<string> { "Unclaimed" };
					Faction faction = GnomanEmpire.Instance.World.AIDirector?.PlayerFaction;
					if (faction != null)
						foreach (Character character in faction.Members.Values)
							if (!character.IsOffMap) { characters.Add(character); names.Add(character.Name()); }
					UI.OpenPicker("Owner", names.ToArray(), characters.IndexOf(quarters.Owner) + 1, index => quarters.SetOwner(index == 0 ? null : characters[index - 1]));
				});
			}
			ToggleRow("Allow constructions", mZone.AllowConstructions, value => mZone.AllowConstructions = value);
		}
		ButtonRow("Done", UI.PopPage, accent: true);
	}
}
#endif
