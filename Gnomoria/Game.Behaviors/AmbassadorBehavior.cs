using Game.BehaviorTree;

namespace Game.Behaviors;

public class AmbassadorBehavior : Selector<Character>
{
	public AmbassadorBehavior()
	{
		AddNode(new UnconsciousThought());
		AddNode(new SatisfyBreathing());
		AddNode(new SenseThreats());
		AddNode(new SatisfyWounds());
		AddNode(new SatisfyDyingOfThirst());
		AddNode(new SatisfyStarvation());
		AddNode(new SatisfyExhaustion());
		AddNode(new SeekMedicalHelp());
		AddNode(new SatisfyThirst());
		AddNode(new SatisfyHunger());
		AddNode(new SatisfyTiredness());
		AddNode(new LeaveIfDismissed());
		AddNode(new IdleAtGreatHall());
		AddNode(new WanderInGeneral());
	}
}
