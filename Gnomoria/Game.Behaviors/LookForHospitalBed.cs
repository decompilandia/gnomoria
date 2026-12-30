using Game.BehaviorTree;
using GameLibrary;

namespace Game.Behaviors;

public class LookForHospitalBed : Selector<Character>
{
	public LookForHospitalBed()
	{
		AddNode(new Condition<Character>(HaveHospitalBed));
		AddNode(new Action<Character>(FindHospitalBed));
	}

	private TaskResult HaveHospitalBed(Character character, float dt)
	{
		if (character.CurrentNeedGoal == null)
		{
			return TaskResult.Failure;
		}
		if (!(character.CurrentNeedGoal.Cell().Designation is Hospital))
		{
			return TaskResult.Failure;
		}
		if (character.CurrentNeedGoal is Construction construction)
		{
			ConstructionDef constructionDef = GnomanEmpire.Instance.GameDefs.ConstructionDef(construction.ConstructionID);
			if (constructionDef.HasEffect(ItemEffectType.Sleep) && construction.EffectAmount(ItemEffectType.Sleep) > 0f)
			{
				if (character.Job != null)
				{
					character.CancelJob();
				}
				return TaskResult.Success;
			}
		}
		return TaskResult.Failure;
	}

	private TaskResult FindHospitalBed(Character character, float dt)
	{
		if (character.FindHospitalBed())
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
