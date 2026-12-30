using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Common;
using Game.GUI.Controls;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Game.GUI;

public class InGameHUD : MenuStack
{
	private HUD mHUD;

	private PauseMenu mPauseMenu;

	private SavingMenu mSavingMenu;

	private Panel mPausedPanel;

	private Task mTask;

	private bool mSaveWhenReady;

	private List<Window> mActiveWindow;

	private bool mLastPauseState;

	public HUD HUD => mHUD;

	public Window ActiveWindow
	{
		get
		{
			if (mActiveWindow.Count > 0)
			{
				return mActiveWindow[mActiveWindow.Count - 1];
			}
			return null;
		}
	}

	public bool IsHUDActive => mHUD == PeekTop();

	public InGameHUD()
	{
		mHUD = new HUD(GnomanEmpire.Instance.GuiManager.Manager);
		mPauseMenu = null;
		mSavingMenu = null;
		PushWindow(mHUD);
#if ANDROID
		mHUD.Add(new TouchOverlay(GnomanEmpire.Instance.GuiManager.Manager));
#endif
		mActiveWindow = new List<Window>();
		mTask = null;
		mSaveWhenReady = false;
		GnomanEmpire.Instance.World.Paused.Changed += OnPauseChanged;
		GnomanEmpire.Instance.Graphics.DeviceReset += Graphics_DeviceReset;
	}

	public override void Clear()
	{
		GnomanEmpire.Instance.World.Paused.Changed -= OnPauseChanged;
		GnomanEmpire.Instance.Graphics.DeviceReset -= Graphics_DeviceReset;
		base.Clear();
	}

	private void Graphics_DeviceReset(object sender, System.EventArgs e)
	{
#if ANDROID
		Layout();
#endif
		if (mPausedPanel != null)
		{
			mPausedPanel.Width = mPausedPanel.Manager.ScreenWidth;
			mPausedPanel.Height = mPausedPanel.Manager.ScreenHeight;
		}
	}

#if ANDROID
	private void Layout()
	{
		mHUD.Layout();
		foreach (Window window in mActiveWindow)
		{
			window.MinimumWidth = 100;
			window.MinimumHeight = 75;
			window.Width = Math.Min(window.Width, mHUD.Manager.TargetWidth);
			window.Height = Math.Min(window.Height, mHUD.Manager.TargetHeight);
			window.Left = (int)MathHelper.Clamp(window.Left, 0f, Math.Max(0f, mHUD.Manager.TargetWidth - window.OriginWidth));
			window.Top = (int)MathHelper.Clamp(window.Top, 0f, Math.Max(0f, mHUD.Manager.TargetHeight - window.OriginHeight));
		}
	}
#endif

	public override void Update(float dt)
	{
		InputManager inputManager = GnomanEmpire.Instance.InputManager;
		if (mSavingMenu == null)
		{
			if (inputManager.IsPressed(Keys.Escape))
			{
				if (ActiveWindow != null)
				{
					CloseWindow();
				}
				else
				{
					TogglePauseMenu();
				}
			}
			else if (mSaveWhenReady || inputManager.IsActionFired(KeyboardActions.QuickSave))
			{
				mSaveWhenReady = false;
				SaveGame();
			}
		}
		else if (mTask.IsCompleted)
		{
			ToggleSaveMenu();
			mTask = null;
			if (GnomanEmpire.Instance.IsGameOver())
			{
				ShowWindow(new GameOverWindow(GnomanEmpire.Instance.GuiManager.Manager));
			}
		}
		mHUD.Update(dt);
		base.Update(dt);
	}

	public void TogglePauseMenu()
	{
		if (mPauseMenu == null)
		{
			CreatePausePanel();
			mPauseMenu = new PauseMenu(GnomanEmpire.Instance.GuiManager.Manager);
			PushWindow(mPauseMenu);
		}
		else if (!mPauseMenu.IsSaving)
		{
			if (mPauseMenu == PeekTop())
			{
				RemovePausePanel();
				mPauseMenu = null;
			}
			PopWindow();
			mHUD.ActionPanel.UpdateHotKeyText();
			mHUD.ActionPanel.Visible = GnomanEmpire.Instance.Settings.ShowActionBar;
		}
	}

