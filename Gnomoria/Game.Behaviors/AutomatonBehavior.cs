using Game.BehaviorTree;

namespace Game.Behaviors;

public class AutomatonBehavior : Selector<Character>
{
	public AutomatonBehavior()
	{
		AddNode(new ConsumeFuel());
		AddNode(new Condition<Character>(IsFalling));
		AddNode(new Refuel());
		AddNode(new SenseThreats());
		AddNode(new SatisfyDisassemble());
		AddNode(new SatisfyRepair());
		AddNode(new PerformMilitaryDuties());
		AddNode(new DoWork());
		AddNode(new IdleAtGreatHall());
		AddNode(new WanderInGeneral());
	}

	private TaskResult IsFalling(Character character, float dt)
	{
		if (character.IsFalling)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
