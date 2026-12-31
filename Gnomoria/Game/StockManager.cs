using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class StockManager
{
	private uint mNextStockpileID;

	private ItemsByQuality[] mPre74Items;

	private ItemsByQuality[] mPre74UnstockedItems;

	private Dictionary<string, ItemsByQuality> mItems;

	private Dictionary<string, ItemsByQuality> mUnstockedItems;

	private ItemsByMaterial[] mItemsByMaterial;

	private Dictionary<uint, Stockpile> mStockpiles;

	private List<Stockpile> mStockpiles_Legacy;

	private List<TrackedItemGroup> mTrackedItemGroups;

	private int mFoodDrinkCount;

	public Dictionary<uint, Stockpile> Stockpiles => mStockpiles;

	public List<TrackedItemGroup> TrackedItemGroups
	{
		get
		{
			return mTrackedItemGroups;
		}
		set
		{
		}
	}

	public int FoodDrinkCount => mFoodDrinkCount;

	public StockManager()
	{
		mItems = new Dictionary<string, ItemsByQuality>();
		mUnstockedItems = new Dictionary<string, ItemsByQuality>();
		mStockpiles = new Dictionary<uint, Stockpile>();
		mTrackedItemGroups = new List<TrackedItemGroup>();
		mFoodDrinkCount = 0;
		mNextStockpileID = 0u;
	}

	public StockManager(BinaryReader reader)
	{
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		mFoodDrinkCount = 0;
		int num = 191;
		if (GnomanEmpire.Instance.LoadingSaveVersion < 7)
		{
			num = reader.ReadInt32();
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 10)
		{
			num = 92;
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 22)
		{
			num = 93;
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 24)
		{
			num = 144;
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 33)
		{
			num = 149;
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 34)
		{
			num = 162;
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 35)
		{
			num = 163;
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 36)
		{
			num = 164;
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 38)
		{
			num = 170;
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 48)
		{
			num = 171;
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 49)
		{
			num = 172;
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 58)
		{
			num = 178;
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 61)
		{
			num = 180;
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 65)
		{
			num = 184;
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 68)
		{
			num = 188;
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 73)
		{
			num = 190;
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 19)
		{
			ReadItemsPre19(reader, num);
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 74)
		{
			mItems = new Dictionary<string, ItemsByQuality>();
			mUnstockedItems = new Dictionary<string, ItemsByQuality>();
			for (int i = 0; i < num; i++)
			{
				string key = Item.ConvertItemID(i, skipCount: true);
				int num2 = reader.ReadInt32();
				if (num2 == 0)
				{
					continue;
				}
				ItemsByQuality itemsByQuality = new ItemsByQuality();
				ItemsByQuality itemsByQuality2 = new ItemsByQuality();
				for (int j = 0; j < num2; j++)
				{
					ItemQuality itemQuality = (ItemQuality)reader.ReadInt32();
					int num3 = reader.ReadInt32();
					if (num3 <= 0)
					{
						continue;
					}
					for (int k = 0; k < num3; k++)
					{
						string materialID = Map.ConvertMaterialID(reader.ReadInt32());
						int num4 = reader.ReadInt32();
						itemsByQuality.AddItem(itemQuality, materialID);
						for (int l = 0; l < num4; l++)
						{
							if (entityManager.Entity(reader.ReadUInt32()) is Item item)
							{
								itemsByQuality.AddItem(item, itemQuality, materialID);
								if (!item.InStockpile)
								{
									itemsByQuality2.AddItem(item, itemQuality, materialID);
								}
							}
						}
					}
				}
				mItems.Add(key, itemsByQuality);
				mUnstockedItems.Add(key, itemsByQuality2);
			}
		}
		else
		{
			mItems = new Dictionary<string, ItemsByQuality>();
			mUnstockedItems = new Dictionary<string, ItemsByQuality>();
			int num5 = reader.ReadInt32();
			for (int i = 0; i < num5; i++)
			{
				string key2 = reader.ReadString();
				int num2 = reader.ReadInt32();
				ItemsByQuality itemsByQuality = new ItemsByQuality();
				ItemsByQuality itemsByQuality2 = new ItemsByQuality();
				for (int j = 0; j < num2; j++)
				{
					ItemQuality itemQuality = (ItemQuality)reader.ReadInt32();
					int num6 = reader.ReadInt32();
					for (int k = 0; k < num6; k++)
					{
						string materialID2 = ((GnomanEmpire.Instance.LoadingSaveVersion < 75) ? Map.ConvertMaterialID(reader.ReadInt32()) : ((GnomanEmpire.Instance.LoadingSaveVersion < 76) ? Map.ConvertMaterialID_Pre76(reader.ReadString()) : ((GnomanEmpire.Instance.LoadingSaveVersion >= 78) ? reader.ReadString() : Map.ConvertMaterialID_Pre78(reader.ReadString()))));
						int num4 = reader.ReadInt32();
						itemsByQuality.AddItem(itemQuality, materialID2);
						for (int l = 0; l < num4; l++)
						{
							if (entityManager.Entity(reader.ReadUInt32()) is Item item2)
							{
								itemsByQuality.AddItem(item2, itemQuality, materialID2);
								if (!item2.InStockpile)
								{
									itemsByQuality2.AddItem(item2, itemQuality, materialID2);
								}
							}
						}
					}
				}
				mItems.Add(key2, itemsByQuality);
				mUnstockedItems.Add(key2, itemsByQuality2);
			}
		}
		int num7 = reader.ReadInt32();
		mStockpiles = new Dictionary<uint, Stockpile>(num7);
		if (GnomanEmpire.Instance.LoadingSaveVersion < 62)
		{
			mStockpiles_Legacy = new List<Stockpile>(num7);
			for (int i = 0; i < num7; i++)
			{
				mStockpiles_Legacy.Add(new Stockpile(reader));
			}
		}
		else
		{
			for (int i = 0; i < num7; i++)
			{
				Stockpile stockpile = new Stockpile(reader);
				mStockpiles.Add(stockpile.ID, stockpile);
			}
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 53)
		{
			int num8 = reader.ReadInt32();
			int num9 = reader.ReadInt32();
			mTrackedItemGroups = new List<TrackedItemGroup>();
		}
		else
		{
			int num3 = reader.ReadInt32();
			mTrackedItemGroups = new List<TrackedItemGroup>(num3);
			for (int i = 0; i < num3; i++)
			{
				mTrackedItemGroups.Add(new TrackedItemGroup(reader));
			}
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 57)
		{
			mFoodDrinkCount = 0;
		}
		else
		{
			mFoodDrinkCount = reader.ReadInt32();
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 62)
		{
			mNextStockpileID = reader.ReadUInt32();
		}
		else
		{
			mNextStockpileID = 0u;
		}
	}

	private void ReadItemsPre19(BinaryReader reader, int itemsLength)
	{
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(mItems.Count);
		foreach (KeyValuePair<string, ItemsByQuality> mItem in mItems)
		{
			writer.Write(mItem.Key);
			writer.Write(mItem.Value.Items.Count);
			foreach (KeyValuePair<ItemQuality, ItemsByMaterial> item in mItem.Value.Items)
			{
				writer.Write((int)item.Key);
				writer.Write(item.Value.Items.Count);
				foreach (KeyValuePair<string, List<Item>> item2 in item.Value.Items)
				{
					writer.Write(item2.Key);
					writer.Write(item2.Value.Count);
					foreach (Item item3 in item2.Value)
					{
						writer.Write(item3.ID);
					}
				}
			}
		}
		writer.Write(mStockpiles.Count);
		foreach (KeyValuePair<uint, Stockpile> mStockpile in mStockpiles)
		{
			mStockpile.Value.Serialize(writer);
		}
		writer.Write(mTrackedItemGroups.Count);
		foreach (TrackedItemGroup mTrackedItemGroup in mTrackedItemGroups)
		{
			mTrackedItemGroup.Serialize(writer);
		}
		writer.Write(mFoodDrinkCount);
		writer.Write(mNextStockpileID);
	}

	public void OnSerializationComplete()
	{
		if (GnomanEmpire.Instance.LoadingSaveVersion < 19)
		{
			ConvertItemStocksToQuality();
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 26)
		{
			FixLegendaryItems();
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion <= 29)
		{
			FixSheathedDrawnItems();
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 57)
		{
			CountFoodAndDrink();
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 62)
		{
			foreach (Stockpile item in mStockpiles_Legacy)
			{
				item.OnSerializationComplete();
				item.ID = mNextStockpileID++;
				mStockpiles.Add(item.ID, item);
			}
			mStockpiles_Legacy = null;
			return;
		}
		foreach (KeyValuePair<uint, Stockpile> mStockpile in mStockpiles)
		{
			mStockpile.Value.OnSerializationComplete();
		}
	}

	private void ConvertItemStocksToQuality()
	{
		mPre74Items = new ItemsByQuality[mItemsByMaterial.Length];
		mPre74UnstockedItems = new ItemsByQuality[mPre74Items.Length];
		for (int i = 0; i < mPre74Items.Length; i++)
		{
			ItemsByQuality itemsByQuality = new ItemsByQuality();
			ItemsByQuality itemsByQuality2 = new ItemsByQuality();
			if (mItemsByMaterial[i] != null)
			{
				foreach (KeyValuePair<string, List<Item>> item in mItemsByMaterial[i].Items)
				{
					foreach (Item item2 in item.Value)
					{
						itemsByQuality.AddItem(item2);
						if (!item2.InStockpile)
						{
							itemsByQuality2.AddItem(item2);
						}
					}
				}
			}
			mPre74Items[i] = itemsByQuality;
			mPre74UnstockedItems[i] = itemsByQuality2;
		}
		mItemsByMaterial = null;
	}

	private void FixLegendaryItems()
	{
		List<Item> list = new List<Item>();
		for (int i = 0; i < mPre74Items.Length; i++)
		{
			if (mPre74Items[i] == null)
			{
				continue;
			}
			foreach (KeyValuePair<ItemQuality, ItemsByMaterial> item in mPre74Items[i].Items)
			{
				foreach (KeyValuePair<string, List<Item>> item2 in item.Value.Items)
				{
					int num = 0;
					while (num < item2.Value.Count)
					{
						if (item2.Value[num].Quality != item.Key)
						{
							if (mPre74UnstockedItems[i] != null)
							{
								ItemsByMaterial value = null;
								if (mPre74UnstockedItems[i].Items.TryGetValue(item.Key, out value))
								{
									value.RemoveItem(item2.Value[num]);
								}
							}
							list.Add(item2.Value[num]);
							item2.Value.RemoveAt(num);
						}
						else
						{
							num++;
						}
					}
				}
			}
		}
		foreach (Item item3 in list)
		{
			AddItem(item3);
		}
	}

	private void FixSheathedDrawnItems()
	{
		for (int i = 0; i < mPre74Items.Length; i++)
		{
			if (mPre74Items[i] == null)
			{
				continue;
			}
			foreach (KeyValuePair<ItemQuality, ItemsByMaterial> item in mPre74Items[i].Items)
			{
				foreach (KeyValuePair<string, List<Item>> item2 in item.Value.Items)
				{
					for (int j = 0; j < item2.Value.Count; j++)
					{
						if (item2.Value[j].Parent is Character)
						{
							Character character = item2.Value[j].Parent as Character;
							if (!character.Body.HeldItems.Contains(item2.Value[j]) && !character.Body.EquippedItems.Contains(item2.Value[j]))
							{
								item2.Value[j].MoveTo(character.Position);
								item2.Value[j].Abandon();
								item2.Value[j].Parent = null;
							}
						}
					}
				}
			}
		}
	}

	private void CountFoodAndDrink()
	{
		mFoodDrinkCount = 0;
		foreach (KeyValuePair<string, ItemsByQuality> mItem in mItems)
		{
			string key = mItem.Key;
			if (IsItemIDFoodOrDrink(key))
			{
				ItemsByQuality itemsByQuality = ItemsByQuality(key);
				if (itemsByQuality != null)
				{
					mFoodDrinkCount += itemsByQuality.QuantityInStock(ItemQuality.Any, "MATERIALID_NONE");
				}
			}
		}
	}

	public int CountConstructedContainers()
	{
		int num = 0;
		foreach (KeyValuePair<uint, Stockpile> mStockpile in mStockpiles)
		{
			num += mStockpile.Value.CountConstructedContainers();
		}
		return num;
	}

	private bool IsItemIDFoodOrDrink(string itemID)
	{
		return itemID == ItemID.Fruit.ToString() || itemID == ItemID.Egg.ToString() || itemID == ItemID.Meat.ToString() || itemID == ItemID.Mushroom.ToString() || itemID == ItemID.Bread.ToString() || itemID == ItemID.Sausage.ToString() || itemID == ItemID.Sandwich.ToString() || itemID == ItemID.Cheese.ToString() || itemID == ItemID.CheeseOmelette.ToString() || itemID == ItemID.SausageOmelette.ToString() || itemID == ItemID.MushroomOmelette.ToString() || itemID == ItemID.Wine.ToString() || itemID == ItemID.Beer.ToString() || itemID == ItemID.Milk.ToString() || itemID == ItemID.Tea.ToString();
	}

	public void FixClaimedItems()
	{
		for (int i = 0; i < mPre74Items.Length; i++)
		{
			if (mPre74Items[i] == null)
			{
				continue;
			}
			foreach (KeyValuePair<ItemQuality, ItemsByMaterial> item in mPre74Items[i].Items)
			{
				foreach (KeyValuePair<string, List<Item>> item2 in item.Value.Items)
				{
					for (int j = 0; j < item2.Value.Count; j++)
					{
						item2.Value[j].FixClaimedItems();
					}
				}
			}
		}
	}

	public void CreateDefaultTrackedItemGroups()
	{
		mTrackedItemGroups.Clear();
		List<StockMenuSettings.TrackedItem> defaultTrackedItems = GnomanEmpire.Instance.GameDefs.StockMenuSettings.DefaultTrackedItems;
		foreach (StockMenuSettings.TrackedItem item in defaultTrackedItems)
		{
			TrackedItemGroup trackedItemGroup = new TrackedItemGroup();
			trackedItemGroup.Name.Value = item.Name;
			foreach (string trackedItemID in item.TrackedItemIDs)
			{
				trackedItemGroup.AddAllowedItem(trackedItemID);
			}
			mTrackedItemGroups.Add(trackedItemGroup);
		}
	}

	public void CreateItem(Item item)
	{
		GnomanEmpire.Instance.EntityManager.SpawnEntity(item);
		AddItem(item);
	}

	public void AddItem(Item item)
	{
		if (!mItems.TryGetValue(item.ItemID, out var value))
		{
			value = new ItemsByQuality();
			mItems.Add(item.ItemID, value);
		}
		value.AddItem(item);
		AddUnstockedItem(item);
		foreach (TrackedItemGroup mTrackedItemGroup in mTrackedItemGroups)
		{
			mTrackedItemGroup.AddItem(item);
		}
		if (item.HasEffect(ItemEffectType.Food) || item.HasEffect(ItemEffectType.Drink))
		{
			mFoodDrinkCount++;
		}
	}

	private void AddUnstockedItem(Item item)
	{
		if (!item.InStockpile)
		{
			if (!mUnstockedItems.TryGetValue(item.ItemID, out var value))
			{
				value = new ItemsByQuality();
				mUnstockedItems.Add(item.ItemID, value);
			}
			value.AddItem(item);
		}
	}

	public void RemoveItem(Item item)
	{
		if (!mItems.TryGetValue(item.ItemID, out var value))
		{
			return;
		}
		if (value.RemoveItem(item))
		{
			foreach (TrackedItemGroup mTrackedItemGroup in mTrackedItemGroups)
			{
				mTrackedItemGroup.RemoveItem(item);
			}
			if (item.HasEffect(ItemEffectType.Food) || item.HasEffect(ItemEffectType.Drink))
			{
				mFoodDrinkCount = Math.Max(mFoodDrinkCount - 1, 0);
			}
		}
		RemoveUnstockedItem(item);
	}

	private void RemoveUnstockedItem(Item item)
	{
		if (mUnstockedItems.TryGetValue(item.ItemID, out var value))
		{
			value.RemoveItem(item);
		}
	}

	public void CreateStockpile(Rectangle area, int level)
	{
		if (!TryToMerge(area, level))
		{
			Stockpile stockpile = new Stockpile(level);
			stockpile.DivideIntoAllowedAreas(area);
			if (stockpile.Areas.Count > 0)
			{
				stockpile.ID = mNextStockpileID++;
				mStockpiles.Add(stockpile.ID, stockpile);
				stockpile.ShowUI();
			}
		}
	}

	public List<Stockpile> ConnectedStockpiles(Rectangle area, int level)
	{
		List<Stockpile> list = new List<Stockpile>();
		Map map = GnomanEmpire.Instance.Map;
		for (int i = area.Top; i <= area.Bottom; i++)
		{
			for (int j = area.Left; j <= area.Right; j++)
			{
				Vector3 pos = new Vector3(j, i, level);
				MapCell cell = map.GetCell(pos);
				if (cell != null && cell.Designation is Stockpile)
				{
					Stockpile item = cell.Designation as Stockpile;
					if (!list.Contains(item))
					{
						list.Add(item);
					}
				}
			}
		}
		return list;
	}

	private bool TryToMerge(Rectangle area, int level)
	{
		List<Stockpile> list = ConnectedStockpiles(area, level);
		if (list.Count == 1)
		{
			list[0].DivideIntoAllowedAreas(area);
			return true;
		}
		return false;
	}

	public void RemoveStockpile(Stockpile stockpile)
	{
		if (!mStockpiles.Remove(stockpile.ID))
		{
			return;
		}
		foreach (KeyValuePair<uint, Stockpile> mStockpile in mStockpiles)
		{
			if (mStockpile.Value.InputPile == stockpile)
			{
				mStockpile.Value.InputPile = null;
			}
		}
		stockpile.Remove();
	}

	public Job FindStockJob(Character character)
	{
		if (!Perf.Enabled)
		{
			return FindStockJobCore(character);
		}
		long t = Perf.Now();
		long a = Perf.Alloc();
		Job result = FindStockJobCore(character);
		Perf.sStockSearch += Perf.Now() - t;
		Perf.sStockSearchAlloc += Perf.Alloc() - a;
		Perf.cStockSearch++;
		return result;
	}

	private Job FindStockJobCore(Character character)
	{
		IOrderedEnumerable<KeyValuePair<uint, Stockpile>> orderedEnumerable = from stockPile in mStockpiles
			orderby stockPile.Value.Priority, stockPile.Value.Distance(character.Position)
			select stockPile;
		StorageDef storageDef = null;
		ItemDef itemDef = null;
		List<StockItemJob> stockJobs = new List<StockItemJob>();
		int stockJobGuard = 0;
		Map map = GnomanEmpire.Instance.Map;
		ClearTileJob clearTileJob = FindClearTileJob(character, orderedEnumerable);
		if (clearTileJob != null)
		{
			GnomanEmpire.Instance.Fortress.JobBoard.ClaimJob(clearTileJob, character);
			return clearTileJob;
		}
		foreach (KeyValuePair<uint, Stockpile> item in orderedEnumerable)
		{
			Stockpile value = item.Value;
			if (value.HasRoom())
			{
				if (PullGoodsFromStockpile(character, value.InputPile, value, ref stockJobs, ref storageDef, ref itemDef, out var resourcePileJob))
				{
					if (resourcePileJob != null)
					{
						return resourcePileJob;
					}
					break;
				}
				foreach (Stockpile reservePile in value.ReservePiles)
				{
					if (PullGoodsFromStockpile(character, reservePile, value, ref stockJobs, ref storageDef, ref itemDef, out resourcePileJob))
					{
						if (resourcePileJob != null)
						{
							return resourcePileJob;
						}
						break;
					}
				}
				bool flag = false;
				ItemSettings itemSettings = GnomanEmpire.Instance.GameDefs.ItemSettings;
				Dictionary<string, ItemDef> itemDefs = GnomanEmpire.Instance.GameDefs.ItemDefs;
				foreach (string key in itemDefs.Keys)
				{
					if (itemSettings.IsStorage(key) && (!itemSettings.IsTransportContainer(key) || itemSettings.IsResourcePile(key)) && !itemSettings.IsAmmoContainer(key))
					{
						continue;
					}
					string allowedMaterialID = "MATERIALID_NONE";
					if (stockJobs.Count > 0)
					{
						if (storageDef != null && !storageDef.AllowedItems.IsItemAllowed(key))
						{
							continue;
						}
						if (storageDef != null && storageDef.RequireSame)
						{
							JobComponent jobComponent = stockJobs[0].RequiredComponents[0];
							if (jobComponent.ItemID != key)
							{
								continue;
							}
							allowedMaterialID = jobComponent.MaterialID;
						}
					}
					for (StockItemJob stockItemJob = FindStockJob(character, value, key, allowedMaterialID); stockItemJob != null; stockItemJob = FindStockJob(character, value, key, allowedMaterialID))
					{
						if (++stockJobGuard > 100000)
						{
							FreezeWatchdog.BoundHit("StockManager.FindStockJobCore.stockJobs", stockJobGuard, "item=" + key);
							break;
						}
						if (itemSettings.ConvertsToResourcePile(stockItemJob.ClaimedComponents[0].ItemID))
						{
							resourcePileJob = CreateStockResourcePileJob(character, stockItemJob);
							return resourcePileJob;
						}
						if (storageDef == null)
						{
							HashSet<string> transportContainers = itemSettings.TransportContainers;
							GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
							GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
							foreach (string item2 in transportContainers)
							{
								StorageDef storageDef2 = gameDefs.StorageDef(itemSettings.ItemIDToStorageID(item2));
								if (storageDef2.AllowedItems.IsItemAllowed(key) && IsItemAvailable(character.Position, item2, "MATERIALID_NONE"))
								{
									storageDef = storageDef2;
									itemDef = gameDefs.ItemDef(item2);
									if (storageDef != null && storageDef.RequireSame)
									{
										JobComponent jobComponent = stockItemJob.RequiredComponents[0];
										allowedMaterialID = jobComponent.MaterialID;
									}
									break;
								}
							}
						}
						if (storageDef == null)
						{
							return stockItemJob;
						}
						stockItemJob.Claim(character);
						stockJobs.Add(stockItemJob);
						if (itemDef != null && (float)stockJobs.Count >= itemDef.EffectAmount(ItemEffectType.Storage))
						{
							return CreateStockMultipleJob(stockJobs);
						}
						if (!value.HasRoom())
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						break;
					}
				}
			}
			if (stockJobs.Count > 0)
			{
				break;
			}
		}
		if (stockJobs.Count > 0)
		{
			if (stockJobs.Count == 1)
			{
				return stockJobs[0];
			}
			return CreateStockMultipleJob(stockJobs);
		}
		return null;
	}

	private bool PullGoodsFromStockpile(Character character, Stockpile source, Stockpile destination, ref List<StockItemJob> stockJobs, ref StorageDef storageDef, ref ItemDef itemDef, out StockResourcePileJob resourcePileJob)
	{
		resourcePileJob = null;
		if (source == null)
		{
			return false;
		}
		ItemSettings itemSettings = GnomanEmpire.Instance.GameDefs.ItemSettings;
		foreach (KeyValuePair<string, ItemsByQuality> stockedItem in source.StockedItems)
		{
			ItemsByMaterial itemsByMaterial = stockedItem.Value.AllItems();
			foreach (KeyValuePair<string, List<Item>> item in itemsByMaterial.Items)
			{
				if (item.Value == null || item.Value.Count == 0)
				{
					continue;
				}
				string itemID = item.Value[0].ItemID;
				if (!destination.IsMaterialAllowed(itemID, item.Key))
				{
					continue;
				}
				if (item.Value[0] is ResourcePile)
				{
					ResourcePile resourcePile = item.Value[0] as ResourcePile;
					if (resourcePile.ContainedResources.Count == 0 || !destination.IsMaterialAllowed(resourcePile.ContainedResources[0].ItemID, resourcePile.ContainedResources[0].MaterialID))
					{
						continue;
					}
				}
				if (stockJobs.Count > 0)
				{
					if (storageDef != null && !storageDef.AllowedItems.IsItemAllowed(itemID))
					{
						continue;
					}
					if (storageDef != null && storageDef.RequireSame)
					{
						JobComponent jobComponent = stockJobs[0].RequiredComponents[0];
						if (jobComponent.ItemID != itemID || jobComponent.MaterialID != item.Key)
						{
							continue;
						}
					}
				}
				foreach (Item item2 in item.Value)
				{
					if (item2.Claimed)
					{
						continue;
					}
					StockItemJob stockItemJob = FindStockJob(character, destination, item2);
					if (stockItemJob == null)
					{
						continue;
					}
					if (itemSettings.ConvertsToResourcePile(stockItemJob.ClaimedComponents[0].ItemID))
					{
						resourcePileJob = CreateStockResourcePileJob(character, stockItemJob, itemsByMaterial.Items, pulling: true);
						return true;
					}
					if (storageDef == null)
					{
						HashSet<string> transportContainers = itemSettings.TransportContainers;
						GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
						GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
						foreach (string item3 in transportContainers)
						{
							StorageDef storageDef2 = gameDefs.StorageDef(itemSettings.ItemIDToStorageID(item3));
							if (storageDef2.AllowedItems.IsItemAllowed(itemID) && IsItemAvailable(character.Position, item3, "MATERIALID_NONE"))
							{
								storageDef = storageDef2;
								itemDef = gameDefs.ItemDef(item3);
								break;
							}
						}
					}
					stockItemJob.Claim(character);
					stockJobs.Add(stockItemJob);
					if (storageDef == null)
					{
						return true;
					}
					if (itemDef != null && (float)stockJobs.Count >= itemDef.EffectAmount(ItemEffectType.Storage))
					{
						return true;
					}
					if (destination.HasRoom())
					{
						continue;
					}
					return true;
				}
			}
		}
		return false;
	}

	private ClearTileJob FindClearTileJob(Character character, IOrderedEnumerable<KeyValuePair<uint, Stockpile>> stockPiles)
	{
		StorageDef storageDef = null;
		ItemDef itemDef = null;
		List<StockItemJob> list = new List<StockItemJob>();
		Map map = GnomanEmpire.Instance.Map;
		List<Job> list2 = (from job in GnomanEmpire.Instance.Fortress.JobBoard.Jobs
			where job.Type == JobType.CleanFloor
			orderby Map.DistanceSquaredWithBias(character.Position, job.Position)
			select job).ToList();
		foreach (ClearTileJob item3 in list2)
		{
			if (item3.ChildJob != null)
			{
				if (item3.ChildJob.Claimed)
				{
					continue;
				}
				item3.ChildJob = null;
			}
			MapCell cell = map.GetCell(item3.Position);
			if (cell.Objects.Count == 0 || (cell.Objects.Count == 1 && cell.HasBlood()))
			{
				GnomanEmpire.Instance.Fortress.JobBoard.RemoveJob(item3);
			}
			else
			{
				if (!character.CanReach(item3.Position, adjacent: false))
				{
					continue;
				}
				foreach (GameEntity @object in cell.Objects)
				{
					if (!(@object is Item { Claimed: false } item))
					{
						continue;
					}
					if (list.Count > 0)
					{
						if (storageDef != null && !storageDef.AllowedItems.IsItemAllowed(item.ItemID))
						{
							continue;
						}
						if (storageDef != null && storageDef.RequireSame)
						{
							JobComponent jobComponent = list[0].RequiredComponents[0];
							if (jobComponent.ItemID != item.ItemID || jobComponent.MaterialID != item.MaterialID)
							{
								continue;
							}
						}
					}
					foreach (KeyValuePair<uint, Stockpile> stockPile in stockPiles)
					{
						Stockpile value = stockPile.Value;
						if (!value.HasRoom() || !value.IsMaterialAllowed(item.ItemID, item.MaterialID))
						{
							continue;
						}
						bool flag = item is ResourcePile;
						if (flag)
						{
							ResourcePile resourcePile = item as ResourcePile;
							if (resourcePile.ContainedResources.Count == 0 || !value.IsMaterialAllowed(resourcePile.ContainedResources[0].ItemID, resourcePile.ContainedResources[0].MaterialID))
							{
								continue;
							}
						}
						Item item2 = (flag ? (item as ResourcePile).ContainedResources[0] : item);
						StockItemJob stockItemJob = FindStockJob(character, value, item2);
						if (stockItemJob == null)
						{
							continue;
						}
						if (flag)
						{
							item3.ChildJob = CreateStockResourcePileJobFromCleanFloor(character, stockItemJob, cell.Objects);
							return item3;
						}
						if (storageDef == null)
						{
							ItemSettings itemSettings = GnomanEmpire.Instance.GameDefs.ItemSettings;
							HashSet<string> transportContainers = itemSettings.TransportContainers;
							GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
							GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
							foreach (string item4 in transportContainers)
							{
								StorageDef storageDef2 = gameDefs.StorageDef(itemSettings.ItemIDToStorageID(item4));
								if (storageDef2.AllowedItems.IsItemAllowed(item.ItemID) && IsItemAvailable(character.Position, item4, "MATERIALID_NONE"))
								{
									storageDef = storageDef2;
									itemDef = gameDefs.ItemDef(item4);
									break;
								}
							}
						}
						if (storageDef == null)
						{
							item3.ChildJob = stockItemJob;
							return item3;
						}
						stockItemJob.Claim(character);
						list.Add(stockItemJob);
						if (itemDef != null && (float)list.Count >= itemDef.EffectAmount(ItemEffectType.Storage))
						{
							StockMultiple childJob = CreateStockMultipleJob(list);
							item3.ChildJob = childJob;
							return item3;
						}
						break;
					}
				}
				if (list.Count > 0)
				{
					if (list.Count == 1)
					{
						item3.ChildJob = list[0];
						return item3;
					}
					StockMultiple childJob = CreateStockMultipleJob(list);
					item3.ChildJob = childJob;
					return item3;
				}
			}
		}
		return null;
	}

	private StockResourcePileJob CreateStockResourcePileJob(Character character, StockItemJob stockJob)
	{
		Item item = stockJob.ClaimedComponents[0];
		Dictionary<string, List<Item>> itemsByMaterial = UnstockedItemsByItemID(item.ItemID);
		return CreateStockResourcePileJob(character, stockJob, itemsByMaterial);
	}

	private StockResourcePileJob CreateStockResourcePileJobFromCleanFloor(Character character, StockItemJob stockJob, List<GameEntity> items)
	{
		string itemID = stockJob.ClaimedComponents[0].ItemID;
		List<Item> list = new List<Item>();
		foreach (GameEntity item in items)
		{
			if (!(item is ResourcePile resourcePile))
			{
				continue;
			}
			foreach (Item containedResource in resourcePile.ContainedResources)
			{
				if (containedResource.ItemID == itemID)
				{
					list.Add(containedResource);
				}
			}
		}
		return CreateStockResourcePileJob(character, stockJob, list);
	}

	private StockResourcePileJob CreateStockResourcePileJob(Character character, StockItemJob stockJob, Dictionary<string, List<Item>> itemsByMaterial, bool pulling = false)
	{
		return CreateStockResourcePileJob(character, stockJob, itemsByMaterial[stockJob.ClaimedComponents[0].MaterialID], pulling);
	}

	private StockResourcePileJob CreateStockResourcePileJob(Character character, StockItemJob stockJob, List<Item> items, bool pulling = false)
	{
		Vector3 guessedPos = stockJob.Position;
		Dictionary<int, StorageContainer> dictionary = new Dictionary<int, StorageContainer>();
		Dictionary<int, Vector3> dictionary2 = new Dictionary<int, Vector3>();
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		StorageContainer storageContainer = entityManager.Entity((stockJob.Data as StockItemJobData).ContainerGUID) as StorageContainer;
		Vector3 vector = stockJob.Position;
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(vector);
		Stockpile stockpile = GnomanEmpire.Instance.Map.GetCell(stockJob.Position).Designation as Stockpile;
		List<StockResourceJob> list = new List<StockResourceJob>();
		List<Item> list2 = new List<Item>();
		list2.Add(stockJob.ClaimedComponents[0]);
		List<Item> list3 = list2;
		if (storageContainer != null && storageContainer == list3[0].Parent)
		{
			list3[0].InStockpile = true;
			stockJob.Clear();
			return null;
		}
		stockJob.Clear();
		storageContainer?.ReserveSlot(list3[0]);
		IOrderedEnumerable<Item> orderedEnumerable = items.OrderBy((Item item) => Map.DistanceSquaredWithBias(guessedPos, item.Position));
		List<StockResourceJob> list4 = new List<StockResourceJob>();
		ItemSettings itemSettings = GnomanEmpire.Instance.GameDefs.ItemSettings;
		if (!(list3[0].Parent is StorageContainer storageContainer2) || (!itemSettings.IsTransportContainer(storageContainer2.ItemID) && !itemSettings.IsAmmoContainer(storageContainer2.ItemID)))
		{
			storageContainer?.CancelReservation();
			return null;
		}
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		ItemDef itemDef = gameDefs.ItemDef(storageContainer2.ItemID);
		int num = 0;
		foreach (Item item in orderedEnumerable)
		{
			if (!SanityCheckItem(item) || (item.InStockpile && !pulling) || item.Claimed || !character.CanReach(item.Position, adjacent: false) || list3.Contains(item))
			{
				continue;
			}
			if (storageContainer != null)
			{
				if (storageContainer.HasOpenSlot())
				{
					if ((float)(num + list3.Count) < itemDef.EffectAmount(ItemEffectType.Storage))
					{
						list3.Add(item);
						if (!storageContainer.ContainedResources.Contains(item))
						{
							storageContainer.ReserveSlot(item);
						}
						continue;
					}
					break;
				}
				StockResourceJob stockResourceJob = new StockResourceJob(vector, list3, storageContainer);
				stockResourceJob.Claim(character);
				list4.Add(stockResourceJob);
				if (storageContainer != null)
				{
					storageContainer.AddStockJob(stockResourceJob);
				}
				else
				{
					MapCell cell2 = GnomanEmpire.Instance.Map.GetCell(vector);
					cell2.ProposedJob = stockResourceJob;
				}
				num += list3.Count;
				list3.Clear();
				if ((float)num >= itemDef.EffectAmount(ItemEffectType.Storage))
				{
					vector = -Vector3.One;
					break;
				}
				vector = stockpile.OpenSpot(item.MaterialID, item.ItemID, out storageContainer);
				if (!(vector != -Vector3.One))
				{
					break;
				}
				list3.Add(item);
			}
			else
			{
				if (!((float)(num + list3.Count) < itemDef.EffectAmount(ItemEffectType.Storage)))
				{
					break;
				}
				list3.Add(item);
			}
		}
		if (vector != -Vector3.One)
		{
			StockResourceJob stockResourceJob = new StockResourceJob(vector, list3, (storageContainer == null) ? storageContainer2 : storageContainer);
			stockResourceJob.Claim(character);
			list4.Add(stockResourceJob);
			if (storageContainer != null)
			{
				storageContainer.AddStockJob(stockResourceJob);
			}
			else
			{
				MapCell cell2 = GnomanEmpire.Instance.Map.GetCell(vector);
				cell2.ProposedJob = stockResourceJob;
			}
		}
		return new StockResourcePileJob(stockJob.Position, list4);
	}

	private bool SanityCheckItem(Item item)
	{
		if (!item.IsValid())
		{
			return false;
		}
		if (!item.HasSpawned)
		{
			return false;
		}
		if (item.Parent == null)
		{
			MapCell cell = GnomanEmpire.Instance.Map.GetCell(item.Position);
			if (!cell.Objects.Contains(item))
			{
				return false;
			}
		}
		else if (item.Parent is ResourcePile)
		{
			StorageContainer storageContainer = item.Parent as StorageContainer;
			if (!storageContainer.ContainedResources.Contains(item))
			{
				return false;
			}
		}
		else if (item.Parent is Character)
		{
			Character character = item.Parent as Character;
			if (!character.HasItem(item))
			{
				return false;
			}
		}
		return true;
	}

	private StockMultiple CreateStockMultipleJob(List<StockItemJob> stockJobs)
	{
		if (stockJobs.Count <= 1)
		{
			return null;
		}
		return new StockMultiple(stockJobs[0].Position, stockJobs);
	}

	private StockItemJob FindStockJob(Character character, Stockpile stockpile, Item item)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		ItemSettings itemSettings = gameDefs.ItemSettings;
		if (item is StorageContainer storageContainer && itemSettings.IsStorage(storageContainer.ItemID) && !itemSettings.IsTransportContainer(storageContainer.ItemID))
		{
			if (!storageContainer.AllItemsAllowed(stockpile))
			{
				return null;
			}
			StorageDef storageDef = gameDefs.StorageDef(itemSettings.ItemIDToStorageID(item.ItemID));
			if (!storageDef.AllowedItems.AreAnyAllowed(stockpile.AllowedItems))
			{
				return null;
			}
		}
		StorageContainer storageContainer2 = null;
		Vector3 vector = stockpile.OpenSpot(item.MaterialID, item.ItemID, out storageContainer2);
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(vector);
		if (cell == null)
		{
			return null;
		}
		storageContainer2?.ReserveSlot(item);
		uint containerGUID = (uint)(((int?)storageContainer2?.ID) ?? (-1));
		StockItemJob stockItemJob = new StockItemJob(vector, item, new StockItemJobData(item.ID, containerGUID));
		if (character.CanReach(item.Position, adjacent: false) && stockItemJob.PathTo(character))
		{
			stockpile.AddJob(stockItemJob);
			if (storageContainer2 == null)
			{
				cell.ProposedJob = stockItemJob;
			}
			else
			{
				storageContainer2.AddStockJob(stockItemJob);
			}
			return stockItemJob;
		}
		stockItemJob.Clear();
		return null;
	}

	private StockItemJob FindStockJob(Character character, Stockpile stockpile, string itemID, string allowedMaterialID = "MATERIALID_NONE")
	{
		return FindStockJob(character, stockpile, itemID, stockpile.RandomPosition(), allowedMaterialID);
	}

	private StockItemJob FindStockJob(Character character, Stockpile stockpile, string itemID, Vector3 guessedPos, string allowedMaterialID = "MATERIALID_NONE")
	{
		if (stockpile.AllowedItems.IsItemAllowed(itemID))
		{
			Dictionary<string, List<Item>> dictionary = UnstockedItemsByItemID(itemID);
			if (dictionary == null)
			{
				return null;
			}
			Dictionary<string, StorageContainer> dictionary2 = new Dictionary<string, StorageContainer>();
			Dictionary<string, Vector3> dictionary3 = new Dictionary<string, Vector3>();
			StorageContainer storageContainer = null;
			MapCell mapCell = null;
			Vector3 vector = -Vector3.One;
			List<Item> list = new List<Item>();
			foreach (KeyValuePair<string, List<Item>> item in dictionary)
			{
				if (stockpile.IsMaterialAllowed(itemID, item.Key) && (!(allowedMaterialID != "MATERIALID_NONE") || !(allowedMaterialID != item.Key)))
				{
					StorageContainer storageContainer2 = null;
					Vector3 vector2 = stockpile.OpenSpot(item.Key, itemID, out storageContainer2);
					MapCell cell = GnomanEmpire.Instance.Map.GetCell(vector2);
					if (cell != null)
					{
						dictionary2[item.Key] = storageContainer2;
						dictionary3[item.Key] = vector2;
						storageContainer = storageContainer2;
						mapCell = cell;
						vector = vector2;
						list = list.Concat(item.Value).ToList();
					}
				}
			}
			IOrderedEnumerable<Item> orderedEnumerable = list.OrderBy((Item item) => Map.DistanceSquaredWithBias(guessedPos, item.Position));
			GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
			GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
			ItemSettings itemSettings = gameDefs.ItemSettings;
			foreach (Item item2 in orderedEnumerable)
			{
				if (item2.InStockpile || item2.Claimed)
				{
					continue;
				}
				if (item2 is StorageContainer storageContainer3 && itemSettings.IsStorage(storageContainer3.ItemID) && !itemSettings.IsTransportContainer(storageContainer3.ItemID))
				{
					if (!storageContainer3.AllItemsAllowed(stockpile))
					{
						continue;
					}
					StorageDef storageDef = gameDefs.StorageDef(itemSettings.ItemIDToStorageID(item2.ItemID));
					if (!storageDef.AllowedItems.AreAnyAllowed(stockpile.AllowedItems))
					{
						continue;
					}
				}
				storageContainer = dictionary2[item2.MaterialID];
				vector = dictionary3[item2.MaterialID];
				mapCell = GnomanEmpire.Instance.Map.GetCell(vector);
				storageContainer?.ReserveSlot(item2);
				uint containerGUID = (uint)(((int?)storageContainer?.ID) ?? (-1));
				StockItemJob stockItemJob = new StockItemJob(vector, item2, new StockItemJobData(item2.ID, containerGUID));
				if (character.CanReach(item2.Position, adjacent: false) && stockItemJob.PathTo(character))
				{
					stockpile.AddJob(stockItemJob);
					if (storageContainer == null)
					{
						mapCell.ProposedJob = stockItemJob;
					}
					else
					{
						storageContainer.AddStockJob(stockItemJob);
					}
					return stockItemJob;
				}
				stockItemJob.Clear();
			}
		}
		return null;
	}

	public List<Item> FindClosestItems(Vector3 pos, string itemID, uint quantity, string materialID, ItemQuality itemQuality = ItemQuality.Poor, bool atLeastQuality = true, bool prioritizeQuality = false, bool prioritizeValue = false, bool unstocked = false)
	{
		List<Item> result = new List<Item>();
		ItemsByQuality value;
		if (unstocked)
		{
			if (!mUnstockedItems.TryGetValue(itemID, out value))
			{
				return result;
			}
		}
		else if (!mItems.TryGetValue(itemID, out value))
		{
			return result;
		}
		ItemsByMaterial itemsByMaterial = value.ItemsOfQuality(itemQuality, atLeastQuality);
		if (itemsByMaterial == null)
		{
			return result;
		}
		return itemsByMaterial.FindClosestItems(pos, quantity, materialID, prioritizeQuality, prioritizeValue);
	}

	public Item FindClosestItem(Vector3 pos, string itemID, string materialID, ItemQuality itemQuality = ItemQuality.Poor, bool atLeastQuality = true, bool prioritizeQuality = false, bool prioritizeValue = false)
	{
		List<Item> list = FindClosestItems(pos, itemID, 1u, materialID, itemQuality, atLeastQuality, prioritizeQuality, prioritizeValue);
		if (list.Count > 0)
		{
			return list[0];
		}
		return null;
	}

	public int QuantityInStock(string itemID, string materialID)
	{
		if (!mItems.TryGetValue(itemID, out var value))
		{
			return 0;
		}
		return value.AllItems()?.QuantityInStock(materialID) ?? 0;
	}

	public int QuantityInStock(string itemID, string materialID, ItemQuality quality)
	{
		if (!mItems.TryGetValue(itemID, out var value))
		{
			return 0;
		}
		return value.ItemsOfQuality(quality, atLeastQuality: false)?.QuantityInStock(materialID) ?? 0;
	}

	public bool AreItemsAvailable(Vector3 pos, string itemID, uint quantity, string materialID, ItemQuality itemQuality = ItemQuality.Poor, bool atLeastQuality = true)
	{
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(pos);
		if (cell.NavGraphNode == null)
		{
			return false;
		}
		uint navGraphID = cell.NavGraphNode.NavGraphID;
		List<Item> list = new List<Item>();
		if (!mItems.TryGetValue(itemID, out var value))
		{
			return false;
		}
		return value.ItemsOfQuality(itemQuality, atLeastQuality)?.AreItemsAvailable(pos, quantity, materialID) ?? false;
	}

	public bool IsItemAvailable(Vector3 pos, string itemID, string materialID, ItemQuality itemQuality = ItemQuality.Poor, bool atLeastQuality = true)
	{
		return AreItemsAvailable(pos, itemID, 1u, materialID, itemQuality, atLeastQuality);
	}

	public ItemsByQuality ItemsByQuality(string itemID)
	{
		if (!mItems.TryGetValue(itemID, out var value))
		{
			return null;
		}
		return value;
	}

	public Dictionary<string, List<Item>> ItemsByItemID(string itemID)
	{
		if (!mItems.TryGetValue(itemID, out var value))
		{
			return null;
		}
		return value.AllItems()?.Items;
	}

	public Dictionary<string, List<Item>> UnstockedItemsByItemID(string itemID)
	{
		if (!mUnstockedItems.TryGetValue(itemID, out var value))
		{
			return null;
		}
		return value.AllItems()?.Items;
	}

	public void StockStateChanged(Item item)
	{
		if (item.InStockpile)
		{
			RemoveUnstockedItem(item);
		}
		else
		{
			AddUnstockedItem(item);
		}
	}

	public bool IsItemInStocks(Item item)
	{
		if (!mItems.TryGetValue(item.ItemID, out var value))
		{
			return false;
		}
		return value.AllItems()?.IsItemInStocks(item) ?? false;
	}

	public bool IsItemUnstocked(Item item)
	{
		if (!mUnstockedItems.TryGetValue(item.ItemID, out var value))
		{
			return false;
		}
		return value.AllItems()?.IsItemInStocks(item) ?? false;
	}

	public Stockpile Stockpile(uint id)
	{
		if (mStockpiles.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}
}
