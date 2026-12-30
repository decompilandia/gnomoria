using Game.BehaviorTree;
using GameLibrary;

namespace Game.Behaviors;

public class LookForBed : Selector<Character>
{
	public LookForBed()
	{
		AddNode(new Condition<Character>(HaveBed));
		AddNode(new Action<Character>(FindBed));
	}

	private TaskResult HaveBed(Character character, float dt)
	{
		if (character.CurrentNeedGoal == null || !character.EntityHasEffect(character.CurrentNeedGoal, ItemEffectType.Sleep))
		{
			return TaskResult.Failure;
		}
		if (character.Job != null)
		{
			character.CancelJob();
		}
		return TaskResult.Success;
	}

	private TaskResult FindBed(Character character, float dt)
	{
		if (!GnomanEmpire.Instance.Map.IsWalkable(character.Position) && !character.Cell().HasFloor())
		{
			return TaskResult.Running;
		}
		if (character.FindEntity(ItemEffectType.Sleep))
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult PassOut(Character character, float dt)
	{
		character.PassedOut();
		return TaskResult.Failure;
	}
}
