using Game.BehaviorTree;
using GameLibrary;

namespace Game.Behaviors;

public class LookForEngineerShop : Selector<Character>
{
	public LookForEngineerShop()
	{
		AddNode(new Condition<Character>(HaveEngineerShop));
		AddNode(new Action<Character>(FindEngineerShop));
	}

	private TaskResult HaveEngineerShop(Character character, float dt)
	{
		if (character.CurrentNeedGoal == null)
		{
			return TaskResult.Failure;
		}
		if (!(character.CurrentNeedGoal is Workshop workshop))
		{
			return TaskResult.Failure;
		}
		AutomatonSettings automatonSettings = GnomanEmpire.Instance.GameDefs.AutomatonSettings;
		if (workshop.WorkshopID == automatonSettings.RepairWorkshopID)
		{
			if (character.Job != null)
			{
				character.CancelJob();
			}
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult FindEngineerShop(Character character, float dt)
	{
		if (!(character is Automaton automaton))
		{
			return TaskResult.Running;
		}
		if (automaton.FindEngineerShop())
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
