using Game.BehaviorTree;

namespace Game.Behaviors;

public class DrawWeapon : Sequence<Character>
{
	public DrawWeapon()
	{
		AddNode(new Action<Character>(DrawItem));
	}

	private TaskResult DrawItem(Character character, float dt)
	{
		if (character.FactionID != Faction.PlayerFactionID)
		{
			return TaskResult.Failure;
		}
		if (character.CurrentNeedGoal != null)
		{
			return TaskResult.Failure;
		}
		if (character.Body.DrawItem())
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
