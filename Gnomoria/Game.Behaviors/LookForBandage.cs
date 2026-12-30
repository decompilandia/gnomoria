using Game.BehaviorTree;
using GameLibrary;

namespace Game.Behaviors;

public class LookForBandage : Selector<Character>
{
	public LookForBandage()
	{
		AddNode(new Condition<Character>(HaveBandage));
		AddNode(new Action<Character>(FindBandage));
	}

	private TaskResult HaveBandage(Character character, float dt)
	{
		if (character.CurrentNeedGoal == null || !character.EntityHasEffect(character.CurrentNeedGoal, ItemEffectType.Heal))
		{
			return TaskResult.Failure;
		}
		if (character.Job != null)
		{
			character.CancelJob();
		}
		return TaskResult.Success;
	}

	private TaskResult FindBandage(Character character, float dt)
	{
		if (character.FindEntity(ItemEffectType.Heal))
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
