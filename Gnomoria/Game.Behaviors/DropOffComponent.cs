using Game.BehaviorTree;

namespace Game.Behaviors;

public class DropOffComponent : Sequence<Character>
{
	public DropOffComponent()
	{
		AddNode(new PathToDropOff());
		AddNode(new Action<Character>(DropComponent));
	}

	private TaskResult DropComponent(Character character, float dt)
	{
		Item item = character.Job.NextComponent();
		if (item == null)
		{
			return TaskResult.Failure;
		}
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		if (character.Body.HasItem(item))
		{
			character.DropItem(item);
			item.Claim(character);
			return TaskResult.Running;
		}
		return TaskResult.Failure;
	}
}
