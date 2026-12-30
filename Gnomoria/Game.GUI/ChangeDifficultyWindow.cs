using System.Collections.Generic;
using Game.GUI.Controls;
using GameLibrary;

namespace Game.GUI;

public class ChangeDifficultyWindow : Window
{
	private DifficultySetting mDifficulty;

	private List<CheckBox> mRaceCheckBoxes;

	public ChangeDifficultyWindow(Manager manager)
		: base(manager)
	{
		Init();
		Text = "Difficulty Settings";
		Height = 400;
		Shadow = false;
		Icon = null;
		Resizable = false;
		mDifficulty = new DifficultySetting();
		BuildWindow();
	}

	private void BuildWindow()
	{
		RaisedPanel raisedPanel = new RaisedPanel(Manager);
		raisedPanel.Init();
		Width = 400 + ClientMargins.Horizontal + raisedPanel.Margins.Horizontal;
		Center();
		Button button = new Button(Manager);
		button.Init();
		button.Anchor = Anchors.Left | Anchors.Bottom;
		button.Left = button.Margins.Left;
		button.Top = ClientHeight - button.Height - button.Margins.Bottom;
		button.Click += delegate
		{
			GnomanEmpire.Instance.GuiManager.HUD.PopActiveWindow();
		};
		button.Text = "Back";
		Add(button);
		Button button2 = new Button(Manager);
		button2.Init();
		button2.Anchor = Anchors.Left | Anchors.Bottom;
		button2.Left = ClientWidth - button2.Width - button2.Margins.Right;
		button2.Top = button.Top;
		button2.Click += delegate
		{
			ChangeDifficultyDialog dialog = new ChangeDifficultyDialog(Manager);
			dialog.ShowModal();
			dialog.Closing += delegate
			{
				if (dialog.Change)
				{
					GnomanEmpire.Instance.World.DifficultySettings.ChangeDifficulty(mDifficulty);
					GnomanEmpire.Instance.GuiManager.HUD.PopActiveWindow();
				}
			};
		};
		button2.Text = "Change";
		Add(button2);
		raisedPanel.Anchor = Anchors.All;
		raisedPanel.Left = raisedPanel.Margins.Left;
		raisedPanel.Top = raisedPanel.Margins.Top;
		raisedPanel.Width = ClientWidth - raisedPanel.Margins.Horizontal;
		raisedPanel.Height = ClientHeight - raisedPanel.Margins.Vertical - button.Height - button.Margins.Top;
		Add(raisedPanel);
		Label label = new Label(Manager);
		label.Init();
		label.Width = 175;
		label.Margins = new Margins(3, 3, 3, 3);
		label.Top = label.Margins.Top;
		label.Left = label.Margins.Left;
		label.Text = "Difficulty";
		raisedPanel.Add(label);
		ComboBox gameModeBox = new ComboBox(Manager);
		gameModeBox.Init();
		gameModeBox.Left = label.Left + label.Width + label.Margins.Right + gameModeBox.Margins.Left;
		gameModeBox.Width = 200;
		gameModeBox.Top = label.Top;
		gameModeBox.Items.AddRange(new string[4] { "Easy", "Normal", "Hard", "Sudden Death" });
		switch (mDifficulty.Difficulty)
		{
		case GameMode.Easy:
			gameModeBox.ItemIndex = 0;
			break;
		case GameMode.Normal:
			gameModeBox.ItemIndex = 1;
			break;
		case GameMode.Hard:
			gameModeBox.ItemIndex = 2;
			break;
		case GameMode.SuddenDeath:
			gameModeBox.ItemIndex = 3;
			break;
		case GameMode.Custom:
			gameModeBox.Text = "Custom";
			break;
		}
		raisedPanel.Add(gameModeBox);
		Label enemyStrengthLabel = new Label(Manager);
		enemyStrengthLabel.Init();
		enemyStrengthLabel.Width = 175;
		enemyStrengthLabel.Margins = new Margins(3, 3, 3, 3);
		enemyStrengthLabel.Top = label.Top + label.Height + label.Margins.Bottom;
		enemyStrengthLabel.Left = label.Left;
		enemyStrengthLabel.Text = "Enemy Strength: ";
		enemyStrengthLabel.ToolTip.Text = "Adjusts the relative strength of enemy attacks";
		raisedPanel.Add(enemyStrengthLabel);
		TrackBar enemyStrengthBar = new TrackBar(Manager);
		enemyStrengthBar.Init();
		enemyStrengthBar.Left = enemyStrengthLabel.Left + enemyStrengthLabel.Width + enemyStrengthLabel.Margins.Right + enemyStrengthBar.Margins.Left;
		enemyStrengthBar.Width = 200;
		enemyStrengthBar.Top = enemyStrengthLabel.Top;
		enemyStrengthBar.ToolTip.Text = "Adjusts the relative strength of enemy attacks";
		enemyStrengthBar.ValueChanged += delegate
		{
			float enemyStrength = ((float)enemyStrengthBar.Value + 50f) / 100f;
			mDifficulty.EnemyStrength = enemyStrength;
			if (mDifficulty.Difficulty == GameMode.Custom)
			{
				gameModeBox.Text = "Custom";
			}
			enemyStrengthLabel.Text = "Enemy Strength: " + enemyStrength;
		};
		enemyStrengthBar.Range = 150;
		enemyStrengthBar.Value = (int)(mDifficulty.EnemyStrength * 100f - 50f);
		enemyStrengthBar.StepSize = 5;
		raisedPanel.Add(enemyStrengthBar);
		Label attackFrequencyLabel = new Label(Manager);
		attackFrequencyLabel.Init();
		attackFrequencyLabel.Width = 175;
		attackFrequencyLabel.Margins = new Margins(3, 3, 3, 3);
		attackFrequencyLabel.Top = enemyStrengthLabel.Top + enemyStrengthLabel.Height + enemyStrengthLabel.Margins.Bottom;
		attackFrequencyLabel.Left = label.Left;
		attackFrequencyLabel.Text = "Attack Rate: ";
		attackFrequencyLabel.ToolTip.Text = "Adjusts how often enemies attack";
		raisedPanel.Add(attackFrequencyLabel);
		TrackBar frequencyBar = new TrackBar(Manager);
		frequencyBar.Init();
		frequencyBar.Left = attackFrequencyLabel.Left + attackFrequencyLabel.Width + attackFrequencyLabel.Margins.Right + frequencyBar.Margins.Left;
		frequencyBar.Width = 200;
		frequencyBar.Top = attackFrequencyLabel.Top;
		frequencyBar.ToolTip.Text = "Adjusts how often enemies attack";
		frequencyBar.ValueChanged += delegate
		{
			float attackRate = ((float)frequencyBar.Value + 50f) / 100f;
			mDifficulty.AttackRate = attackRate;
			if (mDifficulty.Difficulty == GameMode.Custom)
			{
				gameModeBox.Text = "Custom";
			}
			attackFrequencyLabel.Text = "Attack Rate: " + attackRate;
		};
		frequencyBar.Range = 150;
		frequencyBar.Value = (int)(mDifficulty.AttackRate * 100f - 50f);
		frequencyBar.StepSize = 5;
		raisedPanel.Add(frequencyBar);
		Label enemyNumberLabel = new Label(Manager);
		enemyNumberLabel.Init();
		enemyNumberLabel.Width = 175;
		enemyNumberLabel.Margins = new Margins(3, 3, 3, 3);
		enemyNumberLabel.Top = attackFrequencyLabel.Top + attackFrequencyLabel.Height + attackFrequencyLabel.Margins.Bottom;
		enemyNumberLabel.Left = label.Left;
		enemyNumberLabel.Text = "Attack Size: ";
		enemyNumberLabel.ToolTip.Text = "Adjusts the relative number of enemies in an attack";
		raisedPanel.Add(enemyNumberLabel);
		TrackBar enemyAmountBar = new TrackBar(Manager);
		enemyAmountBar.Init();
		enemyAmountBar.Left = enemyNumberLabel.Left + enemyNumberLabel.Width + enemyNumberLabel.Margins.Right + enemyAmountBar.Margins.Left;
		enemyAmountBar.Width = 200;
		enemyAmountBar.Top = enemyNumberLabel.Top;
		enemyAmountBar.ToolTip.Text = "Adjusts the relative number of enemies in an attack";
		enemyAmountBar.ValueChanged += delegate
		{
			float attackSize = ((float)enemyAmountBar.Value + 50f) / 100f;
			mDifficulty.AttackSize = attackSize;
			if (mDifficulty.Difficulty == GameMode.Custom)
			{
				gameModeBox.Text = "Custom";
			}
			enemyNumberLabel.Text = "Attack Size: " + attackSize;
		};
		enemyAmountBar.Range = 150;
		enemyAmountBar.Value = (int)(mDifficulty.AttackSize * 100f - 50f);
		enemyAmountBar.StepSize = 5;
		raisedPanel.Add(enemyAmountBar);
		CheckBox suddenDeathBox = new CheckBox(Manager);
		suddenDeathBox.Init();
		suddenDeathBox.Width = 375;
		suddenDeathBox.Left = enemyNumberLabel.Left;
		suddenDeathBox.Top = enemyNumberLabel.Top + enemyNumberLabel.Height + enemyNumberLabel.Margins.Bottom;
		suddenDeathBox.Text = "Increase Enemy Strength over time";
		suddenDeathBox.ToolTip.Text = "Enemy strength increases over time in addition to Kingdom Worth";
		suddenDeathBox.Checked = mDifficulty.IncreaseOverTime;
		suddenDeathBox.CheckedChanged += delegate
		{
			mDifficulty.IncreaseOverTime = suddenDeathBox.Checked;
			if (mDifficulty.Difficulty == GameMode.Custom)
			{
				gameModeBox.Text = "Custom";
			}
		};
		raisedPanel.Add(suddenDeathBox);
		CheckBox goblinTunnelerBox = new CheckBox(Manager);
		goblinTunnelerBox.Init();
		goblinTunnelerBox.Width = 200;
		goblinTunnelerBox.Left = suddenDeathBox.Left;
		goblinTunnelerBox.Top = suddenDeathBox.Top + suddenDeathBox.Height + suddenDeathBox.Margins.Bottom;
		goblinTunnelerBox.Text = "Goblin Tunnels";
		goblinTunnelerBox.ToolTip.Text = "Goblins tunnel into walled in Kingdoms";
		goblinTunnelerBox.Checked = !mDifficulty.DisallowGoblinTunneler;
		goblinTunnelerBox.CheckedChanged += delegate
		{
			mDifficulty.DisallowGoblinTunneler = !goblinTunnelerBox.Checked;
			if (mDifficulty.Difficulty == GameMode.Custom)
			{
				gameModeBox.Text = "Custom";
			}
		};
		raisedPanel.Add(goblinTunnelerBox);
		LoweredPanel loweredPanel = new LoweredPanel(Manager);
		loweredPanel.Init();
		loweredPanel.Anchor = Anchors.All;
		loweredPanel.Left = suddenDeathBox.Left;
		loweredPanel.Top = goblinTunnelerBox.Top + goblinTunnelerBox.Height + goblinTunnelerBox.Margins.Bottom + loweredPanel.Margins.Top;
		loweredPanel.Width = raisedPanel.ClientWidth - loweredPanel.Left - loweredPanel.Margins.Right;
		loweredPanel.Height = raisedPanel.ClientHeight - loweredPanel.Top - loweredPanel.Margins.Bottom;
		loweredPanel.AutoScroll = true;
		loweredPanel.HorizontalScrollBarEnabled = false;
		raisedPanel.Add(loweredPanel);
		int num = 0;
		mRaceCheckBoxes = new List<CheckBox>();
		NewGameSettings newGameSettings = GnomanEmpire.Instance.GameDefs.NewGameSettings;
		foreach (NewGameSettings.EnemyRaceGroup enemyRaceOption in newGameSettings.EnemyRaceOptions)
		{
			CheckBox enemyRaceBox = new CheckBox(Manager);
			enemyRaceBox.Init();
			enemyRaceBox.Width = 150;
			enemyRaceBox.Left = enemyRaceBox.Margins.Left;
			enemyRaceBox.Top = num;
			enemyRaceBox.Text = enemyRaceOption.Name;
			enemyRaceBox.Checked = mDifficulty.IsRaceAllowed(enemyRaceOption.RaceIDs[0]);
			enemyRaceBox.Tag = enemyRaceOption.RaceIDs;
			enemyRaceBox.CheckedChanged += delegate
			{
				List<string> list = enemyRaceBox.Tag as List<string>;
				foreach (string item in list)
				{
					mDifficulty.AllowRace(item, enemyRaceBox.Checked);
				}
				if (mDifficulty.Difficulty == GameMode.Custom)
				{
					gameModeBox.Text = "Custom";
				}
			};
			loweredPanel.Add(enemyRaceBox);
			mRaceCheckBoxes.Add(enemyRaceBox);
			num = enemyRaceBox.Top + enemyRaceBox.Height + enemyRaceBox.Margins.Bottom;
		}
		gameModeBox.ItemIndexChanged += delegate
		{
			switch (gameModeBox.ItemIndex)
			{
			case 0:
				mDifficulty.SetDifficulty(GameMode.Easy);
				break;
			case 1:
				mDifficulty.SetDifficulty(GameMode.Normal);
				break;
			case 2:
				mDifficulty.SetDifficulty(GameMode.Hard);
				break;
			case 3:
				mDifficulty.SetDifficulty(GameMode.SuddenDeath);
				break;
			}
			enemyStrengthBar.Value = (int)(mDifficulty.RawEnemyStrength * 100f - 50f);
			frequencyBar.Value = (int)(mDifficulty.AttackRate * 100f - 50f);
			enemyAmountBar.Value = (int)(mDifficulty.AttackSize * 100f - 50f);
			suddenDeathBox.Checked = mDifficulty.IncreaseOverTime;
			goblinTunnelerBox.Checked = !mDifficulty.DisallowGoblinTunneler;
			for (int i = 0; i < newGameSettings.EnemyRaceOptions.Count; i++)
			{
				mRaceCheckBoxes[i].Checked = mDifficulty.IsRaceAllowed(newGameSettings.EnemyRaceOptions[i].RaceIDs[0]);
			}
		};
		GnomanEmpire.Instance.GuiManager.Add(this);
	}
}
