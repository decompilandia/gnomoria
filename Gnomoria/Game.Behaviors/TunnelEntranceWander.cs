using System;
using Game.BehaviorTree;
using Microsoft.Xna.Framework;

namespace Game.Behaviors;

public class TunnelEntranceWander : Selector<Character>
{
	private float mTime = 1f;

	public TunnelEntranceWander()
	{
		AddNode(new Condition<Character>(Pathing));
		AddNode(new Game.BehaviorTree.Action<Character>(Wait));
		AddNode(new Game.BehaviorTree.Action<Character>(PathToNeighbourNode));
	}

	public TaskResult Pathing(Character character, float dt)
	{
		if (character.Pathfinder.Pathing)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	public TaskResult PathToNeighbourNode(Character character, float dt)
	{
		Random rand = GnomanEmpire.Instance.Rand;
		if (!(GnomanEmpire.Instance.World.AIDirector.Faction(character.FactionID) is GoblinFaction { TunnelEntrance: not null } goblinFaction))
		{
			return TaskResult.Failure;
		}
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(goblinFaction.TunnelEntrance.Position);
		NavGraphNode navGraphNode = cell.NavGraphNode;
		if (navGraphNode == null)
		{
			return TaskResult.Failure;
		}
		int num;
		int num2;
		if (navGraphNode.Connections == null || navGraphNode.Connections.Count == 0)
		{
			num = rand.Next(navGraphNode.Area.Left, navGraphNode.Area.Right + 1);
			num2 = rand.Next(navGraphNode.Area.Top, navGraphNode.Area.Bottom + 1);
			character.PathTo(new Vector3(num, num2, navGraphNode.Level), adjacent: false);
			return TaskResult.Success;
		}
		NavGraphNode navGraphNode2 = navGraphNode.Connections[rand.Next(navGraphNode.Connections.Count)];
		num = rand.Next(navGraphNode2.Area.Left, navGraphNode2.Area.Right + 1);
		num2 = rand.Next(navGraphNode2.Area.Top, navGraphNode2.Area.Bottom + 1);
		character.PathTo(new Vector3(num, num2, navGraphNode2.Level), adjacent: false);
		return TaskResult.Success;
	}

	public TaskResult Wait(Character character, float dt)
	{
		mTime -= dt;
		if (mTime > 0f)
		{
			return TaskResult.Running;
		}
		mTime += 1f;
		return TaskResult.Failure;
	}
}
