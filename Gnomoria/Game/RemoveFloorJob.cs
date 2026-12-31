using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class RemoveFloorJob : OrderedJob
{
	public RemoveFloorJob(Vector3 position)
		: base(JobType.RemoveFloor, position, adjacent: true, 3f)
	{
		mAttributeUsed = CharacterAttributeType.Fitness;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(Position);
		if (gameDefs.MaterialDef(cell.Floor).Type == MaterialType.Stone)
		{
			mSFX = new SFXEvent("MINE_HARD", mPosition);
		}
		else
		{
			mSFX = new SFXEvent("MINE_SOFT", mPosition);
		}
	}

	public RemoveFloorJob(BinaryReader reader)
		: base(reader)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(Position);
		if (gameDefs.MaterialDef(cell.Floor).Type == MaterialType.Stone)
		{
			mSFX = new SFXEvent("MINE_HARD", mPosition);
		}
		else
		{
			mSFX = new SFXEvent("MINE_SOFT", mPosition);
		}
	}

	public override bool CanReach(Character character)
	{
		if (!character.CanReach(mPosition, adjacent: true))
		{
			mAdjacent = false;
			return character.CanReach(mPosition, adjacent: false);
		}
		mAdjacent = true;
		return true;
	}

	public override bool PathTo(Character character)
	{
		if (!character.PathTo(mPosition, adjacent: true))
		{
			mAdjacent = false;
			return character.PathTo(mPosition, adjacent: false);
		}
		mAdjacent = true;
		return true;
	}

	public override bool Progress(Character character, float dt)
	{
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(Position);
		for (int i = 0; i < cell.Characters.Count; i++)
		{
			if (cell.Characters[i].Pathfinder.Pathing)
			{
				return false;
			}
			cell.Characters[i].MoveTo(character.Position);
		}
		return base.Progress(character, dt);
	}

	public override void Complete(Character character)
	{
		base.Complete(character);
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(Position);
		if (cell.HasWall() || !cell.HasNaturalFloor() || cell.HasDesignation())
		{
			return;
		}
		if (mAdjacent)
		{
			int loopGuard = 0;
			while (cell.Objects.Count > 0)
			{
				if (++loopGuard > 4096)
				{
					FreezeWatchdog.BoundHit("RemoveFloorJob.MoveObjects", loopGuard, "remaining=" + cell.Objects.Count);
					break;
				}
				int before = cell.Objects.Count;
				if (Position != cell.Objects[0].Position)
				{
					cell.RemoveObject(cell.Objects[0]);
				}
				else
				{
					cell.Objects[0].MoveTo(character.Position);
				}
				if (cell.Objects.Count >= before)
				{
					FreezeWatchdog.BoundHit("RemoveFloorJob.MoveObjects.stuck", loopGuard, "remaining=" + cell.Objects.Count);
					break;
				}
			}
		}
		Item item = map.RemoveFloor(Position, !mAdjacent);
		if (item != null && mAdjacent)
		{
			if (item.Parent != null)
			{
				item.Parent.MoveTo(character.Position);
			}
			else
			{
				item.MoveTo(character.Position);
			}
			GnomanEmpire.Instance.Fortress.AddItem(item);
		}
		character.IncreaseAttribute(CharacterAttributeType.Fitness, 0.3f * mDifficulty);
		IncreaseSkills(character);
		UpdateNeighbours();
	}
}
