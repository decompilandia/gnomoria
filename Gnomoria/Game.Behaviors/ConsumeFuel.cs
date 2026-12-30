using Game.BehaviorTree;

namespace Game.Behaviors;

public class ConsumeFuel : Selector<Character>
{
	public ConsumeFuel()
	{
		AddNode(new Condition<Character>(IsNotPowered));
		AddNode(new Action<Character>(BurnFuel));
	}

	private TaskResult IsNotPowered(Character character, float dt)
	{
		if (!(character is Automaton automaton))
		{
			return TaskResult.Running;
		}
		if (automaton.IsPowered())
		{
			return TaskResult.Failure;
		}
		if (automaton.Job != null && automaton.Job.CancelWhenSleeping)
		{
			automaton.CancelJob();
		}
		return TaskResult.Success;
	}

	private TaskResult BurnFuel(Character character, float dt)
	{
		if (!(character is Automaton automaton))
		{
			return TaskResult.Running;
		}
		automaton.BurnFuel(dt);
		return TaskResult.Failure;
	}
}
