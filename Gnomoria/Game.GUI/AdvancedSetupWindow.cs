using System;
using System.Collections.Generic;
using System.IO;
using Game.GUI.Controls;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class AdvancedSetupWindow : Panel
{
	private class ModInfo
	{
		public string Folder = "";

		public ulong WorkshopItemID = 0uL;

		public string Name = "";

		public string Description = "";

		public ModInfo(string folder = "", string name = "", string description = "", ulong workshopItemID = 0uL)
		{
			Folder = folder;
			WorkshopItemID = workshopItemID;
			Name = name;
			Description = description;
		}
	}

	private Panel mControlPanel;

	private CreateWorldOptions mWorldOptions;

	private List<CheckBox> mRaceCheckBoxes;

	public AdvancedSetupWindow(Manager manager, CreateWorldOptions worldOptions)
		: base(manager)
	{
		Init();
		Width = Manager.ScreenWidth;
		Height = Manager.ScreenHeight;
		Color = Color.Transparent;
		mControlPanel = new RaisedPanel(Manager);
		mControlPanel.Width = 800;
		mControlPanel.Height = 400;
		Add(mControlPanel);
		mWorldOptions = worldOptions;
		Label label = new Label(Manager);
		label.Init();
		label.Margins = new Margins(3, 3, 3, 3);
		label.Top = label.Margins.Top;
		label.Left = label.Margins.Left;
		label.Text = "Kingdom Name";
		label.Width = 150;
		mControlPanel.Add(label);
		TextBox factionNameBox = new TextBox(Manager);
		factionNameBox.Init();
		factionNameBox.Left = label.Left + label.Width + label.Margins.Right + factionNameBox.Margins.Left;
		factionNameBox.Top = label.Top;
		factionNameBox.Width = 228;
		factionNameBox.Text = mWorldOptions.KingdomName;
		mWorldOptions.KingdomName = factionNameBox.Text;
		factionNameBox.TextChanged += delegate
		{
			mWorldOptions.KingdomName = factionNameBox.Text;
		};
		mControlPanel.Add(factionNameBox);
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		List<FactionDef> playerFactions = gameDefs.GetPlayerFactions();
		string languageID = playerFactions[0].LanguageID;
		Button button = new Button(Manager);
		button.Init();
		button.Width = 150;
		button.Left = factionNameBox.Left + (factionNameBox.Width - button.Width) / 2;
		button.Top = label.Top + label.Height + 10;
		button.Text = "Randomize Name";
		button.Click += delegate
		{
			factionNameBox.Text = gameDefs.LanguageSettings.RandomFactionName(languageID);
			mWorldOptions.KingdomName = factionNameBox.Text;
		};
		mControlPanel.Add(button);
		Label label2 = new Label(Manager);
		label2.Init();
		label2.Width = 150;
		label2.Margins = new Margins(3, 3, 3, 3);
		label2.Top = button.Top + button.Height + label2.Margins.Top + 12;
		label2.Left = label2.Margins.Left;
		label2.Text = "Kingdom Size";
		mControlPanel.Add(label2);
		ComboBox sizeBox = new ComboBox(Manager);
		sizeBox.Init();
		sizeBox.Left = label2.Left + label2.Width + label2.Margins.Right + sizeBox.Margins.Left;
		sizeBox.Width = 228;
		sizeBox.Top = label2.Top;
		sizeBox.MaxItems = 5;
		sizeBox.Items.AddRange(new string[5] { "Tiny", "Small", "Standard", "Large", "Huge" });
		sizeBox.ItemIndexChanged += delegate
		{
			switch (sizeBox.ItemIndex)
			{
			case 0:
				mWorldOptions.SizeX = 64;
				mWorldOptions.SizeY = 64;
				break;
			case 1:
				mWorldOptions.SizeX = 96;
				mWorldOptions.SizeY = 96;
				break;
			case 2:
				mWorldOptions.SizeX = 128;
				mWorldOptions.SizeY = 128;
				break;
			case 3:
				mWorldOptions.SizeX = 160;
				mWorldOptions.SizeY = 160;
				break;
			case 4:
				mWorldOptions.SizeX = 192;
				mWorldOptions.SizeY = 192;
				break;
			case 5:
				mWorldOptions.SizeX = 32;
				mWorldOptions.SizeY = 32;
				break;
			}
		};
		switch (mWorldOptions.SizeX)
		{
		case 64:
			sizeBox.ItemIndex = 0;
			break;
		case 96:
			sizeBox.ItemIndex = 1;
			break;
		case 128:
			sizeBox.ItemIndex = 2;
			break;
		case 160:
			sizeBox.ItemIndex = 3;
			break;
		case 192:
			sizeBox.ItemIndex = 4;
			break;
		case 32:
			sizeBox.ItemIndex = 5;
			break;
		}
		mControlPanel.Add(sizeBox);
		Label label3 = new Label(Manager);
		label3.Init();
		label3.Width = 150;
		label3.Margins = new Margins(3, 3, 3, 3);
		label3.Top = label2.Top + label2.Height + label2.Margins.Bottom;
		label3.Left = label3.Margins.Left;
		label3.Text = "Kingdom Seed";
		mControlPanel.Add(label3);
		TextBox seedBox = new TextBox(Manager);
		seedBox.Init();
		seedBox.Left = label3.Left + label3.Width + label3.Margins.Right + seedBox.Margins.Left;
		seedBox.Width = 228;
		seedBox.Top = label3.Top;
		seedBox.Text = mWorldOptions.Seed.ToString();
		seedBox.TextChanged += delegate
		{
			if (uint.TryParse(seedBox.Text, out var result3))
			{
				mWorldOptions.Seed = result3;
			}
			else if (seedBox.Text == "")
			{
				mWorldOptions.Seed = 0u;
			}
			else
			{
				seedBox.Text = mWorldOptions.Seed.ToString();
			}
		};
		mControlPanel.Add(seedBox);
		Label label4 = new Label(Manager);
		label4.Init();
		label4.Width = 150;
		label4.Margins = new Margins(3, 3, 3, 3);
		label4.Top = label3.Top + label3.Height + label3.Margins.Bottom;
		label4.Left = label4.Margins.Left;
		label4.Text = "Kingdom Center";
		mControlPanel.Add(label4);
		TextBox offsetXBox = new TextBox(Manager);
		offsetXBox.Init();
		offsetXBox.Left = label4.Left + label4.Width + label4.Margins.Right + offsetXBox.Margins.Left;
		offsetXBox.Width = (228 - offsetXBox.Margins.Horizontal) / 2;
		offsetXBox.Top = label4.Top;
		offsetXBox.Text = mWorldOptions.OffsetX.ToString();
		offsetXBox.TextChanged += delegate
		{
			if (int.TryParse(offsetXBox.Text, out var result2))
			{
				mWorldOptions.OffsetX = result2;
			}
			else if (offsetXBox.Text == "")
			{
				mWorldOptions.OffsetX = 0;
			}
			else
			{
				offsetXBox.Text = mWorldOptions.OffsetX.ToString();
			}
		};
		mControlPanel.Add(offsetXBox);
		TextBox offsetYBox = new TextBox(Manager);
		offsetYBox.Init();
		offsetYBox.Left = offsetXBox.Left + offsetXBox.Width + offsetXBox.Margins.Right + offsetYBox.Margins.Left;
		offsetYBox.Width = offsetXBox.Width;
		offsetYBox.Top = label4.Top;
		offsetYBox.Text = mWorldOptions.OffsetY.ToString();
		offsetYBox.TextChanged += delegate
		{
			if (int.TryParse(offsetYBox.Text, out var result))
			{
				mWorldOptions.OffsetY = result;
			}
			else if (offsetYBox.Text == "")
			{
				mWorldOptions.OffsetY = 0;
			}
			else
			{
				offsetYBox.Text = mWorldOptions.OffsetY.ToString();
			}
		};
		mControlPanel.Add(offsetYBox);
		Label label5 = new Label(Manager);
		label5.Init();
		label5.Width = 150;
		label5.Margins = new Margins(3, 3, 3, 3);
		label5.Top = label4.Top + label4.Height + label4.Margins.Bottom;
		label5.Left = label5.Margins.Left;
		label5.Text = "";
		mControlPanel.Add(label5);
		Button button2 = new Button(Manager);
		button2.Init();
		button2.Left = label5.Left + label5.Width + label5.Margins.Right + button2.Margins.Left;
		button2.Width = 228;
		button2.Top = label5.Top;
		button2.Text = "Select Mods";
		mControlPanel.Add(button2);
		button2.Click += delegate
		{
			GnomanEmpire.Instance.GuiManager.MenuStack.PushWindow(new ModWindow(GnomanEmpire.Instance.GuiManager.Manager, mWorldOptions));
		};
		Label label6 = new Label(Manager);
		label6.Init();
		label6.Width = 150;
		label6.Margins = new Margins(3, 3, 3, 3);
		label6.Top = label5.Top + label5.Height + label5.Margins.Bottom;
		label6.Left = label6.Margins.Left;
		label6.Text = "Flat";
		label6.Alignment = Alignment.BottomLeft;
		label6.Height = 18;
		mControlPanel.Add(label6);
		Label label7 = new Label(Manager);
		label7.Init();
		label7.Width = 150;
		label7.Margins = new Margins(3, 3, 3, 3);
		label7.Top = label6.Top;
		label7.Left = label6.Left + 228;
		label7.Text = "Tall";
		label7.Alignment = Alignment.BottomRight;
		label7.Height = 18;
		mControlPanel.Add(label7);
		TrackBar heightBar = new TrackBar(Manager);
		heightBar.Init();
		heightBar.Left = heightBar.Margins.Left;
		heightBar.Width = 378;
		heightBar.Top = label6.Top + label6.Height;
		heightBar.Range = 20;
		heightBar.Value = (int)(mWorldOptions.GroundHeight * 100.0);
		heightBar.StepSize = 1;
		heightBar.ValueChanged += delegate
		{
			mWorldOptions.GroundHeight = (double)heightBar.Value / 100.0;
		};
		mControlPanel.Add(heightBar);
		Label label8 = new Label(Manager);
		label8.Init();
		label8.Width = 150;
		label8.Margins = new Margins(3, 3, 3, 3);
		label8.Top = heightBar.Top + heightBar.Height + heightBar.Margins.Bottom;
		label8.Left = label8.Margins.Left;
		label8.Text = "Wide Hills";
		label8.Alignment = Alignment.BottomLeft;
		label8.Height = 18;
		mControlPanel.Add(label8);
		Label label9 = new Label(Manager);
		label9.Init();
		label9.Width = 150;
		label9.Margins = new Margins(3, 3, 3, 3);
		label9.Top = label8.Top;
		label9.Left = label8.Left + 228;
		label9.Text = "Narrow Hills";
		label9.Alignment = Alignment.BottomRight;
		label9.Height = 18;
		mControlPanel.Add(label9);
		TrackBar groundFrequencyBar = new TrackBar(Manager);
		groundFrequencyBar.Init();
		groundFrequencyBar.Left = groundFrequencyBar.Margins.Left;
		groundFrequencyBar.Width = 378;
		groundFrequencyBar.Top = label8.Top + label8.Height;
		groundFrequencyBar.Range = 28;
		groundFrequencyBar.Value = (int)((mWorldOptions.GroundFrequency - 0.125) * 8.0);
		groundFrequencyBar.StepSize = 1;
		groundFrequencyBar.ValueChanged += delegate
		{
			mWorldOptions.GroundFrequency = (double)groundFrequencyBar.Value / 8.0 + 0.125;
		};
		mControlPanel.Add(groundFrequencyBar);
		Label label10 = new Label(Manager);
		label10.Init();
		label10.Width = 150;
		label10.Margins = new Margins(3, 3, 3, 3);
		label10.Top = groundFrequencyBar.Top + groundFrequencyBar.Height + groundFrequencyBar.Margins.Bottom;
		label10.Left = label10.Margins.Left;
		label10.Text = "Smooth";
		label10.Alignment = Alignment.BottomLeft;
		label10.Height = 18;
		mControlPanel.Add(label10);
		Label label11 = new Label(Manager);
		label11.Init();
		label11.Width = 150;
		label11.Margins = new Margins(3, 3, 3, 3);
		label11.Top = label10.Top;
		label11.Left = label10.Left + 228;
		label11.Text = "Bumpy";
		label11.Alignment = Alignment.BottomRight;
		label11.Height = 18;
		mControlPanel.Add(label11);
		TrackBar smoothBar = new TrackBar(Manager);
		smoothBar.Init();
		smoothBar.Left = smoothBar.Margins.Left;
		smoothBar.Width = 378;
		smoothBar.Top = label10.Top + label10.Height;
		smoothBar.Range = 8;
		smoothBar.Value = mWorldOptions.GroundOctave;
		smoothBar.StepSize = 1;
		smoothBar.ValueChanged += delegate
		{
			mWorldOptions.GroundOctave = smoothBar.Value;
		};
		mControlPanel.Add(smoothBar);
		Label label12 = new Label(Manager);
		label12.Init();
		label12.Width = 175;
		label12.Margins = new Margins(3, 3, 3, 3);
		label12.Top = label12.Margins.Top;
		label12.Left = factionNameBox.Left + factionNameBox.Width + factionNameBox.Margins.Left + label12.Margins.Left;
		label12.Text = "Difficulty";
		mControlPanel.Add(label12);
		ComboBox gameModeBox = new ComboBox(Manager);
		gameModeBox.Init();
		gameModeBox.Left = label12.Left + label12.Width + label12.Margins.Right + gameModeBox.Margins.Left;
		gameModeBox.Width = 200;
		gameModeBox.Top = label12.Top;
		gameModeBox.Items.AddRange(new string[5] { "Peaceful", "Easy", "Normal", "Hard", "Sudden Death" });
		switch (mWorldOptions.DifficultySettings.Difficulty)
		{
		case GameMode.Peaceful:
			gameModeBox.ItemIndex = 0;
			break;
		case GameMode.Easy:
			gameModeBox.ItemIndex = 1;
			break;
		case GameMode.Normal:
			gameModeBox.ItemIndex = 2;
			break;
		case GameMode.Hard:
			gameModeBox.ItemIndex = 3;
			break;
		case GameMode.SuddenDeath:
			gameModeBox.ItemIndex = 4;
			break;
		case GameMode.Custom:
			gameModeBox.Text = "Custom";
			break;
		}
		mControlPanel.Add(gameModeBox);
		Label label13 = new Label(Manager);
		label13.Init();
		label13.Width = 175;
		label13.Margins = new Margins(3, 3, 3, 3);
		label13.Top = label12.Top + label12.Height + label12.Margins.Bottom;
		label13.Left = label12.Left;
		label13.Text = "Metal Depth";
		label13.ToolTip.Text = "Adjusts the depth where metals first appear";
		mControlPanel.Add(label13);
		ComboBox metalBox = new ComboBox(Manager);
		metalBox.Init();
		metalBox.Left = label13.Left + label13.Width + label13.Margins.Right + metalBox.Margins.Left;
		metalBox.Width = 200;
		metalBox.Top = label13.Top;
		metalBox.MaxItems = 3;
		metalBox.Items.AddRange(new string[3] { "Shallow", "Normal", "Deep" });
		metalBox.ItemIndex = mWorldOptions.DifficultySettings.MetalDepth;
		metalBox.ToolTip.Text = "Adjusts the depth where metals first appear";
		metalBox.ItemIndexChanged += delegate
		{
			if (metalBox.ItemIndex != -1)
			{
				mWorldOptions.DifficultySettings.MetalDepth = metalBox.ItemIndex;
				if (mWorldOptions.DifficultySettings.Difficulty == GameMode.Custom)
				{
					gameModeBox.Text = "Custom";
				}
			}
		};
		mControlPanel.Add(metalBox);
		Label label14 = new Label(Manager);
		label14.Init();
		label14.Width = 175;
		label14.Margins = new Margins(3, 3, 3, 3);
		label14.Top = label13.Top + label13.Height + label13.Margins.Bottom;
		label14.Left = label13.Left;
		label14.Text = "Metal Amount";
		label14.ToolTip.Text = "Adjusts the amount of metal veins";
		mControlPanel.Add(label14);
		ComboBox metalAmountBox = new ComboBox(Manager);
		metalAmountBox.Init();
		metalAmountBox.Left = label14.Left + label14.Width + label14.Margins.Right + metalAmountBox.Margins.Left;
		metalAmountBox.Width = 200;
		metalAmountBox.Top = label14.Top;
		metalAmountBox.MaxItems = 3;
		metalAmountBox.Items.AddRange(new string[3] { "Scarce", "Normal", "Abundant" });
		metalAmountBox.ItemIndex = mWorldOptions.DifficultySettings.MetalAmount;
		metalAmountBox.ToolTip.Text = "Adjusts the amount of metal veins";
		metalAmountBox.ItemIndexChanged += delegate
		{
			if (metalAmountBox.ItemIndex != -1)
			{
				mWorldOptions.DifficultySettings.MetalAmount = metalAmountBox.ItemIndex;
				if (mWorldOptions.DifficultySettings.Difficulty == GameMode.Custom)
				{
					gameModeBox.Text = "Custom";
				}
			}
		};
		mControlPanel.Add(metalAmountBox);
		Label enemyStrengthLabel = new Label(Manager);
		enemyStrengthLabel.Init();
		enemyStrengthLabel.Width = 175;
		enemyStrengthLabel.Margins = new Margins(3, 3, 3, 3);
		enemyStrengthLabel.Top = label14.Top + label14.Height + label14.Margins.Bottom;
		enemyStrengthLabel.Left = label14.Left;
		enemyStrengthLabel.Text = "Enemy Strength: ";
		enemyStrengthLabel.ToolTip.Text = "Adjusts the relative strength of enemy attacks";
		mControlPanel.Add(enemyStrengthLabel);
		TrackBar enemyStrengthBar = new TrackBar(Manager);
		enemyStrengthBar.Init();
		enemyStrengthBar.Left = enemyStrengthLabel.Left + enemyStrengthLabel.Width + enemyStrengthLabel.Margins.Right + enemyStrengthBar.Margins.Left;
		enemyStrengthBar.Width = 200;
		enemyStrengthBar.Top = enemyStrengthLabel.Top;
		enemyStrengthBar.ToolTip.Text = "Adjusts the relative strength of enemy attacks";
		enemyStrengthBar.ValueChanged += delegate
		{
			float enemyStrength = ((float)enemyStrengthBar.Value + 50f) / 100f;
			mWorldOptions.DifficultySettings.EnemyStrength = enemyStrength;
			if (mWorldOptions.DifficultySettings.Difficulty == GameMode.Custom)
			{
				gameModeBox.Text = "Custom";
			}
			enemyStrengthLabel.Text = "Enemy Strength: " + enemyStrength;
		};
		enemyStrengthBar.Range = 150;
		enemyStrengthBar.Value = (int)(mWorldOptions.DifficultySettings.EnemyStrength * 100f - 50f);
		enemyStrengthBar.StepSize = 5;
		mControlPanel.Add(enemyStrengthBar);
		Label attackFrequencyLabel = new Label(Manager);
		attackFrequencyLabel.Init();
		attackFrequencyLabel.Width = 175;
		attackFrequencyLabel.Margins = new Margins(3, 3, 3, 3);
		attackFrequencyLabel.Top = enemyStrengthLabel.Top + enemyStrengthLabel.Height + enemyStrengthLabel.Margins.Bottom;
		attackFrequencyLabel.Left = label12.Left;
		attackFrequencyLabel.Text = "Attack Rate: ";
		attackFrequencyLabel.ToolTip.Text = "Adjusts how often enemies attack";
		mControlPanel.Add(attackFrequencyLabel);
		TrackBar frequencyBar = new TrackBar(Manager);
		frequencyBar.Init();
		frequencyBar.Left = attackFrequencyLabel.Left + attackFrequencyLabel.Width + attackFrequencyLabel.Margins.Right + frequencyBar.Margins.Left;
		frequencyBar.Width = 200;
		frequencyBar.Top = attackFrequencyLabel.Top;
		frequencyBar.ToolTip.Text = "Adjusts how often enemies attack";
		frequencyBar.ValueChanged += delegate
		{
			float attackRate = ((float)frequencyBar.Value + 50f) / 100f;
			mWorldOptions.DifficultySettings.AttackRate = attackRate;
			if (mWorldOptions.DifficultySettings.Difficulty == GameMode.Custom)
			{
				gameModeBox.Text = "Custom";
			}
			attackFrequencyLabel.Text = "Attack Rate: " + attackRate;
		};
		frequencyBar.Range = 150;
		frequencyBar.Value = (int)(mWorldOptions.DifficultySettings.AttackRate * 100f - 50f);
		frequencyBar.StepSize = 5;
		mControlPanel.Add(frequencyBar);
		Label enemyNumberLabel = new Label(Manager);
		enemyNumberLabel.Init();
		enemyNumberLabel.Width = 175;
		enemyNumberLabel.Margins = new Margins(3, 3, 3, 3);
		enemyNumberLabel.Top = attackFrequencyLabel.Top + attackFrequencyLabel.Height + attackFrequencyLabel.Margins.Bottom;
		enemyNumberLabel.Left = label12.Left;
		enemyNumberLabel.Text = "Attack Size: ";
		enemyNumberLabel.ToolTip.Text = "Adjusts the relative number of enemies in an attack";
		mControlPanel.Add(enemyNumberLabel);
		TrackBar enemyAmountBar = new TrackBar(Manager);
		enemyAmountBar.Init();
		enemyAmountBar.Left = enemyNumberLabel.Left + enemyNumberLabel.Width + enemyNumberLabel.Margins.Right + enemyAmountBar.Margins.Left;
		enemyAmountBar.Width = 200;
		enemyAmountBar.Top = enemyNumberLabel.Top;
		enemyAmountBar.ToolTip.Text = "Adjusts the relative number of enemies in an attack";
		enemyAmountBar.ValueChanged += delegate
		{
			float attackSize = ((float)enemyAmountBar.Value + 50f) / 100f;
			mWorldOptions.DifficultySettings.AttackSize = attackSize;
			if (mWorldOptions.DifficultySettings.Difficulty == GameMode.Custom)
			{
				gameModeBox.Text = "Custom";
			}
			enemyNumberLabel.Text = "Attack Size: " + attackSize;
		};
		enemyAmountBar.Range = 150;
		enemyAmountBar.Value = (int)(mWorldOptions.DifficultySettings.AttackSize * 100f - 50f);
		enemyAmountBar.StepSize = 5;
		mControlPanel.Add(enemyAmountBar);
		CheckBox suddenDeathBox = new CheckBox(Manager);
		suddenDeathBox.Init();
		suddenDeathBox.Width = 375;
		suddenDeathBox.Left = enemyNumberLabel.Left;
		suddenDeathBox.Top = enemyNumberLabel.Top + enemyNumberLabel.Height + enemyNumberLabel.Margins.Bottom;
		suddenDeathBox.Text = "Increase Enemy Strength over time";
		suddenDeathBox.ToolTip.Text = "Enemy strength increases over time in addition to Kingdom Worth";
		suddenDeathBox.Checked = mWorldOptions.DifficultySettings.IncreaseOverTime;
		suddenDeathBox.CheckedChanged += delegate
		{
			mWorldOptions.DifficultySettings.IncreaseOverTime = suddenDeathBox.Checked;
			if (mWorldOptions.DifficultySettings.Difficulty == GameMode.Custom)
			{
				gameModeBox.Text = "Custom";
			}
		};
		mControlPanel.Add(suddenDeathBox);
		CheckBox goblinTunnelerBox = new CheckBox(Manager);
		goblinTunnelerBox.Init();
		goblinTunnelerBox.Width = 200;
		goblinTunnelerBox.Left = suddenDeathBox.Left;
		goblinTunnelerBox.Top = suddenDeathBox.Top + suddenDeathBox.Height + suddenDeathBox.Margins.Bottom;
		goblinTunnelerBox.Text = "Goblin Tunnels";
		goblinTunnelerBox.ToolTip.Text = "Goblins tunnel into walled in Kingdoms";
		goblinTunnelerBox.Checked = !mWorldOptions.DifficultySettings.DisallowGoblinTunneler;
		goblinTunnelerBox.CheckedChanged += delegate
		{
			mWorldOptions.DifficultySettings.DisallowGoblinTunneler = !goblinTunnelerBox.Checked;
			if (mWorldOptions.DifficultySettings.Difficulty == GameMode.Custom)
			{
				gameModeBox.Text = "Custom";
			}
		};
		mControlPanel.Add(goblinTunnelerBox);
		LoweredPanel loweredPanel = new LoweredPanel(Manager);
		loweredPanel.Init();
		loweredPanel.Anchor = Anchors.All;
		loweredPanel.Left = suddenDeathBox.Left;
		loweredPanel.Top = goblinTunnelerBox.Top + goblinTunnelerBox.Height + goblinTunnelerBox.Margins.Bottom + loweredPanel.Margins.Top;
		loweredPanel.Width = mControlPanel.ClientWidth - loweredPanel.Left - loweredPanel.Margins.Right;
		loweredPanel.AutoScroll = true;
		loweredPanel.HorizontalScrollBarEnabled = false;
		mControlPanel.Add(loweredPanel);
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
			enemyRaceBox.Checked = mWorldOptions.DifficultySettings.IsRaceAllowed(enemyRaceOption.RaceIDs[0]);
			enemyRaceBox.Tag = enemyRaceOption.RaceIDs;
			enemyRaceBox.CheckedChanged += delegate
			{
				List<string> list = enemyRaceBox.Tag as List<string>;
				foreach (string item in list)
				{
					mWorldOptions.DifficultySettings.AllowRace(item, enemyRaceBox.Checked);
				}
				if (mWorldOptions.DifficultySettings.Difficulty == GameMode.Custom)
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
				mWorldOptions.DifficultySettings.SetDifficulty(GameMode.Peaceful);
				break;
			case 1:
				mWorldOptions.DifficultySettings.SetDifficulty(GameMode.Easy);
				break;
			case 2:
				mWorldOptions.DifficultySettings.SetDifficulty(GameMode.Normal);
				break;
			case 3:
				mWorldOptions.DifficultySettings.SetDifficulty(GameMode.Hard);
				break;
			case 4:
				mWorldOptions.DifficultySettings.SetDifficulty(GameMode.SuddenDeath);
				break;
			}
			metalBox.ItemIndex = mWorldOptions.DifficultySettings.MetalDepth;
			metalAmountBox.ItemIndex = mWorldOptions.DifficultySettings.MetalAmount;
			enemyStrengthBar.Value = (int)(mWorldOptions.DifficultySettings.EnemyStrength * 100f - 50f);
			frequencyBar.Value = (int)(mWorldOptions.DifficultySettings.AttackRate * 100f - 50f);
			enemyAmountBar.Value = (int)(mWorldOptions.DifficultySettings.AttackSize * 100f - 50f);
			suddenDeathBox.Checked = mWorldOptions.DifficultySettings.IncreaseOverTime;
			goblinTunnelerBox.Checked = !mWorldOptions.DifficultySettings.DisallowGoblinTunneler;
			for (int i = 0; i < newGameSettings.EnemyRaceOptions.Count; i++)
			{
				mRaceCheckBoxes[i].Checked = mWorldOptions.DifficultySettings.IsRaceAllowed(newGameSettings.EnemyRaceOptions[i].RaceIDs[0]);
			}
		};
		Button button3 = new Button(Manager);
		button3.Init();
		button3.Margins = new Margins(3, 3, 3, 3);
		button3.Top = mControlPanel.ClientHeight - button3.Height - button3.Margins.Bottom;
		button3.Text = "Back";
		button3.Width = 60;
		button3.Left = button3.Margins.Left;
		button3.Click += OnBack;
		mControlPanel.Add(button3);
		Button button4 = new Button(Manager);
		button4.Init();
		button4.Margins = new Margins(3, 3, 3, 3);
		button4.Top = button3.Top;
		button4.Text = "Reset Terrain";
		button4.Width = 150;
		button4.Left = button3.Left + button3.Width + button3.Margins.Right + button4.Margins.Left;
		button4.Click += delegate
		{
			mWorldOptions.ResetTerrainDefaults();
			heightBar.Value = (int)(mWorldOptions.GroundHeight * 100.0);
			groundFrequencyBar.Value = (int)((mWorldOptions.GroundFrequency - 0.125) * 8.0);
			smoothBar.Value = mWorldOptions.GroundOctave;
		};
		mControlPanel.Add(button4);
		Button button5 = new Button(Manager);
		button5.Init();
		button5.Margins = new Margins(3, 3, 3, 3);
		button5.Top = button3.Top;
		button5.Width = 100;
		button5.Left = mControlPanel.ClientWidth - button5.Width - button5.Margins.Right;
		button5.Text = "Generate";
		button5.Click += OnGenerate;
		mControlPanel.Add(button5);
		Button button6 = new Button(Manager);
		button6.Init();
		button6.Margins = new Margins(3, 3, 3, 3);
		button6.Top = button3.Top;
		button6.Width = 100;
		button6.Left = button5.Left - button5.Margins.Left - button6.Width - button6.Margins.Right;
		button6.Text = "Preview";
		button6.ToolTip.Text = "Preview the map at 1/2 scale";
		button6.Click += delegate
		{
			GnomanEmpire.Instance.PreviewMap(mWorldOptions, clear: true, 2);
			GnomanEmpire.Instance.GuiManager.MenuStack.PushWindow(new PreviewGameWindow(GnomanEmpire.Instance.GuiManager.Manager, mWorldOptions));
		};
		mControlPanel.Add(button6);
		loweredPanel.Height = button6.Top - button6.Margins.Top - loweredPanel.Top - loweredPanel.Margins.Bottom;
		GnomanEmpire.Instance.GuiManager.Add(this);
		CenterPanel();
		GnomanEmpire.Instance.Graphics.DeviceReset += Graphics_DeviceReset;
	}

	private List<ModInfo> BuildModInfo()
	{
		List<ModInfo> list = new List<ModInfo>();
		list.Add(new ModInfo("", "None", "", 0uL));
		GnomanEmpire.Instance.SteamManager.GetSubscribedItems();
		foreach (string modFolder in GnomanEmpire.Instance.SteamManager.ModFolders)
		{
			string path = modFolder + "/settings.ini";
			string text = "";
			string description = "";
			if (File.Exists(path))
			{
				ParseSettingsFile(path, out text, out description);
			}
			list.Add(new ModInfo(modFolder, text, description, GetWorkshopIDFromFolder(modFolder)));
		}
		if (!Directory.Exists("Mods"))
		{
			return list;
		}
		string[] directories = Directory.GetDirectories("Mods");
		string[] array = directories;
		foreach (string current in array)
		{
			string path = current + "/settings.ini";
			string text = "";
			string description = "";
			if (File.Exists(path))
			{
				ParseSettingsFile(path, out text, out description);
			}
			list.Add(new ModInfo(current.Replace("Mods/", ""), text, description, 0uL));
		}
		return list;
	}

	private ulong GetWorkshopIDFromFolder(string folder)
	{
		string s = folder.Substring(folder.LastIndexOf('/') + 1);
		if (ulong.TryParse(s, out var result))
		{
			return result;
		}
		return 0uL;
	}

	private void ParseSettingsFile(string path, out string name, out string description)
	{
		name = "";
		description = "";
		using StreamReader streamReader = new StreamReader(path);
		while (streamReader.Peek() != -1)
		{
			string[] array = streamReader.ReadLine().Split(new char[1] { '=' }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length == 0)
			{
				continue;
			}
			switch (array[0].Trim())
			{
			case "Name":
				if (array.Length > 1)
				{
					string[] array2 = array[1].Split(new char[1] { '"' }, StringSplitOptions.RemoveEmptyEntries);
					if (array2.Length > 0)
					{
						name = array2[0].Trim();
					}
				}
				break;
			case "Description":
				if (array.Length > 1)
				{
					string[] array2 = array[1].Split(new char[1] { '"' }, StringSplitOptions.RemoveEmptyEntries);
					if (array2.Length > 0)
					{
						description = array2[0].Trim();
					}
				}
				break;
			}
		}
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		if (disposing)
		{
			GnomanEmpire.Instance.Graphics.DeviceReset -= Graphics_DeviceReset;
		}
	}

	private void CenterPanel()
	{
#if ANDROID
		int width = Math.Min(Manager.TargetWidth - 8, 420);
		int height = Math.Max(120, Manager.TargetHeight - 12);
		mControlPanel.Width = width;
		mControlPanel.Height = height;
		mControlPanel.Left = (Manager.TargetWidth - width) / 2;
		mControlPanel.Top = 6;
		mControlPanel.AutoScroll = true;
		mControlPanel.HorizontalScrollBarEnabled = false;
		MobileLayout.Reflow(mControlPanel);
#else
		mControlPanel.Left = (Width - mControlPanel.Width) / 2;
		mControlPanel.Top = (Height - mControlPanel.Height) / 2;
#endif
	}

	private void Graphics_DeviceReset(object sender, System.EventArgs e)
	{
		Width = Manager.ScreenWidth;
		Height = Manager.ScreenHeight;
		CenterPanel();
	}

	private void OnGenerate(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		GnomanEmpire.Instance.GuiManager.MenuStack.Clear();
		GnomanEmpire.Instance.StartNewGame(mWorldOptions);
	}

	private void OnBack(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		GnomanEmpire.Instance.GuiManager.MenuStack.PopWindow();
	}
}
