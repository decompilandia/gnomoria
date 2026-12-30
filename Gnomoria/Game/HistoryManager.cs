using System.Collections.Generic;
using System.IO;
using GameLibrary;

namespace Game;

public class HistoryManager
{
	private Dictionary<uint, CharacterHistory> mHistories;

	private Dictionary<uint, ItemHistory> mItemHistories;

	public HistoryManager()
	{
		mHistories = new Dictionary<uint, CharacterHistory>();
		mItemHistories = new Dictionary<uint, ItemHistory>();
	}

	public HistoryManager(BinaryReader reader)
	{
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		int num = reader.ReadInt32();
		mHistories = new Dictionary<uint, CharacterHistory>(num);
		for (int i = 0; i < num; i++)
		{
			uint num2 = reader.ReadUInt32();
			CharacterHistory characterHistory = new CharacterHistory(reader);
			mHistories.Add(num2, characterHistory);
			if (entityManager.Entity(num2) is Character character)
			{
				character.History = characterHistory;
			}
		}
		num = reader.ReadInt32();
		mItemHistories = new Dictionary<uint, ItemHistory>(num);
		for (int i = 0; i < num; i++)
		{
			uint num2 = reader.ReadUInt32();
			ItemHistory itemHistory = new ItemHistory(reader);
			Item item = entityManager.Entity(num2) as Item;
			if (item == null && itemHistory.Quality != ItemQuality.Legendary)
			{
				continue;
			}
			itemHistory.ID = num2;
			mItemHistories.Add(num2, itemHistory);
			if (item != null)
			{
				item.History = itemHistory;
			}
			if (GnomanEmpire.Instance.LoadingSaveVersion >= 43)
			{
				continue;
			}
			foreach (Item component in itemHistory.Components)
			{
				component.Parent = item;
			}
		}
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(mHistories.Count);
		foreach (KeyValuePair<uint, CharacterHistory> mHistory in mHistories)
		{
			writer.Write(mHistory.Key);
			mHistory.Value.Serialize(writer);
		}
		writer.Write(mItemHistories.Count);
		foreach (KeyValuePair<uint, ItemHistory> mItemHistory in mItemHistories)
		{
			writer.Write(mItemHistory.Key);
			mItemHistory.Value.Serialize(writer);
		}
	}

	public void OnSerializationComplete()
	{
		foreach (KeyValuePair<uint, CharacterHistory> mHistory in mHistories)
		{
			mHistory.Value.OnSerializationComplete();
		}
		foreach (KeyValuePair<uint, ItemHistory> mItemHistory in mItemHistories)
		{
			mItemHistory.Value.OnSerializationComplete();
		}
	}

	public void AddHistory(uint id, CharacterHistory history)
	{
		history.CharacterID = id;
		mHistories.Add(id, history);
	}

	public void RemoveHistory(uint id)
	{
		mHistories.Remove(id);
	}

	public CharacterHistory History(uint id)
	{
		CharacterHistory value = null;
		if (mHistories.TryGetValue(id, out value))
		{
			return value;
		}
		return null;
	}

	public void AddItemHistory(uint id, ItemHistory history)
	{
		history.ID = id;
		mItemHistories.Add(id, history);
	}

	public void RemoveItemHistory(uint id)
	{
		mItemHistories.Remove(id);
	}

	public ItemHistory ItemHistory(uint id)
	{
		ItemHistory value = null;
		if (mItemHistories.TryGetValue(id, out value))
		{
			return value;
		}
		return null;
	}
}
