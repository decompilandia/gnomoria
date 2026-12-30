using System;
using System.Collections.Generic;
using Game.GUI.Controls;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class NewGameWindow : Panel
{
	private Panel mControlPanel;

	private CreateWorldOptions mWorldOptions;

	public NewGameWindow(Manager manager)
		: base(manager)
	{
		Init();
		Width = Manager.TargetWidth;
		Height = Manager.TargetHeight;
		Color = Color.Transparent;
#if ANDROID
		BuildMobile(manager);
#else
		mControlPanel = new RaisedPanel(Manager);
		mControlPanel.Width = 400;
		mControlPanel.Height = 0;
		Add(mControlPanel);
		mWorldOptions = new CreateWorldOptions();
		Label label = CreateLabel("Kingdom Name");
		label.Width = 150;
		mControlPanel.Add(label);
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		List<FactionDef> playerFactions = gameDefs.GetPlayerFactions();
		string languageID = playerFactions[0].LanguageID;
		TextBox factionNameBox = new TextBox(Manager);
		factionNameBox.Init();
		factionNameBox.Left = label.Left + label.Width + label.Margins.Right + factionNameBox.Margins.Left;
		factionNameBox.Top = label.Top;
		factionNameBox.Width = mControlPanel.ClientWidth - factionNameBox.Left;
		factionNameBox.Text = gameDefs.LanguageSettings.RandomFactionName(languageID);
		mWorldOptions.KingdomName = factionNameBox.Text;
		factionNameBox.TextChanged += delegate
		{
			mWorldOptions.KingdomName = factionNameBox.Text;
		};
		mControlPanel.Add(factionNameBox);
		mControlPanel.Height += 10;
		Button button = new Button(Manager);
		button.Init();
		button.Width = 150;
		button.Left = factionNameBox.Left + (factionNameBox.Width - button.Width) / 2;
		button.Top = mControlPanel.Height;
		button.Text = "Randomize Name";
		button.Click += delegate
		{
			factionNameBox.Text = gameDefs.LanguageSettings.RandomFactionName(languageID);
			mWorldOptions.KingdomName = factionNameBox.Text;
		};
		mControlPanel.Add(button);
		mControlPanel.Height += button.Height + 12;
		Label label2 = CreateLabel("Kingdom Size");
		label2.Width = 150;
		mControlPanel.Add(label2);
		ComboBox sizeBox = new ComboBox(Manager);
		sizeBox.Init();
		sizeBox.Left = label2.Left + label2.Width + label2.Margins.Right + sizeBox.Margins.Left;
		sizeBox.Width = mControlPanel.ClientWidth - sizeBox.Left - sizeBox.Margins.Right;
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
		sizeBox.ItemIndex = 2;
		mControlPanel.Add(sizeBox);
		Label label3 = CreateLabel("Difficulty");
		label3.Width = 150;
		mControlPanel.Add(label3);
		ComboBox gameModeBox = new ComboBox(Manager);
		gameModeBox.Init();
		gameModeBox.Left = label3.Left + label3.Width + label3.Margins.Right + gameModeBox.Margins.Left;
		gameModeBox.Width = mControlPanel.ClientWidth - gameModeBox.Left - gameModeBox.Margins.Right;
		gameModeBox.Top = label3.Top;
		gameModeBox.Items.AddRange(new string[5] { "Peaceful", "Easy", "Normal", "Hard", "Sudden Death" });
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
		};
		gameModeBox.ItemIndex = 2;
		mControlPanel.Add(gameModeBox);
		mControlPanel.Height += 10;
		Button button2 = CreateButton("Back");
		button2.Width = 60;
		button2.Left = button2.Margins.Left;
		button2.Click += OnBack;
		mControlPanel.Add(button2);
		Button button3 = new Button(Manager);
		button3.Init();
		button3.Margins = new Margins(3, 3, 3, 3);
		button3.Top = button2.Top;
		button3.Width = 100;
		button3.Left = mControlPanel.ClientWidth - button3.Width - button3.Margins.Right;
		button3.Text = "Generate";
		button3.Click += OnGenerate;
		mControlPanel.Add(button3);
		Button button4 = new Button(Manager);
		button4.Init();
		button4.Width = 150;
		button4.Left = button3.Left - button3.Margins.Left - button4.Width - button4.Margins.Right;
		button4.Top = button2.Top;
		button4.Text = "Advanced Setup";
		Game.GUI.Controls.EventHandler value = delegate
		{
			GnomanEmpire.Instance.GuiManager.MenuStack.PushWindow(new AdvancedSetupWindow(GnomanEmpire.Instance.GuiManager.Manager, mWorldOptions));
		};
		button4.Click += value;
		mControlPanel.Add(button4);
		mControlPanel.Height += mControlPanel.ClientMargins.Bottom + button2.Margins.Bottom;
		GnomanEmpire.Instance.GuiManager.Add(this);
		CenterPanel();
		GnomanEmpire.Instance.Graphics.DeviceReset += Graphics_DeviceReset;
		base.VisibleChanged += delegate
		{
			if (Visible)
			{
				factionNameBox.Text = mWorldOptions.KingdomName;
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
			}
		};
#endif
	}

