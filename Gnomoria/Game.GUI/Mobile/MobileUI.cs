#if ANDROID
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using Game.Common;
using Game.GUI.Controls;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input.Touch;

namespace Game.GUI.Mobile;

/// <summary>
/// Android presentation layer. Draws the mobile UI directly to the backbuffer
/// and reads TouchPanel itself; all desktop windows stay dormant on Android.
/// </summary>
public sealed class MobileUI
{
	private enum Mode
	{
		MainMenu,
		InGame,
		Loading
	}

	private enum SheetKind
	{
		None,
		Tools,
		Tile,
		Actions,
		Character,
		Item,
		StockItem,
		Picker
	}

	private sealed class MenuState
	{
		public string Title;

		public List<MobileAction> Actions;

		public bool AtRoot;
	}

	private static MobileUI sInstance;

	public static MobileUI Instance => sInstance;

	public static Action<string, Action<string>> TextInputHandler;

	private GnomanEmpire mGame;

	private MobileCanvas mCanvas;

	private Texture2D mLogo;

	private Texture2D mActionAtlas;

	private readonly List<MobilePage> mPages = new List<MobilePage>();

	private readonly Dictionary<string, float> mPageScroll = new Dictionary<string, float>();

	private readonly List<MobileCanvas.ScrollZone> mDragZones = new List<MobileCanvas.ScrollZone>();

	private Mode mMode = Mode.MainMenu;

	private bool mPrevPaused;

	private string mLoadingText = "Loading";

	private bool mGameOverShown;

	private float mNow;

	private string mToast;

	private float mToastUntil;

	private Notification mLastNotification;

	private Task mPendingExit;

	// sheet state
	private SheetKind mSheet;

	private int mToolCategory;

	private Vector3 mTilePos;

	private Character mSheetCharacter;

	private Item mSheetItem;

	private string mStockItemID;

	private string mPickerTitle;

	private string[] mPickerOptions;

	private int mPickerSelected;

	private Action<int> mPickerPick;

	private MenuState mMenu;

	private readonly Stack<MenuState> mMenuHistory = new Stack<MenuState>();

	private float mSheetScroll;

	private float mSheetDrag;

	private Rectangle mSheetPanelRect;

	private Rectangle mSheetHeaderRect;

	private Rectangle mSheetContentRect;

	private bool mSheetDragTouch;

	private float mSheetDragStartY;

	private const int TopH = 40;

	private const int TabsH = 46;

	private const int DockH = 56;

	private const int ActiveBarH = 46;

	private const int HeaderH = 54;

	private const int SheetPad = 10;

	private const int RowGap = 6;

	private const int TouchSlop = 12;

	private const double LongPressMs = 500.0;

	// touch tracking
	private int mTouchId = -1;

	private bool mTouchOnUi;

	private Vector2 mTouchStart;

	private Vector2 mTouchLast;

	private float mTouchStartMs;

	private bool mTouchMoved;

	private bool mLongFired;

	private string mDragZoneId;

	private float mDragStartY;

	private float mDragStartScroll;

	private float mDragMaxScroll;

	// last canvas hits/zones for drag start
	private List<MobileCanvas.HitRegion> mLastHits = new List<MobileCanvas.HitRegion>();

	private List<MobileCanvas.ScrollZone> mLastZones = new List<MobileCanvas.ScrollZone>();

	private MobileUI(GnomanEmpire game)
	{
		mGame = game;
	}

	public static void Install(GnomanEmpire game)
	{
		if (sInstance == null)
		{
			sInstance = new MobileUI(game);
			XnaInput.MouseHelper.TouchFilter = delegate(Vector2 raw)
			{
				return sInstance != null && sInstance.ShouldBlockTouch(raw);
			};
			sInstance.ShowMainMenu();
		}
	}

	public static void OnGuiReset()
	{
		if (sInstance == null)
		{
			return;
		}
		sInstance.ResetGraphics();
		sInstance.mMode = Mode.MainMenu;
		sInstance.mPages.Clear();
		sInstance.mPageScroll.Clear();
		sInstance.CloseSheet();
		sInstance.mGameOverShown = false;
	}

	public static bool HandleBackButton()
	{
		if (sInstance == null)
		{
			return false;
		}
		return sInstance.OnBackPressed();
	}

	private void ResetGraphics()
	{
		if (mCanvas != null)
		{
			mCanvas.Dispose();
			mCanvas = null;
		}
		mLogo = null;
		mActionAtlas = null;
		mLastHits.Clear();
		mLastZones.Clear();
	}

	private void EnsureResources()
	{
		if (mCanvas == null)
		{
			Manager manager = mGame.GuiManager?.Manager;
			if (manager == null || manager.GraphicsDevice == null || manager.Skin == null || manager.Skin.Fonts == null || manager.Skin.Fonts.Count == 0)
			{
				return;
			}
			SpriteFont font = manager.Skin.Fonts[0].Resource;
			if (font == null)
			{
				return;
			}
			mCanvas = new MobileCanvas(manager.GraphicsDevice, font, manager.TargetWidth, manager.TargetHeight);
		}
		if (mLogo == null)
		{
			Manager manager2 = mGame.GuiManager?.Manager;
			if (manager2?.Skin?.Images != null)
			{
				SkinImage logo = manager2.Skin.Images["Logo"];
				if (logo != null)
				{
					mLogo = logo.Resource;
				}
				SkinImage actions = manager2.Skin.Images["Icon.Actions"];
				if (actions != null)
				{
					mActionAtlas = actions.Resource;
				}
			}
		}
	}

	public Texture2D LogoTexture => mLogo;

	public string VersionString
	{
		get
		{
			try
			{
				Version version = Assembly.GetAssembly(typeof(GnomanEmpire)).GetName().Version;
				return version.Major + "." + version.Minor + (version.Build > 0 ? "." + version.Build : "");
			}
			catch
			{
				return "1.0";
			}
		}
	}

	private void EnsureLayout()
	{
		Manager manager = mGame.GuiManager?.Manager;
		if (manager == null || mCanvas == null)
		{
			return;
		}
		int w = manager.TargetWidth;
		int h = manager.TargetHeight;
		if (w != mCanvas.Width || h != mCanvas.Height)
		{
			SpriteFont font = manager.Skin?.Fonts != null && manager.Skin.Fonts.Count > 0 ? manager.Skin.Fonts[0].Resource : mCanvas.Font;
			mCanvas.Reload(manager.GraphicsDevice, font, w, h);
		}
	}

	public void ShowMainMenu()
	{
		mMode = Mode.MainMenu;
		mPages.Clear();
		mPageScroll.Clear();
		CloseSheet();
		mGameOverShown = false;
		mPages.Add(new MainMenuPage(this));
	}

	public void OnEnterGame()
	{
		mMode = Mode.InGame;
		mPages.Clear();
		mPageScroll.Clear();
		CloseSheet();
		mGameOverShown = false;
		mLastNotification = null;
	}

	/// <summary>Desktop windows never open on Android; everything goes through mobile pages/sheets.</summary>
	public bool HandleWindow(Window window, bool pause)
	{
		return true;
	}

