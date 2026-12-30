using Game.BehaviorTree;

namespace Game.Behaviors;

public class PathToDryLand : Selector<Character>
{
	public PathToDryLand()
	{
		AddNode(new Condition<Character>(PathingToDryLand));
		AddNode(new Action<Character>(PathTo));
	}

	private TaskResult PathTo(Character character, float dt)
	{
		if (character.FindDryLand())
		{
			return TaskResult.Running;
		}
		return TaskResult.Failure;
	}

	private TaskResult PathingToDryLand(Character character, float dt)
	{
		if (character.Pathfinder.Pathing)
		{
			MapCell cell = GnomanEmpire.Instance.Map.GetCell(character.DesiredPosition);
			if (!cell.WillSuffocate() && !cell.HasLava())
			{
				return TaskResult.Running;
			}
			return TaskResult.Failure;
		}
		return TaskResult.Failure;
	}
}
