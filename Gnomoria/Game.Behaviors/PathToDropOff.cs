using Game.BehaviorTree;

namespace Game.Behaviors;

public class PathToDropOff : Selector<Character>
{
	public PathToDropOff()
	{
		AddNode(new Condition<Character>(PathingToEndPos));
		AddNode(new Action<Character>(PathTo));
	}

	private TaskResult PathingToEndPos(Character character, float dt)
	{
		if (character.Pathfinder.Pathing)
		{
			if (character.DesiredPosition == character.Job.ComponentPosition)
			{
				return TaskResult.Running;
			}
			return TaskResult.Failure;
		}
		if (character.AtEndPosition() && character.DesiredPosition == character.Job.ComponentPosition)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult PathTo(Character character, float dt)
	{
		if (!character.PathTo(character.Job.ComponentPosition, character.Job.AdjacentComponents))
		{
			character.CancelJob("Can't find path.");
			return TaskResult.Failure;
		}
		return TaskResult.Running;
	}
}
