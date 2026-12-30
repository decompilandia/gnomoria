using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class Sapling : GameEntity
{
	private string mMaterialID;

	private float mTimeToGrow;

	public string Material => mMaterialID;

	public Sapling(Vector3 position, string materialID)
		: base(position)
	{
		mMaterialID = materialID;
		PlantDef plantDef = GnomanEmpire.Instance.GameDefs.PlantDefFromMaterial(mMaterialID);
		mTimeToGrow = GnomanEmpire.Instance.RandomInRange(plantDef.GrowTimeMin, plantDef.GrowTimeMax) * 600f;
	}

	public Sapling(BinaryReader reader, GameEntityManager entMan)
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
		mTimeToGrow = reader.ReadSingle();
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mMaterialID);
		writer.Write(mTimeToGrow);
	}

	public override int TypeID()
	{
		return 20;
	}

	public override string Name()
	{
		return GnomanEmpire.Instance.GameDefs.MaterialDef(mMaterialID).Name + " sapling";
	}

	public override void OnSpawn()
	{
		Cell().SetInWall(this);
		GnomanEmpire.Instance.EntityManager.AddToUpdateList(this);
	}

	public override void OnDelete()
	{
		Cell().SetInWall(null);
		GnomanEmpire.Instance.EntityManager.RemoveFromUpdateList(this);
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 position)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		Map map = GnomanEmpire.Instance.Map;
		float lightLevel = Cell().LightLevel;
		Color color = gameDefs.MaterialDef(mMaterialID).ConvertColor(lightLevel);
		Color color2 = GameEntity.Darken(SpriteDef.NoTintColor, lightLevel);
		Vector2 pos = GnomanEmpire.Instance.Camera.MapIndexToScreenCoords(Position);
		PlantDef plantDef = gameDefs.PlantDefFromMaterial(mMaterialID);
		SpriteDesc[] array = plantDef.StateSprites["Sapling"];
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		SpriteDesc[] array2 = array;
		foreach (SpriteDesc spriteDesc in array2)
		{
			entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.GetSpriteID(mMaterialID)), pos, (spriteDesc.MaterialIndex == -1) ? color2 : color);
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
		else if (GnomanEmpire.Instance.Region.Season() != Season.Winter && GnomanEmpire.Instance.Region.OutsideLight > 0.75f)
		{
			mTimeToGrow -= dt;
			if (mTimeToGrow < 0f)
			{
				Grow();
			}
		}
	}

	private void Grow()
	{
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		entityManager.SpawnEntity(new Tree(Position, mMaterialID));
		entityManager.DeleteEntity(this);
	}

	public void Deconstruct()
	{
		PlantDef plantDef = GnomanEmpire.Instance.GameDefs.PlantDefFromMaterial(mMaterialID);
		Item item = new Item(Position, plantDef.SeedItemID, mMaterialID);
		GnomanEmpire.Instance.Fortress.CreateItem(item);
		GnomanEmpire.Instance.EntityManager.DeleteEntity(this);
	}
}
