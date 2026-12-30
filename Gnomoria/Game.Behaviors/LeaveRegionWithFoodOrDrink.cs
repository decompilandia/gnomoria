using Game.BehaviorTree;
using GameLibrary;

namespace Game.Behaviors;

public class LeaveRegionWithFoodOrDrink : Sequence<Character>
{
	public LeaveRegionWithFoodOrDrink()
	{
		AddNode(new Condition<Character>(HaveFood));
		AddNode(new TryToLeaveWithItem());
		AddNode(new PerformJob());
	}

	private TaskResult HaveFood(Character character, float dt)
	{
		foreach (Item heldItem in character.Body.HeldItems)
		{
			if (IsItemFoodOrDrink(heldItem.ItemID))
			{
				return TaskResult.Success;
			}
		}
		return TaskResult.Failure;
	}

	private bool IsItemFoodOrDrink(string itemID)
	{
		MantSettings mantSettings = GnomanEmpire.Instance.GameDefs.MantSettings;
		return mantSettings.DesirableItemIDs.Contains(itemID);
	}
}
