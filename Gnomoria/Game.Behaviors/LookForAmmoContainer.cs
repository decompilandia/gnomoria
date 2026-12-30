using System.Collections.Generic;
using Game.BehaviorTree;
using GameLibrary;

namespace Game.Behaviors;

public class LookForAmmoContainer : Selector<Character>
{
	public LookForAmmoContainer()
	{
		AddNode(new Condition<Character>(FoundAmmoContainer));
		AddNode(new Action<Character>(FindAmmoContainer));
	}

	private TaskResult FoundAmmoContainer(Character character, float dt)
	{
		if (character.CurrentNeedGoal != null && character.CurrentNeedGoal is Item item && GnomanEmpire.Instance.GameDefs.ItemSettings.IsAmmoContainer(item.ItemID))
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult FindAmmoContainer(Character character, float dt)
	{
		StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
		ItemSettings itemSettings = GnomanEmpire.Instance.GameDefs.ItemSettings;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		for (EquipmentType equipmentType = EquipmentType.LeftHand; equipmentType <= EquipmentType.RightHand; equipmentType++)
		{
			List<Item> list = character.Body.HeldItemsInSlot(equipmentType);
			foreach (Item item2 in list)
			{
				ItemDef itemDef = gameDefs.ItemDef(item2.ItemID);
				List<string> list2 = itemSettings.ContainersByAmmoItemID(itemDef.WeaponDef.AmmoItemID);
				if (list2 == null)
				{
					continue;
				}
				foreach (string item3 in list2)
				{
					Item item = stockManager.FindClosestItem(character.Position, item3, "MATERIALID_NONE");
					if (item != null)
					{
						(item as StorageContainer).ClearJobs();
						character.CurrentNeedGoal = item;
						item.Claim(character);
						return TaskResult.Success;
					}
				}
			}
		}
		return TaskResult.Failure;
	}
}
