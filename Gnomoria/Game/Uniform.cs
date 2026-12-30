using System.Collections.Generic;
using System.IO;
using System.Linq;
using GameLibrary;

namespace Game;

public class Uniform
{
	public const uint NumberOfEquipmentSlots = 8u;

	private string mName;

	private EquipmentSlot[] mEquipmentSlots;

	public string Name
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

	public EquipmentSlot[] EquipmentSlots => mEquipmentSlots;

	public Uniform(string name)
	{
		mName = name;
		mEquipmentSlots = new EquipmentSlot[8];
		for (int i = 0; i < mEquipmentSlots.Length; i++)
		{
			mEquipmentSlots[i] = new EquipmentSlot();
		}
	}

	public Uniform(BinaryReader reader)
	{
		mName = reader.ReadString();
		mEquipmentSlots = new EquipmentSlot[8];
		for (int i = 0; i < mEquipmentSlots.Length; i++)
		{
			mEquipmentSlots[i] = new EquipmentSlot(reader);
		}
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(mName);
		EquipmentSlot[] array = mEquipmentSlots;
		foreach (EquipmentSlot equipmentSlot in array)
		{
			equipmentSlot.Serialize(writer);
		}
	}

	public void AddEquipmentSlot(EquipmentType slotIndex, string itemID, string materialID)
	{
		mEquipmentSlots[(int)slotIndex].mItemID = itemID;
		mEquipmentSlots[(int)slotIndex].mMaterialID = materialID;
	}

	public Item FindItem(Character squadMember, EquipmentType slotIndex)
	{
		if (mEquipmentSlots[(int)slotIndex].mItemID != "ITEMID_NONE")
		{
			StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
			if (mEquipmentSlots[(int)slotIndex].mItemID == "ITEMID_ANY" || mEquipmentSlots[(int)slotIndex].mItemID == "ITEMID_ANY2H")
			{
				List<string> list = new List<string>();
				GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
				if (slotIndex == EquipmentType.LeftHand || slotIndex == EquipmentType.RightHand)
				{
					UniformSettings uniformSettings = GnomanEmpire.Instance.GameDefs.UniformSettings;
					List<List<string>> list2 = ((mEquipmentSlots[(int)slotIndex].mItemID == "ITEMID_ANY") ? uniformSettings.Any1HWeapon : uniformSettings.Any2HWeapon);
					foreach (List<string> item3 in list2)
					{
						IOrderedEnumerable<string> orderedEnumerable = item3.OrderByDescending((string itemID) => SkillLevel(squadMember, itemID));
						foreach (string item4 in orderedEnumerable)
						{
							ItemDef itemDef = gameDefs.ItemDef(item4);
							list.Add(item4);
						}
					}
				}
				else
				{
					UniformSettings uniformSettings = GnomanEmpire.Instance.GameDefs.UniformSettings;
					foreach (string item5 in uniformSettings.Armor)
					{
						ItemDef itemDef = gameDefs.ItemDef(item5);
						if (itemDef.EquipSlot == slotIndex)
						{
							list.Add(item5);
						}
					}
				}
				if (mEquipmentSlots[(int)slotIndex].mMaterialID == "MATERIALID_NONE")
				{
					UniformSettings uniformSettings = GnomanEmpire.Instance.GameDefs.UniformSettings;
					foreach (string item6 in list)
					{
						List<string> list3 = uniformSettings.AllowedMaterialsPerItemIDs[item6];
						foreach (string item7 in list3)
						{
							Item item = stockManager.FindClosestItem(squadMember.Position, item6, item7, mEquipmentSlots[(int)slotIndex].mQuality, mEquipmentSlots[(int)slotIndex].mAtLeastQuality, prioritizeQuality: true);
							if (item != null)
							{
								return item;
							}
						}
						Item item2 = stockManager.FindClosestItem(squadMember.Position, item6, mEquipmentSlots[(int)slotIndex].mMaterialID, mEquipmentSlots[(int)slotIndex].mQuality, mEquipmentSlots[(int)slotIndex].mAtLeastQuality, prioritizeQuality: true);
						if (item2 != null)
						{
							return item2;
						}
					}
				}
				else
				{
					foreach (string item8 in list)
					{
						Item item = stockManager.FindClosestItem(squadMember.Position, item8, mEquipmentSlots[(int)slotIndex].mMaterialID, mEquipmentSlots[(int)slotIndex].mQuality, mEquipmentSlots[(int)slotIndex].mAtLeastQuality, prioritizeQuality: true);
						if (item != null)
						{
							return item;
						}
					}
				}
			}
			else
			{
				if (!(mEquipmentSlots[(int)slotIndex].mMaterialID == "MATERIALID_NONE"))
				{
					return stockManager.FindClosestItem(squadMember.Position, mEquipmentSlots[(int)slotIndex].mItemID, mEquipmentSlots[(int)slotIndex].mMaterialID, mEquipmentSlots[(int)slotIndex].mQuality, mEquipmentSlots[(int)slotIndex].mAtLeastQuality, prioritizeQuality: true);
				}
				UniformSettings uniformSettings = GnomanEmpire.Instance.GameDefs.UniformSettings;
				List<string> list3 = uniformSettings.AllowedMaterialsPerItemIDs[mEquipmentSlots[(int)slotIndex].mItemID];
				foreach (string item9 in list3)
				{
					Item item = stockManager.FindClosestItem(squadMember.Position, mEquipmentSlots[(int)slotIndex].mItemID, item9, mEquipmentSlots[(int)slotIndex].mQuality, mEquipmentSlots[(int)slotIndex].mAtLeastQuality, prioritizeQuality: true);
					if (item != null)
					{
						return item;
					}
				}
			}
		}
		return null;
	}

