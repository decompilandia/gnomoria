using System;
using System.Collections.Generic;
using System.IO;
using GameLibrary;

namespace Game;

public class DifficultySetting
{
	private GameMode mDifficulty;

	private int mMetalDepth;

	private int mMetalAmount;

	private float mEnemyStrength;

	private float mAttackRate;

	private float mAttackSize;

	private bool mIncreaseOverTime;

	private HashSet<string> mDisallowedRaces;

	private bool mDisallowGoblinTunnelers;

	private uint mDayChanged;

	public GameMode Difficulty
	{
		get
		{
			return mDifficulty;
		}
		set
		{
			SetDifficulty(value);
		}
	}

	public int MetalDepth
	{
		get
		{
			return mMetalDepth;
		}
		set
		{
			if (mMetalDepth != value)
			{
				SetCustom();
			}
			mMetalDepth = value;
		}
	}

	public int MetalAmount
	{
		get
		{
			return mMetalAmount;
		}
		set
		{
			if (mMetalAmount != value)
			{
				SetCustom();
			}
			mMetalAmount = value;
		}
	}

	public float RawEnemyStrength => mEnemyStrength;

	public float EnemyStrength
	{
		get
		{
			return mEnemyStrength * StrengthOverTime();
		}
		set
		{
			if (mEnemyStrength != value)
			{
				SetCustom();
			}
			mEnemyStrength = value;
		}
	}

	public float AttackRate
	{
		get
		{
			return mAttackRate;
		}
		set
		{
			if (mAttackRate != value)
			{
				SetCustom();
			}
			mAttackRate = value;
		}
	}

	public float AttackSize
	{
		get
		{
			return mAttackSize;
		}
		set
		{
			if (mAttackSize != value)
			{
				SetCustom();
			}
			mAttackSize = value;
		}
	}

	public bool IncreaseOverTime
	{
		get
		{
			return mIncreaseOverTime;
		}
		set
		{
			if (mIncreaseOverTime != value)
			{
				SetCustom();
			}
			mIncreaseOverTime = value;
		}
	}

	public bool DisallowGoblinTunneler
	{
		get
		{
			return mDisallowGoblinTunnelers;
		}
		set
		{
			if (mDisallowGoblinTunnelers != value)
			{
				SetCustom();
			}
			mDisallowGoblinTunnelers = value;
		}
	}

	public uint DayChanged => mDayChanged;

	public DifficultySetting(GameMode gameMode = GameMode.Normal)
	{
		mDisallowedRaces = new HashSet<string>();
		mDayChanged = uint.MaxValue;
		SetDifficulty(gameMode);
	}

	public DifficultySetting(BinaryReader reader)
	{
		mDifficulty = (GameMode)reader.ReadInt32();
		mMetalDepth = reader.ReadInt32();
		mMetalAmount = reader.ReadInt32();
		mEnemyStrength = reader.ReadSingle();
		mAttackRate = reader.ReadSingle();
		mAttackSize = reader.ReadSingle();
		mIncreaseOverTime = reader.ReadBoolean();
		mDisallowedRaces = new HashSet<string>();
		int num = reader.ReadInt32();
		if (GnomanEmpire.Instance.LoadingSaveVersion < 82)
		{
			for (int i = 0; i < num; i++)
			{
				mDisallowedRaces.Add(((RaceID)reader.ReadInt32()).ToString());
			}
		}
		else
		{
			for (int i = 0; i < num; i++)
			{
				mDisallowedRaces.Add(reader.ReadString());
			}
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 84)
		{
			mDisallowGoblinTunnelers = mDifficulty == GameMode.Peaceful || mDifficulty == GameMode.Custom;
		}
		else
		{
			mDisallowGoblinTunnelers = reader.ReadBoolean();
		}
		mDayChanged = reader.ReadUInt32();
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write((int)mDifficulty);
		writer.Write(mMetalDepth);
		writer.Write(mMetalAmount);
		writer.Write(mEnemyStrength);
		writer.Write(mAttackRate);
		writer.Write(mAttackSize);
		writer.Write(mIncreaseOverTime);
		writer.Write(mDisallowedRaces.Count);
		foreach (string mDisallowedRace in mDisallowedRaces)
		{
			writer.Write(mDisallowedRace);
		}
		writer.Write(mDisallowGoblinTunnelers);
		writer.Write(mDayChanged);
	}

	public void ChangeDifficulty(DifficultySetting difficultySetting)
	{
		mDayChanged = GnomanEmpire.Instance.Region.Day;
		mDifficulty = difficultySetting.mDifficulty;
		mEnemyStrength = difficultySetting.mEnemyStrength;
		mAttackRate = difficultySetting.mAttackRate;
		mAttackSize = difficultySetting.mAttackSize;
		mIncreaseOverTime = difficultySetting.mIncreaseOverTime;
		mDisallowedRaces = difficultySetting.mDisallowedRaces;
	}

