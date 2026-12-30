using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class Tree : GameEntity
{
	private string mMaterialID;

	private bool mHasClipping;

	private bool mHasFruit;

	private float mTimeToGrow;

	public string MaterialID => mMaterialID;

	public bool HasClipping => mHasClipping;

	public bool HasFruit => mHasFruit;

	public Tree(Vector3 position, string materialID)
		: base(position)
	{
		mMaterialID = materialID;
		mHasClipping = true;
		PlantDef plantDef = GnomanEmpire.Instance.GameDefs.PlantDefFromMaterial(mMaterialID);
		mHasFruit = plantDef.HasFruit();
		mTimeToGrow = -1f;
	}

	public Tree(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
		if (GnomanEmpire.Instance.LoadingSaveVersion < 75)
		{
			mMaterialID = Map.ConvertMaterialID(reader.ReadInt32());
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 76)
		{
			mMaterialID = Map.ConvertMaterialID_Pre76(reader.ReadString());
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 78)
		{
			mMaterialID = Map.ConvertMaterialID_Pre78(reader.ReadString());
		}
		else
		{
			mMaterialID = reader.ReadString();
		}
		mHasClipping = reader.ReadBoolean();
		mHasFruit = reader.ReadBoolean();
		mTimeToGrow = reader.ReadSingle();
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mMaterialID);
		writer.Write(mHasClipping);
		writer.Write(mHasFruit);
		writer.Write(mTimeToGrow);
	}

	public override int TypeID()
	{
		return 18;
	}

	public override string Name()
	{
		return GnomanEmpire.Instance.GameDefs.MaterialDef(mMaterialID).Name + " tree";
	}

	public override void OnSpawn()
	{
		Cell().SetInWall(this);
	}

	public override void OnDelete()
	{
		Cell().SetInWall(null);
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 position)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		Map map = GnomanEmpire.Instance.Map;
		float lightLevel = map.GetCell(position).LightLevel;
		Color color = gameDefs.MaterialDef(mMaterialID).ConvertColor(lightLevel);
		Color color2 = GameEntity.Darken(SpriteDef.NoTintColor, lightLevel);
		Vector2 pos = GnomanEmpire.Instance.Camera.MapIndexToScreenCoords(Position);
		PlantDef plantDef = gameDefs.PlantDefFromMaterial(mMaterialID);
		SpriteDesc[] array = plantDef.SpriteIDs;
		if (!mHasClipping)
		{
			array = plantDef.StateSprites["NoLeaves"];
		}
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		SpriteDesc[] array2 = array;
		foreach (SpriteDesc spriteDesc in array2)
		{
			entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.SpriteID), pos, (spriteDesc.MaterialIndex == -1) ? color2 : color);
		}
		if (mHasFruit)
		{
			array = plantDef.StateSprites["Fruit"];
			array2 = array;
			foreach (SpriteDesc spriteDesc in array2)
			{
				entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.SpriteID), pos, (spriteDesc.MaterialIndex == -1) ? color2 : color);
			}
		}
		base.Draw(spriteBatch, position);
	}

	public override void Update(float dt)
	{
		base.Update(dt);
		if (!Cell().Outside)
		{
			GnomanEmpire.Instance.EntityManager.RemoveFromUpdateList(this);
		}
		else
		{
			if (GnomanEmpire.Instance.Region.Season() == Season.Winter || !(GnomanEmpire.Instance.Region.OutsideLight > 0.75f))
			{
				return;
			}
			GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
			if (mTimeToGrow == -1f)
			{
				PlantDef plantDef = gameDefs.PlantDefFromMaterial(mMaterialID);
				if (!mHasClipping)
				{
					mTimeToGrow = GnomanEmpire.Instance.RandomInRange(plantDef.GrowTimeMin, plantDef.GrowTimeMax) * 600f * 0.5f;
				}
				else if (!mHasFruit && plantDef.HasFruit())
				{
					mTimeToGrow = GnomanEmpire.Instance.RandomInRange(plantDef.FruitGrowTimeMin, plantDef.FruitGrowTimeMax) * 600f;
				}
			}
			mTimeToGrow -= dt;
			if (mTimeToGrow < 0f)
			{
				if (!mHasClipping)
				{
					GrowClipping();
				}
				else if (!mHasFruit)
				{
					GrowFruit();
				}
				mTimeToGrow = -1f;
				PlantDef plantDef = gameDefs.PlantDefFromMaterial(mMaterialID);
				if (mHasFruit || !plantDef.HasFruit())
				{
					GnomanEmpire.Instance.EntityManager.RemoveFromUpdateList(this);
				}
			}
		}
	}

	public Item SpawnClipping()
	{
		if (!mHasClipping)
		{
			return null;
		}
		mTimeToGrow = -1f;
		GnomanEmpire.Instance.EntityManager.AddToUpdateList(this);
		mHasClipping = false;
		PlantDef plantDef = GnomanEmpire.Instance.GameDefs.PlantDefFromMaterial(mMaterialID);
		Item item = new Item(Position, plantDef.SeedItemID, mMaterialID);
		GnomanEmpire.Instance.Fortress.CreateItem(item);
		return item;
	}

	private void GrowClipping()
	{
		mHasClipping = true;
	}

	public Item SpawnFruit()
	{
		if (!mHasFruit)
		{
			return null;
		}
		mTimeToGrow = -1f;
		GnomanEmpire.Instance.EntityManager.AddToUpdateList(this);
		mHasFruit = false;
		PlantDef plantDef = GnomanEmpire.Instance.GameDefs.PlantDefFromMaterial(mMaterialID);
		Item item = new Item(Position, plantDef.FruitID, mMaterialID);
		GnomanEmpire.Instance.Fortress.CreateItem(item);
		return item;
	}

	private void GrowFruit()
	{
		PlantDef plantDef = GnomanEmpire.Instance.GameDefs.PlantDefFromMaterial(mMaterialID);
		mHasFruit = plantDef.HasFruit();
	}
}
