using Game.BehaviorTree;
using GameLibrary;

namespace Game.Behaviors;

public class EatAtTable : Sequence<Character>
{
	private float mTime = 3f;

	public EatAtTable()
	{
		AddNode(new PathToChair());
		AddNode(new Action<Character>(Wait));
		AddNode(new Action<Character>(EatInComfort));
	}

	public TaskResult Wait(Character character, float dt)
	{
		mTime -= dt;
		if (mTime > 0f)
		{
			return TaskResult.Running;
		}
		mTime += 3f;
		return TaskResult.Success;
	}

	private TaskResult EatInComfort(Character character, float dt)
	{
		int num = 0;
		int eatGuard = 0;
		while (num < character.Body.HeldItems.Count)
		{
			if (++eatGuard > 4096)
			{
				FreezeWatchdog.BoundHit("EatAtTable.EatInComfort", eatGuard, "held=" + character.Body.HeldItems.Count);
				break;
			}
			Item item = character.Body.HeldItems[num];
			if (item.EffectAmount(ItemEffectType.Food) > 0f)
			{
				int before = character.Body.HeldItems.Count;
				character.EatFood(item);
				if (character.Body.HeldItems.Count >= before)
				{
					FreezeWatchdog.BoundHit("EatAtTable.EatInComfort.stuck", eatGuard, "item=" + item.ItemID);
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
