using Game.BehaviorTree;
using GameLibrary;

namespace Game.Behaviors;

public class MoveToGreatHall : Selector<Character>
{
	private float mTime = 1f;

	public MoveToGreatHall()
	{
		AddNode(new SitAtChairInGreatHall());
		AddNode(new WanderInGreatHall());
	}

	public TaskResult Pathing(Character character, float dt)
	{
		if (character.Pathfinder.Pathing)
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	public TaskResult PathToGreatHall(Character character, float dt)
	{
		if (character.PathTo(GnomanEmpire.Instance.Fortress.RoomManager.GreatHall.RandomPosition(), adjacent: false))
		{
			return TaskResult.Success;
		}
		return TaskResult.Failure;
	}

	public TaskResult Wait(Character character, float dt)
	{
		MapCell mapCell = character.Cell();
		if (mapCell.EmbeddedWall != null && mapCell.EmbeddedWall.EffectAmount(ItemEffectType.Sit) > 0f)
		{
			dt /= 3f;
		}
		mTime -= dt;
		if (mTime > 0f)
		{
			return TaskResult.Running;
		}
		mTime += 1f;
		return TaskResult.Failure;
	}
}
