using System.Collections.Generic;
using System.IO;
using System.Linq;
using GameLibrary;

namespace Game;

public class BlueprintManager
{
	private Dictionary<string, ResearchManager> mResearchTracks;

	public BlueprintManager()
	{
		mResearchTracks = new Dictionary<string, ResearchManager>();
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (KeyValuePair<string, BlueprintDef> blueprintDef in GnomanEmpire.Instance.GameDefs.BlueprintDefs)
		{
			if (dictionary.TryGetValue(blueprintDef.Value.ResearchID, out var value))
			{
				if (value < blueprintDef.Value.Difficulty)
				{
					dictionary[blueprintDef.Value.ResearchID] = blueprintDef.Value.Difficulty;
				}
			}
			else
			{
				dictionary.Add(blueprintDef.Value.ResearchID, blueprintDef.Value.Difficulty);
			}
		}
		foreach (KeyValuePair<string, int> item in dictionary)
		{
			mResearchTracks.Add(item.Key, new ResearchManager(item.Key, item.Value));
		}
	}

	public BlueprintManager(BinaryReader reader)
	{
		mResearchTracks = new Dictionary<string, ResearchManager>();
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 86)
		{
			int num = reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				string text = reader.ReadString();
				mResearchTracks.Add(text, new ResearchManager(reader, text));
			}
		}
		else
		{
			ResearchManager value = new ResearchManager(reader, "Mechanisms");
			mResearchTracks.Add("Mechanisms", value);
		}
		AddNewResearchTracks();
		SetTotals();
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(mResearchTracks.Count);
		foreach (KeyValuePair<string, ResearchManager> mResearchTrack in mResearchTracks)
		{
			writer.Write(mResearchTrack.Key);
			mResearchTrack.Value.Serialize(writer);
		}
	}

	private void AddNewResearchTracks()
	{
		foreach (KeyValuePair<string, BlueprintDef> blueprintDef in GnomanEmpire.Instance.GameDefs.BlueprintDefs)
		{
			if (!mResearchTracks.ContainsKey(blueprintDef.Value.ResearchID))
			{
				mResearchTracks.Add(blueprintDef.Value.ResearchID, new ResearchManager(blueprintDef.Value.ResearchID, 0));
			}
		}
	}

	private void SetTotals()
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (KeyValuePair<string, BlueprintDef> blueprintDef in GnomanEmpire.Instance.GameDefs.BlueprintDefs)
		{
			if (dictionary.TryGetValue(blueprintDef.Value.ResearchID, out var value))
			{
				if (value < blueprintDef.Value.Difficulty)
				{
					dictionary[blueprintDef.Value.ResearchID] = blueprintDef.Value.Difficulty;
				}
			}
			else
			{
				dictionary.Add(blueprintDef.Value.ResearchID, blueprintDef.Value.Difficulty);
			}
		}
		foreach (KeyValuePair<string, int> item in dictionary)
		{
			if (mResearchTracks.ContainsKey(item.Key))
			{
				mResearchTracks[item.Key].SetTotal(item.Value);
			}
		}
	}

	public void Progress(string researchID, float progress, string charName)
	{
		if (mResearchTracks[researchID].Progress(progress))
		{
			AnnounceNewBlueprints(researchID, charName);
		}
	}

	public void AnnounceNewBlueprints(string researchID, string charName)
	{
		NotificationManager notificationManager = GnomanEmpire.Instance.World.NotificationManager;
		string text = charName + " has invented the ";
		ResearchManager researchManager = mResearchTracks[researchID];
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		foreach (KeyValuePair<string, BlueprintDef> blueprintDef in gameDefs.BlueprintDefs)
		{
			if (researchID == blueprintDef.Value.ResearchID && researchManager.ResearchLevel == blueprintDef.Value.Difficulty)
			{
				notificationManager.AddNotification(text + blueprintDef.Value.Name);
			}
		}
	}

	public bool UnlockedBlueprint(string blueprintID)
	{
		if (blueprintID == "BLUEPRINTID_NONE")
		{
			return true;
		}
		BlueprintDef blueprintDef = GnomanEmpire.Instance.GameDefs.BlueprintDef(blueprintID);
		if (blueprintDef == null)
		{
			return false;
		}
		return mResearchTracks[blueprintDef.ResearchID].HasProgressed(blueprintDef.Difficulty);
	}

	public bool FinishedResearching(string researchID)
	{
		return mResearchTracks[researchID].FinishedResearching();
	}

	public float ProgressToNextLevel(string researchID)
	{
		return mResearchTracks[researchID].ProgressToNextLevel();
	}

	public void AddTinkerbench(string researchID, TinkerBench tinkerBench)
	{
		mResearchTracks[researchID].TinkerBenches.Add(tinkerBench);
	}

	public void RemoveTinkerbench(string researchID, TinkerBench tinkerBench)
	{
		mResearchTracks[researchID].TinkerBenches.Remove(tinkerBench);
	}

	public Job FindTinkerJob(Character character)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		foreach (KeyValuePair<string, ResearchManager> mResearchTrack in mResearchTracks)
		{
			ResearchDef researchDef = gameDefs.ResearchDef(mResearchTrack.Key);
			if (!character.Mind.IsSkillAllowed(researchDef.SkillID))
			{
				continue;
			}
			IOrderedEnumerable<TinkerBench> orderedEnumerable = from workshop in mResearchTrack.Value.TinkerBenches
				orderby workshop.Priority, Map.DistanceSquaredWithBias(workshop.Position, character.Position)
				select workshop;
			foreach (TinkerBench item in orderedEnumerable)
			{
				WorkshopDef workshopDef = gameDefs.WorkshopDef(item.WorkshopID);
				if ((!item.HasAssignedWorker || item.Worker == character) && item.GetJob(character) is TinkerJob { Claimed: false } tinkerJob && tinkerJob.PathTo(character))
				{
					return tinkerJob;
				}
			}
		}
		return null;
	}

	public void DebugSetResearchLevel(int level)
	{
		foreach (KeyValuePair<string, ResearchManager> mResearchTrack in mResearchTracks)
		{
			mResearchTrack.Value.DebugSetResearchLevel(level);
		}
	}
}
