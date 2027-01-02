using System.Collections.Generic;
using System.IO;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class ToggleSwitch : Mechanism
{
	private bool mReversed;

	public bool Reversed => mReversed;

	public ToggleSwitch(Vector3 position, string mechanismID, List<Item> components)
		: base(position, mechanismID, components)
	{
		mReversed = false;
	}

	public ToggleSwitch(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
		mReversed = reader.ReadBoolean();
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mReversed);
	}

	public override int TypeID()
	{
		return 11;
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
		SpriteDesc[] array = mConstructionDef.StateSprites[mEngaged ? "On" : "Off"];
		SpriteDesc[] array2 = array;
		foreach (SpriteDesc spriteDesc in array2)
		{
			string text = MaterialAtIndex(spriteDesc.MaterialIndex);
			string text2 = spriteDesc.GetSpriteID(text);
			if (mConstructionDef.Rotates)
			{
				text2 += camera.RotationSpriteSuffix(base.Orientation);
			}
			entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(text2), pos, (spriteDesc.MaterialIndex == -1) ? color2 : gameDefs.MaterialDef(text).ConvertColor(lightLevel));
		}
	}

	public override void ShowDetailsUI()
	{
#if ANDROID
		if (Game.GUI.Mobile.MobileUI.Instance?.OpenObjectDetail(this) == true) return;
#endif
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new ViewToggleSwitchUI(GnomanEmpire.Instance.GuiManager.Manager, this));
	}

	public void ToggleJob()
	{
		if (mMechanismJob == null)
		{
			mMechanismJob = new FlipLeverJob(Position, new ToggleSwitchJobData(this));
			GnomanEmpire.Instance.Fortress.JobBoard.AddJob(mMechanismJob);
		}
		else
		{
			mMechanismJob.RemoveJob();
			mMechanismJob = null;
		}
	}

	public void ToggleReverseJob()
	{
		if (mMechanismJob == null)
		{
			mMechanismJob = new ReversePressurePlateJob(Position, new ToggleSwitchJobData(this));
			GnomanEmpire.Instance.Fortress.JobBoard.AddJob(mMechanismJob);
		}
		else
		{
			mMechanismJob.RemoveJob();
			mMechanismJob = null;
		}
	}

	public void Toggle()
	{
		mMechanismJob = null;
		if (mEngaged)
		{
			Disengage();
		}
		else
		{
			Engage();
		}
	}

	public void ToggleReversed()
	{
		mMechanismJob = null;
		mReversed = !Reversed;
		if (!mReversed)
		{
			mEngaged = !mEngaged;
		}
		if (mEngaged)
		{
			Engage();
		}
		else
		{
			Disengage();
		}
	}

	public void Disengage()
	{
		if (mReversed)
		{
			SetEngage();
		}
		else
		{
			SetDisengaged();
		}
	}

	public void Engage()
	{
		if (mReversed)
		{
			SetDisengaged();
		}
		else
		{
			SetEngage();
		}
	}

	private void SetEngage()
	{
		mEngaged = true;
		mAcceptingNewConnections = true;
		MakeConnections();
	}

	private void SetDisengaged()
	{
		mEngaged = false;
		mAcceptingNewConnections = false;
		BreakConnections();
	}
}
