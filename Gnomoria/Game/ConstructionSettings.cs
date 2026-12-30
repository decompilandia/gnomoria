using System.Collections.Generic;
using System.IO;
using System.Text;
using GameLibrary;

namespace Game;

public class ConstructionSettings
{
	private HashSet<string> mDoorIDs;

	private HashSet<string> mConstructedContainersIDs;

	private HashSet<string> mTorchIDs;

	private HashSet<string> mFenceIDs;

	private HashSet<string> mWellIDs;

	private HashSet<string> mTroughIDs;

	private HashSet<string> mAlarmBellIDs;

	private HashSet<string> mSkullPikeIDs;

	private string mDefaultFloor;

	private Dictionary<string, string> mMatchingFloor;

	private HashSet<string> mConvertToNaturalTerrainIDs;

	private SpriteDesc[] mGoblinTunnelSprite;

	public string DefaultFloor => mDefaultFloor;

	public SpriteDesc[] GoblinTunnelSprite => mGoblinTunnelSprite;

	public void ReadDefsVanilla(string path)
	{
		ReadDefs(GnomanEmpire.Instance.Content.Load<GameLibrary.ConstructionSettings>(path));
	}

	public void ReadDefsMod(string path)
	{
		ReadDefs(GameLibrary.ConstructionSettings.ParseXML(path));
	}

	public void AddDefsMod(string path, StringBuilder log)
	{
		if (File.Exists(path))
		{
			log.AppendLine($"Reading {path}");
			AddDefs(GameLibrary.ConstructionSettings.ParseXML(path));
		}
	}

	private void ReadDefs(GameLibrary.ConstructionSettings constructionSettings)
	{
		mDoorIDs = new HashSet<string>(constructionSettings.Doors);
		mConstructedContainersIDs = new HashSet<string>(constructionSettings.ConstructedContainers);
		mTorchIDs = new HashSet<string>(constructionSettings.Torches);
		mFenceIDs = new HashSet<string>(constructionSettings.Fences);
		mWellIDs = new HashSet<string>(constructionSettings.Wells);
		mTroughIDs = new HashSet<string>(constructionSettings.Troughs);
		mAlarmBellIDs = new HashSet<string>(constructionSettings.AlarmBells);
		mSkullPikeIDs = new HashSet<string>(constructionSettings.SkullPikes);
		mDefaultFloor = constructionSettings.DefaultFloorConstructionID;
		mMatchingFloor = new Dictionary<string, string>(constructionSettings.ConstructionToMatchingFloorID);
		mConvertToNaturalTerrainIDs = new HashSet<string>(constructionSettings.ConvertToNaturalTerrainIDs);
		mGoblinTunnelSprite = constructionSettings.GoblinTunnelSprite;
	}

	private void AddDefs(GameLibrary.ConstructionSettings settings)
	{
		foreach (string door in settings.Doors)
		{
			mDoorIDs.Add(door);
		}
		foreach (string constructedContainer in settings.ConstructedContainers)
		{
			mConstructedContainersIDs.Add(constructedContainer);
		}
		foreach (string torch in settings.Torches)
		{
			mTorchIDs.Add(torch);
		}
		foreach (string fence in settings.Fences)
		{
			mFenceIDs.Add(fence);
		}
		foreach (string well in settings.Wells)
		{
			mWellIDs.Add(well);
		}
		foreach (string trough in settings.Troughs)
		{
			mTroughIDs.Add(trough);
		}
		foreach (string alarmBell in settings.AlarmBells)
		{
			mAlarmBellIDs.Add(alarmBell);
		}
		foreach (string skullPike in settings.SkullPikes)
		{
			mSkullPikeIDs.Add(skullPike);
		}
		foreach (KeyValuePair<string, string> item in settings.ConstructionToMatchingFloorID)
		{
			if (!mMatchingFloor.ContainsKey(item.Key))
			{
				mMatchingFloor.Add(item.Key, item.Value);
			}
		}
		foreach (string convertToNaturalTerrainID in settings.ConvertToNaturalTerrainIDs)
		{
			mConvertToNaturalTerrainIDs.Add(convertToNaturalTerrainID);
		}
	}

	public bool IsDoor(string constructionID)
	{
		return mDoorIDs.Contains(constructionID);
	}

	public bool IsConstructedContainer(string constructionID)
	{
		return mConstructedContainersIDs.Contains(constructionID);
	}

	public bool IsTorch(string constructionID)
	{
		return mTorchIDs.Contains(constructionID);
	}

	public bool IsFence(string constructionID)
	{
		return mFenceIDs.Contains(constructionID);
	}

	public bool IsWell(string constructionID)
	{
		return mWellIDs.Contains(constructionID);
	}

	public bool IsTrough(string constructionID)
	{
		return mTroughIDs.Contains(constructionID);
	}

	public bool IsAlarmBell(string constructionID)
	{
		return mAlarmBellIDs.Contains(constructionID);
	}

	public bool IsSkullPike(string constructionID)
	{
		return mSkullPikeIDs.Contains(constructionID);
	}

	public string GetMatchingFloor(string constructionID)
	{
		if (mMatchingFloor.TryGetValue(constructionID, out var value))
		{
			return value;
		}
		return mDefaultFloor;
	}

	public bool ConvertsToNaturalTerrainIDs(string constructionID)
	{
		return mConvertToNaturalTerrainIDs.Contains(constructionID);
	}
}
