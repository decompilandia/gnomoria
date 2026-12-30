using System.Collections.Generic;
using System.IO;
using System.Linq;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class TrainingStation : MilitaryStation
{
	private TrainingGrounds mTrainingGrounds;

	private List<TrainOrder> mTrainingSpots;

	private Character[] mContestants;

	private bool mLogCombat;

	public bool LogCombat
	{
		get
		{
			return mLogCombat;
		}
		set
		{
			mLogCombat = value;
		}
	}

	public TrainingStation(int level, TrainingGrounds trainingGrounds)
		: base(level)
	{
		mType = MilitaryStationType.TrainingStation;
		mTrainingGrounds = trainingGrounds;
		mColor = new Color(0.75f, 0f, 0f, 0.25f);
		Character[] array = new Character[2];
		mContestants = array;
		mLogCombat = false;
	}

	public TrainingStation(BinaryReader reader)
		: base(reader)
	{
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		uint id = reader.ReadUInt32();
		mTrainingGrounds = entityManager.Entity(id) as TrainingGrounds;
		mTrainingGrounds.Station = this;
		Map map = GnomanEmpire.Instance.Map;
		foreach (Rectangle mArea in mAreas)
		{
			for (int i = mArea.Top; i <= mArea.Bottom; i++)
			{
				for (int j = mArea.Left; j <= mArea.Right; j++)
				{
					MapCell cell = map.GetCell(mLevel, i, j);
					cell.Designation = null;
				}
			}
		}
		mContestants = new Character[2]
		{
			entityManager.Entity(reader.ReadUInt32()) as Character,
			entityManager.Entity(reader.ReadUInt32()) as Character
		};
		if (mContestants[0] != null && mContestants[1] != null)
		{
			mContestants[0].EnterCombat(mContestants[1]);
			mContestants[1].EnterCombat(mContestants[0]);
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 8)
		{
			mLogCombat = reader.ReadBoolean();
		}
		else
		{
			mLogCombat = false;
		}
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mTrainingGrounds.ID);
		if (mContestants[0] != null)
		{
			writer.Write(mContestants[0].ID);
		}
		else
		{
			writer.Write(-1);
		}
		if (mContestants[1] != null)
		{
			writer.Write(mContestants[1].ID);
		}
		else
		{
			writer.Write(-1);
		}
		writer.Write(mLogCombat);
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
		mTrainingSpots = new List<TrainOrder>();
		if (base.AssignedSquad != null)
		{
			if (GnomanEmpire.Instance.LoadingSaveVersion < 8)
			{
				Character[] members = base.AssignedSquad.Members;
				foreach (Character character in members)
				{
					if (character != null && character.Job is TrainOrder)
					{
						TrainOrder trainOrder = character.Job as TrainOrder;
						trainOrder.Cancel();
					}
				}
			}
			Vector3 vector = CenterPosition();
			Vector2[] array = new Vector2[5]
			{
				new Vector2(-1f, 0f),
				new Vector2(1f, 0f),
				new Vector2(-2f, 0f),
				new Vector2(2f, 0f),
				new Vector2(0f, 2f)
			};
			Camera camera = GnomanEmpire.Instance.Camera;
			CameraOrientation orientation = (CameraOrientation)((int)(4 - mTrainingGrounds.Orientation) % 4);
			Vector2[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				Vector2 vector2 = array2[i];
				Vector2 value = camera.RotateMapVector(new Vector2(vector2.X, vector2.Y), orientation);
				Vector3 vector3 = new Vector3(value, 0f) + vector;
				bool flag = true;
				Character[] members = base.AssignedSquad.Members;
				foreach (Character character in members)
				{
					if (character == null || !(character.Job is TrainOrder))
					{
						continue;
					}
					TrainOrder trainOrder = character.Job as TrainOrder;
					if (!(trainOrder.Position != vector3))
					{
						TrainJobData trainJobData = trainOrder.Data as TrainJobData;
						if (trainJobData.TrainingGrounds == mTrainingGrounds)
						{
							mTrainingSpots.Add(trainOrder);
							flag = false;
							break;
						}
					}
				}
				if (flag)
				{
					mTrainingSpots.Add(new TrainOrder(vector3, mTrainingGrounds));
				}
			}
		}
		else
		{
			CreateJobs();
		}
	}

	protected override bool CanDesignateCell(MapCell cell, Vector3 pos)
	{
		return true;
	}

	protected override void FinishedDividingAreas()
	{
		CreateJobs();
	}

	protected override void AddingCell(MapCell cell)
	{
		cell.Designation = null;
	}

	public override void RemoveFromManager()
	{
	}

	protected override void RemovingCell(MapCell cell)
	{
	}

	public override void Remove()
	{
		base.Remove();
		mTrainingGrounds = null;
		GnomanEmpire.Instance.Region.Fortress.Military.TrainingStations.Remove(this);
	}

	public override void UnassignSquad(int shift)
	{
		ClearJobs();
		base.UnassignSquad(shift);
	}

	public override void RemoveSquad(int shift)
	{
		ClearJobs();
		base.RemoveSquad(shift);
	}

	public void ClearJobs()
	{
		if (mTrainingSpots == null)
		{
			return;
		}
		if (base.AssignedSquad != null)
		{
			Character[] members = base.AssignedSquad.Members;
			foreach (Character character in members)
			{
				if (character != null && base.AssignedSquad.Members.Contains(character.CurrentTarget))
				{
					character.LeaveCombat();
				}
			}
		}
		mContestants[0] = null;
		mContestants[1] = null;
		foreach (TrainOrder mTrainingSpot in mTrainingSpots)
		{
			if (mTrainingSpot.ClaimedBy != null)
			{
				mTrainingSpot.ClaimedBy.CancelJob();
			}
		}
	}

	private void CreateJobs()
	{
		Vector3 vector = CenterPosition();
		Vector2[] array = new Vector2[5]
		{
			new Vector2(-1f, 0f),
			new Vector2(1f, 0f),
			new Vector2(-2f, 0f),
			new Vector2(2f, 0f),
			new Vector2(0f, 2f)
		};
		Camera camera = GnomanEmpire.Instance.Camera;
		mTrainingSpots = new List<TrainOrder>();
		CameraOrientation orientation = (CameraOrientation)((int)(4 - mTrainingGrounds.Orientation) % 4);
		Vector2[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			Vector2 vector2 = array2[i];
			Vector2 value = camera.RotateMapVector(new Vector2(vector2.X, vector2.Y), orientation);
			Vector3 pos = new Vector3(value, 0f) + vector;
			mTrainingSpots.Add(new TrainOrder(pos, mTrainingGrounds));
		}
	}

	protected override bool ShouldDraw()
	{
		return false;
	}

	protected override string GenerateName()
	{
		return "Training Grounds";
	}

	public TrainOrder FindTrainingPost()
	{
		int num = ((!IsSparringOver()) ? 2 : 0);
		for (int i = num; i < mTrainingSpots.Count; i++)
		{
			if (!mTrainingSpots[i].Claimed)
			{
				return mTrainingSpots[i];
			}
		}
		return null;
	}

	public void UpdateSpots()
	{
		for (int i = 0; i < mTrainingSpots.Count; i++)
		{
			if (mTrainingSpots[i].Claimed)
			{
				continue;
			}
			for (int j = i + 1; j < mTrainingSpots.Count; j++)
			{
				if (mTrainingSpots[j].Claimed)
				{
					Character claimedBy = mTrainingSpots[j].ClaimedBy;
					claimedBy.CancelJob();
					claimedBy.FindTrainingPost();
					break;
				}
			}
		}
	}

	public bool StartSparring()
	{
		List<Character> list = new List<Character>();
		for (int i = 0; i <= 1; i++)
		{
			if (mTrainingSpots[i].Claimed && mTrainingSpots[i].ClaimedBy.Position == mTrainingSpots[i].Position)
			{
				list.Add(mTrainingSpots[i].ClaimedBy);
			}
		}
		if (list.Count > 1 && list[0].CurrentTarget == null && list[1].CurrentTarget == null)
		{
			mContestants[0] = list[0];
			mContestants[1] = list[1];
			mContestants[0].CancelJob();
			mContestants[1].CancelJob();
			mContestants[0].EnterCombat(mContestants[1]);
			mContestants[1].EnterCombat(mContestants[0]);
			return true;
		}
		return false;
	}

	public bool IsSparringOver()
	{
		if (mContestants[0] == null || mContestants[1] == null)
		{
			return true;
		}
		if (mContestants[0].CurrentTarget == null || mContestants[1].CurrentTarget == null)
		{
			return true;
		}
		return false;
	}

	public bool HasRealAttackTargets()
	{
		bool result = false;
		if (mContestants[0] != null && mContestants[0].FindAttackTarget())
		{
			result = true;
		}
		if (mContestants[1] != null && mContestants[1].FindAttackTarget())
		{
			result = true;
		}
		return result;
	}

	public void StopSparring()
	{
		if (base.AssignedSquad == null)
		{
			return;
		}
		mContestants[0] = null;
		mContestants[1] = null;
		for (int i = 2; i < mTrainingSpots.Count; i++)
		{
			if (mTrainingSpots[i].Claimed)
			{
				Character claimedBy = mTrainingSpots[i].ClaimedBy;
				claimedBy.CancelJob();
				claimedBy.FindTrainingPost();
			}
		}
		Character[] members = base.AssignedSquad.Members;
		foreach (Character claimedBy in members)
		{
			if (claimedBy != null && base.AssignedSquad.Members.Contains(claimedBy.CurrentTarget))
			{
				claimedBy.LeaveCombat();
			}
		}
	}

	public override void ShowUI()
	{
	}
}
