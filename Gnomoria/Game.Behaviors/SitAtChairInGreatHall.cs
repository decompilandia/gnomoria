using Game.BehaviorTree;

namespace Game.Behaviors;

public class SitAtChairInGreatHall : Sequence<Character>
{
	private float mTime = 5f;

	public SitAtChairInGreatHall()
	{
		AddNode(new LookForChairInGreatHall());
		AddNode(new PathToChair());
		AddNode(new Action<Character>(Wait));
	}

	public TaskResult Wait(Character character, float dt)
	{
		mTime -= dt;
		if (mTime > 0f)
		{
			return TaskResult.Running;
		}
		mTime += 5f;
		character.CurrentNeedGoal = null;
		return TaskResult.Failure;
	}
}
