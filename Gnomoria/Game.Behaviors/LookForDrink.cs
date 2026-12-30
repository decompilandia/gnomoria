using Game.BehaviorTree;
using GameLibrary;

namespace Game.Behaviors;

public class LookForDrink : Selector<Character>
{
	public LookForDrink()
	{
		AddNode(new Condition<Character>(HaveDrink));
		AddNode(new Action<Character>(FindDrink));
	}

	private TaskResult HaveDrink(Character character, float dt)
	{
		if (character.CurrentNeedGoal == null || !character.EntityHasEffect(character.CurrentNeedGoal, ItemEffectType.Drink))
		{
			return TaskResult.Failure;
		}
		if (character.Job != null)
		{
			character.CancelJob();
		}
		return TaskResult.Success;
	}

	private TaskResult FindDrink(Character character, float dt)
	{
		if (character.FindEntity(ItemEffectType.Drink))
		{
			character.Body.LookingForDrink();
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
