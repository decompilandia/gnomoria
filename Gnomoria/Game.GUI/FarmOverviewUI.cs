using System.Collections.Generic;
using Game.GUI.Controls;
using GameLibrary;

namespace Game.GUI;

public class FarmOverviewUI : TabbedWindowPanel
{
	private Farm mFarm;

	private ComboBox mSeedBox;

	private List<string> mMaterialIDList;

	private FarmUI mWindow;

	public FarmOverviewUI(Manager manager, Farm farm, FarmUI window)
		: base(manager)
	{
		mFarm = farm;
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
		nameTextBox.Text = mFarm.Name;
		nameTextBox.Top = nameTextBox.Margins.Top;
		nameTextBox.Left = nameTextBox.Margins.Left;
		nameTextBox.TextChanged += delegate
		{
			mFarm.Name = nameTextBox.Text;
			mWindow.Text = mFarm.Name;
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
		priorityBox.Value = mFarm.Priority;
		priorityBox.ValueChanged += delegate
		{
			mFarm.Priority = (int)priorityBox.Value;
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
		suspendBox.Checked = mFarm.Suspended;
		suspendBox.CheckedChanged += delegate
		{
			mFarm.Suspended = suspendBox.Checked;
		};
		Add(suspendBox);
		Button button = new Button(Manager);
		button.Init();
		button.Margins = new Margins(4);
		button.Left = button.Margins.Left;
		button.Top = suspendBox.Top + suspendBox.Height * 2 + suspendBox.Margins.Bottom + button.Margins.Top;
		button.Text = "Move To";
		button.Width = 125;
		button.Click += delegate
		{
			GnomanEmpire.Instance.Camera.MoveTo(mFarm.CenterPosition());
		};
		Add(button);
		Label label2 = new Label(manager);
		label2.Init();
		label2.Text = "Crop:";
		label2.Left = nameTextBox.Left + nameTextBox.Width + nameTextBox.Margins.Right + label2.Margins.Left;
		label2.Top = label2.Margins.Top;
		label2.Width = 50;
		Add(label2);
		mSeedBox = new ComboBox(manager);
		mSeedBox.Init();
		mSeedBox.ReadOnly = true;
		mSeedBox.Margins = new Margins(4, 4, 4, 6);
		mSeedBox.Top = label2.Top;
		mSeedBox.Left = label2.Left + label2.Width + label2.Margins.Right + mSeedBox.Margins.Left;
		mSeedBox.Width = ClientWidth - mSeedBox.Left - mSeedBox.Margins.Right;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		string farmSeedItemID = gameDefs.DesignationSettings.FarmSeedItemID;
		Dictionary<string, List<Item>> dictionary = GnomanEmpire.Instance.Fortress.StockManager.ItemsByItemID(farmSeedItemID);
		mMaterialIDList = new List<string>();
		if (dictionary != null && dictionary.Count > 0)
		{
			foreach (KeyValuePair<string, List<Item>> item in dictionary)
			{
				PlantDef plantDef = gameDefs.PlantDefFromMaterial(item.Key);
				if (plantDef.Underground == mFarm.Underground)
				{
					mMaterialIDList.Add(item.Key);
					MaterialProperty materialProperty = gameDefs.MaterialDef(item.Key);
					mSeedBox.Items.Add($"{materialProperty.Name} ({item.Value.Count})");
					if (item.Key == mFarm.SeedMaterialID)
					{
						mSeedBox.ItemIndex = mSeedBox.Items.Count - 1;
					}
				}
			}
		}
		mSeedBox.ItemIndexChanged += delegate
		{
			if (mMaterialIDList.Count > 0)
			{
				mFarm.SeedMaterialID = mMaterialIDList[mSeedBox.ItemIndex];
			}
		};
		Add(mSeedBox);
		mFarm.CountPlots(out var total, out var tilled, out var planted, out var readyToHarvest);
		LoweredPanel loweredPanel = new LoweredPanel(Manager);
		loweredPanel.Init();
		loweredPanel.Left = mSeedBox.Left;
		loweredPanel.Top = mSeedBox.Top + mSeedBox.Height + mSeedBox.Margins.Bottom + loweredPanel.Margins.Top;
		loweredPanel.Width = ClientWidth - loweredPanel.Left - loweredPanel.Margins.Right;
		loweredPanel.Height = ClientHeight - loweredPanel.Top - loweredPanel.Margins.Bottom;
		Add(loweredPanel);
		Label label3 = new Label(manager);
		label3.Init();
		if (mFarm.Underground)
		{
			label3.Text = $"Mud Plots: {tilled}/{total}";
		}
		else
		{
			label3.Text = $"Tilled Plots: {tilled}/{total}";
		}
		label3.Left = label3.Margins.Left;
		label3.Top = label3.Margins.Top;
		label3.Width = loweredPanel.ClientWidth - label3.Left - label3.Margins.Right;
		label3.Height = 16;
		loweredPanel.Add(label3);
		Label label4 = new Label(manager);
		label4.Init();
		label4.Text = "Seeds Planted: " + planted;
		label4.Left = label3.Left;
		label4.Top = label3.Top + label3.Height + label3.Margins.Bottom + label4.Margins.Top;
		label4.Width = loweredPanel.ClientWidth - label4.Left - label4.Margins.Right;
		label4.Height = 16;
		loweredPanel.Add(label4);
		Label label5 = new Label(manager);
		label5.Init();
		label5.Text = "Crops Ready: " + readyToHarvest;
		label5.Left = label3.Left;
		label5.Top = label4.Top + label4.Height + label4.Margins.Bottom + label5.Margins.Top;
		label5.Width = loweredPanel.ClientWidth - label5.Left - label5.Margins.Right;
		label5.Height = 16;
		loweredPanel.Add(label5);
	}
}
