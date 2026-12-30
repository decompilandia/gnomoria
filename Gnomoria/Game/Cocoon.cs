using System.Collections.Generic;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class Cocoon : Character
{
	private float mHatchTime;

	public Cocoon(Vector3 position, string raceID, uint factionID)
		: base(position, raceID, factionID)
	{
		RaceDef raceDef = GnomanEmpire.Instance.GameDefs.RaceDef(base.RaceID);
		mHatchTime = 600f * (float)(mRand.NextDouble() * (double)(raceDef.GestationTimeMax - raceDef.GestationTimeMin) + (double)raceDef.GestationTimeMin);
	}

	public Cocoon(Vector3 position, RaceClassDef raceClassDef, uint factionID)
		: base(position, raceClassDef, factionID)
	{
		RaceDef raceDef = GnomanEmpire.Instance.GameDefs.RaceDef(base.RaceID);
		mHatchTime = 600f * (float)(mRand.NextDouble() * (double)(raceDef.GestationTimeMax - raceDef.GestationTimeMin) + (double)raceDef.GestationTimeMin);
	}

	public Cocoon(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
		mHatchTime = reader.ReadSingle();
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mHatchTime);
	}

	public override int TypeID()
	{
		return 37;
	}

	public override void Update(float dt)
	{
		base.Update(dt);
		mHatchTime -= dt;
		if (mHatchTime < 0f)
		{
			BeetleFaction beetleFaction = GnomanEmpire.Instance.World.AIDirector.Faction(base.FactionID) as BeetleFaction;
			if (beetleFaction.ShouldHatch())
			{
				beetleFaction.Hatch(Position);
				Killed();
			}
		}
	}

	protected override bool DefendAttack(float attackerWeaponSkill, Attack attack, BodySection sectionHit, ref List<string> attackString)
	{
		return false;
	}

	public override BodyPartItem Killed()
	{
		Faction faction = GnomanEmpire.Instance.World.AIDirector.Faction(base.FactionID);
		if (faction != null && !faction.DeceasedMembers.ContainsKey(ID))
		{
			faction?.MemberDied(this);
			LeaveCombat();
			GnomanEmpire.Instance.EntityManager.DeleteEntity(this);
		}
		return null;
	}
}
