using Game.BehaviorTree;

namespace Game.Behaviors;

public class LookForTool : Selector<Character>
{
	public LookForTool()
	{
		AddNode(new Condition<Character>(FoundTool));
		AddNode(new Action<Character>(FindTool));
	}

	private TaskResult FoundTool(Character character, float dt)
	{
		if (character.CurrentNeedGoal != null && character.CurrentNeedGoal is Item item && item.ItemID == character.Job.ToolID)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult FindTool(Character character, float dt)
	{
		Item item = character.Job.FindTool();
		if (item != null)
		{
			character.CurrentNeedGoal = item;
			item.Claim(character);
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
