using System.Collections.Generic;
using Game.BehaviorTree;
using GameLibrary;

namespace Game.Behaviors;

public class RefillAmmo : Sequence<Character>
{
	public RefillAmmo()
	{
		AddNode(new Condition<Character>(HasNotFullAmmoContainer));
		AddNode(new LookForAmmo());
		AddNode(new GetAmmo());
	}

	private TaskResult HasNotFullAmmoContainer(Character character, float dt)
	{
		ItemSettings itemSettings = GnomanEmpire.Instance.GameDefs.ItemSettings;
		List<Item> list = character.Body.EquippedItemsInSlot(EquipmentType.Back);
		foreach (Item item2 in list)
		{
			if (itemSettings.IsAmmoContainer(item2.ItemID))
			{
				StorageContainer storageContainer = item2 as StorageContainer;
				if (storageContainer.HasOpenSlot())
				{
					return TaskResult.Success;
				}
				Item item = storageContainer.ContainedResources[0];
				Uniform uniform = character.SquadPosition()?.Uniform;
				if (uniform == null)
				{
					uniform = character.Mind.Profession.Uniform;
				}
				if (uniform != null && !uniform.IsBestAmmo(character, item.ItemID, item.MaterialID))
				{
					return TaskResult.Success;
				}
			}
		}
		return TaskResult.Failure;
	}
}
