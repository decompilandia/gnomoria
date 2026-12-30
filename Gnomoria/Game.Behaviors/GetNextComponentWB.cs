using System;
using Game.BehaviorTree;

namespace Game.Behaviors;

public class GetNextComponentWB : Sequence<Character>
{
	public GetNextComponentWB()
	{
		AddNode(new PathToNextComponent());
		AddNode(new Game.BehaviorTree.Action<Character>(PickupComponent));
	}

	private TaskResult PickupComponent(Character character, float dt)
	{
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
				AddItemToWheelbarrow(item, character.Job.Wheelbarrow);
				return TaskResult.Running;
			}
			if (@object is StorageContainer storageContainer && storageContainer.ContainedResources.Contains(item))
			{
				storageContainer.RemoveItem(item);
				AddItemToWheelbarrow(item, character.Job.Wheelbarrow);
				return TaskResult.Running;
			}
		}
		if (mapCell.EmbeddedWall is ConstructedContainer)
		{
			ConstructedContainer constructedContainer = mapCell.EmbeddedWall as ConstructedContainer;
			if (constructedContainer.Container.ContainedResources.Contains(item))
			{
				constructedContainer.Container.RemoveItem(item);
				AddItemToWheelbarrow(item, character.Job.Wheelbarrow);
				return TaskResult.Running;
			}
		}
		character.ComponentMissing();
		return TaskResult.Running;
	}

	private void AddItemToWheelbarrow(Item item, StorageContainer wheelbarrow)
	{
		wheelbarrow.CancelReservation();
		if (wheelbarrow.CanContain(item))
		{
			item.Cell().RemoveObject(item);
			item.InStockpile = false;
			if (item.Cell().Designation is Stockpile stockpile)
			{
				stockpile.RemoveItem(item);
			}
			wheelbarrow.AddItem(item);
		}
	}
}
