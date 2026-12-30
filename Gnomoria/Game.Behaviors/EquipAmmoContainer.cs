using System.Collections.Generic;
using Game.BehaviorTree;
using GameLibrary;

namespace Game.Behaviors;

public class EquipAmmoContainer : Sequence<Character>
{
	public EquipAmmoContainer()
	{
		AddNode(new Condition<Character>(NeedAmmoContainer));
		AddNode(new LookForAmmoContainer());
		AddNode(new GetArmor());
	}

	private TaskResult NeedAmmoContainer(Character character, float dt)
	{
		List<Item> list = character.Body.EquippedItemsInSlot(EquipmentType.Back);
		if (list.Count > 0)
		{
			return TaskResult.Failure;
		}
		ItemSettings itemSettings = GnomanEmpire.Instance.GameDefs.ItemSettings;
		for (EquipmentType equipmentType = EquipmentType.LeftHand; equipmentType <= EquipmentType.RightHand; equipmentType++)
		{
			List<Item> list2 = character.Body.HeldItemsInSlot(equipmentType);
			foreach (Item item in list2)
			{
				ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(item.ItemID);
				List<string> list3 = itemSettings.ContainersByAmmoItemID(itemDef.WeaponDef.AmmoItemID);
				if (list3 != null)
				{
					return TaskResult.Success;
				}
			}
		}
		return TaskResult.Failure;
	}
}
