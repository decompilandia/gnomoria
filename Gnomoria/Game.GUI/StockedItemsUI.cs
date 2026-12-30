using System.Collections.Generic;
using Game.GUI.Controls;
using GameLibrary;

namespace Game.GUI;

public class StockedItemsUI : TabbedWindowPanel
{
	private ListBox mItemBox;

	private List<string> mItemIDsByIndex;

	private ItemGroup mAllowedItems;

	public StockedItemsUI(Manager manager)
		: base(manager)
	{
	}

	public override void SetupPanel()
	{
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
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
		mItemBox = new ListBox(Manager);
		mItemBox.Init();
		mItemBox.HideSelection = false;
		mItemBox.Top = mItemBox.Margins.Top;
		mItemBox.Left = filterPanel.Left + filterPanel.Width + filterPanel.Margins.Right + mItemBox.Margins.Left;
		mItemBox.Width = ClientWidth - mItemBox.Left - mItemBox.Margins.Right;
		mItemBox.Height = (ClientHeight - mItemBox.Margins.Vertical - mItemBox.Margins.Top - mItemBox.Top) / 2;
		mItemBox.Anchor = Anchors.Horizontal | Anchors.Top;
		RebuildItemlist();
		Add(mItemBox);
		ListBox materialBox = new ListBox(Manager);
		materialBox.Init();
		materialBox.Top = mItemBox.Top + mItemBox.Height + mItemBox.Margins.Bottom + materialBox.Margins.Top;
		materialBox.Left = mItemBox.Left;
		materialBox.Width = mItemBox.Width;
		materialBox.Height = mItemBox.Height;
		materialBox.Anchor = Anchors.Horizontal | Anchors.Top;
		Add(materialBox);
		Map map = GnomanEmpire.Instance.Map;
		StockManager stockMan = GnomanEmpire.Instance.Fortress.StockManager;
		mItemBox.ItemIndexChanged += delegate
		{
			materialBox.Items.Clear();
			if (mItemBox.ItemIndex != -1)
			{
				string itemID = mItemIDsByIndex[mItemBox.ItemIndex];
				Dictionary<string, List<Item>> dictionary = stockMan.ItemsByItemID(itemID);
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
					int num2 = 0;
					foreach (KeyValuePair<string, List<Item>> item2 in dictionary)
					{
						num2 += item2.Value.Count;
					}
					materialBox.Items.Add($"{num2}x {Item.GroupName(itemID)}");
				}
			}
		};
		base.Resize += delegate
		{
			int num = (int)((float)Height / 2f);
			mItemBox.Height = num - mItemBox.Margins.Vertical;
			materialBox.Top = mItemBox.Top + mItemBox.Height + mItemBox.Margins.Bottom + materialBox.Margins.Top;
			materialBox.Height = Height - materialBox.Top - materialBox.Margins.Bottom;
		};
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
				RebuildItemlist();
			}
			else
			{
				mAllowedItems.RemoveItem(itemID);
				RebuildItemlist();
			}
		};
		return checkBox;
	}

	private void RebuildItemlist()
	{
		StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
		mItemIDsByIndex = new List<string>();
		mItemBox.Items.Clear();
		Dictionary<string, ItemDef> itemDefs = GnomanEmpire.Instance.GameDefs.ItemDefs;
		foreach (string key in itemDefs.Keys)
		{
			if (!mAllowedItems.IsItemAllowed(key))
			{
				continue;
			}
			Dictionary<string, List<Item>> dictionary = stockManager.ItemsByItemID(key);
			if (dictionary == null)
			{
				continue;
			}
			int num = 0;
			foreach (KeyValuePair<string, List<Item>> item in dictionary)
			{
				num += item.Value.Count;
			}
			mItemIDsByIndex.Add(key);
			mItemBox.Items.Add($"{num}x {Item.GroupName(key)}");
		}
		mItemBox.ItemIndex = 0;
	}
}
