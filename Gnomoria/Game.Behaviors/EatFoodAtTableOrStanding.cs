using Game.BehaviorTree;
using GameLibrary;

namespace Game.Behaviors;

public class EatFoodAtTableOrStanding : Selector<Character>
{
	public EatFoodAtTableOrStanding()
	{
		AddNode(new LookForChairThenEatAtTable());
		AddNode(new Action<Character>(EatLikeABarbarian));
	}

	private TaskResult EatLikeABarbarian(Character character, float dt)
	{
		int num = 0;
		while (num < character.Body.HeldItems.Count)
		{
			Item item = character.Body.HeldItems[num];
			if (item.EffectAmount(ItemEffectType.Food) > 0f)
			{
				character.EatFood(item);
			}
			else
			{
				num++;
			}
		}
		character.CurrentNeedGoal = null;
		return TaskResult.Success;
	}
}
