using Game.BehaviorTree;

namespace Game.Behaviors;

public class SatisfyWounds : Sequence<Character>
{
	public SatisfyWounds()
	{
		AddNode(new Condition<Character>(NeedsBandage));
		AddNode(new BandageWound());
	}

	private TaskResult NeedsBandage(Character character, float dt)
	{
		if (character.Body.NeedsBandage())
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
