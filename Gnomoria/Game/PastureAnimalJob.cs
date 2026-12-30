using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class PastureAnimalJob : Job
{
	public PastureAnimalJob(Vector3 position, Character animal, float difficulty)
		: base(JobType.PastureAnimal, position, adjacent: false, difficulty)
	{
		mAttributeUsed = CharacterAttributeType.Fitness;
		mRequiredCharacter = animal;
	}

	public PastureAnimalJob(BinaryReader reader)
		: base(reader)
	{
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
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

	public override void Claim(Character character)
	{
		base.Claim(character);
		if (mRequiredCharacter != null)
		{
			mRequiredCharacter.Claim(character);
			return;
		}
		RemoveJob();
		mClaimedBy = null;
	}

	public override void Complete(Character character)
	{
		base.Complete(character);
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(Position);
		Pasture pasture = cell.Designation as Pasture;
		mRequiredCharacter.MoveTo(Position);
		mRequiredCharacter.JoinPasture(pasture);
		character.IncreaseAttribute(CharacterAttributeType.Fitness, 0.3f * mDifficulty);
		IncreaseSkills(character);
	}
}
