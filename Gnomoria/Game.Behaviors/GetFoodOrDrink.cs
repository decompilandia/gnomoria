using Game.BehaviorTree;
using GameLibrary;

namespace Game.Behaviors;

public class GetFoodOrDrink : Selector<Character>
{
	public GetFoodOrDrink()
	{
		AddNode(new Condition<Character>(HaveFood));
		AddNode(new PickupNeedGoal());
	}

	private TaskResult HaveFood(Character character, float dt)
	{
		foreach (Item heldItem in character.Body.HeldItems)
		{
			if (IsItemFoodOrDrink(heldItem.ItemID))
			{
				character.CurrentNeedGoal = null;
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
