using System.Collections.Generic;
using Game.BehaviorTree;
using GameLibrary;

namespace Game.Behaviors;

public class DropOverEquippedItems : Sequence<Character>
{
	public DropOverEquippedItems()
	{
		AddNode(new Action<Character>(DropExraItems));
	}

	private TaskResult DropExraItems(Character character, float dt)
	{
		Uniform uniform = character.SquadPosition()?.Uniform;
		if (uniform == null)
		{
			uniform = character.Mind.Profession.Uniform;
		}
		ItemSettings itemSettings = GnomanEmpire.Instance.GameDefs.ItemSettings;
		UniformSettings uniformSettings = GnomanEmpire.Instance.GameDefs.UniformSettings;
		for (EquipmentType equipmentType = EquipmentType.LeftHand; equipmentType <= EquipmentType.RightHand; equipmentType++)
		{
			string mItemID = uniform.EquipmentSlots[(int)equipmentType].mItemID;
			string mMaterialID = uniform.EquipmentSlots[(int)equipmentType].mMaterialID;
			if (mItemID == "ITEMID_NONE")
			{
				character.DropItem(equipmentType);
				continue;
			}
			List<Item> list;
			if (mItemID != "ITEMID_ANY" && mItemID != "ITEMID_ANY2H")
			{
				list = character.Body.HeldItemsInSlot(equipmentType);
				foreach (Item item in list)
				{
					if (item.ItemID != mItemID)
					{
						character.DropItem(item);
					}
					if (!uniform.DoesItemMatchUniform(item, equipmentType))
					{
						character.DropItem(item);
					}
				}
				continue;
			}
			list = character.Body.HeldItemsInSlot(equipmentType);
			foreach (Item item2 in list)
			{
				if (mItemID == "ITEMID_ANY" && uniformSettings.Is2HWeapon(item2.ItemID))
				{
					character.DropItem(item2);
				}
				if (mItemID == "ITEMID_ANY2H" && !uniformSettings.Is2HWeapon(item2.ItemID))
				{
					character.DropItem(item2);
				}
				if (!uniformSettings.IsWeapon(item2.ItemID))
				{
					character.DropItem(item2);
				}
				if (!uniform.DoesItemMatchUniform(item2, equipmentType))
				{
					character.DropItem(item2);
				}
			}
		}
		for (EquipmentType equipmentType2 = EquipmentType.Head; equipmentType2 <= EquipmentType.Foot; equipmentType2++)
		{
			string mItemID = uniform.EquipmentSlots[(int)equipmentType2].mItemID;
			string mMaterialID = uniform.EquipmentSlots[(int)equipmentType2].mMaterialID;
			if (mItemID == "ITEMID_NONE")
			{
				character.UnequipItem(equipmentType2);
				continue;
			}
			List<Item> list;
			if (mItemID != "ITEMID_ANY")
			{
				list = character.Body.EquippedItemsInSlot(equipmentType2);
				foreach (Item item3 in list)
				{
					if (item3.ItemID != mItemID)
					{
						character.UnequipItem(item3);
					}
					if (!uniform.DoesItemMatchUniform(item3, equipmentType2))
					{
						character.UnequipItem(item3);
					}
				}
				continue;
			}
			list = character.Body.EquippedItemsInSlot(equipmentType2);
			foreach (Item item4 in list)
			{
				if (!uniform.DoesItemMatchUniform(item4, equipmentType2))
				{
					character.UnequipItem(item4);
				}
			}
		}
		List<Item> list2 = character.Body.EquippedItemsInSlot(EquipmentType.Back);
		foreach (Item item5 in list2)
		{
			bool flag = true;
			for (EquipmentType equipmentType = EquipmentType.LeftHand; equipmentType <= EquipmentType.RightHand; equipmentType++)
			{
				bool flag2 = false;
				List<Item> list3 = character.Body.HeldItemsInSlot(equipmentType);
				foreach (Item item6 in list3)
				{
					ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(item6.ItemID);
					List<string> list4 = itemSettings.ContainersByAmmoItemID(itemDef.WeaponDef.AmmoItemID);
					if (list4 != null && list4.Contains(item5.ItemID))
					{
						flag = false;
						flag2 = true;
						break;
					}
				}
				if (flag2)
				{
					break;
				}
			}
			if (flag)
			{
				character.UnequipItem(item5);
			}
		}
		return TaskResult.Failure;
	}
}
