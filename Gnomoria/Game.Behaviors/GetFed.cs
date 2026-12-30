using Game.BehaviorTree;
using GameLibrary;

namespace Game.Behaviors;

public class GetFed : Sequence<Character>
{
	public GetFed()
	{
		AddNode(new Condition<Character>(NoGrip));
		AddNode(new LookForHospitalBed());
		AddNode(new PathToNeedGoal());
	}

	private TaskResult NoGrip(Character character, float dt)
	{
		if (character.Body.AbilityLevel(BodyFunction.Grip) > 0f)
		{
			return TaskResult.Failure;
		}
		return TaskResult.Success;
	}
}
