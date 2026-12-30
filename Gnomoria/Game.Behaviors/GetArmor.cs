using System.Collections.Generic;
using Game.BehaviorTree;
using GameLibrary;

namespace Game.Behaviors;

public class GetArmor : Sequence<Character>
{
	public GetArmor()
	{
		AddNode(new PathToNeedGoal());
		AddNode(new Action<Character>(EquipArmor));
	}

	private TaskResult EquipArmor(Character character, float dt)
	{
		if (!(character.CurrentNeedGoal is Item item))
		{
			return TaskResult.Failure;
		}
		Uniform uniform = character.SquadPosition()?.Uniform;
		if (uniform == null)
		{
			uniform = character.Mind.Profession.Uniform;
		}
		ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(item.ItemID);
		List<Item> list = character.Body.EquippedItemsInSlot(itemDef.EquipSlot);
		foreach (Item item2 in list)
		{
			if (uniform.IsItemBetter(character, item, item2, itemDef.EquipSlot))
			{
				character.UnequipItem(item2);
			}
		}
		character.EquipItem(item);
		character.CurrentNeedGoal = null;
		return TaskResult.Success;
	}
}
