using Game.BehaviorTree;

namespace Game.Behaviors;

public class MakeBabies : Sequence<Character>
{
	public MakeBabies()
	{
		AddNode(new FindMate());
		AddNode(new PathToMate());
		AddNode(new Action<Character>(Mate));
	}

	public TaskResult Mate(Character character, float dt)
	{
		Character mate = character.CurrentNeedGoal as Character;
		character.CurrentNeedGoal = null;
		if (character.Body.Impregnate(mate))
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
