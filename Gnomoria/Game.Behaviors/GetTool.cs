using Game.BehaviorTree;

namespace Game.Behaviors;

public class GetTool : Sequence<Character>
{
	public GetTool()
	{
		AddNode(new PathToNeedGoal());
		AddNode(new FreeHandsForItem());
		AddNode(new Action<Character>(EquipTool));
	}

	private TaskResult EquipTool(Character character, float dt)
	{
		Item item = character.CurrentNeedGoal as Item;
		if (!character.PickupItem(item) && item.ClaimedBy == character)
		{
			item.Abandon();
		}
		character.CurrentNeedGoal = null;
		return TaskResult.Success;
	}
}
