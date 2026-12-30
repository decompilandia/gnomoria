using System.Collections.Generic;
using System.Linq;
using Game.BehaviorTree;
using GameLibrary;

namespace Game.Behaviors;

public class FindValuable : Selector<Character>
{
	public FindValuable()
	{
		AddNode(new Condition<Character>(HaveValuable));
		AddNode(new Condition<Character>(HasValuableNeedGoal));
		AddNode(new Action<Character>(LookForValuable));
	}

	private TaskResult HaveValuable(Character character, float dt)
	{
		foreach (Item heldItem in character.Body.HeldItems)
		{
			if (GoblinFaction.IsItemValuable(heldItem.ItemID))
			{
				character.CurrentNeedGoal = null;
				return TaskResult.Success;
			}
		}
		return TaskResult.Failure;
	}

	private TaskResult HasValuableNeedGoal(Character character, float dt)
	{
		if (character.CurrentNeedGoal != null)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult LookForValuable(Character character, float dt)
	{
		GoblinSettings goblinSettings = GnomanEmpire.Instance.GameDefs.GoblinSettings;
		List<string> desirableItemIDs = goblinSettings.DesirableItemIDs;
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
		List<Item> list2 = list.OrderByDescending((Item item) => item.Value()).ToList();
		if (list2.Count > 0)
		{
			character.CurrentNeedGoal = list2[0];
			list2[0].Claim(character);
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
