using System.Collections.Generic;
using Game.GUI.Controls;
using GameLibrary;

namespace Game.GUI;

public class StockpileOverviewUI : TabbedWindowPanel
{
	private Stockpile mStockpile;

	private StockpileUI mWindow;

	public StockpileOverviewUI(Manager manager, Stockpile stockpile, StockpileUI window)
		: base(manager)
	{
		mStockpile = stockpile;
		mWindow = window;
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		if (disposing)
		{
			mWindow = null;
		}
	}

	public override void SetupPanel()
	{
		Manager manager = GnomanEmpire.Instance.GuiManager.Manager;
		TextBox nameTextBox = new TextBox(manager);
		nameTextBox.Init();
		nameTextBox.Text = mStockpile.Name;
		nameTextBox.Top = nameTextBox.Margins.Top;
		nameTextBox.Left = nameTextBox.Margins.Left;
		nameTextBox.TextChanged += delegate
		{
			mStockpile.Name = nameTextBox.Text;
			mWindow.Text = mStockpile.Name;
		};
		Add(nameTextBox);
		SpinBox priorityBox = new SpinBox(Manager, SpinBoxMode.Range);
		priorityBox.Init();
		priorityBox.Top = nameTextBox.Top + nameTextBox.Height + nameTextBox.Margins.Bottom + priorityBox.Margins.Top;
		priorityBox.Left = priorityBox.Margins.Left;
		priorityBox.Width = 75;
		priorityBox.Step = 1f;
		priorityBox.Minimum = 1f;
		priorityBox.Maximum = 100f;
		priorityBox.Rounding = 0;
		priorityBox.ReverseDirection = true;
		priorityBox.Value = mStockpile.Priority;
		priorityBox.ValueChanged += delegate
		{
			mStockpile.Priority = (int)priorityBox.Value;
		};
		Add(priorityBox);
		Label label = new Label(Manager);
		label.Init();
		label.Left = priorityBox.Left + priorityBox.Width + priorityBox.Margins.Right + label.Margins.Left;
		label.Top = priorityBox.Top;
		label.Width = 200 - label.Left;
		label.Text = "Priority";
		Add(label);
		TextBox thresholdBox = new TextBox(Manager);
		thresholdBox.Init();
		thresholdBox.Top = priorityBox.Top + priorityBox.Height + priorityBox.Margins.Bottom + thresholdBox.Margins.Top;
		thresholdBox.Left = thresholdBox.Margins.Left;
		thresholdBox.Width = 55;
		thresholdBox.Text = mStockpile.RestockThreshold.ToString();
		thresholdBox.ToolTip.Text = "This stockpile will suspend itself when full and unsuspend\nwhen there are this many or more open spaces";
		Add(thresholdBox);
		thresholdBox.TextChanged += delegate
		{
			int result = 0;
			if (int.TryParse(thresholdBox.Text, out result))
			{
				if (result < 0)
				{
					thresholdBox.Text = "0";
				}
				else
				{
					int num = mStockpile.CountPotential();
					if (result > num)
					{
						thresholdBox.Text = num.ToString();
					}
					else
					{
						mStockpile.RestockThreshold = (uint)result;
					}
				}
			}
		};
		Label label2 = new Label(Manager);
		label2.Init();
		label2.Left = thresholdBox.Left + thresholdBox.Width + thresholdBox.Margins.Right + label2.Margins.Left;
		label2.Top = thresholdBox.Top;
		label2.Width = 225 - label2.Left;
		label2.Text = "Restock threshold";
		label2.ToolTip.Text = "This stockpile will suspend itself when full and unsuspend\nwhen there are this many or more open spaces";
		Add(label2);
		CheckBox suspendBox = new CheckBox(Manager);
		suspendBox.Init();
		suspendBox.Left = suspendBox.Margins.Left;
		suspendBox.Top = thresholdBox.Top + thresholdBox.Height + thresholdBox.Margins.Bottom + suspendBox.Margins.Top;
		suspendBox.Width = 220;
		suspendBox.Text = "Suspend";
		suspendBox.Checked = mStockpile.Suspended;
		suspendBox.CheckedChanged += delegate
		{
			mStockpile.Suspended = suspendBox.Checked;
		};
		Add(suspendBox);
		Button button = new Button(Manager);
		button.Init();
		button.Margins = new Margins(4, 2, 4, 4);
		button.Left = button.Margins.Left;
		button.Top = suspendBox.Top + suspendBox.Height * 2 + suspendBox.Margins.Bottom + button.Margins.Top;
		button.Text = "Move To";
		button.Width = 125;
		button.Click += delegate
		{
			GnomanEmpire.Instance.Camera.MoveTo(mStockpile.CenterPosition());
		};
		Add(button);
		LoweredPanel filterPanel = new LoweredPanel(Manager);
		filterPanel.Init();
		filterPanel.Left = suspendBox.Left + suspendBox.Width + suspendBox.Margins.Right + filterPanel.Margins.Left;
		filterPanel.Top = filterPanel.Margins.Top;
		filterPanel.Width = ClientWidth - filterPanel.Left - filterPanel.Margins.Right;
		filterPanel.Height = ClientHeight - filterPanel.Top - filterPanel.Margins.Bottom;
		filterPanel.AutoScroll = true;
		filterPanel.Anchor = Anchors.All;
		Add(filterPanel);
		CheckBoxTree checkBoxTree = BuildCheckboxes();
		checkBoxTree.Width = filterPanel.Width;
		filterPanel.Add(checkBoxTree);
		checkBoxTree.Resize += delegate
		{
			filterPanel.Refresh();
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

	private Control CreateCheckBox(string itemID)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
		Dictionary<string, List<Item>> dictionary = stockManager.ItemsByItemID(itemID);
		if (dictionary == null || gameDefs.ItemSettings.IsCorpseOrLimb(itemID))
		{
			CheckBox checkBox2 = new CheckBox(Manager);
			checkBox2.Init();
			checkBox2.Margins = new Margins(3);
			checkBox2.Width = Width - ClientMargins.Horizontal;
			checkBox2.Text = Item.GroupName(itemID);
			checkBox2.Checked = mStockpile.AllowedItems.IsItemAllowed(itemID);
			checkBox2.CheckedChanged += delegate
			{
				if (checkBox2.Checked)
				{
					mStockpile.AddAllowedItem(itemID);
					mStockpile.AddAllowedItems();
				}
				else
				{
					mStockpile.RemoveAllowedItem(itemID);
					mStockpile.RemoveDisallowedItems();
				}
			};
			return checkBox2;
		}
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
			checkBox.Checked = mStockpile.IsMaterialAllowed(itemID, item.Key);
			checkBox.Tag = item.Key;
			checkBox.Click += delegate
			{
				if (checkBox.Checked)
				{
					mStockpile.AddAllowedMaterial(itemID, (string)checkBox.Tag);
					mStockpile.AddAllowedItems();
				}
				else
				{
					mStockpile.RemoveAllowedMaterial(itemID, (string)checkBox.Tag);
					mStockpile.RemoveDisallowedItems();
				}
			};
			checkTree.AddChild(checkBox);
		}
		checkTree.MainControl.Click += delegate
		{
			if (checkTree.Checked)
			{
				mStockpile.RemoveAllowedItem(itemID);
				mStockpile.AddAllowedItem(itemID);
				mStockpile.AddAllowedItems();
			}
			else
			{
				mStockpile.RemoveAllowedItem(itemID);
				mStockpile.RemoveDisallowedItems();
			}
		};
		checkTree.MainControl.CheckedChanged += delegate
		{
			if (checkTree.Checked)
			{
				mStockpile.AddAllowedItem(itemID);
				mStockpile.AddAllowedItems();
			}
			else
			{
				mStockpile.RemoveAllowedItem(itemID);
				mStockpile.RemoveDisallowedItems();
			}
		};
		checkTree.EvaluateState();
		return checkTree;
	}
}
