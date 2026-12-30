using System;
using System.Collections.Generic;
using System.Globalization;
using Game.GUI.Controls;
using GameLibrary;
using Microsoft.Xna.Framework;
#if ANDROID
using Microsoft.Xna.Framework.Input.Touch;
#endif

namespace Game.GUI;

/// <summary>
/// Android-only touch QoL layer: thumb buttons for actions that are keyboard-only
/// on desktop (z-level, pause, speed, save, center on gnome, cancel/back) plus
/// tap-and-hold context menu as the right-click equivalent. Instantiated from
/// InGameHUD under #if ANDROID; desktop behavior is untouched.
/// </summary>
public class TouchOverlay : Panel
{
	// Logical pixels. Android UI scale is calibrated so 32 logical px == 7 mm
	// (AndroidDisplay.UIScale = dpi * 7 / (25.4 * 32)); 44 logical px is ~9.6 mm.
	private const int ButtonHeight = 44;

	private const int ButtonWidth = 48;

	private const int LeftButtonWidth = 56;

	private const int Gap = 6;

	private const int Edge = 8;

	private const byte ButtonAlpha = 170;

#if ANDROID
	private const double LongPressMs = 500.0;

	private const float LongPressSlopLogical = 14f;
#endif

	private Button mCenterButton;

	private Button mZUpButton;

	private Button mZDownButton;

	private Button mSaveButton;

	private Button mCancelButton;

	private int mLastWidth = -1;

	private int mLastHeight = -1;

	private int mLastActionTop = -1;

	private bool mLastActionVisible;

	private bool mLastGameOver;

#if ANDROID
	private RightClickMenu mTouchContextMenu;

	private int mLongPressTouchId = -1;

	private Vector2 mLongPressStartPos;

	private double mLongPressStartMs;

	private bool mLongPressFired;

	private bool mLongPressBlocked;
#endif

	public TouchOverlay(Manager manager)
		: base(manager)
	{
		Init();
		Color = Color.Transparent;
		Passive = true;
		CanFocus = false;
		Anchor = Anchors.All;
		Left = 0;
		Top = 0;
		Width = Manager.TargetWidth;
		Height = Manager.TargetHeight;
		mCenterButton = CreateButton("Center", OnCenter);
		mZUpButton = CreateButton("Z+", OnZUp);
		mZDownButton = CreateButton("Z-", OnZDown);
		mSaveButton = CreateButton("Save", OnSave);
		mCancelButton = CreateButton("Cancel", OnCancel);
		mZUpButton.Alpha = 195;
		mZDownButton.Alpha = 195;
		Reposition(force: true);
	}

	private Button CreateButton(string text, Game.GUI.Controls.EventHandler onClick)
	{
		Button button = new Button(Manager);
		button.Init();
		button.Text = text;
		button.Width = ButtonWidth;
		button.Height = ButtonHeight;
		button.Alpha = ButtonAlpha;
		button.CanFocus = false;
		button.Margins = new Margins(0, 0, 0, 0);
		button.Click += onClick;
		Add(button);
		return button;
	}

	/// <summary>Column center: first player gnome, falling back to the map center.</summary>
	private void OnCenter(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		GnomanEmpire game = GnomanEmpire.Instance;
		Camera camera = game.Camera;
		Map map = game.Map;
		if (camera == null || map == null)
		{
			return;
		}
		Character target = null;
		Faction faction = game.World?.AIDirector?.PlayerFaction;
		if (faction != null)
		{
			foreach (KeyValuePair<uint, Character> member in faction.Members)
			{
				if (member.Value != null && !member.Value.IsOffMap)
				{
					target = member.Value;
					break;
				}
			}
		}
		if (target != null)
		{
			camera.MoveTo(target.Position);
		}
		else
		{
			camera.MoveTo(new Vector3(map.mMapWidth / 2, map.mMapHeight / 2, camera.Level.Value));
		}
	}

	private void OnZUp(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		ChangeLevel(-1);
	}

	private void OnZDown(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		ChangeLevel(1);
	}

