using System.Collections.Generic;
using System.IO;
using Game.Common;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class Military
{
	private List<Uniform> mUniforms;

	private List<SquadPosition> mPositions;

	private List<Formation> mFormations;

	private List<Squad> mSquads;

	private List<GuardStation> mGuardStations;

	private List<PatrolRoute> mPatrolRoutes;

	private List<TrainingStation> mTrainingStations;

	private Uniform mDefaultUniform;

	public List<Uniform> Uniforms => mUniforms;

	public List<SquadPosition> Positions => mPositions;

	public List<Formation> Formations => mFormations;

	public List<Squad> Squads => mSquads;

	public List<GuardStation> GuardStations => mGuardStations;

	public List<PatrolRoute> PatrolRoutes => mPatrolRoutes;

	public List<TrainingStation> TrainingStations => mTrainingStations;

	public Uniform DefaultUniform
	{
		get
		{
			return mDefaultUniform;
		}
		set
		{
			mDefaultUniform = value;
		}
	}

	public Military()
	{
		mUniforms = new List<Uniform>();
		mPositions = new List<SquadPosition>();
		mFormations = new List<Formation>();
		mSquads = new List<Squad>();
		mGuardStations = new List<GuardStation>();
		mPatrolRoutes = new List<PatrolRoute>();
		mTrainingStations = new List<TrainingStation>();
		InitializeDefaultUniforms();
		InitializeDefaultPositions();
		InitializeDefaultSquadDefs();
	}

	public Military(BinaryReader reader)
	{
		int num = reader.ReadInt32();
		mUniforms = new List<Uniform>(num);
		for (int i = 0; i < num; i++)
		{
			mUniforms.Add(new Uniform(reader));
		}
		num = reader.ReadInt32();
		mPositions = new List<SquadPosition>(num);
		for (int i = 0; i < num; i++)
		{
			mPositions.Add(new SquadPosition(reader, this));
		}
		num = reader.ReadInt32();
		mFormations = new List<Formation>(num);
		for (int i = 0; i < num; i++)
		{
			mFormations.Add(new Formation(reader, this));
		}
		num = reader.ReadInt32();
		mGuardStations = new List<GuardStation>(num);
		for (int i = 0; i < num; i++)
		{
			mGuardStations.Add(new GuardStation(reader));
		}
		num = reader.ReadInt32();
		mPatrolRoutes = new List<PatrolRoute>(num);
		for (int i = 0; i < num; i++)
		{
			mPatrolRoutes.Add(new PatrolRoute(reader));
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 4)
		{
			num = reader.ReadInt32();
			mTrainingStations = new List<TrainingStation>(num);
			for (int i = 0; i < num; i++)
			{
				mTrainingStations.Add(new TrainingStation(reader));
			}
		}
		else
		{
			mTrainingStations = new List<TrainingStation>();
		}
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		List<Character> list = null;
		if (GnomanEmpire.Instance.LoadingSaveVersion < 37)
		{
			num = reader.ReadInt32();
			list = new List<Character>(num);
			for (int i = 0; i < num; i++)
			{
				if (entityManager.Entity(reader.ReadUInt32()) is Character item)
				{
					list.Add(item);
				}
			}
		}
		List<Character> list2 = null;
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 11 && GnomanEmpire.Instance.LoadingSaveVersion < 37)
		{
			num = reader.ReadInt32();
			list2 = new List<Character>(num);
			for (int i = 0; i < num; i++)
			{
				if (entityManager.Entity(reader.ReadUInt32()) is Character item2)
				{
					list2.Add(item2);
				}
			}
		}
		num = reader.ReadInt32();
		mSquads = new List<Squad>(num);
		for (int i = 0; i < num; i++)
		{
			Squad squad = new Squad(reader, this);
			mSquads.Add(squad);
			if (list != null && squad.Formation != null && squad.Formation.CarryOutAttackOrders)
			{
				foreach (Character item3 in list)
				{
					squad.AddAttackTarget(item3);
				}
			}
			if (list2 == null || squad.Formation == null || !squad.Formation.DefendGnomes)
			{
				continue;
			}
			foreach (Character item4 in list2)
			{
				squad.AddAttackTarget(item4);
			}
		}
		mDefaultUniform = null;
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 31)
		{
			int num2 = reader.ReadInt32();
			if (num2 >= 0 && num2 < mUniforms.Count)
			{
				mDefaultUniform = mUniforms[num2];
			}
		}
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(mUniforms.Count);
		foreach (Uniform mUniform in mUniforms)
		{
			mUniform.Serialize(writer);
		}
		writer.Write(mPositions.Count);
		foreach (SquadPosition mPosition in mPositions)
		{
			mPosition.Serialize(writer);
		}
		writer.Write(mFormations.Count);
		foreach (Formation mFormation in mFormations)
		{
			mFormation.Serialize(writer);
		}
		writer.Write(mGuardStations.Count);
		foreach (GuardStation mGuardStation in mGuardStations)
		{
			mGuardStation.Serialize(writer);
		}
		writer.Write(mPatrolRoutes.Count);
		foreach (PatrolRoute mPatrolRoute in mPatrolRoutes)
		{
			mPatrolRoute.Serialize(writer);
		}
		writer.Write(mTrainingStations.Count);
		foreach (TrainingStation mTrainingStation in mTrainingStations)
		{
			mTrainingStation.Serialize(writer);
		}
		writer.Write(mSquads.Count);
		foreach (Squad mSquad in mSquads)
		{
			mSquad.Serialize(writer);
		}
		writer.Write(mUniforms.IndexOf(mDefaultUniform));
	}

	public void OnSerializationComplete()
	{
		foreach (GuardStation mGuardStation in mGuardStations)
		{
			mGuardStation.OnSerializationComplete();
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 4)
		{
			int guard = 0;
			while (mPatrolRoutes.Count > 0)
			{
				if (++guard > 4096)
				{
					FreezeWatchdog.BoundHit("Military.OnSerializationComplete.patrolRoutes", guard, "remaining=" + mPatrolRoutes.Count);
					mPatrolRoutes.Clear();
					break;
				}
				PatrolRoute route = mPatrolRoutes[0];
				RemovePatrolRoute(route);
				if (mPatrolRoutes.Count > 0 && mPatrolRoutes[0] == route)
				{
					mPatrolRoutes.RemoveAt(0);
				}
			}
		}
		else
		{
			foreach (PatrolRoute mPatrolRoute in mPatrolRoutes)
			{
				mPatrolRoute.OnSerializationComplete();
			}
		}
		foreach (TrainingStation mTrainingStation in mTrainingStations)
		{
			mTrainingStation.OnSerializationComplete();
		}
	}

	private void InitializeDefaultUniforms()
	{
		List<GameLibrary.UniformSettings.Uniform> defaultUniforms = GnomanEmpire.Instance.GameDefs.UniformSettings.DefaultUniforms;
		foreach (GameLibrary.UniformSettings.Uniform item in defaultUniforms)
		{
			Uniform uniform = new Uniform(item.Name);
			uniform.AddEquipmentSlot(EquipmentType.Head, item.HeadItemID, "MATERIALID_NONE");
			uniform.AddEquipmentSlot(EquipmentType.Body, item.BodyItemID, "MATERIALID_NONE");
			uniform.AddEquipmentSlot(EquipmentType.Arm, item.ArmItemID, "MATERIALID_NONE");
			uniform.AddEquipmentSlot(EquipmentType.Leg, item.LegItemID, "MATERIALID_NONE");
			uniform.AddEquipmentSlot(EquipmentType.Glove, item.GloveItemID, "MATERIALID_NONE");
			uniform.AddEquipmentSlot(EquipmentType.Foot, item.FootItemID, "MATERIALID_NONE");
			uniform.AddEquipmentSlot(EquipmentType.LeftHand, item.LeftHandItemID, "MATERIALID_NONE");
			uniform.AddEquipmentSlot(EquipmentType.RightHand, item.RightHandItemID, "MATERIALID_NONE");
			AddUniform(uniform);
		}
		mDefaultUniform = null;
	}

	private void InitializeDefaultPositions()
	{
		SquadPosition squadPosition = new SquadPosition("Basic Soldier");
		squadPosition.SetUniform(mUniforms[0]);
		AddPosition(squadPosition);
	}

	private void InitializeDefaultSquadDefs()
	{
		Formation formation = new Formation("Basic Formation");
		for (uint num = 0u; num < 5; num++)
		{
			formation.SetPosition(num, mPositions[0]);
		}
		AddFormation(formation);
	}

	public void Export(string fileName)
	{
		using FileStream output = new FileStream(GnomanEmpire.SaveFolderPath("Military\\") + fileName.Trim() + ".dat", FileMode.Create, FileAccess.Write);
		BinaryWriter binaryWriter = new BinaryWriter(output);
		binaryWriter.Write(GameSaveHeader.CurrentVersion);
		binaryWriter.Write(mUniforms.Count);
		foreach (Uniform mUniform in mUniforms)
		{
			mUniform.Serialize(binaryWriter);
		}
		binaryWriter.Write(mPositions.Count);
		foreach (SquadPosition mPosition in mPositions)
		{
			mPosition.Serialize(binaryWriter);
		}
		binaryWriter.Write(mFormations.Count);
		foreach (Formation mFormation in mFormations)
		{
			mFormation.Serialize(binaryWriter);
		}
	}

	public void Import(string fileName)
	{
		using FileStream input = new FileStream(GnomanEmpire.SaveFolderPath("Military\\") + fileName.Trim() + ".dat", FileMode.Open, FileAccess.Read);
		List<string> list = new List<string>();
		foreach (Squad mSquad in mSquads)
		{
			if (mSquad.Formation != null)
			{
				list.Add(mSquad.Formation.Name);
			}
			else
			{
				list.Add("");
			}
			mSquad.RemoveFormation();
		}
		mUniforms.Clear();
		mPositions.Clear();
		mFormations.Clear();
		BinaryReader binaryReader = new BinaryReader(input);
		GnomanEmpire.Instance.LoadingSaveVersion = binaryReader.ReadUInt32();
		int num = binaryReader.ReadInt32();
		mUniforms = new List<Uniform>(num);
		for (int i = 0; i < num; i++)
		{
			mUniforms.Add(new Uniform(binaryReader));
		}
		num = binaryReader.ReadInt32();
		mPositions = new List<SquadPosition>(num);
		for (int i = 0; i < num; i++)
		{
			mPositions.Add(new SquadPosition(binaryReader, this));
		}
		num = binaryReader.ReadInt32();
		mFormations = new List<Formation>(num);
		for (int i = 0; i < num; i++)
		{
			mFormations.Add(new Formation(binaryReader, this));
		}
		for (int i = 0; i < mSquads.Count && i < list.Count; i++)
		{
			string text = list[i];
			if (text == "")
			{
				continue;
			}
			foreach (Formation mFormation in mFormations)
			{
				if (mFormation.Name == text)
				{
					mSquads[i].SetFormation(mFormation);
					break;
				}
			}
		}
	}

	public void AddUniform(Uniform uniform)
	{
		mUniforms.Add(uniform);
	}

	public void RemoveUniform(Uniform uniform)
	{
		mUniforms.Remove(uniform);
		RemoveUniformFromPosition(uniform);
	}

	public void RemoveUniform(int index)
	{
		if (index >= 0 && index < mUniforms.Count)
		{
			Uniform uniform = mUniforms[index];
			mUniforms.RemoveAt(index);
			RemoveUniformFromPosition(uniform);
		}
	}

	private void RemoveUniformFromPosition(Uniform uniform)
	{
		foreach (SquadPosition mPosition in mPositions)
		{
			if (mPosition.Uniform == uniform)
			{
				mPosition.RemoveUniform();
			}
		}
	}

	public void AddPosition(SquadPosition position)
	{
		mPositions.Add(position);
	}

	public void RemovePosition(SquadPosition position)
	{
		mPositions.Remove(position);
		RemovePositionFromFormation(position);
	}

	public void RemovePosition(int index)
	{
		if (index >= 0 && index < mPositions.Count)
		{
			SquadPosition position = mPositions[index];
			mPositions.RemoveAt(index);
			RemovePositionFromFormation(position);
		}
	}

	private void RemovePositionFromFormation(SquadPosition position)
	{
		foreach (Formation mFormation in mFormations)
		{
			for (uint num = 0u; num < 5; num++)
			{
				if (mFormation.Positions[num] == position)
				{
					mFormation.RemovePosition(num);
				}
			}
		}
	}

	public void AddFormation(Formation formation)
	{
		mFormations.Add(formation);
	}

	public void RemoveFormation(Formation formation)
	{
		mFormations.Remove(formation);
		RemoveFormationFromSquad(formation);
	}

	public void RemoveFormation(int index)
	{
		if (index >= 0 && index < mFormations.Count)
		{
			Formation formation = mFormations[index];
			mFormations.RemoveAt(index);
			RemoveFormationFromSquad(formation);
		}
	}

	private void RemoveFormationFromSquad(Formation formation)
	{
		foreach (Squad mSquad in mSquads)
		{
			if (mSquad.Formation == formation)
			{
				mSquad.RemoveFormation();
			}
		}
	}

	public void AddSquad(Squad squad)
	{
		mSquads.Add(squad);
	}

	public void RemoveSquad(Squad squad)
	{
		if (mSquads.Remove(squad))
		{
			squad.Disband();
		}
	}

	public void RemoveSquad(int index)
	{
		if (index >= 0 && index < mSquads.Count)
		{
			mSquads[index]?.Disband();
			mSquads.RemoveAt(index);
		}
	}

	public void CreateGuardStation(Rectangle area, int level)
	{
		if (!TryToMerge(area, level))
		{
			GuardStation guardStation = new GuardStation(level);
			guardStation.DivideIntoAllowedAreas(area);
			if (guardStation.Areas.Count > 0)
			{
				mGuardStations.Add(guardStation);
				guardStation.ShowUI();
			}
		}
	}

	public List<GuardStation> ConnectedGuardStations(Rectangle area, int level)
	{
		List<GuardStation> list = new List<GuardStation>();
		Map map = GnomanEmpire.Instance.Map;
		for (int i = area.Top; i <= area.Bottom; i++)
		{
			for (int j = area.Left; j <= area.Right; j++)
			{
				Vector3 pos = new Vector3(j, i, level);
				MapCell cell = map.GetCell(pos);
				if (cell != null && cell.Designation is GuardStation)
				{
					GuardStation item = cell.Designation as GuardStation;
					if (!list.Contains(item))
					{
						list.Add(item);
					}
				}
			}
		}
		return list;
	}

	private bool TryToMerge(Rectangle area, int level)
	{
		List<GuardStation> list = ConnectedGuardStations(area, level);
		if (list.Count == 1)
		{
			list[0].DivideIntoAllowedAreas(area);
			return true;
		}
		return false;
	}

	public void RemoveGuardStation(GuardStation station)
	{
		if (mGuardStations.Remove(station))
		{
			station.Remove();
		}
	}

	public void CreatePatrolRoute(List<Vector3> waypoints)
	{
		if (waypoints.Count > 1)
		{
			PatrolRoute patrolRoute = new PatrolRoute(waypoints);
			mPatrolRoutes.Add(patrolRoute);
			patrolRoute.ShowUI();
		}
	}

	public void RemovePatrolRoute(PatrolRoute route)
	{
		if (mPatrolRoutes.Remove(route))
		{
			route.Remove();
		}
	}

	public void RemoveAttackTarget(Character enemy)
	{
		foreach (Squad mSquad in mSquads)
		{
			mSquad.RemoveAttackTarget(enemy);
		}
		foreach (Squad mSquad2 in mSquads)
		{
			mSquad2.RemoveDefendTarget(enemy);
		}
	}

	public void AddDefendTarget(Character enemy)
	{
		foreach (Squad mSquad in mSquads)
		{
			if (mSquad.Formation != null && mSquad.Formation.DefendGnomes && !mSquad.DontDefendTarget(enemy))
			{
				mSquad.AddAttackTarget(enemy);
			}
		}
	}
}
