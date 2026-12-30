using System.Collections.Generic;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class Powersource : Mechanism
{
	protected bool mPowered;

	protected SFXEvent mSFX = null;

	public Powersource(Vector3 position, string mechanismID, List<Item> components)
		: base(position, mechanismID, components)
	{
		mPowered = false;
		if (GnomanEmpire.Instance.GameDefs.MechanismSettings.IsWindmill(base.MechanismID))
		{
			mSFX = new SFXEvent("WINDMILL_RUNNING", Position);
		}
	}

	public Powersource(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
		mPowered = reader.ReadBoolean();
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
		if (GnomanEmpire.Instance.GameDefs.MechanismSettings.IsWindmill(base.MechanismID))
		{
			mSFX = new SFXEvent("WINDMILL_RUNNING", Position);
		}
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mPowered);
	}

	public override int TypeID()
	{
		return 14;
	}

	public override void Update(float dt)
	{
		if (GnomanEmpire.Instance.GameDefs.MechanismSettings.IsWindmill(base.MechanismID) && Cell().Outside != mPowered)
		{
			SetPowered(Cell().Outside);
		}
		if (mPowered && mAnimation != null)
		{
			mAnimation.Update(dt);
		}
		if (mSFX == null)
		{
			return;
		}
		if (!mPowered)
		{
			mSFX.Paused = true;
			return;
		}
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
		SpriteDesc[] array2;
		if (GnomanEmpire.Instance.GameDefs.MechanismSettings.IsWindmill(base.MechanismID))
		{
			SpriteDesc[] array = mAnimation.TileDescs();
			if (!Cell().HasFloor())
			{
				entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(array[0].SpriteID + "Floor"), pos, color);
			}
			array2 = array;
			foreach (SpriteDesc spriteDesc in array2)
			{
				string text = spriteDesc.SpriteID;
				if (mConstructionDef.Rotates)
				{
					text += GnomanEmpire.Instance.Camera.RotationSpriteSuffix(base.Orientation);
				}
				entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(text), pos, (spriteDesc.MaterialIndex == 0) ? color : color2);
			}
			return;
		}
		array2 = mConstructionDef.SpriteIDs;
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

	public override void OnSpawn()
	{
		base.OnSpawn();
		if (GnomanEmpire.Instance.GameDefs.MechanismSettings.IsWindmill(base.MechanismID) && Cell().Outside)
		{
			SetPowered(powered: true);
		}
	}

	public override void OnDelete()
	{
		base.OnDelete();
		if (mSFX != null)
		{
			mSFX.Stop();
			mSFX = null;
		}
		GnomanEmpire.Instance.EntityManager.RemoveFromUpdateList(this);
	}

	public void SetPowered(bool powered)
	{
		if (powered != mPowered)
		{
			MechanismDef mechanismDef = GnomanEmpire.Instance.GameDefs.MechanismDef(mMechanismID);
			if (powered)
			{
				base.System.PowerChanged(mechanismDef.Power);
			}
			else
			{
				base.System.PowerChanged(0f - mechanismDef.Power);
			}
		}
		mPowered = powered;
	}

	public override float Power()
	{
		if (!mPowered)
		{
			return 0f;
		}
		MechanismDef mechanismDef = GnomanEmpire.Instance.GameDefs.MechanismDef(mMechanismID);
		return mechanismDef.Power;
	}
}
