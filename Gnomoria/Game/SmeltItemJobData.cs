using System.IO;
using GameLibrary;

namespace Game;

public class SmeltItemJobData : CraftItemJobData
{
	private ItemQuality mQuality;

	private bool mAtMostQuality;

	public ItemQuality Quality => mQuality;

	public bool AtMostQuality => mAtMostQuality;

	public SmeltItemJobData(uint workshopID, CraftableItem craftableItem, ItemQuality quality, bool atMostQuality)
		: base(workshopID, craftableItem)
	{
		mQuality = quality;
		mAtMostQuality = atMostQuality;
	}

	public SmeltItemJobData(BinaryReader reader)
		: base(reader)
	{
		mQuality = (ItemQuality)reader.ReadUInt32();
		mAtMostQuality = reader.ReadBoolean();
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write((uint)mQuality);
		writer.Write(mAtMostQuality);
	}
}
