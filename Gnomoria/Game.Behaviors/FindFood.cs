using Game.BehaviorTree;
using GameLibrary;

namespace Game.Behaviors;

public class FindFood : Sequence<Character>
{
	public FindFood()
	{
		AddNode(new LookForFood());
		AddNode(new GetFood());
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
