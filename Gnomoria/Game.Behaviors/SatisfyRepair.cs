using Game.BehaviorTree;

namespace Game.Behaviors;

public class SatisfyRepair : Sequence<Character>
{
	public SatisfyRepair()
	{
		AddNode(new Condition<Character>(NeedsRepair));
		AddNode(new Condition<Character>(ArmorPlateExists));
		AddNode(new PathToEngineerShop());
	}

	private TaskResult NeedsRepair(Character character, float dt)
	{
		if (character.Body.NeedsBandage())
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult ArmorPlateExists(Character character, float dt)
	{
		if (GnomanEmpire.Instance.Fortress.StockManager.QuantityInStock(character.RaceDef.HealingItemID, character.Body.BodySections[0].MaterialID) > 0)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