	public void OpenWorkshopDetail(Workshop workshop)
	{
		if (workshop != null)
		{
			PushPage(new WorkshopPage(this, workshop));
		}
	}

	public void StartNewGame(CreateWorldOptions options)
	{
		mMode = Mode.Loading;
		mPages.Clear();
		CloseSheet();
		mLoadingText = "Forging your kingdom...";
		mGame.StartNewGame(options);
	}

	public void LoadGame(string fileName, bool fallen)
	{
		mMode = Mode.Loading;
		mPages.Clear();
		CloseSheet();
		mLoadingText = fallen ? "Recalling a fallen kingdom..." : "Loading your kingdom...";
		mGame.StartLoadingGame(fileName, fallen);
	}

	public void SaveGame()
	{
		mGame.SaveGame();
		Toast("Saving...");
	}

	public void SaveAndExitToMenu()
	{
		Toast("Saving and exiting...");
		mPendingExit = mGame.SaveGame();
	}

	public void PushPage(MobilePage page, bool pauseGame = true)
	{
		if (mMode == Mode.InGame && pauseGame && mPages.Count == 0)
		{
			mPrevPaused = mGame.World.Paused.Value;
			mGame.World.Paused.Value = true;
		}
		mPages.Add(page);
		mPageScroll[page.Key] = 0f;
		page.OnEnter();
	}

	public void PopPage()
	{
		if (mPages.Count == 0)
		{
			return;
		}
		MobilePage top = mPages[mPages.Count - 1];
		mPages.RemoveAt(mPages.Count - 1);
		mPageScroll.Remove(top.Key);
		if (mMode == Mode.InGame && mPages.Count == 0)
		{
			mGame.World.Paused.Value = mPrevPaused;
		}
	}

	private void BackFromPage()
	{
		if (mPages.Count == 0)
		{
			return;
		}
		MobilePage top = mPages[mPages.Count - 1];
		if (top.OnBack())
		{
			PopPage();
		}
	}

	public void Toast(string message)
	{
		mToast = message;
		mToastUntil = mNow + 2.6f;
	}

	// ---------------------------------------------------------------- update

	public void Update(GameTime gameTime)
	{
		mNow = (float)gameTime.TotalGameTime.TotalSeconds;
		EnsureResources();
		if (mCanvas == null)
		{
			return;
		}
		EnsureLayout();
		if (mMode == Mode.Loading && mGame.IsSinglePlayer())
		{
			OnEnterGame();
		}
		if (mMode == Mode.InGame && !mGameOverShown && (mGame.IsGameOver() || mGame.IsDemoOver()))
		{
			mGameOverShown = true;
			PushPage(new PausePage(this), pauseGame: false);
		}
		if (mMode == Mode.InGame)
		{
			TrackNotifications();
		}
		if (mPendingExit != null && mPendingExit.IsCompleted)
		{
			mPendingExit = null;
			mGame.MoveToMainMenu();
		}
		mDragZones.Clear();
		mDragZones.AddRange(mLastZones);
		UpdateTouch();
	}

	private void TrackNotifications()
	{
		try
		{
			System.Collections.Generic.LinkedList<Notification> recent = mGame.World?.NotificationManager?.RecentNotifications;
			if (recent == null || recent.Last == null)
			{
				return;
			}
			Notification latest = recent.Last.Value;
			if (!object.ReferenceEquals(latest, mLastNotification))
			{
				mLastNotification = latest;
				Toast(latest.Message);
			}
		}
		catch
		{
		}
	}

	private Vector2 ToLogical(Vector2 raw)
	{
		int dw = TouchPanel.DisplayWidth;
		int dh = TouchPanel.DisplayHeight;
		if (dw <= 0 || dh <= 0)
		{
			dw = Gnomoria.Android.AndroidDisplay.Width;
			dh = Gnomoria.Android.AndroidDisplay.Height;
		}
		if (dw <= 0 || dh <= 0)
		{
			return raw;
		}
		return new Vector2(raw.X * mCanvas.Width / dw, raw.Y * mCanvas.Height / dh);
	}

	private void UpdateTouch()
	{
		TouchCollection touches = TouchPanel.GetState();
		TouchLocation? tracked = null;
		foreach (TouchLocation touch in touches)
		{
			if (touch.Id == mTouchId)
			{
				tracked = touch;
				break;
			}
		}
		if (!tracked.HasValue)
		{
			if (mTouchId != -1)
			{
				FinishTouch(mTouchLast, released: true);
				return;
			}
			foreach (TouchLocation touch2 in touches)
			{
				if (touch2.State == TouchLocationState.Pressed)
				{
					tracked = touch2;
					BeginTouch(touch2);
					break;
				}
			}
			if (!tracked.HasValue)
			{
				return;
			}
		}
		TouchLocation current = tracked.Value;
		Vector2 pos = ToLogical(current.Position);
		if (current.State == TouchLocationState.Released || current.State == TouchLocationState.Invalid)
		{
			mTouchLast = pos;
			FinishTouch(pos, released: true);
			return;
		}
		if (current.State == TouchLocationState.Moved || Vector2.DistanceSquared(pos, mTouchLast) > 1f)
		{
			FloatTouch(pos);
		}
		if (!mTouchOnUi && !mTouchMoved && !mLongFired && mMode == Mode.InGame && mPages.Count == 0 && mSheet == SheetKind.None)
		{
			double elapsed = (mNow - mTouchStartMs) * 1000.0;
			if (elapsed >= LongPressMs)
			{
				mLongFired = true;
				Camera camera = mGame.Camera;
				Map map = mGame.Map;
				if (camera != null && map != null)
				{
					Vector3 cellPos = camera.PickCellToGround();
					TileSelectionManager selection = mGame.Region?.TileSelectionManager;
					if (selection != null)
					{
						selection.RightClickMenuWasVisible = true;
					}
					OpenCellSheetAt(cellPos);
				}
			}
		}
	}

	private void BeginTouch(TouchLocation touch)
	{
		Vector2 pos = ToLogical(touch.Position);
		mTouchId = touch.Id;
		mTouchStart = pos;
		mTouchLast = pos;
		mTouchStartMs = mNow;
		mTouchMoved = false;
		mLongFired = false;
		mSheetDragTouch = false;
		mSheetDrag = 0f;
		mDragZoneId = null;
		mTouchOnUi = IsUiAt(pos);
		if (mTouchOnUi)
		{
			Action headerHit = null;
			bool hitInHeader = mCanvas != null && mCanvas.HitTest(pos, out headerHit);
			if (mSheet != SheetKind.None && !hitInHeader && mSheetHeaderRect.Contains((int)pos.X, (int)pos.Y) && !mSheetHeaderRect.IsEmpty)
			{
				mSheetDragTouch = true;
				mSheetDragStartY = pos.Y;
			}
			else
			{
				MobileCanvas.ScrollZone zone = FindZone(pos);
				if (zone != null)
				{
					mDragZoneId = zone.Id;
					mDragStartY = pos.Y;
					mDragStartScroll = GetScroll(zone.Id);
					mDragMaxScroll = zone.MaxScroll;
				}
			}
		}
	}

