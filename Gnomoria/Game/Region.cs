using System;
using System.IO;
using System.Text;
using Game.Common;
using Game.GUI;
using Game.GUI.Controls;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class Region
{
	public const float FullDayLength = 600f;

	public const uint DaysInSeason = 12u;

	private Map mMap;

	private Fortress mFortress;

	private TileSelectionManager mTileSelectionManager;

	private float mOutsideLight;

	private float mInsideLight;

	private double mAxis;

	private double mLatitude;

	private double mDayCalcConstant;

	private float mDayNightTransitionLength;

	private Vector3[] mBookmarkedLocations;

	private uint mDay;

	private float mDayLength;

	private GameProperty<float> mTime;

	private Random mRand;

	public bool Rain;

	private float mNextRainChange;

	private float mRainSpawnTimer;

	public Map Map
	{
		get
		{
			return mMap;
		}
		set
		{
			mMap = value;
		}
	}

	public Fortress Fortress
	{
		get
		{
			return mFortress;
		}
		set
		{
			mFortress = value;
		}
	}

	public TileSelectionManager TileSelectionManager
	{
		get
		{
			return mTileSelectionManager;
		}
		set
		{
			mTileSelectionManager = value;
		}
	}

	public float OutsideLight => mOutsideLight;

	public float InsideLight => mInsideLight;

	public uint Day => mDay;

	public float DayLength => mDayLength;

	public GameProperty<float> Time => mTime;

	public DayStartEventHandler OnDayStart
	{
		get
		{
			return this.mOnDayStart;
		}
		set
		{
			this.mOnDayStart = value;
		}
	}

	public NightStartEventHandler OnNightStart
	{
		get
		{
			return this.mOnNightStart;
		}
		set
		{
			this.mOnNightStart = value;
		}
	}

	public DayChangeEventHandler OnDayChange
	{
		get
		{
			return this.mOnDayChange;
		}
		set
		{
			this.mOnDayChange = value;
		}
	}

	public SeasonChangeEventHandler OnSeasonChange
	{
		get
		{
			return this.mOnSeasonChange;
		}
		set
		{
			this.mOnSeasonChange = value;
		}
	}

	private event DayStartEventHandler mOnDayStart;

	private event NightStartEventHandler mOnNightStart;

	private event DayChangeEventHandler mOnDayChange;

	private event SeasonChangeEventHandler mOnSeasonChange;

	public Region()
	{
		mMap = null;
		mFortress = null;
		mOutsideLight = 0.75f;
		mInsideLight = 0.5f;
		mAxis = MathHelper.ToRadians(23.439f);
		mLatitude = MathHelper.ToRadians(50f);
		mDayCalcConstant = Math.PI / 24.0;
		mDayNightTransitionLength = 30f;
		mDay = 0u;
		mDayLength = CalculateDayLength(mDay);
		mTime = new GameProperty<float>(Sunrise() - 0.1f);
		mRand = new Random(GnomanEmpire.Instance.Rand.Next());
		Rain = false;
		mNextRainChange = NextRainTime();
		mRainSpawnTimer = 0f;
		mBookmarkedLocations = new Vector3[8];
	}

	public void CreateRegion(TileSet tileSet, int width, int height, int depth)
	{
		mMap = new Map(tileSet);
		mMap.CreateMap(width, height, depth);
		mFortress = new Fortress();
		mTileSelectionManager = new TileSelectionManager();
	}

	public void DeleteRegion()
	{
		mMap.DeleteMap();
	}

	public void LoadRegion(BinaryReader reader, TileSet tileSet)
	{
		mMap = new Map(tileSet, reader);
		mFortress = new Fortress(reader);
		mTileSelectionManager = new TileSelectionManager();
		mOutsideLight = reader.ReadSingle();
		mInsideLight = 0.5f;
		mAxis = MathHelper.ToRadians(23.439f);
		mLatitude = MathHelper.ToRadians(50f);
		mDayCalcConstant = Math.PI / 24.0;
		mDayNightTransitionLength = 30f;
		mDay = reader.ReadUInt32();
		mDayLength = CalculateDayLength(mDay);
		mTime = new GameProperty<float>(reader.ReadSingle());
		mRand = new Random(GnomanEmpire.Instance.Rand.Next());
		Rain = reader.ReadBoolean();
		mNextRainChange = reader.ReadSingle();
		mRainSpawnTimer = reader.ReadSingle();
		mBookmarkedLocations = new Vector3[8];
		for (int i = 0; i < mBookmarkedLocations.Length; i++)
		{
			ref Vector3 reference = ref mBookmarkedLocations[i];
			reference = new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
		}
	}

	public void OnSerializationComplete()
	{
		mFortress.OnSerializationComplete();
	}

	public void Serialize(BinaryWriter writer)
	{
		mMap.Serialize(writer);
		mFortress.Serialize(writer);
		writer.Write(mOutsideLight);
		writer.Write(mDay);
		writer.Write(mTime);
		writer.Write(Rain);
		writer.Write(mNextRainChange);
		writer.Write(mRainSpawnTimer);
		Vector3[] array = mBookmarkedLocations;
		for (int i = 0; i < array.Length; i++)
		{
			Vector3 vector = array[i];
			writer.Write(vector.X);
			writer.Write(vector.Y);
			writer.Write(vector.Z);
		}
		if (Rain && mNextRainChange > 1200f)
		{
			mNextRainChange = 0f;
		}
	}

	public void Update(float dt)
	{
		InputManager inputManager = GnomanEmpire.Instance.InputManager;
		if (!GnomanEmpire.Instance.GuiManager.MouseOver)
		{
			if (GnomanEmpire.Instance.IsActive)
			{
				mTileSelectionManager.HandleInput(dt);
			}
			mMap.Update(dt);
		}
		UpdateKeyboardActions();
		UpdateBookmarks();
		if ((bool)GnomanEmpire.Instance.World.Paused)
		{
			return;
		}
		mTime.Value += dt;
		if ((float)mTime > 600f)
		{
			mTime.Value -= 600f;
			DayChange();
			if (mDay % 12 == 0)
			{
				SeasonChange();
			}
		}
		float num = Sunrise();
		float num2 = Sunset();
		if ((float)mTime > num - mDayNightTransitionLength && (float)mTime < num)
		{
			mOutsideLight = MathHelper.Lerp(mInsideLight, 1f, ((float)mTime - (num - mDayNightTransitionLength)) / mDayNightTransitionLength);
		}
		else if ((float)mTime >= num && (float)mTime < num2 - mDayNightTransitionLength)
		{
			if ((float)mTime - dt < num)
			{
				DayStart();
			}
			mOutsideLight = 1f;
		}
		else if ((float)mTime > num2 - mDayNightTransitionLength && (float)mTime < num2)
		{
			mOutsideLight = MathHelper.Lerp(1f, mInsideLight, ((float)mTime - (num2 - mDayNightTransitionLength)) / mDayNightTransitionLength);
		}
		else
		{
			if ((float)mTime - dt < num2 && (float)mTime > num)
			{
				NightStart();
			}
			mOutsideLight = mInsideLight;
		}
		mNextRainChange -= dt;
		if (mNextRainChange < 0f)
		{
			if (Rain)
			{
				mNextRainChange = NextRainTime();
			}
			else
			{
				mNextRainChange = RainLength();
			}
			Rain = !Rain;
			if (Rain)
			{
				GnomanEmpire.Instance.World.NotificationManager.AddNotification("It's started raining.", log: false);
			}
			else
			{
				GnomanEmpire.Instance.World.NotificationManager.AddNotification("The rain has stopped.", log: false);
			}
		}
		if (Rain)
		{
			mRainSpawnTimer -= Math.Min(dt, 1f / 15f);
			GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
			float spawnStep = 128f / (float)mMap.mMapWidth * 0.05f;
			int rainGuard = 0;
			while (mRainSpawnTimer < 0f)
			{
				if (spawnStep <= 0f || ++rainGuard > 4096)
				{
					FreezeWatchdog.BoundHit("Region.Rain", rainGuard, "spin=" + spawnStep + " timer=" + mRainSpawnTimer);
					mRainSpawnTimer = 0f;
					break;
				}
				mRainSpawnTimer += spawnStep;
				Liquid gameEnt = new Liquid(new Vector3(mRand.Next(mMap.mMapWidth), mRand.Next(mMap.mMapHeight), 0f), gameDefs.TerrainSettings.RainMaterialID, 0.05f, Vector3.Zero, infinite: false);
				GnomanEmpire.Instance.EntityManager.SpawnEntityImmediate(gameEnt);
			}
		}
	}

	private void UpdateBookmarks()
	{
		InGameHUD hUD = GnomanEmpire.Instance.GuiManager.HUD;
		if (hUD != null && (hUD.ActiveWindow != null || !hUD.IsHUDActive))
		{
			return;
		}
		InputManager inputManager = GnomanEmpire.Instance.InputManager;
		for (int i = 0; i < mBookmarkedLocations.Length; i++)
		{
			if (inputManager.IsActionFired((KeyboardActions)(25 + i)))
			{
				ref Vector3 reference = ref mBookmarkedLocations[i];
				reference = GnomanEmpire.Instance.Camera.MapPosition();
			}
			else if (inputManager.IsActionFired((KeyboardActions)(17 + i)))
			{
				GnomanEmpire.Instance.Camera.MoveTo(mBookmarkedLocations[i]);
			}
		}
	}

	public void InitializeBookmarks()
	{
		for (int i = 0; i < mBookmarkedLocations.Length; i++)
		{
			ref Vector3 reference = ref mBookmarkedLocations[i];
			reference = GnomanEmpire.Instance.Camera.MapPosition();
		}
	}

	private void UpdateKeyboardActions()
	{
		InGameHUD hUD = GnomanEmpire.Instance.GuiManager.HUD;
		if (hUD != null && (hUD.ActiveWindow != null || !hUD.IsHUDActive))
		{
			return;
		}
		InputManager inputManager = GnomanEmpire.Instance.InputManager;
		for (KeyboardActions keyboardActions = KeyboardActions.MineWall; keyboardActions <= KeyboardActions.CancelJob; keyboardActions++)
		{
			if (inputManager.IsActionFired(keyboardActions))
			{
				KeyboardActionFired(keyboardActions);
				break;
			}
		}
	}

	private void KeyboardActionFired(KeyboardActions action)
	{
		switch (action)
		{
		case KeyboardActions.MineWall:
			HUD.OnMine(this, new Game.GUI.Controls.EventArgs());
			break;
		case KeyboardActions.MineStairsUp:
			HUD.OnMineStairsUp(this, new Game.GUI.Controls.EventArgs());
			break;
		case KeyboardActions.MineRampUp:
			HUD.OnMineRampUp(this, new Game.GUI.Controls.EventArgs());
			break;
		case KeyboardActions.DigHole:
			HUD.OnDigFloor(this, new Game.GUI.Controls.EventArgs());
			break;
		case KeyboardActions.DigStairsDown:
			HUD.OnDigStairsDown(this, new Game.GUI.Controls.EventArgs());
			break;
		case KeyboardActions.DigRampDown:
			HUD.OnDigRampDown(this, new Game.GUI.Controls.EventArgs());
			break;
		case KeyboardActions.RemoveFloor:
			HUD.OnRemoveFloor(this, new Game.GUI.Controls.EventArgs());
			break;
		case KeyboardActions.RemoveRamp:
			HUD.OnFlatten(this, new Game.GUI.Controls.EventArgs());
			break;
		case KeyboardActions.ReplaceWall:
			HUD.OnReplaceWall(this, new Game.GUI.Controls.EventArgs());
			break;
		case KeyboardActions.ReplaceFloor:
			HUD.OnReplaceFloor(this, new Game.GUI.Controls.EventArgs());
			break;
		case KeyboardActions.PlantTree:
			HUD.OnPlantTree(this, new Game.GUI.Controls.EventArgs());
			break;
		case KeyboardActions.FellTree:
			HUD.OnFellTree(this, new Game.GUI.Controls.EventArgs());
			break;
		case KeyboardActions.CutClipping:
			HUD.OnTakeClipping(this, new Game.GUI.Controls.EventArgs());
			break;
		case KeyboardActions.Forage:
			HUD.OnForage(this, new Game.GUI.Controls.EventArgs());
			break;
		case KeyboardActions.BuildWorkshop:
			HUD.OnBuild_Workshops(this, new Game.GUI.Controls.EventArgs());
			break;
		case KeyboardActions.BuildMechanism:
			HUD.OnBuild_Mechanisms(this, new Game.GUI.Controls.EventArgs());
			break;
		case KeyboardActions.BuildFurniture:
			HUD.OnBuild_Furniture(this, new Game.GUI.Controls.EventArgs());
			break;
		case KeyboardActions.BuildContainers:
			HUD.OnBuild_Containers(this, new Game.GUI.Controls.EventArgs());
			break;
		case KeyboardActions.BuildWall:
			HUD.OnBuild_Wall(this, new Game.GUI.Controls.EventArgs());
			break;
		case KeyboardActions.BuildFloor:
			HUD.OnBuild_Floor(this, new Game.GUI.Controls.EventArgs());
			break;
		case KeyboardActions.BuildStairsUp:
			HUD.OnBuild_StairsUp(this, new Game.GUI.Controls.EventArgs());
			break;
		case KeyboardActions.BuildStairsDown:
			HUD.OnBuild_StairsDown(this, new Game.GUI.Controls.EventArgs());
			break;
		case KeyboardActions.BuildRampUp:
			HUD.OnBuild_RampUp(this, new Game.GUI.Controls.EventArgs());
			break;
		case KeyboardActions.BuildRampDown:
			HUD.OnBuild_RampDown(this, new Game.GUI.Controls.EventArgs());
			break;
		case KeyboardActions.DesignateStockpile:
			HUD.OnStockpile(this, new Game.GUI.Controls.EventArgs());
			break;
		case KeyboardActions.DesignateFarm:
			HUD.OnFarm(this, new Game.GUI.Controls.EventArgs());
			break;
		case KeyboardActions.DesignatePasture:
			HUD.OnPasture(this, new Game.GUI.Controls.EventArgs());
			break;
		case KeyboardActions.DesignatePersonalQuarters:
			HUD.OnBedroom(this, new Game.GUI.Controls.EventArgs());
			break;
		case KeyboardActions.DesignateDorm:
			HUD.OnDormitory(this, new Game.GUI.Controls.EventArgs());
			break;
		case KeyboardActions.DesignateDiningRoom:
			HUD.OnDiningRoom(this, new Game.GUI.Controls.EventArgs());
			break;
		case KeyboardActions.DesignateHospital:
			HUD.OnHospital(this, new Game.GUI.Controls.EventArgs());
			break;
		case KeyboardActions.DesignateGuardArea:
			HUD.OnSquadStation(this, new Game.GUI.Controls.EventArgs());
			break;
		case KeyboardActions.DesignateRoute:
			HUD.OnPatrolRoute(this, new Game.GUI.Controls.EventArgs());
			break;
		case KeyboardActions.CleanFloor:
			HUD.OnClearTile(this, new Game.GUI.Controls.EventArgs());
			break;
		case KeyboardActions.Deconstruct:
			HUD.OnDeconstruct(this, new Game.GUI.Controls.EventArgs());
			break;
		case KeyboardActions.RemoveDesignation:
			HUD.OnRemoveDesignation(this, new Game.GUI.Controls.EventArgs());
			break;
		case KeyboardActions.CancelJob:
			HUD.OnCancelJob(this, new Game.GUI.Controls.EventArgs());
			break;
		}
	}

	public void Draw(SpriteBatch spriteBatch)
	{
		if (mMap != null)
		{
			mMap.DrawIsometric(spriteBatch);
			Character.DrawStatusIcons(spriteBatch);
			mTileSelectionManager.Draw(spriteBatch);
		}
	}

	public static Season Season(uint day)
	{
		return (Season)(day / 12 % 4);
	}

	public Season Season()
	{
		return Season(mDay);
	}

	public static uint Year(uint day)
	{
		return day / 48 + 1;
	}

	public uint Year()
	{
		return Year(mDay);
	}

	public static string YearString(uint day)
	{
		return $"Year {Year(day)}";
	}

	public string YearString()
	{
		return YearString(mDay);
	}

	public static uint DayOfSeason(uint day)
	{
		return day % 12 + 1;
	}

	public uint DayOfSeason()
	{
		return DayOfSeason(mDay);
	}

	public static string DayOfSeasonString(uint day)
	{
		uint num = DayOfSeason(day);
		StringBuilder stringBuilder = new StringBuilder(num.ToString());
		switch (num)
		{
		case 1u:
			stringBuilder.Append("st");
			break;
		case 2u:
			stringBuilder.Append("nd");
			break;
		case 3u:
			stringBuilder.Append("rd");
			break;
		default:
			stringBuilder.Append("th");
			break;
		}
		stringBuilder.AppendFormat(" day of {0}", Season(day).ToString());
		return stringBuilder.ToString();
	}

	public string DayOfSeasonString()
	{
		return DayOfSeasonString(mDay);
	}

	public static string DayString(uint day)
	{
		return $"{DayOfSeasonString(day)}, {YearString(day)}";
	}

	public string DayString()
	{
		return DayString(mDay);
	}

	public bool IsDayTime()
	{
		return mTime.Value > Sunrise() && mTime.Value < Sunset();
	}

	public float Sunset()
	{
		return Sunrise() + mDayLength;
	}

	public float Sunrise()
	{
		return (600f - mDayLength) * 0.5f;
	}

	public string SunsetTime()
	{
		return TimeString(Sunset());
	}

	public string SunriseTime()
	{
		return ((float)mTime > Sunset()) ? TimeString((600f - CalculateDayLength(mDay + 1)) * 0.5f) : TimeString(Sunrise());
	}

	public string TimeString()
	{
		return TimeString(mTime);
	}

	public string TimeString(float time)
	{
		float num = time / 600f;
		float num2 = num * 24f;
		float num3 = (num2 - (float)(int)num2) * 60f;
		return $"{(int)num2:00}:{(int)num3:00}";
	}

	public float TotalTime()
	{
		return (float)Day + Time.Value / 600f;
	}

	private void DayStart()
	{
		GnomanEmpire.Instance.AudioManager.ChangeSong();
		GnomanEmpire.Instance.World.NotificationManager.AddNotification("The sun has risen.", log: false);
		if (this.mOnDayStart != null)
		{
			this.mOnDayStart(this, System.EventArgs.Empty);
		}
		if (GnomanEmpire.Instance.Settings.AutoSave && mDay % GnomanEmpire.Instance.Settings.AutoSaveOnDay == 0)
		{
			GnomanEmpire.Instance.World.NotificationManager.AddNotification("Saving...", log: false);
			GnomanEmpire.Instance.GuiManager.HUD.SaveWhenReady();
		}
	}

	private void NightStart()
	{
		GnomanEmpire.Instance.AudioManager.ChangeSong();
		GnomanEmpire.Instance.World.NotificationManager.AddNotification("The sun has set.", log: false);
		if (this.mOnNightStart != null)
		{
			this.mOnNightStart(this, System.EventArgs.Empty);
		}
	}

	private void DayChange()
	{
		mDayLength = CalculateDayLength(++mDay);
		if (this.mOnDayChange != null)
		{
			this.mOnDayChange(this, System.EventArgs.Empty);
		}
	}

	private void SeasonChange()
	{
		GnomanEmpire.Instance.World.NotificationManager.AddNotification($"It is now {Season().ToString().ToLower()}.", log: false);
		if (this.mOnSeasonChange != null)
		{
			this.mOnSeasonChange(this, System.EventArgs.Empty);
		}
	}

	private float CalculateDayLength(uint rawDay)
	{
		uint num = rawDay + 6;
		double num2 = 1.0 - Math.Tan(mLatitude) * Math.Tan(mAxis * Math.Cos(mDayCalcConstant * (double)num));
		double num3 = Math.Acos(1.0 - num2) / Math.PI;
		return (float)(num3 * 600.0);
	}

	private float RainLength()
	{
		return Season() switch
		{
			Game.Season.Spring => (float)(mRand.NextDouble() * 600.0 * 0.5 + 300.0), 
			Game.Season.Summer => (float)(mRand.NextDouble() * 600.0 * 1.0 + 600.0), 
			Game.Season.Fall => (float)(mRand.NextDouble() * 600.0 * 0.5 + 300.0), 
			Game.Season.Winter => (float)(mRand.NextDouble() * 600.0 * 1.0 + 600.0), 
			_ => 0f, 
		};
	}

	private float NextRainTime()
	{
		return Season() switch
		{
			Game.Season.Spring => (float)(mRand.NextDouble() * 600.0 * 12.0 * 0.5 + 4.0), 
			Game.Season.Summer => (float)(mRand.NextDouble() * 600.0 * 12.0 + 12.0), 
			Game.Season.Fall => (float)(mRand.NextDouble() * 600.0 * 12.0 / 3.0 + 16.0), 
			Game.Season.Winter => (float)(mRand.NextDouble() * 600.0 * 12.0 * 0.5 + 4.0), 
			_ => 0f, 
		};
	}
}
