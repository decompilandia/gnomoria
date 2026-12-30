using Game.BehaviorTree;

namespace Game.Behaviors;

public class FindTrough : Selector<Character>
{
	public FindTrough()
	{
		AddNode(new Condition<Character>(HaveTrough));
		AddNode(new Action<Character>(GetTrough));
	}

	private TaskResult HaveTrough(Character character, float dt)
	{
		if (character.CurrentNeedGoal is Trough trough && trough.ContainedResources.Count > 0)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult GetTrough(Character character, float dt)
	{
		Trough trough = character.Pasture.FindAvailableTrough(character);
		if (trough != null)
		{
			character.CurrentNeedGoal = trough;
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
