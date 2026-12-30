using Game.BehaviorTree;

namespace Game.Behaviors;

public class GetBandaged : Sequence<Character>
{
	public GetBandaged()
	{
		AddNode(new LookForHospitalBed());
		AddNode(new PathToNeedGoal());
	}
}
