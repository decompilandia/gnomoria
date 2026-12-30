using System;
using System.Collections.Generic;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class WildFaction : Faction
{
	public WildFaction(FactionDef factionDef, string name = null)
		: base(factionDef, name)
	{
		mReadyToSpawn = true;
		mNextSpawnTime = 600f * GnomanEmpire.Instance.RandomInRange(4f, 8f);
		if (GnomanEmpire.Instance.Region.Day > 8)
		{
			mNextSpawnTime = 600f * GnomanEmpire.Instance.RandomInRange(0.5f, 1.5f);
		}
	}

	public WildFaction(BinaryReader reader, AIDirector aiDirector)
		: base(reader, aiDirector)
	{
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
	}

	public override void Update(float dt)
	{
		mNextSpawnTime -= dt;
		if (GnomanEmpire.Instance.World.GameMode == GameMode.Peaceful || !mReadyToSpawn || !(mNextSpawnTime < 0f) || !((float)base.Members.Count < SpawnStrength()))
		{
			return;
		}
		Vector3 vector = FindRegionEntryPosition();
		if (vector == -Vector3.One)
		{
			return;
		}
		mNextSpawnTime = 600f * GnomanEmpire.Instance.RandomInRange(0.5f, 1.5f) / GnomanEmpire.Instance.World.DifficultySettings.AttackRate;
		Random rand = GnomanEmpire.Instance.Rand;
		DifficultySetting difficultySettings = GnomanEmpire.Instance.World.DifficultySettings;
		List<RaceClassDef> list = new List<RaceClassDef>();
		foreach (SquadDef squad in base.FactionDef.Squads)
		{
			foreach (RaceClassDef @class in squad.Classes)
			{
				if (difficultySettings.IsRaceAllowed(@class.RaceID))
				{
					list.Add(@class);
				}
			}
		}
		if (list.Count != 0)
		{
			SpawnWildAnimal(vector, list[rand.Next(list.Count)]);
		}
	}

	public Character SpawnWildAnimal(Vector3 pos, RaceClassDef raceClassDef)
	{
		Random rand = GnomanEmpire.Instance.Rand;
		Character character = new Character(pos, raceClassDef, base.ID);
		character.SetBehavior(BehaviorType.WildAnimal);
		Profession profession = new Profession(raceClassDef.Name);
		foreach (StartingSkillDef skill in raceClassDef.Skills)
		{
			profession.AllowedSkills.AddSkill(skill.Skill);
		}
		character.Mind.Profession = profession;
		GnomanEmpire.Instance.EntityManager.SpawnEntityImmediate(character);
		return character;
	}

	public override void MemberDied(Character character)
	{
		base.MemberDied(character);
		if (base.Members.Count == 0)
		{
			mNextSpawnTime = 600f * GnomanEmpire.Instance.RandomInRange(1f, 2f);
		}
	}

	protected override float SpawnStrength()
	{
		Fortress fortress = GnomanEmpire.Instance.Fortress;
		float num = 36f;
		float num2 = 9E-05f * (float)fortress.TotalWealth;
		float num3 = 9f;
		float num4 = num * num2 / (1f + num2) + num3;
		num4 = GnomanEmpire.Instance.RandomInRange(num4 * 0.75f, num4 * 1.25f);
		return num4 * 0.1f;
	}

	protected override void OnDayChanged()
	{
	}

	protected override void OnSeasonChanged()
	{
	}

	protected override void OnDayStart()
	{
	}

	protected override void OnNightStart()
	{
	}
}
