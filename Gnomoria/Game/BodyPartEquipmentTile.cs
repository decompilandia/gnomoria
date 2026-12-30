using System.Collections.Generic;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class BodyPartEquipmentTile
{
	private Item mEquippedItem;

	private BodySectionTiles mSectionTile;

	private bool mLeft;

	private uint mEquippedItemID;

	public Item EquippedItem => mEquippedItem;

	public BodySectionTiles SectionTile => mSectionTile;

	public BodyPartEquipmentTile(Item item, BodySectionTiles sectionTile = null, bool left = false)
	{
		mEquippedItem = item;
		mSectionTile = sectionTile;
		mLeft = left;
	}

	public BodyPartEquipmentTile(BinaryReader reader, List<BodySectionTiles> sectionTiles)
	{
		mEquippedItemID = reader.ReadUInt32();
		int num = reader.ReadInt32();
		if (num == -1)
		{
			mSectionTile = null;
		}
		else
		{
			mSectionTile = sectionTiles[num];
			mSectionTile.DrawDecorations = false;
		}
		mLeft = reader.ReadBoolean();
	}

	public void Serialize(BinaryWriter writer, List<BodySectionTiles> sectionTiles)
	{
		writer.Write(mEquippedItem.ID);
		if (mSectionTile == null)
		{
			writer.Write(-1);
		}
		else
		{
			writer.Write(sectionTiles.IndexOf(mSectionTile));
		}
		writer.Write(mLeft);
	}

	public void OnSerializationComplete()
	{
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		mEquippedItem = entityManager.Entity(mEquippedItemID) as Item;
	}

	public void GetTile(ref List<BodySectionTiles> tiles)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		ItemDef itemDef = gameDefs.ItemDef(mEquippedItem.ItemID);
		if (!(itemDef.EquippedSpriteID != "SPRITEID_NONE"))
		{
			return;
		}
		MaterialProperty materialProperty = gameDefs.MaterialDef(mEquippedItem.MaterialID);
		BodySectionTiles bodySectionTiles = new BodySectionTiles(color: new Color((int)materialProperty.Color.X, (int)materialProperty.Color.Y, (int)materialProperty.Color.Z, (int)materialProperty.Color.W), tile: itemDef.EquippedSpriteID, left: mLeft);
		if (mSectionTile == null)
		{
			bodySectionTiles.DrawOrder = 9f;
		}
		else
		{
			bodySectionTiles.DrawOrder = mSectionTile.DrawOrder;
			bodySectionTiles.Offset = mSectionTile.Offset;
		}
		tiles.Add(bodySectionTiles);
		if (itemDef.EquippedDetailSpriteID != "SPRITEID_NONE")
		{
			bodySectionTiles = new BodySectionTiles(itemDef.EquippedDetailSpriteID, SpriteDef.NoTintColor, mLeft);
			if (mSectionTile == null)
			{
				bodySectionTiles.DrawOrder = 9f;
			}
			else
			{
				bodySectionTiles.DrawOrder = mSectionTile.DrawOrder;
				bodySectionTiles.Offset = mSectionTile.Offset;
			}
			tiles.Add(bodySectionTiles);
		}
	}
}
