using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Game.Common;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class Fortress
{
	private JobBoard mJobBoard;

	private List<Profession> mProfessions;

	private StockManager mStockManager;

	private FarmManager mFarmManager;

	private GroveManager mGroveManager;

	private PastureManager mPastureManager;

	private RoomManager mRoomManager;

	private BlueprintManager mBlueprintManager;

	private Military mMilitary;

	private HistoryManager mHistoryManager;

	private List<Workshop> mWorkshops;

	private List<MechanicalSystem> mMechanicalSystems;

	private Dictionary<ItemEffectType, List<GameEntity>> mEntsWithEffects;

	private uint mStockWealth;

	private uint mConstructionWealth;

	private GameProperty<bool> mLockDown;

	public JobBoard JobBoard
	{
		get
		{
			return mJobBoard;
		}
		set
		{
			mJobBoard = value;
		}
	}

	public List<Profession> Professions => mProfessions;

	public StockManager StockManager
	{
		get
		{
			return mStockManager;
		}
		set
		{
			mStockManager = value;
		}
	}

	public FarmManager FarmManager
	{
		get
		{
			return mFarmManager;
		}
		set
		{
			mFarmManager = value;
		}
	}

	public GroveManager GroveManager
	{
		get
		{
			return mGroveManager;
		}
		set
		{
			mGroveManager = value;
		}
	}

	public PastureManager PastureManager
	{
		get
		{
			return mPastureManager;
		}
		set
		{
			mPastureManager = value;
		}
	}

	public RoomManager RoomManager
	{
		get
		{
			return mRoomManager;
		}
		set
		{
			mRoomManager = value;
		}
	}

	public BlueprintManager BlueprintManager
	{
		get
		{
			return mBlueprintManager;
		}
		set
		{
			mBlueprintManager = value;
		}
	}

	public Military Military
	{
		get
		{
			return mMilitary;
		}
		set
		{
			mMilitary = value;
		}
	}

	public HistoryManager HistoryManager
	{
		get
		{
			return mHistoryManager;
		}
		set
		{
			mHistoryManager = value;
		}
	}

	public List<Workshop> Workshops => mWorkshops;

	public uint TotalWealth => mStockWealth + mConstructionWealth;

	public uint StockWealth => mStockWealth;

	public uint ConstructionWealth => mConstructionWealth;

	public GameProperty<bool> LockDown
	{
		get
		{
			return mLockDown;
		}
		set
		{
			mLockDown = value;
		}
	}

	public Fortress()
	{
		mJobBoard = new JobBoard();
		mProfessions = new List<Profession>();
		mStockManager = new StockManager();
		mFarmManager = new FarmManager();
		mGroveManager = new GroveManager();
		mPastureManager = new PastureManager();
		mRoomManager = new RoomManager();
		mBlueprintManager = new BlueprintManager();
		mMilitary = new Military();
		mHistoryManager = new HistoryManager();
		mWorkshops = new List<Workshop>();
		mMechanicalSystems = new List<MechanicalSystem>();
		mEntsWithEffects = new Dictionary<ItemEffectType, List<GameEntity>>();
		mStockWealth = 0u;
		mConstructionWealth = 0u;
		mLockDown = new GameProperty<bool>(value: false);
		AddDefaultProfessions();
	}

	public Fortress(BinaryReader reader)
	{
		mJobBoard = new JobBoard(reader);
		int num = reader.ReadInt32();
		mProfessions = new List<Profession>(num);
		for (int i = 0; i < num; i++)
		{
			mProfessions.Add(new Profession(reader));
		}
		mStockManager = new StockManager(reader);
		mFarmManager = new FarmManager(reader);
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 16)
		{
			mGroveManager = new GroveManager(reader);
		}
		else
		{
			mGroveManager = new GroveManager();
		}
		mPastureManager = new PastureManager(reader);
		mRoomManager = new RoomManager(reader);
		mBlueprintManager = new BlueprintManager(reader);
		mMilitary = new Military(reader);
		mHistoryManager = new HistoryManager(reader);
		mWorkshops = new List<Workshop>();
		mMechanicalSystems = new List<MechanicalSystem>();
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		num = reader.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			mWorkshops.Add(entityManager.Entity(reader.ReadUInt32()) as Workshop);
		}
		num = reader.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			mMechanicalSystems.Add(new MechanicalSystem(reader));
		}
		num = reader.ReadInt32();
		if (num > 0)
		{
			mEntsWithEffects = new Dictionary<ItemEffectType, List<GameEntity>>(num);
			for (int j = 0; j < num; j++)
			{
				ItemEffectType key = (ItemEffectType)reader.ReadInt32();
				int num2 = reader.ReadInt32();
				List<GameEntity> list = new List<GameEntity>(num2);
				for (int k = 0; k < num2; k++)
				{
					GameEntity gameEntity = entityManager.Entity(reader.ReadUInt32());
					if (gameEntity != null)
					{
						list.Add(gameEntity);
					}
				}
				mEntsWithEffects.Add(key, list);
			}
		}
		mStockWealth = reader.ReadUInt32();
		mConstructionWealth = reader.ReadUInt32();
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 48)
		{
			mLockDown = new GameProperty<bool>(reader.ReadBoolean());
		}
		else
		{
			mLockDown = new GameProperty<bool>(value: false);
		}
	}

	public void OnSerializationComplete()
	{
		mJobBoard.OnSerializationComplete();
		foreach (Profession mProfession in mProfessions)
		{
			mProfession.OnSerializationComplete();
		}
		mStockManager.OnSerializationComplete();
		mPastureManager.OnSerializationComplete();
		mRoomManager.OnSerializationComplete();
		mMilitary.OnSerializationComplete();
		mHistoryManager.OnSerializationComplete();
		foreach (MechanicalSystem mMechanicalSystem in mMechanicalSystems)
		{
			mMechanicalSystem.OnSerializationComplete();
		}
		mStockWealth = 0u;
		mConstructionWealth = 0u;
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		foreach (KeyValuePair<uint, GameEntity> entity in entityManager.Entities)
		{
			if (entity.Value is Item item && mStockManager.IsItemInStocks(item))
			{
				mStockWealth += item.Value();
			}
			else if (entity.Value is Construction construction)
			{
				mConstructionWealth += construction.Value();
			}
		}
	}

	public void Serialize(BinaryWriter writer)
	{
		mJobBoard.Serialize(writer);
		writer.Write(mProfessions.Count);
		foreach (Profession mProfession in mProfessions)
		{
			mProfession.Serialize(writer);
		}
		mStockManager.Serialize(writer);
		mFarmManager.Serialize(writer);
		mGroveManager.Serialize(writer);
		mPastureManager.Serialize(writer);
		mRoomManager.Serialize(writer);
		mBlueprintManager.Serialize(writer);
		mMilitary.Serialize(writer);
		mHistoryManager.Serialize(writer);
		writer.Write(mWorkshops.Count);
		foreach (Workshop mWorkshop in mWorkshops)
		{
			writer.Write(mWorkshop.ID);
		}
		writer.Write(mMechanicalSystems.Count);
		foreach (MechanicalSystem mMechanicalSystem in mMechanicalSystems)
		{
			mMechanicalSystem.Serialize(writer);
		}
		writer.Write(mEntsWithEffects.Count);
		foreach (KeyValuePair<ItemEffectType, List<GameEntity>> mEntsWithEffect in mEntsWithEffects)
		{
			writer.Write((int)mEntsWithEffect.Key);
			writer.Write(mEntsWithEffect.Value.Count);
			foreach (GameEntity item in mEntsWithEffect.Value)
			{
				writer.Write(item.ID);
			}
		}
		writer.Write(mStockWealth);
		writer.Write(mConstructionWealth);
		writer.Write(mLockDown.Value);
	}

	public void ExportMilitary(string fileName)
	{
		mMilitary.Export(fileName);
	}

	public void ImportMilitary(string fileName)
	{
		mMilitary.Import(fileName);
	}

	public void ExportProfessions(string fileName)
	{
		using StreamWriter writer = new StreamWriter(GnomanEmpire.SaveFolderPath("Professions\\") + fileName.Trim() + ".ini");
		foreach (Profession mProfession in mProfessions)
		{
			mProfession.Export(writer);
		}
	}

	public void ImportProfessions(string fileName)
	{
		using StreamReader streamReader = new StreamReader(GnomanEmpire.SaveFolderPath("Professions\\") + fileName.Trim() + ".ini");
		List<Profession> list = new List<Profession>();
		Profession profession = null;
		while (streamReader.Peek() != -1)
		{
			string text = streamReader.ReadLine();
			string[] array = text.Split(new char[1] { '=' }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length == 0 || array[0].Length == 0)
			{
				continue;
			}
			if (array[0][0] == '[')
			{
				int num = array[0].IndexOf('[');
				int num2 = array[0].IndexOf(']');
				if (num != -1 && num2 != -1 && num2 > num)
				{
					string title = array[0].Substring(num + 1, num2 - num - 1);
					if (profession != null)
					{
						list.Add(profession);
					}
					profession = new Profession(title);
				}
				continue;
			}
			if (array[0].Trim() == "JobPriority")
			{
				string[] array2 = array[1].Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
				profession.JobGroupOrder.Clear();
				string[] array3 = array2;
				foreach (string value in array3)
				{
					if (Enum.TryParse<JobGroup>(value, out var result) && !profession.JobGroupOrder.Contains(result))
					{
						profession.JobGroupOrder.Add(result);
					}
				}
				foreach (JobGroup value2 in Enum.GetValues(typeof(JobGroup)))
				{
					if (!profession.JobGroupOrder.Contains(value2))
					{
						profession.JobGroupOrder.Add(value2);
					}
				}
				continue;
			}
			GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
			GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
			List<string> laborSkills = gameDefs.CharacterSettings.LaborSkills;
			foreach (string item in laborSkills)
			{
				if (gameDefs.SkillDef(item).Title == array[0].Trim())
				{
					if (uint.TryParse(array[1], out var result2) && result2 == 1)
					{
						profession?.AllowedSkills.AddSkill(item);
					}
					break;
				}
			}
		}
		if (profession != null)
		{
			list.Add(profession);
		}
		ImportProfessions(list);
	}

	private void ImportProfessions(List<Profession> newProfessions)
	{
		Faction playerFaction = GnomanEmpire.Instance.World.AIDirector.PlayerFaction;
		foreach (KeyValuePair<uint, Character> member in playerFaction.Members)
		{
			foreach (Profession newProfession in newProfessions)
			{
				if (member.Value.Mind.Profession.Title == newProfession.Title)
				{
					member.Value.Mind.Profession = newProfession;
					break;
				}
			}
		}
		mProfessions = newProfessions;
	}

	public void CreateItem(Item item)
	{
		TrackItem(item);
		mStockManager.CreateItem(item);
	}

	public void AddItem(Item item)
	{
		TrackItem(item);
		mStockManager.AddItem(item);
	}

	public void RemoveItem(Item item)
	{
		StopTrackingItem(item);
		mStockManager.RemoveItem(item);
	}

	public List<GameEntity> GetEntities(ItemEffectType type)
	{
		if (mEntsWithEffects.TryGetValue(type, out var value))
		{
			return value;
		}
		return null;
	}

	public void TrackWorkshop(Workshop workshop)
	{
		if (!mWorkshops.Contains(workshop))
		{
			mWorkshops.Add(workshop);
			mConstructionWealth += workshop.Value();
		}
	}

	public void StopTrackingWorkshop(Workshop workshop)
	{
		if (mWorkshops.Remove(workshop))
		{
			mConstructionWealth -= workshop.Value();
		}
	}

	public Job FindWorkshopJob(Character character)
	{
		IOrderedEnumerable<Workshop> orderedEnumerable = from workshop in mWorkshops
			orderby workshop.Priority, Map.DistanceSquaredWithBias(workshop.Position, character.Position)
			select workshop;
		foreach (Workshop item in orderedEnumerable)
		{
			if ((!item.HasAssignedWorker || item.Worker == character) && !(item is TinkerBench))
			{
				Job job = item.GetJob(character);
				if (job != null && character.Mind.IsSkillAllowed(job.SkillUsed) && job.AllComponentsExist(character) && job.PathTo(character))
				{
					return job;
				}
			}
		}
		return null;
	}

	public void TrackConstruction(Construction construction)
	{
		ConstructionDef constructionDef = GnomanEmpire.Instance.GameDefs.ConstructionDef(construction.ConstructionID);
		TrackEntity(construction, constructionDef.Effects);
		UpdateLightSources(construction.Position);
		mConstructionWealth += construction.Value();
	}

	public void StopTrackingConstruction(Construction construction)
	{
		ConstructionDef constructionDef = GnomanEmpire.Instance.GameDefs.ConstructionDef(construction.ConstructionID);
		StopTrackingEntity(construction, constructionDef.Effects);
		UpdateLightSources(construction.Position);
		mConstructionWealth -= Math.Min(construction.Value(), mConstructionWealth);
	}

	private void TrackItem(Item item)
	{
		ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(item.ItemID);
		TrackEntity(item, itemDef.Effects);
		if (!mStockManager.IsItemInStocks(item))
		{
			mStockWealth += item.Value();
		}
	}

	private void StopTrackingItem(Item item)
	{
		ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(item.ItemID);
		StopTrackingEntity(item, itemDef.Effects);
		if (mStockManager.IsItemInStocks(item))
		{
			mStockWealth -= Math.Min(item.Value(), mStockWealth);
		}
	}

	private void TrackEntity(GameEntity ent, List<ItemEffect> effects)
	{
		foreach (ItemEffect effect in effects)
		{
			if (mEntsWithEffects.TryGetValue(effect.Effect, out var value))
			{
				value.Add(ent);
				continue;
			}
			value = new List<GameEntity>();
			value.Add(ent);
			mEntsWithEffects.Add(effect.Effect, value);
		}
	}

	private void StopTrackingEntity(GameEntity ent, List<ItemEffect> effects)
	{
		foreach (ItemEffect effect in effects)
		{
			if (mEntsWithEffects.TryGetValue(effect.Effect, out var value))
			{
				value.Remove(ent);
			}
		}
	}

	public void UpdateLightSources(Vector3 pos)
	{
		if (!mEntsWithEffects.TryGetValue(ItemEffectType.LightSource, out var value))
		{
			return;
		}
		foreach (GameEntity item in value)
		{
			if (item is Torch torch)
			{
				torch.CellChanged(pos);
			}
		}
	}

	public void AddMechanicalSystem(MechanicalSystem system)
	{
		if (!mMechanicalSystems.Contains(system))
		{
			mMechanicalSystems.Add(system);
		}
	}

	public void RemoveMechanicalSystem(MechanicalSystem system)
	{
		mMechanicalSystems.Remove(system);
	}

	private void AddDefaultProfessions()
	{
		NewGameSettings newGameSettings = GnomanEmpire.Instance.GameDefs.NewGameSettings;
		foreach (NewGameSettings.DefaultProfession defaultProfession in newGameSettings.DefaultProfessions)
		{
			Profession profession = new Profession(defaultProfession.Name);
			foreach (string skillID in defaultProfession.SkillIDs)
			{
				profession.AllowedSkills.AddSkill(skillID);
			}
			mProfessions.Add(profession);
		}
	}

	public void AddProfession(Profession profession)
	{
		if (!mProfessions.Contains(profession))
		{
			mProfessions.Add(profession);
		}
	}

	public void RemoveProfession(Profession profession)
	{
		RemoveProfession(mProfessions.IndexOf(profession));
	}

	public void RemoveProfession(int index)
	{
		if (index >= 0 && index < mProfessions.Count)
		{
			mProfessions.RemoveAt(index);
		}
	}

	public WorkshopJob GenerateWorkshopJob(Vector3 position, string itemID, string materialID)
	{
		Dictionary<string, List<CraftableItem>> dictionary = GnomanEmpire.Instance.World.AIDirector.FindCraftableItems(itemID, materialID);
		if (dictionary.Count == 0)
		{
			return null;
		}
		return FindBestWorkshop(position, dictionary, materialID);
	}

	private WorkshopJob FindBestWorkshop(Vector3 position, Dictionary<string, List<CraftableItem>> craftableItemsByWorkshopID, string materialID)
	{
		Map map = GnomanEmpire.Instance.Map;
		IOrderedEnumerable<Workshop> orderedEnumerable = from workshop in mWorkshops
			where craftableItemsByWorkshopID.ContainsKey(workshop.WorkshopID)
			orderby workshop.Priority, Map.DistanceSquaredWithBias(workshop.Position, position)
			select workshop;
		foreach (Workshop item in orderedEnumerable)
		{
			if (item.Suspended || !item.AcceptGeneratedJobs || !item.IsValid() || !map.IsConnected(item.Position, position))
			{
				continue;
			}
			List<CraftableItem> list = craftableItemsByWorkshopID[item.WorkshopID];
			return item.CraftItem(list[GnomanEmpire.Instance.Rand.Next(list.Count)], materialID);
		}
		return null;
	}
}
