using System.Collections.Generic;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class Hatch : Mechanism
{
	public Hatch(Vector3 position, string mechanismID, List<Item> components)
		: base(position, mechanismID, components)
	{
	}

	public Hatch(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
	}

	public override int TypeID()
	{
		return 13;
	}

	public override void PrepareForDeletion(bool cleanUp = false)
	{
		base.PrepareForDeletion(cleanUp);
		Open(deleting: true);
	}

	public override void Update(float dt)
	{
		base.Update(dt);
		OnSystemUpdate();
	}

	public override void OnSpawn()
	{
		if (mAnimation != null)
		{
			GnomanEmpire.Instance.EntityManager.AddToUpdateList(this);
		}
		MapCell mapCell = Cell();
		mapCell.SetInWall(this);
		if (mProperties.HasFlag(ConstructionProperty.BlocksMovement))
		{
			GnomanEmpire.Instance.Map.NavGraph.RemoveTile(Position);
		}
		if (mapCell.Designation is Room)
		{
			Room room = mapCell.Designation as Room;
			room.AddFurniture(this);
		}
		GnomanEmpire.Instance.Fortress.TrackConstruction(this);
		if (mEngaged)
		{
			MakeConnections();
		}
		OnSystemUpdate();
	}

	public override void OnDelete()
	{
		MapCell mapCell = Cell();
		if (mapCell.Designation is Room)
		{
			Room room = mapCell.Designation as Room;
			room.RemoveFurniture(this);
		}
		GnomanEmpire.Instance.Fortress.StopTrackingConstruction(this);
		BreakConnections();
		if (mMechanismJob != null)
		{
			mMechanismJob.RemoveJob();
		}
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 position)
	{
		Map map = GnomanEmpire.Instance.Map;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		float lightLevel = Cell().LightLevel;
		Color color = GameEntity.Darken(SpriteDef.NoTintColor, lightLevel);
		Color color2 = gameDefs.MaterialDef(base.MaterialID).ConvertColor(lightLevel);
		Vector2 pos = GnomanEmpire.Instance.Camera.MapIndexToScreenCoords(Position);
		SpriteDesc[] array = mConstructionDef.SpriteIDs;
		if (!mProperties.HasFlag(ConstructionProperty.BlocksLOS))
		{
			array = mConstructionDef.StateSprites["Open"];
		}
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		SpriteDesc[] array2 = array;
		foreach (SpriteDesc spriteDesc in array2)
		{
			string text = MaterialAtIndex(spriteDesc.MaterialIndex);
			string spriteID = spriteDesc.GetSpriteID(text);
			entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.SpriteID), pos, (spriteDesc.MaterialIndex == -1) ? color : gameDefs.MaterialDef(text).ConvertColor(lightLevel));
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
		if (!mProperties.HasFlag(ConstructionProperty.BlocksLOS))
		{
			return;
		}
		mProperties.ClearFlag(ConstructionProperty.BlocksLOS);
		MapCell mapCell = Cell();
		mapCell.SetInFloor(null);
		GnomanEmpire.Instance.Map.NavGraph.RemoveTile(Position);
		foreach (GameEntity @object in mapCell.Objects)
		{
			@object.OnFloorRemoved(mapCell);
		}
		if (mapCell.Liquid != null)
		{
			mapCell.Liquid.OnFloorRemoved(mapCell);
			mapCell.Liquid.ActivateNeighbours();
		}
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(Position + Vector3.UnitZ);
		if (cell != null && cell.Liquid != null)
		{
			cell.Liquid.OnFloorRemoved(mapCell);
		}
		GnomanEmpire.Instance.Fortress.UpdateLightSources(Position);
		GnomanEmpire.Instance.Map.PropagateOutside(Position + new Vector3(0f, 0f, 1f), outside: true);
		if (!deleting)
		{
			GnomanEmpire.Instance.AudioManager.FireSFXEvent3D("HATCH_OPEN", Position);
		}
	}

	private void Close()
	{
		if (!mProperties.HasFlag(ConstructionProperty.BlocksLOS))
		{
			mProperties.AddFlag(ConstructionProperty.BlocksLOS);
			MapCell mapCell = Cell();
			mapCell.SetInFloor(this);
			GnomanEmpire.Instance.Map.NavGraph.AddTile(Position);
			GnomanEmpire.Instance.Fortress.UpdateLightSources(Position);
			GnomanEmpire.Instance.Map.PropagateOutside(Position + new Vector3(0f, 0f, 1f), outside: false);
			GnomanEmpire.Instance.AudioManager.FireSFXEvent3D("HATCH_CLOSE", Position);
		}
	}
}
