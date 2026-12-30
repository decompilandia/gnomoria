using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;

namespace Game;

public class ItemsByMaterial
{
	private Dictionary<string, List<Item>> mItems;

	public Dictionary<string, List<Item>> Items
	{
		get
		{
			return mItems;
		}
		set
		{
			mItems = value;
		}
	}

	public ItemsByMaterial()
	{
		mItems = new Dictionary<string, List<Item>>();
	}

	public void AddItem(Item item)
	{
		AddItem(item, item.MaterialID);
	}

	public void AddItem(Item item, string materialID)
	{
		List<Item> value = null;
		if (!mItems.TryGetValue(materialID, out value))
		{
			value = new List<Item>();
			mItems[materialID] = value;
		}
		if (!value.Contains(item))
		{
			value.Add(item);
		}
	}

	public void AddItem(string materialID)
	{
		List<Item> value = null;
		if (!mItems.TryGetValue(materialID, out value))
		{
			value = new List<Item>();
			mItems[materialID] = value;
		}
	}

	public bool RemoveItem(Item item)
	{
		List<Item> value = null;
		if (mItems.TryGetValue(item.MaterialID, out value))
		{
			return value.Remove(item);
		}
		return false;
	}

	public List<Item> FindClosestItems(Vector3 pos, uint quantity, string materialID, bool prioritizeQuality = false, bool prioritizeValue = false)
	{
		List<Item> itemsFound = new List<Item>();
		if (materialID == "MATERIALID_NONE")
		{
			List<List<Item>> list = new List<List<Item>>();
			foreach (KeyValuePair<string, List<Item>> mItem in mItems)
			{
				List<Item> itemsFound2 = new List<Item>();
				FindClosestItems(pos, mItem.Value, quantity, ref itemsFound2, prioritizeQuality, prioritizeValue);
				if (itemsFound2.Count >= quantity)
				{
					list.Add(itemsFound2);
				}
			}
			float num = float.MaxValue;
			foreach (List<Item> item in list)
			{
				float num2 = Map.DistanceSquaredWithBias(item[0].Position, pos);
				if (num2 < num)
				{
					num = num2;
					itemsFound = item;
				}
			}
		}
		else
		{
			FindClosestItems(pos, materialID, quantity, ref itemsFound, prioritizeQuality, prioritizeValue);
		}
		return itemsFound;
	}

	private void FindClosestItems(Vector3 pos, string materialID, uint quantity, ref List<Item> itemsFound, bool prioritizeQuality, bool prioritizeValue = false)
	{
		if (mItems.TryGetValue(materialID, out var value))
		{
			FindClosestItems(pos, value, quantity, ref itemsFound, prioritizeQuality, prioritizeValue);
		}
	}

	private void FindClosestItems(Vector3 pos, List<Item> items, uint quantity, ref List<Item> itemsFound, bool prioritizeQuality, bool prioritizeValue = false)
	{
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(pos);
		if (cell.NavGraphNode == null)
		{
			return;
		}
		uint navGraphID = cell.NavGraphNode.NavGraphID;
		IOrderedEnumerable<Item> orderedEnumerable = SortedItems(pos, items, prioritizeQuality, prioritizeValue);
		foreach (Item item in orderedEnumerable)
		{
			if (item.Claimed)
			{
				continue;
			}
			MapCell mapCell = item.Cell();
			if (mapCell.NavGraphNode != null && mapCell.NavGraphNode.NavGraphID == navGraphID && (cell.WillSuffocate() || cell.HasLava() || (!mapCell.WillSuffocate() && !mapCell.HasLava())))
			{
				itemsFound.Add(item);
				if (itemsFound.Count >= quantity)
				{
					break;
				}
			}
		}
	}

	private IOrderedEnumerable<Item> SortedItems(Vector3 pos, List<Item> items, bool prioritizeQuality, bool prioritizeValue)
	{
		if (prioritizeValue)
		{
			return from item in items
				orderby item.Value() descending, Map.DistanceSquaredWithBias(item.Position, pos)
				select item;
		}
		if (prioritizeQuality)
		{
			return from item in items
				orderby item.Quality descending, Map.DistanceSquaredWithBias(item.Position, pos)
				select item;
		}
		return items.OrderBy((Item item) => Map.DistanceSquaredWithBias(item.Position, pos));
	}

	private void FindItems(Vector3 pos, string materialID, uint quantity, ref List<Item> itemsFound)
	{
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(pos);
		if (cell.NavGraphNode == null)
		{
			return;
		}
		uint navGraphID = cell.NavGraphNode.NavGraphID;
		if (!mItems.TryGetValue(materialID, out var value))
		{
			return;
		}
		foreach (Item item in value)
		{
			if (item.Claimed)
			{
				continue;
			}
			MapCell mapCell = item.Cell();
			if (mapCell.NavGraphNode != null && mapCell.NavGraphNode.NavGraphID == navGraphID && (cell.WillSuffocate() || cell.HasLava() || (!mapCell.WillSuffocate() && !mapCell.HasLava())))
			{
				itemsFound.Add(item);
				if (itemsFound.Count >= quantity)
				{
					break;
				}
			}
		}
	}

	public int QuantityInStock(string materialID)
	{
		if (materialID == "MATERIALID_NONE")
		{
			int num = 0;
			foreach (KeyValuePair<string, List<Item>> mItem in mItems)
			{
				num += mItem.Value.Count;
			}
			return num;
		}
		if (mItems.TryGetValue(materialID, out var value))
		{
			return value.Count;
		}
		return 0;
	}

	public bool AreItemsAvailable(Vector3 pos, uint quantity, string materialID)
	{
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(pos);
		if (cell.NavGraphNode == null)
		{
			return false;
		}
		uint navGraphID = cell.NavGraphNode.NavGraphID;
		List<Item> itemsFound = new List<Item>();
		if (materialID == "MATERIALID_NONE")
		{
			foreach (KeyValuePair<string, List<Item>> mItem in mItems)
			{
				if (AreItemsAvailable(pos, quantity, mItem.Key))
				{
					return true;
				}
			}
		}
		else
		{
			FindItems(pos, materialID, quantity, ref itemsFound);
		}
		if (itemsFound.Count < quantity)
		{
			return false;
		}
		int num = 0;
		foreach (Item item in itemsFound)
		{
			MapCell mapCell = item.Cell();
			if (mapCell.NavGraphNode == null || mapCell.NavGraphNode.NavGraphID != navGraphID || (!cell.WillSuffocate() && !cell.HasLava() && (mapCell.WillSuffocate() || mapCell.HasLava())) || ++num < quantity)
			{
				continue;
			}
			return true;
		}
		return false;
	}

	public bool IsItemInStocks(Item item)
	{
		List<Item> value = null;
		if (mItems.TryGetValue(item.MaterialID, out value))
		{
			return value.Contains(item);
		}
		return false;
	}
}
