using System;
using System.Threading.Tasks;
using Game.GUI.Controls;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class PauseMenu : Panel
{
	private Panel mButtonPanel;

	private SavingMenu mSavingMenu;

	private Task mTask;

	private bool mExitToMainMenu;

	public bool IsSaving => mSavingMenu != null;

	public PauseMenu(Manager manager)
		: base(manager)
	{
		Init();
		Width = Manager.ScreenWidth;
		Height = Manager.ScreenHeight;
		Anchor = Anchors.All;
		Color = Color.Transparent;
		mSavingMenu = null;
		mTask = null;
		mExitToMainMenu = true;
		GnomanEmpire.Instance.World.Paused.Value = true;
		mButtonPanel = new Panel(Manager);
		mButtonPanel.Init();
		mButtonPanel.Anchor = Anchors.None;
		mButtonPanel.Color = Color.Transparent;
		mButtonPanel.Passive = true;
		mButtonPanel.CanFocus = false;
		Add(mButtonPanel);
		Button button = new Button(Manager);
		button.Init();
		button.Width = 200;
		button.Text = "Resume";
		button.Click += delegate
		{
			if (GnomanEmpire.Instance.GuiManager.MenuStack is InGameHUD inGameHUD)
			{
				inGameHUD.TogglePauseMenu();
			}
		};
		mButtonPanel.Add(button);
		Button button2 = new Button(Manager);
		button2.Init();
		button2.Width = 200;
		button2.Top = button.Top + button.Height + button.Margins.Bottom + button2.Margins.Top;
		button2.Text = "Options";
		button2.Click += delegate
		{
			GnomanEmpire.Instance.GuiManager.MenuStack.PushWindow(new OptionsMenu(Manager));
		};
		mButtonPanel.Add(button2);
		Button button3 = new Button(Manager);
		button3.Init();
		button3.Width = 200;
		button3.Top = button2.Top + button2.Height + button2.Margins.Bottom + button3.Margins.Top;
		button3.Text = "Import/Export";
		button3.Click += delegate
		{
			GnomanEmpire.Instance.GuiManager.MenuStack.PushWindow(new ImportExportMenu(Manager));
		};
		mButtonPanel.Add(button3);
		int num = button3.Top + button3.Height + button3.Margins.Bottom;
		if (!GnomanEmpire.Instance.IsGameOver())
		{
			Button button4 = new Button(Manager);
			button4.Init();
			button4.Width = 200;
			button4.Top = num + button4.Margins.Top;
			num += button4.Height + button4.Margins.Bottom;
			button4.Text = "Save";
			button4.Click += delegate
			{
				mExitToMainMenu = false;
				mSavingMenu = new SavingMenu(GnomanEmpire.Instance.GuiManager.Manager);
				GnomanEmpire.Instance.GuiManager.HUD.PushWindow(mSavingMenu);
				mTask = GnomanEmpire.Instance.SaveGame();
			};
			mButtonPanel.Add(button4);
		}
		Button button5 = new Button(Manager);
		button5.Init();
		button5.Width = 200;
		button5.Top = num + button5.Margins.Top;
		button5.Text = (GnomanEmpire.Instance.IsGameOver() ? "Exit" : "Save and Exit");
		button5.Click += delegate
		{
			if (GnomanEmpire.Instance.IsGameOver())
			{
				GnomanEmpire.Instance.MoveToMainMenu();
			}
			else
			{
				mSavingMenu = new SavingMenu(GnomanEmpire.Instance.GuiManager.Manager);
				GnomanEmpire.Instance.GuiManager.HUD.PushWindow(mSavingMenu);
				mTask = GnomanEmpire.Instance.SaveGame();
			}
		};
		mButtonPanel.Add(button5);
		mButtonPanel.Width = 200;
		mButtonPanel.Height = button5.Top + button5.Height;
#if ANDROID
		MobileLayout.StackButtons(mButtonPanel, Math.Min(Manager.TargetWidth - 32, 260), 40, 8);
#endif
		Center();
		GnomanEmpire.Instance.GuiManager.Add(this);
		GnomanEmpire.Instance.Graphics.DeviceReset += Graphics_DeviceReset;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			GnomanEmpire.Instance.Graphics.DeviceReset -= Graphics_DeviceReset;
		}
		mSavingMenu = null;
		base.Dispose(disposing);
	}

	private void Center()
	{
		Width = Manager.ScreenWidth;
		Height = Manager.ScreenHeight;
		mButtonPanel.Left = (Width - mButtonPanel.Width) / 2;
		mButtonPanel.Top = (Height - mButtonPanel.Height) / 2;
	}

	private void Graphics_DeviceReset(object sender, System.EventArgs e)
	{
		Center();
	}

	protected internal override void Update(GameTime gameTime)
	{
		base.Update(gameTime);
		if (mTask != null && mTask.IsCompleted)
		{
			GnomanEmpire.Instance.GuiManager.HUD.PopWindow();
			mSavingMenu = null;
			mTask = null;
			if (mExitToMainMenu)
			{
				GnomanEmpire.Instance.MoveToMainMenu();
			}
			mExitToMainMenu = true;
		}
	}
}
