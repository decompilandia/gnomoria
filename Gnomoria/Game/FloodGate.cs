using System.Collections.Generic;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class FloodGate : Mechanism
{
	public FloodGate(Vector3 position, string mechanismID, List<Item> components)
		: base(position, mechanismID, components)
	{
	}

	public FloodGate(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
	}

	public override int TypeID()
	{
		return 12;
	}

	public override void OnDelete()
	{
		base.OnDelete();
		Open(deleting: true);
	}

	public override void Update(float dt)
	{
		base.Update(dt);
		OnSystemUpdate();
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 position)
	{
		Map map = GnomanEmpire.Instance.Map;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		Color color = gameDefs.MaterialDef(base.MaterialID).ConvertColor(map.GetCell(position).LightLevel);
		Vector2 pos = GnomanEmpire.Instance.Camera.MapIndexToScreenCoords(position);
		SpriteDesc[] array;
		SpriteDesc[] array2;
		if (!mProperties.HasFlag(ConstructionProperty.BlocksMovement) || position.Z < Position.Z)
		{
			array = mConstructionDef.StateSprites["Open"];
			array2 = array;
			foreach (SpriteDesc spriteDesc in array2)
			{
				entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.SpriteID), pos, color);
			}
			return;
		}
		array = mConstructionDef.SpriteIDs;
		array2 = array;
		foreach (SpriteDesc spriteDesc in array2)
		{
			entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.SpriteID), pos, color);
		}
		MapCell cell = map.GetCell(position - Vector3.UnitZ);
		if (cell != null && cell.HasFloor() && cell.EmbeddedFloor != this)
		{
			array = mConstructionDef.StateSprites["ClosedTop"];
			array2 = array;
			foreach (SpriteDesc spriteDesc in array2)
			{
				entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.SpriteID), pos, color);
			}
		}
	}

	public override void OnSystemUpdate()
	{
		if (HasPower())
		{
			Close();
		}
		else
		{
			Open();
		}
	}

	private bool HasPower()
	{
		if (base.System == null)
		{
			return false;
		}
		return base.System.IsActive;
	}

	private void Open(bool deleting = false)
	{
		if (!mProperties.HasFlag(ConstructionProperty.BlocksMovement))
		{
			return;
		}
		mProperties.ClearFlag(ConstructionProperty.BlocksMovement);
		mProperties.ClearFlag(ConstructionProperty.BlocksLOS);
		Map map = GnomanEmpire.Instance.Map;
		Vector3 pos = new Vector3((int)Position.X, (int)Position.Y, (int)Position.Z - 1);
		MapCell cell = map.GetCell(pos);
		if (cell != null && cell.EmbeddedFloor == this)
		{
			cell.SetInFloor(null);
			map.NavGraph.RemoveTile(pos);
			MapCell cell2 = Cell();
			int loopGuard = 0;
			while (cell.Objects.Count > 0)
			{
				if (++loopGuard > 4096)
				{
					FreezeWatchdog.BoundHit("FloodGate.Open.Objects", loopGuard, "remaining=" + cell.Objects.Count);
					break;
				}
				int before = cell.Objects.Count;
				cell.Objects[0].MoveTo(Position);
				if (cell.Objects.Count >= before)
				{
					FreezeWatchdog.BoundHit("FloodGate.Open.Objects.stuck", loopGuard, "remaining=" + cell.Objects.Count);
					break;
				}
			}
			loopGuard = 0;
			while (cell.Characters.Count > 0)
			{
				if (++loopGuard > 4096)
				{
					FreezeWatchdog.BoundHit("FloodGate.Open.Characters", loopGuard, "remaining=" + cell.Characters.Count);
					break;
				}
				int before = cell.Characters.Count;
				cell.Characters[0].MoveTo(Position, stopPathing: true);
				if (cell.Characters.Count >= before)
				{
					FreezeWatchdog.BoundHit("FloodGate.Open.Characters.stuck", loopGuard, "remaining=" + cell.Characters.Count);
					break;
				}
			}
			if (cell.Liquid != null)
			{
				cell.Liquid.OnWallRemoved(cell2);
				cell.Liquid.ActivateNeighbours();
			}
		}
		map.NavGraph.AddTile(Position);
		map.NotifyAdjacentOfRemovedWall(Position);
		GnomanEmpire.Instance.Fortress.UpdateLightSources(Position);
		if (!deleting)
		{
			GnomanEmpire.Instance.AudioManager.FireSFXEvent3D("MECHANICAL_WALL_OPEN", Position);
		}
	}

	private void Close()
	{
		if (mProperties.HasFlag(ConstructionProperty.BlocksMovement))
		{
			return;
		}
		mProperties.AddFlag(ConstructionProperty.BlocksMovement);
		mProperties.AddFlag(ConstructionProperty.BlocksLOS);
		Map map = GnomanEmpire.Instance.Map;
		Vector3 vector = new Vector3((int)Position.X, (int)Position.Y, (int)Position.Z - 1);
		MapCell cell = map.GetCell(vector);
		if (cell != null && !cell.HasFloor())
		{
			cell.SetInFloor(this);
			map.NavGraph.AddTile(vector);
			MapCell mapCell = Cell();
			int loopGuard = 0;
			while (mapCell.Objects.Count > 0)
			{
				if (++loopGuard > 4096)
				{
					FreezeWatchdog.BoundHit("FloodGate.Close.Objects", loopGuard, "remaining=" + mapCell.Objects.Count);
					break;
				}
				int before = mapCell.Objects.Count;
				mapCell.Objects[0].MoveTo(vector);
				if (mapCell.Objects.Count >= before)
				{
					FreezeWatchdog.BoundHit("FloodGate.Close.Objects.stuck", loopGuard, "remaining=" + mapCell.Objects.Count);
					break;
				}
			}
			loopGuard = 0;
			while (mapCell.Characters.Count > 0)
			{
				if (++loopGuard > 4096)
				{
					FreezeWatchdog.BoundHit("FloodGate.Close.Characters", loopGuard, "remaining=" + mapCell.Characters.Count);
					break;
				}
				int before = mapCell.Characters.Count;
				mapCell.Characters[0].MoveTo(vector);
				if (mapCell.Characters.Count >= before)
				{
					FreezeWatchdog.BoundHit("FloodGate.Close.Characters.stuck", loopGuard, "remaining=" + mapCell.Characters.Count);
					break;
				}
			}
			if (mapCell.Liquid != null)
			{
				if (cell.Liquid == null)
				{
					Liquid gameEnt = new Liquid(vector, mapCell.Liquid.MaterialID, mapCell.Liquid.Amount, -Vector3.UnitZ, infinite: false);
					GnomanEmpire.Instance.EntityManager.SpawnEntityImmediate(gameEnt);
					mapCell.RemoveLiquid();
				}
				else if (cell.Liquid.MaterialID == mapCell.Liquid.MaterialID)
				{
					cell.Liquid.AddAmount(mapCell.Liquid.Amount);
					mapCell.Liquid.RemoveAmount(mapCell.Liquid.Amount);
				}
				else
				{
					GnomanEmpire.Instance.EntityManager.DeleteEntity(mapCell.Liquid);
				}
			}
		}
		else
		{
			MapCell mapCell = Cell();
			foreach (Character character in mapCell.Characters)
			{
				character.Killed();
			}
			if (mapCell.Liquid != null)
			{
				GnomanEmpire.Instance.EntityManager.DeleteEntity(mapCell.Liquid);
			}
		}
		map.NavGraph.RemoveTile(Position);
		GnomanEmpire.Instance.Fortress.UpdateLightSources(Position);
		GnomanEmpire.Instance.AudioManager.FireSFXEvent3D("MECHANICAL_WALL_CLOSE", Position);
	}
}
