using Game.BehaviorTree;
using GameLibrary;

namespace Game.Behaviors;

public class FreeHandsForItem : Selector<Character>
{
	public FreeHandsForItem()
	{
		AddNode(new Condition<Character>(CanCarry));
		AddNode(new Action<Character>(SheathExtraItems));
		AddNode(new Action<Character>(DropExraItems));
	}

	private TaskResult CanCarry(Character character, float dt)
	{
		Item item = null;
		if (character.CurrentNeedGoal != null)
		{
			if (character.CurrentNeedGoal is Item)
			{
				item = character.CurrentNeedGoal as Item;
			}
			else if (character.CurrentNeedGoal is Construction)
			{
				return TaskResult.Success;
			}
		}
		else if (character.Job != null)
		{
			item = character.Job.NextComponent();
		}
		if (item == null)
		{
			return TaskResult.Failure;
		}
		if (character.Body.CanCarry(item))
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult SheathExtraItems(Character character, float dt)
	{
		Item item = null;
		if (character.CurrentNeedGoal != null && character.CurrentNeedGoal is Item)
		{
			item = character.CurrentNeedGoal as Item;
		}
		else if (character.Job != null)
		{
			item = character.Job.NextComponent();
		}
		if (item == null)
		{
			return TaskResult.Failure;
		}
		if (character.Body.SheathItem() && character.Body.CanCarry(item))
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult DropExraItems(Character character, float dt)
	{
		Item item = null;
		if (character.CurrentNeedGoal != null && character.CurrentNeedGoal is Item)
		{
			item = character.CurrentNeedGoal as Item;
		}
		else if (character.Job != null)
		{
			item = character.Job.NextComponent();
		}
		if (item == null)
		{
			return TaskResult.Failure;
		}
		ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(item.ItemID);
		bool flag = false;
		if (!character.Body.CanCarry(EquipmentType.RightHand))
		{
			flag = character.DropItem(EquipmentType.RightHand);
		}
		if (itemDef.TwoHanded || (!flag && !character.Body.CanCarry(EquipmentType.LeftHand)))
		{
			flag = flag || character.DropItem(EquipmentType.LeftHand);
		}
		if (flag)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
