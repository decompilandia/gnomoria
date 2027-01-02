using System.Collections.Generic;
using System.IO;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class Trap : Mechanism
{
	private bool mTriggered;

	public bool Triggered => mTriggered;

	public Trap(Vector3 position, string mechanismID, List<Item> components)
		: base(position, mechanismID, components)
	{
		mTriggered = false;
		mAnimation.Stop();
	}

	public Trap(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
		mTriggered = reader.ReadBoolean();
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mTriggered);
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
		if (mAnimation != null)
		{
			GnomanEmpire.Instance.EntityManager.AddToUpdateList(this);
			mAnimation.Stop();
			if (mTriggered)
			{
				mAnimation.LastFrame();
			}
		}
	}

	public override int TypeID()
	{
		return 10;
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
		SpriteDesc[] array = mConstructionDef.SpriteIDs;
		if (mAnimation != null)
		{
			array = mAnimation.TileDescs();
		}
		SpriteDesc[] array2 = array;
		foreach (SpriteDesc spriteDesc in array2)
		{
			entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.SpriteID), pos, (spriteDesc.MaterialIndex == 0) ? color : color2);
		}
	}

	public override void ShowDetailsUI()
	{
#if ANDROID
		if (Game.GUI.Mobile.MobileUI.Instance?.OpenObjectDetail(this) == true) return;
#endif
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new ViewTrapUI(GnomanEmpire.Instance.GuiManager.Manager, this));
	}

	public virtual void Trigger(Character character)
	{
		if (!mTriggered)
		{
			AIDirector aIDirector = GnomanEmpire.Instance.World.AIDirector;
			if (character.ShouldTriggerTrap(this))
			{
				GnomanEmpire.Instance.AudioManager.FireSFXEvent3D("BLADE_TRAP_TRIGGER", character.Position);
				mAnimation.PlayOnce();
				mTriggered = true;
				character.TrapHitCharacter(this);
				GnomanEmpire.Instance.Fortress.JobBoard.AddJob(new ResetTrapJob(Position, new TrapJobData(this)));
			}
		}
	}

	public virtual void Reset()
	{
		mTriggered = false;
		mAnimation.Restart();
	}

	public virtual float AttackSpeed()
	{
		TrapDef trapDef = GnomanEmpire.Instance.GameDefs.TrapDefFromMechanismID(base.MechanismID);
		return base.Quality switch
		{
			ItemQuality.Poor => trapDef.AttackSpeed * 0.9f, 
			ItemQuality.Average => trapDef.AttackSpeed, 
			ItemQuality.Fine => trapDef.AttackSpeed * 1.2f, 
			ItemQuality.Superior => trapDef.AttackSpeed * 1.5f, 
			ItemQuality.Masterful => trapDef.AttackSpeed * 2f, 
			ItemQuality.Legendary => trapDef.AttackSpeed * 3f, 
			_ => trapDef.AttackSpeed, 
		};
	}

	public virtual float AttackSkill()
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		MaterialProperty materialProperty = gameDefs.MaterialDef(base.MaterialID);
		TrapDef trapDef = gameDefs.TrapDefFromMechanismID(base.MechanismID);
		float num = materialProperty.Strength * trapDef.WeaponDef.VelocityModifier;
		return base.Quality switch
		{
			ItemQuality.Poor => 10f * num, 
			ItemQuality.Average => 20f * num, 
			ItemQuality.Fine => 23f * num, 
			ItemQuality.Superior => 25f * num, 
			ItemQuality.Masterful => 28f * num, 
			ItemQuality.Legendary => 35f * num, 
			_ => 1f, 
		};
	}
}
