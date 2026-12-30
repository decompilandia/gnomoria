using Game.BehaviorTree;

namespace Game.Behaviors;

public class GetAmmo : Sequence<Character>
{
	public GetAmmo()
	{
		AddNode(new PathToNeedGoal());
		AddNode(new Action<Character>(EquipAmmo));
	}

	private TaskResult EquipAmmo(Character character, float dt)
	{
		Item ammo = character.CurrentNeedGoal as Item;
		character.FillAmmo(ammo);
		character.CurrentNeedGoal = null;
		return TaskResult.Success;
	}
}
