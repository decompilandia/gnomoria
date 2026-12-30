using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class Mineral : GameEntity
{
	private string mMaterialID;

	public string MaterialID => mMaterialID;

	public Mineral(Vector3 position, string materialID)
		: base(position)
	{
		mMaterialID = materialID;
	}

	public Mineral(BinaryReader reader, GameEntityManager entMan)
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
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mMaterialID);
	}

	public override int TypeID()
	{
		return 17;
	}

	public override string Name()
	{
		MaterialProperty materialProperty = GnomanEmpire.Instance.GameDefs.MaterialDef(mMaterialID);
		return materialProperty.Name;
	}

	public override void OnSpawn()
	{
		Cell().EmbeddedWall = this;
	}

	public override void OnDelete()
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		ItemSettings itemSettings = gameDefs.ItemSettings;
		GnomanEmpire.Instance.Fortress.CreateItem(new Item(Position, itemSettings.MaterialTypeToItemID(gameDefs.MaterialDef(mMaterialID).Type), mMaterialID));
		MapCell mapCell = Cell();
		if (mapCell.EmbeddedWall == this)
		{
			mapCell.EmbeddedWall = null;
		}
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 position)
	{
		Map map = GnomanEmpire.Instance.Map;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		MapCell mapCell = Cell();
		Color color = gameDefs.MaterialDef(mMaterialID).ConvertColor(mapCell.LightLevel);
		Color color2 = GameEntity.Darken(SpriteDef.NoTintColor, mapCell.LightLevel);
		Vector2 pos = GnomanEmpire.Instance.Camera.MapIndexToScreenCoords(Position);
		if (!map.GetCell(Position).HasWall())
		{
			return;
		}
		SpriteDesc[] array = gameDefs.TerrainSettings.MaterialToEmbeddedSprite(mMaterialID);
		if (array != null)
		{
			GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
			SpriteDesc[] array2 = array;
			foreach (SpriteDesc spriteDesc in array2)
			{
				entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.SpriteID), pos, (spriteDesc.MaterialIndex == -1) ? color2 : color);
			}
			base.Draw(spriteBatch, position);
		}
	}
}
