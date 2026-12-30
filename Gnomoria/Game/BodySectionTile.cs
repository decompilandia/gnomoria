using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class BodySectionTile
{
	private string mSpriteID;

	private Color mColor;

	public string SpriteID => mSpriteID;

	public Color Color => mColor;

	public BodySectionTile(BodySectionTileDef tileID, Body body, bool left, bool decoration = false)
	{
		BodyDef bodyDef = GnomanEmpire.Instance.GameDefs.BodyDef(body.Character.RaceDef.BodyID);
		BodySectionTileDetails bodySectionTileDetails = tileID.RandomTileDetails(GnomanEmpire.Instance.Rand);
		if (bodySectionTileDetails.SpriteID == "SPRITEID_NONE")
		{
			mSpriteID = bodySectionTileDetails.SpriteID;
		}
		else if (decoration)
		{
			mSpriteID = bodySectionTileDetails.SpriteID;
		}
		else
		{
			mSpriteID = body.GetRaceVisual().SpriteID + bodySectionTileDetails.SpriteID;
		}
		if (left)
		{
			mSpriteID = mSpriteID.Replace("Right", "Left");
		}
		if (bodySectionTileDetails.UseSkinColor)
		{
			mColor = body.SkinColor;
			return;
		}
		if (bodySectionTileDetails.UseHairColor)
		{
			mColor = body.HairColor;
			return;
		}
		Vector4 vector = bodySectionTileDetails.RandomColor(GnomanEmpire.Instance.Rand);
		mColor = new Color((int)vector.X, (int)vector.Y, (int)vector.Z, (int)vector.W);
	}

	public BodySectionTile(string tile, Color color, bool left)
	{
		mSpriteID = tile;
		if (left)
		{
			mSpriteID = mSpriteID.Replace("Right", "Left");
		}
		mColor = color;
	}

	public BodySectionTile(BinaryReader reader)
	{
		if (GnomanEmpire.Instance.LoadingSaveVersion < 74)
		{
			mSpriteID = ((TileID)reader.ReadInt32()).ToString();
		}
		else
		{
			mSpriteID = reader.ReadString();
		}
		mColor = new Color(reader.ReadByte(), reader.ReadByte(), reader.ReadByte(), reader.ReadByte());
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(mSpriteID);
		writer.Write(mColor.R);
		writer.Write(mColor.G);
		writer.Write(mColor.B);
		writer.Write(mColor.A);
	}

	public void FixAutomatonDecorationTiles()
	{
		switch (mSpriteID)
		{
		case "HandHighlightRight":
		case "HandHighlightLeft":
		case "ArmHighlightRight":
		case "ArmHighlightLeft":
		case "FootHighlightRight":
		case "FootHighlightLeft":
		case "HeadHighlight":
		case "TorsoHighlight":
			mSpriteID = "Automaton" + mSpriteID;
			break;
		}
	}
}