	public Item FindAmmo(Character squadMember, string ammoType, string materialID)
	{
		StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
		UniformSettings uniformSettings = GnomanEmpire.Instance.GameDefs.UniformSettings;
		List<string> list = uniformSettings.AllowedMaterialsPerItemIDs[ammoType];
		foreach (string item3 in list)
		{
			if (item3 == materialID)
			{
				break;
			}
			Item item = stockManager.FindClosestItem(squadMember.Position, ammoType, item3);
			if (item != null)
			{
				return item;
			}
		}
		if (materialID != "MATERIALID_NONE")
		{
			Item item = stockManager.FindClosestItem(squadMember.Position, ammoType, materialID);
			if (item != null)
			{
				return item;
			}
			return null;
		}
		Item item2 = GnomanEmpire.Instance.Fortress.StockManager.FindClosestItem(squadMember.Position, ammoType, "MATERIALID_NONE");
		if (item2 != null)
		{
			return item2;
		}
		return null;
	}

	public bool IsBestAmmo(Character squadMember, string ammoType, string materialID)
	{
		StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
		UniformSettings uniformSettings = GnomanEmpire.Instance.GameDefs.UniformSettings;
		List<string> list = uniformSettings.AllowedMaterialsPerItemIDs[ammoType];
		foreach (string item in list)
		{
			if (item == materialID)
			{
				return true;
			}
			if (stockManager.IsItemAvailable(squadMember.Position, ammoType, item))
			{
				return false;
			}
		}
		return true;
	}

	private int SkillLevel(Character squadMember, string weapon)
	{
		ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(weapon);
		if (itemDef.WeaponDef == null)
		{
			return 0;
		}
		return squadMember.SkillLevel(itemDef.WeaponDef.Skill);
	}

	public bool DoesItemMatchUniform(Item item, EquipmentType slotIndex)
	{
		EquipmentSlot equipmentSlot = mEquipmentSlots[(int)slotIndex];
		if (equipmentSlot.mMaterialID != "MATERIALID_NONE" && item.MaterialID != equipmentSlot.mMaterialID)
		{
			return false;
		}
		if (equipmentSlot.mAtLeastQuality)
		{
			if (item.Quality < equipmentSlot.mQuality)
			{
				return false;
			}
		}
		else if (item.Quality != equipmentSlot.mQuality)
		{
			return false;
		}
		return true;
	}

	public bool IsBestItem(Character squadMember, Item item, EquipmentType slotIndex)
	{
		UniformSettings uniformSettings = GnomanEmpire.Instance.GameDefs.UniformSettings;
		EquipmentSlot equipmentSlot = mEquipmentSlots[(int)slotIndex];
		List<string> list = new List<string>();
		list.Add(equipmentSlot.mMaterialID);
		if (equipmentSlot.mAtLeastQuality)
		{
			if (equipmentSlot.mQuality > item.Quality)
			{
				return false;
			}
		}
		else if (equipmentSlot.mQuality != item.Quality)
		{
			return false;
		}
		if (equipmentSlot.mMaterialID != "MATERIALID_NONE")
		{
			if (item.MaterialID != equipmentSlot.mMaterialID)
			{
				return false;
			}
		}
		else
		{
			list = uniformSettings.AllowedMaterialsPerItemIDs[equipmentSlot.mItemID];
		}
		StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
		List<string> list2 = new List<string>();
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		if (equipmentSlot.mItemID == "ITEMID_ANY" || equipmentSlot.mItemID == "ITEMID_ANY2H")
		{
			if (equipmentSlot.mItemID == "ITEMID_ANY" && uniformSettings.Is2HWeapon(item.ItemID))
			{
				return false;
			}
			if (equipmentSlot.mItemID == "ITEMID_ANY2H" && !uniformSettings.Is2HWeapon(item.ItemID))
			{
				return false;
			}
			if (slotIndex == EquipmentType.LeftHand || slotIndex == EquipmentType.RightHand)
			{
				List<List<string>> list3 = ((equipmentSlot.mItemID == "ITEMID_ANY") ? uniformSettings.Any1HWeapon : uniformSettings.Any2HWeapon);
				foreach (List<string> item2 in list3)
				{
					IOrderedEnumerable<string> orderedEnumerable = item2.OrderByDescending((string itemID) => SkillLevel(squadMember, itemID));
					foreach (string item3 in orderedEnumerable)
					{
						ItemDef itemDef = gameDefs.ItemDef(item3);
						list2.Add(item3);
					}
				}
			}
			else
			{
				foreach (string item4 in uniformSettings.Armor)
				{
					ItemDef itemDef = gameDefs.ItemDef(item4);
					if (itemDef.EquipSlot == slotIndex)
					{
						list2.Add(item4);
					}
				}
			}
		}
		else
		{
			list2.Add(equipmentSlot.mItemID);
		}
		foreach (string item5 in list)
		{
			if (item5 == item.MaterialID || item5 == "MATERIALID_NONE")
			{
				foreach (string item6 in list2)
				{
					if (item6 == item.ItemID)
					{
						if (equipmentSlot.mAtLeastQuality && item.Quality < ItemQuality.Legendary && stockManager.IsItemAvailable(squadMember.Position, item6, item5, item.Quality + 1, equipmentSlot.mAtLeastQuality))
						{
							return false;
						}
						break;
					}
					if (stockManager.IsItemAvailable(squadMember.Position, item6, item5, equipmentSlot.mQuality, equipmentSlot.mAtLeastQuality))
					{
						return false;
					}
				}
				break;
			}
			foreach (string item7 in list2)
			{
				if (stockManager.IsItemAvailable(squadMember.Position, item7, item5, equipmentSlot.mQuality, equipmentSlot.mAtLeastQuality))
				{
					return false;
				}
			}
		}
		return true;
	}