	public void ToggleSaveMenu()
	{
		if (mSavingMenu == null)
		{
			CreatePausePanel();
			mSavingMenu = new SavingMenu(GnomanEmpire.Instance.GuiManager.Manager);
			PushWindow(mSavingMenu);
			return;
		}
		if (mSavingMenu == PeekTop())
		{
			RemovePausePanel();
			mSavingMenu = null;
		}
		PopWindow();
	}

	private void CreatePausePanel()
	{
		mPausedPanel = new Panel(GnomanEmpire.Instance.GuiManager.Manager);
		mPausedPanel.Init();
		mPausedPanel.Width = mPausedPanel.Manager.ScreenWidth;
		mPausedPanel.Height = mPausedPanel.Manager.ScreenHeight;
		mPausedPanel.Anchor = Anchors.All;
		mPausedPanel.Color = new Color(0.15f, 0.15f, 0.15f, 0.75f);
		GnomanEmpire.Instance.GuiManager.Add(mPausedPanel);
	}

	private void RemovePausePanel()
	{
		GnomanEmpire.Instance.GuiManager.Remove(mPausedPanel);
		mPausedPanel = null;
	}

	public void AddNotification(Notification notification)
	{
		mHUD.Notification.AddNotification(notification);
	}

	public void ShowWindow(Window window, bool pause = true)
	{
#if ANDROID
		if (window != null)
		{
			Manager manager = window.Manager;
			window.MinimumWidth = 100;
			window.MinimumHeight = 75;
			window.Width = Math.Min(window.Width, manager.TargetWidth);
			window.Height = Math.Min(window.Height, manager.TargetHeight);
			window.Left = (int)MathHelper.Clamp(window.Left, 0f, Math.Max(0f, manager.TargetWidth - window.OriginWidth));
			window.Top = (int)MathHelper.Clamp(window.Top, 0f, Math.Max(0f, manager.TargetHeight - window.OriginHeight));
		}
#endif
		Window activeWindow = ActiveWindow;
		if (activeWindow != null)
		{
			activeWindow.Closing -= ActiveWindow_Closing;
			activeWindow.Hide();
		}
		mActiveWindow.Add(window);
		if (window != null)
		{
			window.Show();
			window.Closing += ActiveWindow_Closing;
		}
		if (mActiveWindow.Count == 1)
		{
			mLastPauseState = GnomanEmpire.Instance.World.Paused;
		}
		if (pause)
		{
			GnomanEmpire.Instance.World.Paused.Value = true;
		}
	}

	public void CloseWindow()
	{
		ActiveWindow?.Close();
	}

	public void PopActiveWindow()
	{
		Window activeWindow = ActiveWindow;
		if (activeWindow == null)
		{
			return;
		}
		if (mActiveWindow.Count > 1)
		{
			activeWindow.Closing -= ActiveWindow_Closing;
		}
		activeWindow.Close();
		activeWindow.Dispose();
		if (mActiveWindow.Count == 0)
		{
			return;
		}
		mActiveWindow.RemoveAt(mActiveWindow.Count - 1);
		Window activeWindow2 = ActiveWindow;
		if (activeWindow2 != null)
		{
			activeWindow2.Closing += ActiveWindow_Closing;
			activeWindow2.Show();
			activeWindow2.Focused = true;
			if (activeWindow2 is TabbedWindow)
			{
				(activeWindow2 as TabbedWindow).OnActivate();
			}
		}
	}

	public void OnPauseChanged(object e, GamePropertyEventArgs<bool> args)
	{
		if (!GnomanEmpire.Instance.World.Paused)
		{
			CloseWindow();
		}
	}

	public void SaveFallenKingdom()
	{
		GameOver();
		ToggleSaveMenu();
		mTask = GnomanEmpire.Instance.SaveGame(fallenKingdom: true);
	}

	public void SaveWhenReady()
	{
		mSaveWhenReady = true;
	}

	public void SaveGame()
	{
		ToggleSaveMenu();
		mTask = GnomanEmpire.Instance.SaveGame();
	}

	public void GameOver()
	{
		mHUD.GameOver();
	}

	private void ActiveWindow_Closing(object sender, WindowClosingEventArgs eventArgs)
	{
		if (ActiveWindow != null)
		{
			GnomanEmpire.Instance.World.Paused.Value = mLastPauseState;
		}
		WindowClosingEventHandler value = ActiveWindow_Closing;
		foreach (Window item in mActiveWindow)
		{
			item.Closing -= value;
			item.Close();
			item.Dispose();
		}
		mActiveWindow.Clear();
	}
}