	private void FloatTouch(Vector2 pos)
	{
		if (!mTouchMoved && Vector2.DistanceSquared(pos, mTouchStart) > TouchSlop * TouchSlop)
		{
			mTouchMoved = true;
		}
		if (mTouchMoved)
		{
			if (mSheetDragTouch)
			{
				mSheetDrag = Math.Max(0f, pos.Y - mSheetDragStartY);
			}
			else if (mDragZoneId != null)
			{
				float value = mDragStartScroll - (pos.Y - mDragStartY);
				SetScroll(mDragZoneId, MathHelper.Clamp(value, 0f, Math.Max(0f, mDragMaxScroll)));
			}
		}
		mTouchLast = pos;
	}

	private void FinishTouch(Vector2 pos, bool released)
	{
		bool wasMoved = mTouchMoved;
		bool wasLong = mLongFired;
		bool onUi = mTouchOnUi;
		bool sheetDrag = mSheetDragTouch;
		float sheetDragAmount = mSheetDrag;
		mTouchId = -1;
		mTouchMoved = false;
		mTouchOnUi = false;
		mSheetDragTouch = false;
		mLongFired = false;
		if (!released)
		{
			return;
		}
		if (sheetDrag)
		{
			mSheetDrag = 0f;
			if (sheetDragAmount > 36f)
			{
				CloseSheet();
			}
			return;
		}
		if (!wasMoved && !wasLong && onUi)
		{
			Action action = null;
			bool hit = mCanvas != null && mCanvas.HitTest(pos, out action);
			if (hit && action != null)
			{
				action();
			}
			else if (mSheet != SheetKind.None && !mSheetPanelRect.Contains((int)pos.X, (int)pos.Y))
			{
				CloseSheet();
			}
		}
	}

	private MobileCanvas.ScrollZone FindZone(Vector2 pos)
	{
		for (int i = mDragZones.Count - 1; i >= 0; i--)
		{
			MobileCanvas.ScrollZone zone = mDragZones[i];
			if (zone.Rect.Contains((int)pos.X, (int)pos.Y))
			{
				return zone;
			}
		}
		return null;
	}

	private float GetScroll(string id)
	{
		if (id == null)
		{
			return 0f;
		}
		if (id == "sheet")
		{
			return mSheetScroll;
		}
		if (mPageScroll.TryGetValue(id, out float value))
		{
			return value;
		}
		return 0f;
	}

	private void SetScroll(string id, float value)
	{
		if (id == null)
		{
			return;
		}
		if (id == "sheet")
		{
			mSheetScroll = value;
			return;
		}
		mPageScroll[id] = value;
	}

	private bool OnBackPressed()
	{
		if (mMode == Mode.Loading)
		{
			return true;
		}
		if (mSheet != SheetKind.None)
		{
			if (mMenuHistory.Count > 0)
			{
				mMenu = mMenuHistory.Pop();
				mSheetScroll = 0f;
			}
			else
			{
				CloseSheet();
			}
			return true;
		}
		if (mPages.Count > 0)
		{
			MobilePage top = mPages[mPages.Count - 1];
			if (top is MainMenuPage)
			{
				return false;
			}
			if (top.OnBack())
			{
				PopPage();
			}
			return true;
		}
		if (mMode == Mode.InGame)
		{
			TileSelectionManager selection = mGame.Region?.TileSelectionManager;
			if (selection != null && selection.NextJob != JobType.Invalid)
			{
				MobileTools.CancelActiveTool();
				return true;
			}
			PushPage(new PausePage(this), pauseGame: false);
			return true;
		}
		return false;
	}

	private bool IsUiAt(Vector2 pos)
	{
		if (mMode != Mode.InGame)
		{
			return true;
		}
		if (mPages.Count > 0 || mSheet != SheetKind.None)
		{
			return true;
		}
		int w = mCanvas.Width;
		int h = mCanvas.Height;
		int x = (int)pos.X;
		int y = (int)pos.Y;
		if (y < TopH + TabsH)
		{
			return true;
		}
		int bottomBlock = DockH + (MobileTools.ActiveToolName() != null ? ActiveBarH : 0);
		if (y > h - bottomBlock)
		{
			return true;
		}
		if (x > w - 48 && y > h / 2 - 76 && y < h / 2 + 76)
		{
			return true;
		}
		return false;
	}

	private bool ShouldBlockTouch(Vector2 raw)
	{
		if (mCanvas == null)
		{
			return true;
		}
		if (mMode != Mode.InGame)
		{
			return true;
		}
		Vector2 logical = ToLogical(raw);
		if (mPages.Count > 0 || mSheet != SheetKind.None)
		{
			return true;
		}
		return IsUiAt(logical);
	}

	// ------------------------------------------------------------ sheet model

	private void CloseSheet()
	{
		mSheet = SheetKind.None;
		mSheetScroll = 0f;
		mSheetDrag = 0f;
		mMenu = null;
		mMenuHistory.Clear();
		mSheetPanelRect = Rectangle.Empty;
		mSheetHeaderRect = Rectangle.Empty;
		mSheetContentRect = Rectangle.Empty;
		mSheetDragTouch = false;
	}

	private void ResetSheetScroll()
	{
		mSheetScroll = 0f;
	}

	public void OpenPicker(string title, string[] options, int selected, Action<int> onPick)
	{
		mSheet = SheetKind.Picker;
		mPickerTitle = title;
		mPickerOptions = options;
		mPickerSelected = selected;
		mPickerPick = onPick;
		mMenu = null;
		mMenuHistory.Clear();
		ResetSheetScroll();
	}

	private void OpenToolCategory(int index)
	{
		mSheet = SheetKind.Tools;
		mToolCategory = index;
		mMenu = null;
		mMenuHistory.Clear();
		ResetSheetScroll();
	}

	public void OpenCellSheet(Vector3 pos)
	{
		OpenCellSheetAt(pos);
	}

	private void OpenCellSheetAt(Vector3 pos)
	{
		MapCell cell = mGame.Map?.GetCell(pos);
		if (cell != null && cell.Characters != null && cell.Characters.Count == 1 && cell.Characters[0] != null)
		{
			OpenCharacterActions(cell.Characters[0]);
			return;
		}
		mSheet = SheetKind.Tile;
		mTilePos = pos;
		mMenu = new MenuState
		{
			Title = "Actions",
			Actions = MobileTools.BuildRightClickActions(),
			AtRoot = true
		};
		mMenuHistory.Clear();
		ResetSheetScroll();
	}

	private void OpenTileInfoSheet(Vector3 pos)
	{
		mSheet = SheetKind.Tile;
		mTilePos = pos;
		mMenu = new MenuState
		{
			Title = "Actions",
			Actions = MobileTools.BuildRightClickActions(),
			AtRoot = true
		};
		mMenuHistory.Clear();
		ResetSheetScroll();
	}

	public void OpenCharacterActions(Character character)
	{
		mSheet = SheetKind.Character;
		mSheetCharacter = character;
		mMenu = null;
		mMenuHistory.Clear();
		ResetSheetScroll();
	}

	private void OpenItemSheet(Item item)
	{
		mSheet = SheetKind.Item;
		mSheetItem = item;
		mMenu = null;
		mMenuHistory.Clear();
		ResetSheetScroll();
	}