	private static void ChangeLevel(int delta)
	{
		Camera camera = GnomanEmpire.Instance.Camera;
		Map map = GnomanEmpire.Instance.Map;
		if (camera == null || map == null)
		{
			return;
		}
		camera.FollowTarget = null;
		int max = Math.Max(0, map.mMapDepth - 1);
		camera.Level.Value = Math.Max(0, Math.Min(max, camera.Level.Value + delta));
	}

	private void OnSave(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		InGameHUD hud = GnomanEmpire.Instance.GuiManager?.HUD;
		if (hud == null || GnomanEmpire.Instance.IsGameOver() || GnomanEmpire.Instance.IsDemoOver())
		{
			return;
		}
		if (hud.IsHUDActive)
		{
			hud.SaveGame();
		}
	}

	/// <summary>
	/// Right-click / Escape / Back equivalent: cancel active tool, clear a live
	/// selection, else open the pause menu (ESC behavior).
	/// </summary>
	private void OnCancel(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		GnomanEmpire game = GnomanEmpire.Instance;
		InGameHUD hud = game.GuiManager?.HUD;
		if (hud == null)
		{
			return;
		}
		if (hud.ActiveWindow != null)
		{
			hud.CloseWindow();
			return;
		}
		TileSelectionManager selection = game.Region?.TileSelectionManager;
		if (selection != null && selection.NextJob != JobType.Invalid)
		{
			// First call clears a live selection, second cancels the tool itself.
			selection.ClearOrCancel();
			if (selection.NextJob != JobType.Invalid)
			{
				selection.ClearOrCancel();
			}
			return;
		}
		if (hud.IsHUDActive)
		{
			hud.TogglePauseMenu();
		}
	}

	private void Reposition(bool force)
	{
		int width = Manager.TargetWidth;
		int height = Manager.TargetHeight;
		InGameHUD hud = GnomanEmpire.Instance.GuiManager?.HUD;
		ActionPanel actionPanel = hud?.HUD?.ActionPanel;
		bool actionVisible = actionPanel != null && actionPanel.Visible;
		int actionTop = actionVisible ? actionPanel.Top : height;
		bool gameOver = GnomanEmpire.Instance.IsGameOver() || GnomanEmpire.Instance.IsDemoOver();
		if (!force && width == mLastWidth && height == mLastHeight && actionTop == mLastActionTop && actionVisible == mLastActionVisible && gameOver == mLastGameOver)
		{
			return;
		}
		mLastWidth = width;
		mLastHeight = height;
		mLastActionTop = actionTop;
		mLastActionVisible = actionVisible;
		mLastGameOver = gameOver;
		Width = width;
		Height = height;
		Left = 0;
		Top = 0;
		int leftX = Edge;
		int rightX = width - Edge - ButtonWidth;
		int bottom = Math.Min(height - Edge, actionTop - Gap - 4);
		int leftStackHeight = 36 + Gap + 38 + Gap + 34;
		int leftTop = Math.Max(Edge, bottom - leftStackHeight);
		Place(mCancelButton, leftX, leftTop, LeftButtonWidth, 36);
		Place(mCenterButton, leftX, leftTop + 36 + Gap, LeftButtonWidth, 38);
		Place(mSaveButton, leftX, leftTop + 36 + Gap + 38 + Gap, LeftButtonWidth, 34);
		int rightStackHeight = ButtonHeight * 2 + Gap;
		int rightTop = Math.Max(Edge, bottom - rightStackHeight);
		Place(mZUpButton, rightX, rightTop, ButtonWidth, ButtonHeight);
		Place(mZDownButton, rightX, rightTop + ButtonHeight + Gap, ButtonWidth, ButtonHeight);
	}

	private static void Place(Button button, int left, int top, int width, int height)
	{
		button.Left = left;
		button.Top = top;
		button.Width = width;
		button.Height = height;
		button.Visible = true;
	}

