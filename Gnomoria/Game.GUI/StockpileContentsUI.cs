using System.Collections.Generic;
using Game.GUI.Controls;
using GameLibrary;

namespace Game.GUI;

public class StockpileContentsUI : TabbedWindowPanel
{
	private Stockpile mStockpile;

	private List<string> mItemIDsByIndex;

	private ListBox mItemBox;

	public StockpileContentsUI(Manager manager, Stockpile stockpile)
		: base(manager)
	{
		mStockpile = stockpile;
	}

	public override void SetupPanel()
	{
		AutoScroll = false;
		mItemBox = new ListBox(Manager);
		mItemBox.Init();
		mItemBox.HideSelection = false;
		mItemBox.Top = mItemBox.Margins.Top;
		mItemBox.Left = mItemBox.Margins.Left;
		mItemBox.Width = (int)((float)ClientWidth * 0.5f) - mItemBox.Left - mItemBox.Margins.Right;
		mItemBox.Height = ClientHeight - mItemBox.Top - mItemBox.Margins.Bottom;
		Add(mItemBox);
		ListBox materialBox = new ListBox(Manager);
		materialBox.Init();
		materialBox.Top = materialBox.Margins.Top;
		materialBox.Left = mItemBox.Left + mItemBox.Width + mItemBox.Margins.Right + materialBox.Margins.Left;
		materialBox.Width = ClientWidth - materialBox.Left - materialBox.Margins.Right;
		materialBox.Height = ClientHeight - materialBox.Top - materialBox.Margins.Bottom;
		Add(materialBox);
		RebuildStockedItems();
		mItemBox.ItemIndexChanged += delegate
		{
			materialBox.Items.Clear();
			if (mItemBox.ItemIndex != -1)
			{
				string itemID = mItemIDsByIndex[mItemBox.ItemIndex];
				Dictionary<string, List<Item>> dictionary = mStockpile.ItemsByItemID(itemID);
				if (dictionary != null)
				{
					if (!GnomanEmpire.Instance.GameDefs.ItemSettings.IsCorpseOrLimb(itemID))
					{
						foreach (KeyValuePair<string, List<Item>> item in dictionary)
						{
							if (item.Value.Count != 0)
							{
								materialBox.Items.Add($"{item.Value.Count}x {Item.Name(itemID, item.Key)}");
							}
						}
						return;
					}
					int num3 = 0;
					foreach (KeyValuePair<string, List<Item>> item2 in dictionary)
					{
						num3 += item2.Value.Count;
					}
					materialBox.Items.Add($"{num3}x {Item.GroupName(itemID)}");
				}
			}
		};
		base.Resize += delegate
		{
			int num = ClientWidth / 2 - mItemBox.Margins.Horizontal;
			mItemBox.Width = num;
			materialBox.Left = mItemBox.Left + num + mItemBox.Margins.Right + materialBox.Margins.Left;
			materialBox.Width = num;
			int num2 = ClientHeight - mItemBox.Margins.Vertical;
			mItemBox.Height = num2;
			materialBox.Height = num2;
		};
		mItemBox.ItemIndex = 0;
	}

	private void RebuildStockedItems()
	{
		mItemBox.Items.Clear();
		mItemIDsByIndex = new List<string>();
		ItemSettings itemSettings = GnomanEmpire.Instance.GameDefs.ItemSettings;
		Dictionary<string, ItemDef> itemDefs = GnomanEmpire.Instance.GameDefs.ItemDefs;
		foreach (string key in itemDefs.Keys)
		{
			if (itemSettings.IsStorage(key) && !itemSettings.IsTransportContainer(key) && !itemSettings.IsAmmoContainer(key) && !itemSettings.IsCorpseOrLimb(key))
			{
				continue;
			}
			Dictionary<string, List<Item>> dictionary = mStockpile.ItemsByItemID(key);
			if (dictionary == null)
			{
				continue;
			}
			int num = 0;
			foreach (KeyValuePair<string, List<Item>> item in dictionary)
			{
				num += item.Value.Count;
			}
			if (num != 0)
			{
				mItemIDsByIndex.Add(key);
				mItemBox.Items.Add($"{num}x {Item.GroupName(key)}");
			}
		}
	}

	public override void OnActivate()
	{
		base.OnActivate();
		RebuildStockedItems();
	}
}
