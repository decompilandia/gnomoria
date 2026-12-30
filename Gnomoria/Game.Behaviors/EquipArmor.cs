using Game.BehaviorTree;

namespace Game.Behaviors;

public class EquipArmor : Sequence<Character>
{
	public EquipArmor()
	{
		AddNode(new LookForArmor());
		AddNode(new GetArmor());
	}

	private TaskResult NeedArmor(Character character, float dt)
	{
		if (character.Body.HasEmptyEquipSlot())
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
