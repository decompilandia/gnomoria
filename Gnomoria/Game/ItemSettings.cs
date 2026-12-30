using System.Collections.Generic;
using System.IO;
using System.Text;
using GameLibrary;

namespace Game;

public class ItemSettings
{
	private HashSet<string> mFoodIDs;

	private HashSet<string> mDrinkIDs;

	private HashSet<string> mTransportContainerIDs;

	private Dictionary<string, WornEquipmentDef> mWornEquipmentIDs;

	private HashSet<string> mFurnitureIDs;

	private Dictionary<string, ToolSettings> mTools;

	private HashSet<string> mWeaponIDs;

	private HashSet<string> mArmorIDs;

	private HashSet<string> mPileIDs;

	private Dictionary<string, string> mItemIDToPileItemIDs;

	private Dictionary<string, string> mItemIDToStorageIDs;

	private Dictionary<MaterialType, string> mMaterialTypeToItemID;

	private Dictionary<string, string> mItemIDToAmmoID;

	private Dictionary<string, List<string>> mAmmoContainersByAmmoItemID;

	private HashSet<string> mAmmoContainers;

	private Dictionary<string, string> mBodyPartIDToItemID;

	private Dictionary<string, string> mItemIDToArtificialLimbBodyPartID;

	private List<string> mArtificialLimbMaterialIDs;

	private string mCorpseItemID;

	private string mLimbItemID;

	private WeaponDef mDefaultWeapon;

	public HashSet<string> Food => mFoodIDs;

	public HashSet<string> Drinks => mDrinkIDs;

	public HashSet<string> TransportContainers => mTransportContainerIDs;

	public Dictionary<string, WornEquipmentDef> WornEquipment => mWornEquipmentIDs;

	public HashSet<string> Furniture => mFurnitureIDs;

	public HashSet<string> Weapons => mWeaponIDs;

	public HashSet<string> Armor => mArmorIDs;

	public Dictionary<string, string> StorageIDs => mItemIDToStorageIDs;

	public List<string> ArtificialLimbMaterialIDs => mArtificialLimbMaterialIDs;

	public string CorpseItemID => mCorpseItemID;

	public string LimbItemID => mLimbItemID;

	public WeaponDef DefaultWeapon => mDefaultWeapon;

	public void ReadDefsVanilla(string path)
	{
		ReadDefs(GnomanEmpire.Instance.Content.Load<GameLibrary.ItemSettings>(path));
	}

	public void ReadDefsMod(string path)
	{
		ReadDefs(GameLibrary.ItemSettings.ParseXML(path));
	}

	public void AddDefsMod(string path, StringBuilder log)
	{
		if (File.Exists(path))
		{
			log.AppendLine($"Reading {path}");
			AddDefs(GameLibrary.ItemSettings.ParseXML(path));
		}
	}

