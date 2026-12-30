using System.Collections.Generic;
using Game.GUI.Controls;

namespace Game.GUI;

public class StockOverviewUI : TabbedWindowPanel
{
	public StockOverviewUI(Manager manager)
		: base(manager)
	{
	}

	public override void SetupPanel()
	{
		ItemSettings itemSettings = GnomanEmpire.Instance.GameDefs.ItemSettings;
		int num = 20;
		CreateTotalsLabel("Food", itemSettings.Food, 0);
		CreateTotalsLabel("Drink", itemSettings.Drinks, num);
		CreateTotalsLabel("Weapons", itemSettings.Weapons, num * 2);
		CreateTotalsLabel("Armor", itemSettings.Armor, num * 3);
		CreateTotalsLabel("Furniture", itemSettings.Furniture, num * 4);
		CreateTotalsLabel("Storage Containers", new HashSet<string>(itemSettings.StorageIDs.Keys), num * 5);
	}

	private void CreateTotalsLabel(string text, HashSet<string> itemIDs, int top)
	{
		StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		int num = 0;
		foreach (string itemID in itemIDs)
		{
			Dictionary<string, List<Item>> dictionary = stockManager.ItemsByItemID(itemID);
			if (dictionary == null || gameDefs.ItemSettings.IsResourcePile(itemID) || gameDefs.ItemSettings.IsTransportContainer(itemID))
			{
				continue;
			}
			foreach (KeyValuePair<string, List<Item>> item in dictionary)
			{
				num += item.Value.Count;
			}
		}
		num += GnomanEmpire.Instance.Fortress.StockManager.CountConstructedContainers();
		Label label = new Label(Manager);
		label.Init();
		label.Margins = new Margins(4, 0, 4, 0);
		label.Text = $"{text}: {num}";
		label.Left = label.Left;
		label.Top = top;
		label.Width = ClientWidth;
		Add(label);
	}
}