	public void OpenStockItemSheet(string itemID)
	{
		mSheet = SheetKind.StockItem;
		mStockItemID = itemID;
		mMenu = null;
		mMenuHistory.Clear();
		ResetSheetScroll();
	}

	private void PushActionMenu(MobileAction action)
	{
		if (action == null || !action.IsSubmenu)
		{
			return;
		}
		mMenuHistory.Push(mMenu);
		mMenu = new MenuState
		{
			Title = action.Label,
			Actions = action.Children,
			AtRoot = false
		};
		ResetSheetScroll();
	}

	private void PopActionMenu()
	{
		if (mMenuHistory.Count > 0)
		{
			mMenu = mMenuHistory.Pop();
			ResetSheetScroll();
		}
		else
		{
			CloseSheet();
		}
	}

	// ------------------------------------------------------------- drawing

	public void Draw(GameTime gameTime)
	{
		EnsureResources();
		if (mCanvas == null)
		{
			return;
		}
		EnsureLayout();
		mNow = (float)gameTime.TotalGameTime.TotalSeconds;
		mCanvas.Begin();
		if (mMode == Mode.Loading)
		{
			DrawLoading(mCanvas);
		}
		else if (mMode == Mode.MainMenu)
		{
			if (mPages.Count == 0)
			{
				ShowMainMenu();
			}
			DrawPage(mCanvas);
		}
		else
		{
			if (mPages.Count > 0)
			{
				DrawPage(mCanvas);
			}
			else
			{
				int hitBase = mCanvas.Hits.Count;
				DrawChrome(mCanvas);
				if (mSheet != SheetKind.None && mCanvas.Hits.Count > hitBase)
				{
					mCanvas.Hits.RemoveRange(hitBase, mCanvas.Hits.Count - hitBase);
				}
				DrawSheet(mCanvas);
			}
		}
		DrawToast(mCanvas);
		mCanvas.End();
		mLastHits = new List<MobileCanvas.HitRegion>(mCanvas.Hits);
		mLastZones = new List<MobileCanvas.ScrollZone>(mCanvas.Zones);
	}

	private void DrawLoading(MobileCanvas c)
	{
		int w = c.Width;
		int h = c.Height;
		c.Fill(new Rectangle(0, 0, w, h), MobileColors.BackgroundSolid);
		int cy = h / 2;
		c.TextIn("GNOMORIA", new Rectangle(20, cy - 90, w - 40, 40), 1.6f, MobileColors.Accent, 1);
		c.TextIn(mLoadingText, new Rectangle(20, cy - 44, w - 40, 30), 1.1f, MobileColors.Text, 1);
		int dots = (int)(mNow * 2f) % 4;
		string spinner = new string('.', dots);
		c.TextIn(spinner, new Rectangle(20, cy - 14, w - 40, 26), 1.2f, MobileColors.TextSecondary, 1);
		string percent = "";
		try
		{
			if (mGame.Map != null && mGame.Map.CreatePercent > 0f)
			{
				percent = (int)(mGame.Map.CreatePercent * 100f) + "%";
			}
		}
		catch
		{
		}
		if (!string.IsNullOrEmpty(percent))
		{
			c.TextIn(percent, new Rectangle(20, cy + 18, w - 40, 26), 1.1f, MobileColors.TextSecondary, 1);
		}
	}

	private void DrawPage(MobileCanvas c)
	{
		if (mPages.Count == 0)
		{
			return;
		}
		MobilePage page = mPages[mPages.Count - 1];
		int w = c.Width;
		int h = c.Height;
		Rectangle body;
		if (page.FullBleed)
		{
			c.Fill(new Rectangle(0, 0, w, h), new Color((byte)10, (byte)12, (byte)16, (byte)205));
			body = new Rectangle(0, 0, w, h);
		}
		else
		{
			c.Fill(new Rectangle(0, 0, w, h), MobileColors.BackgroundSolid);
			DrawPageHeader(c, page);
			int maxContent = Math.Min(w, 520);
			int colW = maxContent - 16;
			int left = (w - maxContent) / 2 + 8;
			body = new Rectangle(left, HeaderH, colW, h - HeaderH - 6);
		}
		string key = "page:" + page.Key;
		float scroll = 0f;
		mPageScroll.TryGetValue(key, out scroll);
		c.PushClip(body);
		page.Draw(c, body, scroll);
		c.PopClip();
		float height = page.ContentHeight;
		c.AddZone(key, body, height);
		float maxScroll = Math.Max(0f, height - body.Height);
		if (scroll > maxScroll)
		{
			mPageScroll[key] = maxScroll;
		}
	}

	private void DrawPageHeader(MobileCanvas c, MobilePage page)
	{
		int w = c.Width;
		c.Fill(new Rectangle(0, 0, w, HeaderH), MobileColors.Panel);
		c.Fill(new Rectangle(0, HeaderH - 1, w, 1), new Color((byte)226, (byte)152, (byte)74, (byte)120));
		if (page.ShowBack)
		{
			Rectangle back = new Rectangle(4, 5, 46, 44);
			c.Round(back, MobileColors.Row, large: false);
			c.DrawGlyph(MobileGlyphs.Back, new Rectangle(back.Left + 13, back.Top + 12, 20, 20), MobileColors.Text);
			c.Hit(back, BackFromPage);
		}
		int titleLeft = page.ShowBack ? 54 : 12;
		c.TextIn(page.Title, new Rectangle(titleLeft, 0, w - titleLeft - 12, HeaderH), 1.35f, MobileColors.Text, 1);
	}

	private void DrawChrome(MobileCanvas c)
	{
		int w = c.Width;
		int h = c.Height;
		DrawTopBar(c, w);
		DrawTabs(c, w);
		DrawDock(c, w, h);
		DrawRail(c, w, h);
	}

