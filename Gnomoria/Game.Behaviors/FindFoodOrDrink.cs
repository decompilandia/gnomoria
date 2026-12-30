using System.Collections.Generic;
using System.Linq;
using Game.BehaviorTree;
using GameLibrary;

namespace Game.Behaviors;

public class FindFoodOrDrink : Selector<Character>
{
	public FindFoodOrDrink()
	{
		AddNode(new Condition<Character>(HaveFood));
		AddNode(new Condition<Character>(HasFoodNeedGoal));
		AddNode(new Action<Character>(LookForFoodAndDrink));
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

	private TaskResult HasFoodNeedGoal(Character character, float dt)
	{
		if (character.CurrentNeedGoal != null)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult LookForFoodAndDrink(Character character, float dt)
	{
		MantSettings mantSettings = GnomanEmpire.Instance.GameDefs.MantSettings;
		List<string> desirableItemIDs = mantSettings.DesirableItemIDs;
		List<Item> list = new List<Item>();
		StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
		foreach (string item3 in desirableItemIDs)
		{
			Item item2 = stockManager.FindClosestItem(character.Position, item3, "MATERIALID_NONE", ItemQuality.Poor, atLeastQuality: true, prioritizeQuality: false, prioritizeValue: true);
			if (item2 != null)
			{
				list.Add(item2);
			}
		}
		IOrderedEnumerable<Item> orderedEnumerable = list.OrderBy((Item item) => Map.DistanceSquaredWithBias(character.Position, item.Position));
		using (IEnumerator<Item> enumerator2 = orderedEnumerable.GetEnumerator())
		{
			if (enumerator2.MoveNext())
			{
				Item item2 = enumerator2.Current;
				character.CurrentNeedGoal = item2;
				item2.Claim(character);
				return TaskResult.Success;
			}
		}
		return TaskResult.Failure;
	}
}
