using Game.BehaviorTree;

namespace Game.Behaviors;

public class PlayerCharacterBehavior : Selector<Character>
{
	public PlayerCharacterBehavior()
	{
		AddNode(new UnconsciousThought());
		AddNode(new SatisfyBreathing());
		AddNode(new Condition<Character>(IsFalling));
		AddNode(new RetreatToWork());
		AddNode(new SenseThreats());
		AddNode(new SatisfyWounds());
		AddNode(new SatisfyDyingOfThirst());
		AddNode(new SatisfyStarvation());
		AddNode(new SatisfyExhaustion());
		AddNode(new SeekMedicalHelp());
		AddNode(new PerformMilitaryDuties());
		AddNode(new DoWork());
		AddNode(new SatisfyThirst());
		AddNode(new SatisfyHunger());
		AddNode(new SatisfyTiredness());
		AddNode(new IdleAtGreatHall());
		AddNode(new WanderInGeneral());
	}

	private TaskResult IsFalling(Character character, float dt)
	{
		if (character.IsFalling)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
