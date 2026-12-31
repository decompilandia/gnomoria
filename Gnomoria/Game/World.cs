using System.IO;
using Game.Common;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class World
{
	private AIDirector mAIDirector;

	private Region mRegion;

	private NotificationManager mNotificationManager;

	private GameProperty<bool> mPaused;

	private GameProperty<float> mGameSpeed;

	private DifficultySetting mDifficultySettings;

	public AIDirector AIDirector => mAIDirector;

	public Region Region
	{
		get
		{
			return mRegion;
		}
		set
		{
			mRegion = value;
		}
	}

	public NotificationManager NotificationManager => mNotificationManager;

	public GameProperty<bool> Paused
	{
		get
		{
			return mPaused;
		}
		set
		{
			mPaused = value;
		}
	}

	public GameProperty<float> GameSpeed
	{
		get
		{
			return mGameSpeed;
		}
		set
		{
			mGameSpeed = value;
		}
	}

	public GameMode GameMode => mDifficultySettings.Difficulty;

	public DifficultySetting DifficultySettings => mDifficultySettings;

	public World()
	{
		mAIDirector = null;
		mRegion = null;
		mNotificationManager = null;
		mPaused = new GameProperty<bool>(value: false);
		mGameSpeed = new GameProperty<float>(1f);
		mDifficultySettings = null;
		mPaused.Changed += OnPauseChanged;
	}

	public void CreateWorld()
	{
		mAIDirector = new AIDirector();
	}

	public void CreateRegion(CreateWorldOptions worldOptions)
	{
		mRegion = new Region();
		mRegion.CreateRegion(new TileSet(GnomanEmpire.Instance.GameDefs.Tilesheet, new Vector2(32f, 16f)), worldOptions.SizeX, worldOptions.SizeY, worldOptions.SizeZ);
		mNotificationManager = new NotificationManager();
		mDifficultySettings = worldOptions.DifficultySettings;
	}

	public void PreviewRegion(CreateWorldOptions worldOptions, int xyScale = 1)
	{
		mRegion = new Region();
		mRegion.CreateRegion(new TileSet(GnomanEmpire.Instance.GameDefs.Tilesheet, new Vector2(32f, 16f)), worldOptions.SizeX / xyScale, worldOptions.SizeY / xyScale, 32);
		mNotificationManager = new NotificationManager();
		mDifficultySettings = worldOptions.DifficultySettings;
		mRegion.Map.PreviewMap(worldOptions, xyScale);
	}

	public void DeleteWorld()
	{
		Faction.ResetFactionID();
		NavGraphNode.ResetGUIDs();
		mAIDirector = null;
		mRegion = null;
		mNotificationManager = null;
	}

	public void LoadWorld(BinaryReader reader)
	{
		mAIDirector = new AIDirector(reader);
		mRegion = new Region();
		mRegion.LoadRegion(reader, new TileSet(GnomanEmpire.Instance.GameDefs.Tilesheet, new Vector2(32f, 16f)));
		mNotificationManager = new NotificationManager(reader);
		if (GnomanEmpire.Instance.LoadingSaveVersion < 21)
		{
			GameMode gameMode = ((GnomanEmpire.Instance.LoadingSaveVersion >= 2) ? ((GameMode)reader.ReadInt32()) : GameMode.Normal);
			mDifficultySettings = new DifficultySetting(gameMode);
		}
		else
		{
			mDifficultySettings = new DifficultySetting(reader);
		}
	}

	public void Serialize(BinaryWriter writer)
	{
		mAIDirector.Serialize(writer);
		mRegion.Serialize(writer);
		mNotificationManager.Serialize(writer);
		mDifficultySettings.Serialize(writer);
	}

	public void OnSerializationComplete()
	{
		mAIDirector.OnSerializationComplete();
		mRegion.OnSerializationComplete();
	}

	public void Update(float dt)
	{
		if (mAIDirector != null)
		{
			if (Perf.Enabled)
			{
				long t = Perf.Now();
				mAIDirector.Update(dt);
				Perf.sAI += Perf.Now() - t;
				Perf.cAI++;
			}
			else
			{
				mAIDirector.Update(dt);
			}
		}
		if (mRegion != null)
		{
			if (Perf.Enabled)
			{
				long t = Perf.Now();
				mRegion.Update(dt);
				Perf.sRegion += Perf.Now() - t;
				Perf.cRegion++;
			}
			else
			{
				mRegion.Update(dt);
			}
		}
		InputManager inputManager = GnomanEmpire.Instance.InputManager;
		if (!GnomanEmpire.Instance.GuiManager.MouseOver && inputManager.IsActionFired(KeyboardActions.Pause) && !GnomanEmpire.Instance.IsGameOver())
		{
			mPaused.Value = !mPaused.Value;
		}
	}

	public void Draw(SpriteBatch spriteBatch)
	{
		if (mRegion != null)
		{
			mRegion.Draw(spriteBatch);
		}
	}

	public void OnPauseChanged(object e, GamePropertyEventArgs<bool> args)
	{
	}

	public Texture2D GetTilesheet()
	{
		string text = "Sprites/default.png";
		text = ((!GnomanEmpire.Instance.GameDefs.IsVanillaFile(text, out var newPath, addExtension: false)) ? newPath : GamePaths.Content(text));
		FileStream stream = new FileStream(text, FileMode.Open, FileAccess.Read);
		return Texture2D.FromStream(GnomanEmpire.Instance.GraphicsDevice, stream);
	}
}
