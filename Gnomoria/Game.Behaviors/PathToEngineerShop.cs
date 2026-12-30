using Game.BehaviorTree;

namespace Game.Behaviors;

public class PathToEngineerShop : Sequence<Character>
{
	public PathToEngineerShop()
	{
		AddNode(new LookForEngineerShop());
		AddNode(new PathToWorkshopNeedGoal());
	}
}
