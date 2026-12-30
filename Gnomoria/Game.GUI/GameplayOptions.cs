using Game.GUI.Controls;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class GameplayOptions : TabbedWindowPanel
{
	public GameplayOptions(Manager manager)
		: base(manager)
	{
	}

	public override void SetupPanel()
	{
		GameSettings settings = GnomanEmpire.Instance.Settings;
		Panel panel = new Panel(Manager);
		panel.Init();
		panel.AutoScroll = true;
		panel.Passive = true;
		panel.CanFocus = false;
		panel.Anchor = Anchors.All;
		panel.Margins = new Margins(2, 2, 2, 8);
		panel.Left = panel.Margins.Left;
		panel.Top = panel.Margins.Top;
		panel.Width = ClientWidth - panel.Margins.Horizontal;
		panel.Color = Color.Transparent;
		CheckBox autoSaveBox = new CheckBox(Manager);
		autoSaveBox.Init();
		autoSaveBox.Margins = new Margins(4, 8, 4, 4);
		autoSaveBox.Top = autoSaveBox.Margins.Top;
		autoSaveBox.Left = autoSaveBox.Margins.Left;
		autoSaveBox.Text = "Save every";
		autoSaveBox.Checked = settings.AutoSave;
		autoSaveBox.Width = 115;
		panel.Add(autoSaveBox);
		SpinBox autoSaveDay = new SpinBox(Manager, SpinBoxMode.Range);
		autoSaveDay.Init();
		autoSaveDay.Top = autoSaveBox.Top - (autoSaveDay.Height - autoSaveBox.Height) / 2;
		autoSaveDay.Left = autoSaveBox.Left + autoSaveBox.Width + autoSaveBox.Margins.Right + autoSaveDay.Margins.Left;
		autoSaveDay.Width = 75;
		autoSaveDay.Minimum = 1f;
		autoSaveDay.Maximum = 12f;
		autoSaveDay.Step = 1f;
		autoSaveDay.Rounding = 0;
		autoSaveDay.Value = (settings.AutoSave ? settings.AutoSaveOnDay : 3u);
		autoSaveDay.Enabled = settings.AutoSave;
		autoSaveDay.ValueChanged += delegate
		{
			settings.AutoSaveOnDay = (uint)autoSaveDay.Value;
			settings.ApplyGameplayChanges();
		};
		panel.Add(autoSaveDay);
		autoSaveBox.CheckedChanged += delegate
		{
			if (autoSaveBox.Checked)
			{
				autoSaveDay.Enabled = true;
				settings.AutoSaveOnDay = (uint)autoSaveDay.Value;
				settings.ApplyGameplayChanges();
			}
			else
			{
				autoSaveDay.Enabled = false;
				settings.AutoSaveOnDay = 0u;
				settings.ApplyGameplayChanges();
			}
		};
		Label label = new Label(Manager);
		label.Init();
		label.Height = autoSaveBox.Height;
		label.Top = autoSaveBox.Top;
		label.Left = autoSaveDay.Left + autoSaveDay.Width + autoSaveDay.Margins.Right + label.Margins.Left;
		label.Text = "days";
		panel.Add(label);
		CheckBox pauseOnSpotBox = new CheckBox(Manager);
		pauseOnSpotBox.Init();
		pauseOnSpotBox.Margins = new Margins(4, 12, 4, 0);
		pauseOnSpotBox.Top = autoSaveBox.Top + autoSaveBox.Height + autoSaveBox.Margins.Bottom + pauseOnSpotBox.Margins.Top;
		pauseOnSpotBox.Left = pauseOnSpotBox.Margins.Left;
		pauseOnSpotBox.Text = "Pause and show enemies when spotted";
		pauseOnSpotBox.Checked = settings.PauseOnEnemySpotted;
		pauseOnSpotBox.Width = 350;
		pauseOnSpotBox.CheckedChanged += delegate
		{
			settings.PauseOnEnemySpotted = pauseOnSpotBox.Checked;
			settings.ApplyGameplayChanges();
		};
		panel.Add(pauseOnSpotBox);
		CheckBox pauseOnGnomadBox = new CheckBox(Manager);
		pauseOnGnomadBox.Init();
		pauseOnGnomadBox.Margins = new Margins(4, 4, 4, 0);
		pauseOnGnomadBox.Top = pauseOnSpotBox.Top + pauseOnSpotBox.Height + pauseOnSpotBox.Margins.Bottom + pauseOnGnomadBox.Margins.Top;
		pauseOnGnomadBox.Left = pauseOnGnomadBox.Margins.Left;
		pauseOnGnomadBox.Text = "Pause and show arriving gnomads";
		pauseOnGnomadBox.Checked = settings.PauseOnGnomads;
		pauseOnGnomadBox.Width = 350;
		pauseOnGnomadBox.CheckedChanged += delegate
		{
			settings.PauseOnGnomads = pauseOnGnomadBox.Checked;
			settings.ApplyGameplayChanges();
		};
		panel.Add(pauseOnGnomadBox);
		CheckBox pauseOnMerchantBox = new CheckBox(Manager);
		pauseOnMerchantBox.Init();
		pauseOnMerchantBox.Margins = new Margins(4, 4, 4, 0);
		pauseOnMerchantBox.Top = pauseOnGnomadBox.Top + pauseOnGnomadBox.Height + pauseOnGnomadBox.Margins.Bottom + pauseOnMerchantBox.Margins.Top;
		pauseOnMerchantBox.Left = pauseOnMerchantBox.Margins.Left;
		pauseOnMerchantBox.Text = "Pause and show arriving merchants";
		pauseOnMerchantBox.Checked = settings.PauseOnMerchants;
		pauseOnMerchantBox.Width = 350;
		pauseOnMerchantBox.CheckedChanged += delegate
		{
			settings.PauseOnMerchants = pauseOnMerchantBox.Checked;
			settings.ApplyGameplayChanges();
		};
		panel.Add(pauseOnMerchantBox);
		CheckBox autoGenerateBox = new CheckBox(Manager);
		autoGenerateBox.Init();
		autoGenerateBox.Margins = new Margins(4, 4, 4, 0);
		autoGenerateBox.Top = pauseOnMerchantBox.Top + pauseOnMerchantBox.Height + pauseOnMerchantBox.Margins.Bottom + autoGenerateBox.Margins.Top;
		autoGenerateBox.Left = autoGenerateBox.Margins.Left;
		autoGenerateBox.Text = "Generate craft item jobs by default";
		autoGenerateBox.ToolTip.Text = "Default setting for jobs to automatically generate new jobs for missing ingredients or not";
		autoGenerateBox.Checked = settings.AutoGenerateJobs;
		autoGenerateBox.Width = 400;
		autoGenerateBox.CheckedChanged += delegate
		{
			settings.AutoGenerateJobs = autoGenerateBox.Checked;
			settings.ApplyGameplayChanges();
		};
		panel.Add(autoGenerateBox);
		SpinBox depthDistanceBias = new SpinBox(Manager, SpinBoxMode.Range);
		depthDistanceBias.Init();
		depthDistanceBias.Margins = new Margins(4, 12, 4, 0);
		depthDistanceBias.Top = autoGenerateBox.Top + autoGenerateBox.Height + autoGenerateBox.Margins.Bottom + depthDistanceBias.Margins.Top;
		depthDistanceBias.Left = depthDistanceBias.Margins.Left;
		depthDistanceBias.Width = 75;
		depthDistanceBias.Minimum = 1f;
		depthDistanceBias.Maximum = 32f;
		depthDistanceBias.Step = 1f;
		depthDistanceBias.Rounding = 0;
		depthDistanceBias.Value = settings.DepthDistanceBias;
		depthDistanceBias.ToolTip.Text = "Amount that depth increases distance more than width or length";
		depthDistanceBias.ValueChanged += delegate
		{
			settings.DepthDistanceBias = (uint)depthDistanceBias.Value;
			settings.ApplyGameplayChanges();
		};
		panel.Add(depthDistanceBias);
		Label label2 = new Label(Manager);
		label2.Init();
		label2.Top = depthDistanceBias.Top;
		label2.Left = depthDistanceBias.Left + depthDistanceBias.Width + depthDistanceBias.Margins.Right + label2.Margins.Left;
		label2.Text = "Depth distance scale";
		label2.Width = 300;
		panel.Add(label2);
		Label nutritionLabel = new Label(Manager);
		nutritionLabel.Init();
		nutritionLabel.Margins = new Margins(4, 12, 4, 0);
		nutritionLabel.Top = depthDistanceBias.Top + depthDistanceBias.Height + depthDistanceBias.Margins.Bottom + nutritionLabel.Margins.Top;
		nutritionLabel.Left = nutritionLabel.Margins.Left;
		nutritionLabel.Text = $"Nourishment Weight: {settings.NutritionWeight}";
		nutritionLabel.Width = 200;
		nutritionLabel.ToolTip.Text = "Effects how far gnomes will travel for better food and drink";
		panel.Add(nutritionLabel);
		TrackBar nutritionWeight = new TrackBar(Manager);
		nutritionWeight.Init();
		nutritionWeight.Margins = new Margins(4, 0, 4, 0);
		nutritionWeight.Top = nutritionLabel.Top + nutritionLabel.Height + nutritionLabel.Margins.Bottom + nutritionWeight.Margins.Top;
		nutritionWeight.Left = nutritionWeight.Margins.Left;
		nutritionWeight.Width = panel.ClientWidth - nutritionWeight.Margins.Horizontal;
		nutritionWeight.Height = 20;
		nutritionWeight.Value = (int)settings.NutritionWeight;
		nutritionWeight.ToolTip.Text = "Effects how far gnomes will travel for better food and drink";
		nutritionWeight.ValueChanged += delegate
		{
			nutritionLabel.Text = $"Nourishment Weight: {nutritionWeight.Value}";
			settings.NutritionWeight = nutritionWeight.Value;
			settings.ApplyGameplayChanges();
		};
		panel.Add(nutritionWeight);
		Label label3 = new Label(Manager);
		label3.Init();
		label3.Margins = new Margins(4, 0, 4, 0);
		label3.Top = nutritionWeight.Top + nutritionWeight.Height + nutritionWeight.Margins.Bottom + label3.Margins.Top;
		label3.Left = label3.Margins.Left;
		label3.Text = "Closest";
		label3.Width = 200;
		label3.Height = 20;
		label3.ToolTip.Text = "Picks closest food over best";
		panel.Add(label3);
		Label label4 = new Label(Manager);
		label4.Init();
		label4.Margins = new Margins(4, 0, 4, 0);
		label4.Top = nutritionWeight.Top + nutritionWeight.Height + nutritionWeight.Margins.Bottom + label3.Margins.Top;
		label4.Width = 200;
		label4.Left = nutritionWeight.Left + nutritionWeight.Width - label4.Width;
		label4.Height = 20;
		label4.Text = "Best";
		label4.Alignment = Alignment.MiddleRight;
		label4.ToolTip.Text = "Picks best food over closest";
		panel.Add(label4);
		CheckBox actionBarBox = new CheckBox(Manager);
		actionBarBox.Init();
		actionBarBox.Margins = new Margins(4, 12, 4, 0);
		actionBarBox.Top = label3.Top + label3.Height + label3.Margins.Bottom + actionBarBox.Margins.Top;
		actionBarBox.Left = actionBarBox.Margins.Left;
		actionBarBox.Text = "Show Action Bar";
		actionBarBox.Checked = settings.ShowActionBar;
		actionBarBox.Width = 300;
		actionBarBox.CheckedChanged += delegate
		{
			settings.ShowActionBar = actionBarBox.Checked;
			settings.ApplyGameplayChanges();
		};
		panel.Add(actionBarBox);
		CheckBox stockpileBox = new CheckBox(Manager);
		stockpileBox.Init();
		stockpileBox.Margins = new Margins(4, 4, 4, 0);
		stockpileBox.Top = actionBarBox.Top + actionBarBox.Height + actionBarBox.Margins.Bottom + stockpileBox.Margins.Top;
		stockpileBox.Left = stockpileBox.Margins.Left;
		stockpileBox.Text = "Show Stockpiles";
		stockpileBox.Checked = settings.ShowStockpiles;
		stockpileBox.Width = 300;
		stockpileBox.CheckedChanged += delegate
		{
			settings.ShowStockpiles = stockpileBox.Checked;
			settings.ApplyGameplayChanges();
		};
		panel.Add(stockpileBox);
		CheckBox farmBox = new CheckBox(Manager);
		farmBox.Init();
		farmBox.Margins = new Margins(4, 4, 4, 0);
		farmBox.Top = stockpileBox.Top + stockpileBox.Height + stockpileBox.Margins.Bottom + farmBox.Margins.Top;
		farmBox.Left = farmBox.Margins.Left;
		farmBox.Text = "Show Farms";
		farmBox.Checked = settings.ShowFarms;
		farmBox.Width = 300;
		farmBox.CheckedChanged += delegate
		{
			settings.ShowFarms = farmBox.Checked;
			settings.ApplyGameplayChanges();
		};
		panel.Add(farmBox);
		CheckBox pastureBox = new CheckBox(Manager);
		pastureBox.Init();
		pastureBox.Margins = new Margins(4, 4, 4, 0);
		pastureBox.Top = farmBox.Top + farmBox.Height + farmBox.Margins.Bottom + pastureBox.Margins.Top;
		pastureBox.Left = pastureBox.Margins.Left;
		pastureBox.Text = "Show Pastures";
		pastureBox.Checked = settings.ShowPastures;
		pastureBox.Width = 300;
		pastureBox.CheckedChanged += delegate
		{
			settings.ShowPastures = pastureBox.Checked;
			settings.ApplyGameplayChanges();
		};
		panel.Add(pastureBox);
		CheckBox bedroomBox = new CheckBox(Manager);
		bedroomBox.Init();
		bedroomBox.Margins = new Margins(4, 4, 4, 0);
		bedroomBox.Top = pastureBox.Top + pastureBox.Height + pastureBox.Margins.Bottom + bedroomBox.Margins.Top;
		bedroomBox.Left = bedroomBox.Margins.Left;
		bedroomBox.Text = "Show Personal Quarters";
		bedroomBox.Checked = settings.ShowPersonalQuarters;
		bedroomBox.Width = 300;
		bedroomBox.CheckedChanged += delegate
		{
			settings.ShowPersonalQuarters = bedroomBox.Checked;
			settings.ApplyGameplayChanges();
		};
		panel.Add(bedroomBox);
		CheckBox dormitoryBox = new CheckBox(Manager);
		dormitoryBox.Init();
		dormitoryBox.Margins = new Margins(4, 4, 4, 0);
		dormitoryBox.Top = bedroomBox.Top + bedroomBox.Height + bedroomBox.Margins.Bottom + dormitoryBox.Margins.Top;
		dormitoryBox.Left = dormitoryBox.Margins.Left;
		dormitoryBox.Text = "Show Dormitories";
		dormitoryBox.Checked = settings.ShowDormitory;
		dormitoryBox.Width = 300;
		dormitoryBox.CheckedChanged += delegate
		{
			settings.ShowDormitory = dormitoryBox.Checked;
			settings.ApplyGameplayChanges();
		};
		panel.Add(dormitoryBox);
		CheckBox diningRoomBox = new CheckBox(Manager);
		diningRoomBox.Init();
		diningRoomBox.Margins = new Margins(4, 4, 4, 0);
		diningRoomBox.Top = dormitoryBox.Top + dormitoryBox.Height + dormitoryBox.Margins.Bottom + diningRoomBox.Margins.Top;
		diningRoomBox.Left = diningRoomBox.Margins.Left;
		diningRoomBox.Text = "Show Dining Rooms";
		diningRoomBox.Checked = settings.ShowDiningRoom;
		diningRoomBox.Width = 300;
		diningRoomBox.CheckedChanged += delegate
		{
			settings.ShowDiningRoom = diningRoomBox.Checked;
			settings.ApplyGameplayChanges();
		};
		panel.Add(diningRoomBox);
		CheckBox guardBox = new CheckBox(Manager);
		guardBox.Init();
		guardBox.Margins = new Margins(4, 4, 4, 0);
		guardBox.Top = diningRoomBox.Top + diningRoomBox.Height + diningRoomBox.Margins.Bottom + guardBox.Margins.Top;
		guardBox.Left = guardBox.Margins.Left;
		guardBox.Text = "Show Guard Areas";
		guardBox.Checked = settings.ShowGuardArea;
		guardBox.Width = 300;
		guardBox.CheckedChanged += delegate
		{
			settings.ShowGuardArea = guardBox.Checked;
			settings.ApplyGameplayChanges();
		};
		panel.Add(guardBox);
		CheckBox patrolBox = new CheckBox(Manager);
		patrolBox.Init();
		patrolBox.Margins = new Margins(4, 4, 4, 0);
		patrolBox.Top = guardBox.Top + guardBox.Height + guardBox.Margins.Bottom + patrolBox.Margins.Top;
		patrolBox.Left = patrolBox.Margins.Left;
		patrolBox.Text = "Show Patrol Routes";
		patrolBox.Checked = settings.ShowPatrolRoute;
		patrolBox.Width = 300;
		patrolBox.CheckedChanged += delegate
		{
			settings.ShowPatrolRoute = patrolBox.Checked;
			settings.ApplyGameplayChanges();
		};
		panel.Add(patrolBox);
		Button button = new Button(Manager);
		button.Init();
		button.Margins = new Margins(4, 4, 4, 4);
		button.Anchor = Anchors.Left | Anchors.Bottom;
		button.Text = "Back";
		button.Left = button.Margins.Left;
		button.Top = Height - ClientMargins.Vertical - button.Height - button.Margins.Bottom;
		button.Click += OnBack;
		Add(button);
		panel.Height = ClientHeight - panel.Margins.Vertical - button.Height - button.Margins.Top;
		Add(panel);
#if ANDROID
		MobileLayout.StackSettings(panel, hideBack: false);
#endif
	}

	private void OnBack(object sender, EventArgs eventArgs)
	{
		GnomanEmpire.Instance.GuiManager.MenuStack.PopWindow();
	}
}
