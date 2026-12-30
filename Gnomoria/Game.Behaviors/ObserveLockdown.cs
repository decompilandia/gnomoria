using Game.BehaviorTree;

namespace Game.Behaviors;

public class ObserveLockdown : Sequence<Character>
{
	public ObserveLockdown()
	{
		AddNode(new Condition<Character>(IsFortressInLockdown));
		AddNode(new Condition<Character>(IsNotSoundingAlarm));
		AddNode(new Action<Character>(CancelJob));
		AddNode(new Action<Character>(FindAlarmJob));
		AddNode(new HandleLockdown());
	}

	private TaskResult IsFortressInLockdown(Character character, float dt)
	{
		if ((bool)GnomanEmpire.Instance.Fortress.LockDown)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult IsNotSoundingAlarm(Character character, float dt)
	{
		if (character.Job == null || !(character.Job is SoundAlarm))
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult CancelJob(Character character, float dt)
	{
		if (character.Job != null)
		{
			character.CancelJob();
		}
		return TaskResult.Success;
	}

	private TaskResult FindAlarmJob(Character character, float dt)
	{
		if (character.FindJob())
		{
			return TaskResult.Failure;
		}
		return TaskResult.Success;
	}
}
