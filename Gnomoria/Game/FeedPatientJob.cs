using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class FeedPatientJob : Job
{
	public FeedPatientJob(Vector3 position)
		: base(JobType.FeedPatientJob, position, adjacent: true, 1f)
	{
		mAttributeUsed = CharacterAttributeType.Charm;
	}

	public FeedPatientJob(BinaryReader reader)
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

	public override bool Progress(Character character, float dt)
	{
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(Position);
		if (!(cell.EmbeddedWall is Construction { Claimed: not false } construction))
		{
			Cancel();
			return false;
		}
		if (construction.ClaimedBy.Position == construction.Position)
		{
			dt *= 5f * character.SkillModifier(mSkillUsed) * character.AttributeLevel(mAttributeUsed) / mDifficulty;
			mProgression += dt;
		}
		return mProgression > mDifficulty;
	}

	public override void Complete(Character character)
	{
		base.Complete(character);
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(Position);
		if (!AreComponentsGathered() || !(cell.EmbeddedWall is Construction { Claimed: not false } construction) || construction.ClaimedBy.Position != construction.Position)
		{
			return;
		}
		construction.ClaimedBy.ConsumeItem(base.ClaimedComponents[0]);
		construction.ClaimedBy.CurrentNeedGoal = null;
		Fortress fortress = GnomanEmpire.Instance.Fortress;
		foreach (Item claimedComponent in base.ClaimedComponents)
		{
			claimedComponent.Cell().RemoveObject(claimedComponent);
			claimedComponent.Destroy();
		}
		character.IncreaseAttribute(CharacterAttributeType.Charm, 0.3f * mDifficulty);
		character.IncreaseAttribute(CharacterAttributeType.Curiosity, 0.3f * mDifficulty);
		IncreaseSkills(character);
	}
}
