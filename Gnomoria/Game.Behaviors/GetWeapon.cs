using System.Collections.Generic;
using Game.BehaviorTree;
using GameLibrary;

namespace Game.Behaviors;

public class GetWeapon : Sequence<Character>
{
	public GetWeapon()
	{
		AddNode(new PathToNeedGoal());
		AddNode(new Action<Character>(EquipWeapon));
	}

	private TaskResult EquipWeapon(Character character, float dt)
	{
		Item item = character.CurrentNeedGoal as Item;
		Uniform uniform = character.SquadPosition()?.Uniform;
		if (uniform == null)
		{
			uniform = character.Mind.Profession.Uniform;
		}
		bool flag = false;
		for (EquipmentType equipmentType = EquipmentType.LeftHand; equipmentType <= EquipmentType.RightHand; equipmentType++)
		{
			string mItemID = uniform.EquipmentSlots[(int)equipmentType].mItemID;
			string mMaterialID = uniform.EquipmentSlots[(int)equipmentType].mMaterialID;
			if ((!(item.ItemID == mItemID) && !(mItemID == "ITEMID_ANY") && !(mItemID == "ITEMID_ANY2H")) || (!(mMaterialID == "MATERIALID_NONE") && !(mMaterialID == item.MaterialID)))
			{
				continue;
			}
			List<Item> list = character.Body.HeldItemsInSlot(equipmentType);
			foreach (Item item2 in list)
			{
				if (uniform.IsItemBetter(character, item, item2, equipmentType))
				{
					character.DropItem(item2);
				}
			}
			if (character.PickupItem(item, equipmentType))
			{
				flag = true;
				break;
			}
		}
		if (!flag && item.ClaimedBy == character)
		{
			item.Abandon();
		}
		character.CurrentNeedGoal = null;
		return TaskResult.Success;
	}
}
