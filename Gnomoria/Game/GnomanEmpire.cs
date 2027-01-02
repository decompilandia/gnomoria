using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Game.Common;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SDL2;

namespace Game;

public class GnomanEmpire : Microsoft.Xna.Framework.Game
{
	public enum GameState
	{
		MainMenu,
		SinglePlayerGame,
		MultiplayerGame,
		Loading,
		ReturnToMainMenu,
		GameOver,
		DemoOver
	}

	private GraphicsDeviceManager mGraphics;

	// Game-owned controls must receive reset after content reload, on the GL
	// thread. Android's GraphicsDeviceManager event runs on its reload worker.
	public event EventHandler GraphicsReset;

	private volatile bool mDeviceIsResetting;

#if ANDROID
	private int mDisplayChangeRequested;

	private int mGraphicsRestoreRequested;
#endif

	private SpriteBatch spriteBatch;

	private Effect mPartialTint;

	private AudioManager mAudioManager;

	private Camera mCamera;

	private World mWorld;

	private InputManager mInputManager;

	private GuiManager mGuiManager;

	private GameEntityManager mEntityManager;

	private GameState mState;

	private Task mTask;

	// Guards simulation/draw-visible game state against the Android lifecycle
	// callback (which runs on the UI thread) when it captures a save snapshot.
	private readonly object mStateLock = new object();

	// Serializes background writes. Only one snapshot may be pending and one
	// writer may run: a newer save replaces an older pending one, so saves
	// never overlap, never clobber each other, and memory stays bounded.
	private readonly object mSaveLock = new object();

	private PendingSave mPendingSave;

	private Task mSaveWorkerTask;

	private bool mSaveWorkerRunning;

	private sealed class PendingSave
	{
		public byte[] HeaderBuffer;

		public byte[] DataBuffer;

		public int DataLength;

		public string TempPath;

		public string TargetPath;
	}

	private static readonly bool sTrace = Environment.GetEnvironmentVariable("GNOMORIA_TRACE") == "1";

	private long mLastFrameTick;

	private long mStatsSecond;

	private double mSampleTime;

	private float mNumberOfFrames;

	private int mSampledFPS;

	private Random mGlobalRand;

	private GameSettings mSettings;

	private GameDefs mGameDefs;

	private string mCurrentWorld = "";

	private LoadScreen mLoadScreen;

	private uint mLoadingSaveVersion;

	private bool mAutoLoadStarted;

	private float mTraceTimer;

	private float mAutoSaveTimer;

	private float mAutoSaveDelay = -1f;

	private bool mAutoSaveDone;

	private bool mFirstFrameReported;

	private bool mFrameDrawn;

	private int mTraceDrawFrame;

	private long mTraceUpdateSecond;

	private Texture2D mDiagnosticsBackground;

	private double mDiagnosticsUntil;

	private SteamManager mSteamManager;

	private float mBenchDays;

	private float mBenchWarmup;

	private bool mBenchWarmed;

	private float mBenchSpeed;

	private bool mBenchDraw;

	private bool mBenchActive;

	private bool mBenchDone;

	private bool mBenchExtraSpawned;

	private int mBenchExtraGnomes;

	private uint mBenchSeed;

	private bool mBenchHasSeed;

	private float mBenchStartTotal;

	private long mBenchStartWall;

	private long mBenchTicks;

	private long mBenchAllocBytes;

	private bool mBenchJobsArmed;

	private bool mBenchFeed;

	private float mBenchFeedTimer;

#if ANDROID
	private bool mResumeAfterBackground;

	private bool mInBackground;
#endif

	private static GnomanEmpire mInstance;

	public GraphicsDeviceManager Graphics
	{
		get
		{
			return mGraphics;
		}
		set
		{
			mGraphics = value;
		}
	}

	public AudioManager AudioManager => mAudioManager;

	public Camera Camera
	{
		get
		{
			return mCamera;
		}
		set
		{
			mCamera = value;
		}
	}

	public World World
	{
		get
		{
			return mWorld;
		}
		set
		{
			mWorld = value;
		}
	}

	public Region Region
	{
		get
		{
			return mWorld.Region;
		}
		set
		{
			mWorld.Region = value;
		}
	}

	public Map Map
	{
		get
		{
			return (Region == null) ? null : Region.Map;
		}
		set
		{
			if (Region != null)
			{
				Region.Map = value;
			}
		}
	}

	public Fortress Fortress
	{
		get
		{
			return (Region == null) ? null : Region.Fortress;
		}
		set
		{
			if (Region != null)
			{
				Region.Fortress = value;
			}
		}
	}

	public InputManager InputManager
	{
		get
		{
			return mInputManager;
		}
		set
		{
			mInputManager = value;
		}
	}

	public GuiManager GuiManager
	{
		get
		{
			return mGuiManager;
		}
		set
		{
			mGuiManager = value;
		}
	}

	public GameEntityManager EntityManager
	{
		get
		{
			return mEntityManager;
		}
		set
		{
			mEntityManager = value;
		}
	}

	public int SampledFPS => mSampledFPS;

	public Random Rand => mGlobalRand;

	public GameSettings Settings => mSettings;

	public GameDefs GameDefs => mGameDefs;

	public string CurrentWorld => mCurrentWorld;

	public LoadScreen LoadScreen => mLoadScreen;

	public uint LoadingSaveVersion
	{
		get
		{
			return mLoadingSaveVersion;
		}
		set
		{
			mLoadingSaveVersion = value;
		}
	}

	public SteamManager SteamManager => mSteamManager;

	public static GnomanEmpire Instance
	{
		get
		{
			if (mInstance == null)
			{
				mInstance = new GnomanEmpire();
			}
			return mInstance;
		}
	}

	private GnomanEmpire()
	{
		mSteamManager = new SteamManager();
		mSteamManager.Init();
		mGraphics = new GraphicsDeviceManager(this);
		string benchDaysEnv = Environment.GetEnvironmentVariable("GNOMORIA_BENCH_DAYS");
		if (!string.IsNullOrEmpty(benchDaysEnv) && float.TryParse(benchDaysEnv, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float benchDays) && benchDays > 0f)
		{
			mBenchDays = benchDays;
			string benchSpeedEnv = Environment.GetEnvironmentVariable("GNOMORIA_BENCH_SPEED");
			if (!string.IsNullOrEmpty(benchSpeedEnv) && float.TryParse(benchSpeedEnv, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float benchSpeed) && benchSpeed > 0f)
			{
				mBenchSpeed = benchSpeed;
			}
			mBenchDraw = Environment.GetEnvironmentVariable("GNOMORIA_BENCH_DRAW") == "1";
			mBenchFeed = Environment.GetEnvironmentVariable("GNOMORIA_BENCH_FEED") == "1";
			string warmupEnv = Environment.GetEnvironmentVariable("GNOMORIA_BENCH_WARMUP_DAYS");
			if (!string.IsNullOrEmpty(warmupEnv) && float.TryParse(warmupEnv, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float warmup) && warmup > 0f)
			{
				mBenchWarmup = warmup;
			}
			string extraEnv = Environment.GetEnvironmentVariable("GNOMORIA_BENCH_EXTRA_GNOMES");
			if (!string.IsNullOrEmpty(extraEnv) && int.TryParse(extraEnv, out int extra))
			{
				mBenchExtraGnomes = extra;
			}
			mGraphics.SynchronizeWithVerticalRetrace = false;
			Console.WriteLine($"[bench] armed days={mBenchDays} speed={(mBenchSpeed > 0f ? mBenchSpeed : -1f)} draw={mBenchDraw} extraGnomes={mBenchExtraGnomes} perf={Perf.Enabled}");
		}
		string seedEnv = Environment.GetEnvironmentVariable("GNOMORIA_SEED");
		if (!string.IsNullOrEmpty(seedEnv) && uint.TryParse(seedEnv, out uint seedOverride))
		{
			mBenchSeed = seedOverride;
			mBenchHasSeed = true;
		}
		mAudioManager = new AudioManager();
		mDeviceIsResetting = false;
		mGraphics.DeviceResetting += Graphics_DeviceResetting;
		mGraphics.DeviceReset += Graphics_DeviceReset;
		base.IsMouseVisible = true;
		base.IsFixedTimeStep = false;
		base.Content.RootDirectory = "Content";
		mState = GameState.MainMenu;
		mTask = null;
		mGlobalRand = new Random();
		if (mBenchHasSeed)
		{
			mGlobalRand = new Random((int)mBenchSeed);
			SimpleRNG.SetSeed(mBenchSeed, (mBenchSeed * 2654435761u) | 1u);
		}
		else
		{
			SimpleRNG.SetSeedFromSystemTime();
		}
		mLoadingSaveVersion = 0u;
		base.Window.Title = "Gnomoria";
#if ANDROID
		// Android lifecycle: save + pause when the app goes to background,
		// restore the previous pause state on return. Game-side hook only.
		AndroidGameActivity.Paused += OnAndroidActivityPaused;
		AndroidGameActivity.Resumed += OnAndroidActivityResumed;
#endif
	}

