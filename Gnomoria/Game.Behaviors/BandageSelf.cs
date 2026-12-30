using Game.BehaviorTree;
using GameLibrary;

namespace Game.Behaviors;

public class BandageSelf : Sequence<Character>
{
	public BandageSelf()
	{
		AddNode(new Condition<Character>(HasGrip));
		AddNode(new LookForBandage());
		AddNode(new UseBandage());
	}

	private TaskResult HasGrip(Character character, float dt)
	{
		if (character.Body.AbilityLevel(BodyFunction.Grip) > 0f)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
