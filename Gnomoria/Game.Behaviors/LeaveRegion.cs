using Game.BehaviorTree;

namespace Game.Behaviors;

public class LeaveRegion : Sequence<Character>
{
	public LeaveRegion()
	{
		AddNode(new Condition<Character>(IsHungryOrThirsty));
		AddNode(new TryToLeave());
		AddNode(new PerformJob());
	}

	private TaskResult IsHungryOrThirsty(Character character, float dt)
	{
		if (character.Body.IsStarving || character.Body.IsDyingOfThirst)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