	protected override void Initialize()
	{
		try
		{
			string freezeLogPath = SaveFolderPath() + "freeze.log";
			string freezeLogMirror = string.IsNullOrEmpty(GamePaths.ExternalLogRoot) ? null : Path.Combine(GamePaths.ExternalLogRoot, "freeze.log");
			FreezeWatchdog.Start(freezeLogPath, freezeLogMirror);
			FreezeWatchdog.ExpectEndDraw(mBenchDays <= 0f || mBenchDraw);
			StartSaveStressThreadIfRequested();
			GameDiagnostics.ReportStage("inicializando...");
			mSettings = new GameSettings();
			if (mBenchDays > 0f)
			{
				mSettings.AutoSaveOnDay = 0u;
			}
			mSettings.ApplyDisplayChanges();
			ReportDisplayDiagnostics();
			GameDiagnostics.ReportStage("carregando interface...");
			mInputManager = new InputManager();
			mSettings.ApplyControlChanges();
			mGuiManager = new GuiManager();
#if ANDROID
			Game.GUI.Mobile.MobileUI.Install(this);
#endif
			mGuiManager.CreateMainMenu();
			GameDiagnostics.ReportStage("gerando mundo...");
			mGameDefs = new GameDefs();
			mCamera = new Camera();
			mWorld = new World();
			mWorld.CreateWorld();
			mSampleTime = 0.0;
			mNumberOfFrames = 0f;
			GameDiagnostics.ReportStage("carregando recursos...");
			base.Initialize();
		}
		catch (Exception ex)
		{
			GameDiagnostics.ReportError(ex);
			throw;
		}
	}

	protected override void OnExiting(object sender, Microsoft.Xna.Framework.ExitingEventArgs args)
	{
		if (!mBenchDone)
		{
			Perf.Report();
		}
		base.OnExiting(sender, args);
		mSteamManager.Shutdown();
	}

	protected override void LoadContent()
	{
		try
		{
			GameDiagnostics.ReportStage("carregando conteudo...");
			spriteBatch = new SpriteBatch(base.GraphicsDevice);
			mPartialTint = base.Content.Load<Effect>("PartialTint");
			mEntityManager = new GameEntityManager();
			GameDiagnostics.ReportStage("lendo definicoes...");
			mGameDefs.ReadDefs();
			GameDiagnostics.ReportStage("carregando audio...");
			mAudioManager.LoadContent();
			GameDiagnostics.ReportStage("aplicando audio...");
			mSettings.ApplyAudioChanges();
			GameDiagnostics.ReportStage("iniciando musica...");
			mAudioManager.PlaySong("title");
			GameDiagnostics.ReportStage("gerando preview...");
			CreateWorldOptions createWorldOptions = new CreateWorldOptions();
			createWorldOptions.SizeX = 32;
			createWorldOptions.SizeY = 32;
			createWorldOptions.SizeZ = 32;
			PreviewMap(createWorldOptions);
			GameDiagnostics.ReportStage("conteudo carregado");
		}
		catch (Exception ex)
		{
			GameDiagnostics.ReportError(ex);
			throw;
		}
	}

	protected override void UnloadContent()
	{
	}

	protected override void Update(GameTime gameTime)
	{
		long frameStart = Environment.TickCount64;
		FreezeWatchdog.Stage("Update.waitLock");
		lock (mStateLock)
		{
			try
			{
#if ANDROID
				if (mDeviceIsResetting)
				{
					FreezeWatchdog.Stage("Update.deviceResetting");
					return;
				}
				if (Interlocked.Exchange(ref mGraphicsRestoreRequested, 0) != 0)
				{
					FreezeWatchdog.Stage("Update.restoreGraphics");
					mGameDefs.RestorePackedTexture();
					GraphicsReset?.Invoke(this, EventArgs.Empty);
					Game.GUI.Mobile.MobileUI.OnGraphicsReset();
					mDiagnosticsBackground?.Dispose();
					ReportDisplayDiagnostics();
					FreezeWatchdog.Info("custom graphics restored");
				}
				if (Interlocked.Exchange(ref mDisplayChangeRequested, 0) != 0)
				{
					mSettings.ApplyDisplayChanges();
					XnaInput.MouseHelper.ConfigureTouchMapping(GraphicsDevice);
				}
#endif
				UpdateFrame(gameTime);
			}
			catch (Exception ex)
			{
				GameDiagnostics.ReportError(ex);
				throw;
			}
		}
		long frameEnd = Environment.TickCount64;
		FreezeWatchdog.Beat();
		FreezeWatchdog.Stage("idle");
		if (mLastFrameTick != 0L)
		{
			FreezeWatchdog.FrameGap(frameEnd - mLastFrameTick, "Update");
		}
		mLastFrameTick = frameEnd;
		FreezeWatchdog.SlowOperation("Update", frameEnd - frameStart);
	}

	private void UpdateFrame(GameTime gameTime)
	{
		FreezeWatchdog.Stage("Update.start");
		float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
		long perfFrameStart = 0L;
		long perfFrameAlloc = 0L;
		if (Perf.Enabled)
		{
			perfFrameStart = Perf.Now();
			perfFrameAlloc = Perf.Alloc();
		}
		UpdateFPS(dt);
		if (sTrace && (Environment.TickCount64 / 1000) != mTraceUpdateSecond)
		{
			mTraceUpdateSecond = Environment.TickCount64 / 1000;
			Console.WriteLine($"[tick] state={mState} day={mWorld?.Region?.Day} paused={mWorld?.Paused?.Value}");
		}
		FreezeWatchdog.Stage("Update.input");
		if (Perf.Enabled)
		{
			long t = Perf.Now();
			mInputManager.Update(gameTime);
			Perf.sInputUpdate += Perf.Now() - t;
		}
		else
		{
			mInputManager.Update(gameTime);
		}
#if ANDROID
		// InputManager polls TouchPanel once per frame (MouseHelper); MobileUI
		// must consume that same snapshot, never call TouchPanel.GetState()
		// again or MonoGame ages Pressed -> Moved and gestures are lost.
		FreezeWatchdog.Stage("Update.mobileUI");
		Game.GUI.Mobile.MobileUI.Instance?.Update(gameTime);
#endif
		FreezeWatchdog.Stage("Update.gui");
		if (Perf.Enabled)
		{
			long t = Perf.Now();
			mGuiManager.Update(gameTime);
			Perf.sGuiUpdate += Perf.Now() - t;
		}
		else
		{
			mGuiManager.Update(gameTime);
		}
		FreezeWatchdog.Stage("Update.audio");
		if (Perf.Enabled)
		{
			long t = Perf.Now();
			mAudioManager.Update(dt);
			Perf.sAudioUpdate += Perf.Now() - t;
		}
		else
		{
			mAudioManager.Update(dt);
		}
		mSteamManager.Update();
		if (mTask != null && mTask.IsCompleted)
		{
			mTask = null;
		}
		FreezeWatchdog.Stage("Update.state");
		switch (mState)
		{
		case GameState.MainMenu:
			UpdateMainMenu(dt);
			break;
		case GameState.SinglePlayerGame:
		case GameState.MultiplayerGame:
		case GameState.GameOver:
		case GameState.DemoOver:
			UpdatePlaying(dt);
			break;
		case GameState.Loading:
			UpdateLoading(dt);
			break;
		case GameState.ReturnToMainMenu:
		{
			mGuiManager.Clear();
			mGuiManager.Initialize();
#if ANDROID
			Game.GUI.Mobile.MobileUI.OnGuiReset();
#endif
			CleanUpMap();
			mGameDefs.SetBaseMod(new ModFolder());
			mGameDefs.ReadDefs(); mState = GameState.MainMenu;
			mGuiManager.CreateMainMenu();
			CreateWorldOptions createWorldOptions = new CreateWorldOptions();
			createWorldOptions.SizeX = 32;
			createWorldOptions.SizeY = 32;
			createWorldOptions.SizeZ = 32;
			PreviewMap(createWorldOptions); break;
		}
		}
		FreezeWatchdog.Stage("Update.baseUpdate");
		base.Update(gameTime);
		if (Perf.Enabled)
		{
			Perf.sFrameAlloc += Perf.Alloc() - perfFrameAlloc;
			Perf.sFrameTotal += Perf.Now() - perfFrameStart;
		}
	}

