using System.Collections.Generic;
using System.IO;

namespace Game;

public class CombatReport
{
	private List<CharacterHistory> mCombatants;

	private List<CombatMessage> mMessages;

	public List<CharacterHistory> Combatants => mCombatants;

	public List<CombatMessage> Messages => mMessages;

	public CombatReport(CharacterHistory combatant)
	{
		mCombatants = new List<CharacterHistory>();
		mCombatants.Add(combatant);
		mMessages = new List<CombatMessage>();
	}

	public CombatReport(BinaryReader reader, HistoryManager histMan)
	{
		int num = reader.ReadInt32();
		mCombatants = new List<CharacterHistory>(num);
		for (int i = 0; i < num; i++)
		{
			mCombatants.Add(histMan.History(reader.ReadUInt32()));
		}
		num = reader.ReadInt32();
		mMessages = new List<CombatMessage>(num);
		for (int i = 0; i < num; i++)
		{
			mMessages.Add(new CombatMessage(reader));
		}
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(mCombatants.Count);
		foreach (CharacterHistory mCombatant in mCombatants)
		{
			writer.Write(mCombatant.CharacterID);
		}
		writer.Write(mMessages.Count);
		foreach (CombatMessage mMessage in mMessages)
		{
			mMessage.Serialize(writer);
		}
	}

	public void AddCombatant(CharacterHistory combatant)
	{
		if (!mCombatants.Contains(combatant))
		{
			mCombatants.Add(combatant);
		}
	}
}
