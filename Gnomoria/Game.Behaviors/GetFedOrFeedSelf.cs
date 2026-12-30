using Game.BehaviorTree;

namespace Game.Behaviors;

public class GetFedOrFeedSelf : Selector<Character>
{
	public GetFedOrFeedSelf()
	{
		AddNode(new GetFed());
		AddNode(new FindFood());
	}
}
