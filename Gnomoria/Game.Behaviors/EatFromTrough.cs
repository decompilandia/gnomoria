using Game.BehaviorTree;

namespace Game.Behaviors;

public class EatFromTrough : Sequence<Character>
{
	public EatFromTrough()
	{
		AddNode(new Condition<Character>(InPasture));
		AddNode(new Condition<Character>(IsHungry));
		AddNode(new Condition<Character>(NotClaimed));
		AddNode(new FindTrough());
		AddNode(new PathToTrough());
		AddNode(new Action<Character>(EatAtTrough));
	}

	private TaskResult InPasture(Character character, float dt)
	{
		if (character.Pasture != null)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult IsHungry(Character character, float dt)
	{
		if (character.Body.IsHungry)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult NotClaimed(Character character, float dt)
	{
		if (!character.Claimed)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult EatAtTrough(Character character, float dt)
	{
		character.Body.EatFromTrough(character.CurrentNeedGoal as Trough);
		character.CurrentNeedGoal = null;
		return TaskResult.Success;
	}
}