#if ANDROID
	private Label MobileLabel(string text, int x, int y, int width, ref int nextY)
	{
		Label label = new Label(Manager);
		label.Init();
		label.Left = x;
		label.Top = y;
		label.Width = width;
		label.Height = 26;
		label.Text = text;
		label.Margins = new Margins(0, 0, 0, 0);
		mControlPanel.Add(label);
		nextY = y + label.Height + 4;
		return label;
	}

	private void BuildMobile(Manager manager)
	{
		mControlPanel = new RaisedPanel(Manager);
		mControlPanel.Init();
		mControlPanel.Width = Math.Min(Manager.TargetWidth - 8, 420);
		mControlPanel.Height = Manager.TargetHeight - 12;
		mControlPanel.AutoScroll = true;
		mControlPanel.HorizontalScrollBarEnabled = false;
		mControlPanel.VerticalScrollBarShow = false;
		Add(mControlPanel);
		mWorldOptions = new CreateWorldOptions();
		int x = 4;
		int width = Math.Max(120, mControlPanel.ClientWidth - 24);
		int y = 4;
		MobileLabel("Kingdom Name", x, y, width, ref y);
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		List<FactionDef> playerFactions = gameDefs.GetPlayerFactions();
		string languageID = playerFactions[0].LanguageID;
		TextBox factionNameBox = new TextBox(Manager);
		factionNameBox.Init();
		factionNameBox.Left = x;
		factionNameBox.Top = y;
		factionNameBox.Width = width;
		factionNameBox.Height = 36;
		factionNameBox.Text = gameDefs.LanguageSettings.RandomFactionName(languageID);
		mWorldOptions.KingdomName = factionNameBox.Text;
		factionNameBox.TextChanged += delegate
		{
			mWorldOptions.KingdomName = factionNameBox.Text;
		};
		mControlPanel.Add(factionNameBox);
		y += factionNameBox.Height + 8;
		Button button = new Button(Manager);
		button.Init();
		button.Left = x;
		button.Top = y;
		button.Width = width;
		button.Height = 38;
		button.Margins = new Margins(0, 0, 0, 0);
		button.Text = "Randomize Name";
		button.Click += delegate
		{
			factionNameBox.Text = gameDefs.LanguageSettings.RandomFactionName(languageID);
			mWorldOptions.KingdomName = factionNameBox.Text;
		};
		mControlPanel.Add(button);
		y += button.Height + 14;
		MobileLabel("Kingdom Size", x, y, width, ref y);
		ComboBox sizeBox = new ComboBox(Manager);
		sizeBox.Init();
		sizeBox.Left = x;
		sizeBox.Top = y;
		sizeBox.Width = width;
		sizeBox.Height = 36;
		sizeBox.Margins = new Margins(0, 0, 0, 0);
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
		sizeBox.ItemIndex = 2;
		mControlPanel.Add(sizeBox);
		y += sizeBox.Height + 14;
		MobileLabel("Difficulty", x, y, width, ref y);
		ComboBox gameModeBox = new ComboBox(Manager);
		gameModeBox.Init();
		gameModeBox.Left = x;
		gameModeBox.Top = y;
		gameModeBox.Width = width;
		gameModeBox.Height = 36;
		gameModeBox.Margins = new Margins(0, 0, 0, 0);
		gameModeBox.Items.AddRange(new string[5] { "Peaceful", "Easy", "Normal", "Hard", "Sudden Death" });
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
		};
		gameModeBox.ItemIndex = 2;
		mControlPanel.Add(gameModeBox);
		y += gameModeBox.Height + 18;
		Button button3 = new Button(Manager);
		button3.Init();
		button3.Left = x;
		button3.Top = y;
		button3.Width = width;
		button3.Height = 40;
		button3.Margins = new Margins(0, 0, 0, 0);
		button3.Text = "Generate";
		button3.Click += OnGenerate;
		mControlPanel.Add(button3);
		y += button3.Height + 8;
		Button button4 = new Button(Manager);
		button4.Init();
		button4.Left = x;
		button4.Top = y;
		button4.Width = width;
		button4.Height = 38;
		button4.Margins = new Margins(0, 0, 0, 0);
		button4.Text = "Advanced Setup";
		button4.Click += delegate
		{
			GnomanEmpire.Instance.GuiManager.MenuStack.PushWindow(new AdvancedSetupWindow(GnomanEmpire.Instance.GuiManager.Manager, mWorldOptions));
		};
		mControlPanel.Add(button4);
		y += button4.Height + 8;
		Button button2 = new Button(Manager);
		button2.Init();
		button2.Left = x;
		button2.Top = y;
		button2.Width = width;
		button2.Height = 38;
		button2.Margins = new Margins(0, 0, 0, 0);
		button2.Text = "Back";
		button2.Click += OnBack;
		mControlPanel.Add(button2);
		y += button2.Height + 8;
		mControlPanel.Height = Math.Min(y, Manager.TargetHeight - 12);
		GnomanEmpire.Instance.GuiManager.Add(this);
		CenterPanel();
		GnomanEmpire.Instance.Graphics.DeviceReset += Graphics_DeviceReset;
		base.VisibleChanged += delegate
		{
			if (Visible)
			{
				factionNameBox.Text = mWorldOptions.KingdomName;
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
			}
		};
		mControlPanel.RefreshScrolling();
	}
