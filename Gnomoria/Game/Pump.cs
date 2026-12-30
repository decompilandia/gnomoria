using System.Collections.Generic;
using System.IO;
using System.Linq;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class Pump : Mechanism
{
	protected SFXEvent mSFX = null;

	public Pump(Vector3 position, string mechanismID, List<Item> components)
		: base(position, mechanismID, components)
	{
		mSFX = new SFXEvent("PUMP_RUNNING", Position);
	}

	public Pump(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
		mSFX = new SFXEvent("PUMP_RUNNING", Position);
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
	}

	public override int TypeID()
	{
		return 41;
	}

	public override void OnSpawn()
	{
		if (mAnimation != null)
		{
			GnomanEmpire.Instance.EntityManager.AddToUpdateList(this);
		}
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(Position);
		cell.SetInFloor(this);
		map.NavGraph.AddTile(Position);
		Vector3 pos = new Vector3((int)Position.X, (int)Position.Y, (int)Position.Z + 1);
		MapCell cell2 = map.GetCell(pos);
		cell2.SetInWall(this);
		GnomanEmpire.Instance.Fortress.TrackConstruction(this);
		if (mEngaged)
		{
			MakeConnections();
		}
		OnSystemUpdate();
	}

	public override void OnDelete()
	{
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(Position);
		cell.SetInFloor(null);
		map.NavGraph.RemoveTile(Position);
		Vector3 pos = new Vector3((int)Position.X, (int)Position.Y, (int)Position.Z + 1);
		MapCell cell2 = map.GetCell(pos);
		cell2.SetInWall(null);
		GnomanEmpire.Instance.Fortress.StopTrackingConstruction(this);
		BreakConnections();
		if (mMechanismJob != null)
		{
			mMechanismJob.RemoveJob();
		}
		mSFX.Stop();
	}

	public override void Update(float dt)
	{
		if (mAnimation != null && base.System != null && base.System.IsActive)
		{
			mAnimation.Update(dt);
		}
		PumpLiquid(dt);
		if (base.System != null && base.System.IsActive)
		{
			mSFX.Update();
			if (GnomanEmpire.Instance.World.Paused.Value)
			{
				mSFX.Paused = true;
			}
			else if (mSFX.Paused)
			{
				mSFX.Paused = false;
			}
		}
		else
		{
			mSFX.Paused = true;
		}
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 position)
	{
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		Map map = GnomanEmpire.Instance.Map;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		float lightLevel = map.GetCell(position).LightLevel;
		Color color = GameEntity.Darken(SpriteDef.NoTintColor, lightLevel);
		Vector2 pos = GnomanEmpire.Instance.Camera.MapIndexToScreenCoords(position);
		ConstructionDef constructionDef = gameDefs.ConstructionDef(base.ConstructionID);
		SpriteDesc[] array = mConstructionDef.SpriteIDs;
		if (position.Z > Position.Z && mAnimation != null)
		{
			array = mAnimation.TileDescs();
		}
		SpriteDesc[] array2 = array;
		foreach (SpriteDesc spriteDesc in array2)
		{
			string spriteID = spriteDesc.GetSpriteID(base.MaterialID);
			string materialID = mComponents[constructionDef.ComponentIndex(spriteDesc.MaterialIndex)].MaterialID;
			Color color2 = gameDefs.MaterialDef(materialID).ConvertColor(lightLevel);
			entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteID), pos, (spriteDesc.MaterialIndex == -1) ? color : color2);
		}
	}

	public override void OnSystemUpdate()
	{
		if (HasPower())
		{
			GnomanEmpire.Instance.EntityManager.AddToUpdateList(this);
		}
		else
		{
			GnomanEmpire.Instance.EntityManager.RemoveFromUpdateList(this);
		}
	}

	protected override bool MakeConnection(Mechanism mechanism)
	{
		if (!base.MakeConnection(mechanism))
		{
			Vector3 value = Position - mechanism.Position + Vector3.UnitZ;
			if (!mechanism.ConnectionCells().Contains(value))
			{
				return false;
			}
			ForceConnection(mechanism);
			return true;
		}
		return true;
	}

	private bool HasPower()
	{
		if (base.System == null)
		{
			return false;
		}
		return base.System.IsActive;
	}

	private void PumpLiquid(float dt)
	{
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(Position);
		MapCell cell2 = map.GetCell(Position + Vector3.UnitZ);
		if (map.IsWalkable(Position) && cell2.Liquid != null)
		{
			float amount = 0.2f * dt;
			cell2.Liquid.RemoveAmount(amount);
			if (cell.Liquid != null)
			{
				cell.Liquid.AddAmount(amount);
				return;
			}
			Liquid gameEnt = new Liquid(Position, cell2.Liquid.MaterialID, amount, -Vector3.UnitZ, infinite: false);
			GnomanEmpire.Instance.EntityManager.SpawnEntityImmediate(gameEnt);
		}
	}
}
