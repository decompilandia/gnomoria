using Game.BehaviorTree;
using GameLibrary;

namespace Game.Behaviors;

public class LookForChairInGreatHall : Selector<Character>
{
	public LookForChairInGreatHall()
	{
		AddNode(new Condition<Character>(HaveChair));
		AddNode(new Action<Character>(FindChair));
	}

	private TaskResult HaveChair(Character character, float dt)
	{
		if (character.CurrentNeedGoal == null || !character.EntityHasEffect(character.CurrentNeedGoal, ItemEffectType.Sit))
		{
			return TaskResult.Failure;
		}
		return TaskResult.Success;
	}

	private TaskResult FindChair(Character character, float dt)
	{
		if (character.FindRandomChairInGreatHall())
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
