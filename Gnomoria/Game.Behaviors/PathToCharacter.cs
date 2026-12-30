using Game.BehaviorTree;

namespace Game.Behaviors;

public class PathToCharacter : Selector<Character>
{
	public PathToCharacter()
	{
		AddNode(new Condition<Character>(PathingToEndPos));
		AddNode(new Action<Character>(PathTo));
	}

	private TaskResult PathingToEndPos(Character character, float dt)
	{
		if (character.AtEndPosition() && (character.Position - character.Job.RequiredCharacter.Position).LengthSquared() <= 2f)
		{
			return TaskResult.Success;
		}
		if (character.Job.RequiredCharacter.Position == character.DesiredPosition)
		{
			return TaskResult.Running;
		}
		return TaskResult.Failure;
	}

	private TaskResult PathTo(Character character, float dt)
	{
		if (character.PathTo(character.Job.RequiredCharacter.Position, adjacent: false))
		{
			return TaskResult.Running;
		}
		character.CancelJob();
		return TaskResult.Failure;
	}
}
