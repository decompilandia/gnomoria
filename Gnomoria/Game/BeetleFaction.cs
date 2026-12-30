using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class BeetleFaction : Faction
{
	public BeetleFaction(FactionDef factionDef, string name = null)
		: base(factionDef, name)
	{
		mReadyToSpawn = true;
		mNextSpawnTime = 7200f * GnomanEmpire.Instance.RandomInRange(2f, 2.2f);
		if ((float)GnomanEmpire.Instance.Region.Day > 24f)
		{
			mNextSpawnTime = 600f * GnomanEmpire.Instance.RandomInRange(1f, 6f);
		}
	}

	public BeetleFaction(BinaryReader reader, AIDirector aiDirector)
		: base(reader, aiDirector)
	{
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
		if (GnomanEmpire.Instance.LoadingSaveVersion < 14 && GnomanEmpire.Instance.Region.Day < 24)
		{
			mNextSpawnTime = 600f * (12f * GnomanEmpire.Instance.RandomInRange(2f, 2.2f) - (float)GnomanEmpire.Instance.Region.Day);
		}
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
	}

	public override void Update(float dt)
	{
		if (GnomanEmpire.Instance.World.GameMode == GameMode.Peaceful)
		{
			return;
		}
		mNextSpawnTime -= dt;
		if (base.Members.Count != 0 || !mReadyToSpawn || !(mNextSpawnTime < 0f))
		{
			return;
		}
		DifficultySetting difficultySettings = GnomanEmpire.Instance.World.DifficultySettings;
		float num = SpawnStrength();
		List<SquadDef> list = (from squad in base.FactionDef.Squads
			where squad.Type == SquadType.BeetleCocoon
			orderby squad.BaseCombatValue
			select squad).ToList();
		foreach (SquadDef item in list)
		{
			bool flag = false;
			foreach (RaceClassDef @class in item.Classes)
			{
				if (difficultySettings.IsRaceAllowed(@class.RaceID))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				continue;
			}
			if (num > item.BaseCombatValue)
			{
				TryToSpawnUnderground();
			}
			break;
		}
	}

	private void TryToSpawnUnderground()
	{
		AIDirector aIDirector = GnomanEmpire.Instance.World.AIDirector;
		Random rand = GnomanEmpire.Instance.Rand;
		Dictionary<uint, Character> members = aIDirector.PlayerFaction.Members;
		if (members.Values.Count == 0)
		{
			mReadyToSpawn = false;
			return;
		}
		Character character = members.Values.ToList()[rand.Next(members.Values.Count)];
		Vector3 vector = new Vector3(rand.Next(0, 32), rand.Next(0, 32), rand.Next(-2, 10));
		if (rand.NextDouble() > 0.5)
		{
			vector.X = 0f - vector.X;
		}
		if (rand.NextDouble() > 0.5)
		{
			vector.Y = 0f - vector.Y;
		}
		Map map = GnomanEmpire.Instance.Map;
		Vector3 pos = vector + character.Position;
		MapCell cell = map.GetCell(pos);
		if (cell == null || !aIDirector.CanSpawnUnderground(pos) || pos.Z < 35f || cell.Outside || cell.AreEnemiesVisible() || !map.IsWalkable(pos) || cell.HasEmbeddedFloor() || cell.HasEmbeddedWall())
		{
			mNextSpawnTime = 0.5f;
			return;
		}
		float spawnStrength = SpawnStrength();
		List<RaceClassDef> raceClasses = GetRaceClasses(spawnStrength, SquadType.BeetleCocoon);
		foreach (RaceClassDef item in raceClasses)
		{
			SpawnCocoon(pos, item);
		}
		raceClasses = GetRaceClasses(spawnStrength, SquadType.Attack);
		foreach (RaceClassDef item2 in raceClasses)
		{
			SpawnBeetle(pos, item2);
		}
	}

	private List<RaceClassDef> GetRaceClasses(float spawnStrength, SquadType squadType)
	{
		DifficultySetting difficultySettings = GnomanEmpire.Instance.World.DifficultySettings;
		Random rand = GnomanEmpire.Instance.Rand;
		List<RaceClassDef> list = new List<RaceClassDef>();
		List<SquadDef> list2 = (from squad in base.FactionDef.Squads
			where squad.Type == squadType
			orderby squad.BaseCombatValue descending
			select squad).ToList();
		foreach (SquadDef item in list2)
		{
			if (!(spawnStrength > item.BaseCombatValue) && !(spawnStrength < 0f))
			{
				continue;
			}
			foreach (RaceClassDef @class in item.Classes)
			{
				if (difficultySettings.IsRaceAllowed(@class.RaceID))
				{
					list.Add(@class);
				}
			}
			if (list.Count == 0)
			{
				continue;
			}
			if (!item.AllClasses)
			{
				List<RaceClassDef> list3 = new List<RaceClassDef>();
				list3.Add(list[rand.Next(list.Count)]);
				return list3;
			}
			break;
		}
		return list;
	}

	public override Character SpawnMember(Vector3 pos, RaceClassDef raceClassDef, BehaviorType behaviorType = BehaviorType.GenericCharacter)
	{
		foreach (SquadDef squad in base.FactionDef.Squads)
		{
			foreach (RaceClassDef @class in squad.Classes)
			{
				if (@class == raceClassDef)
				{
					if (squad.Type == SquadType.BeetleCocoon)
					{
						return SpawnCocoon(pos, raceClassDef);
					}
					break;
				}
			}
		}
		return SpawnBeetle(pos, raceClassDef);
	}

	public Beetle SpawnBeetle(Vector3 pos, RaceClassDef raceClassDef)
	{
		Random rand = GnomanEmpire.Instance.Rand;
		Beetle beetle = new Beetle(pos, raceClassDef, base.ID);
		beetle.SetBehavior(BehaviorType.Beetle);
		Profession profession = new Profession(raceClassDef.Name);
		foreach (StartingSkillDef skill in raceClassDef.Skills)
		{
			profession.AllowedSkills.AddSkill(skill.Skill);
		}
		beetle.Mind.Profession = profession;
		GnomanEmpire.Instance.EntityManager.SpawnEntityImmediate(beetle);
		return beetle;
	}

	public Cocoon SpawnCocoon(Vector3 pos, RaceClassDef raceClassDef)
	{
		Random rand = GnomanEmpire.Instance.Rand;
		Cocoon cocoon = new Cocoon(pos, raceClassDef, base.ID);
		if (base.ID == Faction.PlayerFactionID)
		{
			cocoon.SetBehavior(BehaviorType.PlayerCharacter);
		}
		else
		{
			cocoon.SetBehavior(BehaviorType.GenericCharacter);
		}
		Profession profession = new Profession(raceClassDef.Name);
		foreach (StartingSkillDef skill in raceClassDef.Skills)
		{
			profession.AllowedSkills.AddSkill(skill.Skill);
		}
		cocoon.Mind.Profession = profession;
		GnomanEmpire.Instance.EntityManager.SpawnEntityImmediate(cocoon);
		return cocoon;
	}

	public override void MemberDied(Character character)
	{
		base.MemberDied(character);
		if (character is Cocoon)
		{
			base.DeceasedMembers.Remove(character.ID);
		}
		if (base.Members.Count == 0)
		{
			mNextSpawnTime = 600f * GnomanEmpire.Instance.RandomInRange(1f, 6f) / GnomanEmpire.Instance.World.DifficultySettings.AttackRate;
		}
	}

	public void Hatch(Vector3 pos)
	{
		Random rand = GnomanEmpire.Instance.Rand;
		List<RaceClassDef> raceClasses = GetRaceClasses(-1f, SquadType.Attack);
		if (raceClasses.Count > 0)
		{
			SpawnBeetle(pos, raceClasses[rand.Next(raceClasses.Count)]);
		}
	}

	public bool ShouldHatch()
	{
		if (base.Members.Count < NumBeetles())
		{
			return true;
		}
		return false;
	}

	public void AttackIfAtPopulationCap(Character beetle)
	{
		if (base.Members.Count < NumBeetles() || !(beetle is Beetle))
		{
			return;
		}
		Faction playerFaction = GnomanEmpire.Instance.World.AIDirector.PlayerFaction;
		foreach (KeyValuePair<uint, Character> member in playerFaction.Members)
		{
			if (beetle.CanReach(member.Value.Position, adjacent: true) && beetle.PathTo(member.Value.Position, adjacent: true))
			{
				break;
			}
		}
	}

	protected override float SpawnStrength()
	{
		Fortress fortress = GnomanEmpire.Instance.Fortress;
		float num = fortress.TotalWealth;
		float num2 = 49.6032f * num;
		float num3 = 1.3017E-05f * num;
		float num4 = 8.6662f;
		float num5 = num2 / (116788.27f + num) + num3 + num4;
		if (num5 < 4.5f)
		{
			return 0f;
		}
		if (num5 < 13f)
		{
			return (num5 - 4.5f) / 8.5f;
		}
		if (num5 < 21f)
		{
			return (num5 - 13f) / 8f + 1f;
		}
		if (num5 < 29f)
		{
			return (num5 - 21f) / 8f + 2f;
		}
		if (num5 < 37f)
		{
			return (num5 - 29f) / 8f + 3f;
		}
		return (num5 - 37f) / 8f + 4f;
	}

	private int NumBeetles()
	{
		float num = (SpawnStrength() - 1f) * 10f;
		DifficultySetting difficultySettings = GnomanEmpire.Instance.World.DifficultySettings;
		num *= difficultySettings.AttackSize * difficultySettings.EnemyStrength;
		num = GnomanEmpire.Instance.RandomInRange(num * 0.9f, num * 1.1f);
		return (int)num;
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
