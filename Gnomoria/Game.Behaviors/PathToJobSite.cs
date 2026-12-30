using Game.BehaviorTree;

namespace Game.Behaviors;

public class PathToJobSite : Selector<Character>
{
	public PathToJobSite()
	{
		AddNode(new Condition<Character>(PathingToJobSite));
		AddNode(new Action<Character>(PathTo));
	}

	private TaskResult PathTo(Character character, float dt)
	{
		if (character.Job.PathTo(character))
		{
			return TaskResult.Running;
		}
		character.CancelJob("Can't find path.");
		return TaskResult.Failure;
	}

	private TaskResult PathingToJobSite(Character character, float dt)
	{
		if (character.Pathfinder.Pathing)
		{
			if (character.Job.Position == character.DesiredPosition)
			{
				return TaskResult.Running;
			}
			return TaskResult.Failure;
		}
		if (character.AtEndPosition() && character.Job.Position == character.DesiredPosition && character.AtJobSite())
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
