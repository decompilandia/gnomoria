using Game.BehaviorTree;

namespace Game.Behaviors;

public class SeekMedicalHelp : Sequence<Character>
{
	public SeekMedicalHelp()
	{
		AddNode(new Condition<Character>(NeedsMedicalHelp));
		AddNode(new LookForHospitalBed());
		AddNode(new PathToNeedGoal());
	}

	private TaskResult NeedsMedicalHelp(Character character, float dt)
	{
		if (character.Body.NeedsCast())
		{
			return TaskResult.Success;
		}
		StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
		BodySection bodySection = character.Body.NeedsArtificialLimb();
		if (bodySection != null)
		{
			string itemID = GnomanEmpire.Instance.GameDefs.ItemSettings.BodyPartToItemID(bodySection.BodyPartID);
			if (stockManager.IsItemAvailable(character.Position, itemID, "MATERIALID_NONE"))
			{
				return TaskResult.Success;
			}
			if (character.CurrentNeedGoal is Construction && character.CurrentNeedGoal.Cell().ProposedJob is InstallLimbJob)
			{
				return TaskResult.Success;
			}
		}
		if (character.Body.NeedsArtificialLimbRemoved() != null)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
