using System;
using System.Collections.Generic;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class Ambassador : Character
{
	private Vector3 mExitPoint;

	private bool mLeaving;

	private bool mAreAmbassadorNeedsMet;

	private float mPlayerRelation;

	public bool ReadyToLeave => mLeaving;

	public bool AreRequirementsMet => mAreAmbassadorNeedsMet;

	public Ambassador(Vector3 position, RaceClassDef raceClass, uint factionID)
		: base(position, raceClass, factionID)
	{
		mExitPoint = position;
		mLeaving = false;
		mAreAmbassadorNeedsMet = false;
		mPlayerRelation = 1f;
	}

	public Ambassador(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
		mExitPoint = new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
		mLeaving = reader.ReadBoolean();
		mAreAmbassadorNeedsMet = reader.ReadBoolean();
		mPlayerRelation = reader.ReadSingle();
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mExitPoint.X);
		writer.Write(mExitPoint.Y);
		writer.Write(mExitPoint.Z);
		writer.Write(mLeaving);
		writer.Write(mAreAmbassadorNeedsMet);
		writer.Write(mPlayerRelation);
	}

	public override int TypeID()
	{
		return 47;
	}

	public override void Update(float dt)
	{
		base.Update(dt);
		CheckAmbassadorNeeds();
		if (mAreAmbassadorNeedsMet)
		{
			mPlayerRelation = Math.Min(mPlayerRelation + dt / 1200f, 1f);
			return;
		}
		mPlayerRelation -= dt / 1200f;
		if (mPlayerRelation < 0f)
		{
			mLeaving = true;
		}
	}

	public override void MoveTo(Vector3 position, bool stopPathing = false)
	{
		base.MoveTo(position, stopPathing);
		if (mLeaving && Position == mExitPoint)
		{
			LeftRegion();
		}
	}

	private void CheckAmbassadorNeeds()
	{
		bool flag = AreAmbassadorRequirementsMet();
		if (flag != mAreAmbassadorNeedsMet)
		{
			mAreAmbassadorNeedsMet = flag;
			if (!mAreAmbassadorNeedsMet)
			{
				Faction faction = GnomanEmpire.Instance.World.AIDirector.Faction(base.FactionID);
				GnomanEmpire.Instance.World.NotificationManager.AddNotification($"The ambassador of {faction.Name} has unmet requirements.");
			}
		}
	}

	private bool AreAmbassadorRequirementsMet()
	{
		if (base.Bedrooms.Count == 0)
		{
			return false;
		}
		float num = RequiredRoomWorth();
		foreach (PersonalQuarters bedroom in base.Bedrooms)
		{
			if (!bedroom.HasBed() || !bedroom.HasPrivacy || !((float)bedroom.TotalWorth() > num))
			{
				continue;
			}
			return true;
		}
		return false;
	}

	private float RequiredRoomWorth()
	{
		float num = Faction.PlayerSpawnStrength(modified: false, applyVariance: false);
		if (num < 18f)
		{
			return 450f;
		}
		if (num < 27f)
		{
			return 600f;
		}
		if (num < 36f)
		{
			return 750f;
		}
		return 1000f;
	}

	public string RequiresString()
	{
		if (mAreAmbassadorNeedsMet)
		{
			return "Nothing at this time";
		}
		if (base.Bedrooms.Count == 0)
		{
			return "Personal Quarters";
		}
		float num = RequiredRoomWorth();
		string result = "";
		using (List<PersonalQuarters>.Enumerator enumerator = base.Bedrooms.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				PersonalQuarters current = enumerator.Current;
				if (!current.HasBed())
				{
					return "Bed";
				}
				if (!current.HasPrivacy)
				{
					return "Privacy (walls and door)";
				}
				if ((float)current.TotalWorth() > num)
				{
					return "Nothing at this time";
				}
				return $"Room worth of {num}";
			}
		}
		return result;
	}

	public void Dismiss()
	{
		mLeaving = true;
	}

	public bool IsLeaving()
	{
		if (!mLeaving)
		{
			return false;
		}
		return base.DesiredPosition == mExitPoint;
	}

	public bool PathToExit()
	{
		if (!PathTo(mExitPoint, adjacent: false))
		{
			Vector3 vector = GnomanEmpire.Instance.World.AIDirector.Faction(base.FactionID).FindRegionEntryPosition();
			if (vector != -Vector3.One)
			{
				mExitPoint = vector;
				return PathTo(mExitPoint, adjacent: false);
			}
		}
		return true;
	}
}