	private void DrawTopBar(MobileCanvas c, int w)
	{
		World world = mGame.World;
		Region region = mGame.Region;
		if (world == null || region == null)
		{
			return;
		}
		c.Fill(new Rectangle(0, 0, w, TopH), MobileColors.TopBar);
		c.Fill(new Rectangle(0, TopH - 1, w, 1), new Color((byte)226, (byte)152, (byte)74, (byte)80));
		string clock = ShortDate(region.DayOfSeasonString()) + " " + region.TimeString();
		float clockWidth = c.Measure(clock, 1f).X;
		Rectangle clockRect = new Rectangle(2, 2, (int)clockWidth + 14, TopH - 4);
		c.TextIn(clock, new Rectangle(clockRect.Left + 4, clockRect.Top, clockRect.Width, clockRect.Height), 1f, MobileColors.Text, 0, 0);
		c.Hit(clockRect, delegate
		{
			PushPage(new PausePage(this));
		});
		// right side: food and drink
		int food = 0;
		int drink = 0;
		List<TrackedItemGroup> groups = mGame.Fortress.StockManager.TrackedItemGroups;
		foreach (TrackedItemGroup group in groups)
		{
			if (group.Name.Value == "Food")
			{
				food = group.ItemCount.Value;
			}
			else if (group.Name.Value == "Drink")
			{
				drink = group.ItemCount.Value;
			}
		}
		int right = w - 4;
		right = DrawStockChip(c, right, MobileGlyphs.Drink, drink.ToString(), drink == 0 ? MobileColors.Negative : MobileColors.Info);
		right = DrawStockChip(c, right, MobileGlyphs.Food, food.ToString(), food == 0 ? MobileColors.Negative : MobileColors.Positive);
		// center controls: pause/play toggle, speed
		int controlsW = 30 + 2 + 34;
		int controlsLeft = (int)clockRect.Right + 4;
		int maxLeft = right - controlsW - 4;
		if (maxLeft > controlsLeft)
		{
			controlsLeft = controlsLeft + Math.Max(0, (maxLeft - controlsLeft) / 2);
		}
		int y = 5;
		bool paused = world.Paused.Value;
		float speed = world.GameSpeed.Value;
		Rectangle pauseRect = new Rectangle(controlsLeft, y, 30, 30);
		Rectangle speedRect = new Rectangle(pauseRect.Right + 2, y, 34, 30);
		c.Round(pauseRect, paused ? MobileColors.Accent : MobileColors.IconBg, large: false);
		c.DrawGlyph(paused ? MobileGlyphs.Play : MobileGlyphs.Pause, new Rectangle(pauseRect.Left + 7, pauseRect.Top + 6, 16, 18), paused ? new Color(24, 18, 10, 255) : MobileColors.Text);
		c.Hit(pauseRect, delegate
		{
			if (mGame.World.Paused.Value)
			{
				mGame.World.Paused.Value = false;
				mGame.World.GameSpeed.Value = 1f;
			}
			else
			{
				mGame.World.Paused.Value = true;
			}
		});
		string speedText = (int)Math.Round(speed) + "x";
		c.Round(speedRect, MobileColors.IconBg, large: false);
		c.TextIn(speedText, speedRect, 1f, MobileColors.Accent, 1);
		c.Hit(speedRect, delegate
		{
			float current = mGame.World.GameSpeed.Value;
			float next = current <= 1.01f ? 2f : (current < 3.99f ? 4f : 1f);
			next = Math.Min(next, Math.Max(2u, mGame.Settings.MaxTimeScale));
			if (next <= 1f)
			{
				next = 2f;
			}
			mGame.World.Paused.Value = false;
			mGame.World.GameSpeed.Value = next;
		});
	}

	private int DrawStockChip(MobileCanvas c, int right, int glyph, string value, Color color)
	{
		float valueW = c.Measure(value, 1f).X;
		int width = 20 + (int)valueW + 6;
		Rectangle rect = new Rectangle(right - width, 5, width, TopH - 10);
		c.Round(rect, MobileColors.IconBg, large: false);
		c.DrawGlyph(glyph, new Rectangle(rect.Left + 4, rect.Top + (rect.Height - 16) / 2, 16, 16), color);
		c.TextIn(value, new Rectangle(rect.Left + 22, rect.Top, (int)valueW + 4, rect.Height), 1f, color, 0);
		return rect.Left - 4;
	}

	private static string ShortDate(string dayOfSeason)
	{
		string[] parts = dayOfSeason.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
		if (parts.Length == 0)
		{
			return dayOfSeason;
		}
		string day = parts[0];
		string digits = "";
		foreach (char ch in day)
		{
			if (ch >= '0' && ch <= '9')
			{
				digits += ch;
			}
		}
		if (digits.Length == 0)
		{
			digits = day;
		}
		string season = parts[parts.Length - 1];
		if (season.Length > 3)
		{
			season = season.Substring(0, 3);
		}
		return digits + " " + season;
	}

	private void DrawTabs(MobileCanvas c, int w)
	{
		int y = TopH;
		c.Fill(new Rectangle(0, y, w, TabsH), new Color((byte)18, (byte)20, (byte)24, (byte)235));
		c.Fill(new Rectangle(0, y + TabsH - 1, w, 1), new Color((byte)255, (byte)255, (byte)255, (byte)18));
		string[] labels = new string[6] { "Keep", "Goods", "Folk", "Army", "Log", "Help" };
		int[] glyphs = new int[6] { MobileGlyphs.Kingdom, MobileGlyphs.Stocks, MobileGlyphs.Population, MobileGlyphs.Military, MobileGlyphs.Events, MobileGlyphs.Help };
		int cellW = w / 6;
		int startX = (w - cellW * 6) / 2;
		for (int i = 0; i < 6; i++)
		{
			Rectangle cell = new Rectangle(startX + i * cellW, y, cellW, TabsH);
			int index = i;
			bool active = PageIsOpen(index);
			if (active)
			{
				c.Fill(new Rectangle(cell.Left + 3, cell.Top + 2, cell.Width - 6, cell.Height - 4), new Color((byte)226, (byte)152, (byte)74, (byte)36));
				c.Fill(new Rectangle(cell.Left + 8, cell.Bottom - 3, cell.Width - 16, 2), MobileColors.Accent);
			}
			Color color = active ? MobileColors.Accent : MobileColors.Text;
			c.DrawGlyph(glyphs[i], new Rectangle(cell.Left + (cell.Width - 18) / 2, cell.Top + 5, 18, 18), color);
			c.TextIn(labels[i], new Rectangle(cell.Left, cell.Top + 25, cell.Width, 18), 0.92f, color, 1);
			c.Hit(cell, delegate
			{
				OpenTabPage(index);
			});
		}
	}

	private bool PageIsOpen(int index)
	{
		if (mMode != Mode.InGame || mPages.Count == 0)
		{
			return false;
		}
		MobilePage page = mPages[mPages.Count - 1];
		return index switch
		{
			0 => page is KingdomPage,
			1 => page is StocksPage,
			2 => page is PopulationPage,
			3 => page is MilitaryPage,
			4 => page is EventsPage,
			5 => page is HelpPage,
			_ => false
		};
	}

	private void OpenTabPage(int index)
	{
		switch (index)
		{
		case 0:
			PushPage(new KingdomPage(this));
			break;
		case 1:
			PushPage(new StocksPage(this));
			break;
		case 2:
			PushPage(new PopulationPage(this));
			break;
		case 3:
			PushPage(new MilitaryPage(this));
			break;
		case 4:
			PushPage(new EventsPage(this));
			break;
		case 5:
			PushPage(new HelpPage(this));
			break;
		}
	}