	private void ReadDefs(GameLibrary.ItemSettings itemSettings)
	{
		mFoodIDs = new HashSet<string>();
		mDrinkIDs = new HashSet<string>();
		Dictionary<string, ItemDef> itemDefs = GnomanEmpire.Instance.GameDefs.ItemDefs;
		foreach (KeyValuePair<string, ItemDef> item in itemDefs)
		{
			if (item.Value.HasEffect(ItemEffectType.Food))
			{
				mFoodIDs.Add(item.Key);
			}
			if (item.Value.HasEffect(ItemEffectType.Drink))
			{
				mDrinkIDs.Add(item.Key);
			}
		}
		mTransportContainerIDs = new HashSet<string>(itemSettings.TransportContainers);
		mWornEquipmentIDs = new Dictionary<string, WornEquipmentDef>();
		foreach (WornEquipmentDef item2 in itemSettings.WornEquipment)
		{
			if (!mWornEquipmentIDs.ContainsKey(item2.ItemID))
			{
				mWornEquipmentIDs.Add(item2.ItemID, item2);
			}
		}
		mFurnitureIDs = new HashSet<string>(itemSettings.Furniture);
		mTools = new Dictionary<string, ToolSettings>();
		foreach (ToolSettings tool in itemSettings.Tools)
		{
			if (!mTools.ContainsKey(tool.ItemID))
			{
				mTools.Add(tool.ItemID, tool);
			}
		}
		mWeaponIDs = new HashSet<string>(itemSettings.Weapons);
		mArmorIDs = new HashSet<string>(itemSettings.Armor);
		mItemIDToPileItemIDs = new Dictionary<string, string>(itemSettings.ItemIDToPileItemID);
		mPileIDs = new HashSet<string>();
		foreach (KeyValuePair<string, string> mItemIDToPileItemID in mItemIDToPileItemIDs)
		{
			mPileIDs.Add(mItemIDToPileItemID.Value);
		}
		mItemIDToStorageIDs = new Dictionary<string, string>(itemSettings.ItemIDToStorageID);
		mMaterialTypeToItemID = new Dictionary<MaterialType, string>(itemSettings.MaterialTypeToItemID);
		mItemIDToAmmoID = new Dictionary<string, string>(itemSettings.ItemIDToAmmoID);
		mAmmoContainersByAmmoItemID = new Dictionary<string, List<string>>(itemSettings.AmmoContainersByAmmoItemID);
		mAmmoContainers = new HashSet<string>();
		foreach (KeyValuePair<string, List<string>> item3 in mAmmoContainersByAmmoItemID)
		{
			foreach (string item4 in item3.Value)
			{
				mAmmoContainers.Add(item4);
			}
		}
		mItemIDToArtificialLimbBodyPartID = new Dictionary<string, string>(itemSettings.ItemIDToArtificialLimbBodyPartID);
		mArtificialLimbMaterialIDs = new List<string>(itemSettings.ArtificialLimbMaterialIDs);
		mBodyPartIDToItemID = new Dictionary<string, string>(itemSettings.BodyPartIDToItemID);
		mCorpseItemID = itemSettings.CorpseItemID;
		mLimbItemID = itemSettings.LimbItemID;
		mDefaultWeapon = itemSettings.DefaultWeapon;
	}

	private void AddDefs(GameLibrary.ItemSettings itemSettings)
	{
		foreach (string transportContainer in itemSettings.TransportContainers)
		{
			mTransportContainerIDs.Add(transportContainer);
		}
		foreach (WornEquipmentDef item in itemSettings.WornEquipment)
		{
			if (!mWornEquipmentIDs.ContainsKey(item.ItemID))
			{
				mWornEquipmentIDs.Add(item.ItemID, item);
			}
		}
		foreach (string item2 in itemSettings.Furniture)
		{
			mFurnitureIDs.Add(item2);
		}
		foreach (ToolSettings tool in itemSettings.Tools)
		{
			if (!mTools.ContainsKey(tool.ItemID))
			{
				mTools.Add(tool.ItemID, tool);
			}
		}
		foreach (string weapon in itemSettings.Weapons)
		{
			mWeaponIDs.Add(weapon);
		}
		foreach (string item3 in itemSettings.Armor)
		{
			mArmorIDs.Add(item3);
		}
		foreach (KeyValuePair<string, string> item4 in itemSettings.ItemIDToPileItemID)
		{
			if (!mItemIDToPileItemIDs.ContainsKey(item4.Key))
			{
				mItemIDToPileItemIDs.Add(item4.Key, item4.Value);
				mPileIDs.Add(item4.Value);
			}
		}
		foreach (KeyValuePair<string, string> item5 in itemSettings.ItemIDToStorageID)
		{
			if (!mItemIDToStorageIDs.ContainsKey(item5.Key))
			{
				mItemIDToStorageIDs.Add(item5.Key, item5.Value);
			}
		}
		foreach (KeyValuePair<MaterialType, string> item6 in itemSettings.MaterialTypeToItemID)
		{
			if (!mMaterialTypeToItemID.ContainsKey(item6.Key))
			{
				mMaterialTypeToItemID.Add(item6.Key, item6.Value);
			}
		}
		foreach (KeyValuePair<string, string> item7 in itemSettings.ItemIDToAmmoID)
		{
			if (!mItemIDToAmmoID.ContainsKey(item7.Key))
			{
				mItemIDToAmmoID.Add(item7.Key, item7.Value);
			}
		}
		foreach (KeyValuePair<string, List<string>> item8 in itemSettings.AmmoContainersByAmmoItemID)
		{
			if (mAmmoContainersByAmmoItemID.ContainsKey(item8.Key))
			{
				continue;
			}
			mAmmoContainersByAmmoItemID.Add(item8.Key, item8.Value);
			foreach (string item9 in item8.Value)
			{
				mAmmoContainers.Add(item9);
			}
		}
		foreach (KeyValuePair<string, string> item10 in itemSettings.ItemIDToArtificialLimbBodyPartID)
		{
			if (!mItemIDToArtificialLimbBodyPartID.ContainsKey(item10.Key))
			{
				mItemIDToArtificialLimbBodyPartID.Add(item10.Key, item10.Value);
			}
		}
		foreach (string artificialLimbMaterialID in itemSettings.ArtificialLimbMaterialIDs)
		{
			if (!mArtificialLimbMaterialIDs.Contains(artificialLimbMaterialID))
			{
				mArtificialLimbMaterialIDs.Add(artificialLimbMaterialID);
			}
		}
		foreach (KeyValuePair<string, string> item11 in itemSettings.BodyPartIDToItemID)
		{
			if (!mBodyPartIDToItemID.ContainsKey(item11.Key))
			{
				mBodyPartIDToItemID.Add(item11.Key, item11.Value);
			}
		}
	}

