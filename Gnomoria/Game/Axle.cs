using System;
using System.Collections.Generic;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class Axle : Mechanism
{
	public Axle(Vector3 position, string mechanismID, List<Item> components)
		: base(position, mechanismID, components)
	{
	}

	public Axle(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
		if (GnomanEmpire.Instance.LoadingSaveVersion < 77 && mMechanismID == GameLibrary.MechanismID.Axle.ToString() && mConnections.Count > 0 && Math.Abs((Position - mConnections[0].Position).Y) == 1f)
		{
			base.Orientation = CameraOrientation.FrontRight;
		}
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
	}

	public override int TypeID()
	{
		return 9;
	}

	public override void OnSpawn()
	{
		if (GnomanEmpire.Instance.GameDefs.MechanismDef(mMechanismID).BuildsIn != MechanismDef.BuildSlot.Axle)
		{
			base.OnSpawn();
			return;
		}
		if (mAnimation != null)
		{
			GnomanEmpire.Instance.EntityManager.AddToUpdateList(this);
		}
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(Position);
		cell.Axle = this;
		if (mEngaged)
		{
			MakeConnections();
		}
		OnSystemUpdate();
		GnomanEmpire.Instance.Fortress.TrackConstruction(this);
	}

	public override void PrepareForDeletion(bool cleanUp = false)
	{
		if (GnomanEmpire.Instance.GameDefs.MechanismDef(mMechanismID).BuildsIn != MechanismDef.BuildSlot.Axle)
		{
			base.PrepareForDeletion(cleanUp);
			return;
		}
		MapCell mapCell = Cell();
		mapCell.Axle = null;
		GnomanEmpire.Instance.Fortress.StopTrackingConstruction(this);
	}

	public override void OnDelete()
	{
		GnomanEmpire.Instance.EntityManager.RemoveFromUpdateList(this);
		if (GnomanEmpire.Instance.GameDefs.MechanismDef(mMechanismID).BuildsIn != MechanismDef.BuildSlot.Axle)
		{
			base.OnDelete();
			return;
		}
		BreakConnections();
		if (mMechanismJob != null)
		{
			mMechanismJob.RemoveJob();
		}
	}

	public override void Update(float dt)
	{
		if (mAnimation != null && base.System != null && base.System.IsActive)
		{
			mAnimation.Update(dt);
		}
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 position)
	{
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		Map map = GnomanEmpire.Instance.Map;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		float lightLevel = Cell().LightLevel;
		Color color = gameDefs.MaterialDef(base.MaterialID).ConvertColor(lightLevel);
		Color color2 = GameEntity.Darken(SpriteDef.NoTintColor, lightLevel);
		Vector2 pos = GnomanEmpire.Instance.Camera.MapIndexToScreenCoords(Position);
		Camera camera = GnomanEmpire.Instance.Camera;
		SpriteDesc[] array = mAnimation.TileDescs();
		if (Cell().EmbeddedWall == this && !Cell().HasFloor())
		{
			entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(array[0].SpriteID + "Floor"), pos, color);
		}
		SpriteDesc[] array2 = array;
		foreach (SpriteDesc spriteDesc in array2)
		{
			string text = spriteDesc.SpriteID;
			if (mConstructionDef.Rotates)
			{
				text += GnomanEmpire.Instance.Camera.RotationSpriteSuffix(base.Orientation);
			}
			entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(text), pos, (spriteDesc.MaterialIndex == 0) ? color : color2);
		}
	}

	protected override void MakeConnections()
	{
		Map map = GnomanEmpire.Instance.Map;
		Camera camera = GnomanEmpire.Instance.Camera;
		MechanismDef mechanismDef = GnomanEmpire.Instance.GameDefs.MechanismDef(mMechanismID);
		List<MechanicalSystem> connectedSystems = new List<MechanicalSystem>();
		Vector3[] connectionCells = mechanismDef.ConnectionCells;
		foreach (Vector3 vector in connectionCells)
		{
			Vector3 vector2 = camera.InverseRotateMapVector(vector, base.Orientation);
			Vector3 pos = Position + vector2;
			if (MakeConnection(pos, ref connectedSystems))
			{
				if (vector == Vector3.Zero)
				{
					MakeConnection(Position - Vector3.UnitZ, ref connectedSystems);
				}
				else
				{
					MakeConnection(Position - vector2, ref connectedSystems);
				}
				break;
			}
		}
		if (connectedSystems.Count == 0)
		{
			SetSystem(new MechanicalSystem());
			OnSystemUpdate();
			GnomanEmpire.Instance.Fortress.AddMechanicalSystem(base.System);
			return;
		}
		SetSystem(connectedSystems[0]);
		if (connectedSystems.Count <= 1)
		{
			return;
		}
		foreach (Mechanism mConnection in mConnections)
		{
			if (mConnection.System != base.System)
			{
				MergeSystem(mConnection, base.System);
			}
		}
	}

	private bool MakeConnection(Vector3 pos, ref List<MechanicalSystem> connectedSystems)
	{
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(pos);
		if (cell == null)
		{
			return false;
		}
		if (pos.Z > Position.Z && Cell().EmbeddedFloor is Mechanism)
		{
			return false;
		}
		if (cell.EmbeddedFloor is Mechanism mechanism && mechanism != this && AttemptConnection(mechanism, ref connectedSystems))
		{
			return true;
		}
		if (cell.EmbeddedWall is Mechanism mechanism2 && mechanism2 != this && AttemptConnection(mechanism2, ref connectedSystems))
		{
			return true;
		}
		Mechanism axle = cell.Axle;
		if (axle != null && axle != this && AttemptConnection(axle, ref connectedSystems))
		{
			return true;
		}
		return false;
	}

	public override Vector3[] ConnectionCells()
	{
		if (mConnections.Count == 0)
		{
			MechanismDef mechanismDef = GnomanEmpire.Instance.GameDefs.MechanismDef(mMechanismID);
			Camera camera = GnomanEmpire.Instance.Camera;
			Vector3[] array = new Vector3[mechanismDef.ConnectionCells.Length];
			for (int i = 0; i < mechanismDef.ConnectionCells.Length; i++)
			{
				ref Vector3 reference = ref array[i];
				reference = camera.InverseRotateMapVector(mechanismDef.ConnectionCells[i], base.Orientation);
			}
			return array;
		}
		if (mConnections.Count > 1)
		{
			return new Vector3[0];
		}
		Vector3 vector = Position - mConnections[0].Position;
		if (vector == Vector3.Zero)
		{
			vector.Z = -1f;
		}
		return new Vector3[1] { vector };
	}
}
