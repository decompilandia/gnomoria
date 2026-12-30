using Game.BehaviorTree;

namespace Game.Behaviors;

public class GatherTools : Selector<Character>
{
	public GatherTools()
	{
		AddNode(new Condition<Character>(NoToolRequired));
		AddNode(new Condition<Character>(HaveTool));
		AddNode(new EquipTool());
	}

	private TaskResult NoToolRequired(Character character, float dt)
	{
		if (!character.Job.ToolRequired())
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult HaveTool(Character character, float dt)
	{
		if (character.Body.HasItem(character.Job.ToolID))
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
