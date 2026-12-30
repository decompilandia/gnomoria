using Game.BehaviorTree;

namespace Game.Behaviors;

public class LeadCharacter : Selector<Character>
{
	public LeadCharacter()
	{
		AddNode(new Condition<Character>(IsNearCharacter));
		AddNode(new PathToCharacter());
	}

	private TaskResult IsNearCharacter(Character character, float dt)
	{
		if ((character.Position - character.Job.RequiredCharacter.Position).LengthSquared() <= 2f)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
