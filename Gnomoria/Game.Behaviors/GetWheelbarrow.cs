using Game.BehaviorTree;

namespace Game.Behaviors;

public class GetWheelbarrow : Sequence<Character>
{
	public GetWheelbarrow()
	{
		AddNode(new PathToWheelbarrow());
		AddNode(new FreeHandsForItem());
		AddNode(new Action<Character>(PickupWheelbarrow));
	}

	private TaskResult PickupWheelbarrow(Character character, float dt)
	{
		if (character.Job.Wheelbarrow == null)
		{
			return TaskResult.Failure;
		}
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		MapCell mapCell = character.Cell();
		foreach (GameEntity @object in mapCell.Objects)
		{
			Item item = @object as Item;
			if (item == character.Job.Wheelbarrow)
			{
				character.PickupItem(character.Job.Wheelbarrow);
				return TaskResult.Success;
			}
		}
		return TaskResult.Failure;
	}
}
