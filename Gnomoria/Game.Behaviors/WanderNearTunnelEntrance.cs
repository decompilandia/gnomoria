using Game.BehaviorTree;

namespace Game.Behaviors;

public class WanderNearTunnelEntrance : Sequence<Character>
{
	public WanderNearTunnelEntrance()
	{
		AddNode(new Condition<Character>(NotClaimed));
		AddNode(new Condition<Character>(HasTunnelEntrance));
		AddNode(new TunnelEntranceWander());
	}

	private TaskResult NotClaimed(Character character, float dt)
	{
		if (!character.Claimed)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult HasTunnelEntrance(Character character, float dt)
	{
		if (!(GnomanEmpire.Instance.World.AIDirector.Faction(character.FactionID) is GoblinFaction { TunnelEntrance: not null }))
		{
			return TaskResult.Failure;
		}
		return TaskResult.Success;
	}
}
