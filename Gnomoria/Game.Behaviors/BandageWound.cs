using Game.BehaviorTree;

namespace Game.Behaviors;

public class BandageWound : Selector<Character>
{
	public BandageWound()
	{
		AddNode(new BandageSelf());
		AddNode(new GetBandaged());
	}
}
