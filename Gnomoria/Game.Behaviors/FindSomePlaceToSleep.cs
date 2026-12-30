using Game.BehaviorTree;

namespace Game.Behaviors;

public class FindSomePlaceToSleep : Selector<Character>
{
	public FindSomePlaceToSleep()
	{
		AddNode(new FindBed());
		AddNode(new Action<Character>(PassOut));
	}

	private TaskResult PassOut(Character character, float dt)
	{
		character.PassedOut();
		return TaskResult.Success;
	}
}
