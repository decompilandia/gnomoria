using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class DeconstructJob : Job
{
	public DeconstructJob(Vector3 position)
		: base(JobType.Deconstruct, position, adjacent: true, 3f)
	{
		mAttributeUsed = CharacterAttributeType.Curiosity;
	}

	public DeconstructJob(BinaryReader reader)
		: base(reader)
	{
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
	}

	public override void Complete(Character character)
	{
		base.Complete(character);
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(Position);
		if (cell.EmbeddedWall != null)
		{
			if (cell.EmbeddedWall is Construction construction)
			{
				construction.Deconstruct();
			}
			else if (cell.EmbeddedWall is GoblinTunnel)
			{
				GoblinTunnel goblinTunnel = cell.EmbeddedWall as GoblinTunnel;
				goblinTunnel.Deconstruct();
			}
			else if (cell.EmbeddedWall is Workshop workshop)
			{
				workshop.Deconstruct();
			}
			character.IncreaseAttribute(CharacterAttributeType.Curiosity, 0.3f * mDifficulty);
			IncreaseSkills(character);
			if (cell.HasFloor() || character == null)
			{
				return;
			}
			int loopGuard = 0;
			while (cell.Objects.Count > 0)
			{
				if (++loopGuard > 4096)
				{
					FreezeWatchdog.BoundHit("DeconstructJob.MoveObjects.wall", loopGuard, "remaining=" + cell.Objects.Count);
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
					FreezeWatchdog.BoundHit("DeconstructJob.MoveObjects.wall.stuck", loopGuard, "remaining=" + cell.Objects.Count);
					break;
				}
			}
		}
		else if (cell.EmbeddedFloor is Construction)
		{
			Vector3 pos = new Vector3(Position.X, Position.Y, Position.Z + 1f);
			MapCell cell2 = map.GetCell(pos);
			if (cell2 != null)
			{
			}
			if (cell.EmbeddedFloor != null)
			{
				Construction construction2 = cell.EmbeddedFloor as Construction;
				construction2.Deconstruct(character.Position);
				map.RemoveFloor(Position, spawnResource: false);
			}
			IncreaseSkills(character);
			if (character == null)
			{
				return;
			}
			int loopGuard = 0;
			while (cell.Objects.Count > 0)
			{
				if (++loopGuard > 4096)
				{
					FreezeWatchdog.BoundHit("DeconstructJob.MoveObjects.floor", loopGuard, "remaining=" + cell.Objects.Count);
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
					FreezeWatchdog.BoundHit("DeconstructJob.MoveObjects.floor.stuck", loopGuard, "remaining=" + cell.Objects.Count);
					break;
				}
			}
		}
		else if (cell.HasAxle())
		{
			cell.Axle.Deconstruct(character.Position);
			IncreaseSkills(character);
		}
		else if (cell.EmbeddedWall is GoblinTunnel)
		{
			GoblinTunnel goblinTunnel = cell.EmbeddedWall as GoblinTunnel;
			goblinTunnel.Deconstruct();
			IncreaseSkills(character);
		}
	}
}
