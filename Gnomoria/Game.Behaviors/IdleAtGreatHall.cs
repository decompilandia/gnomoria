using Game.BehaviorTree;

namespace Game.Behaviors;

public class IdleAtGreatHall : Sequence<Character>
{
	public IdleAtGreatHall()
	{
		AddNode(new Condition<Character>(HaveGreatHall));
		AddNode(new Condition<Character>(CanReach));
		AddNode(new MoveToGreatHall());
	}

	private TaskResult HaveGreatHall(Character character, float dt)
	{
		if (GnomanEmpire.Instance.Fortress.RoomManager.GreatHall != null)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	public TaskResult CanReach(Character character, float dt)
	{
		if (character.CanReach(GnomanEmpire.Instance.Fortress.RoomManager.GreatHall.RandomPosition(), adjacent: false))
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
