using Game.BehaviorTree;
using GameLibrary;

namespace Game.Behaviors;

public class LookForChair : Selector<Character>
{
	public LookForChair()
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
		if (character.Job != null)
		{
			character.CancelJob();
		}
		return TaskResult.Success;
	}

	private TaskResult FindChair(Character character, float dt)
	{
		if (character.FindEntity(ItemEffectType.Sit))
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
