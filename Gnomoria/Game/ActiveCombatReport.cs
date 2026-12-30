using System.Collections.Generic;
using System.IO;

namespace Game;

public class ActiveCombatReport
{
	private List<CharacterHistory> mActiveCombatants;

	private CombatReport mReport;

	public List<CharacterHistory> ActiveCombatants => mActiveCombatants;

	public CombatReport Report => mReport;

	public ActiveCombatReport(CharacterHistory combatant)
	{
		mActiveCombatants = new List<CharacterHistory>();
		mActiveCombatants.Add(combatant);
		mReport = new CombatReport(combatant);
	}

	public ActiveCombatReport(BinaryReader reader, HistoryManager histMan)
	{
		int num = reader.ReadInt32();
		mActiveCombatants = new List<CharacterHistory>(num);
		for (int i = 0; i < num; i++)
		{
			CharacterHistory characterHistory = histMan.History(reader.ReadUInt32());
			if (characterHistory.DiedDate == uint.MaxValue)
			{
				mActiveCombatants.Add(characterHistory);
			}
		}
		mReport = new CombatReport(reader, histMan);
	}

	public void Serialize(BinaryWriter writer)
	{
		HistoryManager historyManager = GnomanEmpire.Instance.World.Region.Fortress.HistoryManager;
		writer.Write(mActiveCombatants.Count);
		foreach (CharacterHistory mActiveCombatant in mActiveCombatants)
		{
			writer.Write(mActiveCombatant.CharacterID);
		}
		mReport.Serialize(writer);
	}

	public void AddCombatant(CharacterHistory combatant)
	{
		if (!mActiveCombatants.Contains(combatant))
		{
			mActiveCombatants.Add(combatant);
		}
		mReport.AddCombatant(combatant);
	}

	public bool RemoveCombatant(CharacterHistory combatant)
	{
		mActiveCombatants.Remove(combatant);
		return mActiveCombatants.Count == 0;
	}
}
