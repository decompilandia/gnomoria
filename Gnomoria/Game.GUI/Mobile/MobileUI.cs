#if ANDROID
using System;
using System.Collections.Generic;
using System.IO;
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

	private Texture2D mTimeAtlas;

	private Texture2D mKeyedAtlas;

	private Texture2D mKeyedAtlasSource;

	private Texture2D mBlurredPreview;

	private bool mPreviewCaptureTried;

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

	private readonly List<Character> mTapCharacters = new List<Character>();
	private Character mLastTappedCharacter;
	private Vector2 mLastCharacterTap;
	private float mLastCharacterTapTime = -10;
	private float mEntityCycleUntil;

	public bool MapInputBlocked => mMode != Mode.InGame || mPages.Count > 0 || mSheet != SheetKind.None;

	private bool mShotHookApplied;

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

	private int TopH => mCanvas != null ? mCanvas.Ux(118) : 40;

	private int TabsH => mCanvas != null ? mCanvas.Ux(128) : 46;

	private int DockH => mCanvas != null ? mCanvas.Ux(210) : 56;

	private int ActiveBarH => mCanvas != null ? Math.Max(104, mCanvas.Ux(280)) : 104;

	private int HeaderH => mCanvas != null ? mCanvas.Ux(150) : 54;

	private const int SheetPad = 10;

	private int RowGap => mCanvas != null ? mCanvas.Ux(22) : 6;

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

	public static void OnGraphicsReset()
	{
		// Recreate generated textures and file-loaded fonts without losing
		// the open page, pause state, or the player's current selection.
		sInstance?.ResetGraphics();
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
		mTimeAtlas = null;
		if (mKeyedAtlas != null)
		{
			try { mKeyedAtlas.Dispose(); } catch { }
			mKeyedAtlas = null;
		}
		mKeyedAtlasSource = null;
		if (mBlurredPreview != null)
		{
			try { mBlurredPreview.Dispose(); } catch { }
			mBlurredPreview = null;
		}
		mPreviewCaptureTried = false;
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
		if (mActionAtlas == null)
		{
			Manager manager2 = mGame.GuiManager?.Manager;
			if (manager2?.Skin?.Images != null)
			{
				SkinImage actions = manager2.Skin.Images["Icon.Actions"];
				if (actions != null)
				{
					mActionAtlas = actions.Resource;
				}
				SkinImage time = manager2.Skin.Images["Icon.TimeControls"];
				if (time != null)
				{
					mTimeAtlas = time.Resource;
				}
			}
		}
	}

	public Texture2D LogoTexture => mLogo;

	public Texture2D TimeAtlas => mTimeAtlas;

	public Texture2D SpriteAtlas
	{
		get
		{
			Texture2D source = GnomanEmpire.Instance.GameDefs?.Tilesheet;
			if (source == null)
			{
				return null;
			}
			if (mKeyedAtlas != null && ReferenceEquals(mKeyedAtlasSource, source))
			{
				return mKeyedAtlas;
			}
			if (mKeyedAtlas != null)
			{
				try { mKeyedAtlas.Dispose(); } catch { }
				mKeyedAtlas = null;
			}
			mKeyedAtlasSource = source;
			try
			{
				// Desktop draws the tilesheet through PartialTint, which keys
				// opaque magenta out and treats alpha 0 as opaque. Bake that
				// into a private UI atlas so list sprites match the world's
				// look without needing a shader on the mobile canvas. Work in
				// horizontal strips to keep the temporary managed buffer small
				// on phones (a full copy would be a 67 MB LOH allocation).
				int width = source.Width;
				int height = source.Height;
				int strips = Math.Max(1, height / 32);
				int rowsPerStrip = Math.Max(1, height / strips);
				Texture2D keyed = new Texture2D(source.GraphicsDevice, width, height);
				Color[] strip = new Color[width * rowsPerStrip];
				for (int y = 0; y < height; y += rowsPerStrip)
				{
					int rows = Math.Min(rowsPerStrip, height - y);
					int count = width * rows;
					Rectangle band = new Rectangle(0, y, width, rows);
					source.GetData(0, band, strip, 0, count);
					for (int i = 0; i < count; i++)
					{
						Color c = strip[i];
						if (c.R == 255 && c.G == 0 && c.B == 255 && c.A == 255)
						{
							strip[i] = new Color(0, 0, 0, 0);
						}
						else if (c.A == 0)
						{
							strip[i] = new Color(c.R, c.G, c.B, (byte)255);
						}
					}
					keyed.SetData(0, band, strip, 0, count);
				}
				mKeyedAtlas = keyed;
				return mKeyedAtlas;
			}
			catch (Exception ex)
			{
				System.Console.WriteLine("[sprite] keyed atlas failed: " + ex.Message);
				mKeyedAtlasSource = null;
				return null;
			}
		}
	}

	/// <summary>Resolve a real item sprite (tilesheet source rect) for list rows.</summary>
	public bool TryItemSprite(string itemID, string materialID, out Rectangle source)
	{
		source = default(Rectangle);
		if (string.IsNullOrEmpty(itemID))
		{
			return false;
		}
		GameDefs defs = GnomanEmpire.Instance.GameDefs;
		ItemDef itemDef = defs?.ItemDef(itemID);
		if (itemDef?.SpriteIDs == null || itemDef.SpriteIDs.Length == 0)
		{
			return false;
		}
		for (int i = 0; i < itemDef.SpriteIDs.Length; i++)
		{
			SpriteDesc desc = itemDef.SpriteIDs[i];
			if (desc == null)
			{
				continue;
			}
			string spriteID = desc.GetSpriteID(materialID ?? string.Empty);
			if (string.IsNullOrEmpty(spriteID) || spriteID == SpriteDesc.SPRITEID_NONE)
			{
				spriteID = desc.SpriteID;
			}
			if (string.IsNullOrEmpty(spriteID) || spriteID == SpriteDesc.SPRITEID_NONE)
			{
				continue;
			}
			SpriteDef sprite = defs.SpriteDef(spriteID);
			if (sprite != null && sprite.SourceRectangle.Width > 0 && sprite.SourceRectangle.Height > 0)
			{
				source = sprite.SourceRectangle;
				return true;
			}
			if (desc.SpriteIDByMaterialID != null)
			{
				foreach (string alt in desc.SpriteIDByMaterialID.Values)
				{
					SpriteDef altSprite = defs.SpriteDef(alt);
					if (altSprite != null && altSprite.SourceRectangle.Width > 0)
					{
						source = altSprite.SourceRectangle;
						return true;
					}
				}
			}
		}
		return false;
	}

	public bool TryAnyItemSprite(IEnumerable<string> itemIDs, out Rectangle source)
	{
		source = default(Rectangle);
		if (itemIDs == null)
		{
			return false;
		}
		List<string> sorted = new List<string>(itemIDs);
		sorted.Sort(StringComparer.OrdinalIgnoreCase);
		for (int i = 0; i < sorted.Count; i++)
		{
			if (TryItemSprite(sorted[i], null, out source))
			{
				return true;
			}
		}
		return false;
	}

	public bool TryWorkshopSprite(string workshopID, out Rectangle source)
	{
		source = default(Rectangle);
		GameDefs defs = GnomanEmpire.Instance.GameDefs;
		WorkshopDef def = defs?.WorkshopDef(workshopID);
		if (def?.Tiles == null)
		{
			return false;
		}
		for (int i = 0; i < def.Tiles.Length; i++)
		{
			WorkshopTile tile = def.Tiles[i];
			if (tile?.TileParts == null)
			{
				continue;
			}
			for (int j = 0; j < tile.TileParts.Length; j++)
			{
				WorkshopTilePart part = tile.TileParts[j];
				if (part == null || string.IsNullOrEmpty(part.SpriteID) || part.SpriteID == SpriteDesc.SPRITEID_NONE)
				{
					continue;
				}
				SpriteDef sprite = defs.SpriteDef(part.SpriteID);
				if (sprite != null && sprite.SourceRectangle.Width > 0)
				{
					source = sprite.SourceRectangle;
					return true;
				}
			}
		}
		return false;
	}

	/// <summary>Blurred live-map backdrop for the main menu (captured once,
	/// downscaled 4x then upscaled with linear sampling = cheap blur).</summary>
	public Texture2D BlurredPreview(Rectangle dest)
	{
		if (mBlurredPreview != null)
		{
			return mBlurredPreview;
		}
		if (mPreviewCaptureTried)
		{
			return null;
		}
		GraphicsDevice previewDevice = mGame.GraphicsDevice;
		if (previewDevice == null)
		{
			return null;
		}
		mPreviewCaptureTried = true;
		GraphicsDevice device = previewDevice;
		// Pre-blurred real screenshot shipped with Content/UI: matches the
		// approved mock and works on a fresh install where no world exists.
		try
		{
			string path = FindContentFile("MobileMenuPreview.png");
			if (path != null)
			{
				using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read))
				{
					mBlurredPreview = Texture2D.FromStream(device, fs);
				}
				if (mBlurredPreview != null)
				{
					return mBlurredPreview;
				}
			}
		}
		catch (Exception ex)
		{
			System.Console.WriteLine("[mobile] preview file failed: " + ex.Message);
		}
		try
		{
			if (mGame.World?.Region != null && mGame.Map != null)
			{
				int bw = device.PresentationParameters.BackBufferWidth;
				int bh = device.PresentationParameters.BackBufferHeight;
				int tw = Math.Max(64, bw / 4);
				int th = Math.Max(64, bh / 4);
				RenderTarget2D rt = new RenderTarget2D(device, tw, th, false, SurfaceFormat.Color, DepthFormat.None, 0, RenderTargetUsage.PreserveContents);
				device.SetRenderTarget(rt);
				device.Clear(MobileColors.Bg);
				using (SpriteBatch batch = new SpriteBatch(device))
				{
					batch.Begin(SpriteSortMode.Deferred, BlendState.NonPremultiplied, SamplerState.PointClamp, null, null, null, Matrix.CreateScale((float)tw / bw, (float)th / bh, 1f) * mGame.Camera.Transform);
					mGame.World.Draw(batch);
					batch.End();
				}
				device.SetRenderTarget(null);
				mBlurredPreview = rt;
				return rt;
			}
		}
		catch (Exception ex2)
		{
			System.Console.WriteLine("[mobile] preview capture failed: " + ex2.Message);
		}
		return null;
	}

	private static string FindContentFile(string name)
	{
		string[] candidates = new string[]
		{
			Path.Combine(GamePaths.ContentRoot ?? "Content", "UI", name),
			Path.Combine(GamePaths.ContentRoot ?? "Content", name),
			Path.Combine(AppContext.BaseDirectory ?? ".", "Content", "UI", name),
			Path.Combine(AppContext.BaseDirectory ?? ".", "Content", name)
		};
		foreach (string candidate in candidates)
		{
			if (File.Exists(candidate))
			{
				return candidate;
			}
		}
		return null;
	}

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
			CloseSheet();
			mEntityCycleUntil = 0;
			PushPage(new WorkshopPage(this, workshop));
		}
	}

	/// <summary>All ready objects use mobile pages, including embedded walls/floors/axles.</summary>
	public bool OpenObjectDetail(GameEntity entity)
	{
		if (entity is Workshop workshop) { OpenWorkshopDetail(workshop); return true; }
		if (!(entity is Construction) && !(entity is StorageContainer)) return false;
		CloseSheet();
		mEntityCycleUntil = 0;
		PushPage(new ObjectPage(this, entity));
		return true;
	}

	public void ReturnToMap()
	{
		CloseSheet();
		while (mPages.Count > 0) PopPage();
	}

	public static List<GameEntity> CellObjects(MapCell cell)
	{
		List<GameEntity> objects = new List<GameEntity>();
		if (cell == null) return objects;
		void Add(GameEntity entity) { if (entity != null && !objects.Contains(entity)) objects.Add(entity); }
		Add(cell.EmbeddedWall);
		Add(cell.EmbeddedFloor);
		Add(cell.Axle);
		if (cell.Objects != null) foreach (GameEntity entity in cell.Objects) Add(entity);
		return objects;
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
		mPageScroll["page:" + page.Key] = 0f;
		page.OnEnter();
	}

	public void ResetPageScroll(MobilePage page) { mPageScroll["page:" + page.Key] = 0f; }

	public void PopPage()
	{
		if (mPages.Count == 0)
		{
			return;
		}
		MobilePage top = mPages[mPages.Count - 1];
		mPages.RemoveAt(mPages.Count - 1);
		mPageScroll.Remove("page:" + top.Key);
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
		ApplyShotHook();
		if (mPendingExit != null && mPendingExit.IsCompleted)
		{
			mPendingExit = null;
			mGame.MoveToMainMenu();
		}
		mDragZones.Clear();
		mDragZones.AddRange(mLastZones);
		UpdateTouch();
		if (XnaInput.MouseHelper.WorldTouchCanceled || XnaInput.MouseHelper.MultiTouchActive) mEntityCycleUntil = 0;
		if (mEntityCycleUntil > 0 && mNow >= mEntityCycleUntil && mTouchId == -1)
		{
			mEntityCycleUntil = 0;
			if (!MapInputBlocked && mGame.Region?.TileSelectionManager.NextJob == JobType.Invalid && mLastTappedCharacter != null && !mLastTappedCharacter.IsOffMap)
				OpenCharacterActions(mLastTappedCharacter);
		}
	}

	private void ApplyShotHook()
	{
		if (mShotHookApplied)
		{
			return;
		}
		string screen = Environment.GetEnvironmentVariable("GNOMORIA_SHOT");
		if (string.IsNullOrEmpty(screen) || screen == "menu")
		{
			mShotHookApplied = true;
			return;
		}
		if (screen == "newgame" || screen == "load" || screen == "options")
		{
			if (mMode != Mode.MainMenu || mPages.Count == 0)
			{
				return;
			}
			try
			{
				if (screen == "newgame")
				{
					PushPage(new NewGamePage(this));
				}
				else if (screen == "load")
				{
					PushPage(new LoadPage(this, fallen: false));
				}
				else
				{
					PushPage(new OptionsPage(this));
				}
				mShotHookApplied = true;
				System.Console.WriteLine("[shot] opened " + screen);
			}
			catch (Exception ex)
			{
				mShotHookApplied = true;
				System.Console.WriteLine("[shot] failed " + screen + ": " + ex.Message);
			}
			return;
		}
		if (mMode != Mode.InGame || mGame.World?.Region == null || mGame.Map == null || mGame.Fortress == null)
		{
			return;
		}
		if (mPages.Count > 0 || mSheet != SheetKind.None)
		{
			return;
		}
		try
		{
			switch (screen)
			{
			case "pause":
				PushPage(new PausePage(this));
				break;
			case "tools":
				OpenToolCategory(2);
				break;
			case "tile":
			{
				Vector3 pos = TileShotPosition();
				OpenTileInfoSheet(pos);
				System.Console.WriteLine("[shot] tile pos " + pos);
				break;
			}
			case "folk":
				PushPage(new PopulationPage(this));
				break;
			case "goods":
				PushPage(new StocksPage(this));
				break;
			case "keep":
				PushPage(new KingdomPage(this));
				break;
			case "army":
				PushPage(new MilitaryPage(this));
				break;
			case "log":
				PushPage(new EventsPage(this));
				break;
			case "character":
			{
				Character character = FirstPlayerCharacter();
				if (character == null)
				{
					return;
				}
				PushPage(new CharacterPage(this, character));
				System.Console.WriteLine("[shot] character " + character.Name());
				break;
			}
			default:
				System.Console.WriteLine("[shot] unknown screen " + screen);
				break;
			}
			if (Environment.GetEnvironmentVariable("GNOMORIA_SHOT_SAVE") == "1")
			{
				// Exercises the real save path (the one that used to pop the
				// desktop menu stack and un-hide the old HUD on device).
				mGame.GuiManager?.HUD?.SaveGame();
				System.Console.WriteLine("[shot] save path exercised");
			}
			mShotHookApplied = true;
			System.Console.WriteLine("[shot] opened " + screen);
		}
		catch (Exception ex2)
		{
			mShotHookApplied = true;
			System.Console.WriteLine("[shot] failed " + screen + ": " + ex2.Message);
		}
	}

	private Vector3 TileShotPosition()
	{
		Character character = FirstPlayerCharacter();
		if (character != null)
		{
			Vector3 position = character.Position;
			return new Vector3((int)position.X, (int)position.Y, (int)position.Z);
		}
		Map map = mGame.Map;
		return new Vector3(map.mMapWidth / 2, map.mMapHeight / 2, mGame.Camera != null ? (int)mGame.Camera.Level.Value : 0);
	}

	private Character FirstPlayerCharacter()
	{
		Faction faction = mGame.World?.AIDirector?.PlayerFaction;
		if (faction == null)
		{
			return null;
		}
		foreach (KeyValuePair<uint, Character> member in faction.Members)
		{
			if (member.Value != null)
			{
				return member.Value;
			}
		}
		return null;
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
		// Shared snapshot from MouseHelper.Update (single GetState per frame).
		TouchCollection touches = XnaInput.MouseHelper.CurrentTouches;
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
		if (!mTouchOnUi && !mTouchMoved && !mLongFired && !XnaInput.MouseHelper.WorldTouchCanceled && !XnaInput.MouseHelper.MultiTouchActive
			&& mMode == Mode.InGame && mPages.Count == 0 && mSheet == SheetKind.None && mGame.Region?.TileSelectionManager.NextJob == JobType.Invalid)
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
		int railSize = mCanvas != null ? mCanvas.Ux(132) : 40;
		int railMargin = mCanvas != null ? mCanvas.Ux(36) : 4;
		int railSpan = railSize * 3 + (mCanvas != null ? mCanvas.Ux(18) : 6) * 2;
		if (x > w - railMargin - railSize && y > h / 2 - railSpan / 2 && y < h / 2 + railSpan / 2)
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

	public void OpenToolCategory(int index)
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

	public void OpenConstructionPicker(List<string> ids)
	{
		CloseSheet();
		PushPage(new ConstructionPickerPage(this, ids));
	}

	public void OpenDesignation(Designation designation)
	{
		CloseSheet();
		PushPage(new DesignationPage(this, designation));
	}

	/// <summary>Hit test drawn character positions in screen pixels before falling back to terrain.</summary>
	public bool TrySelectCharacter(Vector2 screen)
	{
		Camera camera = mGame.Camera;
		if (camera == null || mGame.EntityManager == null) return false;
		float scale = mGame.Settings.UIScale;
		float radius = 28f * scale;
		mTapCharacters.Clear();
		foreach (GameEntity entity in mGame.EntityManager.Entities.Values)
		{
			if (!(entity is Character character) || character.IsOffMap || !camera.IsCellVisible(character.Position)) continue;
			Vector2 center = Vector2.Transform(camera.MapIndexToScreenCoords(character.Position), camera.Transform);
			center.Y -= mGame.Map.TileSet.mTileSize.Y * camera.Zoom * 0.5f;
			if (Vector2.DistanceSquared(center, screen) <= radius * radius) mTapCharacters.Add(character);
		}
		mTapCharacters.Sort((a, b) =>
		{
			Vector2 pa = Vector2.Transform(camera.MapIndexToScreenCoords(a.Position), camera.Transform);
			Vector2 pb = Vector2.Transform(camera.MapIndexToScreenCoords(b.Position), camera.Transform);
			float offset = mGame.Map.TileSet.mTileSize.Y * camera.Zoom * 0.5f;
			pa.Y -= offset; pb.Y -= offset;
			int comparison = Vector2.DistanceSquared(pa, screen).CompareTo(Vector2.DistanceSquared(pb, screen));
			return comparison != 0 ? comparison : a.ID.CompareTo(b.ID);
		});
		if (mTapCharacters.Count == 0) return false;
		int index = 0;
		if (mNow - mLastCharacterTapTime < 1.5f && Vector2.DistanceSquared(screen, mLastCharacterTap) <= radius * radius)
			index = (mTapCharacters.IndexOf(mLastTappedCharacter) + 1) % mTapCharacters.Count;
		mLastTappedCharacter = mTapCharacters[index];
		mLastCharacterTap = screen;
		mLastCharacterTapTime = mNow;
		// Leave the map available briefly for repeated taps, then open the character sheet.
		mEntityCycleUntil = mNow + 0.35f;
		Toast(mLastTappedCharacter.Name() + (mTapCharacters.Count > 1 ? " | tap again to cycle" : ""));
		return true;
	}

	private void OpenCellSheetAt(Vector3 pos)
	{
		MapCell cell = mGame.Map?.GetCell(pos);
		List<GameEntity> objects = CellObjects(cell);
		// A ready object's primary action is available on the first tap on any footprint tile.
		if ((cell?.Characters == null || cell.Characters.Count == 0) && objects.Count == 1 && OpenObjectDetail(objects[0])) return;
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

	public void OpenTileInfoSheet(Vector3 pos)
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

	public void OpenItemDetail(Item item)
	{
		if (!OpenObjectDetail(item)) OpenItemSheet(item);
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
				if (mSheet != SheetKind.None)
				{
					mCanvas.Hits.Clear();
					mCanvas.Zones.Clear();
					DrawSheet(mCanvas);
				}
			}
			else
			{
				int hitBase = mCanvas.Hits.Count;
				DrawTouchPreview(mCanvas);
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
		c.Background(new Rectangle(0, 0, w, h));
		int cy = h / 2;
		c.TextIn("GNOMORIA", new Rectangle(20, cy - c.Ux(150), w - 40, c.Ux(118)), MobileCanvas.SizeTitle(c.U) * 1.6f, MobileTextStyle.Bold, MobileColors.Text, 1);
		c.Fill(new Rectangle((w - c.Ux(520)) / 2, cy - c.Ux(16), c.Ux(520), Math.Max(2, c.Ux(4))), MobileColors.Accent);
		c.TextIn(mLoadingText, new Rectangle(20, cy + c.Ux(8), w - 40, c.Ux(80)), c.SizeSmallPx, MobileTextStyle.Regular, MobileColors.Muted, 1);
		int dots = (int)(mNow * 2f) % 4;
		string spinner = new string('.', Math.Max(1, dots));
		c.TextIn(spinner, new Rectangle(20, cy + c.Ux(96), w - 40, c.Ux(60)), c.SizeBodyPx, MobileTextStyle.Bold, MobileColors.Accent, 1);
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
			c.TextIn(percent, new Rectangle(20, cy + c.Ux(160), w - 40, c.Ux(60)), c.SizeSmallPx, MobileTextStyle.Regular, MobileColors.Muted, 1);
		}
	}

	private void DrawTouchPreview(MobileCanvas c)
	{
		TileSelectionManager selection = mGame.Region?.TileSelectionManager;
		Camera camera = mGame.Camera;
		if (selection == null || camera == null || MapInputBlocked) return;
		float sx = (float)c.Width / Math.Max(1, mGame.GraphicsDevice.PresentationParameters.BackBufferWidth);
		float sy = (float)c.Height / Math.Max(1, mGame.GraphicsDevice.PresentationParameters.BackBufferHeight);
		if (selection.TouchHasPreview)
		{
			Vector3[] corners = selection.TouchPreviewCorners();
			Vector2[] points = new Vector2[4];
			for (int i = 0; i < 4; i++)
			{
				Vector2 p = Vector2.Transform(camera.MapIndexToScreenCoords(corners[i]), camera.Transform);
				points[i] = new Vector2(p.X * sx, p.Y * sy);
			}
			Color color = selection.TouchPlacementValid ? MobileColors.Accent : new Color(235, 100, 90);
			for (int i = 0; i < 4; i++) c.Line(points[i], points[(i + 1) % 4], color, Math.Max(2, c.Ux(5)));
		}
		if (mEntityCycleUntil > 0 && mLastTappedCharacter != null)
		{
			Vector2 p = Vector2.Transform(camera.MapIndexToScreenCoords(mLastTappedCharacter.Position), camera.Transform);
			p = new Vector2(p.X * sx, p.Y * sy);
			float r = c.Ux(36);
			c.Line(p - new Vector2(r, 0), p - new Vector2(0, r / 2), MobileColors.Accent, 2);
			c.Line(p - new Vector2(0, r / 2), p + new Vector2(r, 0), MobileColors.Accent, 2);
			c.Line(p + new Vector2(r, 0), p + new Vector2(0, r / 2), MobileColors.Accent, 2);
			c.Line(p + new Vector2(0, r / 2), p - new Vector2(r, 0), MobileColors.Accent, 2);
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
			body = new Rectangle(0, 0, w, h);
		}
		else
		{
			c.Background(new Rectangle(0, 0, w, h));
			DrawPageHeader(c, page);
			int margin = c.Ux(36);
			body = new Rectangle(margin, HeaderH + c.Ux(16), Math.Max(40, w - margin * 2), Math.Max(0, h - HeaderH - c.Ux(22)));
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
		c.Fill(new Rectangle(0, 0, w, HeaderH), new Color(32, 39, 48, 255));
		c.Fill(new Rectangle(0, HeaderH, w, Math.Max(2, c.Ux(3))), MobileColors.Edge);
		c.Fill(new Rectangle(0, HeaderH + Math.Max(2, c.Ux(3)), w, Math.Max(1, c.Ux(2))), MobileColors.AccentD);
		if (page.ShowBack)
		{
			Rectangle back = new Rectangle(0, 0, c.Ux(150), HeaderH);
			int cx1 = c.Ux(70);
			int cx2 = c.Ux(38);
			int cy = HeaderH / 2;
			int arm = c.Ux(30);
			float thick = Math.Max(2f, c.Ux(9));
			c.Line(new Vector2(cx1, cy - arm), new Vector2(cx2, cy), MobileColors.Text, thick);
			c.Line(new Vector2(cx2, cy), new Vector2(cx1, cy + arm), MobileColors.Text, thick);
			c.Hit(back, BackFromPage);
		}
		c.TextIn(page.Title, new Rectangle(0, 0, w, HeaderH), MobileCanvas.SizeTitle(c.U), MobileTextStyle.Bold, MobileColors.Text, 1);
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
		c.Fill(new Rectangle(0, TopH, w, Math.Max(1, c.Ux(3))), MobileColors.Edge);
		string clock = ShortDate(region.DayOfSeasonString()) + "  " + region.TimeString();
		float clockTextW = c.Measure(clock, c.SizeBodyPx, MobileTextStyle.Bold).X;
		int clockX = c.Ux(36);
		int clockW = (int)clockTextW + c.Ux(48);
		Rectangle clockHit = new Rectangle(0, 0, clockX + clockW, TopH);
		c.TextIn(clock, new Rectangle(clockX, 0, clockW, TopH), c.SizeBodyPx, MobileTextStyle.Bold, MobileColors.Text, 0);
		c.Hit(clockHit, delegate
		{
			PushPage(new PausePage(this));
		});
		// right side: drink then food (mock order: food green left, drink blue right)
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
		int right = w - c.Ux(36);
		right = DrawStockChip(c, right, drink.ToString(), drink == 0 ? MobileColors.Negative : MobileColors.Blue, MobileColors.Blue);
		right = DrawStockChip(c, right, food.ToString(), food == 0 ? MobileColors.Negative : MobileColors.Green, MobileColors.Green);
		// center controls: gold play/pause button + speed chip
		int btnH = c.Ux(84);
		int playW = c.Ux(84);
		int speedW = c.Ux(112);
		int y = (TopH - btnH) / 2;
		int totalW = playW + c.Ux(14) + speedW;
		int cx = w / 2;
		int controlsLeft = cx - totalW / 2;
		Rectangle pauseRect = new Rectangle(controlsLeft, y, playW, btnH);
		Rectangle speedRect = new Rectangle(pauseRect.Right + c.Ux(14), y, speedW, btnH);
		bool paused = world.Paused.Value;
		float speed = world.GameSpeed.Value;
		c.Panel(pauseRect, paused ? MobileColors.Accent : MobileColors.Surface2, c.Ux(14));
		if (mTimeAtlas != null)
		{
			Rectangle src = paused ? new Rectangle(0, 0, 16, 16) : new Rectangle(0, 16, 16, 16);
			Color tint = paused ? new Color(32, 26, 12, 255) : MobileColors.Text;
			int iconSize = c.Ux(44);
			c.DrawAtlasCrisp(mTimeAtlas, src, new Rectangle(pauseRect.Left + (pauseRect.Width - iconSize) / 2, pauseRect.Top + (pauseRect.Height - iconSize) / 2, iconSize, iconSize), tint);
		}
		else
		{
			c.DrawGlyph(paused ? MobileGlyphs.Play : MobileGlyphs.Pause, new Rectangle(pauseRect.Left + c.Ux(22), pauseRect.Top + c.Ux(18), pauseRect.Width - c.Ux(44), pauseRect.Height - c.Ux(36)), paused ? MobileColors.DarkText : MobileColors.Text);
		}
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
		c.Panel(speedRect, MobileColors.Surface2, c.Ux(14));
		c.TextIn(speedText, speedRect, c.SizeBodyPx, MobileTextStyle.Bold, MobileColors.Text, 1);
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

	private int DrawStockChip(MobileCanvas c, int right, string value, Color dotColor, Color textColor)
	{
		// Mock: small colored dot + bold number, no chip background.
		float valueW = c.Measure(value, c.SizeBodyPx, MobileTextStyle.Bold).X;
		int dot = c.Ux(26);
		int w = dot + c.Ux(14) + (int)valueW;
		Rectangle rect = new Rectangle(right - w, 0, w, TopH);
		int dotX = rect.Left;
		int dotY = (TopH - dot) / 2;
		c.Panel(new Rectangle(dotX, dotY, dot, dot), dotColor, dot / 2);
		c.TextIn(value, new Rectangle(dotX + dot + c.Ux(14), 0, (int)valueW + c.Ux(24), TopH), c.SizeBodyPx, MobileTextStyle.Bold, textColor, 0);
		c.Hit(rect, delegate
		{
			PushPage(new StocksPage(this));
		});
		return rect.Left - c.Ux(36);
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
		c.Fill(new Rectangle(0, y, w, TabsH), new Color(24, 28, 34, 225));
		c.Fill(new Rectangle(0, y + TabsH, w, Math.Max(1, c.Ux(3))), MobileColors.Edge);
		string[] labels = new string[6] { "Keep", "Goods", "Folk", "Army", "Log", "Help" };
		// Original game atlas tiles: shield (guard area 0,96), cube (build 32,64),
		// chair/person tile (320,32), crossed tools (32,96 patrol/shield row),
		// scroll-ish (128,32) deer? use documented tiles below, ? fallback glyph.
		Rectangle[] tiles = new Rectangle[6]
		{
			new Rectangle(0, 96, 32, 32),
			new Rectangle(32, 64, 32, 32),
			new Rectangle(320, 32, 32, 32),
			new Rectangle(32, 96, 32, 32),
			new Rectangle(224, 32, 32, 32),
			new Rectangle(0, 0, 32, 32)
		};
		int[] glyphs = new int[6] { MobileGlyphs.Kingdom, MobileGlyphs.Stocks, MobileGlyphs.Population, MobileGlyphs.Military, MobileGlyphs.Save, MobileGlyphs.Help };
		int cellW = w / 6;
		int startX = (w - cellW * 6) / 2;
		int iconSize = c.Ux(52);
		int labelY = iconSize + c.Ux(22);
		for (int i2 = 0; i2 < 6; i2++)
		{
			Rectangle cell = new Rectangle(startX + i2 * cellW, y, cellW, TabsH);
			int index = i2;
			bool active = PageIsOpen(index);
			if (active)
			{
				c.Fill(new Rectangle(cell.Left + c.Ux(8), cell.Top + c.Ux(6), cell.Width - c.Ux(16), cell.Height - c.Ux(12)), new Color(216, 164, 65, 36));
				c.Fill(new Rectangle(cell.Left + c.Ux(16), cell.Bottom - Math.Max(2, c.Ux(4)), cell.Width - c.Ux(32), Math.Max(2, c.Ux(4))), MobileColors.Accent);
			}
			Color color = active ? MobileColors.Accent : MobileColors.Text;
			Rectangle iconRect = new Rectangle(cell.Left + (cell.Width - iconSize) / 2, cell.Top + c.Ux(14), iconSize, iconSize);
			if (mActionAtlas != null && i2 < 4)
			{
				DrawAtlas(mActionAtlas, tiles[i2], iconRect);
			}
			else
			{
				Rectangle glyphRect = new Rectangle(iconRect.Left + c.Ux(6), iconRect.Top + c.Ux(6), iconRect.Width - c.Ux(12), iconRect.Height - c.Ux(12));
				c.DrawGlyph(glyphs[i2], glyphRect, active ? MobileColors.Accent : MobileColors.Muted);
			}
			c.TextIn(labels[i2], new Rectangle(cell.Left, cell.Top + labelY, cell.Width, c.Ux(44)), c.SizeSmallPx, MobileTextStyle.Regular, color, 1);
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
			int barH = ActiveBarH - c.Ux(16);
			Rectangle bar = new Rectangle(c.Ux(36), bottom - ActiveBarH + c.Ux(8), w - c.Ux(72), barH);
			c.Panel(bar, MobileColors.Surface, c.Ux(16));
			c.Fill(new Rectangle(bar.Left + c.Ux(2), bar.Top + c.Ux(10), Math.Max(2, c.Ux(3)), Math.Max(0, bar.Height - c.Ux(20))), MobileColors.Accent);
			TileSelectionManager selection = mGame.Region.TileSelectionManager;
			c.TextIn("Tool: " + activeTool, new Rectangle(bar.Left + c.Ux(24), bar.Top + c.Ux(6), bar.Width - c.Ux(48), c.Ux(60)), c.SizeBodyPx, MobileTextStyle.Bold, MobileColors.Text);
			c.TextIn(selection.TouchStatus, new Rectangle(bar.Left + c.Ux(24), bar.Top + c.Ux(66), bar.Width - c.Ux(48), c.Ux(52)), c.SizeSmallPx, MobileTextStyle.Regular, MobileColors.Muted);
			int actionCount = selection.TouchRotatable ? 3 : 2;
			int gap = c.Ux(16);
			int buttonW = (bar.Width - gap * (actionCount + 1)) / actionCount;
			Rectangle cancel = new Rectangle(bar.Left + gap, bar.Top + c.Ux(126), buttonW, Math.Max(44, c.Ux(124)));
			c.SecondaryButton(cancel, "Cancel", MobileTools.CancelActiveTool);
			if (selection.TouchRotatable)
			{
				Rectangle rotate = new Rectangle(cancel.Right + gap, cancel.Top, buttonW, cancel.Height);
				c.SecondaryButton(rotate, "Rotate", selection.RotateTouchPreview);
			}
			Rectangle confirm = new Rectangle(bar.Right - gap - buttonW, cancel.Top, buttonW, cancel.Height);
			if (selection.TouchCanConfirm) c.PrimaryButton(confirm, "Confirm", selection.ConfirmTouchSelection);
			else
			{
				c.Panel(confirm, MobileColors.Surface2, c.Ux(16));
				c.TextIn("Confirm", confirm, c.SizeBodyPx, MobileTextStyle.Bold, MobileColors.TextDim, 1);
			}
		}
		c.Fill(new Rectangle(0, bottom, w, DockH), new Color(24, 28, 34, 240));
		c.Fill(new Rectangle(0, bottom, w, Math.Max(1, c.Ux(3))), MobileColors.Edge);
		List<MobileToolCategory> categories = MobileTools.Categories;
		int count = categories.Count;
		int tileW = c.Ux(124);
		int tileH = c.Ux(124);
		int cellW = Math.Max(1, w / count);
		int tileY = bottom + c.Ux(22);
		for (int i2 = 0; i2 < count; i2++)
		{
			MobileToolCategory category = categories[i2];
			int centerX = cellW * i2 + cellW / 2;
			Rectangle tile = new Rectangle(centerX - tileW / 2, tileY, tileW, tileH);
			int index = i2;
			c.Panel(tile, MobileColors.Surface2, c.Ux(18));
			if (mActionAtlas != null)
			{
				int iconSize = c.Ux(78);
				DrawAtlas(mActionAtlas, category.Icon, new Rectangle(tile.Left + (tile.Width - iconSize) / 2, tile.Top + (tile.Height - iconSize) / 2, iconSize, iconSize));
			}
			else
			{
				DrawGlyphFallback(c, MobileGlyphs.Workshop, tile, c.Ux(62));
			}
			c.TextIn(category.Label, new Rectangle(cellW * i2, tile.Bottom + c.Ux(8), cellW, c.Ux(52)), c.SizeSmallPx, MobileTextStyle.Regular, MobileColors.Text, 1);
			c.Hit(new Rectangle(cellW * i2, bottom + c.Ux(14), cellW, DockH - c.Ux(14)), delegate
			{
				OpenToolCategory(index);
			});
		}
	}

	private void DrawGlyphFallback(MobileCanvas c, int glyph, Rectangle tile, int size)
	{
		c.DrawGlyph(glyph, new Rectangle(tile.Left + (tile.Width - size) / 2, tile.Top + (tile.Height - size) / 2, size, size), MobileColors.Accent);
	}

	private void DrawAtlas(Texture2D atlas, Rectangle source, Rectangle dest, Color? tint = null)
	{
		if (atlas != null && dest.Width > 0 && dest.Height > 0)
		{
			mCanvas.DrawAtlasCrisp(atlas, source, dest, tint ?? Color.White);
		}
	}

	private void DrawRail(MobileCanvas c, int w, int h)
	{
		int size = c.Ux(132);
		int gap = c.Ux(18);
		int x = w - size - c.Ux(36);
		int top = h / 2 - (size * 3 + gap * 2) / 2;
		Rectangle center = new Rectangle(x, top, size, size);
		Rectangle zup = new Rectangle(x, top + size + gap, size, size);
		Rectangle zdown = new Rectangle(x, top + (size + gap) * 2, size, size);
		c.Panel(center, MobileColors.Surface, c.Ux(18));
		int glyphSize = c.Ux(52);
		c.DrawGlyph(MobileGlyphs.Center, new Rectangle(center.Left + (center.Width - glyphSize) / 2, center.Top + (center.Height - glyphSize) / 2, glyphSize, glyphSize), MobileColors.Accent);
		c.Hit(center, CenterCamera);
		c.Panel(zup, MobileColors.Surface, c.Ux(18));
		c.TextIn("Z+", zup, c.SizeH1Px, MobileTextStyle.Bold, MobileColors.Text, 1);
		c.Hit(zup, delegate
		{
			ChangeLevel(-1);
		});
		c.Panel(zdown, MobileColors.Surface, c.Ux(18));
		c.TextIn("Z-", zdown, c.SizeH1Px, MobileTextStyle.Bold, MobileColors.Text, 1);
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
		mGame.Region?.TileSelectionManager.ClearTouchPreview();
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
		int sheetW = Math.Min(w, c.Ux(1080));
		int height = ComputeSheetHeight(c, h);
		int left = (w - sheetW) / 2;
		int top = h - height + (int)mSheetDrag;
		Rectangle panel = new Rectangle(left, top, sheetW, height);
		c.Panel(panel, MobileColors.Surface, c.Ux(20));
		int handleW = c.Ux(72);
		Rectangle handle = new Rectangle(panel.Left + (panel.Width - handleW) / 2, panel.Top + c.Ux(12), handleW, Math.Max(2, c.Ux(6)));
		c.Round(handle, MobileColors.Muted, c.Ux(3));
		Rectangle header = new Rectangle(panel.Left, panel.Top + c.Ux(24), panel.Width, (int)c.SizeH1Px + c.Ux(28));
		string title = SheetTitle();
		c.TextIn(title, new Rectangle(header.Left + c.Ux(110), header.Top, header.Width - c.Ux(220), header.Height), c.SizeH1Px, MobileTextStyle.Bold, MobileColors.Text, 1);
		bool hasHistory = mMenuHistory.Count > 0;
		int closeSize = c.Ux(88);
		Rectangle close = new Rectangle(header.Right - closeSize - c.Ux(20), header.Top + (header.Height - closeSize) / 2, closeSize, closeSize);
		c.Panel(close, MobileColors.Surface2, c.Ux(16));
		c.DrawGlyph(hasHistory ? MobileGlyphs.Back : MobileGlyphs.Close, new Rectangle(close.Left + c.Ux(22), close.Top + c.Ux(22), close.Width - c.Ux(44), close.Height - c.Ux(44)), MobileColors.Text);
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
		int contentTop = header.Bottom + c.Ux(10);
		int contentH = panel.Bottom - contentTop - c.Ux(16);
		Rectangle content = new Rectangle(panel.Left + c.Ux(20), contentTop, panel.Width - c.Ux(40), Math.Max(4, contentH));
		mSheetContentRect = content;
		mSheetPanelRect = panel;
		mSheetHeaderRect = new Rectangle(panel.Left, panel.Top, panel.Width, c.Ux(28) + (int)c.SizeH1Px + c.Ux(28));
			float scroll = mSheetScroll;
		float startY = content.Top + c.Ux(6) - scroll;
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
			int desired = c.Ux(170) + count * (SheetRow(c) + RowGap);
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
		int cols = content.Width >= c.Ux(900) ? 5 : (content.Width >= c.Ux(600) ? 4 : 3);
		int gap = c.Ux(18);
		int cellW = (content.Width - gap * (cols - 1)) / cols;
		int tileH = c.Ux(232);
		int iconSize = c.Ux(84);
		float y = startY;
		for (int i = 0; i < tools.Count; i++)
		{
			int col = i % cols;
			int row = i / cols;
			Rectangle cell = new Rectangle(content.Left + col * (cellW + gap), (int)(y + row * (tileH + gap)), cellW, tileH);
			MobileTool tool = tools[i];
			c.Panel(cell, MobileColors.Surface, c.Ux(16));
			if (mActionAtlas != null)
			{
				DrawAtlas(mActionAtlas, tool.Icon, new Rectangle(cell.Left + (cell.Width - iconSize) / 2, cell.Top + c.Ux(22), iconSize, iconSize));
			}
			else
			{
				c.DrawGlyph(MobileGlyphs.Workshop, new Rectangle(cell.Left + (cell.Width - iconSize) / 2, cell.Top + c.Ux(22), iconSize, iconSize), MobileColors.Accent);
			}
			c.TextIn(tool.Label, new Rectangle(cell.Left + c.Ux(10), cell.Top + c.Ux(120), cell.Width - c.Ux(20), c.Ux(96)), c.SizeSmallPx, MobileTextStyle.Regular, MobileColors.Text, 1);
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
			c.TextIn("No actions", new Rectangle(content.Left, (int)y, content.Width, c.Ux(88)), c.SizeBodyPx, MobileTextStyle.Regular, MobileColors.Muted, 1);
			return c.Ux(88);
		}
		foreach (MobileAction action in actions)
		{
			MobileAction item = action;
			Rectangle row = new Rectangle(content.Left, (int)y, content.Width, SheetRow(c));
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
			y += SheetRow(c) + RowGap;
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
			c.TextIn("Nothing here", new Rectangle(content.Left, (int)y, content.Width, c.Ux(88)), c.SizeBodyPx, MobileTextStyle.Regular, MobileColors.Muted, 1);
			return c.Ux(88);
		}
		foreach (GameEntity entity in CellObjects(cell))
		{
			if (!(entity is Workshop) && !(entity is Construction) && !(entity is StorageContainer)) continue;
			GameEntity captured = entity;
			string action = entity is Workshop ? "Production queue" : entity is StorageContainer || entity is ConstructedContainer ? "Contents" : "Controls & details";
			Rectangle objectRow = new Rectangle(content.Left, (int)y, content.Width, SheetRow(c));
			c.ListRow(objectRow, entity.Name(), action, null, -1, () => OpenObjectDetail(captured), chevron: true);
			y += SheetRow(c) + RowGap;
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
		c.TextIn(headline, new Rectangle(content.Left + c.Ux(8), (int)y, content.Width - c.Ux(16), c.Ux(64)), c.SizeH1Px, MobileTextStyle.Bold, MobileColors.Accent);
		y += c.Ux(74);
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
				Designation designation = cell.Designation;
				y = DrawActionRow(c, content, y, "Zone settings", MobileGlyphs.Kingdom, () => OpenDesignation(designation));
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
				Rectangle row = new Rectangle(content.Left, (int)y, content.Width, SheetRow(c));
				c.ListRow(row, captured.NameAndTitle(), "Gnome", null, -1, delegate
				{
					OpenCharacterActions(captured);
				}, chevron: true, spriteCharacter: captured);
				y += SheetRow(c) + RowGap;
			}
		}
		if (cell.Objects != null && cell.Objects.Count > 0)
		{
			y = DrawSheetSection(c, content, y, "Objects");
			foreach (GameEntity obj in cell.Objects)
			{
				if (obj == null || obj is Workshop || obj is Construction || obj is StorageContainer)
				{
					continue;
				}
				Rectangle row = new Rectangle(content.Left, (int)y, content.Width, SheetRow(c));
				if (obj is Item item)
				{
					Item it = item;
					Action openItem = delegate
					{
						OpenItemSheet(it);
					};
					if (TryItemSprite(it.ItemID, it.MaterialID, out Rectangle isrc))
					{
						c.ListRow(row, it.Name(), "Item", null, -1, openItem, chevron: true, spriteAtlas: SpriteAtlas, spriteSource: isrc);
					}
					else
					{
						c.ListRow(row, it.Name(), "Item", null, MobileGlyphs.Stocks, openItem, chevron: true);
					}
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
				y += SheetRow(c) + RowGap;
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

	private static int SheetRow(MobileCanvas c)
	{
		return c.Ux(132);
	}

	private float DrawInfoRow(MobileCanvas c, Rectangle content, float y, string label, string value)
	{
		Rectangle row = new Rectangle(content.Left, (int)y, content.Width, SheetRow(c));
		c.ListRow(row, label, null, value, -1, null, chevron: false);
		return y + SheetRow(c) + RowGap;
	}

	private float DrawSheetSection(MobileCanvas c, Rectangle content, float y, string title)
	{
		Rectangle header = new Rectangle(content.Left, (int)y, content.Width, c.Ux(62));
		c.SectionHeader(header, title);
		return y + c.Ux(66);
	}

	private float DrawCharacterSheet(MobileCanvas c, Rectangle content, float startY)
	{
		Character character = mSheetCharacter;
		if (character == null)
		{
			return 0f;
		}
		float y = startY;
		// Character picking keeps its cycling priority. A worker standing in the
		// workshop must still leave production reachable from the first sheet.
		foreach (GameEntity entity in CellObjects(character.Cell()))
		{
			if (!(entity is Workshop) && !(entity is Construction) && !(entity is StorageContainer)) continue;
			GameEntity captured = entity;
			y = DrawActionRow(c, content, y, entity is Workshop ? "Production: " + entity.Name() : "Open " + entity.Name(), -1, () => OpenObjectDetail(captured));
		}

		Rectangle info = new Rectangle(content.Left, (int)y, content.Width, SheetRow(c));
		string subtitle = character.Title();
		if (string.IsNullOrEmpty(subtitle))
		{
			subtitle = "Gnome";
		}
		c.ListRow(info, character.NameAndTitle(), subtitle, null, -1, null, chevron: false, spriteCharacter: character);
		y += SheetRow(c) + RowGap;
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
		Rectangle row = new Rectangle(content.Left, (int)y, content.Width, SheetRow(c));
		c.ListRow(row, label, null, null, glyph, action, chevron: false);
		return y + SheetRow(c) + RowGap;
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
			c.TextIn("None in stock", new Rectangle(content.Left, (int)y, content.Width, c.Ux(88)), c.SizeBodyPx, MobileTextStyle.Regular, MobileColors.Muted, 1);
			return y - startY + c.Ux(88);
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
			Rectangle row = new Rectangle(content.Left, (int)y, content.Width, SheetRow(c));
			if (TryItemSprite(itemID, kv2.Key, out Rectangle matSrc))
			{
				c.ListRow(row, name, null, kv2.Value.Count + "x", -1, null, chevron: false, spriteAtlas: SpriteAtlas, spriteSource: matSrc);
			}
			else
			{
				c.ListRow(row, name, null, kv2.Value.Count + "x", -1, null, chevron: false);
			}
			y += SheetRow(c) + RowGap;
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
			int index = i;
			string option = mPickerOptions[i];
			bool selected = i == mPickerSelected;
			Rectangle row = new Rectangle(content.Left, (int)y, content.Width, SheetRow(c));
			c.ListRow(row, option, null, null, -1, delegate
			{
				Action<int> pick = mPickerPick;
				CloseSheet();
				pick?.Invoke(index);
			}, chevron: false, selected: selected);
			y += SheetRow(c) + RowGap;
		}
		return y - startY;
	}

	private void DrawToast(MobileCanvas c)
	{
		if (string.IsNullOrEmpty(mToast) || mNow > mToastUntil)
		{
			return;
		}
		int maxW = Math.Min(c.Width - c.Ux(64), c.Ux(880));
		float textW = c.Measure(mToast, c.SizeSmallPx, MobileTextStyle.Regular).X;
		int width = (int)Math.Min(maxW, textW + c.Ux(72));
		int h = c.Ux(96);
		int y = c.Height - DockH - (MobileTools.ActiveToolName() != null ? ActiveBarH : 0) - c.Ux(120);
		if (y < c.Ux(280))
		{
			y = c.Ux(280);
		}
		Rectangle rect = new Rectangle((c.Width - width) / 2, y, width, h);
		c.Panel(rect, MobileColors.Surface2, c.Ux(18));
		c.Fill(new Rectangle(rect.Left + c.Ux(18), rect.Top + c.Ux(22), Math.Max(2, c.Ux(4)), rect.Height - c.Ux(44)), MobileColors.Accent);
		c.TextIn(mToast, new Rectangle(rect.Left + c.Ux(36), rect.Top, rect.Width - c.Ux(54), rect.Height), c.SizeSmallPx, MobileTextStyle.Regular, MobileColors.Text, 0);
	}
}
#endif
