using System.Collections.Generic;
using System.Text;
using Game.BehaviorTree;
using GameLibrary;

namespace Game.Behaviors;

public class PickupWeapon : Sequence<Character>
{
	public PickupWeapon()
	{
		AddNode(new Condition<Character>(HaveTarget));
		AddNode(new Condition<Character>(CanPickupWeapon));
		AddNode(new Action<Character>(PickupRandomWeapon));
	}

	private TaskResult HaveTarget(Character character, float dt)
	{
		if (character.CurrentTarget != null && !character.ShouldRunFromTarget())
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult CanPickupWeapon(Character character, float dt)
	{
		if (character.Body.CanPickupWeapon && character.Cell().Objects.Count > 0)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	private TaskResult PickupRandomWeapon(Character character, float dt)
	{
		MapCell mapCell = character.Cell();
		if (mapCell.Objects[GnomanEmpire.Instance.Rand.Next(mapCell.Objects.Count)] is Item item && character.Body.CanCarry(item))
		{
			ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(item.ItemID);
			if (itemDef.WeaponSize > 0f)
			{
				if (character.Body.HeldItems.Count == 0)
				{
					foreach (Weapon naturalWeapon in character.Body.NaturalWeapons)
					{
						if (character.SkillLevel(naturalWeapon.WeaponDef.Skill) > character.SkillLevel(itemDef.WeaponDef.Skill))
						{
							return TaskResult.Failure;
						}
					}
				}
				List<CombatMessage> combatLog = GnomanEmpire.Instance.World.NotificationManager.GetCombatLog(character.History, character.CurrentTarget.History);
				StringBuilder stringBuilder = new StringBuilder();
				if (!character.HasUniqueName())
				{
					stringBuilder.Append("The ");
				}
				stringBuilder.AppendFormat("{0} picks up ", character.Name());
				if (item.HasUniqueName())
				{
					stringBuilder.AppendFormat("{0}.", item.Name());
				}
				else
				{
					stringBuilder.AppendFormat("the {0}.", item.Name());
				}
				combatLog.Add(new CombatMessage(CombatMessageType.Status, stringBuilder.ToString()));
				character.PickupItem(item);
				return TaskResult.Success;
			}
		}
		return TaskResult.Failure;
	}
}
