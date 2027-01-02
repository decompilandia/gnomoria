#if ANDROID
using System;
using System.Collections.Generic;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game.GUI.Mobile;

/// <summary>The construction and material step, before any map order is created.</summary>
public sealed class ConstructionPickerPage : MobilePage
{
	private readonly List<string> mIDs;
	private string mSelected;
	private readonly List<string> mMaterials = new List<string>();

	public override string Key => "construction-picker";

	public ConstructionPickerPage(MobileUI ui, List<string> ids) : base(ui, "Choose construction")
	{
		mIDs = new List<string>(ids);
		if (mIDs.Count == 1) Select(mIDs[0]);
	}

	public override bool OnBack()
	{
		GnomanEmpire.Instance.Region.TileSelectionManager.CancelTouchTool();
		return true;
	}

	private void Select(string id)
	{
		mSelected = id;
		mMaterials.Clear();
		ConstructionDef def = GnomanEmpire.Instance.GameDefs.ConstructionDef(id);
		foreach (ItemComponent component in def.Components)
		{
			List<string> options = MaterialOptions(component);
			mMaterials.Add(options.Count > 0 ? options[0] : null);
		}
		Title = Construction.GroupName(id);
	}

	private static List<string> MaterialOptions(ItemComponent component)
	{
		List<string> options = new List<string>();
		if (component.AllowedMaterials.Count > 0)
		{
			foreach (string material in component.AllowedMaterials)
				if (!component.RestrictedMaterials.Contains(material)) options.Add(material);
		}
		else
		{
			if (component.RestrictedMaterials.Count == 0) options.Add("MATERIALID_NONE");
			Dictionary<string, List<Item>> stock = GnomanEmpire.Instance.Fortress.StockManager.ItemsByItemID(component.ItemID);
			if (stock != null)
				foreach (string material in stock.Keys)
					if (!component.RestrictedMaterials.Contains(material)) options.Add(material);
		}
		return options;
	}

	private static string MaterialName(ItemComponent component, string material)
	{
		if (material == null) return "No allowed materials";
		return material == "MATERIALID_NONE" ? "Any " + Item.GroupName(component.ItemID) : Item.Name(component.ItemID, material);
	}

	public void PositionOnMap()
	{
		if (mSelected == null || mMaterials.Contains(null)) return;
		GnomanEmpire.Instance.Region.TileSelectionManager.ComponentsSelected(mSelected, new List<string>(mMaterials));
		UI.PopPage();
		UI.Toast("Drag to position, then Confirm");
	}

	protected override void DrawContent(Rectangle body)
	{
		GameDefs defs = GnomanEmpire.Instance.GameDefs;
		if (mSelected == null)
		{
			Section("Construction");
			foreach (string id in mIDs)
			{
				string captured = id;
				ConstructionDef def = defs.ConstructionDef(id);
				Rectangle row = NextRow(RowH);
				C.ListRow(row, Construction.GroupName(id), def.ToolTip, null, MobileGlyphs.Workshop, () => Select(captured), chevron: true);
			}
			return;
		}
		ConstructionDef selected = defs.ConstructionDef(mSelected);
		if (mIDs.Count > 1) ButtonRow("Change construction", () => { mSelected = null; Title = "Choose construction"; });
		if (!string.IsNullOrEmpty(selected.ToolTip)) ParagraphRow(selected.ToolTip);
		Section("Materials per tile / construction");
		for (int i = 0; i < selected.Components.Length; i++)
		{
			int index = i;
			ItemComponent component = selected.Components[i];
			string material = mMaterials[i];
			Dictionary<string, List<Item>> stock = GnomanEmpire.Instance.Fortress.StockManager.ItemsByItemID(component.ItemID);
			int available = 0;
			if (stock != null)
				foreach (KeyValuePair<string, List<Item>> pair in stock)
					if ((material == "MATERIALID_NONE" || material == pair.Key) && !component.RestrictedMaterials.Contains(pair.Key)) available += pair.Value.Count;
			PickerRow(component.Quantity + " x " + Item.GroupName(component.ItemID), MaterialName(component, material), delegate
			{
				List<string> options = MaterialOptions(component);
				string[] names = options.ConvertAll(m => MaterialName(component, m)).ToArray();
				UI.OpenPicker("Material", names, options.IndexOf(mMaterials[index]), choice => mMaterials[index] = options[choice]);
			});
			InfoRow("In stock", available.ToString());
		}
		ParagraphRow("Choose materials, then position on the map. Missing materials can be produced later. Confirm on the map to create the order.");
		if (!mMaterials.Contains(null)) ButtonRow("Position on map", PositionOnMap, accent: true);
		else ParagraphRow("No permitted material is available for this construction.", MobileColors.Accent);
		ButtonRow("Cancel", delegate { OnBack(); UI.PopPage(); });
	}
}
#endif
