using Game.BehaviorTree;

namespace Game.Behaviors;

public class FindCharacter : Sequence<Character>
{
	public FindCharacter()
	{
		AddNode(new Condition<Character>(IsCharacterAlive));
		AddNode(new LeadCharacter());
	}

	private TaskResult IsCharacterAlive(Character character, float dt)
	{
		if (character.Job.RequiredCharacter.Body == null || character.Job.RequiredCharacter.Body.IsDead)
		{
			character.CancelJob();
			return TaskResult.Failure;
		}
		return TaskResult.Success;
	}
}
