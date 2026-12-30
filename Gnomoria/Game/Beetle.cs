using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class Beetle : Character
{
	private float mGestationTime;

	private Vector3 mHatchPos;

	public bool ShouldLayEgg => mGestationTime < 0f;

	public Vector3 HatchPos => mHatchPos;

	public Beetle(Vector3 position, string raceID, uint factionID)
		: base(position, raceID, factionID)
	{
		RaceDef raceDef = GnomanEmpire.Instance.GameDefs.RaceDef(base.RaceID);
		mGestationTime = 600f * (float)(mRand.NextDouble() * (double)(raceDef.GestationTimeMax - raceDef.GestationTimeMin) + (double)raceDef.GestationTimeMin);
		mHatchPos = position;
	}

	public Beetle(Vector3 position, RaceClassDef raceClassDef, uint factionID)
		: base(position, raceClassDef, factionID)
	{
		RaceDef raceDef = GnomanEmpire.Instance.GameDefs.RaceDef(base.RaceID);
		mGestationTime = 600f * (float)(mRand.NextDouble() * (double)(raceDef.GestationTimeMax - raceDef.GestationTimeMin) + (double)raceDef.GestationTimeMin);
		mHatchPos = position;
	}

	public Beetle(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
		mGestationTime = reader.ReadSingle();
		mHatchPos = new Vector3(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mGestationTime);
		writer.Write((int)mHatchPos.X);
		writer.Write((int)mHatchPos.Y);
		writer.Write((int)mHatchPos.Z);
	}

	public override int TypeID()
	{
		return 38;
	}

	public override void Update(float dt)
	{
		base.Update(dt);
		mGestationTime -= dt;
	}

	public void LayEgg()
	{
		if (!ShouldLayEgg)
		{
			return;
		}
		BeetleFaction beetleFaction = GnomanEmpire.Instance.World.AIDirector.Faction(base.FactionID) as BeetleFaction;
		foreach (SquadDef squad in beetleFaction.FactionDef.Squads)
		{
			int num = squad.Classes.IndexOf(base.History.RaceClassDef);
			if (num > -1)
			{
				beetleFaction.SpawnCocoon(Position, squad.Classes[0]);
				break;
			}
		}
		RaceDef raceDef = GnomanEmpire.Instance.GameDefs.RaceDef(base.RaceID);
		mGestationTime = 600f * (float)(mRand.NextDouble() * (double)(raceDef.GestationTimeMax - raceDef.GestationTimeMin) + (double)raceDef.GestationTimeMin);
	}
}
