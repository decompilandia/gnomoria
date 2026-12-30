using System.IO;
using Microsoft.Xna.Framework;

namespace Game;

public class AutomatonCore : Item
{
	protected uint mAutomatonID;

	protected Mind mAutomatonMind;

	private Workshop mWorkshop;

	private uint mWorkshopID;

	public uint AutomatonID => mAutomatonID;

	public Mind AutomatonMind => mAutomatonMind;

	public Workshop Workshop
	{
		get
		{
			return mWorkshop;
		}
		set
		{
			mWorkshop = value;
		}
	}

	public AutomatonCore(Vector3 pos, string materialID, Automaton character)
		: base(pos, GnomanEmpire.Instance.GameDefs.AutomatonSettings.CoreItemID, materialID)
	{
		mAutomatonID = character.ID;
		mAutomatonMind = character.Mind;
		base.CrafterHistory = character.History;
	}

	public AutomatonCore(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
		mAutomatonID = reader.ReadUInt32();
		mAutomatonMind = new Mind(reader);
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 73)
		{
			mWorkshopID = reader.ReadUInt32();
		}
		else
		{
			mWorkshopID = uint.MaxValue;
		}
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
		mAutomatonMind.OnSerializationComplete();
		mWorkshop = GnomanEmpire.Instance.EntityManager.Entity(mWorkshopID) as Workshop;
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mAutomatonID);
		mAutomatonMind.Serialize(writer);
		if (mWorkshop == null)
		{
			writer.Write(uint.MaxValue);
		}
		else
		{
			writer.Write(mWorkshop.ID);
		}
	}

	public override int TypeID()
	{
		return 53;
	}
}
