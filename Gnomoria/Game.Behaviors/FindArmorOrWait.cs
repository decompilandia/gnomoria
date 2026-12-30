using System.Collections.Generic;
using Game.BehaviorTree;
using GameLibrary;

namespace Game.Behaviors;

public class FindArmorOrWait : Sequence<Character>
{
	private float mTime = 0.5f;

	public FindArmorOrWait()
	{
		AddNode(new Action<Character>(Wait));
		AddNode(new Action<Character>(FindArmor));
	}

	private TaskResult FindArmor(Character character, float dt)
	{
		Uniform uniform = character.SquadPosition()?.Uniform;
		if (uniform == null)
		{
			uniform = character.Mind.Profession.Uniform;
		}
		for (EquipmentType equipmentType = EquipmentType.Head; equipmentType <= EquipmentType.Foot; equipmentType++)
		{
			Item item = uniform.FindItem(character, equipmentType);
			if (item == null)
			{
				continue;
			}
			if (!character.Body.CanEquip(item))
			{
				bool flag = true;
				List<Item> list = character.Body.EquippedItemsInSlot(equipmentType);
				foreach (Item item2 in list)
				{
					if (uniform.IsItemBetter(character, item, item2, equipmentType))
					{
						flag = false;
					}
				}
				if (flag)
				{
					continue;
				}
			}
			character.CurrentNeedGoal = item;
			item.Claim(character);
			return TaskResult.Success;
		}
		mTime += 0.5f;
		return TaskResult.Failure;
	}

	public TaskResult Wait(Character character, float dt)
	{
		mTime -= dt;
		if (mTime > 0f)
		{
			return TaskResult.Failure;
		}
		return TaskResult.Success;
	}
}
