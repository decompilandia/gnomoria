using System.IO;

namespace Game;

public class StockItemJobData : JobData
{
	private uint mItemGUID;

	private uint mContainerGUID;

	public uint ItemGUID => mItemGUID;

	public uint ContainerGUID => mContainerGUID;

	public StockItemJobData(uint itemGUID, uint containerGUID)
	{
		mItemGUID = itemGUID;
		mContainerGUID = containerGUID;
	}

	public StockItemJobData(BinaryReader reader)
	{
		mItemGUID = reader.ReadUInt32();
		mContainerGUID = reader.ReadUInt32();
	}

	public override void Serialize(BinaryWriter writer)
	{
		writer.Write(mItemGUID);
		writer.Write(mContainerGUID);
	}
}
