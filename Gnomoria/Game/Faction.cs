using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class Faction
{
	public static uint PlayerFactionID = 0u;

	public static uint NeutralFactionID = 1u;

	private static uint mNextFactionID = 0u;

	private uint mFactionGUID;

	private FactionDef mFactionDef;

	private string mName;

	private Dictionary<uint, float> mFactionRelations;

	private Dictionary<uint, Character> mMembers;

	private Dictionary<uint, CharacterHistory> mDeceasedMembers;

	private List<uint> mDeceasedIDs;

	protected float mNextSpawnTime;

	protected bool mReadyToSpawn;

	private int mHighestPopulation;

	private uint mPopulationCap;

	protected float mDistance;

	protected List<Envoy> mEnvoys;

	private Character mPlayerEnvoy;

	private uint mPlayerEnvoyID;

	private Ambassador mAmbassador;

	private uint mAmbassadorID;

	private MarketStallGoods mMarketGoods;

	private MerchantGoods mMerchantGoods;

	public uint ID => mFactionGUID;

	public FactionDef FactionDef => mFactionDef;

	public string Name => mName;

	public Dictionary<uint, Character> Members => mMembers;

	public Dictionary<uint, CharacterHistory> DeceasedMembers => mDeceasedMembers;

	public int HighestPopulation => mHighestPopulation;

	public uint PopulationCap
	{
		get
		{
			return mPopulationCap;
		}
		set
		{
			mPopulationCap = value;
		}
	}

	public float Distance => mDistance;

	public Character PlayerEnvoy
	{
		get
		{
			return mPlayerEnvoy;
		}
		set
		{
			mPlayerEnvoy = value;
		}
	}

	public Ambassador Ambassador
	{
		get
		{
			return mAmbassador;
		}
		set
		{
			mAmbassador = value;
		}
	}

	public MarketStallGoods PlayerGoods => mMarketGoods;

	public MerchantGoods FactionGoods => mMerchantGoods;

	public Faction(FactionDef factionDef, string name = null, float distance = 6f)
	{
		mFactionGUID = mNextFactionID++;
		mFactionDef = factionDef;
		if (name == null)
		{
			mName = GnomanEmpire.Instance.GameDefs.LanguageSettings.RandomFactionName(mFactionDef.LanguageID);
		}
		else
		{
			mName = name;
		}
		mFactionRelations = new Dictionary<uint, float>();
		mMembers = new Dictionary<uint, Character>();
		mDeceasedMembers = new Dictionary<uint, CharacterHistory>();
		mNextSpawnTime = 7200f;
		mReadyToSpawn = false;
		mHighestPopulation = 0;
		mPopulationCap = 0u;
		mDistance = distance;
		if (mFactionDef.Type == FactionType.FriendlyCiv)
		{
			mNextSpawnTime = 0f;
			mReadyToSpawn = true;
		}
		mEnvoys = new List<Envoy>();
		GenerateGoods();
		mPlayerEnvoy = null;
		mAmbassador = null;
		Region region = GnomanEmpire.Instance.Region;
		region.OnDayChange = (DayChangeEventHandler)Delegate.Combine(region.OnDayChange, new DayChangeEventHandler(OnDayChanged));
		Region region2 = GnomanEmpire.Instance.Region;
		region2.OnSeasonChange = (SeasonChangeEventHandler)Delegate.Combine(region2.OnSeasonChange, new SeasonChangeEventHandler(OnSeasonChanged));
		Region region3 = GnomanEmpire.Instance.Region;
		region3.OnDayStart = (DayStartEventHandler)Delegate.Combine(region3.OnDayStart, new DayStartEventHandler(OnDayStart));
		Region region4 = GnomanEmpire.Instance.Region;
		region4.OnNightStart = (NightStartEventHandler)Delegate.Combine(region4.OnNightStart, new NightStartEventHandler(OnNightStart));
	}

	public Faction(BinaryReader reader, AIDirector aiDirector)
	{
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		mFactionGUID = reader.ReadUInt32();
		if (mFactionGUID >= mNextFactionID)
		{
			mNextFactionID = mFactionGUID + 1;
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 82)
		{
			GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
			int num = reader.ReadInt32();
			int num2 = 0;
			foreach (KeyValuePair<string, FactionDef> factionDef in gameDefs.FactionDefs)
			{
				if (num2++ == num)
				{
					mFactionDef = factionDef.Value;
					break;
				}
			}
		}
		else
		{
			mFactionDef = GnomanEmpire.Instance.GameDefs.FactionDef(reader.ReadString());
		}
		mName = reader.ReadString();
		int num3 = reader.ReadInt32();
		mFactionRelations = new Dictionary<uint, float>(num3);
		for (int i = 0; i < num3; i++)
		{
			mFactionRelations.Add(reader.ReadUInt32(), reader.ReadSingle());
		}
		num3 = reader.ReadInt32();
		mMembers = new Dictionary<uint, Character>(num3);
		for (int i = 0; i < num3; i++)
		{
			uint num4 = reader.ReadUInt32();
			if (entityManager.Entity(num4) is Character value)
			{
				mMembers.Add(num4, value);
			}
		}
		num3 = reader.ReadInt32();
		mDeceasedIDs = new List<uint>(num3);
		mDeceasedMembers = new Dictionary<uint, CharacterHistory>(num3);
		for (int i = 0; i < num3; i++)
		{
			mDeceasedIDs.Add(reader.ReadUInt32());
		}
		mNextSpawnTime = reader.ReadSingle();
		mReadyToSpawn = reader.ReadBoolean();
		mHighestPopulation = reader.ReadInt32();
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 69)
		{
			mPopulationCap = reader.ReadUInt32();
		}
		if (mFactionDef.Type == FactionType.FriendlyCiv && GnomanEmpire.Instance.LoadingSaveVersion < 51)
		{
			mReadyToSpawn = true;
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 60 && mFactionDef.Type == FactionType.Subteranean)
		{
			mNextSpawnTime = GnomanEmpire.Instance.RandomInRange(3000f, 4200f);
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 50)
		{
			mDistance = reader.ReadSingle();
			num3 = reader.ReadInt32();
			mEnvoys = new List<Envoy>(num3);
			if (GnomanEmpire.Instance.LoadingSaveVersion >= 54)
			{
				for (int i = 0; i < num3; i++)
				{
					switch ((EnvoyType)reader.ReadUInt32())
					{
					case EnvoyType.Raid:
						mEnvoys.Add(new RaidingEnvoy(reader));
						break;
					case EnvoyType.MantRaid:
						mEnvoys.Add(new MantRaidingEnvoy(reader));
						break;
					default:
						mEnvoys.Add(new Envoy(reader));
						break;
					}
				}
			}
			else
			{
				for (int i = 0; i < num3; i++)
				{
					mEnvoys.Add(new Envoy(reader));
				}
			}
			RemoveBrokenEnvoys();
			mPlayerEnvoyID = reader.ReadUInt32();
			if (GnomanEmpire.Instance.LoadingSaveVersion >= 52)
			{
				mAmbassadorID = reader.ReadUInt32();
			}
			else
			{
				mAmbassador = null;
				mAmbassadorID = uint.MaxValue;
			}
			if (reader.ReadBoolean())
			{
				mMarketGoods = new MarketStallGoods(reader, entityManager);
			}
			if (reader.ReadBoolean())
			{
				mMerchantGoods = new MerchantGoods(reader, entityManager);
			}
		}
		else
		{
			if (mFactionDef.Type == FactionType.FriendlyCiv)
			{
				mDistance = GnomanEmpire.Instance.RandomInRange(2f, 4f);
			}
			mEnvoys = new List<Envoy>();
			mPlayerEnvoy = null;
			mPlayerEnvoyID = uint.MaxValue;
			mAmbassador = null;
			mAmbassadorID = uint.MaxValue;
		}
	}

	public virtual void OnSerializationComplete()
	{
		HistoryManager historyManager = GnomanEmpire.Instance.Region.Fortress.HistoryManager;
		foreach (uint mDeceasedID in mDeceasedIDs)
		{
			mDeceasedMembers.Add(mDeceasedID, historyManager.History(mDeceasedID));
		}
		if (mPlayerEnvoyID != uint.MaxValue)
		{
			mPlayerEnvoy = GnomanEmpire.Instance.EntityManager.Entity(mPlayerEnvoyID) as Character;
		}
		if (mAmbassadorID != uint.MaxValue)
		{
			mAmbassador = GnomanEmpire.Instance.EntityManager.Entity(mAmbassadorID) as Ambassador;
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 50 && mFactionDef.Type == FactionType.FriendlyCiv)
		{
			GenerateGoods();
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 56 && mFactionDef.Type == FactionType.EnemyCiv)
		{
			GenerateGoods();
		}
		Region region = GnomanEmpire.Instance.Region;
		region.OnDayChange = (DayChangeEventHandler)Delegate.Combine(region.OnDayChange, new DayChangeEventHandler(OnDayChanged));
		Region region2 = GnomanEmpire.Instance.Region;
		region2.OnSeasonChange = (SeasonChangeEventHandler)Delegate.Combine(region2.OnSeasonChange, new SeasonChangeEventHandler(OnSeasonChanged));
		Region region3 = GnomanEmpire.Instance.Region;
		region3.OnDayStart = (DayStartEventHandler)Delegate.Combine(region3.OnDayStart, new DayStartEventHandler(OnDayStart));
		Region region4 = GnomanEmpire.Instance.Region;
		region4.OnNightStart = (NightStartEventHandler)Delegate.Combine(region4.OnNightStart, new NightStartEventHandler(OnNightStart));
	}

	public virtual void Serialize(BinaryWriter writer)
	{
		writer.Write(mFactionGUID);
		writer.Write(mFactionDef.ID);
		writer.Write(mName);
		writer.Write(mFactionRelations.Count);
		foreach (KeyValuePair<uint, float> mFactionRelation in mFactionRelations)
		{
			writer.Write(mFactionRelation.Key);
			writer.Write(mFactionRelation.Value);
		}
		writer.Write(mMembers.Count);
		foreach (KeyValuePair<uint, Character> mMember in mMembers)
		{
			writer.Write(mMember.Key);
		}
		writer.Write(mDeceasedMembers.Count);
		foreach (KeyValuePair<uint, CharacterHistory> mDeceasedMember in mDeceasedMembers)
		{
			writer.Write(mDeceasedMember.Key);
		}
		writer.Write(mNextSpawnTime);
		writer.Write(mReadyToSpawn);
		writer.Write(mHighestPopulation);
		writer.Write(mPopulationCap);
		writer.Write(mDistance);
		writer.Write(mEnvoys.Count);
		foreach (Envoy mEnvoy in mEnvoys)
		{
			writer.Write((uint)mEnvoy.Type);
			mEnvoy.Serialize(writer);
		}
		if (mPlayerEnvoy == null)
		{
			writer.Write(uint.MaxValue);
		}
		else
		{
			writer.Write(mPlayerEnvoy.ID);
		}
		if (mAmbassador == null)
		{
			writer.Write(uint.MaxValue);
		}
		else
		{
			writer.Write(mAmbassador.ID);
		}
		if (mMarketGoods == null)
		{
			writer.Write(value: false);
		}
		else
		{
			writer.Write(value: true);
			mMarketGoods.Serialize(writer);
		}
		if (mMerchantGoods == null)
		{
			writer.Write(value: false);
			return;
		}
		writer.Write(value: true);
		mMerchantGoods.Serialize(writer);
	}

	public static void ResetFactionID()
	{
		mNextFactionID = 0u;
	}

	public virtual void Update(float dt)
	{
		if (mFactionDef.Type == FactionType.Wild)
		{
			return;
		}
		float num = GnomanEmpire.Instance.Region.TotalTime();
		int num2 = 0;
		while (num2 < mEnvoys.Count)
		{
			Envoy envoy = mEnvoys[num2];
			if (envoy.Update(dt))
			{
				switch (envoy.State)
				{
				case EnvoyState.OnLocation:
					if (EnvoyIsOnLocation(envoy))
					{
						mEnvoys.RemoveAt(num2);
						continue;
					}
					break;
				case EnvoyState.Finished:
					if (EnvoyHasReturned(envoy))
					{
						mEnvoys.RemoveAt(num2);
					}
					continue;
				}
			}
			num2++;
		}
		if (mEnvoys.Count == 0)
		{
			mNextSpawnTime -= dt;
		}
		if (mReadyToSpawn && mNextSpawnTime < 0f)
		{
			if (mFactionDef.Type == FactionType.Subteranean)
			{
				SpawnSubteraneanEnemies();
			}
			else if (mFactionDef.Type == FactionType.PlayerCiv)
			{
				SpawnGnomads();
			}
			else if (mFactionDef.Type == FactionType.FriendlyCiv && mAmbassador != null)
			{
				CreateMerchantEnvoy();
			}
		}
	}

	private void RemoveBrokenEnvoys()
	{
		int num = 0;
		while (num < mEnvoys.Count)
		{
			if (mEnvoys[num].MemberCount == 0 && mEnvoys[num].State == EnvoyState.OnLocation)
			{
				mEnvoys.RemoveAt(num);
			}
			else
			{
				num++;
			}
		}
	}

	public Character SpawnRandomMember(Vector3 pos, BehaviorType behaviorType = BehaviorType.GenericCharacter)
	{
		Random rand = GnomanEmpire.Instance.Rand;
		SquadDef squadDef = mFactionDef.Squads[rand.Next(0, mFactionDef.Squads.Count)];
		return SpawnMember(pos, squadDef.Classes[rand.Next(0, squadDef.Classes.Count)], behaviorType);
	}

	public virtual Character SpawnMember(Vector3 pos, RaceClassDef raceClassDef, BehaviorType behaviorType = BehaviorType.GenericCharacter)
	{
		Random rand = GnomanEmpire.Instance.Rand;
		Character character = new Character(pos, raceClassDef, mFactionGUID);
		if (mFactionGUID == PlayerFactionID)
		{
			character.SetBehavior(BehaviorType.PlayerCharacter);
		}
		else
		{
			character.SetBehavior(behaviorType);
		}
		Profession profession = new Profession(raceClassDef.Name);
		foreach (StartingSkillDef skill in raceClassDef.Skills)
		{
			profession.AllowedSkills.AddSkill(skill.Skill);
		}
		character.Mind.Profession = profession;
		GenerateStartingItems(character);
		GnomanEmpire.Instance.EntityManager.SpawnEntityImmediate(character);
		return character;
	}

	protected void GenerateStartingItems(Character character)
	{
		Random rand = GnomanEmpire.Instance.Rand;
		foreach (StartingItemDef startingItem in character.RaceClassDef.StartingItems)
		{
			float num = 0f;
			foreach (StartingItem iD in startingItem.IDs)
			{
				num += iD.Weight;
			}
			float num2 = (float)rand.NextDouble() * num;
			float num3 = 0f;
			string text = "ITEMID_NONE";
			foreach (StartingItem iD2 in startingItem.IDs)
			{
				num3 += iD2.Weight;
				if (num2 < num3)
				{
					text = iD2.ItemID;
					break;
				}
			}
			if (!(text == "ITEMID_NONE"))
			{
				Item item = GnomanEmpire.Instance.World.AIDirector.GenerateItem(character.Position, text, startingItem.MaterialID);
				GnomanEmpire.Instance.EntityManager.SpawnEntityImmediate(item);
				if (mFactionGUID == PlayerFactionID)
				{
					GnomanEmpire.Instance.Fortress.AddItem(item);
				}
				ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(text);
				if (itemDef.EquipSlot != EquipmentType.None)
				{
					character.EquipItem(item);
				}
				else
				{
					character.PickupItem(item);
				}
			}
		}
	}

	protected virtual bool EnvoyIsOnLocation(Envoy envoy)
	{
		switch (envoy.Type)
		{
		case EnvoyType.Merchant:
			MerchantArrived(envoy);
			return false;
		case EnvoyType.Ambassador:
			return AmbassadorArrived(envoy);
		default:
			return false;
		}
	}

	protected virtual bool EnvoyHasReturned(Envoy envoy)
	{
		return true;
	}

	protected void CreateMerchantEnvoy(float additionalTime = 0f)
	{
		mEnvoys.Add(new Envoy(EnvoyType.Merchant, GnomanEmpire.Instance.Region.TotalTime() + mDistance + additionalTime, PlayerSpawnStrength(modified: false)));
		mNextSpawnTime = GnomanEmpire.Instance.RandomInRange(600f, 900f);
	}

	protected void CreateAmbassadorEnvoy(float additionalTime = 0f)
	{
		mEnvoys.Add(new Envoy(EnvoyType.Ambassador, GnomanEmpire.Instance.Region.TotalTime() + mDistance + additionalTime, PlayerSpawnStrength(modified: false)));
		mNextSpawnTime = GnomanEmpire.Instance.RandomInRange(600f, 900f);
	}

	public bool IsAmbassadorEnRoute()
	{
		foreach (Envoy mEnvoy in mEnvoys)
		{
			if (mEnvoy.Type == EnvoyType.Ambassador)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsAmbassadorDismissed()
	{
		foreach (Envoy mEnvoy in mEnvoys)
		{
			if (mEnvoy.Type == EnvoyType.Ambassador)
			{
				if (mEnvoy.State == EnvoyState.Returning)
				{
					return true;
				}
				return false;
			}
		}
		return false;
	}

	public void HostAmbassador()
	{
		if (mAmbassador == null)
		{
			CreateAmbassadorEnvoy();
			CreateMerchantEnvoy(GnomanEmpire.Instance.RandomInRange(0.1f, 1f));
		}
	}

	public bool CanSendMerchant()
	{
		if (mMarketGoods.YourOfferAmount < mMerchantGoods.OfferAmount)
		{
			return false;
		}
		return mMarketGoods.CanTrade();
	}

	public void CancelSendingMerchant()
	{
		mPlayerEnvoy = null;
		mMarketGoods.CancelTrade();
		mMerchantGoods.CancelTrade();
	}

	public void GenerateGoods()
	{
		mMarketGoods = null;
		mMerchantGoods = null;
		SquadDef squadDef = null;
		float num = PlayerSpawnStrength(modified: false);
		List<SquadDef> list = (from squad in mFactionDef.Squads
			where squad.Type == SquadType.Merchant
			orderby squad.BaseCombatValue descending
			select squad).ToList();
		if (list.Count == 0)
		{
			mMarketGoods = new MarketStallGoods();
			mMerchantGoods = new MerchantGoods(new TradeGood[0], new TradeModifier[0]);
			return;
		}
		foreach (SquadDef item in list)
		{
			if (item.BaseCombatValue < num)
			{
				squadDef = item;
				break;
			}
		}
		if (squadDef == null)
		{
			squadDef = list[list.Count - 1];
		}
		Random rand = GnomanEmpire.Instance.Rand;
		RaceClassDef raceClassDef = squadDef.Classes[rand.Next(0, squadDef.Classes.Count)];
		mMarketGoods = new MarketStallGoods();
		mMerchantGoods = new MerchantGoods(raceClassDef.TradeGoods, raceClassDef.TradeModifiers);
	}

	public virtual void GiveTribute(float amount)
	{
	}

	public virtual void Threaten(float amount)
	{
	}

	public virtual bool StealingItem(Character character)
	{
		return true;
	}

	public Vector3 EnvoyExitPos(Character character)
	{
		foreach (Envoy mEnvoy in mEnvoys)
		{
			if (mEnvoy.ContainsMember(character.ID))
			{
				return mEnvoy.ExitPos;
			}
		}
		return new Vector3(-1f);
	}

	private bool AmbassadorArrived(Envoy envoy)
	{
		NotificationManager notificationManager = GnomanEmpire.Instance.World.NotificationManager;
		if (!IsSafeToArrive())
		{
			envoy.StallArrival(1f);
			return false;
		}
		Region region = GnomanEmpire.Instance.Region;
		Ambassador ambassador = SpawnAmbassador(envoy);
		if (ambassador == null)
		{
			return false;
		}
		mAmbassador = ambassador;
		notificationManager.AddNotification($"The ambassador of {Name} has arrived.", ambassador.Position);
		if (GnomanEmpire.Instance.Settings.PauseOnMerchants)
		{
			GnomanEmpire.Instance.World.Paused.Value = true;
			GnomanEmpire.Instance.Camera.MoveTo(ambassador.Position);
		}
		return true;
	}

	private bool IsSafeToArrive()
	{
		Faction playerFaction = GnomanEmpire.Instance.World.AIDirector.PlayerFaction;
		foreach (KeyValuePair<uint, Faction> faction in GnomanEmpire.Instance.World.AIDirector.Factions)
		{
			if (faction.Value.FactionDef.Type == FactionType.Wild || faction.Value.FactionDef.Type == FactionType.Subteranean || faction.Value.FactionDef.Type == FactionType.Undead || faction.Value.FactionDef.Type == FactionType.Beetle || !playerFaction.IsHostile(faction.Key))
			{
				continue;
			}
			foreach (KeyValuePair<uint, Character> member in faction.Value.Members)
			{
				if (!member.Value.IsOffMap)
				{
					return false;
				}
			}
		}
		return true;
	}

	private void MerchantArrived(Envoy envoy)
	{
		NotificationManager notificationManager = GnomanEmpire.Instance.World.NotificationManager;
		if (!IsSafeToArrive())
		{
			envoy.StallArrival(1f);
			return;
		}
		Region region = GnomanEmpire.Instance.Region;
		Character character = SetupAndSpawnMerchant(envoy);
		if (character != null)
		{
			envoy.AddMember(character.ID);
			notificationManager.AddNotification($"A merchant from {Name} has arrived.", character.Position);
			if (GnomanEmpire.Instance.Settings.PauseOnMerchants)
			{
				GnomanEmpire.Instance.World.Paused.Value = true;
				GnomanEmpire.Instance.Camera.MoveTo(character.Position);
			}
		}
	}

	private Character SetupAndSpawnMerchant(Envoy envoy)
	{
		List<MarketStall> list = new List<MarketStall>();
		List<Workshop> workshops = GnomanEmpire.Instance.Fortress.Workshops;
		foreach (Workshop item in workshops)
		{
			if (item is MarketStall { Merchant: null } marketStall)
			{
				list.Add(marketStall);
			}
		}
		if (list.Count == 0)
		{
			return SpawnMerchant(null, envoy);
		}
		Random rand = GnomanEmpire.Instance.Rand;
		return SpawnMerchant(list[rand.Next(list.Count)], envoy);
	}

	public Ambassador SpawnAmbassador(Envoy envoy)
	{
		SquadDef squadDef = null;
		List<SquadDef> list = (from squad in mFactionDef.Squads
			where squad.Type == SquadType.Ambassador
			orderby squad.BaseCombatValue descending
			select squad).ToList();
		if (list.Count == 0)
		{
			envoy.Return(mDistance);
			return null;
		}
		squadDef = list[list.Count - 1];
		Random rand = GnomanEmpire.Instance.Rand;
		Vector3 vector = FindRegionEntryPosition();
		if (vector == -Vector3.One)
		{
			envoy.Return(mDistance);
			NotificationManager notificationManager = GnomanEmpire.Instance.World.NotificationManager;
			notificationManager.AddNotification($"The ambassador of {Name} couldn't find {GnomanEmpire.Instance.World.AIDirector.PlayerFaction.Name}.");
			return null;
		}
		Ambassador ambassador = new Ambassador(vector, squadDef.Classes[rand.Next(0, squadDef.Classes.Count)], mFactionGUID);
		ambassador.SetBehavior(BehaviorType.Ambassador);
		ambassador.History.SetName(GnomanEmpire.Instance.GameDefs.LanguageSettings.RandomPersonName(ambassador.RaceDef.LanguageID, ambassador.History.Gender));
		Profession profession = new Profession(ambassador.RaceClassDef.Name);
		ambassador.Mind.Profession = profession;
		GnomanEmpire.Instance.EntityManager.SpawnEntity(ambassador);
		return ambassador;
	}

	public Character SpawnMerchant(MarketStall marketStall, Envoy envoy)
	{
		SquadDef squadDef = null;
		List<SquadDef> list = (from squad in mFactionDef.Squads
			where squad.Type == SquadType.Merchant
			orderby squad.BaseCombatValue descending
			select squad).ToList();
		foreach (SquadDef item in list)
		{
			if (item.BaseCombatValue < envoy.Strength)
			{
				squadDef = item;
				break;
			}
		}
		if (squadDef == null)
		{
			squadDef = list[list.Count - 1];
		}
		Random rand = GnomanEmpire.Instance.Rand;
		Vector3 vector = FindRegionEntryPosition();
		if (vector == -Vector3.One)
		{
			envoy.Return(mDistance);
			NotificationManager notificationManager = GnomanEmpire.Instance.World.NotificationManager;
			notificationManager.AddNotification($"A merchant from {Name} couldn't find {GnomanEmpire.Instance.World.AIDirector.PlayerFaction.Name}.");
			return null;
		}
		Merchant merchant = new Merchant(vector, squadDef.Classes[rand.Next(0, squadDef.Classes.Count)], mFactionGUID);
		merchant.SetBehavior(BehaviorType.GenericCharacter);
		merchant.SetMarketStall(marketStall);
		Profession profession = new Profession(merchant.RaceClassDef.Name);
		merchant.Mind.Profession = profession;
		GnomanEmpire.Instance.EntityManager.SpawnEntity(merchant);
		return merchant;
	}

	public virtual Golem SpawnGolem(Vector3 pos, RaceClassDef raceClassDef, List<Item> parts, BehaviorType behaviorType = BehaviorType.GenericCharacter)
	{
		Random rand = GnomanEmpire.Instance.Rand;
		Golem golem = new Golem(pos, parts, raceClassDef, mFactionGUID);
		if (mFactionGUID == PlayerFactionID)
		{
			golem.SetBehavior(BehaviorType.PlayerCharacter);
		}
		else
		{
			golem.SetBehavior(behaviorType);
		}
		Profession profession = new Profession(raceClassDef.Name);
		foreach (StartingSkillDef skill in raceClassDef.Skills)
		{
			profession.AllowedSkills.AddSkill(skill.Skill);
		}
		golem.Mind.Profession = profession;
		GenerateStartingItems(golem);
		GnomanEmpire.Instance.EntityManager.SpawnEntityImmediate(golem);
		return golem;
	}

	public Golem ConvertCharacterToGolem(Character character)
	{
		string text = character.TemplateMaterialIDs[0];
		string text2 = "ITEMID_NONE";
		text2 = ((!(text == Material.Dirt.ToString()) && !(text == Material.Clay.ToString())) ? ItemID.RawStone.ToString() : ItemID.RawSoil.ToString());
		AIDirector aIDirector = GnomanEmpire.Instance.World.AIDirector;
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		BodyDef bodyDef = gameDefs.BodyDef(gameDefs.RaceDef(RaceID.Golem.ToString()).BodyID);
		uint num = bodyDef.MainBody.RecursivePartsQuantity();
		List<Item> list = new List<Item>();
		for (uint num2 = 0u; num2 < num; num2++)
		{
			Item item = aIDirector.GenerateItem(character.Position, text2, text);
			entityManager.SpawnEntityImmediate(item);
			list.Add(item);
		}
		string[] templateMaterialIDs = new string[1] { list[0].MaterialID };
		RaceClassDef raceClassDef = mFactionDef.Squads[0].Classes[0];
		raceClassDef.TemplateMaterialIDs = templateMaterialIDs;
		Golem golem = SpawnGolem(character.Position, raceClassDef, list);
		GnomanEmpire.Instance.World.NotificationManager.UpdateHistoryReferences(character.History, golem.History);
		golem.History.ConvertHistory(character.History);
		golem.History.SetRaceClassDef(mFactionDef.Squads[0].Classes[0]);
		return golem;
	}

	public Automaton SpawnAutomaton(Vector3 position, Item automatonItem)
	{
		List<SquadDef> list = mFactionDef.Squads.Where((SquadDef squad) => squad.Type == SquadType.Automaton).ToList();
		RaceClassDef raceClassDef = list[0].Classes[0];
		automatonItem.History.FillTemplateMaterials(out var templateMaterialIDs);
		RaceClassDef raceClassDef2 = raceClassDef;
		raceClassDef2.TemplateMaterialIDs = templateMaterialIDs;
		Automaton automaton = new Automaton(position, automatonItem, raceClassDef2, mFactionGUID);
		automaton.History.SetRaceClassDef(raceClassDef);
		automaton.SetBehavior(BehaviorType.Automaton);
		Profession profession = new Profession(raceClassDef.Name);
		foreach (StartingSkillDef skill in raceClassDef.Skills)
		{
			profession.AllowedSkills.AddSkill(skill.Skill);
		}
		automaton.Mind.Profession = profession;
		string coreItemID = GnomanEmpire.Instance.GameDefs.AutomatonSettings.CoreItemID;
		foreach (Item component in automatonItem.History.Components)
		{
			if (component.ItemID != coreItemID)
			{
				continue;
			}
			if (component is AutomatonCore)
			{
				AutomatonCore automatonCore = component as AutomatonCore;
				automaton.History = mDeceasedMembers[automatonCore.AutomatonID];
				automaton.History.Ressurrect();
				automaton.Mind = automatonCore.AutomatonMind;
				automaton.Mind.SetCharacter(automaton);
				mDeceasedMembers.Remove(automatonCore.AutomatonID);
			}
			break;
		}
		GnomanEmpire.Instance.EntityManager.SpawnEntityImmediate(automaton);
		return automaton;
	}

	private void InitializeRelations()
	{
		switch (mFactionDef.Type)
		{
		case FactionType.FriendlyCiv:
			GnomanEmpire.Instance.World.AIDirector.PlayerFaction.SetFactionRelation(mFactionGUID, 1f);
			SetFactionRelation(PlayerFactionID, 1f);
			break;
		case FactionType.EnemyCiv:
		case FactionType.EnemySmall:
			GnomanEmpire.Instance.World.AIDirector.PlayerFaction.SetFactionRelation(mFactionGUID, -1f);
			SetFactionRelation(PlayerFactionID, -1f);
			break;
		}
	}

	protected virtual float SpawnStrength()
	{
		if (mFactionDef.Type == FactionType.PlayerCiv)
		{
			return PlayerSpawnStrength();
		}
		if (mFactionDef.Type == FactionType.Neutral)
		{
			if (mMembers.Count < 15)
			{
				return 1f;
			}
			return 0f;
		}
		float num = EnemySpawnStrength();
		foreach (KeyValuePair<uint, Character> mMember in mMembers)
		{
			num -= mMember.Value.RaceClassDef.BaseCombatValue;
		}
		return num;
	}

	public static float PlayerSpawnStrength(bool modified = true, bool applyVariance = true)
	{
		Fortress fortress = GnomanEmpire.Instance.Fortress;
		float num = (float)fortress.TotalWealth + ((fortress.RoomManager.GreatHall != null) ? ((float)fortress.RoomManager.GreatHall.TotalWorth()) : 0f);
		float num2 = 1.1683f * (float)Math.Pow(num, 0.7286700010299683);
		float num3 = num / (589.2562f + num2) + 9.13509f;
		if (applyVariance)
		{
			num3 = GnomanEmpire.Instance.RandomInRange(num3 * 0.9f, num3 * 1.1f);
		}
		if (modified)
		{
			AIDirector aIDirector = GnomanEmpire.Instance.World.AIDirector;
			num3 -= (float)aIDirector.PlayerFaction.Members.Count;
			if (aIDirector.PlayerFaction.PopulationCap != 0 && (float)aIDirector.PlayerFaction.Members.Count + Math.Max(num3, 0f) > (float)aIDirector.PlayerFaction.PopulationCap)
			{
				num3 = aIDirector.PlayerFaction.PopulationCap - aIDirector.PlayerFaction.Members.Count;
			}
		}
		return num3;
	}

	protected static float EnemySpawnStrength()
	{
		Fortress fortress = GnomanEmpire.Instance.Fortress;
		float num = fortress.TotalWealth;
		float num2 = 49.6032f * num;
		float num3 = 1.3017E-05f * num;
		float num4 = 8.6662f;
		return num2 / (116788.27f + num) + num3 + num4;
	}

	private void SpawnGnomads()
	{
		Vector3 vector = FindRegionEntryPosition();
		if (vector == -Vector3.One)
		{
			return;
		}
		float num = SpawnStrength();
		int num2 = Math.Max((int)num, 0);
		StringBuilder stringBuilder = new StringBuilder();
		if (num2 == 1)
		{
			stringBuilder.AppendFormat("{0} gnomad has arrived.", num2);
		}
		else
		{
			stringBuilder.AppendFormat("{0} gnomads have arrived.", num2);
		}
		GnomanEmpire.Instance.World.NotificationManager.AddNotification(stringBuilder.ToString(), vector);
		if (num2 > 0 && GnomanEmpire.Instance.Settings.PauseOnGnomads)
		{
			GnomanEmpire.Instance.World.Paused.Value = true;
			GnomanEmpire.Instance.Camera.MoveTo(vector);
		}
		mReadyToSpawn = false;
		List<SquadDef> list = (from squad in mFactionDef.Squads
			where squad.Type == SquadType.Attack
			orderby squad.BaseCombatValue descending
			select squad).ToList();
		int i = 0;
		int guard = 0;
		while (num2 > 0)
		{
			if (++guard > 4096)
			{
				FreezeWatchdog.BoundHit("Faction.SpawnGnomads", guard, "num2=" + num2);
				break;
			}
			for (; i < list.Count && (float)num2 < list[i].BaseCombatValue; i++)
			{
			}
			if (i >= list.Count)
			{
				break;
			}
			SquadDef squadDef = list[i];
			if (squadDef.Classes == null || squadDef.Classes.Count == 0)
			{
				i++;
				continue;
			}
			RaceClassDef raceClassDef = squadDef.Classes[GnomanEmpire.Instance.Rand.Next(squadDef.Classes.Count)];
			if (!(raceClassDef.BaseCombatValue > 0f))
			{
				FreezeWatchdog.Write($"[loop] Faction.SpawnGnomads zero combat value race={raceClassDef.RaceID}");
				break;
			}
			num2 -= Math.Max(1, (int)raceClassDef.BaseCombatValue);
			SpawnMember(vector, raceClassDef);
		}
	}

	protected List<Character> SpawnFromList(Vector3 pos, int count, List<SquadDef> squads, BehaviorType behaviorType = BehaviorType.GenericCharacter)
	{
		if (squads.Count == 0)
		{
			return new List<Character>();
		}
		List<Character> list = new List<Character>();
		for (int i = 0; i < count; i++)
		{
			SquadDef squadDef = squads[GnomanEmpire.Instance.Rand.Next(squads.Count)];
			if (squadDef.AllClasses)
			{
				foreach (RaceClassDef @class in squadDef.Classes)
				{
					list.Add(SpawnMember(pos, @class, behaviorType));
				}
			}
			else
			{
				RaceClassDef current = squadDef.Classes[GnomanEmpire.Instance.Rand.Next(squadDef.Classes.Count)];
				list.Add(SpawnMember(pos, current, behaviorType));
			}
		}
		return list;
	}

	private void SpawnMembers()
	{
		Vector3 vector = FindRegionEntryPosition();
		if (vector == -Vector3.One)
		{
			return;
		}
		float num = SpawnStrength();
		if ((mFactionDef.Type == FactionType.EnemyCiv || mFactionDef.Type == FactionType.EnemySmall) && mMembers.Count == 0 && num > 0f)
		{
			GnomanEmpire.Instance.AudioManager.PlaySong("danger");
		}
		mNextSpawnTime = GnomanEmpire.Instance.RandomInRange(600f, 1800f);
		mReadyToSpawn = false;
		List<SquadDef> list = mFactionDef.Squads.OrderByDescending((SquadDef squad) => squad.BaseCombatValue).ToList();
		int i = 0;
		int guard = 0;
		while (num > 0f)
		{
			if (++guard > 4096)
			{
				FreezeWatchdog.BoundHit("Faction.SpawnMembers", guard, "num=" + num);
				break;
			}
			for (; i < list.Count && num < list[i].BaseCombatValue; i++)
			{
			}
			if (i >= list.Count)
			{
				break;
			}
			SquadDef squadDef = list[i];
			if (squadDef.Classes == null || squadDef.Classes.Count == 0)
			{
				i++;
				continue;
			}
			if (!(squadDef.BaseCombatValue > 0f))
			{
				FreezeWatchdog.Write("[loop] Faction.SpawnMembers zero combat value squad");
				break;
			}
			num -= squadDef.BaseCombatValue;
			if (squadDef.AllClasses)
			{
				foreach (RaceClassDef @class in squadDef.Classes)
				{
					SpawnMember(vector, @class);
				}
			}
			else
			{
				SpawnMember(vector, squadDef.Classes[GnomanEmpire.Instance.Rand.Next(squadDef.Classes.Count)]);
			}
		}
		if (mFactionDef.Type != FactionType.Wild && IsHostile(PlayerFactionID))
		{
			AttackPlayer();
		}
	}

	protected bool AttackPlayer()
	{
		if (mMembers.Count == 0)
		{
			return false;
		}
		Faction playerFaction = GnomanEmpire.Instance.World.AIDirector.PlayerFaction;
		Character value = mMembers.First().Value;
		foreach (KeyValuePair<uint, Character> member in playerFaction.Members)
		{
			if (!value.PathTo(member.Value.Position, adjacent: true))
			{
				continue;
			}
			foreach (KeyValuePair<uint, Character> mMember in mMembers)
			{
				if (mMember.Key != value.ID)
				{
					mMember.Value.PathTo(member.Value.Position, adjacent: true);
				}
			}
			return true;
		}
		return false;
	}

	protected bool CanReachPlayer(Vector3 pos)
	{
		Faction playerFaction = GnomanEmpire.Instance.World.AIDirector.PlayerFaction;
		if (playerFaction.Members.Count == 0)
		{
			return false;
		}
		foreach (KeyValuePair<uint, Character> member in playerFaction.Members)
		{
			if (member.Value.CanReach(pos, adjacent: false))
			{
				return true;
			}
		}
		return false;
	}

	public Vector3 FindRegionEntryPosition()
	{
		Map map = GnomanEmpire.Instance.Map;
		MapCell mapCell = null;
		Vector2 pos = new Vector2(0f, 0f);
		Vector3 vector = -Vector3.One;
		int num = 50;
		while (num-- > 0)
		{
			switch (GnomanEmpire.Instance.Rand.Next(4))
			{
			case 0:
				pos.X = 0f;
				pos.Y = GnomanEmpire.Instance.Rand.Next(map.MapHeight);
				break;
			case 1:
				pos.X = map.MapWidth - 1;
				pos.Y = GnomanEmpire.Instance.Rand.Next(map.MapHeight);
				break;
			case 2:
				pos.X = GnomanEmpire.Instance.Rand.Next(map.MapWidth);
				pos.Y = 0f;
				break;
			case 3:
				pos.X = GnomanEmpire.Instance.Rand.Next(map.MapWidth);
				pos.Y = map.MapHeight - 1;
				break;
			}
			vector = FindGroundPos(pos);
			mapCell = map.GetCell(vector);
			if (mapCell != null && !mapCell.WillSuffocate() && map.IsWalkable(vector))
			{
				return vector;
			}
		}
		for (int i = 0; i < map.MapWidth; i++)
		{
			pos.X = i;
			pos.Y = 0f;
			vector = FindGroundPos(pos);
			mapCell = map.GetCell(vector);
			if (mapCell != null && !mapCell.WillSuffocate() && map.IsWalkable(vector))
			{
				return vector;
			}
			pos.Y = map.MapHeight - 1;
			vector = FindGroundPos(pos);
			mapCell = map.GetCell(vector);
			if (mapCell != null && !mapCell.WillSuffocate() && map.IsWalkable(vector))
			{
				return vector;
			}
		}
		for (int j = 1; j < map.MapHeight - 1; j++)
		{
			pos.X = 0f;
			pos.Y = j;
			vector = FindGroundPos(pos);
			mapCell = map.GetCell(vector);
			if (mapCell != null && !mapCell.WillSuffocate() && map.IsWalkable(vector))
			{
				return vector;
			}
			pos.X = map.MapWidth - 1;
			vector = FindGroundPos(pos);
			mapCell = map.GetCell(vector);
			if (mapCell != null && !mapCell.WillSuffocate() && map.IsWalkable(vector))
			{
				return vector;
			}
		}
		return -Vector3.One;
	}

	public Vector3 FindRegionExitPosition(Character character)
	{
		Map map = GnomanEmpire.Instance.Map;
		MapCell mapCell = null;
		Vector2 pos = new Vector2(0f, 0f);
		Vector3 vector = -Vector3.One;
		int num = 50;
		while (num-- > 0)
		{
			switch (GnomanEmpire.Instance.Rand.Next(4))
			{
			case 0:
				pos.X = 0f;
				pos.Y = GnomanEmpire.Instance.Rand.Next(map.MapHeight);
				break;
			case 1:
				pos.X = map.MapWidth - 1;
				pos.Y = GnomanEmpire.Instance.Rand.Next(map.MapHeight);
				break;
			case 2:
				pos.X = GnomanEmpire.Instance.Rand.Next(map.MapWidth);
				pos.Y = 0f;
				break;
			case 3:
				pos.X = GnomanEmpire.Instance.Rand.Next(map.MapWidth);
				pos.Y = map.MapHeight - 1;
				break;
			}
			vector = FindGroundPos(pos);
			mapCell = map.GetCell(vector);
			if (mapCell != null && !mapCell.WillSuffocate() && map.IsWalkable(vector) && character.CanReach(vector, adjacent: false))
			{
				return vector;
			}
		}
		for (int i = 0; i < map.MapWidth; i++)
		{
			pos.X = i;
			pos.Y = 0f;
			vector = FindGroundPos(pos);
			mapCell = map.GetCell(vector);
			if (mapCell != null && !mapCell.WillSuffocate() && map.IsWalkable(vector) && character.CanReach(vector, adjacent: false))
			{
				return vector;
			}
			pos.Y = map.MapHeight - 1;
			vector = FindGroundPos(pos);
			mapCell = map.GetCell(vector);
			if (mapCell != null && !mapCell.WillSuffocate() && map.IsWalkable(vector) && character.CanReach(vector, adjacent: false))
			{
				return vector;
			}
		}
		for (int j = 1; j < map.MapHeight - 1; j++)
		{
			pos.X = 0f;
			pos.Y = j;
			vector = FindGroundPos(pos);
			mapCell = map.GetCell(vector);
			if (mapCell != null && !mapCell.WillSuffocate() && map.IsWalkable(vector) && character.CanReach(vector, adjacent: false))
			{
				return vector;
			}
			pos.X = map.MapWidth - 1;
			vector = FindGroundPos(pos);
			mapCell = map.GetCell(vector);
			if (mapCell != null && !mapCell.WillSuffocate() && map.IsWalkable(vector) && character.CanReach(vector, adjacent: false))
			{
				return vector;
			}
		}
		return -Vector3.One;
	}

	private void SpawnSubteraneanEnemies()
	{
		TryToSpawnUnderground();
		SpawnGolems();
	}

	private void TryToSpawnUnderground()
	{
		Random rand = GnomanEmpire.Instance.Rand;
		Dictionary<uint, Character> members = GnomanEmpire.Instance.World.AIDirector.PlayerFaction.Members;
		if (members.Values.Count == 0)
		{
			mReadyToSpawn = false;
			return;
		}
		Character character = members.Values.ToList()[rand.Next(members.Values.Count)];
		Vector3 vector = new Vector3(rand.Next(6, 17), rand.Next(6, 17), rand.Next(-1, 2));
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
		if (cell == null || pos.Z <= 32f || !GnomanEmpire.Instance.World.AIDirector.CanSpawnUnderground(pos) || cell.Outside || cell.AreEnemiesVisible() || !map.IsWalkable(pos) || !CanReachPlayer(pos) || cell.HasEmbeddedFloor() || cell.HasEmbeddedWall())
		{
			mNextSpawnTime = 0.5f;
			return;
		}
		DifficultySetting difficultySettings = GnomanEmpire.Instance.World.DifficultySettings;
		mNextSpawnTime = 60f / difficultySettings.AttackRate;
		mReadyToSpawn = false;
		float num = (difficultySettings.EnemyStrength * pos.Z - 32f) / 96f * 60f + 4f;
		List<SquadDef> list = (from squad in mFactionDef.Squads
			where squad.Type == SquadType.Attack
			orderby squad.BaseCombatValue descending
			select squad).ToList();
		int i = 0;
		int guard = 0;
		while (num > 0f)
		{
			if (++guard > 4096)
			{
				FreezeWatchdog.BoundHit("Faction.SpawnUnderground", guard, "num=" + num);
				break;
			}
			for (; i < list.Count && num < list[i].BaseCombatValue; i++)
			{
			}
			if (i >= list.Count)
			{
				break;
			}
			bool flag = true;
			SquadDef squadDef = list[i];
			if (squadDef.Classes == null || squadDef.Classes.Count == 0)
			{
				i++;
				continue;
			}
			foreach (RaceClassDef @class in squadDef.Classes)
			{
				if (!difficultySettings.IsRaceAllowed(@class.RaceID))
				{
					flag = false;
					break;
				}
			}
			if (!flag)
			{
				i++;
				continue;
			}
			if (!(squadDef.BaseCombatValue > 0f))
			{
				FreezeWatchdog.Write("[loop] Faction.SpawnUnderground zero combat value squad");
				break;
			}
			num -= squadDef.BaseCombatValue;
			if (squadDef.AllClasses)
			{
				foreach (RaceClassDef class2 in squadDef.Classes)
				{
					if (difficultySettings.IsRaceAllowed(class2.RaceID))
					{
						SpawnMember(pos, class2);
					}
				}
			}
			else
			{
				SpawnMember(pos, squadDef.Classes[GnomanEmpire.Instance.Rand.Next(squadDef.Classes.Count)]);
			}
		}
		if (IsHostile(PlayerFactionID))
		{
			AttackPlayer();
		}
	}

	private void SpawnGolems()
	{
		Dictionary<uint, Character> members = GnomanEmpire.Instance.World.AIDirector.PlayerFaction.Members;
		if (members.Values.Count == 0)
		{
			mReadyToSpawn = false;
			return;
		}
		mNextSpawnTime = GnomanEmpire.Instance.RandomInRange(300f, 1200f);
		Random rand = GnomanEmpire.Instance.Rand;
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		StockManager stockManager = GnomanEmpire.Instance.Region.Fortress.StockManager;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		DifficultySetting difficultySettings = GnomanEmpire.Instance.World.DifficultySettings;
		List<RaceClassDef> list = new List<RaceClassDef>();
		List<SquadDef> list2 = FactionDef.Squads.Where((SquadDef squad) => squad.Type == SquadType.Golem).ToList();
		foreach (SquadDef item2 in list2)
		{
			foreach (RaceClassDef @class in item2.Classes)
			{
				if (difficultySettings.IsRaceAllowed(@class.RaceID))
				{
					list.Add(@class);
				}
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		GolemSettings golemSettings = gameDefs.GolemSettings;
		List<GolemSpawnDef> golemSpawnDefs = golemSettings.GolemSpawnDefs;
		foreach (GolemSpawnDef item3 in golemSpawnDefs)
		{
			Dictionary<string, List<Item>> dictionary = stockManager.UnstockedItemsByItemID(item3.ItemID);
			if (dictionary == null)
			{
				continue;
			}
			foreach (KeyValuePair<string, List<Item>> item4 in dictionary)
			{
				if (item4.Value.Count < item3.Amount)
				{
					continue;
				}
				float num = GolemSpawnChance((int)((float)item4.Value.Count * 1000f / (float)item3.Amount));
				int golemGuard = 0;
				while (rand.NextDouble() < (double)num && item4.Value.Count > item3.Amount)
				{
					if (++golemGuard > 4096)
					{
						FreezeWatchdog.BoundHit("Faction.SpawnGolems", golemGuard, "item=" + item3.ItemID);
						break;
					}
					Item item = item4.Value[rand.Next(item4.Value.Count)];
					RaceClassDef current2 = list[rand.Next(list.Count)];
					BodyDef bodyDef = gameDefs.BodyDef(gameDefs.RaceDef(current2.RaceID).BodyID);
					uint num2 = bodyDef.MainBody.RecursivePartsQuantity();
					List<Item> list3 = stockManager.FindClosestItems(item.Position, item3.ItemID, num2, item4.Key, ItemQuality.Poor, atLeastQuality: true, prioritizeQuality: false, prioritizeValue: false, unstocked: true);
					if (list3.Count < num2)
					{
						break;
					}
					string[] templateMaterialIDs = new string[1] { item4.Key };
					RaceClassDef raceClassDef = current2;
					raceClassDef.TemplateMaterialIDs = templateMaterialIDs;
					Golem golem = SpawnGolem(item.Position, raceClassDef, list3);
					golem.History.SetRaceClassDef(current2);
					num = GolemSpawnChance((int)((float)item4.Value.Count * 1000f / (float)item3.Amount));
				}
			}
		}
	}

	protected float GolemSpawnChance(int itemCount)
	{
		float num = -1.385438f;
		float num2 = -5.1718E-05f * (float)itemCount;
		float num3 = 0.948399f;
		return num * (float)Math.Pow(itemCount, num2) + num3;
	}

	protected Vector3 FindGroundPos(Vector2 pos)
	{
		Map map = GnomanEmpire.Instance.Map;
		Vector3 vector = new Vector3(pos.X, pos.Y, 0f);
		MapCell cell = map.GetCell(vector);
		int maxSteps = map.mMapDepth + 8;
		int guard = 0;
		while (cell != null && !cell.HasFloor())
		{
			if (++guard > maxSteps)
			{
				FreezeWatchdog.BoundHit("Faction.FindGroundPos", guard, "pos=" + pos);
				break;
			}
			vector.Z += 1f;
			cell = map.GetCell(vector);
		}
		return vector;
	}

	public void AddMember(Character character)
	{
		mMembers.Add(character.ID, character);
		if (mMembers.Count > mHighestPopulation)
		{
			mHighestPopulation = mMembers.Count;
		}
	}

	public void RemoveMember(uint id)
	{
		mMembers.Remove(id);
	}

	public virtual void MemberDied(Character character)
	{
		Military military = GnomanEmpire.Instance.Fortress.Military;
		military.RemoveAttackTarget(character);
		RemoveMember(character.ID);
		mDeceasedMembers.Add(character.ID, character.History);
		character.History.Died();
		if (mAmbassador == character)
		{
			mAmbassador = null;
			GnomanEmpire.Instance.World.NotificationManager.AddNotification($"The ambassador of {Name} has died.");
		}
		foreach (Envoy mEnvoy in mEnvoys)
		{
			if (mEnvoy.MemberDied(character.ID))
			{
				mEnvoy.Return(mDistance);
				break;
			}
		}
		if (mFactionDef.Type == FactionType.EnemyCiv || mFactionDef.Type == FactionType.EnemySmall)
		{
			if (mMembers.Count == 0)
			{
				GnomanEmpire.Instance.AudioManager.FadeOutSong("danger", 10f);
			}
		}
		else if (mFactionGUID == PlayerFactionID && !HasLivingMembersOnMap())
		{
			GnomanEmpire.Instance.GameOver();
		}
	}

	private bool HasLivingMembersOnMap()
	{
		if (mMembers.Count == 0)
		{
			return false;
		}
		foreach (KeyValuePair<uint, Character> mMember in mMembers)
		{
			if (!mMember.Value.IsOffMap)
			{
				return true;
			}
		}
		return false;
	}

	public virtual void MemberLeftRegion(Character character)
	{
		Military military = GnomanEmpire.Instance.Fortress.Military;
		military.RemoveAttackTarget(character);
		RemoveMember(character.ID);
		if (mAmbassador == character)
		{
			mAmbassador = null;
			mEnvoys.Add(new Envoy(EnvoyType.Ambassador, GnomanEmpire.Instance.Region.TotalTime() + mDistance, 0f, EnvoyState.Returning));
			GnomanEmpire.Instance.World.NotificationManager.AddNotification($"The ambassador of {Name} has left.");
		}
		foreach (Envoy mEnvoy in mEnvoys)
		{
			if (mEnvoy.MemberReturning(character.ID))
			{
				mEnvoy.Return(mDistance);
				break;
			}
		}
	}

	public float FactionRelation(uint factionID)
	{
		if (mFactionRelations.TryGetValue(factionID, out var value))
		{
			return value;
		}
		return 0f;
	}

	public string FactionRelationString(uint factionID)
	{
		if (mFactionRelations.TryGetValue(factionID, out var value))
		{
			if (value > 0.5f)
			{
				return "Friendly";
			}
			if (value < 0f)
			{
				return "Hostile";
			}
			return "Neutral";
		}
		return "Unkown";
	}

	public void SetFactionRelation(uint factionID, float relation)
	{
		mFactionRelations[factionID] = relation;
	}

	public bool IsHostile(uint factionID)
	{
		if (mFactionDef.Type == FactionType.Wild)
		{
			return true;
		}
		if (mFactionGUID == factionID)
		{
			return false;
		}
		Faction faction = GnomanEmpire.Instance.World.AIDirector.Faction(factionID);
		if (faction.mFactionDef.Type == FactionType.Wild)
		{
			return true;
		}
		return FactionRelation(factionID) < 0f;
	}

	public bool IsKingdom()
	{
		return mFactionDef.Type == FactionType.PlayerCiv || mFactionDef.Type == FactionType.EnemyCiv || mFactionDef.Type == FactionType.FriendlyCiv || mFactionDef.Type == FactionType.EnemySmall;
	}

	public string SubType()
	{
		if (mFactionDef.SubType != "")
		{
			return mFactionDef.SubType;
		}
		return mFactionDef.Type.ToString();
	}

	public bool IsAnyRaceAllowed()
	{
		DifficultySetting difficultySettings = GnomanEmpire.Instance.World.DifficultySettings;
		foreach (SquadDef squad in FactionDef.Squads)
		{
			foreach (RaceClassDef @class in squad.Classes)
			{
				if (difficultySettings.IsRaceAllowed(@class.RaceID))
				{
					return true;
				}
			}
		}
		return false;
	}

	public virtual void ShowDetailsUI()
	{
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new ViewFactionUI(GnomanEmpire.Instance.GuiManager.Manager, this));
	}

	private void OnDayChanged(object e, EventArgs args)
	{
		OnDayChanged();
	}

	private void OnSeasonChanged(object e, EventArgs args)
	{
		OnSeasonChanged();
	}

	private void OnDayStart(object e, EventArgs args)
	{
		OnDayStart();
	}

	private void OnNightStart(object e, EventArgs args)
	{
		OnNightStart();
	}

	protected virtual void OnDayChanged()
	{
		if (mFactionDef.Type == FactionType.Subteranean && GnomanEmpire.Instance.World.GameMode != GameMode.Peaceful)
		{
			mReadyToSpawn = true;
		}
	}

	protected virtual void OnSeasonChanged()
	{
	}

	protected virtual void OnDayStart()
	{
		if (mFactionDef.Type != FactionType.Neutral)
		{
			if (mFactionDef.Type == FactionType.PlayerCiv && GnomanEmpire.Instance.Region.DayOfSeason() == 1 && GnomanEmpire.Instance.Region.Day != 0)
			{
				mReadyToSpawn = true;
				mNextSpawnTime = GnomanEmpire.Instance.RandomInRange(10f, 60f);
			}
			else if (mFactionDef.Type != FactionType.EnemyCiv && mFactionDef.Type != FactionType.EnemySmall)
			{
			}
		}
	}

	protected virtual void OnNightStart()
	{
		if ((mFactionDef.Type == FactionType.EnemyCiv || mFactionDef.Type == FactionType.EnemySmall) && GnomanEmpire.Instance.World.GameMode == GameMode.Peaceful)
		{
		}
	}

	public static void ConvertGoblinIndices(ref int squadIndex, ref int raceClassIndex)
	{
		switch (squadIndex)
		{
		case 0:
			squadIndex = 0;
			raceClassIndex = 0;
			break;
		case 1:
			squadIndex = 1;
			raceClassIndex = 0;
			break;
		case 2:
		case 3:
		case 7:
		case 8:
			squadIndex = 2;
			raceClassIndex = 0;
			break;
		case 4:
			squadIndex = 5;
			raceClassIndex = 0;
			break;
		case 5:
		case 9:
			squadIndex = 6;
			raceClassIndex = 0;
			break;
		case 6:
		case 10:
			squadIndex = 7;
			raceClassIndex = 0;
			break;
		case 11:
		case 12:
			squadIndex = 3;
			raceClassIndex = 0;
			break;
		case 13:
			squadIndex = 4;
			raceClassIndex = 0;
			break;
		case 14:
			squadIndex = 8;
			raceClassIndex = 0;
			break;
		}
	}

	public static void ConvertBeetleIndices(ref int squadIndex, ref int raceClassIndex)
	{
		if (raceClassIndex == 1)
		{
			squadIndex = 1;
			raceClassIndex = 0;
		}
	}

	public static void ConvertSubteraneanIndices(ref int squadIndex, ref int raceClassIndex)
	{
		if (squadIndex == 0 || squadIndex == 1)
		{
			squadIndex = 0;
			raceClassIndex = 0;
		}
	}
}
