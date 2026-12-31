using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class AIDirector
{
	private Dictionary<uint, Faction> mFactions;

	private Dictionary<Vector3, float> mRecentlyMinedCells;

	public Faction PlayerFaction => mFactions[Game.Faction.PlayerFactionID];

	public Faction NeutralFaction => mFactions[Game.Faction.NeutralFactionID];

	public Dictionary<uint, Faction> Factions => mFactions;

	public AIDirector()
	{
		mFactions = new Dictionary<uint, Faction>();
		mRecentlyMinedCells = new Dictionary<Vector3, float>();
	}

	public AIDirector(BinaryReader reader)
	{
		int num = reader.ReadInt32();
		mFactions = new Dictionary<uint, Faction>(num);
		for (int i = 0; i < num; i++)
		{
			if (GnomanEmpire.Instance.LoadingSaveVersion < 13)
			{
				Faction faction = new Faction(reader, this);
				mFactions.Add(faction.ID, faction);
				continue;
			}
			switch ((FactionType)reader.ReadInt32())
			{
			case FactionType.Beetle:
			{
				BeetleFaction beetleFaction = new BeetleFaction(reader, this);
				mFactions.Add(beetleFaction.ID, beetleFaction);
				break;
			}
			case FactionType.Mant:
			{
				MantFaction mantFaction = new MantFaction(reader, this);
				mFactions.Add(mantFaction.ID, mantFaction);
				break;
			}
			case FactionType.Wild:
			{
				WildFaction wildFaction = new WildFaction(reader, this);
				mFactions.Add(wildFaction.ID, wildFaction);
				break;
			}
			case FactionType.Undead:
			{
				UndeadFaction undeadFaction = new UndeadFaction(reader, this);
				mFactions.Add(undeadFaction.ID, undeadFaction);
				break;
			}
			case FactionType.PlayerCiv:
			case FactionType.FriendlyCiv:
			case FactionType.Neutral:
			case FactionType.Subteranean:
			case FactionType.EnemySmall:
			{
				Faction faction = new Faction(reader, this);
				mFactions.Add(faction.ID, faction);
				break;
			}
			case FactionType.EnemyCiv:
			{
				GoblinFaction goblinFaction = new GoblinFaction(reader, this);
				mFactions.Add(goblinFaction.ID, goblinFaction);
				break;
			}
			}
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 15)
		{
			mRecentlyMinedCells = new Dictionary<Vector3, float>();
			return;
		}
		num = reader.ReadInt32();
		mRecentlyMinedCells = new Dictionary<Vector3, float>(num);
		for (int i = 0; i < num; i++)
		{
			mRecentlyMinedCells.Add(new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle()), reader.ReadSingle());
		}
	}

	public void OnSerializationComplete()
	{
		if (GnomanEmpire.Instance.LoadingSaveVersion < 13)
		{
			foreach (KeyValuePair<uint, Faction> mFaction in mFactions)
			{
				if (mFaction.Value.FactionDef.Type == FactionType.Wild)
				{
					mFactions.Remove(mFaction.Key);
					break;
				}
			}
		}
		foreach (KeyValuePair<uint, Faction> mFaction2 in mFactions)
		{
			mFaction2.Value.OnSerializationComplete();
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 13)
		{
			GenerateWildFaction();
			GenerateBeetleFaction();
			GenerateMantFaction();
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 14)
		{
			GenerateUndeadFaction();
		}
		List<KeyValuePair<Vector3, float>> list = mRecentlyMinedCells.ToList();
		float num = (float)GnomanEmpire.Instance.Region.Day * 600f + GnomanEmpire.Instance.Region.Time.Value;
		foreach (KeyValuePair<Vector3, float> item in list)
		{
			if (num - item.Value > 1200f)
			{
				mRecentlyMinedCells.Remove(item.Key);
			}
		}
		RegisterForEvents();
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(mFactions.Count);
		foreach (KeyValuePair<uint, Faction> mFaction in mFactions)
		{
			writer.Write((int)mFaction.Value.FactionDef.Type);
			mFaction.Value.Serialize(writer);
		}
		writer.Write(mRecentlyMinedCells.Count);
		foreach (KeyValuePair<Vector3, float> mRecentlyMinedCell in mRecentlyMinedCells)
		{
			writer.Write(mRecentlyMinedCell.Key.X);
			writer.Write(mRecentlyMinedCell.Key.Y);
			writer.Write(mRecentlyMinedCell.Key.Z);
			writer.Write(mRecentlyMinedCell.Value);
		}
	}

	public void Update(float dt)
	{
		if ((bool)GnomanEmpire.Instance.World.Paused)
		{
			return;
		}
		foreach (KeyValuePair<uint, Faction> mFaction in mFactions)
		{
			mFaction.Value.Update(dt);
		}
	}

	public void GenerateStartingFactions(CreateWorldOptions worldOptions)
	{
		mFactions.Clear();
		GeneratePlayerFaction(worldOptions.KingdomName);
		GenerateNeutralFaction();
		GenerateStartingFriendlyFaction();
		GenerateWildFaction();
		GenerateMonsterFaction();
		GenerateEnemyFaction();
		GenerateBeetleFaction();
		GenerateMantFaction();
		GenerateUndeadFaction();
	}

	public void Embark()
	{
		FindEmbarkSite();
		RegisterForEvents();
	}

	private void RegisterForEvents()
	{
		Region region = GnomanEmpire.Instance.World.Region;
		region.OnDayStart = (DayStartEventHandler)Delegate.Combine(region.OnDayStart, new DayStartEventHandler(OnDayChange));
	}

	private void FindEmbarkSite()
	{
		Map map = GnomanEmpire.Instance.Map;
		Vector2 embarkPos = new Vector2(map.mMapWidth / 2, map.mMapHeight / 2);
		int num = map.mMapWidth / 2;
		Rectangle embarkSize = FindEmbarkSize();
		Vector2 embarkPos2 = default(Vector2);
		for (int i = 0; i < num; i++)
		{
			for (int j = -i; j <= i; j++)
			{
				embarkPos2.Y = embarkPos.Y + (float)j;
				for (int k = -i; k <= i; k++)
				{
					embarkPos2.X = embarkPos.X + (float)k;
					if (TestEmbarkSite(embarkPos2, embarkSize))
					{
						EmbarkAt(embarkPos2);
						return;
					}
				}
			}
		}
		EmbarkAt(embarkPos);
	}

	private Rectangle FindEmbarkSize()
	{
		Rectangle result = new Rectangle(0, 0, 0, 0);
		NewGameSettings newGameSettings = GnomanEmpire.Instance.GameDefs.NewGameSettings;
		foreach (NewGameSettings.Settler settler in newGameSettings.Settlers)
		{
			if (settler.Offset.X < (float)result.Left)
			{
				result.X = (int)settler.Offset.X;
			}
			if (settler.Offset.X > (float)result.Right)
			{
				result.Width = (int)settler.Offset.X - result.Left;
			}
			if (settler.Offset.Y < (float)result.Top)
			{
				result.Y = (int)settler.Offset.Y;
			}
			if (settler.Offset.Y > (float)result.Bottom)
			{
				result.Height = (int)settler.Offset.Y - result.Top;
			}
		}
		foreach (NewGameSettings.FarmAnimal farmAnimal in newGameSettings.FarmAnimals)
		{
			if (farmAnimal.Offset.X < (float)result.Left)
			{
				result.X = (int)farmAnimal.Offset.X;
			}
			if (farmAnimal.Offset.X > (float)result.Right)
			{
				result.Width = (int)farmAnimal.Offset.X - result.Left;
			}
			if (farmAnimal.Offset.Y < (float)result.Top)
			{
				result.Y = (int)farmAnimal.Offset.Y;
			}
			if (farmAnimal.Offset.Y > (float)result.Bottom)
			{
				result.Height = (int)farmAnimal.Offset.Y - result.Top;
			}
		}
		foreach (NewGameSettings.ItemGenSettings item in newGameSettings.Items)
		{
			if (item.Offset.X < (float)result.Left)
			{
				result.X = (int)item.Offset.X;
			}
			if (item.Offset.X > (float)result.Right)
			{
				result.Width = (int)item.Offset.X - result.Left;
			}
			if (item.Offset.Y < (float)result.Top)
			{
				result.Y = (int)item.Offset.Y;
			}
			if (item.Offset.Y > (float)result.Bottom)
			{
				result.Height = (int)item.Offset.Y - result.Top;
			}
		}
		foreach (NewGameSettings.ContainerGenSettings container in newGameSettings.Containers)
		{
			if (container.Offset.X < (float)result.Left)
			{
				result.X = (int)container.Offset.X;
			}
			if (container.Offset.X > (float)result.Right)
			{
				result.Width = (int)container.Offset.X - result.Left;
			}
			if (container.Offset.Y < (float)result.Top)
			{
				result.Y = (int)container.Offset.Y;
			}
			if (container.Offset.Y > (float)result.Bottom)
			{
				result.Height = (int)container.Offset.Y - result.Top;
			}
		}
		foreach (NewGameSettings.ItemGenSettings pile in newGameSettings.Piles)
		{
			if (pile.Offset.X < (float)result.Left)
			{
				result.X = (int)pile.Offset.X;
			}
			if (pile.Offset.X > (float)result.Right)
			{
				result.Width = (int)pile.Offset.X - result.Left;
			}
			if (pile.Offset.Y < (float)result.Top)
			{
				result.Y = (int)pile.Offset.Y;
			}
			if (pile.Offset.Y > (float)result.Bottom)
			{
				result.Height = (int)pile.Offset.Y - result.Top;
			}
		}
		return result;
	}

	private bool TestEmbarkSite(Vector2 embarkPos, Rectangle embarkSize)
	{
		Map map = GnomanEmpire.Instance.Map;
		for (int i = embarkSize.Top; i <= embarkSize.Bottom; i++)
		{
			for (int j = embarkSize.Left; j <= embarkSize.Right; j++)
			{
				MapCell cell = map.GetCell(FindGroundPos(embarkPos + new Vector2(j, i)));
				if (cell.Liquid != null)
				{
					return false;
				}
			}
		}
		return true;
	}

	private void EmbarkAt(Vector2 embarkPos)
	{
		Map map = GnomanEmpire.Instance.Map;
		map.MoveCamera(FindGroundPos(embarkPos));
		NewGameSettings newGameSettings = GnomanEmpire.Instance.GameDefs.NewGameSettings;
		foreach (NewGameSettings.Settler settler in newGameSettings.Settlers)
		{
			CreateSettler(embarkPos, settler);
		}
		foreach (NewGameSettings.FarmAnimal farmAnimal in newGameSettings.FarmAnimals)
		{
			CreateFarmAnimal(embarkPos, farmAnimal);
		}
		foreach (NewGameSettings.ItemGenSettings item in newGameSettings.Items)
		{
			CreateItem(embarkPos, item);
		}
		foreach (NewGameSettings.ContainerGenSettings container in newGameSettings.Containers)
		{
			CreateStorageContainer(embarkPos, container);
		}
		foreach (NewGameSettings.ItemGenSettings pile in newGameSettings.Piles)
		{
			CreatePile(embarkPos, pile);
		}
	}

	private void OnDayChange(object sender, EventArgs e)
	{
		int num = 0;
		foreach (KeyValuePair<uint, Faction> mFaction in mFactions)
		{
			if (mFaction.Value.FactionDef.Type == FactionType.FriendlyCiv)
			{
				num++;
			}
		}
		if (GnomanEmpire.Instance.Region.Day == 0)
		{
			return;
		}
		int num2 = (int)(Game.Faction.PlayerSpawnStrength(modified: false) / 10f);
		if (num < num2)
		{
			int num3 = num2 - num;
			for (int i = 0; i < num3; i++)
			{
				GenerateRandomFriendlyFaction(announce: true);
			}
		}
	}

	private void GeneratePlayerFaction(string name)
	{
		Map map = GnomanEmpire.Instance.Map;
		Random rand = GnomanEmpire.Instance.Rand;
		List<FactionDef> playerFactions = GnomanEmpire.Instance.GameDefs.GetPlayerFactions();
		Faction faction = new Faction(playerFactions[rand.Next(playerFactions.Count)], name);
		AddFaction(faction);
	}

	private void GenerateNeutralFaction()
	{
		Map map = GnomanEmpire.Instance.Map;
		Random rand = GnomanEmpire.Instance.Rand;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		List<FactionDef> list = new List<FactionDef>();
		foreach (KeyValuePair<string, FactionDef> factionDef in gameDefs.FactionDefs)
		{
			FactionDef value = factionDef.Value;
			if (value.Type == FactionType.Neutral)
			{
				list.Add(value);
			}
		}
		Faction faction = new Faction(list[rand.Next(list.Count)]);
		AddFaction(faction);
	}

	private void GenerateEnemyFaction()
	{
		Map map = GnomanEmpire.Instance.Map;
		Random rand = GnomanEmpire.Instance.Rand;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		List<FactionDef> list = new List<FactionDef>();
		foreach (KeyValuePair<string, FactionDef> factionDef in gameDefs.FactionDefs)
		{
			FactionDef value = factionDef.Value;
			if (value.Type == FactionType.EnemySmall || value.Type == FactionType.EnemyCiv)
			{
				list.Add(value);
			}
		}
		float num = 0f;
		foreach (KeyValuePair<uint, Faction> mFaction in mFactions)
		{
			if (mFaction.Value.FactionDef.Type == FactionType.EnemySmall || mFaction.Value.FactionDef.Type == FactionType.EnemyCiv)
			{
				num += 1f;
			}
		}
		GoblinFaction goblinFaction = new GoblinFaction(list[rand.Next(list.Count)], null, GnomanEmpire.Instance.RandomInRange(2f + 0.25f * num, 4f + 0.25f * num));
		foreach (KeyValuePair<uint, Faction> mFaction2 in mFactions)
		{
			goblinFaction.SetFactionRelation(mFaction2.Value.ID, -1f);
			mFaction2.Value.SetFactionRelation(goblinFaction.ID, -1f);
		}
		AddFaction(goblinFaction);
	}

	private void GenerateBeetleFaction()
	{
		Map map = GnomanEmpire.Instance.Map;
		Random rand = GnomanEmpire.Instance.Rand;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		List<FactionDef> list = new List<FactionDef>();
		foreach (KeyValuePair<string, FactionDef> factionDef in gameDefs.FactionDefs)
		{
			FactionDef value = factionDef.Value;
			if (value.Type == FactionType.Beetle)
			{
				list.Add(value);
			}
		}
		BeetleFaction beetleFaction = new BeetleFaction(list[rand.Next(list.Count)]);
		foreach (KeyValuePair<uint, Faction> mFaction in mFactions)
		{
			beetleFaction.SetFactionRelation(mFaction.Value.ID, -1f);
			mFaction.Value.SetFactionRelation(beetleFaction.ID, -1f);
		}
		AddFaction(beetleFaction);
	}

	private void GenerateMantFaction()
	{
		Map map = GnomanEmpire.Instance.Map;
		Random rand = GnomanEmpire.Instance.Rand;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		List<FactionDef> list = new List<FactionDef>();
		foreach (KeyValuePair<string, FactionDef> factionDef in gameDefs.FactionDefs)
		{
			FactionDef value = factionDef.Value;
			if (value.Type == FactionType.Mant)
			{
				list.Add(value);
			}
		}
		MantFaction mantFaction = new MantFaction(list[rand.Next(list.Count)]);
		foreach (KeyValuePair<uint, Faction> mFaction in mFactions)
		{
			mantFaction.SetFactionRelation(mFaction.Value.ID, -1f);
			mFaction.Value.SetFactionRelation(mantFaction.ID, -1f);
		}
		AddFaction(mantFaction);
	}

	private void GenerateUndeadFaction()
	{
		Map map = GnomanEmpire.Instance.Map;
		Random rand = GnomanEmpire.Instance.Rand;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		List<FactionDef> list = new List<FactionDef>();
		foreach (KeyValuePair<string, FactionDef> factionDef in gameDefs.FactionDefs)
		{
			FactionDef value = factionDef.Value;
			if (value.Type == FactionType.Undead)
			{
				list.Add(value);
			}
		}
		UndeadFaction undeadFaction = new UndeadFaction(list[rand.Next(list.Count)]);
		foreach (KeyValuePair<uint, Faction> mFaction in mFactions)
		{
			undeadFaction.SetFactionRelation(mFaction.Value.ID, -1f);
			mFaction.Value.SetFactionRelation(undeadFaction.ID, -1f);
		}
		AddFaction(undeadFaction);
	}

	private void GenerateRandomFriendlyFaction(bool announce = false)
	{
		Random rand = GnomanEmpire.Instance.Rand;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		List<FactionDef> list = new List<FactionDef>();
		foreach (KeyValuePair<string, FactionDef> factionDef in gameDefs.FactionDefs)
		{
			FactionDef value = factionDef.Value;
			if (value.Type == FactionType.FriendlyCiv)
			{
				list.Add(value);
			}
		}
		GenerateFriendlyFaction(list[rand.Next(list.Count)], announce);
	}

	private void GenerateStartingFriendlyFaction(bool announce = false)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		foreach (KeyValuePair<string, FactionDef> factionDef in gameDefs.FactionDefs)
		{
			FactionDef value = factionDef.Value;
			if (value.Type == FactionType.FriendlyCiv)
			{
				GenerateFriendlyFaction(value, announce);
				break;
			}
		}
	}

	private void GenerateFriendlyFaction(FactionDef factionDef, bool announce = false)
	{
		float num = 0f;
		foreach (KeyValuePair<uint, Faction> mFaction in mFactions)
		{
			if (mFaction.Value.FactionDef.Type == FactionType.FriendlyCiv)
			{
				num += 1f;
			}
		}
		Faction faction = new Faction(factionDef, null, GnomanEmpire.Instance.RandomInRange(2f + 0.25f * num, 4f + 0.25f * num));
		faction.SetFactionRelation(Game.Faction.PlayerFactionID, 1f);
		PlayerFaction.SetFactionRelation(faction.ID, 1f);
		AddFaction(faction);
		if (announce)
		{
			NotificationManager notificationManager = GnomanEmpire.Instance.World.NotificationManager;
			string text = faction.SubType();
			notificationManager.AddNotification(string.Format(arg1: (!LanguageSettings.IsLowerCaseVowel(text[0])) ? ("a " + text) : ("an " + text), format: "{0}, {1}, has been discovered.", arg0: faction.Name));
		}
	}

	private void AddWildAnimals()
	{
		Map map = GnomanEmpire.Instance.Map;
		Random rand = GnomanEmpire.Instance.Rand;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		List<FactionDef> list = new List<FactionDef>();
		foreach (KeyValuePair<string, FactionDef> factionDef in gameDefs.FactionDefs)
		{
			FactionDef value = factionDef.Value;
			if (value.Type == FactionType.Wild)
			{
				list.Add(value);
			}
		}
		int num = (int)((double)(map.MapHeight * map.mMapWidth) * 0.0001);
		for (int i = 0; i < num; i++)
		{
			Faction faction = new Faction(list[rand.Next(list.Count)]);
			int num2 = rand.Next(map.MapWidth);
			int num3 = rand.Next(map.MapHeight);
			int num4 = (int)((float)map.mMapWidth / 3f);
			int num5 = (int)((float)map.mMapHeight / 3f);
			if (num2 > num4 && num2 < map.MapWidth - num4 && num3 > num5 && num3 < map.MapHeight - num5)
			{
				if (rand.Next(2) == 0)
				{
					num2 = ((!((float)num2 > (float)map.mMapWidth * 0.5f)) ? num4 : (map.mMapWidth - num4));
				}
				else
				{
					num3 = ((!((float)num3 > (float)map.mMapHeight * 0.5f)) ? num5 : (map.mMapHeight - num5));
				}
			}
			faction.SpawnRandomMember(FindGroundPos(new Vector2(num2, num3)));
			AddFaction(faction);
		}
	}

	private void AddNeutralAnimals()
	{
		Map map = GnomanEmpire.Instance.Map;
		Random rand = GnomanEmpire.Instance.Rand;
		Faction neutralFaction = NeutralFaction;
		int num = (int)((double)(map.MapHeight * map.mMapWidth) * 0.0005);
		for (int i = 0; i < num; i++)
		{
			neutralFaction.SpawnRandomMember(FindGroundPos(new Vector2(rand.Next(map.MapWidth), rand.Next(map.MapHeight))));
		}
	}

	private void GenerateWildFaction()
	{
		Map map = GnomanEmpire.Instance.Map;
		Random rand = GnomanEmpire.Instance.Rand;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		List<FactionDef> list = new List<FactionDef>();
		foreach (KeyValuePair<string, FactionDef> factionDef in gameDefs.FactionDefs)
		{
			FactionDef value = factionDef.Value;
			if (value.Type == FactionType.Wild)
			{
				list.Add(value);
			}
		}
		WildFaction wildFaction = new WildFaction(list[rand.Next(list.Count)]);
		wildFaction.SetFactionRelation(Game.Faction.PlayerFactionID, -1f);
		foreach (KeyValuePair<uint, Faction> mFaction in mFactions)
		{
			mFaction.Value.SetFactionRelation(wildFaction.ID, -1f);
		}
		AddFaction(wildFaction);
	}

	private void GenerateMonsterFaction()
	{
		Map map = GnomanEmpire.Instance.Map;
		Random rand = GnomanEmpire.Instance.Rand;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		List<FactionDef> list = new List<FactionDef>();
		foreach (KeyValuePair<string, FactionDef> factionDef in gameDefs.FactionDefs)
		{
			FactionDef value = factionDef.Value;
			if (value.Type == FactionType.Subteranean)
			{
				list.Add(value);
			}
		}
		Faction faction = new Faction(list[rand.Next(list.Count)]);
		faction.SetFactionRelation(Game.Faction.PlayerFactionID, -1f);
		foreach (KeyValuePair<uint, Faction> mFaction in mFactions)
		{
			mFaction.Value.SetFactionRelation(faction.ID, -1f);
		}
		AddFaction(faction);
	}

	public Zombie SpawnZombie(Character character)
	{
		foreach (KeyValuePair<uint, Faction> mFaction in mFactions)
		{
			if (mFaction.Value.FactionDef.Type == FactionType.Undead)
			{
				UndeadFaction undeadFaction = mFaction.Value as UndeadFaction;
				return undeadFaction.SpawnZombie(character);
			}
		}
		return null;
	}

	private Vector3 FindGroundPos(Vector2 pos)
	{
		Map map = GnomanEmpire.Instance.Map;
		Vector3 vector = new Vector3(pos.X, pos.Y, 0f);
		MapCell cell = map.GetCell(vector);
		int maxHeight = map.mMapDepth + 4;
		int guard = 0;
		while (cell != null && !cell.HasNaturalFloor())
		{
			if (++guard > maxHeight)
			{
				FreezeWatchdog.BoundHit("AIDirector.FindGroundPos", guard, "pos=" + pos);
				break;
			}
			vector.Z += 1f;
			cell = map.GetCell(vector);
		}
		if (cell == null)
		{
			vector.Z -= 1f;
		}
		return vector;
	}

	public float GuessValue(string itemID, string materialID, ItemQuality quality = ItemQuality.Average)
	{
		Dictionary<string, List<CraftableItem>> dictionary = FindCraftableItems(itemID, materialID);
		if (dictionary.Count == 0)
		{
			return Item.Value(itemID, materialID, quality);
		}
		List<CraftableItem> value = dictionary.ToList()[GnomanEmpire.Instance.Rand.Next(dictionary.Count)].Value;
		if (value.Count == 0)
		{
			return Item.Value(itemID, materialID, quality);
		}
		CraftableItem craftableItem = value[GnomanEmpire.Instance.Rand.Next(value.Count)];
		if (craftableItem.ConversionMaterial != "MATERIALID_NONE")
		{
			return Item.Value(itemID, craftableItem.ConversionMaterial, quality);
		}
		ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(itemID);
		return GuessComponentValues(craftableItem, materialID) * Item.ValueMultiplier(itemID, quality) + itemDef.BaseValue;
	}

	private float GuessComponentValues(CraftableItem craftableItem, string materialID)
	{
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		string materialID2 = ((craftableItem.ConversionMaterial != "MATERIALID_NONE") ? craftableItem.ConversionMaterial : materialID);
		float num = GuessValue(craftableItem.Components[0].ItemID, materialID2) * (float)craftableItem.Components[0].Quantity;
		for (int i = 1; i < craftableItem.Components.Length; i++)
		{
			materialID2 = GuessMaterial(craftableItem.Components[i].ItemID);
			num += GuessValue(craftableItem.Components[i].ItemID, materialID2) * (float)craftableItem.Components[i].Quantity;
		}
		return num;
	}

	public Item GenerateItem(Vector3 position, string itemID, string materialID, ItemQuality quality = ItemQuality.Average)
	{
		if (materialID == "MATERIALID_NONE")
		{
			materialID = GuessMaterial(itemID);
		}
		else
		{
			GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
			if (gameDefs.WorkshopSettings.CoreItemIDsToMaterialIDs.TryGetValue(itemID, out var value))
			{
				foreach (WeightedMaterial item3 in value)
				{
					if (item3.MaterialID == materialID)
					{
						return new Item(position, itemID, materialID);
					}
				}
			}
		}
		Dictionary<string, List<CraftableItem>> dictionary = FindCraftableItems(itemID, materialID);
		if (dictionary.Count == 0)
		{
			return new Item(position, itemID, materialID);
		}
		List<CraftableItem> value2 = dictionary.ToList()[GnomanEmpire.Instance.Rand.Next(dictionary.Count)].Value;
		if (value2.Count == 0)
		{
			return new Item(position, itemID, materialID);
		}
		CraftableItem craftableItem = value2[GnomanEmpire.Instance.Rand.Next(value2.Count)];
		if (craftableItem.ConversionMaterial != "MATERIALID_NONE")
		{
			Item item = new Item(position, itemID, craftableItem.ConversionMaterial);
			item.Quality = quality;
			return item;
		}
		List<Item> components = GenerateComponents(position, craftableItem, materialID);
		Item item2 = new Item(position, itemID, components);
		item2.Quality = quality;
		return item2;
	}

	public StorageContainer GenerateStorageContainer(Vector3 position, string itemID, string materialID, ItemQuality quality = ItemQuality.Average)
	{
		Dictionary<string, List<CraftableItem>> dictionary = FindCraftableItems(itemID, materialID);
		if (dictionary.Count == 0)
		{
			return new StorageContainer(position, itemID, materialID);
		}
		List<CraftableItem> value = dictionary.ToList()[GnomanEmpire.Instance.Rand.Next(dictionary.Count)].Value;
		if (value.Count == 0)
		{
			return new StorageContainer(position, itemID, materialID);
		}
		CraftableItem craftableItem = value[GnomanEmpire.Instance.Rand.Next(value.Count)];
		List<Item> components = GenerateComponents(position, craftableItem, materialID);
		StorageContainer storageContainer = new StorageContainer(position, itemID, components);
		storageContainer.Quality = quality;
		return storageContainer;
	}

	private List<Item> GenerateComponents(Vector3 position, CraftableItem craftableItem, string materialID)
	{
		if (craftableItem.Components.Length == 0)
		{
			return new List<Item>();
		}
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		List<Item> list = new List<Item>();
		string materialID2 = ((craftableItem.ConversionMaterial != "MATERIALID_NONE") ? craftableItem.ConversionMaterial : materialID);
		for (int i = 0; i < craftableItem.Components[0].Quantity; i++)
		{
			Item item = GenerateItem(position, craftableItem.Components[0].ItemID, materialID2);
			entityManager.SpawnEntityImmediate(item);
			list.Add(item);
		}
		for (int j = 1; j < craftableItem.Components.Length; j++)
		{
			materialID2 = GuessMaterial(craftableItem.Components[j].ItemID);
			if (materialID2 == "MATERIALID_NONE")
			{
				materialID2 = materialID;
			}
			for (int i = 0; i < craftableItem.Components[j].Quantity; i++)
			{
				Item item = GenerateItem(position, craftableItem.Components[j].ItemID, materialID2);
				entityManager.SpawnEntityImmediate(item);
				list.Add(item);
			}
		}
		Fortress fortress = GnomanEmpire.Instance.Fortress;
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(position);
		foreach (Item item2 in list)
		{
			cell.RemoveObject(item2);
		}
		return list;
	}

	public string GuessMaterial(string itemID, string materialID = "MATERIALID_NONE")
	{
		WorkshopSettings workshopSettings = GnomanEmpire.Instance.GameDefs.WorkshopSettings;
		if (workshopSettings.CoreItemIDsToMaterialIDs.ContainsKey(itemID))
		{
			return workshopSettings.PickWeightedMaterial(itemID, GnomanEmpire.Instance.Rand, materialID);
		}
		Dictionary<string, List<CraftableItem>> dictionary = FindCraftableItems(itemID, materialID);
		if (dictionary.Count == 0)
		{
			return workshopSettings.PickWeightedMaterial(itemID, GnomanEmpire.Instance.Rand, materialID);
		}
		List<CraftableItem> value = dictionary.ToList()[GnomanEmpire.Instance.Rand.Next(dictionary.Count)].Value;
		if (value.Count == 0)
		{
			return workshopSettings.PickWeightedMaterial(itemID, GnomanEmpire.Instance.Rand, materialID);
		}
		CraftableItem craftableItem = value[GnomanEmpire.Instance.Rand.Next(value.Count)];
		if (craftableItem.Components.Length == 0)
		{
			return workshopSettings.PickWeightedMaterial(itemID, GnomanEmpire.Instance.Rand, materialID);
		}
		if (craftableItem.ConversionMaterial != "MATERIALID_NONE")
		{
			return craftableItem.ConversionMaterial;
		}
		return GuessMaterial(craftableItem.Components[0].ItemID, materialID);
	}

	private void AddOrCreateEntry(ref Dictionary<string, List<CraftableItem>> dict, string workshopID, CraftableItem craftableItem)
	{
		if (dict.TryGetValue(workshopID, out var value))
		{
			value.Add(craftableItem);
			return;
		}
		value = new List<CraftableItem>();
		value.Add(craftableItem);
		dict.Add(workshopID, value);
	}

	public Dictionary<string, List<CraftableItem>> FindCraftableItems(string itemID, string materialID)
	{
		StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		WorkshopSettings workshopSettings = gameDefs.WorkshopSettings;
		Dictionary<string, List<CraftableItem>> dictionary = new Dictionary<string, List<CraftableItem>>();
		foreach (KeyValuePair<string, WorkshopDef> workshopDef in gameDefs.WorkshopDefs)
		{
			if (workshopDef.Key == workshopSettings.ButcherShopID || workshopDef.Key == workshopSettings.TinkerBenchID || workshopDef.Key == workshopSettings.MarketStallID || workshopDef.Key == workshopSettings.SmelterID || workshopDef.Key == workshopSettings.ProspectorID || workshopDef.Key == workshopSettings.TrainingGroundsID)
			{
				continue;
			}
			WorkshopDef value = workshopDef.Value;
			List<CraftableItem> list = new List<CraftableItem>();
			CraftableItem[] craftableItems = value.CraftableItems;
			foreach (CraftableItem craftableItem in craftableItems)
			{
				if (!(craftableItem.ItemID == itemID) || craftableItem.DisallowAutoGen)
				{
					continue;
				}
				if (materialID != "MATERIALID_NONE" && craftableItem.ConversionMaterial == "MATERIALID_NONE")
				{
					if (!craftableItem.Components[0].RestrictedMaterials.Contains(materialID) && GuessMaterial(craftableItem.Components[0].ItemID, materialID) == materialID)
					{
						list.Add(craftableItem);
					}
				}
				else
				{
					list.Add(craftableItem);
				}
			}
			if (list.Count > 0)
			{
				dictionary.Add(workshopDef.Key, list);
			}
		}
		Dictionary<string, List<CraftableItem>> dict = new Dictionary<string, List<CraftableItem>>();
		Dictionary<string, List<CraftableItem>> dict2 = new Dictionary<string, List<CraftableItem>>();
		foreach (KeyValuePair<string, List<CraftableItem>> item in dictionary)
		{
			foreach (CraftableItem item2 in item.Value)
			{
				if (item2.ConversionMaterial != "MATERIALID_NONE")
				{
					if (item2.ConversionMaterial == materialID)
					{
						AddOrCreateEntry(ref dict, item.Key, item2);
					}
				}
				else
				{
					AddOrCreateEntry(ref dict2, item.Key, item2);
				}
			}
		}
		if (dict.Count > 0)
		{
			return dict;
		}
		if (dict2.Count > 0)
		{
			return dict2;
		}
		return dictionary;
	}

	private bool IsPlayerFactionAutomatonRace(string raceID)
	{
		List<SquadDef> list = PlayerFaction.FactionDef.Squads.Where((SquadDef squad) => squad.Type == SquadType.Automaton).ToList();
		foreach (SquadDef item in list)
		{
			foreach (RaceClassDef @class in item.Classes)
			{
				if (@class.RaceID == raceID)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void CreateSettler(Vector2 embarkPos, NewGameSettings.Settler settlerSettings)
	{
		Vector3 vector = FindGroundPos(embarkPos + settlerSettings.Offset);
		if (IsPlayerFactionAutomatonRace(settlerSettings.RaceID))
		{
			CreateAutomaton(vector, settlerSettings);
			return;
		}
		Character character = new Character(vector, settlerSettings.RaceID, Game.Faction.PlayerFactionID);
		character.SetBehavior(BehaviorType.PlayerCharacter);
		Profession profession = null;
		foreach (Profession profession2 in GnomanEmpire.Instance.Fortress.Professions)
		{
			if (profession2.Title == settlerSettings.Profession)
			{
				profession = profession2;
				break;
			}
		}
		if (profession == null)
		{
			profession = GnomanEmpire.Instance.Fortress.Professions[0];
		}
		character.Mind.Profession = profession;
		character.Mind.AdjustHappiness(100f);
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		List<string> laborSkills = gameDefs.CharacterSettings.LaborSkills;
		foreach (string item in laborSkills)
		{
			if (character.Mind.IsSkillAllowed(item))
			{
				SetStartingSkillLevel(character, item, 15, 40, 25);
			}
			else
			{
				SetStartingSkillLevel(character, item, 1, 20, 10);
			}
		}
		List<string> combatSkills = gameDefs.CharacterSettings.CombatSkills;
		foreach (string item2 in combatSkills)
		{
			SetStartingSkillLevel(character, item2, 1, 20, 10);
		}
		GnomanEmpire.Instance.EntityManager.SpawnEntity(character);
		foreach (NewGameSettings.ItemSettings heldItem in settlerSettings.HeldItems)
		{
			string itemID = heldItem.SelectItem(GnomanEmpire.Instance.Rand);
			int num = ((heldItem.Quantity == -1) ? 1 : heldItem.Quantity);
			for (int i = 0; i < num; i++)
			{
				character.PickupItem(CreateItem(vector, itemID, heldItem.MaterialID));
			}
		}
	}

	public void CreateAutomaton(Vector3 pos, string materialID, string professionTitle, Faction faction)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		Item item = CreateItem(pos, gameDefs.AutomatonSettings.AutomatonItemID, materialID);
		if (item == null)
		{
			return;
		}
		item.Cell().RemoveObject(item);
		Automaton automaton = faction.SpawnAutomaton(pos, item);
		Profession profession = null;
		foreach (Profession profession2 in GnomanEmpire.Instance.Fortress.Professions)
		{
			if (profession2.Title == professionTitle)
			{
				profession = profession2;
				break;
			}
		}
		if (profession == null)
		{
			profession = GnomanEmpire.Instance.Fortress.Professions[0];
		}
		automaton.Mind.Profession = profession;
	}

	public void CreateAutomaton(Vector3 pos, NewGameSettings.Settler settlerSettings)
	{
		CreateAutomaton(pos, settlerSettings.TemplateMaterialID, settlerSettings.Profession, PlayerFaction);
	}

	private void SetStartingSkillLevel(Character settler, string skill, int min, int max, int mean)
	{
		double a = GnomanEmpire.MappedNormalDistribution(min, max, mean, (float)Math.Max(mean - min, max - mean) * 0.25f);
		settler.SetSkillLevel(skill, (int)Math.Round(a));
	}

	private Character CreateFarmAnimal(Vector2 embarkPos, NewGameSettings.FarmAnimal farmAnimalSettings)
	{
		Vector3 pos = FindGroundPos(embarkPos + farmAnimalSettings.Offset);
		RaceClassDef raceClassDef = null;
		foreach (SquadDef squad in NeutralFaction.FactionDef.Squads)
		{
			foreach (RaceClassDef @class in squad.Classes)
			{
				if (@class.RaceID == farmAnimalSettings.RaceID)
				{
					raceClassDef = @class;
					break;
				}
			}
			if (raceClassDef != null)
			{
				break;
			}
		}
		if (raceClassDef == null)
		{
			return null;
		}
		Character character = NeutralFaction.SpawnMember(pos, raceClassDef);
		character.History.SetGender(farmAnimalSettings.Gender);
		return character;
	}

	private Item CreateItem(Vector3 pos, string itemID, string materialID)
	{
		Fortress fortress = GnomanEmpire.Instance.Fortress;
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		Item item = GenerateItem(pos, itemID, materialID);
		entityManager.SpawnEntityImmediate(item);
		fortress.AddItem(item);
		return item;
	}

	private void CreateItem(Vector2 embarkPos, NewGameSettings.ItemGenSettings itemSettings)
	{
		Vector3 pos = FindGroundPos(embarkPos + itemSettings.Offset);
		string itemID = itemSettings.SelectItem(GnomanEmpire.Instance.Rand);
		int num = ((itemSettings.Quantity == -1) ? 1 : itemSettings.Quantity);
		for (int i = 0; i < num; i++)
		{
			CreateItem(pos, itemID, itemSettings.MaterialID);
		}
	}

	private void CreateStorageContainer(Vector2 embarkPos, NewGameSettings.ContainerGenSettings containerSettings)
	{
		Vector3 vector = FindGroundPos(embarkPos + containerSettings.Offset);
		Fortress fortress = GnomanEmpire.Instance.Fortress;
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		int num = ((containerSettings.Quantity == -1) ? 1 : containerSettings.Quantity);
		string itemID = containerSettings.SelectItem(GnomanEmpire.Instance.Rand);
		ItemDef itemDef = gameDefs.ItemDef(itemID);
		StorageDef storageDef = gameDefs.StorageDef(gameDefs.ItemSettings.ItemIDToStorageID(itemID));
		for (int i = 0; i < num; i++)
		{
			StorageContainer storageContainer = GenerateStorageContainer(vector, itemID, containerSettings.MaterialID);
			int num2 = (int)itemDef.EffectAmount(ItemEffectType.Storage);
			foreach (NewGameSettings.ItemSettings content in containerSettings.Contents)
			{
				int num3 = ((content.Quantity == -1) ? num2 : content.Quantity);
				string text = content.SelectItem(GnomanEmpire.Instance.Rand);
				if (!storageDef.AllowedItems.IsItemAllowed(text))
				{
					continue;
				}
				string materialID = content.MaterialID;
				if (storageDef.RequireSame)
				{
					if (storageContainer.ContainedResources.Count > 0)
					{
						if (text != storageContainer.ContainedResources[0].ItemID)
						{
							continue;
						}
						materialID = storageContainer.ContainedResources[0].MaterialID;
					}
					else
					{
						Item item = CreateItem(vector, text, materialID);
						item.Cell().RemoveObject(item);
						storageContainer.AddItem(item);
						materialID = item.MaterialID;
						num3--;
						num2--;
					}
				}
				for (int j = 0; j < num3; j++)
				{
					Item item = CreateItem(vector, text, materialID);
					item.Cell().RemoveObject(item);
					storageContainer.AddItem(item);
				}
				num2 -= num3;
			}
			GnomanEmpire.Instance.Fortress.CreateItem(storageContainer);
		}
	}

	private void CreatePile(Vector2 embarkPos, NewGameSettings.ItemGenSettings pileSettings)
	{
		Vector3 vector = FindGroundPos(embarkPos + pileSettings.Offset);
		Fortress fortress = GnomanEmpire.Instance.Fortress;
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		string itemID = pileSettings.SelectItem(GnomanEmpire.Instance.Rand);
		Item item = CreateItem(vector, itemID, pileSettings.MaterialID);
		ResourcePile resourcePile = new ResourcePile(vector, item);
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		ItemDef itemDef = gameDefs.ItemDef(gameDefs.ItemSettings.ItemIDToPileID(itemID));
		int num = ((pileSettings.Quantity == -1) ? ((int)itemDef.EffectAmount(ItemEffectType.Storage)) : pileSettings.Quantity);
		for (int i = 1; i < num; i++)
		{
			item = CreateItem(vector, itemID, item.MaterialID);
			item.Cell().RemoveObject(item);
			resourcePile.AddItem(item);
		}
		GnomanEmpire.Instance.Fortress.CreateItem(resourcePile);
	}

	public Faction Faction(uint id)
	{
		if (mFactions.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public void AddFaction(Faction faction)
	{
		mFactions.Add(faction.ID, faction);
	}

	public void MinedCell(Vector3 pos)
	{
		if (!(pos.Z <= 32f))
		{
			Region region = GnomanEmpire.Instance.Region;
			float stamp = (float)region.Day * 600f + region.Time.Value;
			mRecentlyMinedCells[pos] = stamp;
			if (mRecentlyMinedCells.Count > 4096 && (mRecentlyMinedCells.Count & 255) == 0)
			{
				List<Vector3> stale = null;
				foreach (KeyValuePair<Vector3, float> item in mRecentlyMinedCells)
				{
					if (stamp - item.Value > 1200f)
					{
						if (stale == null)
						{
							stale = new List<Vector3>();
						}
						stale.Add(item.Key);
					}
				}
				if (stale != null)
				{
					for (int i = 0; i < stale.Count; i++)
					{
						mRecentlyMinedCells.Remove(stale[i]);
					}
				}
			}
		}
	}

	public bool CanSpawnUnderground(Vector3 pos)
	{
		if (!mRecentlyMinedCells.TryGetValue(pos, out var value))
		{
			return true;
		}
		Region region = GnomanEmpire.Instance.Region;
		float num = (float)region.Day * 600f + region.Time.Value;
		if (num - value > 1200f)
		{
			mRecentlyMinedCells.Remove(pos);
			return true;
		}
		return false;
	}

	public static string ConvertRaceID(int race)
	{
		if (GnomanEmpire.Instance.LoadingSaveVersion < 13)
		{
			int num = 11;
			if (race == num)
			{
				return "RACEID_NONE";
			}
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 14)
		{
			int num = 16;
			if (race == num)
			{
				return "RACEID_NONE";
			}
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 68)
		{
			int num = 18;
			if (race == num)
			{
				return "RACEID_NONE";
			}
		}
		if (race == 19)
		{
			return "RACEID_NONE";
		}
		return ((RaceID)race).ToString();
	}
}