	public bool IsTransportContainer(string itemID)
	{
		return mTransportContainerIDs.Contains(itemID);
	}

	public bool IsWornEquipment(string itemID)
	{
		return mWornEquipmentIDs.ContainsKey(itemID);
	}

	public WornEquipmentDef GetWornEquipmentDef(string itemID)
	{
		if (mWornEquipmentIDs.TryGetValue(itemID, out var value))
		{
			return value;
		}
		return null;
	}

	public bool IsWeapon(string itemID)
	{
		return mWeaponIDs.Contains(itemID);
	}

	public bool IsArmor(string itemID)
	{
		return mArmorIDs.Contains(itemID);
	}

	public bool IsWeaponOrArmor(string itemID)
	{
		return IsWeapon(itemID) || IsArmor(itemID);
	}

	public bool IsTool(string itemID)
	{
		return mTools.ContainsKey(itemID);
	}

	public List<string> ToolRelatedSkills(string toolitemID)
	{
		if (mTools.TryGetValue(toolitemID, out var value))
		{
			return value.RelatedSkills;
		}
		return null;
	}

	public bool ConvertsToResourcePile(string itemID)
	{
		return mItemIDToPileItemIDs.ContainsKey(itemID);
	}

	public string ItemIDToPileID(string itemID)
	{
		if (mItemIDToPileItemIDs.TryGetValue(itemID, out var value))
		{
			return value;
		}
		return null;
	}

	public bool IsResourcePile(string itemID)
	{
		return mPileIDs.Contains(itemID);
	}

	public bool IsStorage(string itemID)
	{
		return mItemIDToStorageIDs.ContainsKey(itemID);
	}

	public string ItemIDToStorageID(string itemID)
	{
		if (mItemIDToStorageIDs.TryGetValue(itemID, out var value))
		{
			return value;
		}
		return "STORAGEID_NONE";
	}

	public string MaterialTypeToItemID(MaterialType materialType)
	{
		if (mMaterialTypeToItemID.TryGetValue(materialType, out var value))
		{
			return value;
		}
		return null;
	}

	public string ItemIDToAmmoID(string itemID)
	{
		if (mItemIDToAmmoID.TryGetValue(itemID, out var value))
		{
			return value;
		}
		return "AMMOID_NONE";
	}

	public List<string> ContainersByAmmoItemID(string ammoItemID)
	{
		if (mAmmoContainersByAmmoItemID.TryGetValue(ammoItemID, out var value))
		{
			return value;
		}
		return null;
	}

	public bool IsAmmoContainer(string ammoItemID)
	{
		return mAmmoContainers.Contains(ammoItemID);
	}

	public string BodyPartToItemID(string bodyPartID)
	{
		if (mBodyPartIDToItemID.TryGetValue(bodyPartID, out var value))
		{
			return value;
		}
		return "ITEMID_NONE";
	}

	public string ItemIDToArtificialLimb(string itemID)
	{
		if (mItemIDToArtificialLimbBodyPartID.TryGetValue(itemID, out var value))
		{
			return value;
		}
		return "BODYPARTID_NONE";
	}

	public bool IsArtificialLimb(string itemID)
	{
		return mItemIDToArtificialLimbBodyPartID.ContainsKey(itemID);
	}

	public bool IsCorpse(string itemID)
	{
		return mCorpseItemID == itemID;
	}

	public bool IsLimb(string itemID)
	{
		return mLimbItemID == itemID;
	}

	public bool IsCorpseOrLimb(string itemID)
	{
		return mCorpseItemID == itemID || mLimbItemID == itemID;
	}
}