	private void DrawDock(MobileCanvas c, int w, int h)
	{
		string activeTool = MobileTools.ActiveToolName();
		int bottom = h - DockH;
		if (activeTool != null)
		{
			Rectangle bar = new Rectangle(6, bottom - ActiveBarH + 4, w - 12, ActiveBarH - 8);
			c.Round(bar, MobileColors.RowAccent, large: false);
			c.Fill(new Rectangle(bar.Left, bar.Top + 6, 3, bar.Height - 12), MobileColors.Accent);
			c.TextIn("Tool: " + activeTool, new Rectangle(bar.Left + 12, bar.Top, bar.Width - 100, bar.Height), 1f, MobileColors.Text);
			Rectangle cancel = new Rectangle(bar.Right - 86, bar.Top + 3, 80, bar.Height - 6);
			c.Round(cancel, MobileColors.Accent, large: false);
			c.TextIn("Cancel", cancel, 1f, new Color(24, 18, 10, 255), 1);
			c.Hit(cancel, MobileTools.CancelActiveTool);
		}
		c.Fill(new Rectangle(0, bottom, w, DockH), new Color((byte)12, (byte)14, (byte)18, (byte)240));
		c.Fill(new Rectangle(0, bottom, w, 1), new Color((byte)255, (byte)255, (byte)255, (byte)18));
		List<MobileToolCategory> categories = MobileTools.Categories;
		int count = categories.Count;
		int cellW = w / count;
		int startX = (w - cellW * count) / 2;
		for (int i = 0; i < count; i++)
		{
			MobileToolCategory category = categories[i];
			Rectangle cell = new Rectangle(startX + i * cellW, bottom, cellW, DockH);
			int index = i;
			Rectangle iconRect = new Rectangle(cell.Left + (cell.Width - 28) / 2, cell.Top + 4, 28, 28);
			if (mActionAtlas != null)
			{
				// draw 32x32 source scaled to 28
				DrawAtlas(mActionAtlas, category.Icon, iconRect);
			}
			c.TextIn(category.Label, new Rectangle(cell.Left, cell.Top + 34, cell.Width, 18), 0.92f, MobileColors.Text, 1);
			c.Hit(cell, delegate
			{
				OpenToolCategory(index);
			});
		}
	}

	private void DrawAtlas(Texture2D atlas, Rectangle source, Rectangle dest)
	{
		if (atlas != null && dest.Width > 0 && dest.Height > 0)
		{
			// use canvas sprite batch via Image by drawing through reflection-free helper: add via canvas primitive
			mCanvas.DrawAtlas(atlas, source, dest, Color.White);
		}
	}

	private void DrawRail(MobileCanvas c, int w, int h)
	{
		int size = 40;
		int x = w - size - 4;
		int top = h / 2 - (size * 3 + 12) / 2;
		Rectangle panel = new Rectangle(x - 2, top - 4, size + 4, size * 3 + 20);
		c.Round(panel, new Color((byte)8, (byte)10, (byte)13, (byte)170), large: false);
		Rectangle center = new Rectangle(x, top, size, size);
		Rectangle zup = new Rectangle(x, top + size + 6, size, size);
		Rectangle zdown = new Rectangle(x, top + (size + 6) * 2, size, size);
		c.Round(center, MobileColors.IconBg, large: false);
		c.DrawGlyph(MobileGlyphs.Center, new Rectangle(center.Left + 10, center.Top + 10, 20, 20), MobileColors.Accent);
		c.Hit(center, CenterCamera);
		c.Round(zup, MobileColors.IconBg, large: false);
		c.TextIn("Z+", zup, 1f, MobileColors.Text, 1);
		c.Hit(zup, delegate
		{
			ChangeLevel(-1);
		});
		c.Round(zdown, MobileColors.IconBg, large: false);
		c.TextIn("Z-", zdown, 1f, MobileColors.Text, 1);
		c.Hit(zdown, delegate
		{
			ChangeLevel(1);
		});
	}

