using System.Collections.Generic;
using Game.BehaviorTree;
using GameLibrary;

namespace Game.Behaviors;

public class SenseThreats : Selector<Character>
{
	public SenseThreats()
	{
		AddNode(new DrawWeapon());
		AddNode(new PickupWeapon());
		AddNode(new AttackEnemy());
		AddNode(new TrackEnemy());
		AddNode(new Action<Character>(DropExtraWeapons));
	}

	private TaskResult DropExtraWeapons(Character character, float dt)
	{
		if (character.FactionID != Faction.PlayerFactionID)
		{
			return TaskResult.Failure;
		}
		if (character.CurrentNeedGoal != null)
		{
			return TaskResult.Failure;
		}
		ItemSettings itemSettings = GnomanEmpire.Instance.GameDefs.ItemSettings;
		List<Item> list = new List<Item>();
		for (EquipmentType equipmentType = EquipmentType.LeftHand; equipmentType <= EquipmentType.RightHand; equipmentType++)
		{
			foreach (Item item in character.Body.HeldItemsInSlot(equipmentType))
			{
				if (itemSettings.IsTool(item.ItemID) || (character.Job != null && (character.Job.NextComponent() == item || character.Job.Wheelbarrow == item)))
				{
					continue;
				}
				Uniform uniform = character.SquadPosition()?.Uniform;
				if (uniform == null)
				{
					uniform = character.Mind.Profession.Uniform;
				}
				if (uniform != null)
				{
					string mItemID = uniform.EquipmentSlots[(int)equipmentType].mItemID;
					string mMaterialID = uniform.EquipmentSlots[(int)equipmentType].mMaterialID;
					if (!(mItemID != item.ItemID) || !(mItemID != "ITEMID_ANY") || !(mItemID != "ITEMID_ANY2H"))
					{
						continue;
					}
					list.Add(item);
				}
				list.Add(item);
			}
		}
		foreach (Item item2 in list)
		{
			character.DropItem(item2);
		}
		return TaskResult.Failure;
	}
}
