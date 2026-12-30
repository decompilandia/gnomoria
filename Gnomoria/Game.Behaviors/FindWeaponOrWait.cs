using System.Collections.Generic;
using Game.BehaviorTree;
using GameLibrary;

namespace Game.Behaviors;

public class FindWeaponOrWait : Sequence<Character>
{
	private float mTime = 0.5f;

	public FindWeaponOrWait()
	{
		AddNode(new Action<Character>(Wait));
		AddNode(new Action<Character>(FindWeapon));
	}

	private TaskResult FindWeapon(Character character, float dt)
	{
		Uniform uniform = character.SquadPosition()?.Uniform;
		if (uniform == null)
		{
			uniform = character.Mind.Profession.Uniform;
		}
		for (EquipmentType equipmentType = EquipmentType.LeftHand; equipmentType <= EquipmentType.RightHand; equipmentType++)
		{
			if (character.Body.IsHandMissing(equipmentType))
			{
				continue;
			}
			Item item = uniform.FindItem(character, equipmentType);
			if (item == null)
			{
				continue;
			}
			bool flag = false;
			List<Item> list = character.Body.HeldItemsInSlot(equipmentType);
			foreach (Item item2 in list)
			{
				if (!uniform.IsItemBetter(character, item, item2, equipmentType))
				{
					flag = true;
				}
			}
			if (!flag)
			{
				ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(item.ItemID);
				float num = 0.5f;
				if (itemDef.TwoHanded)
				{
					num = 1f;
				}
				if (character.Body.AbilityLevel(BodyFunction.Grip) >= num)
				{
					character.CurrentNeedGoal = item;
					item.Claim(character);
					return TaskResult.Success;
				}
			}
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
