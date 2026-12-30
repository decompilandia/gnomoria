using Game.BehaviorTree;

namespace Game.Behaviors;

public class WanderInGreatHall : Selector<Character>
{
	private float mTime = 1f;

	public WanderInGreatHall()
	{
		AddNode(new Condition<Character>(Pathing));
		AddNode(new Action<Character>(Wait));
		AddNode(new Action<Character>(PathToGreatHall));
	}

	public TaskResult Pathing(Character character, float dt)
	{
		if (character.Pathfinder.Pathing)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	public TaskResult PathToGreatHall(Character character, float dt)
	{
		if (character.PathTo(GnomanEmpire.Instance.Fortress.RoomManager.GreatHall.RandomPosition(), adjacent: false))
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	public TaskResult Wait(Character character, float dt)
	{
		mTime -= dt;
		if (mTime > 0f)
		{
			return TaskResult.Running;
		}
		mTime += 1f;
		return TaskResult.Failure;
	}
}
