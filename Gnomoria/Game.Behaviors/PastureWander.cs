using Game.BehaviorTree;

namespace Game.Behaviors;

public class PastureWander : Selector<Character>
{
	private float mTime = 1f;

	public PastureWander()
	{
		AddNode(new Condition<Character>(Pathing));
		AddNode(new Action<Character>(Wait));
		AddNode(new Action<Character>(PathInPasture));
	}

	public TaskResult Pathing(Character character, float dt)
	{
		if (character.Pathfinder.Pathing)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	public TaskResult PathInPasture(Character character, float dt)
	{
		character.PathTo(character.Pasture.RandomPosition(), adjacent: false);
		return TaskResult.Success;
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
