using System.Linq;
using Game.BehaviorTree;

namespace Game.Behaviors;

public class EscortRaiders : Sequence<Character>
{
	public EscortRaiders()
	{
		AddNode(new Action<Character>(ChooseRaider));
		AddNode(new PathToRaider());
	}

	private TaskResult ChooseRaider(Character character, float dt)
	{
		if (!(GnomanEmpire.Instance.World.AIDirector.Faction(character.FactionID) is GoblinFaction goblinFaction))
		{
			return TaskResult.Failure;
		}
		if (goblinFaction.Raiders.Count == 0)
		{
			return TaskResult.Failure;
		}
		IOrderedEnumerable<Character> orderedEnumerable = goblinFaction.Raiders.OrderBy((Character raider) => Map.DistanceSquaredWithBias(raider.Position, character.Position));
		Character character2 = null;
		foreach (Character item in orderedEnumerable)
		{
			if (character2 == null)
			{
				character2 = item;
			}
			if (item.CurrentNeedGoal == null && item.CurrentTarget == null)
			{
				continue;
			}
			if (character.CurrentNeedGoal != item)
			{
				character.CurrentNeedGoal = item;
			}
			break;
		}
		if (character.CurrentNeedGoal == null)
		{
			return TaskResult.Failure;
		}
		return TaskResult.Success;
	}
}
