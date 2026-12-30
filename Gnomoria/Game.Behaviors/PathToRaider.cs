using Game.BehaviorTree;

namespace Game.Behaviors;

public class PathToRaider : Selector<Character>
{
	public PathToRaider()
	{
		AddNode(new PathToNeedGoal());
		AddNode(new TravelThroughTunnelEntranceToRaider());
		AddNode(new TravelThroughTunnelExitToRaider());
	}
}
