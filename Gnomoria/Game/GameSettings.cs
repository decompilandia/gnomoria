using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Game.GUI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Game;

public class GameSettings
{
	public enum FullScreenMode
	{
		Windowed,
		FullScreen,
		FullScreenBorderless
	}

	private const string AutoSaveOnDayIdentifier = "AutoSaveOnDay";

	private const string DepthDistanceBiasIdentifier = "DepthDistanceBias";

	private const string NutritionWeightIdentifier = "NutritionWeight";

	private const string PauseOnEnemySpottedIdentifier = "PauseOnEnemySpotted";

	private const string PauseOnGnomadsIdentifier = "PauseOnGnomads";

	private const string PauseOnMerchantsIdentifier = "PauseOnMerchants";

	private const string AutoGenerateJobsIdentifier = "AutoGenerateJobs";

	private const string ShowActionBarIdentifier = "ShowActionBar";

	private const string ShowStockpilesIdentifier = "ShowStockpiles";

	private const string ShowFarmsIdentifier = "ShowFarms";

	private const string ShowPasturesIdentifier = "ShowPastures";

	private const string ShowPersonalQuartersIdentifier = "ShowPersonalQuarters";

	private const string ShowDormitoryIdentifier = "ShowDormitory";

	private const string ShowDiningRoomIdentifier = "ShowDiningRoom";

	private const string ShowHospitalIdentifier = "ShowHospital";

	private const string ShowGuardAreaIdentifier = "ShowGuardArea";

	private const string ShowPatrolRouteIdentifier = "ShowPatrolRoute";

	private const string HideMouseCursorWhileSelectingIdentifier = "HideMouseCursorWhileSelecting";

	private const string MaxTimeScaleIdentifier = "MaxTimeScale";

	private const string DebugModeIdentifier = "Debug";

	private const string ScreenWidthIdentifier = "Width";

	private const string ScreenHeightIdentifier = "Height";

	private const string FullScreenIdentifier = "FullScreenMode";

	private const string UIScaleIdentifier = "UIScale";

	private const string VSyncIdentifier = "VerticalSync";

	private const string MusicVolumeIdentifier = "MusicVolume";

	private const string SFXVolumeIdentifier = "EffectsVolume";

	private const string MusicStyleIdentifier = "MusicStyle";

	private const string Character_WindowSize = "Character_WindowSize";

	private const string Character_WindowPos = "Character_WindowPos";

	private const string SendMerchant_WindowSize = "SendMerchant_WindowSize";

	private const string SendMerchant_WindowPos = "SendMerchant_WindowPos";

	private const string Faction_WindowSize = "Faction_WindowSize";

	private const string Faction_WindowPos = "Faction_WindowPos";

	private const string Butcher_WindowSize = "Butcher_WindowSize";

	private const string Butcher_WindowPos = "Butcher_WindowPos";

	private const string MarketStall_WindowSize = "MarketStall_WindowSize";

	private const string MarketStall_WindowPos = "MarketStall_WindowPos";

	private const string Workshop_WindowSize = "Workshop_WindowSize";

	private const string Workshop_WindowPos = "Workshop_WindowPos";

	private const string Help_WindowSize = "Help_WindowSize";

	private const string Help_WindowPos = "Help_WindowPos";

	private const string Kingdom_WindowSize = "Kingdom_WindowSize";

	private const string Kingdom_WindowPos = "Kingdom_WindowPos";

	private const string Military_WindowSize = "Military_WindowSize";

	private const string Military_WindowPos = "Military_WindowPos";

	private const string Population_WindowSize = "Population_WindowSize";

	private const string Population_WindowPos = "Population_WindowPos";

	private const string Notification_WindowSize = "Notification_WindowSize";

	private const string Notification_WindowPos = "Notification_WindowPos";

	private const string Stock_WindowSize = "Stock_WindowSize";

	private const string Stock_WindowPos = "Stock_WindowPos";

	private const string Stockpile_WindowSize = "Stockpile_WindowSize";

	private const string Stockpile_WindowPos = "Stockpile_WindowPos";

	private uint mAutoSaveOnDay;

	private uint mDepthDistanceBias;

	private float mNutritionWeight;

	private bool mPauseOnEnemySpotted;

	private bool mPauseOnGnomads;

	private bool mPauseOnMerchants;

	private bool mAutoGenerateJobs;

	private bool mShowActionBar;

	private bool mShowStockpiles;

	private bool mShowFarms;

	private bool mShowPastures;

	private bool mShowPersonalQuarters;

	private bool mShowDormitory;

	private bool mShowDiningRoom;

	private bool mShowHospital;

	private bool mShowGuardArea;

	private bool mShowPatrolRoute;

	private bool mHideMouseCursorWhileSelecting;

	private uint mMaxTimeScale;

	private bool mDebugMode;

	private int mScreenWidth;

	private int mScreenHeight;

	private float mUIScale;

	private FullScreenMode mFullScreen;

	private bool mVSync;

	private float mMusicVolume;

	private float mSFXVolume;

	private uint mMusicStyle;

	private Dictionary<KeyboardActions, Tuple<Keys, Keys>> mActionKeyMap;

	public bool AutoSave => mAutoSaveOnDay != 0;

	public uint AutoSaveOnDay
	{
		get
		{
			return mAutoSaveOnDay;
		}
		set
		{
			mAutoSaveOnDay = value;
		}
	}

	public uint DepthDistanceBias
	{
		get
		{
			return mDepthDistanceBias;
		}
		set
		{
			mDepthDistanceBias = value;
		}
	}

	public float NutritionWeight
	{
		get
		{
			return mNutritionWeight;
		}
		set
		{
			mNutritionWeight = value;
		}
	}

	public bool PauseOnEnemySpotted
	{
		get
		{
			return mPauseOnEnemySpotted;
		}
		set
		{
			mPauseOnEnemySpotted = value;
		}
	}

	public bool PauseOnGnomads
	{
		get
		{
			return mPauseOnGnomads;
		}
		set
		{
			mPauseOnGnomads = value;
		}
	}

	public bool PauseOnMerchants
	{
		get
		{
			return mPauseOnMerchants;
		}
		set
		{
			mPauseOnMerchants = value;
		}
	}

	public bool AutoGenerateJobs
	{
		get
		{
			return mAutoGenerateJobs;
		}
		set
		{
			mAutoGenerateJobs = value;
		}
	}

	public bool ShowActionBar
	{
		get
		{
			return mShowActionBar;
		}
		set
		{
			mShowActionBar = value;
		}
	}

	public bool ShowStockpiles
	{
		get
		{
			return mShowStockpiles;
		}
		set
		{
			mShowStockpiles = value;
		}
	}

	public bool ShowFarms
	{
		get
		{
			return mShowFarms;
		}
		set
		{
			mShowFarms = value;
		}
	}

	public bool ShowPastures
	{
		get
		{
			return mShowPastures;
		}
		set
		{
			mShowPastures = value;
		}
	}

	public bool ShowPersonalQuarters
	{
		get
		{
			return mShowPersonalQuarters;
		}
		set
		{
			mShowPersonalQuarters = value;
		}
	}

	public bool ShowDormitory
	{
		get
		{
			return mShowDormitory;
		}
		set
		{
			mShowDormitory = value;
		}
	}

