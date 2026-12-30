using Game.BehaviorTree;

namespace Game.Behaviors;

public class TrackEnemy : Sequence<Character>
{
	public TrackEnemy()
	{
		AddNode(new Condition<Character>(CanTrackEnemy));
		AddNode(new PathToLastEnemyLocation());
	}

	private TaskResult CanTrackEnemy(Character character, float dt)
	{
		if (character.TrackEnemy)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
