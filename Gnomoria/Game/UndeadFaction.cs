using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class UndeadFaction : Faction
{
	public UndeadFaction(FactionDef factionDef, string name = null)
		: base(factionDef, name)
	{
		mReadyToSpawn = true;
		if (GnomanEmpire.Instance.Region.Day > 12)
		{
			mNextSpawnTime = 600f * GnomanEmpire.Instance.RandomInRange(1f, 6f);
		}
	}

	public UndeadFaction(BinaryReader reader, AIDirector aiDirector)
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
		if (GnomanEmpire.Instance.World.GameMode != GameMode.Peaceful)
		{
			mNextSpawnTime -= dt;
			if (mReadyToSpawn && mNextSpawnTime < 0f)
			{
				SpawnUndead();
			}
		}
	}

	public Zombie SpawnZombie(Character corpse)
	{
		Zombie zombie = new Zombie(corpse.Position, GnomanEmpire.Instance.GameDefs.CharacterSettings.ZombieRaceID, base.ID);
		zombie.SetBehavior(BehaviorType.GenericCharacter);
		Profession profession = new Profession("");
		zombie.Mind.Profession = profession;
		zombie.SpawnedFromCorpse(corpse);
		return zombie;
	}

	private void SpawnUndead()
	{
		Random rand = GnomanEmpire.Instance.Rand;
		Dictionary<uint, Character> members = GnomanEmpire.Instance.World.AIDirector.PlayerFaction.Members;
		if (members.Values.Count == 0)
		{
			mReadyToSpawn = false;
			return;
		}
		Character character = members.Values.ToList()[rand.Next(members.Values.Count)];
		Vector3 vector = new Vector3(rand.Next(0, 32), rand.Next(0, 32), rand.Next(-2, 8));
		if (rand.NextDouble() > 0.5)
		{
			vector.X = 0f - vector.X;
		}
		if (rand.NextDouble() > 0.5)
		{
			vector.Y = 0f - vector.Y;
		}
		if (vector.Z == character.Position.Z)
		{
			vector.Z += 1f;
		}
		Map map = GnomanEmpire.Instance.Map;
		Vector3 pos = vector + character.Position;
		MapCell cell = map.GetCell(pos);
		if (cell == null || cell.Outside || pos.Z <= 32f || !GnomanEmpire.Instance.World.AIDirector.CanSpawnUnderground(pos) || cell.AreEnemiesVisible() || !map.IsWalkable(pos) || !CanReachPlayer(pos))
		{
			mNextSpawnTime = 0.5f;
			return;
		}
		DifficultySetting difficultySettings = GnomanEmpire.Instance.World.DifficultySettings;
		mNextSpawnTime = 600f * GnomanEmpire.Instance.RandomInRange(0.5f, 3f) / difficultySettings.AttackRate;
		float num = UndeadStrength(pos.Z) * difficultySettings.EnemyStrength;
		int num2 = (int)Math.Min(Math.Floor(num), 4.0);
		int num3 = Math.Max(num2 - 1, 0);
		List<SquadDef> list = new List<SquadDef>();
		List<SquadDef> list2 = new List<SquadDef>();
		foreach (SquadDef squad in base.FactionDef.Squads)
		{
			if (squad.BaseCombatValue == (float)num2)
			{
				bool flag = true;
				foreach (RaceClassDef @class in squad.Classes)
				{
					if (!difficultySettings.IsRaceAllowed(@class.RaceID))
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					list.Add(squad);
				}
			}
			else
			{
				if (squad.BaseCombatValue != (float)num3)
				{
					continue;
				}
				bool flag = true;
				foreach (RaceClassDef class2 in squad.Classes)
				{
					if (!difficultySettings.IsRaceAllowed(class2.RaceID))
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					list2.Add(squad);
				}
			}
		}
		float num4 = num - (float)num2;
		int count = (int)(1f * difficultySettings.AttackSize);
		int count2 = (int)Math.Round(GnomanEmpire.Instance.RandomInRange(1f * num4, 1f + 1f * num4) * difficultySettings.AttackSize);
		SpawnFromList(pos, count, list);
		if (num3 != num2)
		{
			SpawnFromList(pos, count2, list2);
		}
		if (IsHostile(Faction.PlayerFactionID))
		{
			AttackPlayer();
		}
	}

	private float UndeadStrength(float depth)
	{
		if (depth < 35f)
		{
			return depth / 35f;
		}
		if (depth < 45f)
		{
			return (depth - 35f) / 10f + 1f;
		}
		if (depth < 60f)
		{
			return (depth - 45f) / 15f + 2f;
		}
		if (depth < 85f)
		{
			return (depth - 60f) / 25f + 3f;
		}
		return (depth - 85f) / 25f + 4f;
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
