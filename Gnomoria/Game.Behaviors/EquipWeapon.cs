using System.Collections.Generic;
using Game.BehaviorTree;
using GameLibrary;

namespace Game.Behaviors;

public class EquipWeapon : Sequence<Character>
{
	public EquipWeapon()
	{
		AddNode(new LookForWeapon());
		AddNode(new GetWeapon());
	}

	private TaskResult NeedsBetterWeapon(Character character, float dt)
	{
		if (character.Body.CanCarry())
		{
			return TaskResult.Success;
		}
		Uniform uniform = character.SquadPosition()?.Uniform;
		if (uniform == null)
		{
			uniform = character.Mind.Profession.Uniform;
		}
		for (EquipmentType equipmentType = EquipmentType.LeftHand; equipmentType <= EquipmentType.RightHand; equipmentType++)
		{
			string mItemID = uniform.EquipmentSlots[(int)equipmentType].mItemID;
			string mMaterialID = uniform.EquipmentSlots[(int)equipmentType].mMaterialID;
			if (mItemID != "ITEMID_ANY" && mItemID != "ITEMID_ANY2H")
			{
				List<Item> list = character.Body.HeldItemsInSlot(equipmentType);
				foreach (Item item in list)
				{
					if (!uniform.IsBestItem(character, item, equipmentType))
					{
						return TaskResult.Success;
					}
				}
			}
			else
			{
				if (!(mItemID != "ITEMID_NONE"))
				{
					continue;
				}
				List<Item> list = character.Body.HeldItemsInSlot(equipmentType);
				foreach (Item item2 in list)
				{
					if (!uniform.IsBestItem(character, item2, equipmentType))
					{
						return TaskResult.Success;
					}
				}
			}
		}
		return TaskResult.Failure;
	}
}