	public void SetDifficulty(GameMode gameMode)
	{
		switch (gameMode)
		{
		case GameMode.Peaceful:
			SetPeaceful();
			break;
		case GameMode.Easy:
			SetEasy();
			break;
		case GameMode.Normal:
			SetNormal();
			break;
		case GameMode.Hard:
			SetHard();
			break;
		case GameMode.SuddenDeath:
			SetSuddenDeath();
			break;
		case GameMode.Custom:
			SetCustom();
			break;
		}
	}

	public string DifficultyString()
	{
		return mDifficulty switch
		{
			GameMode.Peaceful => "Peaceful", 
			GameMode.Easy => "Easy", 
			GameMode.Normal => "Normal", 
			GameMode.Hard => "Hard", 
			GameMode.SuddenDeath => "Sudden Death", 
			GameMode.Custom => "Custom", 
			_ => "Normal", 
		};
	}

	private void SetNormal()
	{
		mDifficulty = GameMode.Normal;
		mMetalDepth = 1;
		mMetalAmount = 1;
		mEnemyStrength = 1f;
		mAttackRate = 1f;
		mAttackSize = 1f;
		mIncreaseOverTime = false;
		mDisallowGoblinTunnelers = false;
		mDisallowedRaces.Clear();
	}

	private void SetPeaceful()
	{
		mDifficulty = GameMode.Peaceful;
		mMetalDepth = 1;
		mMetalAmount = 1;
		mEnemyStrength = 1f;
		mAttackRate = 1f;
		mAttackSize = 1f;
		mIncreaseOverTime = false;
		mDisallowGoblinTunnelers = true;
		mDisallowedRaces.Clear();
		NewGameSettings newGameSettings = GnomanEmpire.Instance.GameDefs.NewGameSettings;
		foreach (NewGameSettings.EnemyRaceGroup enemyRaceOption in newGameSettings.EnemyRaceOptions)
		{
			foreach (string raceID in enemyRaceOption.RaceIDs)
			{
				mDisallowedRaces.Add(raceID);
			}
		}
	}

	private void SetEasy()
	{
		mDifficulty = GameMode.Easy;
		mMetalDepth = 1;
		mMetalAmount = 1;
		mEnemyStrength = 0.75f;
		mAttackRate = 1f;
		mAttackSize = 0.75f;
		mIncreaseOverTime = false;
		mDisallowGoblinTunnelers = false;
		mDisallowedRaces.Clear();
	}

	private void SetHard()
	{
		mDifficulty = GameMode.Hard;
		mMetalDepth = 1;
		mMetalAmount = 1;
		mEnemyStrength = 1.25f;
		mAttackRate = 1.5f;
		mAttackSize = 1.25f;
		mIncreaseOverTime = false;
		mDisallowGoblinTunnelers = false;
		mDisallowedRaces.Clear();
	}

	private void SetSuddenDeath()
	{
		mDifficulty = GameMode.SuddenDeath;
		mMetalDepth = 1;
		mMetalAmount = 1;
		mEnemyStrength = 1f;
		mAttackRate = 2f;
		mAttackSize = 1f;
		mIncreaseOverTime = true;
		mDisallowGoblinTunnelers = false;
		mDisallowedRaces.Clear();
	}

	private void SetCustom()
	{
		mDifficulty = GameMode.Custom;
	}

	public void AllowRace(string raceID, bool allow)
	{
		if (allow && mDisallowedRaces.Contains(raceID))
		{
			SetCustom();
			mDisallowedRaces.Remove(raceID);
		}
		else if (!allow && !mDisallowedRaces.Contains(raceID))
		{
			SetCustom();
			mDisallowedRaces.Add(raceID);
		}
	}

	public bool IsRaceAllowed(string raceID)
	{
		return !mDisallowedRaces.Contains(raceID);
	}

	public float StrengthOverTime()
	{
		if (!mIncreaseOverTime || GnomanEmpire.Instance.Region == null)
		{
			return 1f;
		}
		return (float)Math.Max((int)(GnomanEmpire.Instance.Region.Day - 12), 0) / 240f + 1f;
	}

	public float MetalDepthScale()
	{
		return mMetalDepth switch
		{
			0 => 1.25f, 
			1 => 1f, 
			2 => 0.75f, 
			_ => 1f, 
		};
	}

	public float MetalAmountScale()
	{
		return mMetalAmount switch
		{
			0 => 0.5f, 
			1 => 1f, 
			2 => 2f, 
			_ => 1f, 
		};
	}
}
