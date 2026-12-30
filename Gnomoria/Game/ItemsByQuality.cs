using System.Collections.Generic;
using GameLibrary;

namespace Game;

public class ItemsByQuality
{
	private Dictionary<ItemQuality, ItemsByMaterial> mItems;

	public Dictionary<ItemQuality, ItemsByMaterial> Items => mItems;

	public ItemsByQuality()
	{
		mItems = new Dictionary<ItemQuality, ItemsByMaterial>();
	}

	public void AddItem(Item item)
	{
		AddItem(item, item.Quality, item.MaterialID);
	}

	public void AddItem(Item item, ItemQuality itemQuality, string materialID)
	{
		ItemsByMaterial value = null;
		if (!mItems.TryGetValue(itemQuality, out value))
		{
			value = new ItemsByMaterial();
			mItems[itemQuality] = value;
		}
		value.AddItem(item, materialID);
	}

	public void AddItem(ItemQuality itemQuality, string materialID)
	{
		ItemsByMaterial value = null;
		if (!mItems.TryGetValue(itemQuality, out value))
		{
			value = new ItemsByMaterial();
			mItems[itemQuality] = value;
		}
		value.AddItem(materialID);
	}

	public bool RemoveItem(Item item)
	{
		ItemsByMaterial value = null;
		if (mItems.TryGetValue(item.Quality, out value))
		{
			return value.RemoveItem(item);
		}
		return false;
	}

	public int QuantityInStock(ItemQuality quality, string materialID)
	{
		if (quality == ItemQuality.Any)
		{
			int num = 0;
			foreach (KeyValuePair<ItemQuality, ItemsByMaterial> mItem in mItems)
			{
				num += mItem.Value.QuantityInStock(materialID);
			}
			return num;
		}
		ItemsByMaterial value = null;
		if (mItems.TryGetValue(quality, out value))
		{
			return value.QuantityInStock(materialID);
		}
		return 0;
	}

	public ItemsByMaterial ItemsOfQuality(ItemQuality itemQuality, bool atLeastQuality = true)
	{
		if (itemQuality == ItemQuality.Any)
		{
			return AllItems();
		}
		if (atLeastQuality)
		{
			return ItemsOfQualityOrHigher(itemQuality);
		}
		if (mItems.TryGetValue(itemQuality, out var value))
		{
			return value;
		}
		return null;
	}

	public ItemsByMaterial ItemsOfQualityOrHigher(ItemQuality itemQuality)
	{
		if (itemQuality == ItemQuality.Any)
		{
			itemQuality = ItemQuality.Poor;
		}
		ItemsByMaterial itemsByMaterial = new ItemsByMaterial();
		foreach (KeyValuePair<ItemQuality, ItemsByMaterial> mItem in mItems)
		{
			if (mItem.Key < itemQuality)
			{
				continue;
			}
			foreach (KeyValuePair<string, List<Item>> item in mItem.Value.Items)
			{
				if (itemsByMaterial.Items.ContainsKey(item.Key))
				{
					List<Item> list = itemsByMaterial.Items[item.Key];
					foreach (Item item2 in item.Value)
					{
						list.Add(item2);
					}
				}
				else
				{
					itemsByMaterial.Items.Add(item.Key, new List<Item>(item.Value));
				}
			}
		}
		return itemsByMaterial;
	}

	public ItemsByMaterial AllItems()
	{
		return ItemsOfQualityOrHigher(ItemQuality.Poor);
	}
}