	private void UpdateFPS(float dt)
	{
		mSampleTime += dt;
		mNumberOfFrames += 1f;
		if (mSampleTime > 1.0)
		{
			mSampledFPS = (int)((double)mNumberOfFrames / mSampleTime + 0.5);
			mSampleTime = 0.0;
			mNumberOfFrames = 0f;
		}
	}

	private bool mAutoStarted;

	private void UpdateMainMenu(float dt)
	{
		// Teste headless: GNOMORIA_LOAD=1 carrega ultimo save; GNOMORIA_AUTOSTART=1 gera mundo padrao.
		if (!mAutoLoadStarted && Environment.GetEnvironmentVariable("GNOMORIA_LOAD") == "1" && (mTask == null || mTask.IsCompleted))
		{
			mAutoLoadStarted = true;
			string filename = Environment.GetEnvironmentVariable("GNOMORIA_LOAD_FILE");
			if (string.IsNullOrEmpty(filename))
			{
				string dir = SaveFolderPath("Worlds\\");
				string[] files = Directory.GetFiles(dir, "world*.sav");
				Array.Sort(files);
				filename = files.Length > 0 ? Path.GetFileName(files[files.Length - 1]) : "world01.sav";
			}
			Console.WriteLine("[autoload] StartLoadingGame " + filename);
#if ANDROID
			if (Game.GUI.Mobile.MobileUI.Instance != null)
			{
				Game.GUI.Mobile.MobileUI.Instance.LoadGame(filename, fallen: false);
			}
			else
#endif
			{
				StartLoadingGame(filename);
			}
			return;
		}
		if (!mAutoStarted && Environment.GetEnvironmentVariable("GNOMORIA_AUTOSTART") == "1" && (mTask == null || mTask.IsCompleted))
		{
			mAutoStarted = true;
			CreateWorldOptions options = new CreateWorldOptions();
			options.KingdomName = "Teste";
			if (mBenchHasSeed)
			{
				options.Seed = mBenchSeed;
			}
			Console.WriteLine("[autostart] StartNewGame seed=" + options.Seed);
#if ANDROID
			if (Game.GUI.Mobile.MobileUI.Instance != null)
			{
				Game.GUI.Mobile.MobileUI.Instance.StartNewGame(options);
			}
			else
#endif
			{
				StartNewGame(options);
			}
		}
	}

	private void UpdatePlaying(float dt)
	{
		if (mTask == null)
		{
			long statsSecond = Environment.TickCount64 / 1000;
			if (statsSecond != mStatsSecond)
			{
				mStatsSecond = statsSecond;
				UpdateWatchdogStats();
			}
			float realDt = dt;
			bool bench = mBenchDays > 0f;
			if (bench)
			{
				dt = 1f / 60f;
			}
			if (Environment.GetEnvironmentVariable("GNOMORIA_UNPAUSE") == "1" && mWorld.Paused.Value)
			{
				mWorld.Paused.Value = false;
				Console.WriteLine($"[unpause] day={mWorld.Region?.Day} time={mWorld.Region?.TimeString()}");
			}
			UpdateTrace(realDt);
			UpdateAutoSave(realDt);
			bool countTick = bench && mBenchActive && mBenchWarmed && !mBenchDone;
			long tickStart = countTick && Perf.Enabled ? Perf.Now() : 0L;
			long allocStart = countTick ? Perf.Alloc() : 0L;
			float dt2 = dt * (float)mWorld.GameSpeed;
			if (Perf.Enabled)
			{
				long t = Perf.Now();
				mWorld.Update(dt2);
				Perf.sWorldUpdate += Perf.Now() - t;
			}
			else
			{
				mWorld.Update(dt2);
			}
			FreezeWatchdog.Stage("Update.entityManager");
			if (!mWorld.Paused)
			{
				mEntityManager.Update(dt2);
			}
			else
			{
				mEntityManager.Update(0f);
			}
			FreezeWatchdog.Stage("Update.playing");
			if (mBenchFeed)
			{
				mBenchFeedTimer -= dt2;
				if (mBenchFeedTimer <= 0f)
				{
					mBenchFeedTimer = 120f;
					Faction playerFaction = mWorld.AIDirector?.PlayerFaction;
					if (playerFaction != null)
					{
						foreach (KeyValuePair<uint, Character> member in playerFaction.Members)
						{
							member.Value.BenchRefillNeeds();
						}
					}
				}
			}
			if (countTick)
			{
				long allocDelta = Perf.Alloc() - allocStart;
				mBenchAllocBytes += allocDelta;
				mBenchTicks++;
				if (Perf.Enabled)
				{
					Perf.sTotalAlloc += allocDelta;
					Perf.sUpdateTotal += Perf.Now() - tickStart;
					Perf.cUpdates++;
				}
			}
			if (bench && !mBenchDone)
			{
				if (!mBenchActive)
				{
					if (mBenchExtraGnomes > 0 && !mBenchExtraSpawned)
					{
						Faction playerFaction = mWorld.AIDirector?.PlayerFaction;
						if (playerFaction != null && playerFaction.Members.Count > 0)
						{
							SpawnBenchExtraGnomes(playerFaction, mBenchExtraGnomes);
							mBenchExtraSpawned = true;
						}
						else
						{
							mCamera.Update(dt);
							return;
						}
					}
					if (!mWorld.Paused)
					{
						if (!mBenchJobsArmed)
						{
							mBenchJobsArmed = true;
							ArmBenchStressJobsIfRequested();
						}
						if (mBenchSpeed > 0f)
						{
							mWorld.GameSpeed.Value = mBenchSpeed;
						}
						else
						{
							mWorld.GameSpeed.Value = (float)Math.Max(1u, mSettings.MaxTimeScale);
						}
						mBenchActive = true;
						mBenchStartTotal = mWorld.Region.TotalTime();
						mBenchStartWall = Perf.Now();
						Perf.Reset();
						mBenchWarmed = mBenchWarmup <= 0f;
						Console.WriteLine($"[bench] start day={mWorld.Region.Day} time={mWorld.Region.TimeString()} speed={mWorld.GameSpeed.Value} entities={mEntityManager.Entities.Count} gnomes={(mWorld.AIDirector?.PlayerFaction?.Members.Count ?? 0)} warmup={mBenchWarmup}");
					}
				}
				else if (!mBenchWarmed)
				{
					if (mWorld.Region.TotalTime() >= mBenchStartTotal + mBenchWarmup)
					{
						mBenchWarmed = true;
						mBenchStartTotal = mWorld.Region.TotalTime();
						mBenchStartWall = Perf.Now();
						mBenchTicks = 0L;
						mBenchAllocBytes = 0L;
						Perf.Reset();
						Console.WriteLine($"[bench] warmup done day={mWorld.Region.Day} time={mWorld.Region.TimeString()} entities={mEntityManager.Entities.Count} gnomes={(mWorld.AIDirector?.PlayerFaction?.Members.Count ?? 0)}");
					}
				}
				else if (mWorld.Region.TotalTime() >= mBenchStartTotal + mBenchDays)
				{
					FinishBench();
					return;
				}
			}
			mCamera.Update(dt);
		}
	}

