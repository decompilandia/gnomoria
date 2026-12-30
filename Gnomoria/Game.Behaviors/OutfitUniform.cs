using Game.BehaviorTree;

namespace Game.Behaviors;

public class OutfitUniform : Selector<Character>
{
	public OutfitUniform()
	{
		AddNode(new DropOverEquippedItems());
		AddNode(new EquipWeapon());
		AddNode(new EquipAmmoContainer());
		AddNode(new EquipArmor());
	}
}
