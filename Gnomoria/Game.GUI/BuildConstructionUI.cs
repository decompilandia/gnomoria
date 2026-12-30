using System.Collections.Generic;
using Game.GUI.Controls;
using GameLibrary;

namespace Game.GUI;

public class BuildConstructionUI : Window
{
	private List<string> mConstructionIDs;

	private ConstructionPanel mConstructionPanel;

	private uint mQuantity;

	public BuildConstructionUI(Manager manager, List<string> constructionIDs, uint quantity)
		: base(manager)
	{
		mConstructionIDs = constructionIDs;
		mQuantity = quantity;
		BuildMenu();
	}

	private void BuildMenu()
	{
		ConstructionDef constructionDef = GnomanEmpire.Instance.GameDefs.ConstructionDef(mConstructionIDs[0]);
		Init();
		Text = constructionDef.Name;
		MinimumHeight = 150;
		MinimumWidth = 300;
		Width = 700;
		Height = 360;
		Center();
		RaisedPanel raisedPanel = new RaisedPanel(Manager);
		raisedPanel.Init();
		raisedPanel.Anchor = Anchors.All;
		raisedPanel.Left = raisedPanel.Margins.Left;
		raisedPanel.Top = raisedPanel.Margins.Top;
		raisedPanel.Width = ClientWidth - raisedPanel.Left - raisedPanel.Margins.Right;
		raisedPanel.Height = ClientHeight - raisedPanel.Top - raisedPanel.Margins.Bottom;
		Add(raisedPanel);
		Manager manager = GnomanEmpire.Instance.GuiManager.Manager;
		Label label = new Label(manager);
		label.Init();
		label.Text = "Build";
		label.Left = label.Margins.Left;
		label.Top = label.Margins.Top;
		raisedPanel.Add(label);
		ListBox listBox = CreateCraftableItemsBox();
		listBox.Top = label.ControlRect.Bottom + label.Margins.Bottom + listBox.Margins.Top;
		listBox.Left = listBox.Margins.Left;
		raisedPanel.Add(listBox);
		mConstructionPanel = new ConstructionPanel(manager);
		mConstructionPanel.Anchor = Anchors.All;
		mConstructionPanel.Top = listBox.Top;
		mConstructionPanel.Left = listBox.ControlRect.Right + listBox.Margins.Right + mConstructionPanel.Margins.Left;
		mConstructionPanel.Width = raisedPanel.ClientWidth - mConstructionPanel.Left - mConstructionPanel.Margins.Right;
		raisedPanel.Add(mConstructionPanel);
		listBox.ItemIndex = 0;
		Button button = new Button(manager);
		button.Init();
		button.Text = "Build";
		button.Margins = new Margins(4);
		button.Left = button.Margins.Left;
		button.Top = raisedPanel.ClientHeight - button.Height - button.Margins.Bottom;
		button.Anchor = Anchors.Left | Anchors.Bottom;
		button.Click += Build;
		raisedPanel.Add(button);
		listBox.Height = button.Top - button.Margins.Top - listBox.Top - listBox.Margins.Bottom;
		mConstructionPanel.Height = button.Top - button.Margins.Top - mConstructionPanel.Top - mConstructionPanel.Margins.Bottom;
		GnomanEmpire.Instance.GuiManager.Add(this);
	}

	private ListBox CreateCraftableItemsBox()
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		Manager manager = GnomanEmpire.Instance.GuiManager.Manager;
		ListBox craftableItemsBox = new ListBox(manager);
		craftableItemsBox.Init();
		craftableItemsBox.HideSelection = false;
		craftableItemsBox.Anchor = Anchors.Vertical | Anchors.Left;
		craftableItemsBox.Width = 250;
		foreach (string mConstructionID in mConstructionIDs)
		{
			ConstructionDef constructionDef = gameDefs.ConstructionDef(mConstructionID);
			Button button = new Button(manager);
			craftableItemsBox.Items.Add(Construction.GroupName(mConstructionID));
		}
		craftableItemsBox.ItemIndexChanged += delegate
		{
			if (craftableItemsBox.ItemIndex != -1)
			{
				mConstructionPanel.UpdateComponent(mConstructionIDs[craftableItemsBox.ItemIndex], mQuantity);
			}
		};
		return craftableItemsBox;
	}

	private void Build(object sender, EventArgs args)
	{
		if (mConstructionPanel.CanConstruct())
		{
			GnomanEmpire.Instance.Region.TileSelectionManager.ComponentsSelected(mConstructionPanel.Construction, mConstructionPanel.ComponentMaterials());
			Close();
		}
	}
}