	private void ArmBenchStressJobsIfRequested()
	{
		if (Environment.GetEnvironmentVariable("GNOMORIA_BENCH_JOBS") != "1" || mWorld?.Region?.Fortress == null || mWorld.Region.Map == null)
		{
			return;
		}
		Faction playerFaction = mWorld.AIDirector?.PlayerFaction;
		if (playerFaction == null || playerFaction.Members.Count == 0)
		{
			return;
		}
		Vector3 pos = default(Vector3);
		foreach (KeyValuePair<uint, Character> member in playerFaction.Members)
		{
			pos = member.Value.Position;
			break;
		}
		int x = (int)pos.X;
		int y = (int)pos.Y;
		int z = (int)pos.Z;
		try
		{
			mWorld.Region.Fortress.StockManager.CreateStockpile(new Rectangle(x - 3, y - 3, 6, 6), z);
			mWorld.Region.Fortress.JobBoard.AddGroupJobs(new Rectangle(x - 2, y - 2, 4, 4), z, JobType.DigHole);
			Console.WriteLine($"[bench] jobs armed stockpile+dig around {x},{y},{z}");
		}
		catch (Exception ex)
		{
			Console.WriteLine("[bench] jobs arm failed: " + ex);
		}
	}

	private void SpawnBenchExtraGnomes(Faction faction, int count)
	{
		Map map = GnomanEmpire.Instance.Map;
		Vector3 basePos = default(Vector3);
		bool haveBase = false;
		GameLibrary.RaceClassDef baseClass = null;
		string baseRaceID = null;
		foreach (KeyValuePair<uint, Character> member in faction.Members)
		{
			basePos = member.Value.Position;
			baseClass = member.Value.RaceClassDef;
			baseRaceID = member.Value.RaceID;
			haveBase = true;
			break;
		}
		if (haveBase && baseClass == null && faction.FactionDef != null && faction.FactionDef.Squads != null)
		{
			foreach (SquadDef squad in faction.FactionDef.Squads)
			{
				if (squad.Classes == null)
				{
					continue;
				}
				foreach (GameLibrary.RaceClassDef candidate in squad.Classes)
				{
					if (candidate != null && (baseRaceID == null || candidate.RaceID == baseRaceID))
					{
						baseClass = candidate;
						break;
					}
				}
				if (baseClass != null)
				{
					break;
				}
			}
		}
		if (!haveBase || baseClass == null)
		{
			return;
		}
		int spawned = 0;
		for (int radius = 1; radius < 64 && spawned < count; radius++)
		{
			for (int dx = -radius; dx <= radius && spawned < count; dx++)
			{
				for (int dy = -radius; dy <= radius && spawned < count; dy++)
				{
					if (Math.Abs(dx) != radius && Math.Abs(dy) != radius)
					{
						continue;
					}
					Vector3 pos = new Vector3(basePos.X + dx, basePos.Y + dy, basePos.Z);
					MapCell cell = map.GetCell(pos);
					if (cell == null || !map.IsWalkable(pos) || cell.Characters.Count > 0)
					{
						continue;
					}
					faction.SpawnMember(pos, baseClass);
					spawned++;
				}
			}
		}
		Console.WriteLine($"[bench] spawned extra gnomes={spawned} requested={count} factionMembers={faction.Members.Count}");
	}

	private ulong BenchSignature()
	{
		List<uint> ids = new List<uint>(mEntityManager.Entities.Keys);
		ids.Sort();
		ulong hash = 1469598103934665603UL;
		foreach (uint id in ids)
		{
			GameEntity ent = mEntityManager.Entities[id];
			hash = (hash ^ id) * 1099511628211UL;
			hash = (hash ^ (uint)ent.TypeID()) * 1099511628211UL;
			hash = (hash ^ (uint)(int)ent.Position.X) * 1099511628211UL;
			hash = (hash ^ (uint)(int)ent.Position.Y) * 1099511628211UL;
			hash = (hash ^ (uint)(int)ent.Position.Z) * 1099511628211UL;
			if (ent is Character ch)
			{
				string job = ch.Job?.GetType().Name ?? "-";
				for (int i = 0; i < job.Length; i++)
				{
					hash = (hash ^ job[i]) * 1099511628211UL;
				}
				hash = (hash ^ (uint)job.Length) * 1099511628211UL;
			}
		}
		return hash;
	}

	private void FinishBench()
	{
		mBenchDone = true;
		double seconds = (double)(Perf.Now() - mBenchStartWall) / (double)Stopwatch.Frequency;
		double tps = seconds > 0.0 ? (double)mBenchTicks / seconds : 0.0;
		Region region = mWorld.Region;
		int gnomes = mWorld.AIDirector?.PlayerFaction?.Members.Count ?? 0;
		Console.WriteLine($"[bench] RESULT days={mBenchDays} ticks={mBenchTicks} seconds={seconds:0.000} ticks_per_sec={tps:0.0} alloc_total={mBenchAllocBytes} alloc_per_tick={(mBenchTicks > 0 ? mBenchAllocBytes / mBenchTicks : 0)} day={region.Day} time={region.TimeString()} entities={mEntityManager.Entities.Count} gnomes={gnomes} signature={BenchSignature():x16}");
		Perf.Report();
		Exit();
	}

	private void UpdateWatchdogStats()
	{
		try
		{
			int entities = mEntityManager?.Entities?.Count ?? 0;
			int openJobs = mWorld?.Region?.Fortress?.JobBoard?.Jobs?.Count ?? 0;
			int inProgress = mWorld?.Region?.Fortress?.JobBoard?.InProgressJobs?.Count ?? 0;
			int navNodes = mWorld?.Region?.Map?.NavGraph?.Nodes?.Count ?? 0;
			int gnomes = mWorld?.AIDirector?.PlayerFaction?.Members?.Count ?? 0;
			uint day = mWorld?.Region?.Day ?? 0u;
			FreezeWatchdog.SetStats($"day={day} entities={entities} jobs={openJobs} inProgress={inProgress} navNodes={navNodes} gnomes={gnomes}");
		}
		catch
		{
		}
	}

	private void UpdateTrace(float dt)
	{
		if (Environment.GetEnvironmentVariable("GNOMORIA_TRACE") != "1" || mWorld?.Region == null)
		{
			return;
		}
		mTraceTimer += dt;
		if (mTraceTimer < 5f)
		{
			return;
		}
		mTraceTimer = 0f;
		Region region = mWorld.Region;
		string gnomes = "";
		Faction playerFaction = mWorld.AIDirector?.PlayerFaction;
		if (playerFaction != null)
		{
			int shown = 0;
			foreach (KeyValuePair<uint, Character> member in playerFaction.Members)
			{
				if (shown >= 5)
				{
					break;
				}
				Character c = member.Value;
				string job = c.Job?.GetType().Name ?? "-";
				gnomes += $"{member.Key}@({c.Position.X:0},{c.Position.Y:0},{c.Position.Z:0}):{job} ";
				shown++;
			}
		}
		Console.WriteLine($"[trace] day={region.Day} time={region.TimeString()} t={region.Time.Value:0.0} paused={mWorld.Paused.Value} fps={mSampledFPS} gnomes={playerFaction?.Members.Count} {gnomes}");
	}

