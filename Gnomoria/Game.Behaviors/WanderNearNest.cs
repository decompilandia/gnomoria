using System;
using Game.BehaviorTree;
using Microsoft.Xna.Framework;

namespace Game.Behaviors;

public class WanderNearNest : Selector<Character>
{
	private float mTime = 1f;

	public WanderNearNest()
	{
		AddNode(new Condition<Character>(Pathing));
		AddNode(new Game.BehaviorTree.Action<Character>(AttackIfAtPopCap));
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
		int num = 400;
		Random rand = GnomanEmpire.Instance.Rand;
		NavGraphNode navGraphNode = character.Cell().NavGraphNode;
		if (navGraphNode == null)
		{
			return TaskResult.Failure;
		}
		Beetle beetle = character as Beetle;
		int num2 = 0;
		int num3 = 0;
		Vector3 vector;
		if (navGraphNode.Connections == null || navGraphNode.Connections.Count == 0)
		{
			num2 = rand.Next(navGraphNode.Area.Left, navGraphNode.Area.Right + 1);
			num3 = rand.Next(navGraphNode.Area.Top, navGraphNode.Area.Bottom + 1);
			vector = new Vector3(num2, num3, navGraphNode.Level);
			if (Vector3.DistanceSquared(vector, beetle.HatchPos) < (float)num)
			{
				character.PathTo(vector, adjacent: false);
			}
			else
			{
				character.PathTo(beetle.HatchPos, adjacent: false);
			}
			return TaskResult.Failure;
		}
		NavGraphNode navGraphNode2 = navGraphNode.Connections[rand.Next(navGraphNode.Connections.Count)];
		num2 = rand.Next(navGraphNode2.Area.Left, navGraphNode2.Area.Right + 1);
		num3 = rand.Next(navGraphNode2.Area.Top, navGraphNode2.Area.Bottom + 1);
		vector = new Vector3(num2, num3, navGraphNode2.Level);
		if (Vector3.DistanceSquared(vector, beetle.HatchPos) < (float)num)
		{
			character.PathTo(vector, adjacent: false);
		}
		else
		{
			character.PathTo(beetle.HatchPos, adjacent: false);
		}
		return TaskResult.Success;
	}

	public TaskResult AttackIfAtPopCap(Character character, float dt)
	{
		if (!(GnomanEmpire.Instance.World.AIDirector.Faction(character.FactionID) is BeetleFaction beetleFaction))
		{
			return TaskResult.Failure;
		}
		beetleFaction.AttackIfAtPopulationCap(character);
		return TaskResult.Failure;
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
