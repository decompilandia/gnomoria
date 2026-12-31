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
		int eatGuard = 0;
		while (num < character.Body.HeldItems.Count)
		{
			if (++eatGuard > 4096)
			{
				FreezeWatchdog.BoundHit("EatFoodAtTableOrStanding.EatLikeABarbarian", eatGuard, "held=" + character.Body.HeldItems.Count);
				break;
			}
			Item item = character.Body.HeldItems[num];
			if (item.EffectAmount(ItemEffectType.Food) > 0f)
			{
				int before = character.Body.HeldItems.Count;
				character.EatFood(item);
				if (character.Body.HeldItems.Count >= before)
				{
					FreezeWatchdog.BoundHit("EatFoodAtTableOrStanding.EatLikeABarbarian.stuck", eatGuard, "item=" + item.ItemID);
					break;
				}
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
