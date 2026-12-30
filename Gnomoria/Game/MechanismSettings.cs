using System.Collections.Generic;
using System.IO;
using System.Text;
using GameLibrary;

namespace Game;

public class MechanismSettings
{
	private HashSet<string> mAxleIDs;

	private HashSet<string> mSwitchIDs;

	private HashSet<string> mTrapIDs;

	private HashSet<string> mMechanicalWallIDs;

	private HashSet<string> mHatchIDs;

	private HashSet<string> mPumpIDs;

	private HashSet<string> mHandcrankIDs;

	private HashSet<string> mSteamEngineIDs;

	private HashSet<string> mWindmillIDs;

	private Dictionary<string, string> mConstructionIDToMechanismID;

	private Dictionary<string, string> mMechanismIDToTrapID;

	public void ReadDefsVanilla(string path)
	{
		ReadDefs(GnomanEmpire.Instance.Content.Load<GameLibrary.MechanismSettings>(path));
	}

	public void ReadDefsMod(string path)
	{
		ReadDefs(GameLibrary.MechanismSettings.ParseXML(path));
	}

	public void AddDefsMod(string path, StringBuilder log)
	{
		if (File.Exists(path))
		{
			log.AppendLine($"Reading {path}");
			AddDefs(GameLibrary.MechanismSettings.ParseXML(path));
		}
	}

	private void ReadDefs(GameLibrary.MechanismSettings mechanismSettings)
	{
		mAxleIDs = new HashSet<string>(mechanismSettings.Axles);
		mSwitchIDs = new HashSet<string>(mechanismSettings.Switches);
		mTrapIDs = new HashSet<string>(mechanismSettings.Traps);
		mMechanicalWallIDs = new HashSet<string>(mechanismSettings.MechanicalWalls);
		mHatchIDs = new HashSet<string>(mechanismSettings.Hatches);
		mPumpIDs = new HashSet<string>(mechanismSettings.Pumps);
		mHandcrankIDs = new HashSet<string>(mechanismSettings.Handcranks);
		mSteamEngineIDs = new HashSet<string>(mechanismSettings.SteamEngines);
		mWindmillIDs = new HashSet<string>(mechanismSettings.Windmills);
		mConstructionIDToMechanismID = new Dictionary<string, string>(mechanismSettings.ConstructionIDToMechanismID);
		mMechanismIDToTrapID = new Dictionary<string, string>(mechanismSettings.MechanismIDToTrapID);
	}

	private void AddDefs(GameLibrary.MechanismSettings settings)
	{
		foreach (string axle in settings.Axles)
		{
			mAxleIDs.Add(axle);
		}
		foreach (string @switch in settings.Switches)
		{
			mSwitchIDs.Add(@switch);
		}
		foreach (string trap in settings.Traps)
		{
			mTrapIDs.Add(trap);
		}
		foreach (string mechanicalWall in settings.MechanicalWalls)
		{
			mMechanicalWallIDs.Add(mechanicalWall);
		}
		foreach (string hatch in settings.Hatches)
		{
			mHatchIDs.Add(hatch);
		}
		foreach (string pump in settings.Pumps)
		{
			mPumpIDs.Add(pump);
		}
		foreach (string handcrank in settings.Handcranks)
		{
			mHandcrankIDs.Add(handcrank);
		}
		foreach (string steamEngine in settings.SteamEngines)
		{
			mSteamEngineIDs.Add(steamEngine);
		}
		foreach (string windmill in settings.Windmills)
		{
			mWindmillIDs.Add(windmill);
		}
		foreach (KeyValuePair<string, string> item in settings.ConstructionIDToMechanismID)
		{
			if (!mConstructionIDToMechanismID.ContainsKey(item.Key))
			{
				mConstructionIDToMechanismID.Add(item.Key, item.Value);
			}
		}
		foreach (KeyValuePair<string, string> item2 in settings.MechanismIDToTrapID)
		{
			if (!mMechanismIDToTrapID.ContainsKey(item2.Key))
			{
				mMechanismIDToTrapID.Add(item2.Key, item2.Value);
			}
		}
	}

	public bool IsAxle(string mechanismID)
	{
		return mAxleIDs.Contains(mechanismID);
	}

	public bool IsSwitch(string mechanismID)
	{
		return mSwitchIDs.Contains(mechanismID);
	}

	public bool IsTrap(string mechanismID)
	{
		return mTrapIDs.Contains(mechanismID);
	}

	public bool IsMechanicalWall(string mechanismID)
	{
		return mMechanicalWallIDs.Contains(mechanismID);
	}

	public bool IsHatch(string mechanismID)
	{
		return mHatchIDs.Contains(mechanismID);
	}

	public bool IsPump(string mechanismID)
	{
		return mPumpIDs.Contains(mechanismID);
	}

	public bool IsHandcrank(string mechanismID)
	{
		return mHandcrankIDs.Contains(mechanismID);
	}

	public bool IsSteamEngine(string mechanismID)
	{
		return mSteamEngineIDs.Contains(mechanismID);
	}

	public bool IsWindmill(string mechanismID)
	{
		return mWindmillIDs.Contains(mechanismID);
	}

	public string ConstructionIDToMechanismID(string constructionID)
	{
		if (mConstructionIDToMechanismID.TryGetValue(constructionID, out var value))
		{
			return value;
		}
		return "MECHANISMID_NONE";
	}

	public string MechanismIDToTrapID(string mechanismID)
	{
		if (mMechanismIDToTrapID.TryGetValue(mechanismID, out var value))
		{
			return value;
		}
		return "TRAPID_NONE";
	}
}
