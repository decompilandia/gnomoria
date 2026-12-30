using Game.BehaviorTree;

namespace Game.Behaviors;

public class LeaveRegionAtNight : Sequence<Character>
{
	public LeaveRegionAtNight()
	{
		AddNode(new Condition<Character>(IsNight));
		AddNode(new TryToLeave());
		AddNode(new PerformJob());
	}

	private TaskResult IsNight(Character character, float dt)
	{
		if (!GnomanEmpire.Instance.Region.IsDayTime())
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
