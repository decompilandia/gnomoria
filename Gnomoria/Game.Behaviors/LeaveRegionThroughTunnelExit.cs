using Game.BehaviorTree;

namespace Game.Behaviors;

public class LeaveRegionThroughTunnelExit : Sequence<Character>
{
	public LeaveRegionThroughTunnelExit()
	{
		AddNode(new Condition<Character>(HasTunnelExit));
		AddNode(new TravelThroughTunnelExit());
	}

	private TaskResult HasTunnelExit(Character character, float dt)
	{
		if (!(GnomanEmpire.Instance.World.AIDirector.Faction(character.FactionID) is GoblinFaction { TunnelEntrance: not null } goblinFaction))
		{
			return TaskResult.Failure;
		}
		if (goblinFaction.TunnelEntrance.LinkedTunnel != null)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
