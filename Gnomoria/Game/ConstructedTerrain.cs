using System.Collections.Generic;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class ConstructedTerrain : Construction
{
	protected ConstructedTerrainType mType;

	public ConstructedTerrainType Type => mType;

	public ConstructedTerrain(Vector3 position, string constructionID, List<Item> components, ConstructedTerrainType type)
		: base(position, constructionID, components)
	{
		mType = type;
	}

	public ConstructedTerrain(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
		mType = (ConstructedTerrainType)reader.ReadByte();
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write((byte)mType);
	}

	public override int TypeID()
	{
		return 7;
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 position)
	{
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		Map map = GnomanEmpire.Instance.Map;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		float lightLevel = map.GetCell(position).LightLevel;
		Color color = gameDefs.MaterialDef(base.MaterialID).ConvertColor(lightLevel);
		Color color2 = GameEntity.Darken(SpriteDef.NoTintColor, lightLevel);
		Vector2 pos = GnomanEmpire.Instance.Camera.MapIndexToScreenCoords(position);
		SpriteDesc[] array = mConstructionDef.SpriteIDs;
		if (mType == ConstructedTerrainType.Wall && map.HalfWalls && mConstructionDef.StateSprites.ContainsKey("HalfWall"))
		{
			array = mConstructionDef.StateSprites["HalfWall"];
		}
		SpriteDesc[] array2 = array;
		foreach (SpriteDesc spriteDesc in array2)
		{
			string text = MaterialAtIndex(spriteDesc.MaterialIndex);
			string spriteID = spriteDesc.GetSpriteID(text);
			entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteID), pos, (spriteDesc.MaterialIndex == -1) ? color2 : gameDefs.MaterialDef(text).ConvertColor(lightLevel));
		}
	}

	public override void OnSpawn()
	{
		if (mType == ConstructedTerrainType.Wall)
		{
			MapCell mapCell = Cell();
			mapCell.SetInWall(this);
			if (mapCell.Liquid != null)
			{
				GnomanEmpire.Instance.EntityManager.DeleteEntity(mapCell.Liquid);
			}
			UpdateNeighbouringRoom(remove: false);
		}
		else
		{
			Map map = GnomanEmpire.Instance.Map;
			MapCell mapCell = map.GetCell(Position);
			mapCell.SetInFloor(this);
			map.NavGraph.AddTile(Position);
			if (mapCell.Designation is Room)
			{
				Room room = mapCell.Designation as Room;
				room.AddFurniture(this);
			}
		}
		GnomanEmpire.Instance.Fortress.TrackConstruction(this);
	}

	public override void PrepareForDeletion(bool cleanUp = false)
	{
		if (mType == ConstructedTerrainType.Wall)
		{
			Cell().SetInWall(null);
			if (!cleanUp && mProperties.HasFlag(ConstructionProperty.BlocksMovement))
			{
				Map map = GnomanEmpire.Instance.Map;
				map.NavGraph.AddTile(Position);
				map.NotifyAdjacentOfRemovedWall(Position);
			}
		}
		else
		{
			MapCell mapCell = Cell();
			mapCell.SetInFloor(null);
			Map map = GnomanEmpire.Instance.Map;
			if (!cleanUp)
			{
				map.NavGraph.RemoveTile(Position);
			}
			if (mapCell.Designation is Room)
			{
				Room room = mapCell.Designation as Room;
				room.RemoveFurniture(this);
			}
		}
		base.PrepareForDeletion(cleanUp);
	}

	public override void Deconstruct(Vector3 componentPos, bool deleteImmediate = false)
	{
		if (mType == ConstructedTerrainType.Wall)
		{
			UpdateNeighbouringRoom(remove: true);
			Map map = GnomanEmpire.Instance.Map;
			Vector3 vector = new Vector3((int)Position.X, (int)Position.Y, (int)Position.Z - 1);
			MapCell cell = map.GetCell(vector);
			if (cell != null && cell.EmbeddedFloor == this && (cell.EmbeddedWall != null || cell.Designation != null))
			{
				Cell().SetInWall(null);
				if (mProperties.HasFlag(ConstructionProperty.BlocksMovement))
				{
					mProperties.ClearFlag(ConstructionProperty.BlocksMovement);
					GnomanEmpire.Instance.Map.NavGraph.AddTile(Position);
					map.NotifyAdjacentOfRemovedWall(Position);
				}
				Position = vector;
				mType = ConstructedTerrainType.Floor;
				mConstructionID = GnomanEmpire.Instance.GameDefs.ConstructionSettings.GetMatchingFloor(mConstructionID);
				mConstructionDef = GnomanEmpire.Instance.GameDefs.ConstructionDef(mConstructionID);
				return;
			}
		}
		Fortress fortress = GnomanEmpire.Instance.Fortress;
		foreach (Item mComponent in mComponents)
		{
			mComponent.Parent = null;
			mComponent.MoveTo(componentPos);
			fortress.AddItem(mComponent);
		}
		if (deleteImmediate)
		{
			GnomanEmpire.Instance.EntityManager.DeleteEntityImmediate(this);
		}
		else
		{
			GnomanEmpire.Instance.EntityManager.DeleteEntity(this);
		}
	}

	private void UpdateNeighbouringRoom(bool remove)
	{
		Vector3[] array = new Vector3[8]
		{
			new Vector3(-1f, -1f, 0f),
			new Vector3(0f, -1f, 0f),
			new Vector3(1f, -1f, 0f),
			new Vector3(-1f, 0f, 0f),
			new Vector3(1f, 0f, 0f),
			new Vector3(-1f, 1f, 0f),
			new Vector3(0f, 1f, 0f),
			new Vector3(1f, 1f, 0f)
		};
		Map map = GnomanEmpire.Instance.Map;
		Vector3[] array2 = array;
		foreach (Vector3 vector in array2)
		{
			MapCell cell = map.GetCell(vector + Position);
			if (cell != null && cell.Designation is Room)
			{
				Room room = cell.Designation as Room;
				if (remove)
				{
					room.RemoveBorderingConstruction(this);
				}
				else
				{
					room.AddBorderingConstruction(this);
				}
			}
		}
	}
}
