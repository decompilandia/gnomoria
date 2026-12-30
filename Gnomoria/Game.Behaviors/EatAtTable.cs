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
