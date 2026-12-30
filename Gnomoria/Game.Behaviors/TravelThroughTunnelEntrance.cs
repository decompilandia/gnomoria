using Game.BehaviorTree;

namespace Game.Behaviors;

public class TravelThroughTunnelEntrance : Sequence<Character>
{
	public TravelThroughTunnelEntrance()
	{
		AddNode(new Condition<Character>(ExitIsOnDifferentNavGraph));
		AddNode(new PathToTunnelEntrance());
		AddNode(new Action<Character>(TravelToExit));
	}

	private TaskResult ExitIsOnDifferentNavGraph(Character character, float dt)
	{
		if (!(GnomanEmpire.Instance.World.AIDirector.Faction(character.FactionID) is GoblinFaction { TunnelEntrance: not null } goblinFaction))
		{
			return TaskResult.Failure;
		}
		if (goblinFaction.TunnelEntrance.LinkedTunnel == null)
		{
			return TaskResult.Failure;
		}
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(goblinFaction.TunnelEntrance.LinkedTunnel.Position);
		MapCell mapCell = character.Cell();
		if (cell != null && cell.NavGraphNode != null && mapCell.NavGraphNode != null && cell.NavGraphNode.NavGraphID != mapCell.NavGraphNode.NavGraphID)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult TravelToExit(Character character, float dt)
	{
		if (!(GnomanEmpire.Instance.World.AIDirector.Faction(character.FactionID) is GoblinFaction { TunnelEntrance: not null } goblinFaction))
		{
			return TaskResult.Failure;
		}
		if (goblinFaction.TunnelEntrance.Position != character.Position)
		{
			return TaskResult.Failure;
		}
		if (goblinFaction.TunnelEntrance.LinkedTunnel == null)
		{
			return TaskResult.Failure;
		}
		character.MoveTo(goblinFaction.TunnelEntrance.LinkedTunnel.Position, stopPathing: true);
		return TaskResult.Failure;
	}
}
