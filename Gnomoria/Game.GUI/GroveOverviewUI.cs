using System.Collections.Generic;
using Game.GUI.Controls;
using GameLibrary;

namespace Game.GUI;

public class GroveOverviewUI : TabbedWindowPanel
{
	private Grove mGrove;

	private ComboBox mClippingBox;

	private List<string> mMaterialList;

	private GroveUI mWindow;

	public GroveOverviewUI(Manager manager, Grove grove, GroveUI window)
		: base(manager)
	{
		mGrove = grove;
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
		nameTextBox.Text = mGrove.Name;
		nameTextBox.Top = nameTextBox.Margins.Top;
		nameTextBox.Left = nameTextBox.Margins.Left;
		nameTextBox.TextChanged += delegate
		{
			mGrove.Name = nameTextBox.Text;
			mWindow.Text = mGrove.Name;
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
		priorityBox.Value = mGrove.Priority;
		priorityBox.ValueChanged += delegate
		{
			mGrove.Priority = (int)priorityBox.Value;
		};
		Add(priorityBox);
		Label label = new Label(Manager);
		label.Init();
		label.Left = priorityBox.Left + priorityBox.Width + priorityBox.Margins.Right + label.Margins.Left;
		label.Top = priorityBox.Top;
		label.Width = 200 - label.Left;
		label.Text = "Priority";
		Add(label);
		CheckBox suspendBox = new CheckBox(Manager);
		suspendBox.Init();
		suspendBox.Left = suspendBox.Margins.Left;
		suspendBox.Top = priorityBox.Top + priorityBox.Height + priorityBox.Margins.Bottom + suspendBox.Margins.Top;
		suspendBox.Width = 200;
		suspendBox.Text = "Suspend";
		suspendBox.Checked = mGrove.Suspended;
		suspendBox.CheckedChanged += delegate
		{
			mGrove.Suspended = suspendBox.Checked;
		};
		Add(suspendBox);
		CheckBox plantBox = new CheckBox(Manager);
		plantBox.Init();
		plantBox.Left = plantBox.Margins.Left;
		plantBox.Top = suspendBox.Top + suspendBox.Height + suspendBox.Margins.Bottom + plantBox.Margins.Top;
		plantBox.Width = 200;
		plantBox.Text = "Plant saplings";
		plantBox.Checked = mGrove.Plant;
		plantBox.CheckedChanged += delegate
		{
			mGrove.Plant = plantBox.Checked;
		};
		Add(plantBox);
		CheckBox clipBox = new CheckBox(Manager);
		clipBox.Init();
		clipBox.Left = clipBox.Margins.Left;
		clipBox.Top = plantBox.Top + plantBox.Height + plantBox.Margins.Bottom + clipBox.Margins.Top;
		clipBox.Width = 200;
		clipBox.Text = "Cut clippings";
		clipBox.ToolTip.Text = "Cut clipping and pick fruit";
		clipBox.Checked = mGrove.Clip;
		clipBox.CheckedChanged += delegate
		{
			mGrove.Clip = clipBox.Checked;
		};
		Add(clipBox);
		CheckBox fruitBox = new CheckBox(Manager);
		fruitBox.Init();
		fruitBox.Left = fruitBox.Margins.Left;
		fruitBox.Top = clipBox.Top + clipBox.Height + clipBox.Margins.Bottom + fruitBox.Margins.Top;
		fruitBox.Width = 200;
		fruitBox.Text = "Pick fruit";
		fruitBox.ToolTip.Text = "Pick fruit and leave clipping";
		fruitBox.Checked = mGrove.Harvest;
		fruitBox.CheckedChanged += delegate
		{
			mGrove.Harvest = fruitBox.Checked;
		};
		Add(fruitBox);
		CheckBox fellBox = new CheckBox(Manager);
		fellBox.Init();
		fellBox.Left = fellBox.Margins.Left;
		fellBox.Top = fruitBox.Top + fruitBox.Height + fruitBox.Margins.Bottom + fellBox.Margins.Top;
		fellBox.Width = 200;
		fellBox.Text = "Fell trees";
		fellBox.Checked = mGrove.Fell;
		fellBox.CheckedChanged += delegate
		{
			mGrove.Fell = fellBox.Checked;
		};
		Add(fellBox);
		Button button = new Button(Manager);
		button.Init();
		button.Margins = new Margins(4);
		button.Left = button.Margins.Left;
		button.Top = fellBox.Top + fellBox.Height * 2 + fellBox.Margins.Bottom + button.Margins.Top;
		button.Text = "Move To";
		button.Width = 125;
		button.Click += delegate
		{
			GnomanEmpire.Instance.Camera.MoveTo(mGrove.CenterPosition());
		};
		Add(button);
		Label label2 = new Label(manager);
		label2.Init();
		label2.Text = "Tree:";
		label2.Left = nameTextBox.Left + nameTextBox.Width + nameTextBox.Margins.Right + label2.Margins.Left;
		label2.Top = label2.Margins.Top;
		label2.Width = 50;
		Add(label2);
		mClippingBox = new ComboBox(manager);
		mClippingBox.Init();
		mClippingBox.ReadOnly = true;
		mClippingBox.Margins = new Margins(4, 4, 4, 6);
		mClippingBox.Top = label2.Top;
		mClippingBox.Left = label2.Left + label2.Width + label2.Margins.Right + mClippingBox.Margins.Left;
		mClippingBox.Width = ClientWidth - mClippingBox.Left - mClippingBox.Margins.Right;
		string groveClippingItemID = GnomanEmpire.Instance.GameDefs.DesignationSettings.GroveClippingItemID;
		Dictionary<string, List<Item>> dictionary = GnomanEmpire.Instance.Fortress.StockManager.ItemsByItemID(groveClippingItemID);
		mMaterialList = new List<string>();
		if (dictionary != null && dictionary.Count > 0)
		{
			GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
			foreach (KeyValuePair<string, List<Item>> item in dictionary)
			{
				mMaterialList.Add(item.Key);
				MaterialProperty materialProperty = gameDefs.MaterialDef(item.Key);
				mClippingBox.Items.Add($"{materialProperty.Name} ({item.Value.Count})");
				if (item.Key == mGrove.ClippingMaterialID)
				{
					mClippingBox.ItemIndex = mClippingBox.Items.Count - 1;
				}
			}
		}
		mClippingBox.ItemIndexChanged += delegate
		{
			if (mMaterialList.Count > 0)
			{
				mGrove.ClippingMaterialID = mMaterialList[mClippingBox.ItemIndex];
			}
		};
		Add(mClippingBox);
		mGrove.CountTrees(out var total, out var planted, out var clipping, out var fruit, out var trees);
		LoweredPanel loweredPanel = new LoweredPanel(Manager);
		loweredPanel.Init();
		loweredPanel.Left = mClippingBox.Left;
		loweredPanel.Top = mClippingBox.Top + mClippingBox.Height + mClippingBox.Margins.Bottom + loweredPanel.Margins.Top;
		loweredPanel.Width = ClientWidth - loweredPanel.Left - loweredPanel.Margins.Right;
		loweredPanel.Height = ClientHeight - loweredPanel.Top - loweredPanel.Margins.Bottom;
		Add(loweredPanel);
		Label label3 = new Label(manager);
		label3.Init();
		label3.Text = $"Planted: {planted}/{total}";
		label3.Left = label3.Margins.Left;
		label3.Top = label3.Margins.Top;
		label3.Width = loweredPanel.ClientWidth - label3.Left - label3.Margins.Right;
		label3.Height = 16;
		loweredPanel.Add(label3);
		Label label4 = new Label(manager);
		label4.Init();
		label4.Text = "Can be clipped: " + clipping;
		label4.Left = label3.Left;
		label4.Top = label3.Top + label3.Height + label3.Margins.Bottom + label4.Margins.Top;
		label4.Width = loweredPanel.ClientWidth - label4.Left - label4.Margins.Right;
		label4.Height = 16;
		loweredPanel.Add(label4);
		Label label5 = new Label(manager);
		label5.Init();
		label5.Text = "Fruit: " + fruit;
		label5.Left = label3.Left;
		label5.Top = label4.Top + label4.Height + label4.Margins.Bottom + label5.Margins.Top;
		label5.Width = loweredPanel.ClientWidth - label5.Left - label5.Margins.Right;
		label5.Height = 16;
		loweredPanel.Add(label5);
		Label label6 = new Label(manager);
		label6.Init();
		label6.Text = "Trees: " + trees;
		label6.Left = label3.Left;
		label6.Top = label5.Top + label5.Height + label5.Margins.Bottom + label6.Margins.Top;
		label6.Width = loweredPanel.ClientWidth - label6.Left - label6.Margins.Right;
		label6.Height = 16;
		loweredPanel.Add(label6);
	}
}
