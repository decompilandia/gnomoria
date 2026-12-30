using Game.BehaviorTree;
using GameLibrary;

namespace Game.Behaviors;

public class NeedsFuel : Selector<Character>
{
	public NeedsFuel()
	{
		AddNode(new Action<Character>(FindFuelIfLow));
		AddNode(new Condition<Character>(HasFuelNeed));
	}

	private TaskResult FindFuelIfLow(Character character, float dt)
	{
		if (!(character is Automaton automaton))
		{
			return TaskResult.Running;
		}
		if (automaton.IsLowPower())
		{
			automaton.FindFuelIfLow();
		}
		return TaskResult.Failure;
	}

	private TaskResult HasFuelNeed(Character character, float dt)
	{
		if (!(character is Automaton automaton))
		{
			return TaskResult.Running;
		}
		if (automaton.CurrentNeedGoal == null || !(automaton.CurrentNeedGoal is Item))
		{
			return TaskResult.Failure;
		}
		AutomatonSettings automatonSettings = GnomanEmpire.Instance.GameDefs.AutomatonSettings;
		Item item = automaton.CurrentNeedGoal as Item;
		if (item.ItemID == automatonSettings.FuelItemID)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
