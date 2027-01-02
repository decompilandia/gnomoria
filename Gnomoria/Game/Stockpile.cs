using System;
using System.Collections.Generic;
using System.IO;
using Game.GUI;
using Game.GUI.Controls;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class Stockpile : Designation
{
	private uint mID;

	private ItemGroup mAllowedItems;

	private Dictionary<string, HashSet<string>> mAllowedMaterials;

	private List<StorageContainer> mStorageContainers;

	private List<uint> mStorageContainerIDs;

	private Vector3 mOpenSlot;

	private int mPriority;

	private bool mSuspended;

	private int mTotalCells = 0;

	private List<StockItemJob> mStockJobs;

	private Dictionary<string, ItemsByQuality> mStockedItems;

	private Stockpile mInputPile;

	private Stockpile mOutputPile;

	private List<Stockpile> mReservePiles;

	private uint mInputPileID;

	private uint mOutputPileID;

	private List<uint> mReservePileIDs;

	private uint mThreshold;

	private bool mUnsuspendAtThreshold;

	public uint ID
	{
		get
		{
			return mID;
		}
		set
		{
			mID = value;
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

	public Dictionary<string, HashSet<string>> AllowedMaterials => mAllowedMaterials;

	public int Priority
	{
		get
		{
			return mPriority;
		}
		set
		{
			mPriority = value;
		}
	}

	public bool Suspended
	{
		get
		{
			return mSuspended;
		}
		set
		{
			Suspend(value);
		}
	}

	public int Size => mTotalCells;

	public Dictionary<string, ItemsByQuality> StockedItems => mStockedItems;

	public Stockpile InputPile
	{
		get
		{
			return mInputPile;
		}
		set
		{
			SetInputPile(value);
		}
	}

	public Stockpile OutputPile
	{
		get
		{
			return mOutputPile;
		}
		set
		{
			SetOutputPile(value);
		}
	}

	public List<Stockpile> ReservePiles => mReservePiles;

	public uint RestockThreshold
	{
		get
		{
			return mThreshold;
		}
		set
		{
			SetThreshold(value);
		}
	}

	public Stockpile(int level)
		: base(level)
	{
		mAltColor = new Color(0f, 0f, 0.75f, 0.25f);
		ItemSettings itemSettings = GnomanEmpire.Instance.GameDefs.ItemSettings;
		mAllowedItems = new ItemGroup();
		foreach (string key in itemSettings.StorageIDs.Keys)
		{
			if ((!itemSettings.IsTransportContainer(key) || itemSettings.IsResourcePile(key)) && !itemSettings.IsAmmoContainer(key))
			{
				mAllowedItems.AddItem(key);
			}
		}
		mAllowedMaterials = new Dictionary<string, HashSet<string>>();
		mStorageContainers = new List<StorageContainer>();
		mPriority = 5;
		mSuspended = false;
		mStockJobs = new List<StockItemJob>();
		mStockedItems = new Dictionary<string, ItemsByQuality>();
		mInputPile = null;
		mOutputPile = null;
		mReservePiles = new List<Stockpile>();
		mThreshold = 0u;
		mUnsuspendAtThreshold = false;
	}

	public Stockpile(BinaryReader reader)
		: base(reader)
	{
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
			int num = reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				mAllowedItems.AddItem(reader.ReadString());
			}
		}
		mOpenSlot = new Vector3(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());
		if (GnomanEmpire.Instance.LoadingSaveVersion < 61)
		{
			mAllowedItems.AddItem(ItemID.SilicaPile.ToString());
		}
		mStorageContainers = new List<StorageContainer>();
		mStorageContainerIDs = new List<uint>();
		mTotalCells = 0;
		mStockJobs = new List<StockItemJob>();
		mStockedItems = new Dictionary<string, ItemsByQuality>();
		Map map = GnomanEmpire.Instance.Map;
		foreach (Rectangle mArea in mAreas)
		{
			for (int j = mArea.Top; j <= mArea.Bottom; j++)
			{
				for (int k = mArea.Left; k <= mArea.Right; k++)
				{
					mTotalCells++;
					Vector3 pos = new Vector3(k, j, mLevel);
					MapCell cell = map.GetCell(pos);
					if (cell.ProposedJob is StockItemJob)
					{
						mStockJobs.Add(cell.ProposedJob as StockItemJob);
					}
					foreach (GameEntity @object in cell.Objects)
					{
						if (@object is StorageContainer)
						{
							mStorageContainers.Add(@object as StorageContainer);
						}
					}
					if (cell.EmbeddedWall is ConstructedContainer)
					{
						mStorageContainerIDs.Add(cell.EmbeddedWall.ID);
					}
				}
			}
		}
		mPriority = reader.ReadInt32();
		mSuspended = reader.ReadBoolean();
		if (GnomanEmpire.Instance.LoadingSaveVersion <= 2)
		{
			int num2 = reader.ReadInt32();
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 18)
		{
			int num = reader.ReadInt32();
			mAllowedMaterials = new Dictionary<string, HashSet<string>>(num);
			for (int i = 0; i < num; i++)
			{
				string key = ((GnomanEmpire.Instance.LoadingSaveVersion >= 74) ? reader.ReadString() : ((ItemID)reader.ReadInt32()).ToString());
				int num3 = reader.ReadInt32();
				HashSet<string> hashSet = new HashSet<string>();
				if (GnomanEmpire.Instance.LoadingSaveVersion < 75)
				{
					for (int l = 0; l < num3; l++)
					{
						hashSet.Add(((Material)reader.ReadInt32()).ToString());
					}
				}
				else
				{
					for (int l = 0; l < num3; l++)
					{
						hashSet.Add(reader.ReadString());
					}
				}
				mAllowedMaterials.Add(key, hashSet);
			}
		}
		else
		{
			mAllowedMaterials = new Dictionary<string, HashSet<string>>();
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 62)
		{
			mID = reader.ReadUInt32();
			mInputPileID = reader.ReadUInt32();
			mOutputPileID = reader.ReadUInt32();
			int num = reader.ReadInt32();
			mReservePileIDs = new List<uint>(num);
			for (int i = 0; i < num; i++)
			{
				mReservePileIDs.Add(reader.ReadUInt32());
			}
		}
		else
		{
			mInputPileID = uint.MaxValue;
			mOutputPileID = uint.MaxValue;
			mReservePileIDs = new List<uint>();
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 63)
		{
			mThreshold = reader.ReadUInt32();
			mUnsuspendAtThreshold = reader.ReadBoolean();
		}
		else
		{
			mThreshold = 0u;
			mUnsuspendAtThreshold = false;
		}
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mAllowedItems.AllowedItems.Count);
		foreach (string allowedItem in mAllowedItems.AllowedItems)
		{
			writer.Write(allowedItem);
		}
		writer.Write((int)mOpenSlot.X);
		writer.Write((int)mOpenSlot.Y);
		writer.Write((int)mOpenSlot.Z);
		writer.Write(mPriority);
		writer.Write(mSuspended);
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
		writer.Write(mID);
		if (mInputPile != null)
		{
			writer.Write(mInputPile.ID);
		}
		else
		{
			writer.Write(uint.MaxValue);
		}
		if (mOutputPile != null)
		{
			writer.Write(mOutputPile.ID);
		}
		else
		{
			writer.Write(uint.MaxValue);
		}
		writer.Write(mReservePiles.Count);
		foreach (Stockpile mReservePile in mReservePiles)
		{
			writer.Write(mReservePile.ID);
		}
		writer.Write(mThreshold);
		writer.Write(mUnsuspendAtThreshold);
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
		if (GnomanEmpire.Instance.LoadingSaveVersion <= 2)
		{
			foreach (StorageContainer mStorageContainer in mStorageContainers)
			{
				if (!(mStorageContainer is ResourcePile))
				{
					if (!Enum.TryParse<ItemID>(mStorageContainer.ItemID, out var result))
					{
						return;
					}
					string text = "CONSTRUCTIONID_NONE";
					switch (result)
					{
					case ItemID.Crate:
						text = ConstructionID.Crate.ToString();
						break;
					case ItemID.Barrel:
						text = ConstructionID.Barrel.ToString();
						break;
					case ItemID.Bag:
						text = ConstructionID.Bag.ToString();
						break;
					}
					if (!(text == "CONSTRUCTIONID_NONE"))
					{
						MapCell cell = GnomanEmpire.Instance.Map.GetCell(mStorageContainer.Position);
						cell.RemoveObject(mStorageContainer);
						GnomanEmpire.Instance.Fortress.RemoveItem(mStorageContainer);
						List<Item> list = new List<Item>();
						list.Add(mStorageContainer);
						ConstructedContainer gameEnt = new ConstructedContainer(mStorageContainer.Position, text, list);
						GnomanEmpire.Instance.EntityManager.SpawnEntity(gameEnt);
					}
				}
			}
		}
		StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
		ItemSettings itemSettings = GnomanEmpire.Instance.GameDefs.ItemSettings;
		int num = 0;
		while (num < mStorageContainers.Count)
		{
			StorageContainer current = mStorageContainers[num];
			if (!itemSettings.IsStorage(current.ItemID))
			{
				mStorageContainers.RemoveAt(num);
			}
			else
			{
				num++;
			}
		}
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		foreach (uint mStorageContainerID in mStorageContainerIDs)
		{
			if (entityManager.Entity(mStorageContainerID) is ConstructedContainer constructedContainer)
			{
				mStorageContainers.Add(constructedContainer.Container);
			}
		}
		mStorageContainerIDs = null;
		foreach (StorageContainer mStorageContainer2 in mStorageContainers)
		{
			foreach (Item containedResource in mStorageContainer2.ContainedResources)
			{
				if (containedResource.InStockpile)
				{
					StockStateChanged(containedResource);
				}
			}
		}
		Map map = GnomanEmpire.Instance.Map;
		foreach (Rectangle mArea in mAreas)
		{
			for (int i = mArea.Top; i <= mArea.Bottom; i++)
			{
				for (int j = mArea.Left; j <= mArea.Right; j++)
				{
					Vector3 pos = new Vector3(j, i, mLevel);
					MapCell cell = map.GetCell(pos);
					foreach (GameEntity @object in cell.Objects)
					{
						if (@object is Item { InStockpile: not false } item)
						{
							StockStateChanged(item);
						}
					}
				}
			}
		}
		if (mInputPileID != uint.MaxValue)
		{
			mInputPile = stockManager.Stockpile(mInputPileID);
		}
		if (mOutputPileID != uint.MaxValue)
		{
			mOutputPile = stockManager.Stockpile(mOutputPileID);
		}
		mReservePiles = new List<Stockpile>(mReservePileIDs.Count);
		foreach (uint mReservePileID in mReservePileIDs)
		{
			mReservePiles.Add(stockManager.Stockpile(mReservePileID));
		}
		mReservePileIDs = null;
	}

	protected override bool ShouldDraw()
	{
		return mMouseHovered || GnomanEmpire.Instance.Region.TileSelectionManager.NextJob == JobType.CreateStockpile || GnomanEmpire.Instance.Settings.ShowStockpiles;
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 pos, float visibility)
	{
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(pos);
		if (mSuspended)
		{
			base.Draw(spriteBatch, pos, new Color(0.75f, 0f, 0f, 0.25f), visibility);
		}
		else
		{
			base.Draw(spriteBatch, pos, visibility);
		}
	}

	public override void Remove()
	{
		base.Remove();
		ClearPiles();
	}

	public override void RemoveFromManager()
	{
		GnomanEmpire.Instance.Fortress.StockManager.RemoveStockpile(this);
	}

	protected override void FinishedDividingAreas()
	{
		mTotalCells = 0;
		foreach (Rectangle mArea in mAreas)
		{
			mTotalCells += (mArea.Width + 1) * (mArea.Height + 1);
		}
		if (mAreas.Count > 0)
		{
			mOpenSlot = new Vector3(mAreas[0].X, mAreas[0].Y, mLevel);
		}
	}

	protected override void AddingCell(MapCell cell)
	{
		GameEntity[] array = new GameEntity[cell.Objects.Count];
		cell.Objects.CopyTo(array);
		GameEntity[] array2 = array;
		foreach (GameEntity gameEntity in array2)
		{
			if (!(gameEntity is Item item) || !IsMaterialAllowed(item.ItemID, item.MaterialID) || item.InStockpile)
			{
				continue;
			}
			if (item is ResourcePile)
			{
				ResourcePile resourcePile = item as ResourcePile;
				if (resourcePile.ContainedResources.Count > 0 && !IsMaterialAllowed(resourcePile.ContainedResources[0].ItemID, resourcePile.ContainedResources[0].MaterialID))
				{
					continue;
				}
			}
			AddItem(item);
			if (!CheckForNewContainers(item))
			{
				item.InStockpile = true;
			}
		}
	}

	protected override void RemovingCell(MapCell cell)
	{
		foreach (GameEntity @object in cell.Objects)
		{
			if (@object is Item item)
			{
				item.InStockpile = false;
			}
			if (!(@object is StorageContainer storageContainer))
			{
				continue;
			}
			mStorageContainers.Remove(storageContainer);
			storageContainer.ClearJobs();
			foreach (Item containedResource in storageContainer.ContainedResources)
			{
				containedResource.InStockpile = false;
			}
		}
		if (cell.EmbeddedWall is ConstructedContainer)
		{
			ConstructedContainer constructedContainer = cell.EmbeddedWall as ConstructedContainer;
			mStorageContainers.Remove(constructedContainer.Container);
			constructedContainer.Deconstruct();
		}
		if (cell.ProposedJob != null)
		{
			cell.ProposedJob.RemoveJob();
		}
	}

	protected override string GenerateName()
	{
		return "Stockpile";
	}

	protected override bool CanDesignateCell(MapCell cell, Vector3 pos)
	{
		return GnomanEmpire.Instance.Map.IsWalkable(pos) && !cell.HasWall() && !cell.HasRamp() && cell.ProposedJob == null && !cell.HasDesignation();
	}

	public bool HasRoom()
	{
		if (mSuspended)
		{
			return false;
		}
		foreach (StorageContainer mStorageContainer in mStorageContainers)
		{
			if (mStorageContainer.HasOpenSlot())
			{
				return true;
			}
		}
		return HasOpenSpot();
	}

	private int CountContainers()
	{
		ItemSettings itemSettings = GnomanEmpire.Instance.GameDefs.ItemSettings;
		int num = 0;
		foreach (StorageContainer mStorageContainer in mStorageContainers)
		{
			if (!itemSettings.IsResourcePile(mStorageContainer.ItemID))
			{
				num++;
			}
		}
		foreach (StockItemJob mStockJob in mStockJobs)
		{
			if (mStockJob.ClaimedComponents.Count != 0 && mStockJob.ClaimedComponents[0] is StorageContainer && !itemSettings.IsResourcePile(mStockJob.ClaimedComponents[0].ItemID))
			{
				num++;
			}
		}
		return num;
	}

	public int CountConstructedContainers()
	{
		int num = 0;
		ItemSettings itemSettings = GnomanEmpire.Instance.GameDefs.ItemSettings;
		foreach (StorageContainer mStorageContainer in mStorageContainers)
		{
			if (!itemSettings.IsResourcePile(mStorageContainer.ItemID))
			{
				num++;
			}
		}
		return num;
	}

	public bool HasOpenSpot()
	{
		Map map = GnomanEmpire.Instance.Map;
		foreach (Rectangle mArea in mAreas)
		{
			for (int i = mArea.Top; i <= mArea.Bottom; i++)
			{
				for (int j = mArea.Left; j <= mArea.Right; j++)
				{
					Vector3 pos = new Vector3(j, i, mLevel);
					MapCell cell = map.GetCell(pos);
					if (cell.Objects.Count == 0 && cell.ProposedJob == null && cell.EmbeddedWall == null)
					{
						mOpenSlot = pos;
						return true;
					}
				}
			}
		}
		return false;
	}

	public bool FindOpenContainer(string materialID, string itemID, out StorageContainer openContainer)
	{
		openContainer = null;
		if (GnomanEmpire.Instance.GameDefs.ItemSettings.ItemIDToStorageID(itemID) != "STORAGEID_NONE")
		{
			return false;
		}
		foreach (StorageContainer mStorageContainer in mStorageContainers)
		{
			if (!mStorageContainer.CanContain(materialID, itemID))
			{
				continue;
			}
			if (mStorageContainer is ResourcePile)
			{
				bool flag = true;
				foreach (Item containedResource in mStorageContainer.ContainedResources)
				{
					if (!containedResource.Claimed)
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					continue;
				}
			}
			openContainer = mStorageContainer;
			return true;
		}
		return false;
	}

	public bool FindOpenContainer(Item item, out StorageContainer openContainer)
	{
		openContainer = null;
		if (item is StorageContainer)
		{
			return false;
		}
		foreach (StorageContainer mStorageContainer in mStorageContainers)
		{
			if (mStorageContainer.CanContain(item))
			{
				openContainer = mStorageContainer;
				return true;
			}
		}
		return false;
	}

	public Vector3 OpenSpot(string materialID, string itemID, out StorageContainer storageContainer)
	{
		storageContainer = null;
		if (FindOpenContainer(materialID, itemID, out storageContainer))
		{
			return storageContainer.Position;
		}
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(mOpenSlot);
		if (cell.Objects.Count == 0 && cell.ProposedJob == null)
		{
			return mOpenSlot;
		}
		if (HasOpenSpot())
		{
			return mOpenSlot;
		}
		return -Vector3.One;
	}

	public Vector3 OpenSpot(Item item, out StorageContainer storageContainer)
	{
		storageContainer = null;
		if (FindOpenContainer(item, out storageContainer))
		{
			return storageContainer.Position;
		}
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(mOpenSlot);
		if (cell.Objects.Count == 0 && cell.ProposedJob == null)
		{
			return mOpenSlot;
		}
		if (HasOpenSpot())
		{
			return mOpenSlot;
		}
		return -Vector3.One;
	}

	public float Distance(Vector3 pos)
	{
		Vector3 b = FindClosestOpenSpace(pos);
		if (b.X > -1f)
		{
			return Map.DistanceSquaredWithBias(pos, b);
		}
		return float.MaxValue;
	}

	public Vector3 FindClosestOpenSpace(Vector3 pos)
	{
		Map map = GnomanEmpire.Instance.Map;
		float num = float.MaxValue;
		Vector3 result = new Vector3(-1f, -1f, -1f);
		foreach (Rectangle mArea in mAreas)
		{
			for (int i = mArea.Top; i <= mArea.Bottom; i++)
			{
				for (int j = mArea.Left; j <= mArea.Right; j++)
				{
					MapCell cell = map.GetCell(mLevel, i, j);
					if (cell.Objects.Count <= 0)
					{
						Vector3 vector = new Vector3(j, i, mLevel);
						float num2 = Map.DistanceSquaredWithBias(pos, vector);
						if (num2 < num)
						{
							num = num2;
							result = vector;
						}
					}
				}
			}
		}
		return result;
	}

	public override void ShowUI()
	{
#if ANDROID
		if (Game.GUI.Mobile.MobileUI.Instance != null)
		{
			Game.GUI.Mobile.MobileUI.Instance.OpenDesignation(this);
			return;
		}
#endif
		StockpileUI stockpileUI = new StockpileUI(GnomanEmpire.Instance.GuiManager.Manager, this);
		stockpileUI.Closing += Closing;
		mMouseHovered = true;
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(stockpileUI);
	}

	private void Closing(object sender, WindowClosingEventArgs eventArgs)
	{
		mMouseHovered = false;
	}

	public void AddAllowedItems()
	{
		Dictionary<string, ItemsByQuality> dictionary = new Dictionary<string, ItemsByQuality>();
		foreach (StorageContainer mStorageContainer in mStorageContainers)
		{
			foreach (Item containedResource in mStorageContainer.ContainedResources)
			{
				if (!dictionary.TryGetValue(containedResource.ItemID, out var value))
				{
					value = new ItemsByQuality();
					dictionary.Add(containedResource.ItemID, value);
				}
				value.AddItem(containedResource);
			}
			if (mStorageContainer.InStockpile && mStorageContainer is ResourcePile)
			{
				continue;
			}
			foreach (Item containedResource2 in mStorageContainer.ContainedResources)
			{
				if (IsMaterialAllowed(containedResource2.ItemID, containedResource2.MaterialID) && !containedResource2.InStockpile)
				{
					containedResource2.InStockpile = true;
				}
			}
		}
		Map map = GnomanEmpire.Instance.Map;
		foreach (Rectangle mArea in mAreas)
		{
			for (int i = mArea.Top; i <= mArea.Bottom; i++)
			{
				for (int j = mArea.Left; j <= mArea.Right; j++)
				{
					AddingCell(map.GetCell(mLevel, i, j));
				}
			}
		}
	}

	public void RemoveDisallowedItems()
	{
		foreach (StorageContainer mStorageContainer in mStorageContainers)
		{
			if (mStorageContainer is ResourcePile)
			{
				ResourcePile resourcePile = mStorageContainer as ResourcePile;
				if (resourcePile.InStockpile && resourcePile.ContainedResources.Count > 0 && !IsMaterialAllowed(resourcePile.ContainedResources[0].ItemID, resourcePile.ContainedResources[0].MaterialID))
				{
					resourcePile.InStockpile = false;
					continue;
				}
			}
			foreach (Item containedResource in mStorageContainer.ContainedResources)
			{
				if (!IsMaterialAllowed(containedResource.ItemID, containedResource.MaterialID) && containedResource.InStockpile)
				{
					containedResource.InStockpile = false;
				}
			}
		}
		Map map = GnomanEmpire.Instance.Map;
		foreach (Rectangle mArea in mAreas)
		{
			for (int i = mArea.Top; i <= mArea.Bottom; i++)
			{
				for (int j = mArea.Left; j <= mArea.Right; j++)
				{
					MapCell cell = map.GetCell(mLevel, i, j);
					if (cell.ProposedJob != null && cell.ProposedJob is StockItemJob stockItemJob)
					{
						if (stockItemJob.ClaimedComponents.Count == 0)
						{
							stockItemJob.RemoveJob();
						}
						else
						{
							Item item = stockItemJob.ClaimedComponents[0];
							if (item is StorageContainer storageContainer)
							{
								foreach (Item containedResource2 in storageContainer.ContainedResources)
								{
									if (!IsMaterialAllowed(containedResource2.ItemID, containedResource2.MaterialID))
									{
										stockItemJob.RemoveJob();
										break;
									}
								}
							}
							else if (!IsMaterialAllowed(item.ItemID, item.MaterialID))
							{
								stockItemJob.RemoveJob();
							}
						}
					}
					foreach (GameEntity @object in cell.Objects)
					{
						if (@object is Item item2 && !IsMaterialAllowed(item2.ItemID, item2.MaterialID) && item2.InStockpile)
						{
							item2.InStockpile = false;
						}
					}
				}
			}
		}
	}

	public void AddItem(Item item)
	{
		ItemSettings itemSettings = GnomanEmpire.Instance.GameDefs.ItemSettings;
		if (item is StorageContainer storageContainer && itemSettings.IsStorage(storageContainer.ItemID) && (!itemSettings.IsTransportContainer(storageContainer.ItemID) || itemSettings.IsResourcePile(storageContainer.ItemID)))
		{
			mStorageContainers.Add(storageContainer);
			foreach (Item containedResource in storageContainer.ContainedResources)
			{
				if (IsMaterialAllowed(containedResource.ItemID, containedResource.MaterialID))
				{
					containedResource.InStockpile = true;
				}
			}
			RestockItems(storageContainer);
			RedirectStockJobsToContainer(storageContainer);
			return;
		}
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		if (GnomanEmpire.Instance.GameDefs.ItemSettings.ConvertsToResourcePile(item.ItemID))
		{
			if (!CheckForNewContainers(item))
			{
				ResourcePile resourcePile = new ResourcePile(item.Position, item);
				resourcePile.InStockpile = true;
				entityManager.SpawnEntityImmediate(resourcePile);
				GnomanEmpire.Instance.Fortress.AddItem(resourcePile);
				mStorageContainers.Add(resourcePile);
				RestockItems(resourcePile);
				RedirectStockJobsToContainer(resourcePile);
			}
		}
		else
		{
			CheckForNewContainers(item);
		}
	}

	private void AddStockedItem(Item item)
	{
		if (!item.InStockpile)
		{
			return;
		}
		if (!mStockedItems.TryGetValue(item.ItemID, out var value))
		{
			value = new ItemsByQuality();
			mStockedItems.Add(item.ItemID, value);
		}
		value.AddItem(item);
		if (mThreshold != 0)
		{
			int num = CountStocked();
			if (num == CountPotential())
			{
				Suspend(suspend: true);
				mUnsuspendAtThreshold = true;
			}
		}
	}

	private void RedirectStockJobsToContainer(StorageContainer container)
	{
		foreach (StockItemJob mStockJob in mStockJobs)
		{
			if (mStockJob.ClaimedBy == null || !mStockJob.ClaimedBy.CanReach(container.Position, adjacent: false) || !(mStockJob.Data is StockItemJobData { ContainerGUID: uint.MaxValue }) || mStockJob.ClaimedComponents.Count == 0)
			{
				continue;
			}
			Item item = mStockJob.ClaimedComponents[0];
			if (container.CanContain(item))
			{
				MapCell cell = GnomanEmpire.Instance.Map.GetCell(mStockJob.Position);
				if (cell.ProposedJob == mStockJob)
				{
					cell.ProposedJob = null;
				}
				mStockJob.RedirectPosition(container.Position);
				container.ReserveSlot(item);
				container.AddStockJob(mStockJob);
				mStockJob.Data = new StockItemJobData(item.ID, container.ID);
			}
		}
	}

	public void RemoveItem(Item item)
	{
		if (item is StorageContainer item2)
		{
			mStorageContainers.Remove(item2);
		}
	}

	private void RemoveStockedItem(Item item)
	{
		if (item.InStockpile || !mStockedItems.TryGetValue(item.ItemID, out var value))
		{
			return;
		}
		value.RemoveItem(item);
		if (item is StorageContainer)
		{
			StorageContainer storageContainer = item as StorageContainer;
			foreach (Item containedResource in storageContainer.ContainedResources)
			{
				containedResource.InStockpile = false;
			}
		}
		if (mThreshold != 0 && mUnsuspendAtThreshold)
		{
			int num = CountPotential() - CountStocked();
			if (num >= mThreshold)
			{
				Suspend(suspend: false);
			}
		}
	}

	private void RestockItems(StorageContainer container)
	{
		Map map = GnomanEmpire.Instance.Map;
		foreach (Rectangle mArea in mAreas)
		{
			for (int i = mArea.Top; i <= mArea.Bottom; i++)
			{
				for (int j = mArea.Left; j <= mArea.Right; j++)
				{
					MapCell cell = map.GetCell(mLevel, i, j);
					foreach (GameEntity @object in cell.Objects)
					{
						if (!@object.IsValid() || !(@object is Item item) || item == container)
						{
							continue;
						}
						if (container.CanContain(item))
						{
							item.InStockpile = false;
						}
						else
						{
							if (!(item is ResourcePile) || !(container is ResourcePile))
							{
								continue;
							}
							ResourcePile resourcePile = item as ResourcePile;
							ResourcePile resourcePile2 = container as ResourcePile;
							if (resourcePile2.ContainedResources.Count == 0 || !resourcePile.CanContain(resourcePile2.ContainedResources[0]))
							{
								continue;
							}
							int num = (int)resourcePile.EffectAmount(ItemEffectType.Storage);
							int num2 = num - resourcePile.ContainedResources.Count;
							int num3 = 0;
							foreach (Item containedResource in resourcePile2.ContainedResources)
							{
								if (containedResource.InStockpile)
								{
									containedResource.InStockpile = false;
									if (++num3 >= num2)
									{
										break;
									}
								}
							}
							if (num3 < num2)
							{
								resourcePile2.InStockpile = false;
								return;
							}
						}
					}
				}
			}
		}
	}

	public bool CheckForNewContainers(Item item)
	{
		foreach (StorageContainer mStorageContainer in mStorageContainers)
		{
			if (mStorageContainer.CanContain(item))
			{
				item.InStockpile = false;
				return true;
			}
		}
		return false;
	}

	private void Suspend(bool suspend)
	{
		if (suspend && !mSuspended)
		{
			int loopGuard = 0;
			while (mStockJobs.Count > 0)
			{
				if (++loopGuard > 4096)
				{
					FreezeWatchdog.BoundHit("Stockpile.Suspend", loopGuard, "remaining=" + mStockJobs.Count);
					mStockJobs.Clear();
					break;
				}
				int before = mStockJobs.Count;
				StockItemJob job = mStockJobs[0];
				job.RemoveJob();
				if (mStockJobs.Count >= before && mStockJobs.Count > 0 && mStockJobs[0] == job)
				{
					mStockJobs.RemoveAt(0);
				}
			}
		}
		mSuspended = suspend;
		if (!mSuspended)
		{
			mUnsuspendAtThreshold = false;
		}
	}

	public void AddJob(StockItemJob job)
	{
		mStockJobs.Add(job);
	}

	public void RemoveJob(StockItemJob job)
	{
		mStockJobs.Remove(job);
	}

	public void AddAllowedItem(string itemID)
	{
		if (!mAllowedItems.IsItemAllowed(itemID))
		{
			mAllowedItems.AddItem(itemID);
		}
	}

	public void RemoveAllowedItem(string itemID)
	{
		if (mAllowedItems.IsItemAllowed(itemID))
		{
			mAllowedItems.RemoveItem(itemID);
			mAllowedMaterials.Remove(itemID);
		}
	}

	public bool IsMaterialAllowed(string itemID, string materialID)
	{
		if (!mAllowedItems.IsItemAllowed(itemID))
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

	public void AddAllowedMaterial(string itemID, string materialID)
	{
		AddAllowedItem(itemID);
		if (mAllowedMaterials.TryGetValue(itemID, out var value))
		{
			value.Add(materialID);
			return;
		}
		value = new HashSet<string>();
		value.Add(materialID);
		mAllowedMaterials.Add(itemID, value);
	}

	public void RemoveAllowedMaterial(string itemID, string materialID)
	{
		if (mAllowedMaterials.TryGetValue(itemID, out var value))
		{
			value.Remove(materialID);
			return;
		}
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

	public void StockStateChanged(Item item)
	{
		if (item.InStockpile)
		{
			AddStockedItem(item);
		}
		else
		{
			RemoveStockedItem(item);
		}
	}

	public Dictionary<string, List<Item>> ItemsByItemID(string itemID)
	{
		if (!mStockedItems.TryGetValue(itemID, out var value))
		{
			return null;
		}
		return value.AllItems()?.Items;
	}

	private void SetInputPile(Stockpile stockpile)
	{
		mInputPile = stockpile;
	}

	private void SetOutputPile(Stockpile stockpile)
	{
		if (mOutputPile != null)
		{
			mOutputPile.RemoveReserve(this);
		}
		mOutputPile = stockpile;
		if (mOutputPile != null)
		{
			mOutputPile.AddReserve(this);
		}
	}

	private void RemoveReserve(Stockpile stockpile)
	{
		if (mReservePiles.Remove(stockpile))
		{
			stockpile.SetOutputPile(null);
		}
	}

	private void AddReserve(Stockpile stockpile)
	{
		mReservePiles.Add(stockpile);
	}

	private void ClearPiles()
	{
		SetInputPile(null);
		SetOutputPile(null);
		int loopGuard = 0;
		while (mReservePiles.Count > 0)
		{
			if (++loopGuard > 4096)
			{
				FreezeWatchdog.BoundHit("Stockpile.ClearPiles", loopGuard, "remaining=" + mReservePiles.Count);
				mReservePiles.Clear();
				break;
			}
			int before = mReservePiles.Count;
			Stockpile last = mReservePiles[mReservePiles.Count - 1];
			RemoveReserve(last);
			if (mReservePiles.Count >= before && mReservePiles.Count > 0 && mReservePiles[mReservePiles.Count - 1] == last)
			{
				mReservePiles.RemoveAt(mReservePiles.Count - 1);
			}
		}
	}

	private void SetThreshold(uint threshold)
	{
		mThreshold = threshold;
		if (!mSuspended || !mUnsuspendAtThreshold)
		{
			return;
		}
		if (mThreshold == 0)
		{
			Suspend(suspend: false);
			return;
		}
		int num = CountPotential() - CountStocked();
		if (num >= mThreshold)
		{
			Suspend(suspend: false);
		}
	}

	private int CountStocked()
	{
		int num = 0;
		foreach (KeyValuePair<string, ItemsByQuality> mStockedItem in mStockedItems)
		{
			num += mStockedItem.Value.QuantityInStock(ItemQuality.Any, "MATERIALID_NONE");
		}
		return num;
	}

	public int CountPotential()
	{
		int num = 0;
		foreach (StorageContainer mStorageContainer in mStorageContainers)
		{
			num += (int)mStorageContainer.EffectAmount(ItemEffectType.Storage) - 1;
		}
		return num + mTotalCells;
	}
}
