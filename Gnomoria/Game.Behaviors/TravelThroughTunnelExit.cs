using Game.BehaviorTree;

namespace Game.Behaviors;

public class TravelThroughTunnelExit : Sequence<Character>
{
	public TravelThroughTunnelExit()
	{
		AddNode(new Condition<Character>(EntranceIsOnDifferentNavGraph));
		AddNode(new PathToTunnelExit());
		AddNode(new Action<Character>(TravelToEntrance));
	}

	private TaskResult EntranceIsOnDifferentNavGraph(Character character, float dt)
	{
		if (!(GnomanEmpire.Instance.World.AIDirector.Faction(character.FactionID) is GoblinFaction { TunnelEntrance: not null } goblinFaction))
		{
			return TaskResult.Failure;
		}
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(goblinFaction.TunnelEntrance.Position);
		MapCell mapCell = character.Cell();
		if (cell != null && cell.NavGraphNode != null && mapCell.NavGraphNode != null && cell.NavGraphNode.NavGraphID != mapCell.NavGraphNode.NavGraphID)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult TravelToEntrance(Character character, float dt)
	{
		if (!(GnomanEmpire.Instance.World.AIDirector.Faction(character.FactionID) is GoblinFaction { TunnelEntrance: not null } goblinFaction))
		{
			return TaskResult.Failure;
		}
		if (goblinFaction.TunnelEntrance.LinkedTunnel == null)
		{
			return TaskResult.Failure;
		}
		if (goblinFaction.TunnelEntrance.LinkedTunnel.Position != character.Position)
		{
			return TaskResult.Failure;
		}
		character.MoveTo(goblinFaction.TunnelEntrance.Position, stopPathing: true);
		return TaskResult.Failure;
	}
}
