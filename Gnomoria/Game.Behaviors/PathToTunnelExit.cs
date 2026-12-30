using Game.BehaviorTree;

namespace Game.Behaviors;

public class PathToTunnelExit : Selector<Character>
{
	public PathToTunnelExit()
	{
		AddNode(new Condition<Character>(PathingToTunnelExit));
		AddNode(new Action<Character>(PathTo));
	}

	private TaskResult PathTo(Character character, float dt)
	{
		if (!(GnomanEmpire.Instance.World.AIDirector.Faction(character.FactionID) is GoblinFaction { TunnelEntrance: not null } goblinFaction))
		{
			return TaskResult.Failure;
		}
		GoblinTunnel linkedTunnel = goblinFaction.TunnelEntrance.LinkedTunnel;
		if (linkedTunnel == null)
		{
			return TaskResult.Failure;
		}
		if (character.PathTo(linkedTunnel.Position, adjacent: false))
		{
			return TaskResult.Running;
		}
		return TaskResult.Failure;
	}

	private TaskResult PathingToTunnelExit(Character character, float dt)
	{
		if (!(GnomanEmpire.Instance.World.AIDirector.Faction(character.FactionID) is GoblinFaction { TunnelEntrance: not null } goblinFaction))
		{
			return TaskResult.Failure;
		}
		GoblinTunnel linkedTunnel = goblinFaction.TunnelEntrance.LinkedTunnel;
		if (linkedTunnel == null)
		{
			return TaskResult.Failure;
		}
		if (character.Pathfinder.Pathing)
		{
			if (linkedTunnel.Position == character.DesiredPosition)
			{
				return TaskResult.Running;
			}
			return TaskResult.Failure;
		}
		if (character.AtEndPosition() && linkedTunnel.Position == character.DesiredPosition)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
