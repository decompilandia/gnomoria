using Game.BehaviorTree;

namespace Game.Behaviors;

public class Refuel : Sequence<Character>
{
	public Refuel()
	{
		AddNode(new NeedsFuel());
		AddNode(new PathToNeedGoal());
		AddNode(new Action<Character>(AddFuel));
	}

	private TaskResult AddFuel(Character character, float dt)
	{
		if (!(character is Automaton automaton))
		{
			return TaskResult.Running;
		}
		Item fuel = automaton.CurrentNeedGoal as Item;
		if (automaton == null)
		{
			return TaskResult.Failure;
		}
		automaton.CurrentNeedGoal = null;
		automaton.AddFuel(fuel);
		return TaskResult.Success;
	}
}
