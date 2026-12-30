using System.Collections.Generic;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class BodySectionTiles
{
	private BodySectionTile mBodyTile;

	private List<BodySectionTile> mDecorations;

	private float mDrawOrder;

	private Vector2 mOffset;

	private bool mDrawDecorations;

	public BodySectionTile BodyTile => mBodyTile;

	public float DrawOrder
	{
		get
		{
			return mDrawOrder;
		}
		set
		{
			mDrawOrder = value;
		}
	}

	public Vector2 Offset
	{
		get
		{
			return mOffset;
		}
		set
		{
			mOffset = value;
		}
	}

	public bool DrawDecorations
	{
		get
		{
			return mDrawDecorations;
		}
		set
		{
			mDrawDecorations = value;
		}
	}

	public BodySectionTiles(string tile, Color color, bool left)
	{
		mBodyTile = new BodySectionTile(tile, color, left);
		mDecorations = new List<BodySectionTile>();
		mDrawOrder = 0f;
		mOffset = new Vector2(0f, 0f);
		mDrawDecorations = true;
	}

	public BodySectionTiles(BodySectionTilesDef def, Body body, bool left, BodySectionTiles rightTiles)
	{
		if (rightTiles == null)
		{
			mBodyTile = new BodySectionTile(def.BodyTiles, body, left);
		}
		else
		{
			mBodyTile = new BodySectionTile(rightTiles.mBodyTile.SpriteID, rightTiles.mBodyTile.Color, left);
		}
		mDecorations = new List<BodySectionTile>();
		if (rightTiles == null)
		{
			List<BodySectionTileDef> list = null;
			if (body.Character.History.Gender == GenderType.Male)
			{
				list = def.MaleDecorations;
			}
			else if (body.Character.History.Gender == GenderType.Female)
			{
				list = def.FemaleDecorations;
			}
			else if (body.Character.History.Gender == GenderType.Neuter)
			{
				list = def.NeuterDecorations;
			}
			if (list != null)
			{
				foreach (BodySectionTileDef item in list)
				{
					BodySectionTile bodySectionTile = new BodySectionTile(item, body, left, decoration: true);
					if (bodySectionTile.SpriteID != "SPRITEID_NONE")
					{
						mDecorations.Add(bodySectionTile);
					}
				}
			}
		}
		else
		{
			foreach (BodySectionTile mDecoration in rightTiles.mDecorations)
			{
				mDecorations.Add(new BodySectionTile(mDecoration.SpriteID, mDecoration.Color, left));
			}
		}
		mDrawOrder = def.DrawOrder + (left ? 0.01f : (-0.01f));
		mOffset = def.Offset;
		if (left)
		{
			mOffset.X = 0f - mOffset.X;
		}
		mDrawDecorations = true;
	}

	public BodySectionTiles(BinaryReader reader)
	{
		mBodyTile = new BodySectionTile(reader);
		int num = reader.ReadInt32();
		mDecorations = new List<BodySectionTile>(num);
		for (int i = 0; i < num; i++)
		{
			mDecorations.Add(new BodySectionTile(reader));
		}
		mDrawOrder = reader.ReadSingle();
		mOffset = new Vector2(reader.ReadSingle(), reader.ReadSingle());
		mDrawDecorations = true;
	}

	public void Serialize(BinaryWriter writer)
	{
		mBodyTile.Serialize(writer);
		writer.Write(mDecorations.Count);
		foreach (BodySectionTile mDecoration in mDecorations)
		{
			mDecoration.Serialize(writer);
		}
		writer.Write(mDrawOrder);
		writer.Write(mOffset.X);
		writer.Write(mOffset.Y);
	}

	public void Draw(SpriteBatch spriteBatch, Vector2 pos, float lightLevel, SpriteEffects spriteEffect, float rotation)
	{
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(mBodyTile.SpriteID), pos, GameEntity.Darken(mBodyTile.Color, lightLevel), spriteEffect, rotation);
		if (!mDrawDecorations)
		{
			return;
		}
		foreach (BodySectionTile mDecoration in mDecorations)
		{
			entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(mDecoration.SpriteID), pos, GameEntity.Darken(mDecoration.Color, lightLevel), spriteEffect, rotation);
		}
	}

	public void MatchDecorations(BodySectionTiles sectionTiles)
	{
		mDecorations = sectionTiles.mDecorations;
	}

	public void FixAutomatonDecorationTiles()
	{
		foreach (BodySectionTile mDecoration in mDecorations)
		{
			mDecoration.FixAutomatonDecorationTiles();
		}
	}
}
