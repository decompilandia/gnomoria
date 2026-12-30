using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class TillSoilJob : Job
{
	public TillSoilJob(Vector3 position)
		: base(JobType.TillSoil, position, adjacent: false, 3f)
	{
		mAttributeUsed = CharacterAttributeType.Fitness;
		mSFX = new SFXEvent("FARM", mPosition);
	}

	public TillSoilJob(BinaryReader reader)
		: base(reader)
	{
		mSFX = new SFXEvent("FARM", mPosition);
	}

	public override void Cancel()
	{
		base.Cancel();
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(Position);
		cell.ProposedJob = null;
	}

	public override void Complete(Character character)
	{
		base.Complete(character);
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(Position);
		if (cell.EmbeddedFloor is Grass || cell.EmbeddedFloor is Mud)
		{
			entityManager.DeleteEntity(cell.EmbeddedFloor);
		}
		GnomanEmpire.Instance.EntityManager.SpawnEntityImmediate(new TilledSoil(Position));
		character.IncreaseAttribute(CharacterAttributeType.Fitness, 0.3f * mDifficulty);
		IncreaseSkills(character);
	}
}
