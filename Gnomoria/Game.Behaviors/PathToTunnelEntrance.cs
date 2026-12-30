using Game.BehaviorTree;

namespace Game.Behaviors;

public class PathToTunnelEntrance : Selector<Character>
{
	public PathToTunnelEntrance()
	{
		AddNode(new Condition<Character>(PathingToTunnelEntrance));
		AddNode(new Action<Character>(PathTo));
	}

	private TaskResult PathTo(Character character, float dt)
	{
		if (!(GnomanEmpire.Instance.World.AIDirector.Faction(character.FactionID) is GoblinFaction { TunnelEntrance: var tunnelEntrance }))
		{
			return TaskResult.Failure;
		}
		if (tunnelEntrance == null)
		{
			return TaskResult.Failure;
		}
		if (character.PathTo(tunnelEntrance.Position, adjacent: false))
		{
			return TaskResult.Running;
		}
		return TaskResult.Failure;
	}

	private TaskResult PathingToTunnelEntrance(Character character, float dt)
	{
		if (!(GnomanEmpire.Instance.World.AIDirector.Faction(character.FactionID) is GoblinFaction { TunnelEntrance: var tunnelEntrance }))
		{
			return TaskResult.Failure;
		}
		if (tunnelEntrance == null)
		{
			return TaskResult.Failure;
		}
		if (character.Pathfinder.Pathing)
		{
			if (tunnelEntrance.Position == character.DesiredPosition)
			{
				return TaskResult.Running;
			}
			return TaskResult.Failure;
		}
		if (character.AtEndPosition() && tunnelEntrance.Position == character.DesiredPosition)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
