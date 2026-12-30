using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class ForageJob : Job
{
	public ForageJob(Vector3 position)
		: base(JobType.Forage, position, adjacent: false, 3f)
	{
		mSFX = new SFXEvent("FORAGE", mPosition);
	}

	public ForageJob(BinaryReader reader)
		: base(reader)
	{
		mSFX = new SFXEvent("FORAGE", mPosition);
	}

	public override void Cancel()
	{
		base.Cancel();
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(Position);
		if (cell.EmbeddedWall is Crop { Wild: false } || cell.HasDesignation())
		{
			cell.ProposedJob = null;
		}
	}

	public override void Complete(Character character)
	{
		base.Complete(character);
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(Position);
		if (cell.EmbeddedWall is Crop crop)
		{
			crop.Forage();
		}
		if (cell.EmbeddedWall is Tree tree)
		{
			tree.SpawnFruit();
		}
		GnomanEmpire.Instance.AudioManager.FireSFXEvent3D("FORAGE_END", mPosition);
		character.IncreaseAttribute(CharacterAttributeType.Nimbleness, 0.3f * mDifficulty);
		IncreaseSkills(character);
	}
}
