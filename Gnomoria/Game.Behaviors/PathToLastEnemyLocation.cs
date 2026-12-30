using Game.BehaviorTree;

namespace Game.Behaviors;

public class PathToLastEnemyLocation : Selector<Character>
{
	public PathToLastEnemyLocation()
	{
		AddNode(new Condition<Character>(PathingToLocation));
		AddNode(new Action<Character>(PathTo));
	}

	private TaskResult PathTo(Character character, float dt)
	{
		if (character.PathTo(character.LastEnemyLocation, adjacent: false))
		{
			return TaskResult.Running;
		}
		character.TrackEnemy = false;
		return TaskResult.Failure;
	}

	private TaskResult PathingToLocation(Character character, float dt)
	{
		if (character.Pathfinder.Pathing)
		{
			if (character.LastEnemyLocation == character.DesiredPosition)
			{
				return TaskResult.Running;
			}
			return TaskResult.Failure;
		}
		if (character.AtEndPosition() && character.LastEnemyLocation == character.DesiredPosition)
		{
			character.TrackEnemy = false;
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
