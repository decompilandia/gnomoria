using System.Collections.Generic;
using System.IO;
using Game.Common;
using GameLibrary;

namespace Game;

public class TrackedItemGroup
{
	private GameProperty<string> mName;

	private ItemGroup mAllowedItems;

	private Dictionary<string, HashSet<string>> mAllowedMaterials;

	private GameProperty<int> mItemCount;

	public GameProperty<string> Name
	{
		get
		{
			return mName;
		}
		set
		{
			mName = value;
		}
	}

	public ItemGroup AllowedItems
	{
		get
		{
			return mAllowedItems;
		}
		set
		{
			mAllowedItems = value;
		}
	}

	public GameProperty<int> ItemCount
	{
		get
		{
			return mItemCount;
		}
		set
		{
			mItemCount = value;
		}
	}

	public TrackedItemGroup()
	{
		mName = new GameProperty<string>("New Group");
		mAllowedItems = new ItemGroup();
		mAllowedMaterials = new Dictionary<string, HashSet<string>>();
		mItemCount = new GameProperty<int>(0);
	}

	public TrackedItemGroup(BinaryReader reader)
	{
		mName = new GameProperty<string>(reader.ReadString());
		int num;
		if (GnomanEmpire.Instance.LoadingSaveVersion < 74)
		{
			uint[] array = new uint[reader.ReadInt32()];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = reader.ReadUInt32();
			}
			mAllowedItems = new ItemGroup(array);
		}
		else
		{
			mAllowedItems = new ItemGroup();
			num = reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				mAllowedItems.AddItem(reader.ReadString());
			}
		}
		num = reader.ReadInt32();
		mAllowedMaterials = new Dictionary<string, HashSet<string>>(num);
		for (int i = 0; i < num; i++)
		{
			string text = ((GnomanEmpire.Instance.LoadingSaveVersion >= 74) ? reader.ReadString() : ((ItemID)reader.ReadInt32()).ToString());
			int num2 = reader.ReadInt32();
			HashSet<string> hashSet = new HashSet<string>();
			if (GnomanEmpire.Instance.LoadingSaveVersion < 75)
			{
				for (int j = 0; j < num2; j++)
				{
					hashSet.Add(((Material)reader.ReadInt32()).ToString());
				}
			}
			else
			{
				for (int j = 0; j < num2; j++)
				{
					hashSet.Add(reader.ReadString());
				}
			}
			mAllowedMaterials.Add(text.ToString(), hashSet);
		}
		mItemCount = new GameProperty<int>(reader.ReadInt32());
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(mName);
		writer.Write(mAllowedItems.AllowedItems.Count);
		foreach (string allowedItem in mAllowedItems.AllowedItems)
		{
			writer.Write(allowedItem);
		}
		writer.Write(mAllowedMaterials.Count);
		foreach (KeyValuePair<string, HashSet<string>> mAllowedMaterial in mAllowedMaterials)
		{
			writer.Write(mAllowedMaterial.Key);
			writer.Write(mAllowedMaterial.Value.Count);
			foreach (string item in mAllowedMaterial.Value)
			{
				writer.Write(item);
			}
		}
		writer.Write(mItemCount.Value);
	}

	public void RecountItems()
	{
		mItemCount.Value = 0;
		StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
		Dictionary<string, ItemDef> itemDefs = GnomanEmpire.Instance.GameDefs.ItemDefs;
		foreach (string key in itemDefs.Keys)
		{
			if (!IsItemAllowed(key))
			{
				continue;
			}
			ItemsByQuality itemsByQuality = stockManager.ItemsByQuality(key);
			if (itemsByQuality == null)
			{
				continue;
			}
			if (mAllowedMaterials.TryGetValue(key, out var value))
			{
				foreach (string item in value)
				{
					mItemCount.Value += itemsByQuality.QuantityInStock(ItemQuality.Any, item);
				}
			}
			else
			{
				mItemCount.Value += itemsByQuality.QuantityInStock(ItemQuality.Any, "MATERIALID_NONE");
			}
		}
	}

	public void AddItem(Item item)
	{
		if (IsMaterialAllowed(item.ItemID, item.MaterialID))
		{
			mItemCount.Value++;
		}
	}

	public void RemoveItem(Item item)
	{
		if (IsMaterialAllowed(item.ItemID, item.MaterialID))
		{
			mItemCount.Value--;
		}
	}

	public bool IsItemAllowed(string itemID)
	{
		return mAllowedItems.IsItemAllowed(itemID);
	}

	public bool IsMaterialAllowed(string itemID, string materialID)
	{
		if (!IsItemAllowed(itemID))
		{
			return false;
		}
		if (mAllowedMaterials.TryGetValue(itemID, out var value))
		{
			if (value.Contains(materialID))
			{
				return true;
			}
			return false;
		}
		return true;
	}

	public void AddAllowedItem(string itemID)
	{
		if (!mAllowedItems.IsItemAllowed(itemID))
		{
			mAllowedItems.AddItem(itemID);
			RecountItems();
		}
	}

	public void RemoveAllowedItem(string itemID)
	{
		if (mAllowedItems.IsItemAllowed(itemID))
		{
			mAllowedItems.RemoveItem(itemID);
			mAllowedMaterials.Remove(itemID);
			RecountItems();
		}
	}

	public void AddAllowedMaterial(string itemID, string materialID)
	{
		AddAllowedItem(itemID);
		if (mAllowedMaterials.TryGetValue(itemID, out var value))
		{
			value.Add(materialID);
		}
		else
		{
			value = new HashSet<string>();
			value.Add(materialID);
			mAllowedMaterials.Add(itemID, value);
		}
		RecountItems();
	}

	public void RemoveAllowedMaterial(string itemID, string materialID)
	{
		if (mAllowedMaterials.TryGetValue(itemID, out var value))
		{
			value.Remove(materialID);
		}
		else
		{
			value = new HashSet<string>();
			Dictionary<string, List<Item>> dictionary = GnomanEmpire.Instance.Fortress.StockManager.ItemsByItemID(itemID);
			foreach (KeyValuePair<string, List<Item>> item in dictionary)
			{
				value.Add(item.Key);
			}
			value.Remove(materialID);
			if (value.Count > 0)
			{
				mAllowedMaterials.Add(itemID, value);
			}
		}
		RecountItems();
	}
}
