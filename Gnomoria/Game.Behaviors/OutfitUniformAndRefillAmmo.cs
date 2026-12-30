using Game.BehaviorTree;

namespace Game.Behaviors;

public class OutfitUniformAndRefillAmmo : Selector<Character>
{
	public OutfitUniformAndRefillAmmo()
	{
		AddNode(new OutfitUniform());
		AddNode(new RefillAmmo());
	}
}
