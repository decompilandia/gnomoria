using System;
using System.Collections.Generic;
using Game.GUI.Controls;
using GameLibrary;

namespace Game.GUI;

public class TrackedItemsUI : TabbedWindowPanel
{
	private ListBox mGroupBox;

	private Dictionary<string, Dictionary<string, CheckBox>> mCheckBoxMap;

	public TrackedItemsUI(Manager manager)
		: base(manager)
	{
	}

	public override void SetupPanel()
	{
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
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
		mCheckBoxMap = new Dictionary<string, Dictionary<string, CheckBox>>();
		CheckBoxTree checkBoxTree = BuildCheckboxes();
		checkBoxTree.Width = filterPanel.Width;
		filterPanel.Add(checkBoxTree);
		checkBoxTree.Resize += delegate
		{
			filterPanel.Refresh();
		};
		mGroupBox = new ListBox(Manager);
		mGroupBox.Init();
		mGroupBox.Left = filterPanel.Left + filterPanel.Width + filterPanel.Margins.Right + mGroupBox.Margins.Left;
		mGroupBox.Top = mGroupBox.Margins.Top;
		mGroupBox.Width = 225;
		mGroupBox.Height = Height - mGroupBox.Top - mGroupBox.Margins.Bottom;
		mGroupBox.HideSelection = false;
		mGroupBox.Anchor = Anchors.All;
		TextBox nameBox = new TextBox(Manager);
		nameBox.Init();
		nameBox.Left = mGroupBox.Left + mGroupBox.Width + mGroupBox.Margins.Right + mGroupBox.Margins.Left;
		nameBox.Top = nameBox.Margins.Top;
		nameBox.Width = 158;
		nameBox.Anchor = Anchors.Top | Anchors.Right;
		nameBox.TextChanged += delegate
		{
			if (mGroupBox.ItemIndex != -1 && mGroupBox.ItemIndex < GnomanEmpire.Instance.Fortress.StockManager.TrackedItemGroups.Count)
			{
				TrackedItemGroup trackedItemGroup3 = GnomanEmpire.Instance.Fortress.StockManager.TrackedItemGroups[mGroupBox.ItemIndex];
				trackedItemGroup3.Name.Value = nameBox.Text;
				mGroupBox.Items[mGroupBox.ItemIndex] = nameBox.Text;
			}
		};
		Add(nameBox);
		Button button = new Button(Manager);
		button.Init();
		button.Left = nameBox.Left;
		button.Top = nameBox.Top + nameBox.Height + nameBox.Margins.Bottom + button.Margins.Top;
		button.Text = "New";
		button.Width = 75;
		button.Anchor = Anchors.Top | Anchors.Right;
		button.Click += delegate
		{
			if (GnomanEmpire.Instance.Fortress.StockManager.TrackedItemGroups.Count < 20)
			{
				TrackedItemGroup trackedItemGroup2 = new TrackedItemGroup();
				GnomanEmpire.Instance.Fortress.StockManager.TrackedItemGroups.Add(trackedItemGroup2);
				mGroupBox.Items.Add("New Group");
				mGroupBox.ItemIndex = mGroupBox.Items.Count - 1;
				GnomanEmpire.Instance.GuiManager.HUD.HUD.AddStockTrackLabel(trackedItemGroup2);
			}
		};
		Add(button);
		Button button2 = new Button(Manager);
		button2.Init();
		button2.Left = button.Left + button.Width + button.Margins.Right + button2.Margins.Left;
		button2.Top = button.Top;
		button2.Text = "Remove";
		button2.Width = 75;
		button2.Anchor = Anchors.Top | Anchors.Right;
		button2.Click += delegate
		{
			if (mGroupBox.ItemIndex != -1 && mGroupBox.ItemIndex < GnomanEmpire.Instance.Fortress.StockManager.TrackedItemGroups.Count)
			{
				GnomanEmpire.Instance.GuiManager.HUD.HUD.RemoveStockTrackLabel(mGroupBox.ItemIndex);
				GnomanEmpire.Instance.Fortress.StockManager.TrackedItemGroups.RemoveAt(mGroupBox.ItemIndex);
				mGroupBox.Items.RemoveAt(mGroupBox.ItemIndex);
				mGroupBox.ItemIndex = Math.Min(mGroupBox.ItemIndex, mGroupBox.Items.Count - 1);
			}
		};
		Add(button2);
		Button button3 = new Button(Manager);
		button3.Init();
		button3.Left = nameBox.Left;
		button3.Top = button.Top + button.Height + button.Margins.Bottom + button3.Margins.Top;
		button3.Text = "Move Up";
		button3.Width = button2.Left + button2.Width - button.Left;
		button3.Anchor = Anchors.Top | Anchors.Right;
		button3.Click += delegate
		{
			if (mGroupBox.ItemIndex > 0 && mGroupBox.ItemIndex < GnomanEmpire.Instance.Fortress.StockManager.TrackedItemGroups.Count)
			{
				StockManager stockManager2 = GnomanEmpire.Instance.Fortress.StockManager;
				TrackedItemGroup item3 = stockManager2.TrackedItemGroups[mGroupBox.ItemIndex];
				stockManager2.TrackedItemGroups.RemoveAt(mGroupBox.ItemIndex);
				stockManager2.TrackedItemGroups.Insert(mGroupBox.ItemIndex - 1, item3);
				GnomanEmpire.Instance.GuiManager.HUD.HUD.MoveStockTrackLabelUp(mGroupBox.ItemIndex);
				object item4 = mGroupBox.Items[mGroupBox.ItemIndex];
				mGroupBox.Items.RemoveAt(mGroupBox.ItemIndex);
				mGroupBox.Items.Insert(mGroupBox.ItemIndex - 1, item4);
				mGroupBox.ItemIndex -= 1;
			}
		};
		Add(button3);
		Button button4 = new Button(Manager);
		button4.Init();
		button4.Left = nameBox.Left;
		button4.Top = button3.Top + button3.Height + button3.Margins.Bottom + button4.Margins.Top;
		button4.Text = "Move Down";
		button4.Width = button3.Width;
		button4.Anchor = Anchors.Top | Anchors.Right;
		button4.Click += delegate
		{
			if (mGroupBox.ItemIndex != -1 && mGroupBox.ItemIndex < GnomanEmpire.Instance.Fortress.StockManager.TrackedItemGroups.Count - 1)
			{
				StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
				TrackedItemGroup item = stockManager.TrackedItemGroups[mGroupBox.ItemIndex];
				stockManager.TrackedItemGroups.RemoveAt(mGroupBox.ItemIndex);
				stockManager.TrackedItemGroups.Insert(mGroupBox.ItemIndex + 1, item);
				GnomanEmpire.Instance.GuiManager.HUD.HUD.MoveStockTrackLabelDown(mGroupBox.ItemIndex);
				object item2 = mGroupBox.Items[mGroupBox.ItemIndex];
				mGroupBox.Items.RemoveAt(mGroupBox.ItemIndex);
				mGroupBox.Items.Insert(mGroupBox.ItemIndex + 1, item2);
				mGroupBox.ItemIndex += 1;
			}
		};
		Add(button4);
		mGroupBox.ItemIndexChanged += delegate
		{
			if (mGroupBox.ItemIndex == -1 || mGroupBox.ItemIndex >= GnomanEmpire.Instance.Fortress.StockManager.TrackedItemGroups.Count)
			{
				return;
			}
			TrackedItemGroup trackedItemGroup = GnomanEmpire.Instance.Fortress.StockManager.TrackedItemGroups[mGroupBox.ItemIndex];
			nameBox.Text = trackedItemGroup.Name.Value;
			string key = "MATERIALID_NONE";
			foreach (KeyValuePair<string, Dictionary<string, CheckBox>> item5 in mCheckBoxMap)
			{
				if (item5.Value.Count == 1 && item5.Value.ContainsKey(key))
				{
					item5.Value[key].Checked = trackedItemGroup.IsItemAllowed(item5.Key);
				}
				else
				{
					foreach (KeyValuePair<string, CheckBox> item6 in item5.Value)
					{
						item6.Value.Checked = trackedItemGroup.IsMaterialAllowed(item5.Key, item6.Key);
					}
				}
			}
		};
		Add(mGroupBox);
		foreach (TrackedItemGroup trackedItemGroup4 in GnomanEmpire.Instance.Fortress.StockManager.TrackedItemGroups)
		{
			mGroupBox.Items.Add(trackedItemGroup4.Name.Value);
		}
		mGroupBox.ItemIndex = 0;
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

	private Control CreateCheckBox(string itemID)
	{
		StockManager stockMan = GnomanEmpire.Instance.Fortress.StockManager;
		Dictionary<string, List<Item>> dictionary = stockMan.ItemsByItemID(itemID);
		Dictionary<string, CheckBox> dictionary2 = new Dictionary<string, CheckBox>();
		if (dictionary == null || GnomanEmpire.Instance.GameDefs.ItemSettings.IsCorpseOrLimb(itemID))
		{
			CheckBox checkBox2 = new CheckBox(Manager);
			checkBox2.Init();
			checkBox2.Margins = new Margins(3);
			checkBox2.Width = Width - ClientMargins.Horizontal;
			checkBox2.Height = 20;
			checkBox2.Text = Item.GroupName(itemID);
			dictionary2.Add("MATERIALID_NONE", checkBox2);
			if (!mCheckBoxMap.ContainsKey(itemID))
			{
				mCheckBoxMap.Add(itemID, dictionary2);
			}
			checkBox2.CheckedChanged += delegate
			{
				if (mGroupBox.ItemIndex != -1)
				{
					TrackedItemGroup trackedItemGroup4 = stockMan.TrackedItemGroups[mGroupBox.ItemIndex];
					if (checkBox2.Checked)
					{
						trackedItemGroup4.AddAllowedItem(itemID);
					}
					else
					{
						trackedItemGroup4.RemoveAllowedItem(itemID);
					}
				}
			};
			return checkBox2;
		}
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		CheckBoxTree checkTree = new CheckBoxTree(Manager);
		checkTree.Width = Width - ClientMargins.Horizontal;
		checkTree.Text = Item.GroupName(itemID);
		foreach (KeyValuePair<string, List<Item>> item in dictionary)
		{
			CheckBox checkBox = new CheckBox(Manager);
			checkBox.Init();
			checkBox.Margins = new Margins(3);
			checkBox.Width = Width - ClientMargins.Horizontal;
			MaterialProperty materialProperty = gameDefs.MaterialDef(item.Key);
			if (materialProperty.GroupName != null)
			{
				checkBox.Text = materialProperty.GroupName;
			}
			else
			{
				checkBox.Text = materialProperty.Name;
			}
			dictionary2.Add(item.Key, checkBox);
			checkBox.Tag = item.Key;
			checkBox.Click += delegate
			{
				if (mGroupBox.ItemIndex != -1)
				{
					TrackedItemGroup trackedItemGroup3 = stockMan.TrackedItemGroups[mGroupBox.ItemIndex];
					if (checkBox.Checked)
					{
						trackedItemGroup3.AddAllowedMaterial(itemID, (string)checkBox.Tag);
					}
					else
					{
						trackedItemGroup3.RemoveAllowedMaterial(itemID, (string)checkBox.Tag);
					}
				}
			};
			checkTree.AddChild(checkBox);
		}
		if (!mCheckBoxMap.ContainsKey(itemID))
		{
			mCheckBoxMap.Add(itemID, dictionary2);
		}
		checkTree.MainControl.Click += delegate
		{
			if (mGroupBox.ItemIndex != -1)
			{
				TrackedItemGroup trackedItemGroup2 = stockMan.TrackedItemGroups[mGroupBox.ItemIndex];
				if (checkTree.Checked)
				{
					trackedItemGroup2.RemoveAllowedItem(itemID);
					trackedItemGroup2.AddAllowedItem(itemID);
				}
				else
				{
					trackedItemGroup2.RemoveAllowedItem(itemID);
				}
			}
		};
		checkTree.MainControl.CheckedChanged += delegate
		{
			if (mGroupBox.ItemIndex != -1)
			{
				TrackedItemGroup trackedItemGroup = stockMan.TrackedItemGroups[mGroupBox.ItemIndex];
				if (checkTree.Checked)
				{
					trackedItemGroup.AddAllowedItem(itemID);
				}
				else
				{
					trackedItemGroup.RemoveAllowedItem(itemID);
				}
			}
		};
		checkTree.EvaluateState();
		return checkTree;
	}
}