	private void CenterCamera()
	{
		Camera camera = mGame.Camera;
		Map map = mGame.Map;
		if (camera == null || map == null)
		{
			return;
		}
		Character target = null;
		Faction faction = mGame.World?.AIDirector?.PlayerFaction;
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

	private void ChangeLevel(int delta)
	{
		Camera camera = mGame.Camera;
		Map map = mGame.Map;
		if (camera == null || map == null)
		{
			return;
		}
		camera.FollowTarget = null;
		int max = Math.Max(0, map.mMapDepth - 1);
		camera.Level.Value = Math.Max(0, Math.Min(max, camera.Level.Value + delta));
	}

	private void DrawSheet(MobileCanvas c)
	{
		if (mSheet == SheetKind.None)
		{
			mSheetPanelRect = Rectangle.Empty;
			mSheetHeaderRect = Rectangle.Empty;
			mSheetContentRect = Rectangle.Empty;
			return;
		}
		int w = c.Width;
		int h = c.Height;
		c.Fill(new Rectangle(0, 0, w, h), MobileColors.Scrim);
		int sheetW = Math.Min(w, 520);
		int height = ComputeSheetHeight(c, h);
		int left = (w - sheetW) / 2;
		int top = h - height + (int)mSheetDrag;
		Rectangle panel = new Rectangle(left, top, sheetW, height);
		c.Round(panel, MobileColors.Sheet, large: true);
		c.Round(new Rectangle(panel.Left + (panel.Width - 36) / 2, panel.Top + 8, 36, 4), MobileColors.TextDim, large: false);
		Rectangle header = new Rectangle(panel.Left + 4, panel.Top + 4, panel.Width - 8, 44);
		string title = SheetTitle();
		c.TextIn(title, new Rectangle(header.Left + 48, header.Top, header.Width - 96, header.Height), 1.25f, MobileColors.Text, 1);
		bool hasHistory = mMenuHistory.Count > 0;
		Rectangle close = new Rectangle(header.Right - 44, header.Top, 44, 44);
		c.Round(close, MobileColors.Row, large: false);
		c.DrawGlyph(hasHistory ? MobileGlyphs.Back : MobileGlyphs.Close, new Rectangle(close.Left + 12, close.Top + 12, 20, 20), MobileColors.Text);
		c.Hit(close, delegate
		{
			if (mMenuHistory.Count > 0)
			{
				PopActionMenu();
			}
			else
			{
				CloseSheet();
			}
		});
		int contentTop = panel.Top + 52;
		int contentH = panel.Height - 60;
		Rectangle content = new Rectangle(panel.Left + 8, contentTop, panel.Width - 16, contentH);
		mSheetContentRect = content;
		mSheetPanelRect = panel;
		mSheetHeaderRect = new Rectangle(panel.Left, panel.Top, panel.Width, 48);
		float scroll = mSheetScroll;
		float startY = content.Top + 4 - scroll;
		c.PushClip(content);
		float used = DrawSheetContent(c, content, startY);
		c.PopClip();
		c.AddZone("sheet", content, used + 8f);
		float maxScroll = Math.Max(0f, used + 8f - content.Height);
		if (mSheetScroll > maxScroll)
		{
			mSheetScroll = maxScroll;
		}
	}

	private int ComputeSheetHeight(MobileCanvas c, int h)
	{
		switch (mSheet)
		{
		case SheetKind.Tools:
			return (int)(h * 0.6f);
		case SheetKind.Picker:
		{
			int count = mPickerOptions != null ? mPickerOptions.Length : 0;
			int desired = 60 + count * 56 + 10;
			int min = (int)(h * 0.4f);
			int max = (int)(h * 0.6f);
			return Math.Max(min, Math.Min(max, desired));
		}
		case SheetKind.Character:
			return (int)(h * 0.52f);
		case SheetKind.Item:
		case SheetKind.StockItem:
			return (int)(h * 0.52f);
		default:
			return (int)(h * 0.58f);
		}
	}

	private string SheetTitle()
	{
		switch (mSheet)
		{
		case SheetKind.Tools:
		{
			List<MobileToolCategory> categories = MobileTools.Categories;
			if (mToolCategory >= 0 && mToolCategory < categories.Count)
			{
				return categories[mToolCategory].Label;
			}
			return "Tools";
		}
		case SheetKind.Tile:
			return (mMenu != null && !mMenu.AtRoot) ? mMenu.Title : "Tile";
		case SheetKind.Actions:
			return mMenu != null ? mMenu.Title : "Actions";
		case SheetKind.Character:
			return mSheetCharacter != null ? mSheetCharacter.NameAndTitle() : "Gnome";
		case SheetKind.Item:
			return mSheetItem != null ? mSheetItem.Name() : "Item";
		case SheetKind.StockItem:
			return string.IsNullOrEmpty(mStockItemID) ? "Stock" : Item.GroupName(mStockItemID);
		case SheetKind.Picker:
			return mPickerTitle ?? "Select";
		default:
			return "";
		}
	}

	private float DrawSheetContent(MobileCanvas c, Rectangle content, float startY)
	{
		switch (mSheet)
		{
		case SheetKind.Tools:
			return DrawToolsSheet(c, content, startY);
		case SheetKind.Tile:
			return DrawTileSheet(c, content, startY);
		case SheetKind.Actions:
			return DrawActionsSheet(c, content, startY);
		case SheetKind.Character:
			return DrawCharacterSheet(c, content, startY);
		case SheetKind.Item:
			return DrawItemSheet(c, content, startY);
		case SheetKind.StockItem:
			return DrawStockItemSheet(c, content, startY);
		case SheetKind.Picker:
			return DrawPickerSheet(c, content, startY);
		default:
			return 0f;
		}
	}

	private float DrawToolsSheet(MobileCanvas c, Rectangle content, float startY)
	{
		List<MobileToolCategory> categories = MobileTools.Categories;
		if (mToolCategory < 0 || mToolCategory >= categories.Count)
		{
			return 0f;
		}
		List<MobileTool> tools = categories[mToolCategory].Tools;
		int cols = content.Width >= 380 ? 5 : 3;
		int gap = 8;
		int cellW = (content.Width - gap * (cols - 1)) / cols;
		int tileH = 86;
		float y = startY;
		for (int i = 0; i < tools.Count; i++)
		{
			int col = i % cols;
			int row = i / cols;
			Rectangle cell = new Rectangle(content.Left + col * (cellW + gap), (int)(y + row * (tileH + gap)), cellW, tileH);
			MobileTool tool = tools[i];
			c.Round(cell, MobileColors.Row, large: false);
			if (mActionAtlas != null)
			{
				DrawAtlas(mActionAtlas, tool.Icon, new Rectangle(cell.Left + (cell.Width - 40) / 2, cell.Top + 6, 40, 40));
			}
			c.TextIn(tool.Label, new Rectangle(cell.Left + 4, cell.Top + 52, cell.Width - 8, 28), 0.92f, MobileColors.Text, 1);
			c.Hit(cell, delegate
			{
				CloseSheet();
				tool.Perform?.Invoke();
			});
		}
		int rows = (tools.Count + cols - 1) / cols;
		return rows * (tileH + gap);
	}

	private float DrawActionsSheet(MobileCanvas c, Rectangle content, float startY)
	{
		if (mMenu == null)
		{
			return 0f;
		}
		return DrawMenuActions(c, content, startY, mMenu.Actions);
	}

	private float DrawMenuActions(MobileCanvas c, Rectangle content, float startY, List<MobileAction> actions)
	{
		float y = startY;
		if (actions == null || actions.Count == 0)
		{
			c.TextIn("No actions", new Rectangle(content.Left, (int)y, content.Width, 44), 1f, MobileColors.TextSecondary, 1);
			return 44f;
		}
		foreach (MobileAction action in actions)
		{
			MobileAction item = action;
			Rectangle row = new Rectangle(content.Left, (int)y, content.Width, 52);
			c.ListRow(row, item.Label, item.Subtitle, null, item.IsSubmenu ? MobileGlyphs.ChevronRight : MobileGlyphs.Play, delegate
			{
				if (item.IsSubmenu)
				{
					PushActionMenu(item);
				}
				else
				{
					CloseSheet();
					item.Perform?.Invoke();
				}
			}, chevron: item.IsSubmenu);
			y += 52 + RowGap;
		}
		return y - startY;
	}

	private float DrawTileSheet(MobileCanvas c, Rectangle content, float startY)
	{
		if (mMenu != null && !mMenu.AtRoot)
		{
			return DrawMenuActions(c, content, startY, mMenu.Actions);
		}
		float y = startY;
		MapCell cell = mGame.Map?.GetCell(mTilePos);
		if (cell == null)
		{
			c.TextIn("Nothing here", new Rectangle(content.Left, (int)y, content.Width, 44), 1f, MobileColors.TextSecondary, 1);
			return 44f;
		}
		GameDefs defs = mGame.GameDefs;
		string wall = null;
		string floor = null;
		try
		{
			if (cell.HasNaturalWall())
			{
				wall = defs.MaterialFromIndex(cell.Wall);
			}
			else if (cell.EmbeddedWall != null)
			{
				wall = cell.EmbeddedWall.Name();
			}
			if (cell.HasNaturalFloor())
			{
				floor = defs.MaterialFromIndex(cell.Floor);
			}
			else if (cell.EmbeddedFloor != null)
			{
				floor = cell.EmbeddedFloor.Name();
			}
		}
		catch
		{
		}
		string headline = floor ?? wall ?? "Open Ground";
		c.TextIn(headline, new Rectangle(content.Left + 4, (int)y, content.Width - 8, 30), 1.2f, MobileColors.Accent);
		y += 34f;
		if (wall != null && floor != null)
		{
			y = DrawInfoRow(c, content, y, "Wall", wall);
		}
		if (floor != null)
		{
			y = DrawInfoRow(c, content, y, "Floor", floor);
		}
		try
		{
			if (cell.HasDesignation() && cell.Designation != null)
			{
				y = DrawInfoRow(c, content, y, "Designation", cell.Designation.GetType().Name);
			}
			if (cell.ProposedJob != null)
			{
				string jobName = "";
				try
				{
					jobName = cell.ProposedJob.JobActionName();
				}
				catch
				{
					jobName = cell.ProposedJob.GetType().Name;
				}
				y = DrawInfoRow(c, content, y, "Job", jobName);
			}
		}
		catch
		{
		}
		if (cell.Characters != null && cell.Characters.Count > 0)
		{
			y = DrawSheetSection(c, content, y, "Characters");
			foreach (Character character in cell.Characters)
			{
				if (character == null)
				{
					continue;
				}
				Character captured = character;
				Rectangle row = new Rectangle(content.Left, (int)y, content.Width, 52);
				c.ListRow(row, captured.NameAndTitle(), "Gnome", null, MobileGlyphs.Character, delegate
				{
					OpenCharacterActions(captured);
				}, chevron: true);
				y += 52 + RowGap;
			}
		}
		if (cell.Objects != null && cell.Objects.Count > 0)
		{
			y = DrawSheetSection(c, content, y, "Objects");
			foreach (GameEntity obj in cell.Objects)
			{
				if (obj == null)
				{
					continue;
				}
				Rectangle row = new Rectangle(content.Left, (int)y, content.Width, 52);
				if (obj is Workshop workshop)
				{
					Workshop w = workshop;
					c.ListRow(row, w.Name(), "Workshop", null, MobileGlyphs.Workshop, delegate
					{
						CloseSheet();
						PushPage(new WorkshopPage(this, w));
					}, chevron: true);
				}
				else if (obj is Item item)
				{
					Item it = item;
					c.ListRow(row, it.Name(), "Item", null, MobileGlyphs.Stocks, delegate
					{
						OpenItemSheet(it);
					}, chevron: true);
				}
				else
				{
					string name = "";
					try
					{
						name = obj.Name();
					}
					catch
					{
					}
					c.ListRow(row, string.IsNullOrEmpty(name) ? obj.GetType().Name : name, "Object", null, -1, null, chevron: false);
				}
				y += 52 + RowGap;
			}
		}
		if (mMenu != null)
		{
			y = DrawSheetSection(c, content, y, mMenu.Title);
			float actionsHeight = DrawMenuActions(c, content, y, mMenu.Actions);
			y += actionsHeight;
		}
		return y - startY;
	}

	private static float DrawInfoRow(MobileCanvas c, Rectangle content, float y, string label, string value)
	{
		Rectangle row = new Rectangle(content.Left, (int)y, content.Width, 46);
		c.ListRow(row, label, null, value, -1, null, chevron: false);
		return y + 46 + RowGap;
	}

	private static float DrawSheetSection(MobileCanvas c, Rectangle content, float y, string title)
	{
		Rectangle header = new Rectangle(content.Left, (int)y, content.Width, 26);
		c.SectionHeader(header, title);
		return y + 28 + 2;
	}

	private float DrawCharacterSheet(MobileCanvas c, Rectangle content, float startY)
	{
		Character character = mSheetCharacter;
		if (character == null)
		{
			return 0f;
		}
		float y = startY;
		Rectangle info = new Rectangle(content.Left, (int)y, content.Width, 46);
		string subtitle = character.Title();
		if (string.IsNullOrEmpty(subtitle))
		{
			subtitle = "Gnome";
		}
		c.ListRow(info, character.NameAndTitle(), subtitle, null, -1, null, chevron: false);
		y += 46 + RowGap;
		y = DrawActionRow(c, content, y, "Center Camera", MobileGlyphs.Center, delegate
		{
			CloseSheet();
			mGame.Camera.MoveTo(character.Position);
		});
		y = DrawActionRow(c, content, y, "Follow Gnome", MobileGlyphs.Play, delegate
		{
			CloseSheet();
			mGame.Camera.FollowTarget = character;
		});
		y = DrawActionRow(c, content, y, "Open Details", MobileGlyphs.Character, delegate
		{
			CloseSheet();
			PushPage(new CharacterPage(this, character));
		});
		if (character.FactionID == Faction.PlayerFactionID && character.Squad != null)
		{
			y = DrawInfoRow(c, content, y, "Squad", character.Squad.Name);
		}
		return y - startY;
	}

	private float DrawActionRow(MobileCanvas c, Rectangle content, float y, string label, int glyph, Action action)
	{
		Rectangle row = new Rectangle(content.Left, (int)y, content.Width, 52);
		c.ListRow(row, label, null, null, glyph, action, chevron: false);
		return y + 52 + RowGap;
	}

	private float DrawItemSheet(MobileCanvas c, Rectangle content, float startY)
	{
		Item item = mSheetItem;
		if (item == null)
		{
			return 0f;
		}
		float y = startY;
		y = DrawInfoRow(c, content, y, "Name", item.Name());
		y = DrawInfoRow(c, content, y, "Material", item.MaterialName());
		y = DrawInfoRow(c, content, y, "Quality", item.Quality.ToString());
		y = DrawInfoRow(c, content, y, "Value", item.Value().ToString());
		y += 4f;
		y = DrawActionRow(c, content, y, "Center Camera", MobileGlyphs.Center, delegate
		{
			CloseSheet();
			mGame.Camera.MoveTo(item.Position);
		});
		return y - startY;
	}

	private float DrawStockItemSheet(MobileCanvas c, Rectangle content, float startY)
	{
		string itemID = mStockItemID;
		if (string.IsNullOrEmpty(itemID))
		{
			return 0f;
		}
		float y = startY;
		StockManager stock = mGame.Fortress.StockManager;
		Dictionary<string, List<Item>> byMaterial = stock.ItemsByItemID(itemID);
		int total = 0;
		if (byMaterial != null)
		{
			foreach (KeyValuePair<string, List<Item>> kv in byMaterial)
			{
				total += kv.Value.Count;
			}
		}
		y = DrawInfoRow(c, content, y, "Total in stock", total.ToString());
		y = DrawSheetSection(c, content, y, "By Material");
		if (byMaterial == null || total == 0)
		{
			c.TextIn("None in stock", new Rectangle(content.Left, (int)y, content.Width, 44), 1f, MobileColors.TextSecondary, 1);
			return y - startY + 44f;
		}
		foreach (KeyValuePair<string, List<Item>> kv2 in byMaterial)
		{
			if (kv2.Value.Count <= 0)
			{
				continue;
			}
			string name = "";
			try
			{
				name = Item.Name(itemID, kv2.Key);
			}
			catch
			{
				name = kv2.Key;
			}
			Rectangle row = new Rectangle(content.Left, (int)y, content.Width, 48);
			c.ListRow(row, name, null, kv2.Value.Count + "x", -1, null, chevron: false);
			y += 48 + RowGap;
		}
		return y - startY;
	}

	private float DrawPickerSheet(MobileCanvas c, Rectangle content, float startY)
	{
		float y = startY;
		if (mPickerOptions == null)
		{
			return 0f;
		}
		for (int i = 0; i < mPickerOptions.Length; i++)
		{
			string option = mPickerOptions[i];
			bool selected = i == mPickerSelected;
			Rectangle row = new Rectangle(content.Left, (int)y, content.Width, 52);
			c.ListRow(row, option, null, null, -1, delegate
			{
				Action<int> pick = mPickerPick;
				CloseSheet();
				pick?.Invoke(i);
			}, chevron: false, selected: selected);
			y += 52 + RowGap;
		}
		return y - startY;
	}

	private void DrawToast(MobileCanvas c)
	{
		if (string.IsNullOrEmpty(mToast) || mNow > mToastUntil)
		{
			return;
		}
		int maxW = Math.Min(c.Width - 32, 440);
		float textW = c.Measure(mToast, 1f).X;
		int width = (int)Math.Min(maxW, textW + 32);
		int h = 44;
		int y = c.Height - DockH - (MobileTools.ActiveToolName() != null ? ActiveBarH : 0) - 58;
		if (y < 100)
		{
			y = 100;
		}
		Rectangle rect = new Rectangle((c.Width - width) / 2, y, width, h);
		c.Round(rect, new Color((byte)34, (byte)36, (byte)42, (byte)245), large: false);
		c.Fill(new Rectangle(rect.Left, rect.Top + 8, 3, rect.Height - 16), MobileColors.Accent);
		c.TextIn(mToast, new Rectangle(rect.Left + 14, rect.Top, rect.Width - 24, rect.Height), 1f, MobileColors.Text, 0);
	}
}
#endif
