using System.Collections.Generic;

namespace GameLibrary;

public class ItemGroup
{
	private class Pre74ItemGroup
	{
		private uint[] mAllowedItems;

		public uint[] AllowedItems => mAllowedItems;

		public Pre74ItemGroup()
		{
			float num = 6.96875f;
			mAllowedItems = new uint[(int)num];
			for (uint num2 = 0u; num2 < mAllowedItems.Length; num2++)
			{
				mAllowedItems[num2] = 0u;
			}
		}

		public Pre74ItemGroup(uint[] items)
		{
			float num = 6.96875f;
			mAllowedItems = new uint[(int)num];
			for (uint num2 = 0u; num2 < mAllowedItems.Length; num2++)
			{
				mAllowedItems[num2] = 0u;
			}
			if (items.Length <= mAllowedItems.Length)
			{
				for (int i = 0; i < items.Length; i++)
				{
					mAllowedItems[i] = items[i];
				}
			}
		}

		public bool IsItemAllowed(ItemID id)
		{
			uint num = Value(id);
			return (mAllowedItems[Index(id)] & num) == num;
		}

		public bool AreAllAllowed(Pre74ItemGroup items)
		{
			for (int i = 0; i < items.mAllowedItems.Length; i++)
			{
				if ((items.mAllowedItems[i] & mAllowedItems[i]) != items.mAllowedItems[i])
				{
					return false;
				}
			}
			return true;
		}

		public bool AreAnyAllowed(Pre74ItemGroup items)
		{
			for (int i = 0; i < items.mAllowedItems.Length; i++)
			{
				if ((items.mAllowedItems[i] & mAllowedItems[i]) != 0)
				{
					return true;
				}
			}
			return false;
		}

		public void AddItem(ItemID id)
		{
			mAllowedItems[Index(id)] |= Value(id);
		}

		public void RemoveItem(ItemID id)
		{
			mAllowedItems[Index(id)] &= ~Value(id);
		}

		private int Index(ItemID id)
		{
			return (int)id / 32;
		}

		private uint Value(ItemID id)
		{
			return (uint)(1 << (int)id % 32);
		}

		public void ConvertToHashSet(out HashSet<string> allowedItems)
		{
			allowedItems = new HashSet<string>();
			for (ItemID itemID = ItemID.RawSoil; itemID < ItemID.Count; itemID++)
			{
				if (IsItemAllowed(itemID))
				{
					allowedItems.Add(itemID.ToString());
				}
			}
		}
	}

	private HashSet<string> mAllowedItems;

	public HashSet<string> AllowedItems => mAllowedItems;

	public ItemGroup()
	{
		mAllowedItems = new HashSet<string>();
	}

	public ItemGroup(uint[] items)
	{
		Pre74ItemGroup pre74ItemGroup = new Pre74ItemGroup(items);
		pre74ItemGroup.ConvertToHashSet(out mAllowedItems);
	}

	public bool IsItemAllowed(string id)
	{
		return mAllowedItems.Contains(id);
	}

	public bool AreAllAllowed(ItemGroup items)
	{
		foreach (string mAllowedItem in items.mAllowedItems)
		{
			if (!mAllowedItems.Contains(mAllowedItem))
			{
				return false;
			}
		}
		return true;
	}

	public bool AreAnyAllowed(ItemGroup items)
	{
		foreach (string mAllowedItem in items.mAllowedItems)
		{
			if (mAllowedItems.Contains(mAllowedItem))
			{
				return true;
			}
		}
		return true;
	}

	public void AddItem(string id)
	{
		mAllowedItems.Add(id);
	}

	public void RemoveItem(string id)
	{
		mAllowedItems.Remove(id);
	}
}
