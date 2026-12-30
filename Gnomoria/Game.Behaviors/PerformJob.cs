using Game.BehaviorTree;
using GameLibrary;

namespace Game.Behaviors;

public class PerformJob : Sequence<Character>
{
	public PerformJob()
	{
		AddNode(new Condition<Character>(IsNotSuspended));
		AddNode(new Condition<Character>(CanPerformJob));
		AddNode(new Condition<Character>(NotSatisfyingNeed));
		AddNode(new GatherTools());
		AddNode(new GatherComponents());
		AddNode(new GatherCharacter());
		AddNode(new PathToJobSite());
		AddNode(new Action<Character>(ProgressJob));
		AddNode(new Action<Character>(CompleteJob));
	}

	private TaskResult IsNotSuspended(Character character, float dt)
	{
		if (character.Job.IsSuspended())
		{
			character.CancelJob();
			return TaskResult.Failure;
		}
		return TaskResult.Success;
	}

	private TaskResult CanPerformJob(Character character, float dt)
	{
		if (!character.Mind.IsSkillAllowed(character.Job.SkillUsed))
		{
			character.CancelJob();
			return TaskResult.Failure;
		}
		if (character.Job.Type == JobType.SoundAlarm)
		{
			SoundAlarm soundAlarm = character.Job as SoundAlarm;
			if (soundAlarm.AlarmStatus == (bool)GnomanEmpire.Instance.Fortress.LockDown)
			{
				character.KillJob();
				return TaskResult.Failure;
			}
		}
		return TaskResult.Success;
	}

	private TaskResult NotSatisfyingNeed(Character character, float dt)
	{
		if (character.CurrentNeedGoal != null && character.CurrentNeedGoal is Item item && (!character.Job.ToolRequired() || character.Job.ToolID != item.ItemID))
		{
			character.CancelJob();
			return TaskResult.Failure;
		}
		return TaskResult.Success;
	}

	private TaskResult ProgressJob(Character character, float dt)
	{
		if (character.ProgressJob(dt))
		{
			return TaskResult.Success;
		}
		return TaskResult.Running;
	}

	private TaskResult CompleteJob(Character character, float dt)
	{
		character.CompleteJob();
		return TaskResult.Success;
	}
}
