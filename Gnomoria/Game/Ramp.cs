using System.Collections.Generic;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class Ramp : Construction
{
	public Ramp(Vector3 position, string constructionID, List<Item> components)
		: base(position, constructionID, components)
	{
	}

	public Ramp(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
	}

	public override int TypeID()
	{
		return 1;
	}

	public override void OnSpawn()
	{
		Cell().AddRamp(this);
		Map map = GnomanEmpire.Instance.Map;
		map.GetCell((int)Position.Z - 1, (int)Position.Y, (int)Position.X).AddRamp(this);
		if (map.NavGraph != null)
		{
			map.NavGraph.ReestablishConnections(Position);
		}
		GnomanEmpire.Instance.Fortress.TrackConstruction(this);
	}

	public override void OnDelete()
	{
		GnomanEmpire.Instance.Fortress.StopTrackingConstruction(this);
	}

	public override void PrepareForDeletion(bool cleanUp = false)
	{
		Cell().RemoveRamp();
		Map map = GnomanEmpire.Instance.Map;
		map.GetCell((int)Position.Z - 1, (int)Position.Y, (int)Position.X).RemoveRamp();
		MapCell mapCell = Cell();
		if (mapCell.EmbeddedFloor is Grass gameEnt)
		{
			GnomanEmpire.Instance.EntityManager.DeleteEntity(gameEnt);
		}
		if (!cleanUp && map.NavGraph != null)
		{
			map.NavGraph.ReestablishConnections(Position);
		}
		base.PrepareForDeletion(cleanUp);
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 position)
	{
		Map map = GnomanEmpire.Instance.Map;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		Camera camera = GnomanEmpire.Instance.Camera;
		Vector2 pos = camera.MapIndexToScreenCoords(position);
		MapCell cell = map.GetCell(Position + camera.RotateMapVector3(new Vector2(-1f, 0f)));
		MapCell cell2 = map.GetCell(Position + camera.RotateMapVector3(new Vector2(0f, -1f)));
		MapCell cell3 = map.GetCell(Position + camera.RotateMapVector3(new Vector2(0f, 1f)));
		MapCell cell4 = map.GetCell(Position + camera.RotateMapVector3(new Vector2(1f, 0f)));
		bool flag = cell?.HasSupport() ?? false;
		bool flag2 = cell2?.HasSupport() ?? false;
		bool flag3 = cell3?.HasSupport() ?? false;
		bool flag4 = cell4?.HasSupport() ?? false;
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		float lightLevel = Cell().LightLevel;
		Color color = GameEntity.Darken(SpriteDef.NoTintColor, lightLevel);
		string text;
		if (flag && flag2)
		{
			text = "TopLeftAndRightRamp";
		}
		else if (flag && flag3)
		{
			text = "TopAndBottomLeftRamp";
		}
		else if (flag2 && flag4)
		{
			text = "TopAndBottomRightRamp";
		}
		else if (flag3 && flag4)
		{
			text = "BottomLeftAndRightRamp";
		}
		else if (flag && flag4)
		{
			text = "TopLeftAndBottomRightRamp";
		}
		else if (flag2 && flag3)
		{
			text = "TopRightAndBottomLeftRamp";
		}
		else if (flag)
		{
			text = "TopLeftRamp";
		}
		else if (flag2)
		{
			text = "TopRightRamp";
		}
		else if (flag3)
		{
			text = "BottomLeftRamp";
		}
		else
		{
			if (!flag4)
			{
				return;
			}
			text = "BottomRightRamp";
		}
		if (position.Z < Position.Z)
		{
			text += "Top";
		}
		SpriteDesc[] array = mConstructionDef.StateSprites[text];
		SpriteDesc[] array2 = array;
		foreach (SpriteDesc spriteDesc in array2)
		{
			Color color2 = gameDefs.MaterialDef(MaterialAtIndex(spriteDesc.MaterialIndex)).ConvertColor(lightLevel);
			string spriteID = spriteDesc.GetSpriteID(base.MaterialID);
			entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteID), pos, (spriteDesc.MaterialIndex == -1) ? color : color2);
		}
		if (base.MaterialID == gameDefs.GrassSettings.GrownOnMaterialID && Cell().EmbeddedFloor is Grass grass)
		{
			grass.DrawGrassRamp(spriteBatch, position);
		}
	}

	public override void OnWallRemoved(MapCell cell)
	{
		Map map = GnomanEmpire.Instance.Map;
		int num = (int)Position.X;
		int num2 = (int)Position.Y;
		MapCell[][] array = map.Levels[(int)Position.Z];
		MapCell[] array2 = array[(int)Position.Y];
		bool flag = num > 0 && array2[num - 1].HasSupport();
		bool flag2 = num2 > 0 && array[num2 - 1][num].HasSupport();
		bool flag3 = num2 < map.mMapHeight - 1 && array[num2 + 1][num].HasSupport();
		bool flag4 = num < map.mMapWidth - 1 && array2[num + 1].HasSupport();
		if (!flag && !flag2 && !flag3 && !flag4)
		{
			Deconstruct();
		}
		else
		{
			map.NavGraph.ReestablishConnections(Position);
		}
	}

	public override void OnFloorRemoved(MapCell cell)
	{
		if (cell == Cell())
		{
			Deconstruct();
		}
	}
}
