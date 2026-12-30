using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class GoblinFaction : Faction
{
	private List<Character> mRaiders;

	private GoblinTunnel mTunnel;

	private float mTemporaryStrengthIncrease;

	public List<Character> Raiders => mRaiders;

	public GoblinTunnel TunnelEntrance => mTunnel;

	public GoblinFaction(FactionDef factionDef, string name = null, float distance = 6f)
		: base(factionDef, name, distance)
	{
		mRaiders = new List<Character>();
		mReadyToSpawn = true;
		mTunnel = null;
		mTemporaryStrengthIncrease = 1f;
		DifficultySetting difficultySettings = GnomanEmpire.Instance.World.DifficultySettings;
		mDistance /= difficultySettings.AttackRate;
	}

	public GoblinFaction(BinaryReader reader, AIDirector aiDirector)
		: base(reader, aiDirector)
	{
		if (GnomanEmpire.Instance.LoadingSaveVersion < 54)
		{
			mRaiders = new List<Character>();
			DifficultySetting difficultySettings = GnomanEmpire.Instance.World.DifficultySettings;
			mDistance = GnomanEmpire.Instance.RandomInRange(2.25f, 4.25f) / difficultySettings.AttackRate;
			mReadyToSpawn = true;
			mTunnel = null;
			return;
		}
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		int num = reader.ReadInt32();
		mRaiders = new List<Character>(num);
		for (int i = 0; i < num; i++)
		{
			mRaiders.Add(entityManager.Entity(reader.ReadUInt32()) as Character);
		}
		mTunnel = entityManager.Entity(reader.ReadUInt32()) as GoblinTunnel;
		if (GnomanEmpire.Instance.LoadingSaveVersion < 56)
		{
			mTemporaryStrengthIncrease = 1f;
		}
		else
		{
			mTemporaryStrengthIncrease = reader.ReadSingle();
		}
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 55)
		{
			return;
		}
		foreach (Envoy mEnvoy in mEnvoys)
		{
			if (mEnvoy is RaidingEnvoy raidingEnvoy)
			{
				raidingEnvoy.RecalculateStrength();
			}
		}
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mRaiders.Count);
		foreach (Character mRaider in mRaiders)
		{
			writer.Write(mRaider.ID);
		}
		if (mTunnel == null)
		{
			writer.Write(uint.MaxValue);
		}
		else
		{
			writer.Write(mTunnel.ID);
		}
		writer.Write(mTemporaryStrengthIncrease);
	}

	public override void Update(float dt)
	{
		base.Update(dt);
		if (mReadyToSpawn && mNextSpawnTime < 0f && GnomanEmpire.Instance.World.GameMode != GameMode.Peaceful)
		{
			CreateRaidingParty();
		}
	}

	public Character SpawnGoblinRaider(Vector3 pos)
	{
		List<SquadDef> list = (from squad in base.FactionDef.Squads
			where squad.Type == SquadType.GoblinRaider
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
		Character character = new Character(pos, list2[rand.Next(list2.Count)], base.ID);
		character.SetBehavior(BehaviorType.GoblinRaider);
		Profession profession = new Profession(character.RaceClassDef.Name);
		character.Mind.Profession = profession;
		GnomanEmpire.Instance.EntityManager.SpawnEntity(character);
		mRaiders.Add(character);
		return character;
	}

	public Tunneler SpawnGoblinTunneler(Vector3 pos)
	{
		List<SquadDef> list = (from squad in base.FactionDef.Squads
			where squad.Type == SquadType.GoblinTunneler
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
		Tunneler tunneler = new Tunneler(pos, list2[rand.Next(list2.Count)], base.ID);
		tunneler.SetBehavior(BehaviorType.GoblinTunneler);
		Profession profession = new Profession(tunneler.RaceClassDef.Name);
		tunneler.Mind.Profession = profession;
		GenerateStartingItems(tunneler);
		GnomanEmpire.Instance.EntityManager.SpawnEntity(tunneler);
		return tunneler;
	}

	public void SpawnTunnelRaid(Envoy envoy)
	{
		Vector3 vector = SpawnGoblins(envoy);
		if (vector == -Vector3.One)
		{
			envoy.Return(mDistance);
			return;
		}
		Character character = SpawnGoblinTunneler(vector);
		if (character != null)
		{
			envoy.AddMember(character.ID);
		}
	}

	private static float GoblinStrength()
	{
		float num = Faction.EnemySpawnStrength();
		if (num < 4.5f)
		{
			return 0f;
		}
		if (num < 13f)
		{
			return (num - 4.5f) / 8.5f;
		}
		if (num < 21f)
		{
			return (num - 13f) / 8f + 1f;
		}
		if (num < 29f)
		{
			return (num - 21f) / 8f + 2f;
		}
		if (num < 37f)
		{
			return (num - 29f) / 8f + 3f;
		}
		return (num - 37f) / 8f + 4f;
	}

	public static float CalculatedGoblinStrength()
	{
		DifficultySetting difficultySettings = GnomanEmpire.Instance.World.DifficultySettings;
		return GoblinStrength() * difficultySettings.EnemyStrength;
	}

	public static float AdjustedGoblinStrength()
	{
		return CalculatedGoblinStrength() * GnomanEmpire.Instance.RandomInRange(0.85f, 1.15f);
	}

	public static int CalculateNumGoblinFactions()
	{
		float num = GoblinStrength();
		if (num < 3f)
		{
			return 1;
		}
		return Math.Min((int)(num - 4f), 0) + 2;
	}

	private Vector3 SpawnGoblins(Envoy envoy)
	{
		Vector3 vector = FindRegionEntryPosition();
		if (vector == -Vector3.One)
		{
			envoy.Return(mDistance);
			return vector;
		}
		DifficultySetting difficultySettings = GnomanEmpire.Instance.World.DifficultySettings;
		float strength = envoy.Strength;
		if ((base.FactionDef.Type == FactionType.EnemyCiv || base.FactionDef.Type == FactionType.EnemySmall) && base.Members.Count == 0 && strength > 0f)
		{
			GnomanEmpire.Instance.AudioManager.PlaySong("danger");
		}
		int num = (int)Math.Min(Math.Floor(strength), 4.0);
		int num2 = Math.Max(num - 1, 0);
		List<SquadDef> list = new List<SquadDef>();
		List<SquadDef> list2 = new List<SquadDef>();
		List<SquadDef> list3 = (from squad in base.FactionDef.Squads
			where squad.Type == SquadType.Attack
			orderby squad.BaseCombatValue descending
			select squad).ToList();
		foreach (SquadDef item in list3)
		{
			if (item.BaseCombatValue == (float)num)
			{
				bool flag = true;
				foreach (RaceClassDef @class in item.Classes)
				{
					if (!difficultySettings.IsRaceAllowed(@class.RaceID))
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					list.Add(item);
				}
			}
			else
			{
				if (item.BaseCombatValue != (float)num2)
				{
					continue;
				}
				bool flag = true;
				foreach (RaceClassDef class2 in item.Classes)
				{
					if (!difficultySettings.IsRaceAllowed(class2.RaceID))
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					list2.Add(item);
				}
			}
		}
		float num3 = strength - (float)num;
		int count = (int)(difficultySettings.AttackSize * (2f * num3) + 1f);
		int count2 = (int)((double)difficultySettings.AttackSize * Math.Round(GnomanEmpire.Instance.RandomInRange(1f + 1f * num3, 2f + 2f * num3)));
		List<Character> list4 = SpawnFromList(vector, count, list, BehaviorType.GoblinSoldier);
		if (num2 != num)
		{
			list4.Concat(SpawnFromList(vector, count2, list2, BehaviorType.GoblinSoldier));
		}
		foreach (Character item2 in list4)
		{
			if (item2 != null)
			{
				envoy.AddMember(item2.ID);
			}
		}
		int num4 = Math.Max((int)(difficultySettings.AttackSize * strength), 1);
		for (int i = 0; i < num4; i++)
		{
			Character character = SpawnGoblinRaider(vector);
			if (character != null)
			{
				envoy.AddMember(character.ID);
			}
		}
		envoy.ExitPos = vector;
		return vector;
	}

	public override void MemberDied(Character character)
	{
		base.MemberDied(character);
		mRaiders.Remove(character);
	}

	public override void MemberLeftRegion(Character character)
	{
		if (mRaiders.Remove(character))
		{
		}
		base.MemberLeftRegion(character);
	}

	public override bool StealingItem(Character character)
	{
		foreach (Envoy mEnvoy in mEnvoys)
		{
			if (!mEnvoy.ContainsMember(character.ID))
			{
				continue;
			}
			if (!(mEnvoy is RaidingEnvoy raidingEnvoy))
			{
				break;
			}
			bool flag = true;
			foreach (Item heldItem in character.Body.HeldItems)
			{
				if (IsItemValuable(heldItem.ItemID))
				{
					raidingEnvoy.Collected(heldItem);
					flag = false;
				}
			}
			if (flag)
			{
				raidingEnvoy.ReturningEmptyHanded();
			}
			List<Item> list = character.Body.DropItems();
			foreach (Item item in list)
			{
				item.Destroy();
			}
			return raidingEnvoy.FinishedRaiding();
		}
		return true;
	}

	private bool HaveValuable(Character character)
	{
		foreach (Item heldItem in character.Body.HeldItems)
		{
			if (IsItemValuable(heldItem.ItemID))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsItemValuable(string itemID)
	{
		GoblinSettings goblinSettings = GnomanEmpire.Instance.GameDefs.GoblinSettings;
		return goblinSettings.DesirableItemIDs.Contains(itemID);
	}

	public static bool IsGoblinMaterial(string materialID)
	{
		GoblinSettings goblinSettings = GnomanEmpire.Instance.GameDefs.GoblinSettings;
		return goblinSettings.MaterialIDs.Contains(materialID);
	}

	public static bool IsInsultingItem(string itemID)
	{
		GoblinSettings goblinSettings = GnomanEmpire.Instance.GameDefs.GoblinSettings;
		return goblinSettings.InsultAmounts.ContainsKey(itemID);
	}

	public static uint InsultAmount(string itemID)
	{
		GoblinSettings goblinSettings = GnomanEmpire.Instance.GameDefs.GoblinSettings;
		if (goblinSettings.InsultAmounts.TryGetValue(itemID, out var value))
		{
			return value;
		}
		return 0u;
	}

	public static uint DesiredRaidValue()
	{
		return DesiredRaidValue(CalculatedGoblinStrength());
	}

	public static uint DesiredRaidValue(float strength)
	{
		if (strength < 2f)
		{
			return (uint)(500f * strength);
		}
		if (strength < 3f)
		{
			return (uint)(900f * strength);
		}
		if (strength < 4f)
		{
			return (uint)(1700f * strength);
		}
		return (uint)(3600f * strength);
	}

	public override void GiveTribute(float amount)
	{
		base.GiveTribute(amount);
		float num = Math.Min(amount / (float)DesiredRaidValue(), 2f);
		mNextSpawnTime += GnomanEmpire.Instance.RandomInRange(600f, 900f) * num;
	}

	public override void Threaten(float amount)
	{
		base.Threaten(amount);
		float num = 1f - MathHelper.Clamp(amount / 100f, 0.1f, 1f);
		mNextSpawnTime *= num;
		if (amount > 100f)
		{
			mTemporaryStrengthIncrease += (amount - 100f) / 500f;
		}
	}

	protected void CreateRaidingParty(float additionalTime = 0f)
	{
		List<SquadDef> list = base.FactionDef.Squads.Where((SquadDef squad) => squad.Type == SquadType.GoblinRaider || squad.Type == SquadType.Attack).ToList();
		DifficultySetting difficultySettings = GnomanEmpire.Instance.World.DifficultySettings;
		foreach (SquadDef item in list)
		{
			foreach (RaceClassDef @class in item.Classes)
			{
				if (difficultySettings.IsRaceAllowed(@class.RaceID))
				{
					mEnvoys.Add(new RaidingEnvoy(GnomanEmpire.Instance.Region.TotalTime() + mDistance + additionalTime, AdjustedGoblinStrength() * mTemporaryStrengthIncrease));
					mNextSpawnTime = GnomanEmpire.Instance.RandomInRange(600f, 900f);
					mTemporaryStrengthIncrease = 1f;
					return;
				}
			}
		}
	}

	public void CreateTunnelRaidParty(float additionalTime = 0f)
	{
		DifficultySetting difficultySettings = GnomanEmpire.Instance.World.DifficultySettings;
		if (!difficultySettings.DisallowGoblinTunneler)
		{
			mEnvoys.Add(new Envoy(EnvoyType.TunnelRaid, GnomanEmpire.Instance.Region.TotalTime() + mDistance + additionalTime, AdjustedGoblinStrength() * mTemporaryStrengthIncrease));
			mNextSpawnTime = GnomanEmpire.Instance.RandomInRange(600f, 900f);
			mTemporaryStrengthIncrease = 1f;
		}
	}

	protected override bool EnvoyIsOnLocation(Envoy envoy)
	{
		switch (envoy.Type)
		{
		case EnvoyType.Raid:
			RaidingPartyArrived(envoy);
			return false;
		case EnvoyType.TunnelRaid:
			TunnelRaidPartyArrived(envoy);
			return false;
		default:
			return false;
		}
	}

	protected override bool EnvoyHasReturned(Envoy envoy)
	{
		EnvoyType type = envoy.Type;
		if (type == EnvoyType.Raid && envoy is RaidingEnvoy raidingEnvoy && (raidingEnvoy.IsReturningEmptyHanded || raidingEnvoy.CollectedValue == 0))
		{
			CreateTunnelRaidParty();
		}
		return true;
	}

	private void RaidingPartyArrived(Envoy envoy)
	{
		SpawnGoblins(envoy);
	}

	private void TunnelRaidPartyArrived(Envoy envoy)
	{
		SpawnTunnelRaid(envoy);
	}

	public void SetTunnelEntrance(GoblinTunnel tunnel)
	{
		mTunnel = tunnel;
	}
}
