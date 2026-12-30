using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class FlattenJob : Job
{
	public FlattenJob(Vector3 position)
		: base(JobType.RemoveRamp, position, adjacent: false, 3f)
	{
		mAttributeUsed = CharacterAttributeType.Fitness;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(Position);
		if (gameDefs.MaterialDef(cell.Wall).Type == MaterialType.Stone)
		{
			mSFX = new SFXEvent("MINE_HARD", mPosition);
		}
		else
		{
			mSFX = new SFXEvent("MINE_SOFT", mPosition);
		}
	}

	public FlattenJob(BinaryReader reader)
		: base(reader)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(Position);
		if (gameDefs.MaterialDef(cell.Wall).Type == MaterialType.Stone)
		{
			mSFX = new SFXEvent("MINE_HARD", mPosition);
		}
		else
		{
			mSFX = new SFXEvent("MINE_SOFT", mPosition);
		}
	}

	public override void Complete(Character character)
	{
		base.Complete(character);
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(Position);
		if (cell.Ramp != null)
		{
			cell.Ramp.Deconstruct();
		}
		character.IncreaseAttribute(CharacterAttributeType.Fitness, 0.3f * mDifficulty);
		IncreaseSkills(character);
	}
}
