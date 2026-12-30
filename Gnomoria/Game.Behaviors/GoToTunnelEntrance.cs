using Game.BehaviorTree;

namespace Game.Behaviors;

public class GoToTunnelEntrance : Sequence<Character>
{
	public GoToTunnelEntrance()
	{
		AddNode(new Condition<Character>(NotAtTunnelEntrance));
		AddNode(new PathToTunnelEntrance());
	}

	private TaskResult NotAtTunnelEntrance(Character character, float dt)
	{
		if (!(GnomanEmpire.Instance.World.AIDirector.Faction(character.FactionID) is GoblinFaction { TunnelEntrance: var tunnelEntrance }))
		{
			return TaskResult.Failure;
		}
		if (tunnelEntrance == null)
		{
			return TaskResult.Failure;
		}
		if (tunnelEntrance.Position != character.Position)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
