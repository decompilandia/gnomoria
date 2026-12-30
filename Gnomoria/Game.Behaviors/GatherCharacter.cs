using Game.BehaviorTree;

namespace Game.Behaviors;

public class GatherCharacter : Selector<Character>
{
	public GatherCharacter()
	{
		AddNode(new Condition<Character>(IsCharacterNotRequired));
		AddNode(new FindCharacter());
	}

	private TaskResult IsCharacterNotRequired(Character character, float dt)
	{
		if (character.Job.RequiredCharacter == null)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
