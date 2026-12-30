using Game.BehaviorTree;

namespace Game.Behaviors;

public class TravelThroughTunnelEntranceToRaider : Sequence<Character>
{
	public TravelThroughTunnelEntranceToRaider()
	{
		AddNode(new Condition<Character>(RaiderAtTunnelExit));
		AddNode(new TravelThroughTunnel());
	}

	private TaskResult RaiderAtTunnelExit(Character character, float dt)
	{
		if (!(GnomanEmpire.Instance.World.AIDirector.Faction(character.FactionID) is GoblinFaction { TunnelEntrance: not null } goblinFaction))
		{
			return TaskResult.Failure;
		}
		if (goblinFaction.TunnelEntrance.LinkedTunnel == null)
		{
			return TaskResult.Failure;
		}
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(character.CurrentNeedGoal.Position);
		MapCell cell2 = GnomanEmpire.Instance.Map.GetCell(goblinFaction.TunnelEntrance.LinkedTunnel.Position);
		if (cell.NavGraphNode != null && cell2.NavGraphNode != null && cell.NavGraphNode.NavGraphID == cell2.NavGraphNode.NavGraphID)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
