using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class Zombie : Character
{
	public Zombie(Vector3 position, string raceID, uint factionID)
		: base(position, raceID, factionID)
	{
	}

	public Zombie(Vector3 position, RaceClassDef raceClassDef, uint factionID)
		: base(position, raceClassDef, factionID)
	{
	}

	public Zombie(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
	}

	public override int TypeID()
	{
		return 39;
	}

	public override string Name()
	{
		if (HasUniqueName())
		{
			return $"zombie {base.Name()}";
		}
		return base.Name();
	}

	public void SpawnedFromCorpse(Character character)
	{
		base.History.CopyHistory(character.History);
		base.Body.MatchMissingSections(character.Body);
		base.Body.MatchDecorations(character.Body);
	}
}
