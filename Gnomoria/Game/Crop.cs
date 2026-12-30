using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class Crop : GameEntity
{
	private string mMaterialID;

	private bool mWild;

	public string Material => mMaterialID;

	public bool Wild
	{
		get
		{
			return mWild;
		}
		set
		{
			mWild = value;
		}
	}

	public Crop(Vector3 position, string materialID)
		: base(position)
	{
		mMaterialID = materialID;
		mWild = false;
	}

	public Crop(Vector3 position, string materialID, bool wild)
		: base(position)
	{
		mMaterialID = materialID;
		mWild = wild;
	}

	public Crop(BinaryReader reader, GameEntityManager entMan)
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
		mWild = reader.ReadBoolean();
		entMan.AddToSerializationFinishedCallback(this);
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mMaterialID);
		writer.Write(mWild);
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 45 && Cell().NavGraphNode == null && GnomanEmpire.Instance.Map.IsWalkable(Position))
		{
			GnomanEmpire.Instance.Map.NavGraph.AddTile(Position);
		}
	}

	public override void OnSpawn()
	{
		Cell().SetInWall(this);
	}

	public override void OnDelete()
	{
		MapCell mapCell = Cell();
		if (mapCell.EmbeddedWall == this)
		{
			mapCell.SetInWall(null);
		}
	}

	public override int TypeID()
	{
		return 19;
	}

	public override string Name()
	{
		return (mWild ? "wild " : "") + GnomanEmpire.Instance.GameDefs.MaterialDef(mMaterialID).Name + " plant";
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 position)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		Map map = GnomanEmpire.Instance.Map;
		MapCell mapCell = Cell();
		float lightLevel = mapCell.LightLevel;
		Color color = gameDefs.MaterialDef(mMaterialID).ConvertColor(lightLevel);
		Color color2 = GameEntity.Darken(SpriteDef.NoTintColor, lightLevel);
		Vector2 pos = GnomanEmpire.Instance.Camera.MapIndexToScreenCoords(Position);
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		PlantDef plantDef = gameDefs.PlantDefFromMaterial(mMaterialID);
		SpriteDesc[] spriteIDs = plantDef.SpriteIDs;
		SpriteDesc[] array = spriteIDs;
		foreach (SpriteDesc spriteDesc in array)
		{
			entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.GetSpriteID(mMaterialID)), pos, (spriteDesc.MaterialIndex == -1) ? color2 : color);
		}
		base.Draw(spriteBatch, position);
	}

	public void Forage()
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		PlantDef plantDef = gameDefs.PlantDefFromMaterial(mMaterialID);
		Fortress fortress = GnomanEmpire.Instance.Fortress;
		fortress.CreateItem(new Item(Position, plantDef.SeedItemID, mMaterialID));
		if (GnomanEmpire.Instance.Rand.NextDouble() < 0.75)
		{
			fortress.CreateItem(new Item(Position, plantDef.SeedItemID, mMaterialID));
		}
		PlantDef.HarvestedItem[] harvestedItems = plantDef.HarvestedItems;
		foreach (PlantDef.HarvestedItem harvestedItem in harvestedItems)
		{
			fortress.CreateItem(new Item(Position, harvestedItem.ItemID, harvestedItem.MaterialID));
		}
		GnomanEmpire.Instance.EntityManager.DeleteEntity(this);
	}
}