	public bool ShowDiningRoom
	{
		get
		{
			return mShowDiningRoom;
		}
		set
		{
			mShowDiningRoom = value;
		}
	}

	public bool ShowHospital
	{
		get
		{
			return mShowHospital;
		}
		set
		{
			mShowHospital = value;
		}
	}

	public bool ShowGuardArea
	{
		get
		{
			return mShowGuardArea;
		}
		set
		{
			mShowGuardArea = value;
		}
	}

	public bool ShowPatrolRoute
	{
		get
		{
			return mShowPatrolRoute;
		}
		set
		{
			mShowPatrolRoute = value;
		}
	}

	public bool HideMouseCursorWhileSelecting
	{
		get
		{
			return mHideMouseCursorWhileSelecting;
		}
		set
		{
			mHideMouseCursorWhileSelecting = value;
		}
	}

	public uint MaxTimeScale
	{
		get
		{
			return mMaxTimeScale;
		}
		set
		{
			mMaxTimeScale = value;
		}
	}

	public bool DebugMode
	{
		get
		{
			return mDebugMode;
		}
		set
		{
			mDebugMode = value;
		}
	}

	public int ScreenWidth
	{
		get
		{
			return mScreenWidth;
		}
		set
		{
			mScreenWidth = value;
		}
	}

	public int ScreenHeight
	{
		get
		{
			return mScreenHeight;
		}
		set
		{
			mScreenHeight = value;
		}
	}

	public float UIScale
	{
		get
		{
#if ANDROID
			if (mUIScale > 0f)
			{
				return mUIScale;
			}
			return Gnomoria.Android.AndroidDisplay.UIScale;
#else
			return 1f;
#endif
		}
	}

	public FullScreenMode FullScreen
	{
		get
		{
			return mFullScreen;
		}
		set
		{
			mFullScreen = value;
		}
	}

	public bool VSync
	{
		get
		{
			return mVSync;
		}
		set
		{
			mVSync = value;
		}
	}

	public float MusicVolume
	{
		get
		{
			return mMusicVolume;
		}
		set
		{
			mMusicVolume = value;
		}
	}

	public float SFXVolume
	{
		get
		{
			return mSFXVolume;
		}
		set
		{
			mSFXVolume = value;
		}
	}

	public uint MusicStyle
	{
		get
		{
			return mMusicStyle;
		}
		set
		{
			mMusicStyle = value;
		}
	}

	public Dictionary<KeyboardActions, Tuple<Keys, Keys>> ActionKeyMap => mActionKeyMap;

	public GameSettings()
	{
		mAutoSaveOnDay = 3u;
		mDepthDistanceBias = 3u;
		mNutritionWeight = 50f;
		mPauseOnEnemySpotted = true;
		mPauseOnGnomads = true;
		mPauseOnMerchants = true;
		mAutoGenerateJobs = true;
		mShowActionBar = true;
		mShowStockpiles = true;
		mShowFarms = true;
		mShowPastures = true;
		mShowPersonalQuarters = true;
		mShowDormitory = true;
		mShowDiningRoom = true;
		mShowHospital = true;
		mShowGuardArea = true;
		mShowPatrolRoute = true;
		mScreenWidth = 1024;
		mScreenHeight = 768;
#if ANDROID
		mUIScale = 0f;
#else
		mUIScale = 1f;
#endif
		mFullScreen = FullScreenMode.Windowed;
		mVSync = false;
		mMusicVolume = 1f;
		mSFXVolume = 1f;
		mMusicStyle = 0u;
		mHideMouseCursorWhileSelecting = false;
		mMaxTimeScale = 4u;
		mActionKeyMap = new Dictionary<KeyboardActions, Tuple<Keys, Keys>>();
		AssignDefaultKeys();
		string text = GnomanEmpire.SaveFolderPath();
		if (File.Exists(text + "settings.ini"))
		{
			ReadSettings();
		}
		else
		{
			WriteSettings();
		}
		GnomanEmpire.Instance.Graphics.DeviceReset += Graphics_DeviceReset;
	}

	public void ApplyAllChanges()
	{
		ApplyGameplayChanges();
		ApplyDisplayChanges();
		ApplyAudioChanges();
		ApplyControlChanges();
	}

	public void ApplyGameplayChanges()
	{
		WriteSettings();
	}

	public void ApplyDisplayChanges()
	{
		GraphicsDeviceManager graphics = GnomanEmpire.Instance.Graphics;
#if ANDROID
		// CurrentDisplayMode pode ainda conter a orientacao antiga durante OnCreate.
		// A Activity captura os pixels reais da janela antes de Run().
		if (Gnomoria.Android.AndroidDisplay.Width > 0 && Gnomoria.Android.AndroidDisplay.Height > 0)
		{
			mScreenWidth = Gnomoria.Android.AndroidDisplay.Width;
			mScreenHeight = Gnomoria.Android.AndroidDisplay.Height;
		}
		else
		{
			Rectangle clientBounds = GnomanEmpire.Instance.Window.ClientBounds;
			mScreenWidth = clientBounds.Width;
			mScreenHeight = clientBounds.Height;
		}
		graphics.IsFullScreen = true;
#else
		switch (mFullScreen)
		{
		case FullScreenMode.Windowed:
			graphics.IsFullScreen = false;
			break;
		case FullScreenMode.FullScreen:
			graphics.IsFullScreen = true;
			break;
		case FullScreenMode.FullScreenBorderless:
		{
			graphics.IsFullScreen = false;
			DisplayMode currentDisplayMode = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode;
			if (currentDisplayMode.Width >= 800)
			{
				mScreenWidth = currentDisplayMode.Width;
			}
			if (currentDisplayMode.Width >= 600)
			{
				mScreenHeight = currentDisplayMode.Height;
			}
			break;
		}
		}
#endif
		graphics.PreferredBackBufferWidth = mScreenWidth;
		graphics.PreferredBackBufferHeight = mScreenHeight;
		graphics.SynchronizeWithVerticalRetrace = mVSync;
		graphics.ApplyChanges();
		WriteSettings();
	}

	public void ApplyAudioChanges()
	{
		AudioManager audioManager = GnomanEmpire.Instance.AudioManager;
		audioManager.MusicVolume = mMusicVolume;
		audioManager.SFXVolume = mSFXVolume;
		audioManager.MusicStyle = mMusicStyle;
		WriteSettings();
	}

	public void ApplyControlChanges()
	{
		InputManager inputManager = GnomanEmpire.Instance.InputManager;
		foreach (KeyValuePair<KeyboardActions, Tuple<Keys, Keys>> item in mActionKeyMap)
		{
			if (item.Value.Item2 == Keys.None)
			{
				inputManager.AssignAction(item.Key, item.Value.Item1);
			}
			else
			{
				inputManager.AssignAction(item.Key, item.Value.Item1, item.Value.Item2);
			}
		}
		WriteSettings();
	}

	public void ApplyUIChanges()
	{
		WriteSettings();
	}

	private void Graphics_DeviceReset(object sender, EventArgs e)
	{
	}

	private void ReadSettings()
	{
		using (StreamReader streamReader = new StreamReader(GnomanEmpire.SaveFolderPath() + "settings.ini"))
		{
			while (streamReader.Peek() != -1)
			{
				ReadLine(streamReader.ReadLine());
			}
		}
		WriteSettings();
	}