	public bool IsItemBetter(Character squadMember, Item item, Item currentItem, EquipmentType slotIndex)
	{
		UniformSettings uniformSettings = GnomanEmpire.Instance.GameDefs.UniformSettings;
		EquipmentSlot equipmentSlot = mEquipmentSlots[(int)slotIndex];
		List<string> list = new List<string>();
		list.Add(equipmentSlot.mMaterialID);
		if (equipmentSlot.mAtLeastQuality)
		{
			if (equipmentSlot.mQuality > item.Quality)
			{
				return false;
			}
		}
		else if (equipmentSlot.mQuality != item.Quality)
		{
			return false;
		}
		if (equipmentSlot.mMaterialID != "MATERIALID_NONE")
		{
			if (item.MaterialID != equipmentSlot.mMaterialID)
			{
				return false;
			}
		}
		else
		{
			list = uniformSettings.AllowedMaterialsPerItemIDs[equipmentSlot.mItemID];
		}
		StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
		List<string> list2 = new List<string>();
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		if (equipmentSlot.mItemID == "ITEMID_ANY" || equipmentSlot.mItemID == "ITEMID_ANY2H")
		{
			if (equipmentSlot.mItemID == "ITEMID_ANY" && uniformSettings.Is2HWeapon(item.ItemID))
			{
				return false;
			}
			if (equipmentSlot.mItemID == "ITEMID_ANY2H" && !uniformSettings.Is2HWeapon(item.ItemID))
			{
				return false;
			}
			if (equipmentSlot.mItemID == "ITEMID_ANY" && uniformSettings.Is2HWeapon(currentItem.ItemID))
			{
				return true;
			}
			if (equipmentSlot.mItemID == "ITEMID_ANY2H" && !uniformSettings.Is2HWeapon(currentItem.ItemID))
			{
				return true;
			}
			if (slotIndex == EquipmentType.LeftHand || slotIndex == EquipmentType.RightHand)
			{
				List<List<string>> list3 = ((equipmentSlot.mItemID == "ITEMID_ANY") ? uniformSettings.Any1HWeapon : uniformSettings.Any2HWeapon);
				foreach (List<string> item2 in list3)
				{
					IOrderedEnumerable<string> orderedEnumerable = item2.OrderByDescending((string itemID) => SkillLevel(squadMember, itemID));
					foreach (string item3 in orderedEnumerable)
					{
						ItemDef itemDef = gameDefs.ItemDef(item3);
						list2.Add(item3);
					}
				}
			}
			else
			{
				foreach (string item4 in uniformSettings.Armor)
				{
					ItemDef itemDef = gameDefs.ItemDef(item4);
					if (itemDef.EquipSlot == slotIndex)
					{
						list2.Add(item4);
					}
				}
			}
		}
		else
		{
			list2.Add(equipmentSlot.mItemID);
		}
		foreach (string item5 in list)
		{
			if (item5 == currentItem.MaterialID || item5 == "MATERIALID_NONE")
			{
				if (item.MaterialID != currentItem.MaterialID)
				{
					return false;
				}
				foreach (string item6 in list2)
				{
					if (item6 == currentItem.ItemID)
					{
						if (item.ItemID != currentItem.ItemID)
						{
							return false;
						}
						if (equipmentSlot.mAtLeastQuality)
						{
							return item.Quality > currentItem.Quality;
						}
						return false;
					}
					if (item6 == item.ItemID)
					{
						return true;
					}
				}
				return false;
			}
			if (item5 == item.MaterialID)
			{
				return true;
			}
		}
		return false;
	}
}
