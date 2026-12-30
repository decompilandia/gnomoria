using Game.BehaviorTree;

namespace Game.Behaviors;

public class PerformMilitaryDuty : Selector<Character>
{
	public PerformMilitaryDuty()
	{
		AddNode(new EquipItems());
		AddNode(new LookForTarget());
		AddNode(new TrainCombat());
		AddNode(new GuardArea());
		AddNode(new FollowPatrolRoute());
	}
}
