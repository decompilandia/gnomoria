using System.Collections.Generic;
using Game.GUI.Controls;

namespace Game.GUI;

public class KingdomOverviewUI : TabbedWindowPanel
{
	private Label mDifficultyLabel;

	private Button mChangeDifficultyButton;

	public KingdomOverviewUI(Manager manager)
		: base(manager)
	{
	}

	public override void SetupPanel()
	{
		Fortress fortress = GnomanEmpire.Instance.Fortress;
		Map map = GnomanEmpire.Instance.Map;
		Label label = new Label(Manager);
		label.Init();
		label.Margins = new Margins(4, 4, 4, 0);
		label.Text = GnomanEmpire.Instance.World.AIDirector.PlayerFaction.Name;
		label.Width = 300;
		label.Left = label.Margins.Left;
		label.Top = label.Margins.Top;
		Add(label);
		Label label2 = new Label(Manager);
		label2.Init();
		label2.Margins = new Margins(4, 0, 4, 0);
		label2.Text = $"World Seed: {GnomanEmpire.Instance.Map.WorldSeed}";
		label2.Width = 200;
		label2.Left = label2.Margins.Left;
		label2.Top = label.Top + label.Height + label.Margins.Bottom + label2.Margins.Top;
		Add(label2);
		mDifficultyLabel = new Label(Manager);
		mDifficultyLabel.Init();
		mDifficultyLabel.Margins = new Margins(4, 0, 4, 0);
		mDifficultyLabel.Text = $"Difficulty: {GnomanEmpire.Instance.World.DifficultySettings.DifficultyString()}";
		mDifficultyLabel.Width = 225;
		if (GnomanEmpire.Instance.World.DifficultySettings.DayChanged != uint.MaxValue)
		{
			mDifficultyLabel.Width = 400;
			mDifficultyLabel.Text = $"{mDifficultyLabel.Text} (Starting on Day {GnomanEmpire.Instance.World.DifficultySettings.DayChanged})";
		}
		mDifficultyLabel.Left = mDifficultyLabel.Margins.Left;
		mDifficultyLabel.Top = label2.Top + label2.Height + label2.Margins.Bottom + mDifficultyLabel.Margins.Top;
		Add(mDifficultyLabel);
		mChangeDifficultyButton = null;
		if (GnomanEmpire.Instance.World.DifficultySettings.Difficulty == GameMode.Peaceful)
		{
			mChangeDifficultyButton = new Button(Manager);
			mChangeDifficultyButton.Init();
			mChangeDifficultyButton.Top = mDifficultyLabel.Top;
			mChangeDifficultyButton.Width = 200;
			mChangeDifficultyButton.Left = ClientWidth - mChangeDifficultyButton.Width - mChangeDifficultyButton.Margins.Right;
			mChangeDifficultyButton.Text = "Change Difficulty";
			mChangeDifficultyButton.Click += delegate
			{
				GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new ChangeDifficultyWindow(GnomanEmpire.Instance.GuiManager.Manager));
			};
			Add(mChangeDifficultyButton);
		}
		LoweredPanel loweredPanel = new LoweredPanel(Manager);
		loweredPanel.Init();
		loweredPanel.Top = mDifficultyLabel.Top + mDifficultyLabel.Height + mDifficultyLabel.Margins.Bottom + loweredPanel.Margins.Top;
		loweredPanel.Left = loweredPanel.Margins.Left;
		loweredPanel.Width = 175;
		loweredPanel.Height = ClientHeight - loweredPanel.Top - loweredPanel.Margins.Bottom;
		loweredPanel.Passive = true;
		loweredPanel.CanFocus = false;
		loweredPanel.Anchor = Anchors.Vertical | Anchors.Left;
		Add(loweredPanel);
		Label label3 = new Label(Manager);
		label3.Init();
		label3.Margins = new Margins(4, 0, 4, 0);
		label3.Text = string.Format("Population:", GnomanEmpire.Instance.World.AIDirector.PlayerFaction.Members.Count);
		label3.Width = 100;
		label3.Left = label3.Margins.Left;
		label3.Top = label3.Margins.Top;
		loweredPanel.Add(label3);
		Label label4 = new Label(Manager);
		label4.Init();
		label4.Margins = new Margins(4, 0, 4, 0);
		label4.Text = GnomanEmpire.Instance.World.AIDirector.PlayerFaction.Members.Count.ToString();
		label4.Width = 200;
		label4.Left = label3.Left + label3.Width + label3.Margins.Right + label4.Margins.Left;
		label4.Top = label3.Top;
		loweredPanel.Add(label4);
		List<Workshop> workshops = fortress.Workshops;
		Label label5 = new Label(Manager);
		label5.Init();
		label5.Margins = new Margins(4, 0, 4, 0);
		label5.Text = "Workshop:";
		label5.Width = 100;
		label5.Left = label5.Margins.Left;
		label5.Top = label3.Top + label3.Height + label3.Margins.Bottom + label5.Margins.Top;
		loweredPanel.Add(label5);
		Label label6 = new Label(Manager);
		label6.Init();
		label6.Margins = new Margins(4, 0, 4, 0);
		label6.Text = workshops.Count.ToString();
		label6.Width = 200;
		label6.Left = label5.Left + label5.Width + label5.Margins.Right + label6.Margins.Left;
		label6.Top = label5.Top;
		loweredPanel.Add(label6);
		List<Farm> farms = fortress.FarmManager.Farms;
		Label label7 = new Label(Manager);
		label7.Init();
		label7.Margins = new Margins(4, 0, 4, 0);
		label7.Text = "Farms:";
		label7.Width = 100;
		label7.Left = label7.Margins.Left;
		label7.Top = label5.Top + label5.Height + label5.Margins.Bottom + label7.Margins.Top;
		loweredPanel.Add(label7);
		Label label8 = new Label(Manager);
		label8.Init();
		label8.Margins = new Margins(4, 0, 4, 0);
		label8.Text = farms.Count.ToString();
		label8.Width = 200;
		label8.Left = label7.Left + label7.Width + label7.Margins.Right + label8.Margins.Left;
		label8.Top = label7.Top;
		loweredPanel.Add(label8);
		List<Pasture> pastures = fortress.PastureManager.Pastures;
		Label label9 = new Label(Manager);
		label9.Init();
		label9.Margins = new Margins(4, 0, 4, 0);
		label9.Text = "Pastures:";
		label9.Width = 100;
		label9.Left = label9.Margins.Left;
		label9.Top = label7.Top + label7.Height + label7.Margins.Bottom + label9.Margins.Top;
		loweredPanel.Add(label9);
		Label label10 = new Label(Manager);
		label10.Init();
		label10.Margins = new Margins(4, 0, 4, 0);
		label10.Text = pastures.Count.ToString();
		label10.Width = 200;
		label10.Left = label9.Left + label9.Width + label9.Margins.Right + label10.Margins.Left;
		label10.Top = label9.Top;
		loweredPanel.Add(label10);
		LoweredPanel loweredPanel2 = new LoweredPanel(Manager);
		loweredPanel2.Init();
		loweredPanel2.Anchor = Anchors.All;
		loweredPanel2.Top = mDifficultyLabel.Top + mDifficultyLabel.Height + mDifficultyLabel.Margins.Bottom + loweredPanel2.Margins.Top;
		loweredPanel2.Left = loweredPanel.Left + loweredPanel.Width + loweredPanel.Margins.Right + loweredPanel2.Margins.Left;
		loweredPanel2.Width = ClientWidth - loweredPanel2.Left - loweredPanel2.Margins.Right;
		loweredPanel2.Height = ClientHeight - loweredPanel2.Top - loweredPanel2.Margins.Bottom;
		loweredPanel2.Passive = true;
		loweredPanel2.CanFocus = false;
		Add(loweredPanel2);
		Label label11 = new Label(Manager);
		label11.Init();
		label11.Margins = new Margins(4, 0, 4, 0);
		label11.Text = "Stock Worth:";
		label11.Width = 175;
		label11.Left = label11.Margins.Left;
		label11.Top = label11.Margins.Top;
		loweredPanel2.Add(label11);
		Label label12 = new Label(Manager);
		label12.Init();
		label12.Margins = new Margins(4, 0, 4, 0);
		label12.Text = fortress.StockWealth.ToString();
		label12.Width = 200;
		label12.Left = label11.Left + label11.Width + label11.Margins.Right + label12.Margins.Left;
		label12.Top = label11.Top;
		loweredPanel2.Add(label12);
		Label label13 = new Label(Manager);
		label13.Init();
		label13.Margins = new Margins(4, 0, 4, 0);
		label13.Text = "Construction Worth:";
		label13.Width = 175;
		label13.Left = label13.Margins.Left;
		label13.Top = label11.Top + label11.Height + label11.Margins.Bottom + label13.Margins.Top;
		loweredPanel2.Add(label13);
		Label label14 = new Label(Manager);
		label14.Init();
		label14.Margins = new Margins(4, 0, 4, 0);
		label14.Text = fortress.ConstructionWealth.ToString();
		label14.Width = 200;
		label14.Left = label13.Left + label13.Width + label13.Margins.Right + label14.Margins.Left;
		label14.Top = label13.Top;
		loweredPanel2.Add(label14);
		Label label15 = new Label(Manager);
		label15.Init();
		label15.Margins = new Margins(4, 0, 4, 0);
		label15.Text = "Total Worth:";
		label15.Width = 175;
		label15.Left = label15.Margins.Left;
		label15.Top = label13.Top + label13.Height + label13.Margins.Bottom + label15.Margins.Top;
		loweredPanel2.Add(label15);
		Label label16 = new Label(Manager);
		label16.Init();
		label16.Margins = new Margins(4, 0, 4, 0);
		label16.Text = fortress.TotalWealth.ToString();
		label16.Width = 200;
		label16.Left = label15.Left + label15.Width + label15.Margins.Right + label16.Margins.Left;
		label16.Top = label15.Top;
		loweredPanel2.Add(label16);
	}

	public override void OnActivate()
	{
		base.OnActivate();
		if (mChangeDifficultyButton != null)
		{
			Remove(mChangeDifficultyButton);
		}
		mChangeDifficultyButton = null;
		mDifficultyLabel.Text = $"Difficulty: {GnomanEmpire.Instance.World.DifficultySettings.DifficultyString()}";
		mDifficultyLabel.Width = 225;
		if (GnomanEmpire.Instance.World.DifficultySettings.DayChanged != uint.MaxValue)
		{
			mDifficultyLabel.Width = 400;
			mDifficultyLabel.Text = $"{mDifficultyLabel.Text} (Starting on Day {GnomanEmpire.Instance.World.DifficultySettings.DayChanged})";
		}
		mChangeDifficultyButton = null;
		if (GnomanEmpire.Instance.World.DifficultySettings.Difficulty == GameMode.Peaceful)
		{
			mChangeDifficultyButton = new Button(Manager);
			mChangeDifficultyButton.Init();
			mChangeDifficultyButton.Top = mDifficultyLabel.Top;
			mChangeDifficultyButton.Width = 200;
			mChangeDifficultyButton.Left = ClientWidth - mChangeDifficultyButton.Width - mChangeDifficultyButton.Margins.Right;
			mChangeDifficultyButton.Text = "Change Difficulty";
			mChangeDifficultyButton.Click += delegate
			{
				GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new ChangeDifficultyWindow(GnomanEmpire.Instance.GuiManager.Manager));
			};
			Add(mChangeDifficultyButton);
		}
	}
}
