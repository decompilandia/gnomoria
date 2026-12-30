using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class RepairAutomatonJob : Job
{
	protected Automaton mAutomaton;

	public RepairAutomatonJob(Vector3 position, Automaton automaton)
		: base(JobType.RepairAutomaton, position, adjacent: true, 3f, null, setInCell: false)
	{
		mAutomaton = automaton;
		mAttributeUsed = CharacterAttributeType.Focus;
	}

	public RepairAutomatonJob(BinaryReader reader)
		: base(reader)
	{
		mAutomaton = GnomanEmpire.Instance.EntityManager.Entity(reader.ReadUInt32()) as Automaton;
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(Position);
		if (cell.ProposedJob == this)
		{
			cell.ProposedJob = null;
		}
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mAutomaton.ID);
	}

	public override void Claim(Character character)
	{
		base.Claim(character);
		mAutomaton.Claim(character);
	}

	public override void Cancel()
	{
		base.Cancel();
		mAutomaton.Abandon();
	}

	public override bool Progress(Character character, float dt)
	{
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(Position);
		if (Position == mAutomaton.Position)
		{
			dt *= 5f * character.SkillModifier(mSkillUsed) * character.AttributeLevel(mAttributeUsed) / mDifficulty;
			mProgression += dt;
		}
		if (!(mAutomaton.CurrentNeedGoal is Workshop))
		{
			Cancel();
		}
		return mProgression > mDifficulty;
	}

	public override void Complete(Character character)
	{
		base.Complete(character);
		mAutomaton.Abandon();
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(Position);
		if (!AreComponentsGathered() || !(mAutomaton.Position == Position))
		{
			return;
		}
		Fortress fortress = GnomanEmpire.Instance.Fortress;
		foreach (Item claimedComponent in base.ClaimedComponents)
		{
			mAutomaton.HealWound(claimedComponent);
		}
		mAutomaton.CurrentNeedGoal = null;
		character.IncreaseAttribute(CharacterAttributeType.Focus, 0.3f * mDifficulty);
		character.IncreaseAttribute(CharacterAttributeType.Curiosity, 0.3f * mDifficulty);
		IncreaseSkills(character);
	}
}
