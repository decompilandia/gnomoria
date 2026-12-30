using System;
using Game.BehaviorTree;

namespace Game.Behaviors;

public class GetNextComponent : Sequence<Character>
{
	public GetNextComponent()
	{
		AddNode(new PathToNextComponent());
		AddNode(new FreeHandsForItem());
		AddNode(new Game.BehaviorTree.Action<Character>(PickupComponent));
	}

	private TaskResult PickupComponent(Character character, float dt)
	{
		if (character.Job == null)
		{
			return TaskResult.Failure;
		}
		Item item = character.Job.NextComponent();
		if (item == null)
		{
			return TaskResult.Failure;
		}
		if (!item.IsValid())
		{
			Console.Write("Component not valid");
		}
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		MapCell mapCell = character.Cell();
		foreach (GameEntity @object in mapCell.Objects)
		{
			Item item2 = @object as Item;
			if (item2 == item)
			{
				character.PickupItem(item2);
				character.Job.PickingUpComponent(item2);
				return TaskResult.Success;
			}
			if (@object is StorageContainer storageContainer && storageContainer.ContainedResources.Contains(item))
			{
				storageContainer.RemoveItem(item);
				character.PickupItem(item);
				character.Job.PickingUpComponent(item);
				return TaskResult.Success;
			}
		}
		if (mapCell.EmbeddedWall is ConstructedContainer)
		{
			ConstructedContainer constructedContainer = mapCell.EmbeddedWall as ConstructedContainer;
			if (constructedContainer.Container.ContainedResources.Contains(item))
			{
				constructedContainer.Container.RemoveItem(item);
				character.PickupItem(item);
				character.Job.PickingUpComponent(item);
				return TaskResult.Success;
			}
		}
		character.ComponentMissing();
		return TaskResult.Running;
	}
}
