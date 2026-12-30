using Game.BehaviorTree;

namespace Game.Behaviors;

public class GetInPosition : Selector<Character>
{
	public GetInPosition()
	{
		AddNode(new Action<Character>(MoveToMaxRange));
		AddNode(new PathToEnemy());
	}

	private TaskResult MoveToMaxRange(Character character, float dt)
	{
		if (character.ShouldMoveToMaxRange())
		{
			character.MoveToMaxRange();
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
