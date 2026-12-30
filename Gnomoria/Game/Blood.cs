using System;
using System.Collections.Generic;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class Blood : GameEntity
{
	private uint mCharacterID;

	private SpriteDesc[] mSpriteID;

	private SpriteEffects mSpriteEffect;

	private float mDryUpTime;

	public Blood(Vector3 position, uint characterID, bool lotsOfBlood)
		: base(position)
	{
		mCharacterID = characterID;
		Random rand = GnomanEmpire.Instance.Rand;
		BloodSettings bloodSettings = GnomanEmpire.Instance.GameDefs.BloodSettings;
		if (lotsOfBlood)
		{
			mSpriteID = SelectWeightedSprite(bloodSettings.BigBloodSpriteIDs);
		}
		else
		{
			mSpriteID = SelectWeightedSprite(bloodSettings.LittleBloodSpriteIDs);
		}
		mDryUpTime = GnomanEmpire.Instance.RandomInRange(bloodSettings.Duration.X, bloodSettings.Duration.Y);
		mSpriteEffect = SpriteEffects.None;
		if (rand.NextDouble() > 0.5)
		{
			mSpriteEffect |= SpriteEffects.FlipHorizontally;
		}
		if (rand.NextDouble() > 0.5)
		{
			mSpriteEffect |= SpriteEffects.FlipVertically;
		}
	}

	public Blood(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
		mCharacterID = reader.ReadUInt32();
		if (GnomanEmpire.Instance.LoadingSaveVersion < 74)
		{
			GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
			mSpriteID = null;
			string text = ((TileID)reader.ReadInt32()).ToString();
			foreach (WeightedSprite bigBloodSpriteID in gameDefs.BloodSettings.BigBloodSpriteIDs)
			{
				SpriteDesc[] sprites = bigBloodSpriteID.Sprites;
				foreach (SpriteDesc spriteDesc in sprites)
				{
					if (spriteDesc.SpriteID == text)
					{
						mSpriteID = bigBloodSpriteID.Sprites;
						break;
					}
				}
				if (mSpriteID != null)
				{
					break;
				}
			}
			if (mSpriteID == null)
			{
				foreach (WeightedSprite littleBloodSpriteID in gameDefs.BloodSettings.LittleBloodSpriteIDs)
				{
					SpriteDesc[] sprites = littleBloodSpriteID.Sprites;
					foreach (SpriteDesc spriteDesc in sprites)
					{
						if (spriteDesc.SpriteID == text)
						{
							mSpriteID = littleBloodSpriteID.Sprites;
							break;
						}
					}
					if (mSpriteID != null)
					{
						break;
					}
				}
			}
		}
		else
		{
			int num = reader.ReadInt32();
			mSpriteID = new SpriteDesc[num];
			for (int j = 0; j < num; j++)
			{
				mSpriteID[j] = new SpriteDesc(reader, GnomanEmpire.Instance.LoadingSaveVersion);
			}
		}
		mSpriteEffect = (SpriteEffects)reader.ReadInt32();
		mDryUpTime = reader.ReadSingle();
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mCharacterID);
		writer.Write(mSpriteID.Length);
		SpriteDesc[] array = mSpriteID;
		foreach (SpriteDesc spriteDesc in array)
		{
			spriteDesc.Serialize(writer);
		}
		writer.Write((int)mSpriteEffect);
		writer.Write(mDryUpTime);
	}

	public override int TypeID()
	{
		return 34;
	}

	public override string Name()
	{
		CharacterHistory characterHistory = GnomanEmpire.Instance.Region.Fortress.HistoryManager.History(mCharacterID);
		string text = characterHistory.Name();
		if (characterHistory.HasUniqueName())
		{
			text += "'s";
		}
		return text + " blood";
	}

	public override void OnSpawn()
	{
		Cell().AddBlood(this);
		GnomanEmpire.Instance.EntityManager.AddToUpdateList(this);
	}

	public override void OnDelete()
	{
		base.OnDelete();
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 position)
	{
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		Color color = GameEntity.Darken(new Color((int)gameDefs.BloodSettings.Color.X, (int)gameDefs.BloodSettings.Color.Y, (int)gameDefs.BloodSettings.Color.Z, (int)gameDefs.BloodSettings.Color.W), Cell().LightLevel);
		Vector2 pos = GnomanEmpire.Instance.Camera.MapIndexToScreenCoords(Position);
		SpriteDesc[] array = mSpriteID;
		foreach (SpriteDesc spriteDesc in array)
		{
			entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.SpriteID), pos, color, mSpriteEffect);
		}
		base.Draw(spriteBatch, position);
	}

	public override void Update(float dt)
	{
		mDryUpTime -= dt;
		if (mDryUpTime < 0f)
		{
			GnomanEmpire.Instance.EntityManager.DeleteEntity(this);
		}
	}

	private SpriteDesc[] SelectWeightedSprite(List<WeightedSprite> weightedSprites)
	{
		if (weightedSprites.Count == 0)
		{
			return null;
		}
		float num = 0f;
		foreach (WeightedSprite weightedSprite in weightedSprites)
		{
			num += weightedSprite.Weight;
		}
		float num2 = (float)GnomanEmpire.Instance.Rand.NextDouble() * num;
		float num3 = 0f;
		foreach (WeightedSprite weightedSprite2 in weightedSprites)
		{
			num3 += weightedSprite2.Weight;
			if (num2 < num3)
			{
				return weightedSprite2.Sprites;
			}
		}
		return null;
	}
}
