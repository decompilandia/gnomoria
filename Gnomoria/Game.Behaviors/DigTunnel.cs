using Game.BehaviorTree;

namespace Game.Behaviors;

public class DigTunnel : Sequence<Character>
{
	public DigTunnel()
	{
		AddNode(new Condition<Character>(NotCompleted));
		AddNode(new DigTunnelEntrance());
		AddNode(new DigTunnelExit());
	}

	private TaskResult NotCompleted(Character character, float dt)
	{
		if (!(character is Tunneler tunneler))
		{
			return TaskResult.Failure;
		}
		if (tunneler.GetTunnelExit() != null)
		{
			return TaskResult.Failure;
		}
		return TaskResult.Success;
	}
}
