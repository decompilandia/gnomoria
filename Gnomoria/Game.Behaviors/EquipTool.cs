using Game.BehaviorTree;

namespace Game.Behaviors;

public class EquipTool : Sequence<Character>
{
	public EquipTool()
	{
		AddNode(new LookForTool());
		AddNode(new GetTool());
	}
}
