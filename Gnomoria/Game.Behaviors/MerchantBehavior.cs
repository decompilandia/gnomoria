using Game.BehaviorTree;

namespace Game.Behaviors;

public class MerchantBehavior : Selector<Character>
{
	public MerchantBehavior()
	{
		AddNode(new UnconsciousThought());
		AddNode(new SatisfyBreathing());
		AddNode(new SenseThreats());
		AddNode(new SatisfyWounds());
		AddNode(new SatisfyDyingOfThirst());
		AddNode(new SatisfyStarvation());
		AddNode(new SatisfyExhaustion());
		AddNode(new SeekMedicalHelp());
		AddNode(new LeaveIfReady());
		AddNode(new FindOrWorkMarketStall());
		AddNode(new SatisfyThirst());
		AddNode(new SatisfyHunger());
		AddNode(new SatisfyTiredness());
		AddNode(new IdleAtGreatHall());
		AddNode(new WanderInGeneral());
	}
}
