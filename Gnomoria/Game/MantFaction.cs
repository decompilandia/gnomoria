using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class MantFaction : Faction
{
	public MantFaction(FactionDef factionDef, string name = null, float distance = 6f)
		: base(factionDef, name, distance)
	{
		mNextSpawnTime = 600f * (48f + GnomanEmpire.Instance.RandomInRange(0f, 6f));
		mReadyToSpawn = true;
		if ((float)GnomanEmpire.Instance.Region.Day > 48f)
		{
			mNextSpawnTime = 600f * GnomanEmpire.Instance.RandomInRange(2f, 5f);
		}
		DifficultySetting difficultySettings = GnomanEmpire.Instance.World.DifficultySettings;
		mDistance /= difficultySettings.AttackRate;
	}

	public MantFaction(BinaryReader reader, AIDirector aiDirector)
		: base(reader, aiDirector)
	{
		if (GnomanEmpire.Instance.LoadingSaveVersion < 57)
		{
			reader.ReadBoolean();
		}
		mReadyToSpawn = true;
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
		if (GnomanEmpire.Instance.LoadingSaveVersion < 14 && GnomanEmpire.Instance.Region.Day < 48)
		{
			mNextSpawnTime = 600f * (48f + GnomanEmpire.Instance.RandomInRange(0f, 6f) - (float)GnomanEmpire.Instance.Region.Day);
		}
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
	}

	public override void Update(float dt)
	{
		base.Update(dt);
		if (mReadyToSpawn && mNextSpawnTime < 0f)
		{
			CreateScoutParty();
		}
	}

	private Character SpawnScout(Envoy envoy)
	{
		Vector3 vector = FindRegionEntryPosition();
		if (vector == -Vector3.One || envoy.Strength == 0f)
		{
			envoy.Return(mDistance);
			return null;
		}
		List<SquadDef> list = (from squad in base.FactionDef.Squads
			where squad.Type == SquadType.MantScout
			orderby squad.BaseCombatValue descending
			select squad).ToList();
		if (list.Count == 0)
		{
			return null;
		}
		DifficultySetting difficultySettings = GnomanEmpire.Instance.World.DifficultySettings;
		Random rand = GnomanEmpire.Instance.Rand;
		List<RaceClassDef> list2 = new List<RaceClassDef>();
		foreach (SquadDef item in list)
		{
			list2.Clear();
			foreach (RaceClassDef @class in item.Classes)
			{
				if (difficultySettings.IsRaceAllowed(@class.RaceID))
				{
					list2.Add(@class);
				}
			}
			if (list2.Count > 0)
			{
				break;
			}
		}
		if (list2.Count == 0)
		{
			return null;
		}
		RaceClassDef raceClassDef = list2[rand.Next(list2.Count)];
		Character character = new Character(vector, raceClassDef, base.ID);
		character.SetBehavior(BehaviorType.MantScout);
		Profession profession = new Profession(raceClassDef.Name);
		foreach (StartingSkillDef skill in raceClassDef.Skills)
		{
			profession.AllowedSkills.AddSkill(skill.Skill);
		}
		character.Mind.Profession = profession;
		GnomanEmpire.Instance.EntityManager.SpawnEntityImmediate(character);
		envoy.AddMember(character.ID);
		envoy.ExitPos = vector;
		return character;
	}

	private void SpawnWorkers(Envoy envoy)
	{
		Vector3 vector = FindRegionEntryPosition();
		if (vector == -Vector3.One)
		{
			envoy.Return(mDistance);
			return;
		}
		float strength = envoy.Strength;
		float num = strength * 4f;
		DifficultySetting difficultySettings = GnomanEmpire.Instance.World.DifficultySettings;
		num = GnomanEmpire.Instance.RandomInRange(num * 0.9f, num * 1.1f) * difficultySettings.EnemyStrength * difficultySettings.AttackSize;
		mNextSpawnTime = 600f * GnomanEmpire.Instance.RandomInRange(2f, 5f) / difficultySettings.AttackRate;
		num = (int)num;
		if (num <= 0f)
		{
			envoy.Return(mDistance);
		}
		List<SquadDef> list = (from squad in base.FactionDef.Squads
			where squad.Type == SquadType.Attack
			orderby squad.BaseCombatValue descending
			select squad).ToList();
		if (list.Count == 0)
		{
			return;
		}
		Random rand = GnomanEmpire.Instance.Rand;
		List<RaceClassDef> list2 = new List<RaceClassDef>();
		foreach (SquadDef item in list)
		{
			list2.Clear();
			foreach (RaceClassDef @class in item.Classes)
			{
				if (difficultySettings.IsRaceAllowed(@class.RaceID))
				{
					list2.Add(@class);
				}
			}
			if (list2.Count > 0)
			{
				break;
			}
		}
		if (list2.Count == 0)
		{
			return;
		}
		for (int i = 0; (float)i < num; i++)
		{
			Character character = SpawnWorker(vector, list2[rand.Next(list2.Count)]);
			if (character != null)
			{
				envoy.AddMember(character.ID);
			}
		}
		envoy.ExitPos = vector;
		AttackPlayer();
	}

	private Character SpawnWorker(Vector3 pos, RaceClassDef raceClassDef)
	{
		Random rand = GnomanEmpire.Instance.Rand;
		Character character = new Character(pos, raceClassDef, base.ID);
		character.SetBehavior(BehaviorType.MantWorker);
		Profession profession = new Profession(raceClassDef.Name);
		foreach (StartingSkillDef skill in raceClassDef.Skills)
		{
			profession.AllowedSkills.AddSkill(skill.Skill);
		}
		character.Mind.Profession = profession;
		GnomanEmpire.Instance.EntityManager.SpawnEntityImmediate(character);
		return character;
	}

	public static float DesiredRaidValue(float strength)
	{
		int foodDrinkCount = GnomanEmpire.Instance.Fortress.StockManager.FoodDrinkCount;
		return (float)foodDrinkCount * 25f / 3f;
	}

	public override bool StealingItem(Character character)
	{
		foreach (Envoy mEnvoy in mEnvoys)
		{
			if (!mEnvoy.ContainsMember(character.ID))
			{
				continue;
			}
			if (!(mEnvoy is MantRaidingEnvoy mantRaidingEnvoy))
			{
				break;
			}
			foreach (Item heldItem in character.Body.HeldItems)
			{
				if (heldItem.HasEffect(ItemEffectType.Food) || heldItem.HasEffect(ItemEffectType.Drink))
				{
					mantRaidingEnvoy.Collected(heldItem);
				}
			}
			List<Item> list = character.Body.DropItems();
			foreach (Item item in list)
			{
				item.Destroy();
			}
			return mantRaidingEnvoy.FinishedRaiding();
		}
		return true;
	}

	protected void CreateScoutParty(float additionalTime = 0f)
	{
		DifficultySetting difficultySettings = GnomanEmpire.Instance.World.DifficultySettings;
		List<SquadDef> list = base.FactionDef.Squads.Where((SquadDef squad) => squad.Type == SquadType.MantScout).ToList();
		foreach (SquadDef item in list)
		{
			foreach (RaceClassDef @class in item.Classes)
			{
				if (difficultySettings.IsRaceAllowed(@class.RaceID))
				{
					mEnvoys.Add(new Envoy(EnvoyType.MantScout, GnomanEmpire.Instance.Region.TotalTime() + mDistance + additionalTime, AdjustedMantStrength()));
					mNextSpawnTime = GnomanEmpire.Instance.RandomInRange(600f, 900f);
				}
			}
		}
	}

	public void CreateFoodRaidParty(float additionalTime = 0f)
	{
		DifficultySetting difficultySettings = GnomanEmpire.Instance.World.DifficultySettings;
		List<SquadDef> list = base.FactionDef.Squads.Where((SquadDef squad) => squad.Type == SquadType.Attack).ToList();
		foreach (SquadDef item in list)
		{
			foreach (RaceClassDef @class in item.Classes)
			{
				if (difficultySettings.IsRaceAllowed(@class.RaceID))
				{
					mEnvoys.Add(new MantRaidingEnvoy(GnomanEmpire.Instance.Region.TotalTime() + mDistance + additionalTime, AdjustedMantStrength()));
					mNextSpawnTime = GnomanEmpire.Instance.RandomInRange(600f, 900f);
				}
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

	protected float AdjustedMantStrength()
	{
		float num = GnomanEmpire.Instance.Fortress.StockManager.FoodDrinkCount;
		if (num < 400f)
		{
			return 0f;
		}
		if (num < 1000f)
		{
			return (num - 400f) / 600f;
		}
		if (num < 2000f)
		{
			return (num - 1000f) / 1000f + 1f;
		}
		if (num < 3500f)
		{
			return (num - 2000f) / 1500f + 2f;
		}
		if (num < 5000f)
		{
			return (num - 3500f) / 1500f + 3f;
		}
		return (num - 5000f) / 2500f + 4f;
	}

	protected override bool EnvoyIsOnLocation(Envoy envoy)
	{
		switch (envoy.Type)
		{
		case EnvoyType.MantScout:
			ScoutArrived(envoy);
			return false;
		case EnvoyType.MantRaid:
			FoodRaidPartyArrived(envoy);
			return false;
		default:
			return false;
		}
	}

	protected override bool EnvoyHasReturned(Envoy envoy)
	{
		EnvoyType type = envoy.Type;
		if (type == EnvoyType.MantScout && envoy != null)
		{
			CreateFoodRaidParty();
		}
		return true;
	}

	private void ScoutArrived(Envoy envoy)
	{
		SpawnScout(envoy);
	}

	private void FoodRaidPartyArrived(Envoy envoy)
	{
		SpawnWorkers(envoy);
	}

	public override void MemberLeftRegion(Character character)
	{
		base.MemberLeftRegion(character);
	}

	protected override void OnDayChanged()
	{
	}

	protected override void OnSeasonChanged()
	{
	}
}
