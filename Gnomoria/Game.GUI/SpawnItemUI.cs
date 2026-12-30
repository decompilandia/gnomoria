using System.Collections.Generic;
using Game.GUI.Controls;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class SpawnItemUI : Window
{
	private Vector3 mPosition;

	private string mItemID;

	private string mMaterialID;

	private Button mSpawnButton;

	private TextButton mSelectedItemID;

	public SpawnItemUI(Manager manager, Vector3 position)
		: base(manager)
	{
		mPosition = position;
		BuildMenu();
		GnomanEmpire.Instance.GuiManager.Add(this);
	}

	private void BuildMenu()
	{
		Init();
		Text = "DEBUG - Spawn Item";
		MinimumHeight = 150;
		MinimumWidth = 600;
		Width = 600;
		Height = 360;
		RaisedPanel raisedPanel = new RaisedPanel(Manager);
		raisedPanel.Init();
		raisedPanel.Left = raisedPanel.Margins.Left;
		raisedPanel.Top = raisedPanel.Margins.Top;
		raisedPanel.Width = ClientWidth - raisedPanel.Left - raisedPanel.Margins.Right;
		raisedPanel.Height = ClientHeight - raisedPanel.Top - raisedPanel.Margins.Bottom;
		raisedPanel.AutoScroll = true;
		raisedPanel.Anchor = Anchors.All;
		Add(raisedPanel);
		Manager manager = GnomanEmpire.Instance.GuiManager.Manager;
		LoweredPanel filterPanel = new LoweredPanel(Manager);
		filterPanel.Init();
		filterPanel.Left = filterPanel.Margins.Left;
		filterPanel.Top = filterPanel.Margins.Top;
		filterPanel.Width = 225;
		filterPanel.Height = raisedPanel.ClientHeight - filterPanel.Top - filterPanel.Margins.Bottom;
		filterPanel.AutoScroll = true;
		filterPanel.Passive = true;
		filterPanel.CanFocus = false;
		filterPanel.Anchor = Anchors.All;
		raisedPanel.Add(filterPanel);
		TreeView treeView = BuildTextButtons();
		treeView.Width = filterPanel.Width;
		filterPanel.Add(treeView);
		treeView.Resize += delegate
		{
			filterPanel.Refresh();
		};
		Label label = new Label(Manager);
		label.Init();
		label.Text = "Material";
		label.Top = label.Margins.Top;
		label.Left = filterPanel.Left + filterPanel.Margins.Right + filterPanel.Width + label.Margins.Left;
		label.Width = 100;
		label.Anchor = Anchors.Top | Anchors.Right;
		raisedPanel.Add(label);
		ComboBox materialBox = new ComboBox(Manager);
		materialBox.Init();
		materialBox.Left = label.Left + label.Width + label.Margins.Right + materialBox.Margins.Left;
		materialBox.Top = label.Top;
		materialBox.Width = raisedPanel.ClientWidth - materialBox.Left - materialBox.Margins.Right;
		materialBox.ReadOnly = true;
		materialBox.Anchor = Anchors.Top | Anchors.Right;
		materialBox.MaxItems = 20;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		List<string> indexToMaterial = new List<string>();
		Dictionary<string, MaterialProperty> materials = gameDefs.Materials;
		foreach (KeyValuePair<string, MaterialProperty> item in materials)
		{
			indexToMaterial.Add(item.Key);
			MaterialProperty value = item.Value;
			string groupName = value.Name;
			if (groupName == "" && value.GroupName != null)
			{
				groupName = value.GroupName;
			}
			materialBox.Items.Add(new ListItem(groupName, "MaterialID: " + item.Key));
		}
		materialBox.ItemIndexChanged += delegate
		{
			if (materialBox.ItemIndex > -1 && materialBox.ItemIndex < indexToMaterial.Count)
			{
				mMaterialID = indexToMaterial[materialBox.ItemIndex];
			}
		};
		materialBox.ItemIndex = 0;
		raisedPanel.Add(materialBox);
		Label label2 = new Label(Manager);
		label2.Init();
		label2.Text = "Quality";
		label2.Top = label.Top + label.Height + label.Margins.Bottom + label2.Margins.Top;
		label2.Left = label.Left;
		label2.Width = 100;
		label2.Anchor = Anchors.Top | Anchors.Right;
		raisedPanel.Add(label2);
		ComboBox qualityBox = new ComboBox(Manager);
		qualityBox.Init();
		qualityBox.ReadOnly = true;
		qualityBox.MaxItems = 6;
		qualityBox.Top = label2.Top;
		qualityBox.Left = label2.Left + label2.Width + label2.Margins.Right + qualityBox.Margins.Left;
		qualityBox.Width = raisedPanel.ClientWidth - qualityBox.Left - qualityBox.Margins.Right;
		qualityBox.Anchor = Anchors.Top | Anchors.Right;
		qualityBox.Items.Add("poor");
		qualityBox.Items.Add("average");
		qualityBox.Items.Add("fine");
		qualityBox.Items.Add("superior");
		qualityBox.Items.Add("masterful");
		qualityBox.Items.Add("legendary");
		qualityBox.ItemIndex = 1;
		raisedPanel.Add(qualityBox);
		Label label3 = new Label(Manager);
		label3.Init();
		label3.Text = "Quantity";
		label3.Top = label2.Top + label2.Height + label2.Margins.Bottom + label3.Margins.Top;
		label3.Left = label.Left;
		label3.Width = 100;
		label3.Anchor = Anchors.Top | Anchors.Right;
		raisedPanel.Add(label3);
		SpinBox amount = new SpinBox(Manager, SpinBoxMode.Range);
		amount.Init();
		amount.Left = label3.Left + label3.Width + label3.Margins.Right + amount.Margins.Left;
		amount.Top = label3.Top;
		amount.Width = raisedPanel.ClientWidth - amount.Left - amount.Margins.Right;
		amount.Anchor = Anchors.Top | Anchors.Right;
		amount.Minimum = 1f;
		amount.Maximum = 1000f;
		amount.Step = 1f;
		amount.Rounding = 0;
		amount.Value = 1f;
		amount.ReadOnly = false;
		amount.TextChanged += delegate
		{
			if (uint.TryParse(amount.Text, out var result))
			{
				amount.Value = result;
			}
			else if (!(amount.Text == ""))
			{
			}
		};
		raisedPanel.Add(amount);
		mSpawnButton = new Button(manager);
		mSpawnButton.Init();
		mSpawnButton.Text = "Spawn";
		mSpawnButton.Left = amount.Left;
		mSpawnButton.Top = amount.Top + amount.Height + amount.Margins.Bottom + mSpawnButton.Margins.Top;
		mSpawnButton.Width = raisedPanel.ClientWidth - mSpawnButton.Left - mSpawnButton.Margins.Right;
		mSpawnButton.Anchor = Anchors.Top | Anchors.Right;
		mSpawnButton.Enabled = false;
		raisedPanel.Add(mSpawnButton);
		mSpawnButton.Click += delegate
		{
			if (!(amount.Text == ""))
			{
				AIDirector aIDirector = GnomanEmpire.Instance.World.AIDirector;
				Fortress fortress = GnomanEmpire.Instance.Fortress;
				ItemDef itemDef = gameDefs.ItemDef(mItemID);
				if (itemDef.HasEffect(ItemEffectType.Storage))
				{
					for (int i = 0; (float)i < amount.Value; i++)
					{
						fortress.CreateItem(aIDirector.GenerateStorageContainer(mPosition, mItemID, mMaterialID, (ItemQuality)qualityBox.ItemIndex));
					}
				}
				else
				{
					for (int i = 0; (float)i < amount.Value; i++)
					{
						fortress.CreateItem(aIDirector.GenerateItem(mPosition, mItemID, mMaterialID, (ItemQuality)qualityBox.ItemIndex));
					}
				}
			}
		};
		filterPanel.Height = raisedPanel.ClientHeight - filterPanel.Margins.Vertical;
		GnomanEmpire.Instance.GuiManager.Add(this);
	}

	private TreeView BuildTextButtons()
	{
		StockMenuSettings stockMenuSettings = GnomanEmpire.Instance.GameDefs.StockMenuSettings;
		TreeView treeView = new TreeView(Manager);
		treeView.Left = treeView.Margins.Left;
		treeView.Top = treeView.Margins.Top;
		treeView.Expanded = true;
		treeView.Anchor = Anchors.Horizontal | Anchors.Top;
		BuildTreeViewRecursive(treeView, stockMenuSettings.MenuItems);
		return treeView;
	}

	private void BuildTreeViewRecursive(TreeView treeView, List<StockMenuSettings.MenuItem> menuItems)
	{
		foreach (StockMenuSettings.MenuItem menuItem in menuItems)
		{
			if (menuItem.Children.Count > 0)
			{
				TreeView control = CreateTreeViewRecursive(menuItem);
				treeView.AddChild(control);
			}
			else
			{
				treeView.AddChild(CreateItemIDButton(menuItem.ItemID, treeView.ClientWidth));
			}
		}
	}

	private TreeView CreateTreeViewRecursive(StockMenuSettings.MenuItem menuItem)
	{
		if (menuItem.Children.Count == 0)
		{
			return null;
		}
		TreeView treeView = new TreeView(Manager);
		treeView.Width = Width - ClientMargins.Horizontal;
		treeView.Margins = new Margins(4, 0, 4, 0);
		treeView.Text = menuItem.Text;
		BuildTreeViewRecursive(treeView, menuItem.Children);
		return treeView;
	}

	private TextButton CreateItemIDButton(string itemID, int width)
	{
		string itemName = Item.GroupName(itemID);
		TextButton topicButton = CreateTextButton(itemName);
		topicButton.ToolTip.Text = "ItemID: " + itemID;
		topicButton.Width = width;
		topicButton.Click += delegate
		{
			if (mSelectedItemID != null)
			{
				mSelectedItemID.TextColor = Control.UndefinedColor;
			}
			mSelectedItemID = topicButton;
			mSelectedItemID.TextColor = Color.Yellow;
			mItemID = itemID;
			mSpawnButton.Enabled = true;
			mSpawnButton.Text = $"Spawn {itemName}";
		};
		return topicButton;
	}

	private TextButton CreateTextButton(string text)
	{
		TextButton textButton = new TextButton(Manager);
		textButton.Height = 20;
		textButton.Margins = new Margins(4, 0, 4, 0);
		textButton.Left = textButton.Margins.Left;
		textButton.Alignment = Alignment.MiddleLeft;
		textButton.Text = text;
		return textButton;
	}
}
