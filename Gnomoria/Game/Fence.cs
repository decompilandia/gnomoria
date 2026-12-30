using System.Collections.Generic;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class Fence : Construction
{
	public Fence(Vector3 position, string constructionID, List<Item> components)
		: base(position, constructionID, components)
	{
	}

	public Fence(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
	}

	public override int TypeID()
	{
		return 40;
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 position)
	{
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		Map map = GnomanEmpire.Instance.Map;
		Camera camera = GnomanEmpire.Instance.Camera;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		MapCell cell = map.GetCell(Position + camera.RotateMapVector3(new Vector2(-1f, 0f)));
		MapCell cell2 = map.GetCell(Position + camera.RotateMapVector3(new Vector2(0f, -1f)));
		MapCell cell3 = map.GetCell(Position + camera.RotateMapVector3(new Vector2(1f, 0f)));
		MapCell cell4 = map.GetCell(Position + camera.RotateMapVector3(new Vector2(0f, 1f)));
		bool flag = cell?.BlocksMovement() ?? false;
		bool flag2 = cell2?.BlocksMovement() ?? false;
		bool flag3 = cell3?.BlocksMovement() ?? false;
		bool flag4 = cell4?.BlocksMovement() ?? false;
		float lightLevel = Cell().LightLevel;
		Color color = gameDefs.MaterialDef(base.MaterialID).ConvertColor(lightLevel);
		Color color2 = GameEntity.Darken(SpriteDef.NoTintColor, lightLevel);
		Vector2 pos = GnomanEmpire.Instance.Camera.MapIndexToScreenCoords(position);
		if (mConstructionDef.StateSprites.TryGetValue("Default", out var value))
		{
			SpriteDesc[] array = value;
			foreach (SpriteDesc spriteDesc in array)
			{
				entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.SpriteID), pos, (spriteDesc.MaterialIndex == 0) ? color : color2);
			}
		}
		if (!flag && !flag2 && !flag3 && !flag4 && mConstructionDef.StateSprites.TryGetValue("Single", out value))
		{
			SpriteDesc[] array = value;
			foreach (SpriteDesc spriteDesc in array)
			{
				entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.SpriteID), pos, (spriteDesc.MaterialIndex == 0) ? color : color2);
			}
		}
		if (flag && mConstructionDef.StateSprites.TryGetValue("TopLeft", out value))
		{
			SpriteDesc[] array = value;
			foreach (SpriteDesc spriteDesc in array)
			{
				entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.SpriteID), pos, (spriteDesc.MaterialIndex == 0) ? color : color2);
			}
		}
		if (flag2 && mConstructionDef.StateSprites.TryGetValue("TopRight", out value))
		{
			SpriteDesc[] array = value;
			foreach (SpriteDesc spriteDesc in array)
			{
				entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.SpriteID), pos, (spriteDesc.MaterialIndex == 0) ? color : color2);
			}
		}
		if (flag3 && mConstructionDef.StateSprites.TryGetValue("BottomRight", out value))
		{
			SpriteDesc[] array = value;
			foreach (SpriteDesc spriteDesc in array)
			{
				entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.SpriteID), pos, (spriteDesc.MaterialIndex == 0) ? color : color2);
			}
		}
		if (flag4 && mConstructionDef.StateSprites.TryGetValue("BottomLeft", out value))
		{
			SpriteDesc[] array = value;
			foreach (SpriteDesc spriteDesc in array)
			{
				entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.SpriteID), pos, (spriteDesc.MaterialIndex == 0) ? color : color2);
			}
		}
	}
}
