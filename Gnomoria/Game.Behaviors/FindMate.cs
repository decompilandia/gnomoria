using Game.BehaviorTree;

namespace Game.Behaviors;

public class FindMate : Selector<Character>
{
	public FindMate()
	{
		AddNode(new Condition<Character>(HaveMate));
		AddNode(new Action<Character>(FindNewMate));
	}

	public TaskResult HaveMate(Character character, float dt)
	{
		if (character.CurrentNeedGoal is Character)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	public TaskResult FindNewMate(Character character, float dt)
	{
		Character character2 = character.Pasture.FindMate();
		if (character2 == null)
		{
			return TaskResult.Failure;
		}
		character2.Claim(character);
		character.CurrentNeedGoal = character2;
		return TaskResult.Success;
	}
}
