using System;
using System.Collections.Generic;
using System.Linq;
using Game.BehaviorTree;
using Microsoft.Xna.Framework;

namespace Game.Behaviors;

public class DigTunnelExit : Selector<Character>
{
	public DigTunnelExit()
	{
		AddNode(new Condition<Character>(HasTunnelExit));
		AddNode(new GoToTunnelEntrance());
		AddNode(new Game.BehaviorTree.Action<Character>(ProgressDig));
		AddNode(new Game.BehaviorTree.Action<Character>(CreateTunnelExit));
	}

	private TaskResult HasTunnelExit(Character character, float dt)
	{
		if (!(character is Tunneler tunneler))
		{
			return TaskResult.Failure;
		}
		if (tunneler.GetTunnelExit() != null)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	public TaskResult ProgressDig(Character character, float dt)
	{
		if (!(GnomanEmpire.Instance.World.AIDirector.Faction(character.FactionID) is GoblinFaction { TunnelEntrance: var tunnelEntrance }))
		{
			return TaskResult.Failure;
		}
		if (tunnelEntrance == null)
		{
			return TaskResult.Failure;
		}
		if (!tunnelEntrance.ProgressDig(dt))
		{
			return TaskResult.Running;
		}
		return TaskResult.Failure;
	}

	private TaskResult CreateTunnelExit(Character character, float dt)
	{
		if (!(character is Tunneler tunneler))
		{
			return TaskResult.Failure;
		}
		Vector3 vector = -Vector3.One;
		List<KeyValuePair<uint, Character>> list = GnomanEmpire.Instance.World.AIDirector.PlayerFaction.Members.ToList();
		if (list.Count == 0)
		{
			return TaskResult.Failure;
		}
		Random rand = GnomanEmpire.Instance.Rand;
		KeyValuePair<uint, Character> keyValuePair = list[rand.Next(list.Count)];
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(keyValuePair.Value.Position);
		if (cell.HasWall() || !cell.HasFloor() || cell.HasRamp())
		{
			return TaskResult.Failure;
		}
		tunneler.CompleteTunnel(keyValuePair.Value.Position);
		return TaskResult.Success;
	}
}
