using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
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

	private bool mDeviceIsResetting;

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

	private double mSampleTime;

	private float mNumberOfFrames;

	private int mSampledFPS;

	private Random mGlobalRand;

	private GameSettings mSettings;

	private GameDefs mGameDefs;

	private string mCurrentWorld = "";

	private LoadScreen mLoadScreen;

	private uint mLoadingSaveVersion;

	private SteamManager mSteamManager;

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
		SimpleRNG.SetSeedFromSystemTime();
		mLoadingSaveVersion = 0u;
		base.Window.Title = "Gnomoria";
	}

	protected override void Initialize()
	{
		mSettings = new GameSettings();
		mSettings.ApplyDisplayChanges();
		mInputManager = new InputManager();
		mSettings.ApplyControlChanges();
		mGuiManager = new GuiManager();
		mGuiManager.CreateMainMenu();
		mGameDefs = new GameDefs();
		mCamera = new Camera();
		mWorld = new World();
		mWorld.CreateWorld();
		mSampleTime = 0.0;
		mNumberOfFrames = 0f;
		base.Initialize();
	}

	protected override void OnExiting(object sender, Microsoft.Xna.Framework.ExitingEventArgs args)
	{
		base.OnExiting(sender, args);
		mSteamManager.Shutdown();
	}

	protected override void LoadContent()
	{
		spriteBatch = new SpriteBatch(base.GraphicsDevice);
		mPartialTint = base.Content.Load<Effect>("PartialTint");
		mEntityManager = new GameEntityManager();
		mGameDefs.ReadDefs(); mAudioManager.LoadContent(); mSettings.ApplyAudioChanges();
		mAudioManager.PlaySong("title"); CreateWorldOptions createWorldOptions = new CreateWorldOptions();
		createWorldOptions.SizeX = 32;
		createWorldOptions.SizeY = 32;
		createWorldOptions.SizeZ = 32;
		PreviewMap(createWorldOptions); }

	protected override void UnloadContent()
	{
	}

	protected override void Update(GameTime gameTime)
	{
		float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
		UpdateFPS(dt);
		mInputManager.Update(gameTime);
		mGuiManager.Update(gameTime);
		mAudioManager.Update(dt);
		mSteamManager.Update();
		if (mTask != null && mTask.IsCompleted)
		{
			mTask = null;
		}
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
		base.Update(gameTime);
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
		// Teste headless: GNOMORIA_AUTOSTART=1 gera mundo padrao sem clique.
		if (!mAutoStarted && Environment.GetEnvironmentVariable("GNOMORIA_AUTOSTART") == "1" && (mTask == null || mTask.IsCompleted))
		{
			mAutoStarted = true;
			CreateWorldOptions options = new CreateWorldOptions();
			options.KingdomName = "Teste";
			Console.WriteLine("[autostart] StartNewGame seed=" + options.Seed);
			StartNewGame(options);
		}
	}

	private void UpdatePlaying(float dt)
	{
		if (mTask == null)
		{
			float dt2 = dt * (float)mWorld.GameSpeed;
			mWorld.Update(dt2);
			if (!mWorld.Paused)
			{
				mEntityManager.Update(dt2);
			}
			else
			{
				mEntityManager.Update(0f);
			}
			mCamera.Update(dt);
		}
	}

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
		if (mDeviceIsResetting)
		{
			return;
		}
		try
		{
			mGuiManager.BeginDraw(gameTime);
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.Message);
			base.GraphicsDevice.SetRenderTarget(null);
			base.GraphicsDevice.Clear(Color.Black);
			base.Draw(gameTime);
			return;
		}
		base.GraphicsDevice.Clear(Color.Black);
		if (mState == GameState.SinglePlayerGame || mState == GameState.GameOver || mState == GameState.DemoOver || (mState == GameState.MainMenu && mTask == null))
		{
			try
			{
				spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.NonPremultiplied, SamplerState.PointClamp, null, null, mPartialTint, mCamera.Transform);
				mWorld.Draw(spriteBatch);
				spriteBatch.End();
			}
			catch
			{
				int num = 0;
				num++;
				spriteBatch.End();
			}
		}
		base.Draw(gameTime);
		mGuiManager.EndDraw();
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
		mTask = Task.Factory.StartNew(delegate
		{
			Save(fallenKingdom);
		}, "SaveGame");
		return mTask;
	}

	private void Save(bool fallenKingdom = false)
	{
		Console.WriteLine("Save started...");
		string text = (fallenKingdom ? SaveFolderPath("OldWorlds\\") : SaveFolderPath("Worlds\\"));
		string text2 = (fallenKingdom ? GetFallenKingdomName() : mCurrentWorld);
		FileStream fileStream = null;
		try
		{
			fileStream = new FileStream(text + "temp", FileMode.Create, FileAccess.Write);
			using (new MemoryStream())
			{
				BinaryWriter writer = new BinaryWriter(fileStream);
				GameSaveHeader gameSaveHeader = new GameSaveHeader();
				gameSaveHeader.SaveFileVersion = GameSaveHeader.CurrentVersion;
				gameSaveHeader.FactionName = Instance.World.AIDirector.PlayerFaction.Name;
				gameSaveHeader.Day = Instance.Region.Day;
				gameSaveHeader.LastPlayed = DateTime.Now;
				gameSaveHeader.ModFolders = new List<ModFolder>(mGameDefs.ModFolders);
				gameSaveHeader.Serialize(writer);
				fileStream.Flush();
			}
			using (FileStream fileStream2 = new FileStream(text + "data", FileMode.Create, FileAccess.ReadWrite))
			{
				BinaryWriter writer2 = new BinaryWriter(fileStream2);
				mCamera.Serialize(writer2);
				mEntityManager.Serialize(writer2);
				mWorld.Serialize(writer2);
				fileStream2.Flush();
				Execute7za(" a \"" + text + "compressed\" \"" + text + "data\"", text + "compressed.7z", fileStream);
				fileStream.Flush();
			}
			fileStream.Close();
			File.Delete(text + text2);
			File.Move(text + "temp", text + text2);
		}
		finally
		{
			fileStream?.Dispose();
			if (File.Exists(text + "temp"))
			{
				File.Delete(text + "temp");
			}
			File.Delete(text + "data");
			Console.WriteLine("Save ended...");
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
			using FileStream fileStream2 = new FileStream(text + "temp", FileMode.Create, FileAccess.ReadWrite);
			BinaryReader reader = new BinaryReader(fileStream);
			GameSaveHeader gameSaveHeader = new GameSaveHeader(reader);
			mLoadingSaveVersion = gameSaveHeader.SaveFileVersion;
			mGameDefs.SetModFolders(gameSaveHeader.ModFolders);
			byte[] array = new byte[fileStream.Length];
			fileStream.Read(array, 0, array.Length);
			File.WriteAllBytes(text + "compressed.7z", array);
			Execute7za(" e -o\"" + text + "\" \"" + text + "compressed.7z\"", text + "data", fileStream2);
			File.Delete(text + "compressed.7z");
			fileStream2.Position = 0L;
			BinaryReader reader2 = new BinaryReader(fileStream2);
			if (mTask != null && !mTask.IsCompleted)
			{
				mTask.Wait();
			}
			CleanUpMap();
			mGameDefs.ReadDefs(packTexture: false);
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
		File.Delete(text + "temp");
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
		mDeviceIsResetting = true;
	}

	private void Graphics_DeviceReset(object sender, EventArgs e)
	{
		mDeviceIsResetting = false;
	}

	public static double MappedNormalDistribution(int min, int max, float mean, float deviation)
	{
		double num = (float)min - 1f;
		while (num < (double)((float)min - 0.5f) || num > (double)((float)max + 0.5f))
		{
			num = SimpleRNG.GetNormal(mean, deviation);
		}
		return num;
	}

	public static double MappedNormalDistribution(float min, float max, float mean, float deviation)
	{
		double num = min - 1f;
		while (num < (double)min || num > (double)max)
		{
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

	private static void Execute7za(string command, string extraFile, FileStream dest)
	{
		string text = SDL.SDL_GetPlatform();
		string text2;
		if (text.Equals("Linux"))
		{
			text2 = ((IntPtr.Size != 8) ? "lib" : "lib64");
		}
		else
		{
			if (!text.Equals("Mac OS X"))
			{
				throw new NotSupportedException("Unhandled SDL2 platform!");
			}
			text2 = "osx";
		}
		system(text2 + "/7za" + command);
		byte[] array = File.ReadAllBytes(extraFile);
		dest.Write(array, 0, array.Length);
		File.Delete(extraFile);
	}

	[DllImport("msvcrt.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern void system([MarshalAs(UnmanagedType.LPStr)] string cmd);
}
