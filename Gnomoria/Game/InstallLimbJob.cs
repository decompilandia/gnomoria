using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class InstallLimbJob : Job
{
	public InstallLimbJob(Vector3 position, Item item)
		: base(JobType.InstallLimb, position, adjacent: true, 3f)
	{
		mAttributeUsed = CharacterAttributeType.Focus;
		base.RequiredComponents.Add(new JobComponent(item.ItemID, item.MaterialID));
		base.SetNextComponent(item);
	}

	public InstallLimbJob(BinaryReader reader)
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
		if (mClaimedComponents.Count == 0 || (mClaimedComponents[0].Claimed && mClaimedComponents[0].ClaimedBy != character))
		{
			mClaimedBy = null;
			RemoveJob();
			return;
		}
		foreach (Item mClaimedComponent in mClaimedComponents)
		{
			mClaimedComponent.Claim(character);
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
		if (construction.ClaimedBy.Body.InstallArtificialLimb(mClaimedComponents[0]))
		{
			foreach (Item claimedComponent in base.ClaimedComponents)
			{
				claimedComponent.Cell().RemoveObject(claimedComponent);
			}
			mClaimedComponents[0].Abandon();
			mClaimedComponents[0].Claim(construction.ClaimedBy);
			mClaimedComponents.RemoveAt(0);
		}
		construction.ClaimedBy.CurrentNeedGoal = null;
		character.IncreaseAttribute(CharacterAttributeType.Focus, 0.3f * mDifficulty);
		character.IncreaseAttribute(CharacterAttributeType.Curiosity, 0.3f * mDifficulty);
		IncreaseSkills(character);
	}
}