	private void UpdateAutoSave(float dt)
	{
		if (mAutoSaveDone || Environment.GetEnvironmentVariable("GNOMORIA_SAVE") != "1" || mWorld?.Region == null)
		{
			return;
		}
		if (mAutoSaveDelay < 0f)
		{
			string delay = Environment.GetEnvironmentVariable("GNOMORIA_SAVE_DELAY");
			mAutoSaveDelay = float.TryParse(delay, out float parsed) ? parsed : 10f;
			Console.WriteLine($"[autosave] armed delay={mAutoSaveDelay}");
		}
		mAutoSaveTimer += dt;
		if (mAutoSaveTimer >= mAutoSaveDelay)
		{
			bool repeat = Environment.GetEnvironmentVariable("GNOMORIA_SAVE_REPEAT") == "1";
			if (!repeat)
			{
				mAutoSaveDone = true;
			}
			else
			{
				mAutoSaveTimer = 0f;
			}
			Console.WriteLine($"[autosave] trigger world={mCurrentWorld} day={mWorld.Region.Day} time={mWorld.Region.TimeString()} paused={mWorld.Paused.Value}");
			SaveGame();
		}
	}

	private void StartSaveStressThreadIfRequested()
	{
		string raw = Environment.GetEnvironmentVariable("GNOMORIA_SAVE_STRESS_MS");
		if (string.IsNullOrEmpty(raw) || !int.TryParse(raw, out int intervalMs) || intervalMs <= 0)
		{
			return;
		}
		Console.WriteLine($"[stress] save thread armed intervalMs={intervalMs}");
		Thread thread = new Thread((ThreadStart)delegate
		{
			while (true)
			{
				Thread.Sleep(intervalMs);
				if (mState != GameState.SinglePlayerGame || mWorld == null || mWorld.Region == null || mWorld.Paused.Value)
				{
					continue;
				}
				try
				{
					SaveGame();
				}
				catch (Exception ex)
				{
					Console.WriteLine("[stress] save error: " + ex);
				}
			}
		});
		thread.IsBackground = true;
		thread.Name = "SaveStress";
		thread.Start();
	}

#if ANDROID
	public void RequestDisplayChanges()
	{
		// Activity callbacks can run before Initialize or on a non-GL thread.
		Interlocked.Exchange(ref mDisplayChangeRequested, 1);
	}

	private void OnAndroidActivityPaused(object sender, EventArgs args)
	{
		FreezeWatchdog.Stage("lifecycle.pause.wait");
		long waitStart = Environment.TickCount64;
		lock (mStateLock)
		{
			long waited = Environment.TickCount64 - waitStart;
			if (waited >= 500L)
			{
				FreezeWatchdog.Write($"[lifecycle] pause acquired state lock after {waited}ms");
			}
			FreezeWatchdog.Stage("lifecycle.pause");
			if (mInBackground)
			{
				return;
			}
			mInBackground = true;
			if (mState != GameState.SinglePlayerGame || mWorld?.Region == null)
			{
				return;
			}
			mResumeAfterBackground = !mWorld.Paused.Value;
			mWorld.Paused.Value = true;
			if (!string.IsNullOrEmpty(mCurrentWorld))
			{
				Console.WriteLine($"[lifecycle] app paused: autosave {mCurrentWorld}");
				// Snapshot is captured under mStateLock on this thread; file
				// compression/write continues in the serialized save worker.
				SaveGame();
			}
		}
		FreezeWatchdog.Stage("lifecycle.pause.done");
	}

	private void OnAndroidActivityResumed(object sender, EventArgs args)
	{
		FreezeWatchdog.Stage("lifecycle.resume.wait");
		lock (mStateLock)
		{
			FreezeWatchdog.Stage("lifecycle.resume");
			mInBackground = false;
			if (mResumeAfterBackground && mState == GameState.SinglePlayerGame && mWorld != null)
			{
				mWorld.Paused.Value = false;
			}
			mResumeAfterBackground = false;
		}
		FreezeWatchdog.Stage("lifecycle.resume.done");
	}
#endif

	private void UpdateLoading(float dt)
	{
		if (mLoadScreen == null)
		{
			Console.WriteLine("Trying to update load screen when it's null");
		}
		else
		{
			mLoadScreen.Update(dt);
		}
	}

	public bool IsSinglePlayer()
	{
		return mState == GameState.SinglePlayerGame;
	}

	public bool IsGameOver()
	{
		return mState == GameState.GameOver;
	}

	public bool IsDemoOver()
	{
		return mState == GameState.DemoOver;
	}

	protected override void Draw(GameTime gameTime)
	{
		mFrameDrawn = false;
		// Same lock as Update: background/lifecycle snapshot capture must not
		// read live collections while Draw touches map state (HasBeenDrawn etc).
		FreezeWatchdog.Stage("Draw.waitLock");
		lock (mStateLock)
		{
			try
			{
				DrawFrame(gameTime);
			}
			catch (Exception ex)
			{
				GameDiagnostics.ReportError(ex);
				throw;
			}
		}
	}

	protected override void EndDraw()
	{
		if (mFrameDrawn)
		{
			FreezeWatchdog.Stage("Draw.present");
		}
		try
		{
			base.EndDraw();
			if (mFrameDrawn)
			{
				FreezeWatchdog.EndDrawCompleted();
			}
		}
		catch (Exception ex)
		{
			GameDiagnostics.ReportError(ex);
			throw;
		}
	}

