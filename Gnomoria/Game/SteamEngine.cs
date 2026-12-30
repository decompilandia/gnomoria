using System.Collections.Generic;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class SteamEngine : Powersource
{
	private RefuelJob mRefuelJob;

	private int mRefuelJobIndex;

	private bool mRefuelJobIsOpen;

	private int mFuel;

	private float mBurnTimer;

	public int Fuel => mFuel;

	public SteamEngine(Vector3 position, string mechanismID, List<Item> components)
		: base(position, mechanismID, components)
	{
		mRefuelJob = null;
		mFuel = 0;
		mBurnTimer = 0f;
		mSFX = new SFXEvent("STEAM_ENGINE_RUNNING", Position);
	}

	public SteamEngine(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
		mRefuelJob = null;
		mRefuelJobIsOpen = reader.ReadBoolean();
		mRefuelJobIndex = reader.ReadInt32();
		mFuel = reader.ReadInt32();
		mBurnTimer = reader.ReadSingle();
		if (mBurnTimer > 60f)
		{
			mBurnTimer = 60f;
		}
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		if (mRefuelJob != null)
		{
			int num = GnomanEmpire.Instance.Fortress.JobBoard.OpenIndex(mRefuelJob);
			if (num == -1)
			{
				writer.Write(value: false);
				num = GnomanEmpire.Instance.Fortress.JobBoard.InProgressIndex(mRefuelJob);
			}
			else
			{
				writer.Write(value: true);
			}
			writer.Write(num);
		}
		else
		{
			writer.Write(value: false);
			writer.Write(-1);
		}
		writer.Write(mFuel);
		writer.Write(mBurnTimer);
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
		if (mRefuelJobIsOpen)
		{
			mRefuelJob = GnomanEmpire.Instance.Fortress.JobBoard.Jobs[mRefuelJobIndex] as RefuelJob;
		}
		else if (mRefuelJobIndex > -1)
		{
			mRefuelJob = GnomanEmpire.Instance.Fortress.JobBoard.InProgressJobs[mRefuelJobIndex] as RefuelJob;
		}
		mSFX = new SFXEvent("STEAM_ENGINE_RUNNING", Position);
	}

	public override int TypeID()
	{
		return 16;
	}

	public override void OnDelete()
	{
		base.OnDelete();
		mSFX.Stop();
		if (mRefuelJob != null)
		{
			mRefuelJob.RemoveJob();
		}
	}

	public override void Update(float dt)
	{
		if (!mPowered)
		{
			mSFX.Paused = true;
			GnomanEmpire.Instance.EntityManager.RemoveFromUpdateList(this);
			return;
		}
		if (mAnimation != null)
		{
			mAnimation.Update(dt);
		}
		mBurnTimer -= dt;
		mSFX.Update();
		if (GnomanEmpire.Instance.World.Paused.Value)
		{
			mSFX.Paused = true;
		}
		else if (mSFX.Paused)
		{
			mSFX.Paused = false;
		}
		if (mBurnTimer < 0f)
		{
			if (mFuel > 0)
			{
				ConsumeFuel();
				return;
			}
			mBurnTimer = 0f;
			ToggleEngine();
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

	public void CreateToggleEngineJob()
	{
		if (mMechanismJob == null)
		{
			mMechanismJob = new ToggleEngineJob(Position, new PowersourceJobData(this));
			GnomanEmpire.Instance.Fortress.JobBoard.AddJob(mMechanismJob);
		}
		else
		{
			mMechanismJob.RemoveJob();
			mMechanismJob = null;
		}
	}

	public void ToggleEngine()
	{
		mMechanismJob = null;
		if (!mPowered)
		{
			if (mFuel > 0 || mBurnTimer > 0f)
			{
				SetPowered(powered: true);
				GnomanEmpire.Instance.EntityManager.AddToUpdateList(this);
			}
			if (mFuel < 15)
			{
				CreateRefuelJob();
			}
		}
		else
		{
			SetPowered(powered: false);
			GnomanEmpire.Instance.EntityManager.RemoveFromUpdateList(this);
		}
	}

	public bool IsOn()
	{
		return mPowered;
	}

	public void AddFuel(Item fuel)
	{
		if (fuel == null)
		{
			return;
		}
		MechanismDef mechanismDef = GnomanEmpire.Instance.GameDefs.MechanismDef(mMechanismID);
		if (!(fuel.ItemID != mechanismDef.FuelItemID))
		{
			fuel.Destroy();
			mFuel++;
			if (mFuel == 1 && !mPowered)
			{
				ToggleEngine();
			}
			mRefuelJob = null;
			if (mFuel < 16)
			{
				CreateRefuelJob();
			}
		}
	}

	private void CreateRefuelJob()
	{
		if (mMechanismJob != null)
		{
			return;
		}
		if (mRefuelJob != null)
		{
			if (mRefuelJob.Claimed || GnomanEmpire.Instance.Fortress.JobBoard.Jobs.Contains(mRefuelJob))
			{
				return;
			}
			mRefuelJob.RemoveJob();
			mRefuelJob = null;
		}
		MechanismDef mechanismDef = GnomanEmpire.Instance.GameDefs.MechanismDef(mMechanismID);
		mRefuelJob = new RefuelJob(Position, new PowersourceJobData(this));
		mRefuelJob.RequiredComponents.Add(new JobComponent(mechanismDef.FuelItemID, "MATERIALID_NONE"));
		GnomanEmpire.Instance.Fortress.JobBoard.AddJob(mRefuelJob);
	}

	private void ConsumeFuel()
	{
		if (mFuel > 0)
		{
			mFuel--;
			mBurnTimer += 60f;
			if (mFuel < 15)
			{
				CreateRefuelJob();
			}
		}
	}

	public float FuelAmount()
	{
		return (float)mFuel + mBurnTimer / 60f;
	}
}
