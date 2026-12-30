using Game.BehaviorTree;
using GameLibrary;

namespace Game.Behaviors;

public class PathToBed : Selector<Character>
{
	public PathToBed()
	{
		AddNode(new Condition<Character>(PathingToBed));
		AddNode(new Action<Character>(PathTo));
	}

	private TaskResult PathTo(Character character, float dt)
	{
		if (character.CurrentNeedGoal == null)
		{
			return TaskResult.Failure;
		}
		bool adjacent = false;
		if (character.CurrentNeedGoal is Construction construction)
		{
			adjacent = construction.Properties.HasFlag(ConstructionProperty.BlocksMovement);
		}
		if (character.PathTo(character.CurrentNeedGoal.Position, adjacent))
		{
			return TaskResult.Running;
		}
		return TaskResult.Failure;
	}

	private TaskResult PathingToBed(Character character, float dt)
	{
		if (character.CurrentNeedGoal == null)
		{
			return TaskResult.Failure;
		}
		if (character.Pathfinder.Pathing)
		{
			if (character.CurrentNeedGoal.Position == character.DesiredPosition)
			{
				if (!character.Pathfinder.Adjacent && character.Pathfinder.NextPos() == character.CurrentNeedGoal.Position)
				{
					MapCell cell = GnomanEmpire.Instance.Map.GetCell(character.CurrentNeedGoal.Position);
					if (cell.Characters.Count > 0 && (cell.Characters.Count != 1 || cell.Characters[0] != character))
					{
						character.Pathfinder.ClearPath();
						character.CurrentNeedGoal = null;
						return TaskResult.Failure;
					}
				}
				return TaskResult.Running;
			}
			return TaskResult.Failure;
		}
		if (character.AtEndPosition() && character.CurrentNeedGoal.Position == character.DesiredPosition)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}
}