	private void ReadLine(string line)
	{
		string[] array = line.Split(new char[2] { ' ', '=' }, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length == 0)
		{
			return;
		}
		bool result9;
		bool result6;
		float result10;
		uint result4;
		uint result5;
		uint result;
		uint result2;
		switch (array[0])
		{
		case "AutoSaveOnDay":
			if (array.Length > 1)
			{
				if (uint.TryParse(array[1], out var result7))
				{
					mAutoSaveOnDay = (uint)MathHelper.Clamp(result7, 0f, 12f);
				}
				else
				{
					Console.WriteLine("Error reading AutoSaveOnDay");
				}
			}
			break;
		case "DepthDistanceBias":
			if (array.Length > 1)
			{
				if (uint.TryParse(array[1], out var result18))
				{
					mDepthDistanceBias = (uint)MathHelper.Clamp(result18, 1f, 32f);
				}
				else
				{
					Console.WriteLine("Error reading DepthDistanceBias");
				}
			}
			break;
		case "NutritionWeight":
			if (array.Length > 1)
			{
				if (float.TryParse(array[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var result13))
				{
					mNutritionWeight = MathHelper.Clamp(result13, 0f, 100f);
				}
				else
				{
					Console.WriteLine("Error reading NutritionWeight");
				}
			}
			break;
		case "PauseOnEnemySpotted":
			if (array.Length > 1)
			{
				if (bool.TryParse(array[1], out result9))
				{
					mPauseOnEnemySpotted = result9;
				}
				else
				{
					Console.WriteLine("Error reading PauseOnEnemySpotted");
				}
			}
			break;
		case "PauseOnGnomads":
			if (array.Length > 1)
			{
				if (bool.TryParse(array[1], out result9))
				{
					mPauseOnGnomads = result9;
				}
				else
				{
					Console.WriteLine("Error reading PauseOnGnomads");
				}
			}
			break;
		case "PauseOnMerchants":
			if (array.Length > 1)
			{
				if (bool.TryParse(array[1], out result9))
				{
					mPauseOnMerchants = result9;
				}
				else
				{
					Console.WriteLine("Error reading PauseOnMerchants");
				}
			}
			break;
		case "AutoGenerateJobs":
			if (array.Length > 1)
			{
				if (bool.TryParse(array[1], out var result3))
				{
					mAutoGenerateJobs = result3;
				}
				else
				{
					Console.WriteLine("Error reading AutoGenerateJobs");
				}
			}
			break;
		case "ShowActionBar":
			if (array.Length > 1)
			{
				if (bool.TryParse(array[1], out result6))
				{
					mShowActionBar = result6;
				}
				else
				{
					Console.WriteLine("Error reading ShowActionBar");
				}
			}
			break;
		case "ShowStockpiles":
			if (array.Length > 1)
			{
				if (bool.TryParse(array[1], out result6))
				{
					mShowStockpiles = result6;
				}
				else
				{
					Console.WriteLine("Error reading ShowStockpiles");
				}
			}
			break;
		case "ShowFarms":
			if (array.Length > 1)
			{
				if (bool.TryParse(array[1], out result6))
				{
					mShowFarms = result6;
				}
				else
				{
					Console.WriteLine("Error reading ShowFarms");
				}
			}
			break;
		case "ShowPastures":
			if (array.Length > 1)
			{
				if (bool.TryParse(array[1], out result6))
				{
					mShowPastures = result6;
				}
				else
				{
					Console.WriteLine("Error reading ShowPastures");
				}
			}
			break;
		case "ShowPersonalQuarters":
			if (array.Length > 1)
			{
				if (bool.TryParse(array[1], out result6))
				{
					mShowPersonalQuarters = result6;
				}
				else
				{
					Console.WriteLine("Error reading ShowPersonalQuarters");
				}
			}
			break;
		case "ShowDormitory":
			if (array.Length > 1)
			{
				if (bool.TryParse(array[1], out result6))
				{
					mShowDormitory = result6;
				}
				else
				{
					Console.WriteLine("Error reading ShowDormitory");
				}
			}
			break;
		case "ShowDiningRoom":
			if (array.Length > 1)
			{
				if (bool.TryParse(array[1], out result6))
				{
					mShowDiningRoom = result6;
				}
				else
				{
					Console.WriteLine("Error reading ShowDiningRoom");
				}
			}
			break;
		case "ShowHospital":
			if (array.Length > 1)
			{
				if (bool.TryParse(array[1], out result6))
				{
					mShowHospital = result6;
				}
				else
				{
					Console.WriteLine("Error reading ShowHospital");
				}
			}
			break;
		case "ShowGuardArea":
			if (array.Length > 1)
			{
				if (bool.TryParse(array[1], out result6))
				{
					mShowGuardArea = result6;
				}
				else
				{
					Console.WriteLine("Error reading ShowGuardArea");
				}
			}
			break;
		case "ShowPatrolRoute":
			if (array.Length > 1)
			{
				if (bool.TryParse(array[1], out result6))
				{
					mShowPatrolRoute = result6;
				}
				else
				{
					Console.WriteLine("Error reading ShowPatrolRoute");
				}
			}
			break;
		case "HideMouseCursorWhileSelecting":
			if (array.Length > 1)
			{
				if (bool.TryParse(array[1], out var result15))
				{
					mHideMouseCursorWhileSelecting = result15;
				}
				else
				{
					Console.WriteLine("Error reading HideMouseCursorWhileSelecting");
				}
			}
			break;
		case "MaxTimeScale":
			if (array.Length > 1)
			{
				if (uint.TryParse(array[1], out var result12))
				{
					mMaxTimeScale = (uint)MathHelper.Clamp(result12, 2f, 256f);
				}
				else
				{
					Console.WriteLine("Error reading MaxTimeScale");
				}
			}
			break;
		case "Debug":
			if (array.Length > 1)
			{
				if (bool.TryParse(array[1], out var result11))
				{
					mDebugMode = result11;
				}
				else
				{
					Console.WriteLine("Error reading Debug");
				}
			}
			break;
		case "Width":
		{
			if (array.Length <= 1)
			{
				break;
			}
			if (int.TryParse(array[1], out var result19))
			{
				if (result19 >= 800)
				{
					mScreenWidth = result19;
				}
			}
			else
			{
				Console.WriteLine("Error reading Width");
			}
			break;
		}
		case "Height":
		{
			if (array.Length <= 1)
			{
				break;
			}
			if (int.TryParse(array[1], out var result17))
			{
				if (result17 >= 600)
				{
					mScreenHeight = result17;
				}
			}
			else
			{
				Console.WriteLine("Error reading Height");
			}
			break;
		}
		case "FullScreenMode":
		{
			if (array.Length <= 1)
			{
				break;
			}
			if (int.TryParse(array[1], out var result16))
			{
				if (Enum.IsDefined(typeof(FullScreenMode), result16))
				{
					mFullScreen = (FullScreenMode)result16;
				}
			}
			else
			{
				Console.WriteLine("Error reading FullScreenMode");
			}
			break;
		}
		case "UIScale":
			if (array.Length > 1 && float.TryParse(array[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var uiScale))
			{
				mUIScale = MathHelper.Clamp(uiScale, 0f, 4f);
			}
			break;
		case "VerticalSync":
			if (array.Length > 1)
			{
				if (bool.TryParse(array[1], out var result14))
				{
					mVSync = result14;
				}
				else
				{
					Console.WriteLine("Error reading VerticalSync");
				}
			}
			break;
		case "MusicVolume":
			if (array.Length > 1)
			{
				if (float.TryParse(array[1], NumberStyles.Float, CultureInfo.InvariantCulture, out result10))
				{
					mMusicVolume = MathHelper.Clamp(result10, 0f, 1f);
				}
				else
				{
					Console.WriteLine("Error reading MusicVolume");
				}
			}
			break;
		case "EffectsVolume":
			if (array.Length > 1)
			{
				if (float.TryParse(array[1], NumberStyles.Float, CultureInfo.InvariantCulture, out result10))
				{
					mSFXVolume = MathHelper.Clamp(result10, 0f, 1f);
				}
				else
				{
					Console.WriteLine("Error reading EffectsVolume");
				}
			}
			break;
		case "MusicStyle":
			if (array.Length > 1)
			{
				if (uint.TryParse(array[1], out var result8))
				{
					mMusicStyle = (uint)MathHelper.Clamp(result8, 0f, 1f);
				}
				else
				{
					Console.WriteLine("Error reading MusicStyle");
				}
			}
			break;
		case "Character_WindowSize":
			if (array.Length > 2)
			{
				if (uint.TryParse(array[1], out result4) && uint.TryParse(array[2], out result5))
				{
					ViewCharacterUI.DefaultWidth = (int)result4;
					ViewCharacterUI.DefaultHeight = (int)result5;
				}
				else
				{
					Console.WriteLine("Error reading Character_WindowSize");
				}
			}
			break;
		case "Character_WindowPos":
			if (array.Length > 2)
			{
				if (uint.TryParse(array[1], out result) && uint.TryParse(array[2], out result2))
				{
					ViewCharacterUI.DefaultPosition = new Vector2(result, result2);
				}
				else
				{
					Console.WriteLine("Error reading Character_WindowPos");
				}
			}
			break;
		case "SendMerchant_WindowSize":
			if (array.Length > 2)
			{
				if (uint.TryParse(array[1], out result4) && uint.TryParse(array[2], out result5))
				{
					SendMerchantUI.DefaultWidth = (int)result4;
					SendMerchantUI.DefaultHeight = (int)result5;
				}
				else
				{
					Console.WriteLine("Error reading SendMerchant_WindowSize");
				}
			}
			break;
		case "SendMerchant_WindowPos":
			if (array.Length > 2)
			{
				if (uint.TryParse(array[1], out result) && uint.TryParse(array[2], out result2))
				{
					SendMerchantUI.DefaultPosition = new Vector2(result, result2);
				}
				else
				{
					Console.WriteLine("Error reading SendMerchant_WindowPos");
				}
			}
			break;
		case "Faction_WindowSize":
			if (array.Length > 2)
			{
				if (uint.TryParse(array[1], out result4) && uint.TryParse(array[2], out result5))
				{
					ViewFactionUI.DefaultWidth = (int)result4;
					ViewFactionUI.DefaultHeight = (int)result5;
				}
				else
				{
					Console.WriteLine("Error reading Faction_WindowSize");
				}
			}
			break;
		case "Faction_WindowPos":
			if (array.Length > 2)
			{
				if (uint.TryParse(array[1], out result) && uint.TryParse(array[2], out result2))
				{
					ViewFactionUI.DefaultPosition = new Vector2(result, result2);
				}
				else
				{
					Console.WriteLine("Error reading Faction_WindowPos");
				}
			}
			break;
		case "Butcher_WindowSize":
			if (array.Length > 2)
			{
				if (uint.TryParse(array[1], out result4) && uint.TryParse(array[2], out result5))
				{
					ButcherShopUI.DefaultWidth = (int)result4;
					ButcherShopUI.DefaultHeight = (int)result5;
				}
				else
				{
					Console.WriteLine("Error reading Butcher_WindowSize");
				}
			}
			break;
		case "Butcher_WindowPos":
			if (array.Length > 2)
			{
				if (uint.TryParse(array[1], out result) && uint.TryParse(array[2], out result2))
				{
					ButcherShopUI.DefaultPosition = new Vector2(result, result2);
				}
				else
				{
					Console.WriteLine("Error reading Butcher_WindowPos");
				}
			}
			break;
		case "MarketStall_WindowSize":
			if (array.Length > 2)
			{
				if (uint.TryParse(array[1], out result4) && uint.TryParse(array[2], out result5))
				{
					MarketStallUI.DefaultWidth = (int)result4;
					MarketStallUI.DefaultHeight = (int)result5;
				}
				else
				{
					Console.WriteLine("Error reading MarketStall_WindowSize");
				}
			}
			break;
		case "MarketStall_WindowPos":
			if (array.Length > 2)
			{
				if (uint.TryParse(array[1], out result) && uint.TryParse(array[2], out result2))
				{
					MarketStallUI.DefaultPosition = new Vector2(result, result2);
				}
				else
				{
					Console.WriteLine("Error reading MarketStall_WindowPos");
				}
			}
			break;
		case "Workshop_WindowSize":
			if (array.Length > 2)
			{
				if (uint.TryParse(array[1], out result4) && uint.TryParse(array[2], out result5))
				{
					WorkshopUI.DefaultWidth = (int)result4;
					WorkshopUI.DefaultHeight = (int)result5;
				}
				else
				{
					Console.WriteLine("Error reading Workshop_WindowSize");
				}
			}
			break;
		case "Workshop_WindowPos":
			if (array.Length > 2)
			{
				if (uint.TryParse(array[1], out result) && uint.TryParse(array[2], out result2))
				{
					WorkshopUI.DefaultPosition = new Vector2(result, result2);
				}
				else
				{
					Console.WriteLine("Error reading Workshop_WindowPos");
				}
			}
			break;
		case "Help_WindowSize":
			if (array.Length > 2)
			{
				if (uint.TryParse(array[1], out result4) && uint.TryParse(array[2], out result5))
				{
					HelpUI.DefaultWidth = (int)result4;
					HelpUI.DefaultHeight = (int)result5;
				}
				else
				{
					Console.WriteLine("Error reading Help_WindowSize");
				}
			}
			break;
		case "Help_WindowPos":
			if (array.Length > 2)
			{
				if (uint.TryParse(array[1], out result) && uint.TryParse(array[2], out result2))
				{
					HelpUI.DefaultPosition = new Vector2(result, result2);
				}
				else
				{
					Console.WriteLine("Error reading Help_WindowPos");
				}
			}
			break;
		case "Kingdom_WindowSize":
			if (array.Length > 2)
			{
				if (uint.TryParse(array[1], out result4) && uint.TryParse(array[2], out result5))
				{
					KingdomUI.DefaultWidth = (int)result4;
					KingdomUI.DefaultHeight = (int)result5;
				}
				else
				{
					Console.WriteLine("Error reading Kingdom_WindowSize");
				}
			}
			break;
		case "Kingdom_WindowPos":
			if (array.Length > 2)
			{
				if (uint.TryParse(array[1], out result) && uint.TryParse(array[2], out result2))
				{
					KingdomUI.DefaultPosition = new Vector2(result, result2);
				}
				else
				{
					Console.WriteLine("Error reading Kingdom_WindowPos");
				}
			}
			break;
		case "Military_WindowSize":
			if (array.Length > 2)
			{
				if (uint.TryParse(array[1], out result4) && uint.TryParse(array[2], out result5))
				{
					MilitaryUI.DefaultWidth = (int)result4;
					MilitaryUI.DefaultHeight = (int)result5;
				}
				else
				{
					Console.WriteLine("Error reading Military_WindowSize");
				}
			}
			break;
		case "Military_WindowPos":
			if (array.Length > 2)
			{
				if (uint.TryParse(array[1], out result) && uint.TryParse(array[2], out result2))
				{
					MilitaryUI.DefaultPosition = new Vector2(result, result2);
				}
				else
				{
					Console.WriteLine("Error reading Military_WindowPos");
				}
			}
			break;
		case "Population_WindowSize":
			if (array.Length > 2)
			{
				if (uint.TryParse(array[1], out result4) && uint.TryParse(array[2], out result5))
				{
					PopulationUI.DefaultWidth = (int)result4;
					PopulationUI.DefaultHeight = (int)result5;
				}
				else
				{
					Console.WriteLine("Error reading Population_WindowSize");
				}
			}
			break;
		case "Population_WindowPos":
			if (array.Length > 2)
			{
				if (uint.TryParse(array[1], out result) && uint.TryParse(array[2], out result2))
				{
					PopulationUI.DefaultPosition = new Vector2(result, result2);
				}
				else
				{
					Console.WriteLine("Error reading Population_WindowPos");
				}
			}
			break;
		case "Notification_WindowSize":
			if (array.Length > 2)
			{
				if (uint.TryParse(array[1], out result4) && uint.TryParse(array[2], out result5))
				{
					NotificationOverviewWindow.DefaultWidth = (int)result4;
					NotificationOverviewWindow.DefaultHeight = (int)result5;
				}
				else
				{
					Console.WriteLine("Error reading Notification_WindowSize");
				}
			}
			break;
		case "Notification_WindowPos":
			if (array.Length > 2)
			{
				if (uint.TryParse(array[1], out result) && uint.TryParse(array[2], out result2))
				{
					NotificationOverviewWindow.DefaultPosition = new Vector2(result, result2);
				}
				else
				{
					Console.WriteLine("Error reading Notification_WindowPos");
				}
			}
			break;
		case "Stock_WindowSize":
			if (array.Length > 2)
			{
				if (uint.TryParse(array[1], out result4) && uint.TryParse(array[2], out result5))
				{
					StockUI.DefaultWidth = (int)result4;
					StockUI.DefaultHeight = (int)result5;
				}
				else
				{
					Console.WriteLine("Error reading Stock_WindowSize");
				}
			}
			break;
		case "Stock_WindowPos":
			if (array.Length > 2)
			{
				if (uint.TryParse(array[1], out result) && uint.TryParse(array[2], out result2))
				{
					StockUI.DefaultPosition = new Vector2(result, result2);
				}
				else
				{
					Console.WriteLine("Error reading Stock_WindowPos");
				}
			}
			break;
		case "Stockpile_WindowSize":
			if (array.Length > 2)
			{
				if (uint.TryParse(array[1], out result4) && uint.TryParse(array[2], out result5))
				{
					StockpileUI.DefaultWidth = (int)result4;
					StockpileUI.DefaultHeight = (int)result5;
				}
				else
				{
					Console.WriteLine("Error reading Stockpile_WindowSize");
				}
			}
			break;
		case "Stockpile_WindowPos":
			if (array.Length > 2)
			{
				if (uint.TryParse(array[1], out result) && uint.TryParse(array[2], out result2))
				{
					StockpileUI.DefaultPosition = new Vector2(result, result2);
				}
				else
				{
					Console.WriteLine("Error reading Stockpile_WindowPos");
				}
			}
			break;
		}
		if (!Enum.TryParse<KeyboardActions>(array[0], out var result20) || array.Length <= 1)
		{
			return;
		}
		if (Enum.TryParse<Keys>(array[1], out var result21))
		{
			Keys result22 = Keys.None;
			if (array.Length > 2)
			{
				Enum.TryParse<Keys>(array[2], out result22);
			}
			Tuple<Keys, Keys> tuple = new Tuple<Keys, Keys>(result21, result22);
			CheckAndClearKeys(tuple);
			mActionKeyMap[result20] = tuple;
		}
		else
		{
			Console.WriteLine("Error reading " + array[0]);
		}
	}

	private void WriteSettings()
	{
		try
		{
			using StreamWriter streamWriter = new StreamWriter(GnomanEmpire.SaveFolderPath() + "settings.ini");
			streamWriter.WriteLine("[Gameplay]");
			streamWriter.WriteLine(string.Format("{0} = {1}", "AutoSaveOnDay", mAutoSaveOnDay));
			streamWriter.WriteLine(string.Format("{0} = {1}", "DepthDistanceBias", mDepthDistanceBias));
			streamWriter.WriteLine(string.Format("{0} = {1}", "NutritionWeight", mNutritionWeight));
			streamWriter.WriteLine(string.Format("{0} = {1}", "PauseOnEnemySpotted", mPauseOnEnemySpotted));
			streamWriter.WriteLine(string.Format("{0} = {1}", "PauseOnGnomads", mPauseOnGnomads));
			streamWriter.WriteLine(string.Format("{0} = {1}", "PauseOnMerchants", mPauseOnMerchants));
			streamWriter.WriteLine(string.Format("{0} = {1}", "AutoGenerateJobs", mAutoGenerateJobs));
			streamWriter.WriteLine(string.Format("{0} = {1}", "ShowActionBar", mShowActionBar));
			streamWriter.WriteLine(string.Format("{0} = {1}", "ShowStockpiles", mShowStockpiles));
			streamWriter.WriteLine(string.Format("{0} = {1}", "ShowFarms", mShowFarms));
			streamWriter.WriteLine(string.Format("{0} = {1}", "ShowPastures", mShowPastures));
			streamWriter.WriteLine(string.Format("{0} = {1}", "ShowPersonalQuarters", mShowPersonalQuarters));
			streamWriter.WriteLine(string.Format("{0} = {1}", "ShowDormitory", mShowDormitory));
			streamWriter.WriteLine(string.Format("{0} = {1}", "ShowDiningRoom", mShowDiningRoom));
			streamWriter.WriteLine(string.Format("{0} = {1}", "ShowHospital", mShowHospital));
			streamWriter.WriteLine(string.Format("{0} = {1}", "ShowGuardArea", mShowGuardArea));
			streamWriter.WriteLine(string.Format("{0} = {1}", "ShowPatrolRoute", mShowPatrolRoute));
			streamWriter.WriteLine(string.Format("{0} = {1}", "HideMouseCursorWhileSelecting", mHideMouseCursorWhileSelecting));
			streamWriter.WriteLine(string.Format("{0} = {1}", "MaxTimeScale", mMaxTimeScale));
			streamWriter.WriteLine(string.Format("{0} = {1}", "Debug", mDebugMode));
			streamWriter.WriteLine("");
			streamWriter.WriteLine("[Display]");
			streamWriter.WriteLine(string.Format("{0} = {1}", "Width", mScreenWidth));
			streamWriter.WriteLine(string.Format("{0} = {1}", "Height", mScreenHeight));
			streamWriter.WriteLine(string.Format("{0} = {1}", "FullScreenMode", (int)mFullScreen));
			streamWriter.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0} = {1}", "UIScale", mUIScale));
			streamWriter.WriteLine(string.Format("{0} = {1}", "VerticalSync", mVSync));
			streamWriter.WriteLine("");
			streamWriter.WriteLine("[Audio]");
			streamWriter.WriteLine(string.Format("{0} = {1}", "MusicVolume", mMusicVolume));
			streamWriter.WriteLine(string.Format("{0} = {1}", "EffectsVolume", mSFXVolume));
			streamWriter.WriteLine(string.Format("{0} = {1}", "MusicStyle", mMusicStyle));
			streamWriter.WriteLine("");
			InputManager inputManager = GnomanEmpire.Instance.InputManager;
			streamWriter.WriteLine("[Controls]");
			foreach (KeyValuePair<KeyboardActions, Tuple<Keys, Keys>> item in mActionKeyMap)
			{
				streamWriter.WriteLine($"{item.Key.ToString()} = {GetKeyString(item.Value)}");
			}
			streamWriter.WriteLine("");
			streamWriter.WriteLine("[UI]");
			streamWriter.WriteLine(string.Format("{0} = {1} {2}", "Character_WindowSize", ViewCharacterUI.DefaultWidth, ViewCharacterUI.DefaultHeight));
			streamWriter.WriteLine(string.Format("{0} = {1} {2}", "Character_WindowPos", ViewCharacterUI.DefaultPosition.X, ViewCharacterUI.DefaultPosition.Y));
			streamWriter.WriteLine(string.Format("{0} = {1} {2}", "SendMerchant_WindowSize", SendMerchantUI.DefaultWidth, SendMerchantUI.DefaultHeight));
			streamWriter.WriteLine(string.Format("{0} = {1} {2}", "SendMerchant_WindowPos", SendMerchantUI.DefaultPosition.X, SendMerchantUI.DefaultPosition.Y));
			streamWriter.WriteLine(string.Format("{0} = {1} {2}", "Faction_WindowSize", ViewFactionUI.DefaultWidth, ViewFactionUI.DefaultHeight));
			streamWriter.WriteLine(string.Format("{0} = {1} {2}", "Faction_WindowPos", ViewFactionUI.DefaultPosition.X, ViewFactionUI.DefaultPosition.Y));
			streamWriter.WriteLine(string.Format("{0} = {1} {2}", "Butcher_WindowSize", ButcherShopUI.DefaultWidth, ButcherShopUI.DefaultHeight));
			streamWriter.WriteLine(string.Format("{0} = {1} {2}", "Butcher_WindowPos", ButcherShopUI.DefaultPosition.X, ButcherShopUI.DefaultPosition.Y));
			streamWriter.WriteLine(string.Format("{0} = {1} {2}", "MarketStall_WindowSize", MarketStallUI.DefaultWidth, MarketStallUI.DefaultHeight));
			streamWriter.WriteLine(string.Format("{0} = {1} {2}", "MarketStall_WindowPos", MarketStallUI.DefaultPosition.X, MarketStallUI.DefaultPosition.Y));
			streamWriter.WriteLine(string.Format("{0} = {1} {2}", "Workshop_WindowSize", WorkshopUI.DefaultWidth, WorkshopUI.DefaultHeight));
			streamWriter.WriteLine(string.Format("{0} = {1} {2}", "Workshop_WindowPos", WorkshopUI.DefaultPosition.X, WorkshopUI.DefaultPosition.Y));
			streamWriter.WriteLine(string.Format("{0} = {1} {2}", "Help_WindowSize", HelpUI.DefaultWidth, HelpUI.DefaultHeight));
			streamWriter.WriteLine(string.Format("{0} = {1} {2}", "Help_WindowPos", HelpUI.DefaultPosition.X, HelpUI.DefaultPosition.Y));
			streamWriter.WriteLine(string.Format("{0} = {1} {2}", "Kingdom_WindowSize", KingdomUI.DefaultWidth, KingdomUI.DefaultHeight));
			streamWriter.WriteLine(string.Format("{0} = {1} {2}", "Kingdom_WindowPos", KingdomUI.DefaultPosition.X, KingdomUI.DefaultPosition.Y));
			streamWriter.WriteLine(string.Format("{0} = {1} {2}", "Military_WindowSize", MilitaryUI.DefaultWidth, MilitaryUI.DefaultHeight));
			streamWriter.WriteLine(string.Format("{0} = {1} {2}", "Military_WindowPos", MilitaryUI.DefaultPosition.X, MilitaryUI.DefaultPosition.Y));
			streamWriter.WriteLine(string.Format("{0} = {1} {2}", "Population_WindowSize", PopulationUI.DefaultWidth, PopulationUI.DefaultHeight));
			streamWriter.WriteLine(string.Format("{0} = {1} {2}", "Population_WindowPos", PopulationUI.DefaultPosition.X, PopulationUI.DefaultPosition.Y));
			streamWriter.WriteLine(string.Format("{0} = {1} {2}", "Notification_WindowSize", NotificationOverviewWindow.DefaultWidth, NotificationOverviewWindow.DefaultHeight));
			streamWriter.WriteLine(string.Format("{0} = {1} {2}", "Notification_WindowPos", NotificationOverviewWindow.DefaultPosition.X, NotificationOverviewWindow.DefaultPosition.Y));
			streamWriter.WriteLine(string.Format("{0} = {1} {2}", "Stock_WindowSize", StockUI.DefaultWidth, StockUI.DefaultHeight));
			streamWriter.WriteLine(string.Format("{0} = {1} {2}", "Stock_WindowPos", StockUI.DefaultPosition.X, StockUI.DefaultPosition.Y));
			streamWriter.WriteLine(string.Format("{0} = {1} {2}", "Stockpile_WindowSize", StockpileUI.DefaultWidth, StockpileUI.DefaultHeight));
			streamWriter.WriteLine(string.Format("{0} = {1} {2}", "Stockpile_WindowPos", StockpileUI.DefaultPosition.X, StockpileUI.DefaultPosition.Y));
		}
		catch
		{
		}
	}

	public void AssignDefaultKeys()
	{
		mActionKeyMap[KeyboardActions.QuickSave] = new Tuple<Keys, Keys>(Keys.F4, Keys.None);
		mActionKeyMap[KeyboardActions.Pause] = new Tuple<Keys, Keys>(Keys.Space, Keys.None);
		mActionKeyMap[KeyboardActions.RotateObject] = new Tuple<Keys, Keys>(Keys.R, Keys.None);
		mActionKeyMap[KeyboardActions.ShortWalls] = new Tuple<Keys, Keys>(Keys.F, Keys.None);
		mActionKeyMap[KeyboardActions.HiddenCells] = new Tuple<Keys, Keys>(Keys.E, Keys.None);
		mActionKeyMap[KeyboardActions.ShowAxles] = new Tuple<Keys, Keys>(Keys.Q, Keys.None);
		mActionKeyMap[KeyboardActions.ShowDarkness] = new Tuple<Keys, Keys>(Keys.None, Keys.None);
		mActionKeyMap[KeyboardActions.PanCameraUp] = new Tuple<Keys, Keys>(Keys.W, Keys.None);
		mActionKeyMap[KeyboardActions.PanCameraLeft] = new Tuple<Keys, Keys>(Keys.A, Keys.None);
		mActionKeyMap[KeyboardActions.PanCameraDown] = new Tuple<Keys, Keys>(Keys.S, Keys.None);
		mActionKeyMap[KeyboardActions.PanCameraRight] = new Tuple<Keys, Keys>(Keys.D, Keys.None);
		mActionKeyMap[KeyboardActions.DecreaseDepth] = new Tuple<Keys, Keys>(Keys.OemMinus, Keys.None);
		mActionKeyMap[KeyboardActions.IncreaseDepth] = new Tuple<Keys, Keys>(Keys.OemPlus, Keys.None);
		mActionKeyMap[KeyboardActions.RotateCameraLeft] = new Tuple<Keys, Keys>(Keys.OemComma, Keys.None);
		mActionKeyMap[KeyboardActions.RotateCameraRight] = new Tuple<Keys, Keys>(Keys.OemPeriod, Keys.None);
		mActionKeyMap[KeyboardActions.ZoomIn] = new Tuple<Keys, Keys>(Keys.LeftControl, Keys.OemPlus);
		mActionKeyMap[KeyboardActions.ZoomOut] = new Tuple<Keys, Keys>(Keys.LeftControl, Keys.OemMinus);
		mActionKeyMap[KeyboardActions.ActionButton1] = new Tuple<Keys, Keys>(Keys.D1, Keys.None);
		mActionKeyMap[KeyboardActions.ActionButton2] = new Tuple<Keys, Keys>(Keys.D2, Keys.None);
		mActionKeyMap[KeyboardActions.ActionButton3] = new Tuple<Keys, Keys>(Keys.D3, Keys.None);
		mActionKeyMap[KeyboardActions.ActionButton4] = new Tuple<Keys, Keys>(Keys.D4, Keys.None);
		mActionKeyMap[KeyboardActions.ActionButton5] = new Tuple<Keys, Keys>(Keys.D5, Keys.None);
		mActionKeyMap[KeyboardActions.ActionButton6] = new Tuple<Keys, Keys>(Keys.D6, Keys.None);
		mActionKeyMap[KeyboardActions.ActionButton7] = new Tuple<Keys, Keys>(Keys.D7, Keys.None);
		mActionKeyMap[KeyboardActions.ActionButton8] = new Tuple<Keys, Keys>(Keys.D8, Keys.None);
		mActionKeyMap[KeyboardActions.ActionButton9] = new Tuple<Keys, Keys>(Keys.D9, Keys.None);
		mActionKeyMap[KeyboardActions.ActionButton10] = new Tuple<Keys, Keys>(Keys.D0, Keys.None);
		mActionKeyMap[KeyboardActions.RecallBookmark1] = new Tuple<Keys, Keys>(Keys.LeftShift, Keys.D1);
		mActionKeyMap[KeyboardActions.RecallBookmark2] = new Tuple<Keys, Keys>(Keys.LeftShift, Keys.D2);
		mActionKeyMap[KeyboardActions.RecallBookmark3] = new Tuple<Keys, Keys>(Keys.LeftShift, Keys.D3);
		mActionKeyMap[KeyboardActions.RecallBookmark4] = new Tuple<Keys, Keys>(Keys.LeftShift, Keys.D4);
		mActionKeyMap[KeyboardActions.RecallBookmark5] = new Tuple<Keys, Keys>(Keys.LeftShift, Keys.D5);
		mActionKeyMap[KeyboardActions.RecallBookmark6] = new Tuple<Keys, Keys>(Keys.LeftShift, Keys.D6);
		mActionKeyMap[KeyboardActions.RecallBookmark7] = new Tuple<Keys, Keys>(Keys.LeftShift, Keys.D7);
		mActionKeyMap[KeyboardActions.RecallBookmark8] = new Tuple<Keys, Keys>(Keys.LeftShift, Keys.D8);
		mActionKeyMap[KeyboardActions.SetBookmark1] = new Tuple<Keys, Keys>(Keys.LeftControl, Keys.D1);
		mActionKeyMap[KeyboardActions.SetBookmark2] = new Tuple<Keys, Keys>(Keys.LeftControl, Keys.D2);
		mActionKeyMap[KeyboardActions.SetBookmark3] = new Tuple<Keys, Keys>(Keys.LeftControl, Keys.D3);
		mActionKeyMap[KeyboardActions.SetBookmark4] = new Tuple<Keys, Keys>(Keys.LeftControl, Keys.D4);
		mActionKeyMap[KeyboardActions.SetBookmark5] = new Tuple<Keys, Keys>(Keys.LeftControl, Keys.D5);
		mActionKeyMap[KeyboardActions.SetBookmark6] = new Tuple<Keys, Keys>(Keys.LeftControl, Keys.D6);
		mActionKeyMap[KeyboardActions.SetBookmark7] = new Tuple<Keys, Keys>(Keys.LeftControl, Keys.D7);
		mActionKeyMap[KeyboardActions.SetBookmark8] = new Tuple<Keys, Keys>(Keys.LeftControl, Keys.D8);
		mActionKeyMap[KeyboardActions.MineWall] = new Tuple<Keys, Keys>(Keys.None, Keys.None);
		mActionKeyMap[KeyboardActions.MineStairsUp] = new Tuple<Keys, Keys>(Keys.None, Keys.None);
		mActionKeyMap[KeyboardActions.MineRampUp] = new Tuple<Keys, Keys>(Keys.None, Keys.None);
		mActionKeyMap[KeyboardActions.DigHole] = new Tuple<Keys, Keys>(Keys.None, Keys.None);
		mActionKeyMap[KeyboardActions.DigStairsDown] = new Tuple<Keys, Keys>(Keys.None, Keys.None);
		mActionKeyMap[KeyboardActions.DigRampDown] = new Tuple<Keys, Keys>(Keys.None, Keys.None);
		mActionKeyMap[KeyboardActions.RemoveFloor] = new Tuple<Keys, Keys>(Keys.None, Keys.None);
		mActionKeyMap[KeyboardActions.RemoveRamp] = new Tuple<Keys, Keys>(Keys.None, Keys.None);
		mActionKeyMap[KeyboardActions.ReplaceWall] = new Tuple<Keys, Keys>(Keys.None, Keys.None);
		mActionKeyMap[KeyboardActions.ReplaceFloor] = new Tuple<Keys, Keys>(Keys.None, Keys.None);
		mActionKeyMap[KeyboardActions.PlantTree] = new Tuple<Keys, Keys>(Keys.None, Keys.None);
		mActionKeyMap[KeyboardActions.FellTree] = new Tuple<Keys, Keys>(Keys.None, Keys.None);
		mActionKeyMap[KeyboardActions.CutClipping] = new Tuple<Keys, Keys>(Keys.None, Keys.None);
		mActionKeyMap[KeyboardActions.Forage] = new Tuple<Keys, Keys>(Keys.None, Keys.None);
		mActionKeyMap[KeyboardActions.BuildWorkshop] = new Tuple<Keys, Keys>(Keys.None, Keys.None);
		mActionKeyMap[KeyboardActions.BuildMechanism] = new Tuple<Keys, Keys>(Keys.None, Keys.None);
		mActionKeyMap[KeyboardActions.BuildFurniture] = new Tuple<Keys, Keys>(Keys.None, Keys.None);
		mActionKeyMap[KeyboardActions.BuildContainers] = new Tuple<Keys, Keys>(Keys.None, Keys.None);
		mActionKeyMap[KeyboardActions.BuildWall] = new Tuple<Keys, Keys>(Keys.None, Keys.None);
		mActionKeyMap[KeyboardActions.BuildFloor] = new Tuple<Keys, Keys>(Keys.None, Keys.None);
		mActionKeyMap[KeyboardActions.BuildStairsUp] = new Tuple<Keys, Keys>(Keys.None, Keys.None);
		mActionKeyMap[KeyboardActions.BuildStairsDown] = new Tuple<Keys, Keys>(Keys.None, Keys.None);
		mActionKeyMap[KeyboardActions.BuildRampUp] = new Tuple<Keys, Keys>(Keys.None, Keys.None);
		mActionKeyMap[KeyboardActions.BuildRampDown] = new Tuple<Keys, Keys>(Keys.None, Keys.None);
		mActionKeyMap[KeyboardActions.DesignateStockpile] = new Tuple<Keys, Keys>(Keys.None, Keys.None);
		mActionKeyMap[KeyboardActions.DesignateFarm] = new Tuple<Keys, Keys>(Keys.None, Keys.None);
		mActionKeyMap[KeyboardActions.DesignatePasture] = new Tuple<Keys, Keys>(Keys.None, Keys.None);
		mActionKeyMap[KeyboardActions.DesignatePersonalQuarters] = new Tuple<Keys, Keys>(Keys.None, Keys.None);
		mActionKeyMap[KeyboardActions.DesignateDorm] = new Tuple<Keys, Keys>(Keys.None, Keys.None);
		mActionKeyMap[KeyboardActions.DesignateDiningRoom] = new Tuple<Keys, Keys>(Keys.None, Keys.None);
		mActionKeyMap[KeyboardActions.DesignateHospital] = new Tuple<Keys, Keys>(Keys.None, Keys.None);
		mActionKeyMap[KeyboardActions.DesignateGuardArea] = new Tuple<Keys, Keys>(Keys.None, Keys.None);
		mActionKeyMap[KeyboardActions.DesignateRoute] = new Tuple<Keys, Keys>(Keys.None, Keys.None);
		mActionKeyMap[KeyboardActions.CleanFloor] = new Tuple<Keys, Keys>(Keys.None, Keys.None);
		mActionKeyMap[KeyboardActions.Deconstruct] = new Tuple<Keys, Keys>(Keys.None, Keys.None);
		mActionKeyMap[KeyboardActions.RemoveDesignation] = new Tuple<Keys, Keys>(Keys.None, Keys.None);
		mActionKeyMap[KeyboardActions.CancelJob] = new Tuple<Keys, Keys>(Keys.None, Keys.None);
	}

	public void AssignAction(KeyboardActions action, Keys key)
	{
		Tuple<Keys, Keys> tuple = new Tuple<Keys, Keys>(key, Keys.None);
		CheckAndClearKeys(tuple);
		mActionKeyMap[action] = tuple;
	}

	public void AssignAction(KeyboardActions action, Keys held, Keys pressed)
	{
		Tuple<Keys, Keys> tuple = new Tuple<Keys, Keys>(held, pressed);
		CheckAndClearKeys(tuple);
		mActionKeyMap[action] = tuple;
	}

	private void CheckAndClearKeys(Tuple<Keys, Keys> keyCombo)
	{
		KeyboardActions key = KeyboardActions.PanCameraUp;
		bool flag = false;
		foreach (KeyValuePair<KeyboardActions, Tuple<Keys, Keys>> item in mActionKeyMap)
		{
			if (keyCombo.Item1 == item.Value.Item1 && keyCombo.Item2 == item.Value.Item2)
			{
				key = item.Key;
				flag = true;
				break;
			}
		}
		if (flag)
		{
			mActionKeyMap[key] = new Tuple<Keys, Keys>(Keys.None, Keys.None);
		}
	}

	private string GetKeyString(Tuple<Keys, Keys> keyCombo)
	{
		string text = keyCombo.Item1.ToString();
		if (keyCombo.Item2 != 0)
		{
			text = text + " " + keyCombo.Item2;
		}
		return text;
	}

	public string GetFriendlyKeyString(KeyboardActions action)
	{
		if (mActionKeyMap.TryGetValue(action, out var value))
		{
			string text = FriendlyKeyString(value.Item1);
			if (value.Item2 != 0)
			{
				text = text + " + " + FriendlyKeyString(value.Item2);
			}
			return text;
		}
		return "";
	}

	public string GetFriendlyShortKeyString(KeyboardActions action)
	{
		if (mActionKeyMap.TryGetValue(action, out var value))
		{
			string text = FriendlyShortKeyString(value.Item1);
			if (value.Item2 != 0)
			{
				text = text + "+" + FriendlyShortKeyString(value.Item2);
			}
			return text;
		}
		return "";
	}

	private string FriendlyShortKeyString(Keys key)
	{
		return key switch
		{
			Keys.None => "", 
			Keys.LeftShift => "LS", 
			Keys.RightShift => "RS", 
			Keys.LeftControl => "LC", 
			Keys.RightControl => "RC", 
			Keys.LeftAlt => "LA", 
			Keys.RightAlt => "RA", 
			_ => FriendlyKeyString(key), 
		};
	}

	private string FriendlyKeyString(Keys key)
	{
		return key switch
		{
			Keys.D0 => "0", 
			Keys.D1 => "1", 
			Keys.D2 => "2", 
			Keys.D3 => "3", 
			Keys.D4 => "4", 
			Keys.D5 => "5", 
			Keys.D6 => "6", 
			Keys.D7 => "7", 
			Keys.D8 => "8", 
			Keys.D9 => "9", 
			Keys.OemPlus => "+", 
			Keys.OemMinus => "-", 
			Keys.OemOpenBrackets => "[", 
			Keys.OemCloseBrackets => "]", 
			Keys.OemQuestion => "?", 
			Keys.OemPeriod => ".", 
			Keys.OemComma => ",", 
			Keys.OemPipe => "\\", 
			Keys.Space => "SpaceBar", 
			Keys.OemSemicolon => ":", 
			Keys.OemQuotes => "'", 
			Keys.OemTilde => "~", 
			Keys.NumPad0 => "0", 
			Keys.NumPad1 => "1", 
			Keys.NumPad2 => "2", 
			Keys.NumPad3 => "3", 
			Keys.NumPad4 => "4", 
			Keys.NumPad5 => "5", 
			Keys.NumPad6 => "6", 
			Keys.NumPad7 => "7", 
			Keys.NumPad8 => "8", 
			Keys.NumPad9 => "9", 
			Keys.Decimal => ".", 
			Keys.Divide => "/", 
			Keys.Multiply => "*", 
			Keys.Subtract => "-", 
			Keys.Add => "+", 
			_ => key.ToString(), 
		};
	}
}
