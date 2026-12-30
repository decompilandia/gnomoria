using System.Collections.Generic;
using Game.GUI.Controls;
using GameLibrary;

namespace Game.GUI;

public class StockStockpilesUI : TabbedWindowPanel
{
	private LoweredPanel mStockpilePanel;

	private List<Button> mStockpileList;

	private ItemGroup mAllowedItems;

	public StockStockpilesUI(Manager manager)
		: base(manager)
	{
	}

	public override void SetupPanel()
	{
		mAllowedItems = new ItemGroup();
		LoweredPanel filterPanel = new LoweredPanel(Manager);
		filterPanel.Init();
		filterPanel.Left = filterPanel.Margins.Left;
		filterPanel.Top = filterPanel.Margins.Top;
		filterPanel.Width = 225;
		filterPanel.Height = Height - filterPanel.Top - filterPanel.Margins.Bottom;
		filterPanel.AutoScroll = true;
		filterPanel.Passive = true;
		filterPanel.CanFocus = false;
		filterPanel.Anchor = Anchors.Vertical | Anchors.Left;
		Add(filterPanel);
		CheckBoxTree checkBoxTree = BuildCheckboxes();
		checkBoxTree.Width = filterPanel.Width;
		filterPanel.Add(checkBoxTree);
		checkBoxTree.Resize += delegate
		{
			filterPanel.Refresh();
		};
		mStockpilePanel = new LoweredPanel(Manager);
		mStockpilePanel.Init();
		mStockpilePanel.Anchor = Anchors.All;
		mStockpilePanel.Top = filterPanel.Top;
		mStockpilePanel.Left = filterPanel.Left + filterPanel.Width + filterPanel.Margins.Right + mStockpilePanel.Margins.Left;
		mStockpilePanel.Width = ClientWidth - mStockpilePanel.Left - mStockpilePanel.Margins.Right;
		mStockpilePanel.Height = Height - mStockpilePanel.Top - mStockpilePanel.Margins.Bottom;
		mStockpilePanel.AutoScroll = true;
		mStockpilePanel.HorizontalScrollBarEnabled = false;
		mStockpilePanel.VerticalScrollBarShow = true;
		mStockpilePanel.ScrollTo(0, 0);
		Add(mStockpilePanel);
		mStockpileList = new List<Button>();
		RebuildStocklist();
	}

	private void RebuildStocklist()
	{
		foreach (Button mStockpile in mStockpileList)
		{
			mStockpile.Dispose();
			mStockpilePanel.Remove(mStockpile);
		}
		mStockpileList.Clear();
		Dictionary<uint, Stockpile> stockpiles = GnomanEmpire.Instance.Fortress.StockManager.Stockpiles;
		int num = 0;
		foreach (KeyValuePair<uint, Stockpile> item in stockpiles)
		{
			Stockpile value = item.Value;
			if (value.AllowedItems.AreAllAllowed(mAllowedItems))
			{
				Button stockpileButton = new Button(Manager);
				stockpileButton.Init();
				stockpileButton.Margins = new Margins(4, 1, 4, 1);
				stockpileButton.Text = value.Name;
				stockpileButton.Width = mStockpilePanel.ClientWidth - stockpileButton.Margins.Horizontal;
				stockpileButton.Height = 20;
				stockpileButton.Left = stockpileButton.Margins.Left;
				stockpileButton.Anchor = Anchors.Horizontal | Anchors.Top;
				stockpileButton.Tag = value;
				stockpileButton.Click += delegate
				{
					(stockpileButton.Tag as Stockpile).ShowUI();
				};
				num += stockpileButton.Margins.Top;
				stockpileButton.Top = num;
				num += stockpileButton.Height + stockpileButton.Margins.Bottom;
				mStockpilePanel.Add(stockpileButton);
				mStockpileList.Add(stockpileButton);
			}
		}
	}

	private CheckBoxTree BuildCheckboxes()
	{
		StockMenuSettings stockMenuSettings = GnomanEmpire.Instance.GameDefs.StockMenuSettings;
		CheckBoxTree checkBoxTree = new CheckBoxTree(Manager);
		checkBoxTree.Left = checkBoxTree.Margins.Left;
		checkBoxTree.Top = checkBoxTree.Margins.Top;
		checkBoxTree.Expanded = true;
		checkBoxTree.Anchor = Anchors.Horizontal | Anchors.Top;
		RecursiveBuild(checkBoxTree, stockMenuSettings.MenuItems);
		return checkBoxTree;
	}

	private void RecursiveBuild(CheckBoxTree checkTree, List<StockMenuSettings.MenuItem> menuItems)
	{
		foreach (StockMenuSettings.MenuItem menuItem in menuItems)
		{
			if (menuItem.Children.Count > 0)
			{
				CheckBoxTree checkBoxTree = CreateCheckBoxGroupRecursive(menuItem);
				checkTree.AddChild(checkBoxTree);
				checkBoxTree.EvaluateState();
			}
			else
			{
				checkTree.AddChild(CreateCheckBox(menuItem.ItemID));
			}
		}
	}

	private CheckBoxTree CreateCheckBoxGroupRecursive(StockMenuSettings.MenuItem menuItem)
	{
		if (menuItem.Children.Count == 0)
		{
			return null;
		}
		CheckBoxTree checkBoxTree = new CheckBoxTree(Manager);
		checkBoxTree.Width = Width - ClientMargins.Horizontal;
		checkBoxTree.Text = menuItem.Text;
		RecursiveBuild(checkBoxTree, menuItem.Children);
		return checkBoxTree;
	}

	private CheckBox CreateCheckBox(string itemID)
	{
		CheckBox checkBox = new CheckBox(Manager);
		checkBox.Init();
		checkBox.Margins = new Margins(3);
		checkBox.Width = Width - ClientMargins.Horizontal;
		checkBox.Height = 20;
		checkBox.Text = Item.GroupName(itemID);
		checkBox.Checked = mAllowedItems.IsItemAllowed(itemID);
		checkBox.CheckedChanged += delegate
		{
			if (checkBox.Checked)
			{
				mAllowedItems.AddItem(itemID);
				RebuildStocklist();
			}
			else
			{
				mAllowedItems.RemoveItem(itemID);
				RebuildStocklist();
			}
		};
		return checkBox;
	}

	public override void OnActivate()
	{
		base.OnActivate();
		RebuildStocklist();
	}
}