	private void DrawFrame(GameTime gameTime)
	{
		if (mDeviceIsResetting)
		{
			return;
		}
#if ANDROID
		if (Volatile.Read(ref mGraphicsRestoreRequested) != 0)
		{
			return;
		}
#endif
		if (mBenchDays > 0f && !mBenchDraw)
		{
			return;
		}
		FreezeWatchdog.Stage("Draw");
		bool traceDraw = sTrace;
		mTraceDrawFrame++;
		if (traceDraw)
		{
			Console.WriteLine($"[frame {mTraceDrawFrame}] draw start state={mState} task={(mTask != null)}");
		}
		long drawStart = 0L;
		if (Perf.Enabled)
		{
			drawStart = Perf.Now();
		}
		try
		{
			long perfDrawStart = 0L;
			if (Perf.Enabled)
			{
				perfDrawStart = Perf.Now();
			}
			mGuiManager.BeginDraw(gameTime);
			if (Perf.Enabled)
			{
				Perf.sUiDraw += Perf.Now() - perfDrawStart;
				Perf.cDrawFrames++;
			}
			if (traceDraw)
			{
				Console.WriteLine("[frame] begin draw ok");
			}
		}
		catch (Exception ex)
		{
			// Continuing with a failed GUI batch used to present black frames.
			// The outer boundary persists the full exception before propagating.
			throw new InvalidOperationException("GUI BeginDraw failed", ex);
		}
		base.GraphicsDevice.Clear(Color.Black);
		if (traceDraw)
		{
			Console.WriteLine("[frame] cleared");
		}
		if (mState == GameState.SinglePlayerGame || mState == GameState.GameOver || mState == GameState.DemoOver || (mState == GameState.MainMenu && mTask == null))
		{
			FreezeWatchdog.Stage("Draw.world");
			try
			{
				spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.NonPremultiplied, SamplerState.PointClamp, null, null, mPartialTint, mCamera.Transform);
				if (traceDraw)
				{
					Console.WriteLine("[frame] world draw begin mTask=" + (mTask != null));
				}
				if (Perf.Enabled)
				{
					long t = Perf.Now();
					mWorld.Draw(spriteBatch);
					Perf.sWorldDraw += Perf.Now() - t;
				}
				else
				{
					mWorld.Draw(spriteBatch);
				}
				if (traceDraw)
				{
					Console.WriteLine("[frame] world draw end");
				}
				if (Perf.Enabled)
				{
					long tEnd = Perf.Now();
					spriteBatch.End();
					Perf.sSpriteEnd += Perf.Now() - tEnd;
				}
				else
				{
					spriteBatch.End();
				}
			}
			catch (Exception ex)
			{
				throw new InvalidOperationException("World Draw failed", ex);
			}
		}
		base.Draw(gameTime);
		if (traceDraw)
		{
			Console.WriteLine($"[frame {mTraceDrawFrame}] base draw done");
		}
		FreezeWatchdog.Stage("Draw.guiEnd");
		if (Perf.Enabled)
		{
			long tGui = Perf.Now();
			mGuiManager.EndDraw();
			Perf.sGuiEnd += Perf.Now() - tGui;
		}
		else
		{
			mGuiManager.EndDraw();
		}
		if (traceDraw)
		{
			Console.WriteLine($"[frame {mTraceDrawFrame}] gui end done");
		}
		DrawDisplayDiagnostics(gameTime);
#if ANDROID
		FreezeWatchdog.Stage("Draw.mobileUI");
		Game.GUI.Mobile.MobileUI.Instance?.Draw(gameTime);
#endif
		if (Perf.Enabled)
		{
			Perf.sDrawTotal += Perf.Now() - drawStart;
		}
		if (!mFirstFrameReported)
		{
			mFirstFrameReported = true;
			GameDiagnostics.ReportStage("primeiro frame");
		}
		mFrameDrawn = true;
		FreezeWatchdog.DrawCompleted();
	}

	private void ReportDisplayDiagnostics()
	{
#if ANDROID
		DisplayMode display = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode;
		PresentationParameters presentation = base.GraphicsDevice.PresentationParameters;
		mSettings.ScreenWidth = presentation.BackBufferWidth;
		mSettings.ScreenHeight = presentation.BackBufferHeight;
		XnaInput.MouseHelper.ConfigureTouchMapping(base.GraphicsDevice);
		mDiagnosticsUntil = 12.0;
		mDiagnosticsBackground = new Texture2D(base.GraphicsDevice, 1, 1);
		mDiagnosticsBackground.SetData(new Color[1] { new Color(0, 0, 0, 190) });
		GameDiagnostics.ReportStage($"display={display.Width}x{display.Height} backbuffer={presentation.BackBufferWidth}x{presentation.BackBufferHeight}");
#endif
	}

	private void DrawDisplayDiagnostics(GameTime gameTime)
	{
#if ANDROID
		if (Environment.GetEnvironmentVariable("GNOMORIA_DEBUG_OVERLAY") != "1")
		{
			return;
		}
		if (gameTime.TotalGameTime.TotalSeconds > mDiagnosticsUntil || mGuiManager.Manager.Skin.Fonts.Count == 0)
		{
			return;
		}
		PresentationParameters presentation = base.GraphicsDevice.PresentationParameters;
		string text = $"DISPLAY {GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width}x{GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height}  BACKBUFFER {presentation.BackBufferWidth}x{presentation.BackBufferHeight}";
		SpriteFont font = mGuiManager.Manager.Skin.Fonts[0].Resource;
		Vector2 size = font.MeasureString(text);
		spriteBatch.Begin();
		spriteBatch.Draw(mDiagnosticsBackground, new Rectangle(4, 4, (int)size.X + 16, (int)size.Y + 12), Color.White);
		spriteBatch.DrawString(font, text, new Vector2(12f, 10f), Color.White);
		spriteBatch.End();
#endif
	}

	public void MoveToMainMenu()
	{
		mState = GameState.ReturnToMainMenu;
	}

	private void CleanUpMap()
	{
		mEntityManager.ClearAll();
		mWorld.DeleteWorld();
		mWorld.CreateWorld();
		GC.Collect();
	}

	public void PreviewMap(CreateWorldOptions worldOptions, bool clear = false, int xyScale = 1)
	{
		if (clear)
		{
			CleanUpMap();
		}
		mTask = Task.Factory.StartNew(delegate
		{
			mWorld.PreviewRegion(worldOptions, xyScale);
		}, "Preview");
	}

	public void StartNewGame(CreateWorldOptions worldOptions)
	{
		string text = SaveFolderPath("Worlds\\");
		string[] files = Directory.GetFiles(text, "world*.sav");
		int num = 1;
		string[] array = files;
		foreach (string text2 in array)
		{
			string text3 = text2.Replace($"{text}world", "");
			text3 = text3.Replace(".sav", "");
			if (int.TryParse(text3, out var result))
			{
				if (result > num)
				{
					break;
				}
				num++;
			}
		}
		mCurrentWorld = $"world{num:00}.sav";
		if (mTask != null && !mTask.IsCompleted)
		{
			mTask.Wait();
		}
		CleanUpMap();
		mGameDefs.SetModFolders(worldOptions.ModFolders);
		mGameDefs.ReadDefs(); mState = GameState.Loading;
		mLoadScreen = new CreateWorldLoadScreen(mGuiManager.Manager, worldOptions);
		mGuiManager.MenuStack.PushWindow(mLoadScreen);
	}

	public void FinishGeneratingWorld(CreateWorldOptions worldOptions)
	{
		mWorld.AIDirector.GenerateStartingFactions(worldOptions);
		mWorld.AIDirector.Embark();
		mWorld.Region.Fortress.StockManager.CreateDefaultTrackedItemGroups();
		PlayGame();
	}

	public void FinishLoadingGame()
	{
		mWorld.Paused.Value = false;
		UpdatePlaying(0f);
		mWorld.Paused.Value = true;
		PlayGame();
		mGameDefs.PackTextures();
		mWorld.Region.Map.TileSet.mTexture = mGameDefs.Tilesheet;
		bool flag = true;
		foreach (KeyValuePair<uint, Character> member in mWorld.AIDirector.PlayerFaction.Members)
		{
			if (!member.Value.IsOffMap)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			mState = GameState.GameOver;
			mGuiManager.HUD.GameOver();
		}
	}

	public void GameOver()
	{
		File.Delete(SaveFolderPath("Worlds\\") + mCurrentWorld);
		mWorld.Paused.Value = true;
		mGuiManager.HUD.SaveFallenKingdom();
		mState = GameState.GameOver;
	}

	public void DemoOver()
	{
		mWorld.Paused.Value = true;
		mGuiManager.HUD.GameOver();
		mGuiManager.HUD.SaveGame();
		mState = GameState.DemoOver;
	}

	public void SettleLiquids()
	{
		mWorld.Paused.Value = false;
		UpdatePlaying(0f);
		mEntityManager.SettleLiquids();
		mWorld.Paused.Value = true;
	}

	public static string SaveFolderPath(string additionalPath = null)
	{
		string text = BaseSaveFolderPath();
		string text2 = text;
		if (additionalPath != null)
		{
			text2 += additionalPath;
		}
		text2 = text2.Replace("\\", "/");
		if (!Directory.Exists(text2))
		{
			Directory.CreateDirectory(text2);
		}
		return text2;
	}

	private static string BaseSaveFolderPath()
	{
		try
		{
			using StreamReader streamReader = new StreamReader("game.ini");
			while (streamReader.Peek() != -1)
			{
				string text = streamReader.ReadLine();
				string[] array = text.Split(new char[1] { '=' }, StringSplitOptions.RemoveEmptyEntries);
				if (array.Length == 0)
				{
					break;
				}
				string text2 = array[0];
				if (text2 != null && text2 == "savefolder" && array.Length > 1)
				{
					string text3 = array[1].Replace("\"", "").Trim().TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
					if (HasWriteAccess(text3, createDirectory: true))
					{
						return text3;
					}
				}
			}
		}
		catch
		{
		}
		if (!string.IsNullOrEmpty(GamePaths.SaveRoot))
		{
			return GamePaths.SaveRoot;
		}
		string text4 = SDL.SDL_GetPlatform();
		if (text4.Equals("Linux"))
		{
			string text5 = Environment.GetEnvironmentVariable("XDG_DATA_HOME");
			if (string.IsNullOrEmpty(text5))
			{
				text5 = Environment.GetEnvironmentVariable("HOME");
				if (string.IsNullOrEmpty(text5))
				{
					return "./";
				}
				text5 = Path.Combine(text5, ".local/share/");
			}
			return Path.Combine(text5, "Gnomoria/");
		}
		if (text4.Equals("Mac OS X"))
		{
			string text5 = Environment.GetEnvironmentVariable("HOME");
			if (string.IsNullOrEmpty(text5))
			{
				return "./";
			}
			return Path.Combine(text5, "Library/Application Support/Gnomoria/");
		}
		if (!text4.Equals("Windows"))
		{
			throw new NotSupportedException("SDL2 platform unhandled!");
		}
		return $"{Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)}\\My Games\\Gnomoria\\";
	}

	private static bool HasWriteAccess(string directory, bool createDirectory)
	{
		if (!Directory.Exists(directory))
		{
			if (!createDirectory)
			{
				return false;
			}
			try
			{
				Directory.CreateDirectory(directory);
			}
			catch
			{
				return false;
			}
		}
		return true; // CAS removido no .NET moderno
	}

	public Task SaveGame(bool fallenKingdom = false)
	{
		// Capture a consistent snapshot on the game thread (or under the
		// state lock if called from the Android lifecycle callback). All
		// serialization touches live collections, so this part must never
		// run on a background thread while the simulation is mutating them.
		byte[] headerBytes;
		byte[] dataBytes;
		int dataLength = 0;
		string targetPath;
		long snapshotStart = Environment.TickCount64;
		long snapshotLockWait = 0L;
		try
		{
			long waitStart = Environment.TickCount64;
			lock (mStateLock)
			{
				snapshotLockWait = Environment.TickCount64 - waitStart;
				if (snapshotLockWait >= 500L)
				{
					FreezeWatchdog.Write($"[save] state lock waited {snapshotLockWait}ms");
				}
				if (mWorld == null || mWorld.Region == null || mEntityManager == null || mCamera == null)
				{
					return Task.CompletedTask;
				}
				string folder = fallenKingdom ? SaveFolderPath("OldWorlds\\") : SaveFolderPath("Worlds\\");
				string fileName = fallenKingdom ? GetFallenKingdomName() : mCurrentWorld;
				if (string.IsNullOrEmpty(fileName))
				{
					return Task.CompletedTask;
				}
				targetPath = folder + fileName;
				using (MemoryStream headerStream = new MemoryStream())
				{
					using (BinaryWriter headerWriter = new BinaryWriter(headerStream, Encoding.UTF8, leaveOpen: true))
					{
						GameSaveHeader gameSaveHeader = new GameSaveHeader();
						gameSaveHeader.SaveFileVersion = GameSaveHeader.CurrentVersion;
						gameSaveHeader.FactionName = mWorld.AIDirector.PlayerFaction.Name;
						gameSaveHeader.Day = Region.Day;
						gameSaveHeader.LastPlayed = DateTime.Now;
						gameSaveHeader.ModFolders = new List<ModFolder>(mGameDefs.ModFolders);
						gameSaveHeader.Serialize(headerWriter);
						headerWriter.Flush();
					}
					headerBytes = headerStream.ToArray();
				}
				using (MemoryStream dataStream = new MemoryStream())
				{
					using (BinaryWriter dataWriter = new BinaryWriter(dataStream, Encoding.UTF8, leaveOpen: true))
					{
						mCamera.Serialize(dataWriter);
						mEntityManager.Serialize(dataWriter);
						mWorld.Serialize(dataWriter);
						dataWriter.Flush();
					}
					dataLength = (int)dataStream.Position;
					dataBytes = dataStream.GetBuffer();
				}
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("[save] snapshot failed: " + ex);
			FreezeWatchdog.Write("[save] snapshot failed: " + ex);
			return Task.CompletedTask;
		}
		long snapshotMs = Environment.TickCount64 - snapshotStart;
		FreezeWatchdog.SlowOperation("SaveGame.snapshot", snapshotMs);
		if (snapshotMs >= 1000L)
		{
			FreezeWatchdog.Write($"[save] snapshot {snapshotMs}ms bytes={dataLength} {targetPath}");
		}

		int sequence = Interlocked.Increment(ref mSaveSequence);
		string tempPath = targetPath + "." + sequence + ".tmp";
		PendingSave pending = new PendingSave
		{
			HeaderBuffer = headerBytes,
			DataBuffer = dataBytes,
			DataLength = dataLength,
			TempPath = tempPath,
			TargetPath = targetPath
		};
		lock (mSaveLock)
		{
			// Latest snapshot wins: an older pending write is dropped (its temp
			// file was never created). At most one writer thread runs.
			mPendingSave = pending;
			if (!mSaveWorkerRunning)
			{
				mSaveWorkerRunning = true;
				mSaveWorkerTask = Task.Factory.StartNew(SavePump, CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);
			}
			return mSaveWorkerTask;
		}
	}

	private void SavePump()
	{
		while (true)
		{
			PendingSave pending;
			lock (mSaveLock)
			{
				pending = mPendingSave;
				mPendingSave = null;
				if (pending == null)
				{
					mSaveWorkerRunning = false;
					return;
				}
			}
			WriteSaveSnapshot(pending.HeaderBuffer, pending.DataBuffer, pending.DataLength, pending.TempPath, pending.TargetPath);
		}
	}

	private int mSaveSequence;

	private void WriteSaveSnapshot(byte[] headerBytes, byte[] dataBytes, int dataLength, string tempPath, string targetPath)
	{
		long started = Environment.TickCount64;
		try
		{
			using (FileStream fileStream = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None))
			{
				fileStream.Write(headerBytes, 0, headerBytes.Length);
				using (GZipStream gzip = new GZipStream(fileStream, CompressionLevel.Optimal, leaveOpen: true))
				{
					gzip.Write(dataBytes, 0, dataLength);
				}
				fileStream.Flush();
			}
			File.Move(tempPath, targetPath, overwrite: true);
			long elapsed = Environment.TickCount64 - started;
			Console.WriteLine($"[save] {targetPath} bytes={dataLength} writeMs={elapsed}");
			if (elapsed > 2000L)
			{
				FreezeWatchdog.Write($"[save] slow write {elapsed}ms {targetPath}");
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("[save] failed: " + ex);
			FreezeWatchdog.Write("[save] failed: " + ex);
			try
			{
				if (File.Exists(tempPath))
				{
					File.Delete(tempPath);
				}
			}
			catch
			{
			}
		}
	}

	private string GetFallenKingdomName()
	{
		string text = SaveFolderPath("OldWorlds\\");
		string[] files = Directory.GetFiles(text, "world*.sav");
		int num = 1;
		string[] array = files;
		foreach (string text2 in array)
		{
			string text3 = text2.Replace($"{text}world", "");
			text3 = text3.Replace(".sav", "");
			if (int.TryParse(text3, out var result))
			{
				if (result > num)
				{
					break;
				}
				num++;
			}
		}
		return $"world{num:00}.sav";
	}

	public void StartLoadingGame(string filename, bool fallenKingdom = false)
	{
		mState = GameState.Loading;
		mLoadScreen = new LoadingGameScreen(mGuiManager.Manager, filename, fallenKingdom);
		mGuiManager.MenuStack.PushWindow(mLoadScreen);
	}

	public void LoadGame(string fileName, bool fallenKingdom = false)
	{
		mCurrentWorld = fileName;
		FileStream fileStream = null;
		string text = (fallenKingdom ? SaveFolderPath("OldWorlds\\") : SaveFolderPath("Worlds\\"));
		try
		{
			fileStream = new FileStream(text + fileName, FileMode.Open, FileAccess.Read);
			using BinaryReader reader = new BinaryReader(fileStream, System.Text.Encoding.UTF8, leaveOpen: true);
			GameSaveHeader gameSaveHeader = new GameSaveHeader(reader);
			mLoadingSaveVersion = gameSaveHeader.SaveFileVersion;
			mGameDefs.SetModFolders(gameSaveHeader.ModFolders);
			long headerEnd = fileStream.Position;
			int payloadLength = (int)(fileStream.Length - headerEnd);
			byte[] payload = new byte[payloadLength];
			int totalRead = 0;
			while (totalRead < payloadLength)
			{
				int read = fileStream.Read(payload, totalRead, payloadLength - totalRead);
				if (read <= 0)
				{
					break;
				}
				totalRead += read;
			}
			byte[] data;
			if (payload.Length >= 2 && payload[0] == 0x1f && payload[1] == 0x8b)
			{
				using MemoryStream input = new MemoryStream(payload, 0, totalRead);
				using GZipStream gzip = new GZipStream(input, CompressionMode.Decompress);
				using MemoryStream output = new MemoryStream();
				gzip.CopyTo(output);
				data = output.ToArray();
			}
			else
			{
				throw new InvalidDataException($"Unsupported save payload (expected gzip, got {totalRead} bytes)");
			}
			Console.WriteLine($"[load] {text + fileName} bytes={new FileInfo(text + fileName).Length} version={mLoadingSaveVersion} day={gameSaveHeader.Day} payload={totalRead} data={data.Length}");
			if (mTask != null && !mTask.IsCompleted)
			{
				mTask.Wait();
			}
			CleanUpMap();
			mGameDefs.ReadDefs(packTexture: false);
			using MemoryStream dataStream = new MemoryStream(data);
			using BinaryReader reader2 = new BinaryReader(dataStream);
			mCamera = new Camera(reader2);
			mEntityManager = new GameEntityManager(reader2);
			mWorld.LoadWorld(reader2);
			mEntityManager.OnSerializationComplete();
			mWorld.OnSerializationComplete();
			FixSave();
			mLoadingSaveVersion = 0u;
		}
		finally
		{
			fileStream?.Dispose();
		}
	}

	private void FixSave()
	{
		if (Instance.LoadingSaveVersion < 66)
		{
			if (Instance.LoadingSaveVersion <= 38)
			{
				FixWheelbarrows();
			}
			if (Instance.LoadingSaveVersion <= 39)
			{
				FixClaimedItems();
			}
			if (Instance.LoadingSaveVersion == 40)
			{
				ReclaimEquipment();
			}
			if (Instance.LoadingSaveVersion <= 42)
			{
				DeleteLeftOverComponents();
			}
			if (Instance.LoadingSaveVersion <= 44)
			{
				RegenerateNavGraph();
			}
			if (Instance.LoadingSaveVersion < 53)
			{
				mWorld.Region.Fortress.StockManager.CreateDefaultTrackedItemGroups();
			}
			if (Instance.LoadingSaveVersion < 66)
			{
				FixClaimedItems();
			}
		}
	}

	private void FixWheelbarrows()
	{
		Faction playerFaction = Instance.World.AIDirector.PlayerFaction;
		foreach (KeyValuePair<uint, Character> member in playerFaction.Members)
		{
			if (member.Value.Job != null)
			{
				member.Value.Job.Validate();
			}
		}
		Dictionary<string, List<Item>> dictionary = mWorld.Region.Fortress.StockManager.ItemsByItemID(ItemID.Wheelbarrow.ToString());
		if (dictionary == null)
		{
			return;
		}
		foreach (KeyValuePair<string, List<Item>> item in dictionary)
		{
			foreach (Item item2 in item.Value)
			{
				StorageContainer storageContainer = item2 as StorageContainer;
				storageContainer.FixWheelbarrow();
			}
		}
	}

	private void FixClaimedItems()
	{
		mWorld.Region.Fortress.StockManager.FixClaimedItems();
	}

	private void ReclaimEquipment()
	{
		Faction playerFaction = Instance.World.AIDirector.PlayerFaction;
		foreach (KeyValuePair<uint, Character> member in playerFaction.Members)
		{
			if (member.Value.Job == null)
			{
				continue;
			}
			foreach (Item claimedComponent in member.Value.Job.ClaimedComponents)
			{
				if (claimedComponent.Parent is Character)
				{
					member.Value.KillJob();
					break;
				}
			}
		}
		foreach (KeyValuePair<uint, Character> member2 in playerFaction.Members)
		{
			foreach (Item equippedItem in member2.Value.Body.EquippedItems)
			{
				equippedItem.Claim(member2.Value);
			}
		}
	}

	private void DeleteLeftOverComponents()
	{
		StockManager stockManager = mWorld.Region.Fortress.StockManager;
		Dictionary<uint, GameEntity> entities = mEntityManager.Entities;
		foreach (KeyValuePair<uint, GameEntity> item2 in entities)
		{
			if (item2.Value is Item { Parent: null } item && !item.Cell().Objects.Contains(item) && !stockManager.IsItemInStocks(item))
			{
				item.Destroy();
			}
		}
	}

	private void RegenerateNavGraph()
	{
		mWorld.Region.Map.NavGraph = new NavGraph(mWorld.Region.Map);
	}

	public void DeleteSave(string fileName, bool fallenKingdom = false)
	{
		string text = (fallenKingdom ? SaveFolderPath("OldWorlds\\") : SaveFolderPath("Worlds\\"));
		if (File.Exists(text + fileName))
		{
			File.Delete(text + fileName);
		}
	}

	public void PlayGame()
	{
		mState = GameState.SinglePlayerGame;
		mGuiManager.CreateInGameHUD();
	}

	public bool ShowLoadButton()
	{
		string path = SaveFolderPath("Worlds\\");
		string[] files = Directory.GetFiles(path, "*.sav");
		return files.Length > 0;
	}

	public bool ShowFallenWorldButton()
	{
		string path = SaveFolderPath("OldWorlds\\");
		string[] files = Directory.GetFiles(path, "*.sav");
		return files.Length > 0;
	}

	public Dictionary<string, GameSaveHeader> SaveFileHeaders(bool fallenWorlds = false)
	{
		string text = (fallenWorlds ? SaveFolderPath("OldWorlds\\") : SaveFolderPath("Worlds\\"));
		string[] files = Directory.GetFiles(text, "*.sav");
		Dictionary<string, GameSaveHeader> dictionary = new Dictionary<string, GameSaveHeader>();
		string[] array = files;
		foreach (string text2 in array)
		{
			using FileStream input = new FileStream(text2, FileMode.Open, FileAccess.Read);
			BinaryReader reader = new BinaryReader(input);
			dictionary.Add(text2.Replace(text, ""), new GameSaveHeader(reader));
		}
		return dictionary;
	}

	private void Graphics_DeviceResetting(object sender, EventArgs e)
	{
		FreezeWatchdog.Info("graphics resetting thread=" + Environment.CurrentManagedThreadId);
		mDeviceIsResetting = true;
	}

	private void Graphics_DeviceReset(object sender, EventArgs e)
	{
		FreezeWatchdog.Info("graphics reset thread=" + Environment.CurrentManagedThreadId);
#if ANDROID
		// The framework raises reset from its reload worker. Restore our
		// resources only at the next Update, with the GL context current.
		Interlocked.Exchange(ref mGraphicsRestoreRequested, 1);
#else
		ReportDisplayDiagnostics();
		GraphicsReset?.Invoke(this, e);
#endif
		mDeviceIsResetting = false;
	}

	public static double MappedNormalDistribution(int min, int max, float mean, float deviation)
	{
		double num = (float)min - 1f;
		int guard = 0;
		while (num < (double)((float)min - 0.5f) || num > (double)((float)max + 0.5f))
		{
			if (++guard > 4096)
			{
				FreezeWatchdog.BoundHit("GnomanEmpire.MappedNormalDistribution", guard, "min=" + min + " max=" + max + " mean=" + mean + " dev=" + deviation);
				num = Math.Clamp(mean, (float)min, (float)max);
				break;
			}
			num = SimpleRNG.GetNormal(mean, deviation);
		}
		return num;
	}

	public static double MappedNormalDistribution(float min, float max, float mean, float deviation)
	{
		double num = min - 1f;
		int guard = 0;
		while (num < (double)min || num > (double)max)
		{
			if (++guard > 4096)
			{
				FreezeWatchdog.BoundHit("GnomanEmpire.MappedNormalDistribution", guard, "min=" + min + " max=" + max + " mean=" + mean + " dev=" + deviation);
				num = Math.Clamp(mean, min, max);
				break;
			}
			num = SimpleRNG.GetNormal(mean, deviation);
		}
		return num;
	}

	public float RandomInRange(float min, float max)
	{
		return (float)mGlobalRand.NextDouble() * (max - min) + min;
	}

	public double RandomInRange(double min, double max)
	{
		return mGlobalRand.NextDouble() * (max - min) + min;
	}

}
