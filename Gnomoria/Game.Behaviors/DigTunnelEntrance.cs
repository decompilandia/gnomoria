using Game.BehaviorTree;

namespace Game.Behaviors;

public class DigTunnelEntrance : Selector<Character>
{
	public DigTunnelEntrance()
	{
		AddNode(new Condition<Character>(HasTunnelEntrance));
		AddNode(new Action<Character>(CreateTunnelEntrance));
	}

	private TaskResult HasTunnelEntrance(Character character, float dt)
	{
		if (!(character is Tunneler tunneler))
		{
			return TaskResult.Failure;
		}
		if (tunneler.GetTunnelEntrance() != null)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult CreateTunnelEntrance(Character character, float dt)
	{
		if (!(character is Tunneler tunneler))
		{
			return TaskResult.Failure;
		}
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(character.Position);
		if (!cell.HasFloor() || cell.HasWall() || cell.HasRamp())
		{
			return TaskResult.Failure;
		}
		tunneler.DigTunnelEntrance(character.Position);
		return TaskResult.Success;
	}
}
