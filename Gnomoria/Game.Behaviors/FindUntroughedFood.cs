using System.Collections.Generic;
using Game.BehaviorTree;

namespace Game.Behaviors;

public class FindUntroughedFood : Selector<Character>
{
	public FindUntroughedFood()
	{
		AddNode(new Condition<Character>(HaveFood));
		AddNode(new Action<Character>(GetFood));
	}

	private TaskResult HaveFood(Character character, float dt)
	{
		if (character.CurrentNeedGoal is Item item && character.RaceDef.AdditionalDiet.ContainsKey(item.ItemID))
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult GetFood(Character character, float dt)
	{
		StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
		foreach (KeyValuePair<string, float> item2 in character.RaceDef.AdditionalDiet)
		{
			Item item = stockManager.FindClosestItem(character.Position, item2.Key, "MATERIALID_NONE");
			if (item != null)
			{
				character.CurrentNeedGoal = item;
				item.Claim(character);
				return TaskResult.Success;
			}
		}
		return TaskResult.Failure;
	}
}
