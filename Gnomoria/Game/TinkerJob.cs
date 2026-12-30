using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class TinkerJob : Job
{
	public TinkerJob(Vector3 position, TinkerJobData data)
		: base(JobType.Tinker, position, adjacent: false, 1f, data)
	{
		TinkerBench tinkerBench = GnomanEmpire.Instance.EntityManager.Entity(GetData().WorkshopID) as TinkerBench;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		WorkshopDef workshopDef = gameDefs.WorkshopDef(tinkerBench.WorkshopID);
		mSkillUsed = gameDefs.ResearchDef(workshopDef.ResearchID).SkillID;
		mAttributeUsed = CharacterAttributeType.Curiosity;
	}

	public TinkerJob(BinaryReader reader)
		: base(reader)
	{
		mData = new TinkerJobData(reader);
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		mData.Serialize(writer);
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 position)
	{
	}

	public override void Complete(Character character)
	{
		base.Complete(character);
		TinkerBench tinkerBench = GnomanEmpire.Instance.EntityManager.Entity(GetData().WorkshopID) as TinkerBench;
		WorkshopDef workshopDef = GnomanEmpire.Instance.GameDefs.WorkshopDef(tinkerBench.WorkshopID);
		float num = character.SkillModifier(mSkillUsed);
		GnomanEmpire.Instance.Fortress.BlueprintManager.Progress(workshopDef.ResearchID, num * mDifficulty, character.Name());
		character.IncreaseAttribute(CharacterAttributeType.Curiosity, 0.3f * mDifficulty);
		IncreaseSkills(character);
		tinkerBench.JobComplete(this);
	}

	private TinkerJobData GetData()
	{
		return base.Data as TinkerJobData;
	}
}
