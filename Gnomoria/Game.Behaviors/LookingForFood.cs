using Game.BehaviorTree;

namespace Game.Behaviors;

public class LookingForFood : Sequence<Character>
{
	public LookingForFood()
	{
		AddNode(new Condition<Character>(IsLookingForFood));
		AddNode(new GetFedOrFeedSelfAtTable());
	}

	private TaskResult IsLookingForFood(Character character, float dt)
	{
		if (character.Body.IsLookingForFood && !character.Body.IsStarving)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