	protected internal override void Update(GameTime gameTime)
	{
		base.Update(gameTime);
		InGameHUD hud = GnomanEmpire.Instance.GuiManager?.HUD;
		if (hud == null)
		{
			Visible = false;
			return;
		}
		bool inGame = hud.IsHUDActive && hud.ActiveWindow == null && !GnomanEmpire.Instance.IsGameOver() && !GnomanEmpire.Instance.IsDemoOver();
		Visible = inGame;
		if (!inGame)
		{
#if ANDROID
			ResetLongPress();
#endif
			return;
		}
		Reposition(force: false);
#if ANDROID
		UpdateLongPress(gameTime);
#endif
	}

#if ANDROID
	/// <summary>
	/// Tap-and-hold on the map (no active tool, not over GUI) opens the same
	/// context menu as a right-click. Reads TouchPanel directly so MouseHelper
	/// stays untouched; RightClickMenu.Show sets RightClickMenuWasVisible so the
	/// synthetic release does not also open the tile info window.
	/// </summary>
	private void UpdateLongPress(GameTime gameTime)
	{
		if (XnaInput.MouseHelper.MultiTouchActive)
		{
			ResetLongPress();
			return;
		}
		TouchCollection touches = TouchPanel.GetState();
		if (touches.Count != 1)
		{
			ResetLongPress();
			return;
		}
		TouchLocation touch = touches[0];
		if (touch.State == TouchLocationState.Released || touch.State == TouchLocationState.Invalid)
		{
			ResetLongPress();
			return;
		}
		if (mLongPressTouchId != touch.Id)
		{
			ResetLongPress();
			TileSelectionManager selection = GnomanEmpire.Instance.Region?.TileSelectionManager;
			if (GnomanEmpire.Instance.GuiManager.MouseOver || selection == null || selection.NextJob != JobType.Invalid)
			{
				mLongPressBlocked = true;
				mLongPressTouchId = touch.Id;
				return;
			}
			mLongPressTouchId = touch.Id;
			mLongPressStartPos = touch.Position;
			mLongPressStartMs = gameTime.TotalGameTime.TotalMilliseconds;
			return;
		}
		if (mLongPressBlocked || mLongPressFired)
		{
			return;
		}
		if (GnomanEmpire.Instance.GuiManager.MouseOver)
		{
			mLongPressBlocked = true;
			return;
		}
		float slop = GetLongPressSlop();
		if (Vector2.DistanceSquared(touch.Position, mLongPressStartPos) > slop * slop)
		{
			mLongPressBlocked = true;
			return;
		}
		if (gameTime.TotalGameTime.TotalMilliseconds - mLongPressStartMs < LongPressMs)
		{
			return;
		}
		mLongPressFired = true;
		Vector2 position = ToLogical(InputMousePosition());
		System.Console.WriteLine($"[touch] long-press context menu at ({position.X:0},{position.Y:0})");
		if (mTouchContextMenu == null)
		{
			mTouchContextMenu = new RightClickMenu();
		}
		mTouchContextMenu.Show(position);
	}

	private static Vector2 InputMousePosition()
	{
		return GnomanEmpire.Instance.InputManager.MousePosition;
	}

	private Vector2 ToLogical(Vector2 raw)
	{
		int backBufferWidth = Manager.BackBufferWidth;
		int backBufferHeight = Manager.BackBufferHeight;
		if (backBufferWidth <= 0 || backBufferHeight <= 0)
		{
			return raw;
		}
		return new Vector2(raw.X * (float)Manager.TargetWidth / backBufferWidth, raw.Y * (float)Manager.TargetHeight / backBufferHeight);
	}

	private float GetLongPressSlop()
	{
		float scale = (float)Manager.BackBufferWidth / Math.Max(1, Manager.TargetWidth);
		return Math.Max(24f, LongPressSlopLogical * scale);
	}

	private void ResetLongPress()
	{
		mLongPressTouchId = -1;
		mLongPressFired = false;
		mLongPressBlocked = false;
	}
#endif

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
#if ANDROID
			if (mTouchContextMenu != null)
			{
				mTouchContextMenu.Dispose();
				mTouchContextMenu = null;
			}
#endif
		}
		base.Dispose(disposing);
	}
}
