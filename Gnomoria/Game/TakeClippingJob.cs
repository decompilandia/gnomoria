using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class TakeClippingJob : Job
{
	public TakeClippingJob(Vector3 position)
		: base(JobType.CutClipping, position, adjacent: false, 3f)
	{
		mAttributeUsed = CharacterAttributeType.Nimbleness;
		mSFX = new SFXEvent("CUT_CLIPPING", mPosition);
	}

	public TakeClippingJob(BinaryReader reader)
		: base(reader)
	{
		mSFX = new SFXEvent("CUT_CLIPPING", mPosition);
	}

	public override void Cancel()
	{
		base.Cancel();
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(Position);
		if (cell.HasDesignation())
		{
			cell.ProposedJob = null;
		}
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
	}

	public override void Complete(Character character)
	{
		base.Complete(character);
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(Position);
		if (cell.EmbeddedWall is Tree tree)
		{
			if (tree.HasClipping)
			{
				tree.SpawnClipping();
				tree.SpawnFruit();
			}
		}
		else if (cell.EmbeddedWall is Sapling sapling)
		{
			sapling.Deconstruct();
		}
		character.IncreaseAttribute(CharacterAttributeType.Nimbleness, 0.3f * mDifficulty);
		IncreaseSkills(character);
	}
}
