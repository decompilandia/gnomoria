using System.Collections.Generic;
using System.IO;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class TrainingGrounds : Workshop
{
	private TrainingStation mStation;

	private bool mSparring;

	private float mSparTimer;

	public TrainingStation Station
	{
		get
		{
			return mStation;
		}
		set
		{
			mStation = value;
		}
	}

	public TrainingGrounds(Vector3 pos, string workshopID, CameraOrientation orientation, List<Item> components)
		: base(pos, workshopID, components)
	{
		WorkshopDef workshopDef = GnomanEmpire.Instance.GameDefs.WorkshopDef(base.WorkshopID);
		base.Orientation = orientation;
		mStation = new TrainingStation((int)pos.Z, this);
		mStation.DivideIntoAllowedAreas(new Rectangle(workshopDef.Bounds.Left + (int)pos.X, workshopDef.Bounds.Top + (int)pos.Y, workshopDef.Bounds.Width, workshopDef.Bounds.Height));
		GnomanEmpire.Instance.Region.Fortress.Military.TrainingStations.Add(mStation);
		mSparring = false;
		mSparTimer = 0f;
	}

	public TrainingGrounds(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
		mSparring = reader.ReadBoolean();
		mSparTimer = reader.ReadSingle();
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mSparring);
		writer.Write(mSparTimer);
	}

	public override int TypeID()
	{
		return 36;
	}

	public override void OnSpawn()
	{
		base.OnSpawn();
		GnomanEmpire.Instance.EntityManager.AddToUpdateList(this);
	}

	public override void OnDelete()
	{
		base.OnDelete();
		GnomanEmpire.Instance.EntityManager.RemoveFromUpdateList(this);
	}

	public override void Update(float dt)
	{
		base.Update(dt);
		if (mSparTimer > 0f)
		{
			mSparTimer -= dt;
		}
		if (mSparTimer <= 0f)
		{
			if (mSparring)
			{
				mStation.StopSparring();
				mSparring = false;
				mSparTimer = 3f;
			}
			else if (mStation.StartSparring())
			{
				mSparring = true;
				mSparTimer = 60f;
			}
			else
			{
				mStation.UpdateSpots();
			}
		}
		else if (mSparring && (mStation.IsSparringOver() || mStation.HasRealAttackTargets()))
		{
			mStation.StopSparring();
			mSparring = false;
			mSparTimer = 3f;
			mStation.UpdateSpots();
		}
	}

	public override void Deconstruct()
	{
		base.Deconstruct();
		mStation.Remove();
	}

	public override void ShowBuildMenu()
	{
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new TrainingGroundsUI(GnomanEmpire.Instance.GuiManager.Manager, this));
	}

	public void AssignSquad(Squad squad, int shift)
	{
		mStation.AssignSquad(squad, shift);
	}

	public void UnassignSquad(int shift)
	{
		mStation.UnassignSquad(shift);
	}

	public Squad GetAssignedSquad(int shift)
	{
		return mStation.GetAssignedSquad(shift);
	}
}
