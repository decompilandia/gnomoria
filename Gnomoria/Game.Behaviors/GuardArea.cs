using Game.BehaviorTree;

namespace Game.Behaviors;

public class GuardArea : Sequence<Character>
{
	public GuardArea()
	{
		AddNode(new Condition<Character>(HaveGuardStation));
		AddNode(new TakeGuardPost());
		AddNode(new PerformJob());
	}

	private TaskResult HaveGuardStation(Character character, float dt)
	{
		if (!(character.Squad.Station is GuardStation))
		{
			return TaskResult.Failure;
		}
		return TaskResult.Success;
	}
}
