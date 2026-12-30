using Game.BehaviorTree;

namespace Game.Behaviors;

public class LeaveRegionIfNoRaiders : Sequence<Character>
{
	public LeaveRegionIfNoRaiders()
	{
		AddNode(new Condition<Character>(NoRaiders));
		AddNode(new TryToLeave());
		AddNode(new PerformJob());
	}

	private TaskResult NoRaiders(Character character, float dt)
	{
		if (!(GnomanEmpire.Instance.World.AIDirector.Faction(character.FactionID) is GoblinFaction goblinFaction))
		{
			return TaskResult.Failure;
		}
		if (goblinFaction.Raiders.Count == 0)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