#endif

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		if (disposing)
		{
			GnomanEmpire.Instance.Graphics.DeviceReset -= Graphics_DeviceReset;
			mControlPanel = null;
		}
	}

	private Button CreateButton(string text)
	{
		Button button = new Button(Manager);
		button.Init();
		button.Top = mControlPanel.Height;
		button.Width = mControlPanel.Width;
		button.Margins = new Margins(3, 3, 3, 3);
		button.Text = text;
		mControlPanel.Height += button.Height + 6;
		return button;
	}

	private Label CreateLabel(string text)
	{
		Label label = new Label(Manager);
		label.Init();
		label.Margins = new Margins(3, 3, 3, 3);
		label.Top = mControlPanel.Height + label.Margins.Top;
		label.Left = label.Margins.Left;
		label.Width = mControlPanel.Width;
		label.Text = text;
		mControlPanel.Height += label.Height + label.Margins.Bottom;
		return label;
	}

	private void CenterPanel()
	{
#if ANDROID
		mControlPanel.Width = Math.Min(Manager.TargetWidth - 8, 420);
		mControlPanel.Height = Math.Min(mControlPanel.Height, Manager.TargetHeight - 12);
		mControlPanel.Left = (Width - mControlPanel.Width) / 2;
		mControlPanel.Top = (Height - mControlPanel.Height) / 2;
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
