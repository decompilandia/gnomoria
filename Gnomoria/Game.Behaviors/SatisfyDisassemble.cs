using Game.BehaviorTree;

namespace Game.Behaviors;

public class SatisfyDisassemble : Sequence<Character>
{
	public SatisfyDisassemble()
	{
		AddNode(new Condition<Character>(NeedsDisassemble));
		AddNode(new PathToEngineerShop());
	}

	private TaskResult NeedsDisassemble(Character character, float dt)
	{
		if (!(character is Automaton automaton))
		{
			return TaskResult.Running;
		}
		if (automaton.WaitingToDisassemble())
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
