using System.Collections.Generic;
using Game.BehaviorTree;
using GameLibrary;

namespace Game.Behaviors;

public class LookForAmmo : Selector<Character>
{
	public LookForAmmo()
	{
		AddNode(new Condition<Character>(FoundAmmo));
		AddNode(new Action<Character>(FindAmmo));
	}

	private TaskResult FoundAmmo(Character character, float dt)
	{
		if (character.CurrentNeedGoal != null && character.CurrentNeedGoal is Item item)
		{
			for (EquipmentType equipmentType = EquipmentType.LeftHand; equipmentType <= EquipmentType.RightHand; equipmentType++)
			{
				List<Item> list = character.Body.HeldItemsInSlot(equipmentType);
				foreach (Item item2 in list)
				{
					ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(item2.ItemID);
					if (itemDef.WeaponDef.AmmoItemID == item.ItemID)
					{
						return TaskResult.Success;
					}
				}
			}
		}
		return TaskResult.Failure;
	}

	private TaskResult FindAmmo(Character character, float dt)
	{
		string text = "MATERIALID_NONE";
		StorageContainer storageContainer = null;
		ItemSettings itemSettings = GnomanEmpire.Instance.GameDefs.ItemSettings;
		List<Item> list = character.Body.EquippedItemsInSlot(EquipmentType.Back);
		foreach (Item item2 in list)
		{
			if (itemSettings.IsAmmoContainer(item2.ItemID))
			{
				storageContainer = item2 as StorageContainer;
				if (storageContainer.ContainedResources.Count > 0)
				{
					text = storageContainer.ContainedResources[0].MaterialID;
				}
				break;
			}
		}
		Uniform uniform = character.SquadPosition()?.Uniform;
		if (uniform == null)
		{
			uniform = character.Mind.Profession.Uniform;
		}
		for (EquipmentType equipmentType = EquipmentType.LeftHand; equipmentType <= EquipmentType.RightHand; equipmentType++)
		{
			List<Item> list2 = character.Body.HeldItemsInSlot(equipmentType);
			foreach (Item item3 in list2)
			{
				ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(item3.ItemID);
				if (itemDef.WeaponDef.AmmoItemID == "ITEMID_NONE")
				{
					continue;
				}
				Item item = uniform.FindAmmo(character, itemDef.WeaponDef.AmmoItemID, text);
				if (item == null)
				{
					continue;
				}
				if (text != "MATERIALID_NONE" && item.MaterialID != text)
				{
					List<Item> list3 = new List<Item>();
					foreach (Item containedResource in storageContainer.ContainedResources)
					{
						list3.Add(containedResource);
					}
					list3[0].Abandon();
					storageContainer.RemoveItem(list3[0]);
					ResourcePile resourcePile = new ResourcePile(character.Position, list3[0]);
					GnomanEmpire.Instance.EntityManager.SpawnEntityImmediate(resourcePile);
					GnomanEmpire.Instance.Fortress.AddItem(resourcePile);
					for (int i = 1; i < list3.Count; i++)
					{
						list3[i].Abandon();
						storageContainer.RemoveItem(list3[i]);
						resourcePile.AddItem(list3[i]);
					}
				}
				character.CurrentNeedGoal = item;
				item.Claim(character);
				return TaskResult.Success;
			}
		}
		return TaskResult.Failure;
	}
}
