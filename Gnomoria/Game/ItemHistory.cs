using System;
using System.Collections.Generic;
using System.IO;
using GameLibrary;

namespace Game;

public class ItemHistory
{
	private uint mID;

	private string mItemID;

	private string mMaterialID;

	private ItemQuality mQuality;

	protected List<Item> mComponents;

	private string mName;

	private CharacterHistory mCrafterHistory;

	private uint mCrafterID;

	private Dictionary<uint, CharacterHistory> mKills;

	private List<uint> mKillIDs;

	public uint ID
	{
		get
		{
			return mID;
		}
		set
		{
			mID = value;
		}
	}

	public string ItemID => mItemID;

	public string MaterialID => mMaterialID;

	public ItemQuality Quality
	{
		get
		{
			return mQuality;
		}
		set
		{
			SetQuality(value);
		}
	}

	public List<Item> Components => mComponents;

	public CharacterHistory CrafterHistory
	{
		get
		{
			return mCrafterHistory;
		}
		set
		{
			mCrafterHistory = value;
		}
	}

	public Dictionary<uint, CharacterHistory> Kills => mKills;

	public ItemHistory(string id, string materialID, string name = "")
	{
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		mItemID = id;
		mMaterialID = materialID;
		mQuality = ItemQuality.Average;
		mComponents = new List<Item>();
		mName = name;
		mCrafterHistory = null;
		mKills = new Dictionary<uint, CharacterHistory>();
	}

	public ItemHistory(string id, List<Item> components, string name = "")
	{
		mItemID = id;
		mMaterialID = components[0].MaterialID;
		mQuality = ItemQuality.Average;
		mComponents = components;
		mName = name;
		mCrafterHistory = null;
		mKills = new Dictionary<uint, CharacterHistory>();
	}

	public ItemHistory(BinaryReader reader)
	{
		if (GnomanEmpire.Instance.LoadingSaveVersion < 74)
		{
			mItemID = Game.Item.ConvertItemID(reader.ReadInt32(), skipCount: true);
		}
		else
		{
			mItemID = reader.ReadString();
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 75)
		{
			mMaterialID = Map.ConvertMaterialID(reader.ReadInt32());
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 76)
		{
			mMaterialID = Map.ConvertMaterialID_Pre76(reader.ReadString());
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 78)
		{
			mMaterialID = Map.ConvertMaterialID_Pre78(reader.ReadString());
		}
		else
		{
			mMaterialID = reader.ReadString();
		}
		mQuality = (ItemQuality)reader.ReadInt32();
		if (GnomanEmpire.Instance.LoadingSaveVersion <= 10 && mItemID == GameLibrary.ItemID.Bandage.ToString())
		{
			mQuality = ItemQuality.Average;
		}
		mName = reader.ReadString();
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		int num = reader.ReadInt32();
		mComponents = new List<Item>(num);
		for (int i = 0; i < num; i++)
		{
			if (entityManager.Entity(reader.ReadUInt32()) is Item item)
			{
				mComponents.Add(item);
			}
		}
		mCrafterID = reader.ReadUInt32();
		mCrafterHistory = null;
		num = reader.ReadInt32();
		mKillIDs = new List<uint>(num);
		mKills = new Dictionary<uint, CharacterHistory>(num);
		for (int i = 0; i < num; i++)
		{
			mKillIDs.Add(reader.ReadUInt32());
		}
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(mItemID);
		writer.Write(mMaterialID);
		writer.Write((int)mQuality);
		writer.Write(mName);
		writer.Write(mComponents.Count);
		foreach (Item mComponent in mComponents)
		{
			writer.Write(mComponent.ID);
		}
		if (mCrafterHistory == null)
		{
			writer.Write(uint.MaxValue);
		}
		else
		{
			writer.Write(mCrafterHistory.CharacterID);
		}
		writer.Write(mKills.Count);
		foreach (KeyValuePair<uint, CharacterHistory> mKill in mKills)
		{
			writer.Write(mKill.Key);
		}
	}

	public void OnSerializationComplete()
	{
		HistoryManager historyManager = GnomanEmpire.Instance.Region.Fortress.HistoryManager;
		mCrafterHistory = historyManager.History(mCrafterID);
		if (mKillIDs != null)
		{
			foreach (uint mKillID in mKillIDs)
			{
				mKills.Add(mKillID, historyManager.History(mKillID));
			}
		}
		UpdateMaterial();
		UpdateItemID();
	}

