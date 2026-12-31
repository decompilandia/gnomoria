using System.Collections.Generic;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class Stairs : Construction
{
	public Stairs(Vector3 position, string constructionID, List<Item> components)
		: base(position, constructionID, components)
	{
	}

	public Stairs(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
	}

	public override int TypeID()
	{
		return 2;
	}

	public override void OnSpawn()
	{
		Map map = GnomanEmpire.Instance.Map;
		MapCell mapCell = Cell();
		Vector3 pos = new Vector3((int)Position.X, (int)Position.Y, (int)Position.Z - 1);
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(pos);
		cell.SetInWall(this);
		mapCell.SetInWall(this);
		if (cell.NavGraphNode == null)
		{
			map.NavGraph.AddTile(pos);
		}
		map.NavGraph.ReestablishConnections(Position);
		if (mapCell.Designation is Room)
		{
			Room room = mapCell.Designation as Room;
			room.AddFurniture(this);
		}
		GnomanEmpire.Instance.Fortress.TrackConstruction(this);
	}

	public override void OnDelete()
	{
		Map map = GnomanEmpire.Instance.Map;
		MapCell mapCell = Cell();
		map.NavGraph.RemoveTile(new Vector3(Position.X, Position.Y, Position.Z - 1f));
		map.NavGraph.ReestablishConnections(Position);
		if (mapCell.Designation is Room)
		{
			Room room = mapCell.Designation as Room;
			room.RemoveFurniture(this);
		}
		GnomanEmpire.Instance.Fortress.StopTrackingConstruction(this);
		MapCell cell = map.GetCell(new Vector3(Position.X, Position.Y, Position.Z - 1f));
		if (cell != null)
		{
			int loopGuard = 0;
			while (cell.Objects.Count > 0)
			{
				if (++loopGuard > 4096)
				{
					FreezeWatchdog.BoundHit("Stairs.MoveObjects", loopGuard, "remaining=" + cell.Objects.Count);
					break;
				}
				int before = cell.Objects.Count;
				cell.Objects[0].MoveTo(Position);
				if (cell.Objects.Count >= before)
				{
					FreezeWatchdog.BoundHit("Stairs.MoveObjects.stuck", loopGuard, "remaining=" + cell.Objects.Count);
					break;
				}
			}
		}
	}

	public override void PrepareForDeletion(bool cleanUp = false)
	{
		Map map = GnomanEmpire.Instance.Map;
		map.GetCell((int)Position.Z - 1, (int)Position.Y, (int)Position.X).SetInWall(null);
		Cell().SetInWall(null);
		base.PrepareForDeletion(cleanUp);
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 position)
	{
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		Map map = GnomanEmpire.Instance.Map;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		float lightLevel = Cell().LightLevel;
		Color color = GameEntity.Darken(SpriteDef.NoTintColor, lightLevel);
		Vector2 pos = GnomanEmpire.Instance.Camera.MapIndexToScreenCoords(position);
		SpriteDesc[] array = mConstructionDef.SpriteIDs;
		if (position.Z < Position.Z)
		{
			array = mConstructionDef.StateSprites["Top"];
		}
		SpriteDesc[] array2 = array;
		foreach (SpriteDesc spriteDesc in array2)
		{
			string text = MaterialAtIndex(spriteDesc.MaterialIndex);
			string spriteID = spriteDesc.GetSpriteID(text);
			Color color2 = gameDefs.MaterialDef(text).ConvertColor(lightLevel);
			spriteID += GnomanEmpire.Instance.Camera.RotationSpriteSuffix(base.Orientation);
			entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteID), pos, (spriteDesc.MaterialIndex == -1) ? color : color2);
		}
	}
}
