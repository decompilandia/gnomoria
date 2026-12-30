using Game.BehaviorTree;

namespace Game.Behaviors;

public class LayEgg : Sequence<Character>
{
	public LayEgg()
	{
		AddNode(new Condition<Character>(IsBeetle));
		AddNode(new Condition<Character>(ShouldLayEgg));
		AddNode(new MakeCocoon());
		AddNode(new PerformJob());
	}

	private TaskResult IsBeetle(Character character, float dt)
	{
		if (character is Beetle)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult ShouldLayEgg(Character character, float dt)
	{
		if ((character as Beetle).ShouldLayEgg)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