	private void UpdateMaterial()
	{
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 18 || !Enum.TryParse<Material>(mMaterialID, out var result))
		{
			return;
		}
		CharacterHistory characterHistory = FindOriginalCrafter();
		if (characterHistory == null || !Enum.TryParse<RaceID>(characterHistory.RaceID, out var result2))
		{
			return;
		}
		switch (result)
		{
		case Material.StandardBone:
			switch (result2)
			{
			case RaceID.Yak:
				ConvertMaterialTo(Material.YakBone);
				break;
			case RaceID.Alpaca:
				ConvertMaterialTo(Material.AlpacaBone);
				break;
			case RaceID.Emu:
				ConvertMaterialTo(Material.EmuBone);
				break;
			case RaceID.HoneyBadger:
				ConvertMaterialTo(Material.HoneyBadgerBone);
				break;
			case RaceID.MonitorLizard:
				ConvertMaterialTo(Material.MonitorLizardBone);
				break;
			case RaceID.Bear:
				ConvertMaterialTo(Material.BearBone);
				break;
			case RaceID.Ogre:
				ConvertMaterialTo(Material.OgreBone);
				break;
			case RaceID.BlueOgre:
				ConvertMaterialTo(Material.TwoHeadedOgreBone);
				break;
			case RaceID.Goblin:
			case RaceID.Spider:
			case RaceID.Golem:
				break;
			}
			break;
		case Material.StandardShell:
			switch (result2)
			{
			case RaceID.Yak:
				ConvertMaterialTo(Material.YakSkull);
				break;
			case RaceID.Alpaca:
				ConvertMaterialTo(Material.AlpacaSkull);
				break;
			case RaceID.Emu:
				ConvertMaterialTo(Material.EmuSkull);
				break;
			case RaceID.HoneyBadger:
				ConvertMaterialTo(Material.HoneyBadgerSkull);
				break;
			case RaceID.MonitorLizard:
				ConvertMaterialTo(Material.MonitorLizardSkull);
				break;
			case RaceID.Bear:
				ConvertMaterialTo(Material.BearSkull);
				break;
			case RaceID.Ogre:
				ConvertMaterialTo(Material.OgreSkull);
				break;
			case RaceID.BlueOgre:
				ConvertMaterialTo(Material.TwoHeadedOgreSkull);
				break;
			case RaceID.Goblin:
			case RaceID.Spider:
			case RaceID.Golem:
				break;
			}
			break;
		case Material.StandardStrongFlesh:
			switch (result2)
			{
			case RaceID.Yak:
				ConvertMaterialTo(Material.YakFlesh);
				break;
			case RaceID.Alpaca:
				ConvertMaterialTo(Material.AlpacaFlesh);
				break;
			case RaceID.Emu:
				ConvertMaterialTo(Material.EmuFlesh);
				break;
			case RaceID.HoneyBadger:
				ConvertMaterialTo(Material.HoneyBadgerFlesh);
				break;
			case RaceID.MonitorLizard:
				ConvertMaterialTo(Material.MonitorLizardFlesh);
				break;
			case RaceID.Bear:
				ConvertMaterialTo(Material.BearFlesh);
				break;
			case RaceID.Ogre:
				ConvertMaterialTo(Material.OgreFlesh);
				break;
			case RaceID.BlueOgre:
				ConvertMaterialTo(Material.TwoHeadedOgreFlesh);
				break;
			case RaceID.Goblin:
			case RaceID.Spider:
			case RaceID.Golem:
				break;
			}
			break;
		case Material.YakHide:
			switch (result2)
			{
			case RaceID.Alpaca:
				ConvertMaterialTo(Material.AlpacaHide);
				break;
			case RaceID.Emu:
				ConvertMaterialTo(Material.EmuHide);
				break;
			case RaceID.HoneyBadger:
				ConvertMaterialTo(Material.HoneyBadgerHide);
				break;
			case RaceID.MonitorLizard:
				ConvertMaterialTo(Material.MonitorLizardHide);
				break;
			case RaceID.Yak:
				break;
			}
			break;
		}
	}

	private void UpdateItemID()
	{
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 73)
		{
			return;
		}
		Item item = Item();
		if (item is AutomatonCore)
		{
			AutomatonSettings automatonSettings = GnomanEmpire.Instance.GameDefs.AutomatonSettings;
			Fortress fortress = GnomanEmpire.Instance.Fortress;
			if (fortress.StockManager.IsItemInStocks(item))
			{
				fortress.RemoveItem(item);
				mItemID = automatonSettings.CoreItemID;
				fortress.AddItem(item);
			}
			else
			{
				mItemID = automatonSettings.CoreItemID;
			}
		}
	}

	private CharacterHistory FindOriginalCrafter()
	{
		if (mComponents.Count == 0)
		{
			if (mCrafterHistory != null)
			{
				return mCrafterHistory;
			}
			return GnomanEmpire.Instance.Region.Fortress.HistoryManager.History(mCrafterID);
		}
		return mComponents[0].History.FindOriginalCrafter();
	}

	private void ConvertMaterialTo(Material material)
	{
		StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
		Item item = Item();
		if (item != null)
		{
			bool flag = false;
			if (stockManager.IsItemInStocks(item))
			{
				stockManager.RemoveItem(item);
				flag = true;
			}
			mMaterialID = material.ToString();
			if (flag)
			{
				stockManager.AddItem(item);
			}
		}
	}

	public string Name()
	{
		return HasUniqueName() ? mName : Game.Item.Name(mItemID, mMaterialID, GnomanEmpire.Instance.EntityManager.Entity(mID) as Item);
	}

	public string GenericName()
	{
		return Game.Item.Name(mItemID, mMaterialID, GnomanEmpire.Instance.EntityManager.Entity(mID) as Item);
	}

	public string MaterialName()
	{
		if (mComponents.Count == 0)
		{
			MaterialProperty materialProperty = GnomanEmpire.Instance.GameDefs.MaterialDef(mMaterialID);
			if (CrafterHistory == null || mItemID == GameLibrary.ItemID.CrossbowBolt.ToString() || mItemID == GameLibrary.ItemID.MusketRound.ToString())
			{
				return materialProperty.Name;
			}
			if (materialProperty.OnlyAddUniqueName)
			{
				if (CrafterHistory.HasUniqueName())
				{
					return $"{CrafterHistory.Name()} {materialProperty.Name}";
				}
				return materialProperty.Name;
			}
			return CrafterHistory.Name();
		}
		return mComponents[0].MaterialName();
	}

	public string MaterialAtIndex(int index)
	{
		if (index < 0 || mComponents.Count == 0)
		{
			return mMaterialID;
		}
		if (index == 0)
		{
			return mComponents[index].MaterialID;
		}
		if (index >= mComponents.Count)
		{
			return mComponents[mComponents.Count - 1].MaterialID;
		}
		int i = 0;
		for (int j = 0; j < index; j++)
		{
			for (i++; i < mComponents.Count && mComponents[i].ItemID == mComponents[i - 1].ItemID; i++)
			{
			}
		}
		return mComponents[i].MaterialID;
	}

	public void FillTemplateMaterials(out string[] templateMaterialIDs)
	{
		List<string> list = new List<string>();
		int i = 0;
		while (i < mComponents.Count)
		{
			list.Add(mComponents[i++].MaterialID);
			for (; i < mComponents.Count && mComponents[i].ItemID == mComponents[i - 1].ItemID; i++)
			{
			}
		}
		templateMaterialIDs = new string[list.Count];
		list.CopyTo(templateMaterialIDs);
	}

	public void SetName(string name)
	{
		mName = name;
	}

	public bool HasUniqueName()
	{
		return mName != "";
	}

	public Item Item()
	{
		return GnomanEmpire.Instance.EntityManager.Entity(mID) as Item;
	}

	public void Killed(Character victim)
	{
		mKills.Add(victim.ID, victim.History);
		if (!HasUniqueName() && mKills.Count >= 10)
		{
			string text = GenericName();
			text = ((!LanguageSettings.IsLowerCaseVowel(text[0])) ? ("A " + text) : ("An " + text));
			GnomanEmpire.Instance.World.NotificationManager.AddNotification($"{text} has become {ItemDef.CraftedText(ItemQuality.Legendary)}");
			StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
			Item item = Item();
			if (stockManager.IsItemInStocks(item))
			{
				Fortress fortress = GnomanEmpire.Instance.Fortress;
				fortress.RemoveItem(item);
				Quality = ItemQuality.Legendary;
				fortress.AddItem(item);
			}
			else
			{
				Quality = ItemQuality.Legendary;
			}
		}
	}

	private void SetQuality(ItemQuality quality)
	{
		mQuality = quality;
		if (mQuality == ItemQuality.Legendary && !HasUniqueName())
		{
			Faction playerFaction = GnomanEmpire.Instance.World.AIDirector.PlayerFaction;
			SetName(GnomanEmpire.Instance.GameDefs.LanguageSettings.RandomItemName(playerFaction.FactionDef.LanguageID, mItemID));
		}
	}
}
