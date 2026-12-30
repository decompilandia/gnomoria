using Game.BehaviorTree;
using Microsoft.Xna.Framework;

namespace Game.Behaviors;

public class PathToWorkshopNeedGoal : Selector<Character>
{
	public PathToWorkshopNeedGoal()
	{
		AddNode(new Condition<Character>(PathingToNeed));
		AddNode(new Action<Character>(PathTo));
	}

	private TaskResult PathTo(Character character, float dt)
	{
		if (!(character.CurrentNeedGoal is Workshop workshop))
		{
			return TaskResult.Running;
		}
		if (character.PathTo(workshop.ComponentsPos(), adjacent: false))
		{
			return TaskResult.Running;
		}
		return TaskResult.Failure;
	}

	private TaskResult PathingToNeed(Character character, float dt)
	{
		if (!(character.CurrentNeedGoal is Workshop workshop))
		{
			return TaskResult.Running;
		}
		Vector3 vector = workshop.ComponentsPos();
		if (character.Pathfinder.Pathing)
		{
			if (vector == character.DesiredPosition)
			{
				return TaskResult.Running;
			}
			return TaskResult.Failure;
		}
		if (character.AtEndPosition() && vector == character.DesiredPosition)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
