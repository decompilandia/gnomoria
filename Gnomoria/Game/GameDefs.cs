using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class GameDefs
{
	private class TextureNode
	{
		public TextureNode Left = null;

		public TextureNode Right = null;

		public Rectangle Rect;

		public bool Open = true;

		public TextureNode Insert(Rectangle sourceRect)
		{
			if (Left != null)
			{
				TextureNode textureNode = Left.Insert(sourceRect);
				if (textureNode != null)
				{
					return textureNode;
				}
				return Right.Insert(sourceRect);
			}
			if (!Open)
			{
				return null;
			}
			if (sourceRect.Width > Rect.Width || sourceRect.Height > Rect.Height)
			{
				return null;
			}
			if (Rect.Width == sourceRect.Width && Rect.Height == sourceRect.Height)
			{
				return this;
			}
			Left = new TextureNode();
			Right = new TextureNode();
			int num = Rect.Width - sourceRect.Width;
			int num2 = Rect.Height - sourceRect.Height;
			if (num > num2)
			{
				Left.Rect = new Rectangle(Rect.Left, Rect.Top, sourceRect.Width, Rect.Height);
				Right.Rect = new Rectangle(Rect.Left + sourceRect.Width, Rect.Top, Rect.Width - sourceRect.Width, Rect.Height);
			}
			else
			{
				Left.Rect = new Rectangle(Rect.Left, Rect.Top, Rect.Width, sourceRect.Height);
				Right.Rect = new Rectangle(Rect.Left, Rect.Top + sourceRect.Height, Rect.Width, Rect.Height - sourceRect.Height);
			}
			return Left.Insert(sourceRect);
		}
	}

	private List<ModFolder> mModFolders;

	private List<ModFolder> mOrderedModFolders;

	private Dictionary<string, ItemDef> mItemDefs;

	private Dictionary<string, WorkshopDef> mWorkshopDefs;

	private Dictionary<string, ConstructionDef> mConstructionDefs;

	private Dictionary<string, SpriteDef> mSpriteDefs;

	private Dictionary<string, Texture2D> mSourceTextures;

	private Texture2D mTilesheet;

#if ANDROID
	private TextureBackup mTilesheetBackup;
#endif

	private Dictionary<string, MaterialProperty> mMaterialDefs;

	private List<string> mMaterials;

	private ItemSettings mItemSettings;

	private RightClickMenuSettings mRightClickMenuSettings;

	private StockMenuSettings mStockMenuSettings;

	private UniformSettings mUniformSettings;

	private ConstructionSettings mConstructionSettings;

	private WorkshopSettings mWorkshopSettings;

	private DesignationSettings mDesignationSettings;

	private ProspectorSettings mProspectorSettings;

	private CharacterSettings mCharacterSettings;

	private AutomatonSettings mAutomatonSettings;

	private GoblinSettings mGoblinSettings;

	private MantSettings mMantSettings;

	private GolemSettings mGolemSettings;

	private GrassSettings mGrassSettings;

	private BloodSettings mBloodSettings;

	private TerrainSettings mTerrainSettings;

	private JobSettings mJobSettings;

	private NewGameSettings mNewGameSettings;

	private Dictionary<string, PlantDef> mPlantDefs;

	private PlantSettings mPlantSettings;

	private Dictionary<string, LiquidDef> mLiquidDefs;

	private LiquidSettings mLiquidSettings;

	private Dictionary<string, StorageDef> mStorageDefs;

	private Dictionary<string, AmmoDef> mAmmoDefs;

	private Dictionary<string, MechanismDef> mMechanismDefs;

	private MechanismSettings mMechanismSettings;

	private Dictionary<string, TrapDef> mTrapDefs;

	private Dictionary<string, ResearchDef> mResearchDefs;

	private Dictionary<string, BlueprintDef> mBlueprintDefs;

	private LanguageSettings mLanguageSettings;

	private Dictionary<string, SkillDef> mSkillDefs;

	private ProfessionMenuSettings mProfessionMenuSettings;

	private Dictionary<string, RaceDef> mRaceDefs;

	private Dictionary<string, FactionDef> mFactionDefs;

	private Dictionary<string, BodyPartDef> mBodyPartDefs;

	private Dictionary<string, BodyDef> mBodyDefs;

	private StringBuilder mLog;

	public List<ModFolder> ModFolders => mModFolders;

	public ModFolder BaseModFolder => mModFolders[0];

	public Dictionary<string, ItemDef> ItemDefs => mItemDefs;

	public Dictionary<string, WorkshopDef> WorkshopDefs => mWorkshopDefs;

	public Texture2D Tilesheet => mTilesheet;

	public Dictionary<string, MaterialProperty> Materials => mMaterialDefs;

	public ItemSettings ItemSettings => mItemSettings;

	public RightClickMenuSettings RightClickMenuSettings => mRightClickMenuSettings;

	public StockMenuSettings StockMenuSettings => mStockMenuSettings;

	public UniformSettings UniformSettings => mUniformSettings;

	public ConstructionSettings ConstructionSettings => mConstructionSettings;

	public WorkshopSettings WorkshopSettings => mWorkshopSettings;

	public DesignationSettings DesignationSettings => mDesignationSettings;

	public ProspectorSettings ProspectorSettings => mProspectorSettings;

	public CharacterSettings CharacterSettings => mCharacterSettings;

	public AutomatonSettings AutomatonSettings => mAutomatonSettings;

	public GoblinSettings GoblinSettings => mGoblinSettings;

	public MantSettings MantSettings => mMantSettings;

	public GolemSettings GolemSettings => mGolemSettings;

	public GrassSettings GrassSettings => mGrassSettings;

	public BloodSettings BloodSettings => mBloodSettings;

	public TerrainSettings TerrainSettings => mTerrainSettings;

	public JobSettings JobSettings => mJobSettings;

	public NewGameSettings NewGameSettings => mNewGameSettings;

	public PlantSettings PlantSettings => mPlantSettings;

	public Dictionary<string, LiquidDef> LiquidDefs => mLiquidDefs;

	public LiquidSettings LiquidSettings => mLiquidSettings;

	public MechanismSettings MechanismSettings => mMechanismSettings;

	public Dictionary<string, ResearchDef> ResearchDefs => mResearchDefs;

	public Dictionary<string, BlueprintDef> BlueprintDefs => mBlueprintDefs;

	public LanguageSettings LanguageSettings => mLanguageSettings;

	public Dictionary<string, SkillDef> SkillDefs => mSkillDefs;

	public ProfessionMenuSettings ProfessionMenuSettings => mProfessionMenuSettings;

	public Dictionary<string, RaceDef> RaceDefs => mRaceDefs;

	public Dictionary<string, FactionDef> FactionDefs => mFactionDefs;

	public Dictionary<string, BodyPartDef> BodyPartDefs => mBodyPartDefs;

	public Dictionary<string, BodyDef> BodyDefs => mBodyDefs;

	public StringBuilder Log => mLog;

	public GameDefs()
	{
		mItemSettings = new ItemSettings();
		mUniformSettings = new UniformSettings();
		mConstructionSettings = new ConstructionSettings();
		mTerrainSettings = new TerrainSettings();
		mJobSettings = new JobSettings();
		mMechanismSettings = new MechanismSettings();
		mLog = new StringBuilder();
		mModFolders = new List<ModFolder>();
		mModFolders.Add(new ModFolder());
	}

	public void ReadDefs(bool packTexture = true)
	{
		mOrderedModFolders = new List<ModFolder>();
		mLog.Clear();
		mLog.AppendLine($"Reading mod '{BaseModFolder.Folder}'...");
		mLog.AppendLine();
		BuildOrderedMods();
		ReadItemDefs();
		ReadMaterialDefs();
		ReadWorkshopDefs();
		ReadConstructionDefs();
		ReadSpriteDefs();
		if (packTexture)
		{
			PackTextures();
		}
		ReadPlantDefs();
		ReadLiquidDefs();
		ReadStorageDefs();
		ReadAmmoDefs();
		ReadMechanismDefs();
		ReadTrapDefs();
		ReadResearchDefs();
		ReadBlueprintDefs();
		ReadSkillDefs();
		ReadRaceDefs();
		ReadFactionDefs();
		ReadBodyPartDefs();
		ReadBodyDefs();
		ReadItemSettings();
		PopulateDefaultWeapon();
		ReadRightClickMenuSettings();
		ReadStockMenuSettings();
		ReadUniformSettings();
		ReadConstructionSettings();
		ReadWorkshopSettings();
		ReadProspectorSettings();
		ReadDesignationSettings();
		ReadCharacterSettings();
		ReadGoblinSettings();
		ReadMantSettings();
		ReadGolemSettings();
		ReadAutomatonSettings();
		ReadGrassSettings();
		ReadBloodSettings();
		ReadTerrainSettings();
		ReadJobSettings();
		ReadNewGameSettings();
		ReadPlantSettings();
		ReadLiquidSettings();
		ReadMechanismSettings();
		ReadLanguageSettings();
		ReadProfessionMenuSettings();
		mLog.AppendLine();
		mLog.AppendLine("...finished reading mod");
		WriteLog();
		mLog.Clear();
	}

	private void ReadItemDefs()
	{
		mItemDefs = new Dictionary<string, ItemDef>();
		string text = "Data/Objects/items";
		if (IsVanillaFile(text, out var newPath))
		{
			mLog.AppendLine("Reading vanilla items.xml");
			ItemDef[] array = GnomanEmpire.Instance.Content.Load<ItemDef[]>(text);
			ItemDef[] array2 = array;
			foreach (ItemDef itemDef in array2)
			{
				AddItemDef(itemDef);
			}
		}
		else
		{
			ParseItemDefs(newPath);
		}
		foreach (ModFolder mOrderedModFolder in mOrderedModFolders)
		{
			ParseItemDefs(GenerateFilePath(text, mOrderedModFolder.Folder, addExtension: true, mOrderedModFolder.SteamWorkshopItemID));
		}
	}

	private void ParseItemDefs(string path)
	{
		if (!File.Exists(path))
		{
			return;
		}
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		mLog.AppendLine($"Reading {path}");
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			if (childNode.Name == "Item")
			{
				AddItemDef(GameLibrary.ItemDef.ParseXML(childNode));
			}
		}
	}

	private void AddItemDef(ItemDef itemDef)
	{
		if (!mItemDefs.ContainsKey(itemDef.ID))
		{
			mItemDefs.Add(itemDef.ID, itemDef);
		}
		else
		{
			mLog.AppendLine($"\tIgnoring duplicate key: {itemDef.ID}");
		}
	}

	private void ReadMaterialDefs()
	{
		mMaterialDefs = new Dictionary<string, MaterialProperty>();
		mMaterials = new List<string>();
		string text = "Data/material";
		if (IsVanillaFile(text, out var newPath))
		{
			mLog.AppendLine("Reading vanilla material.xml");
			MaterialProperty[] array = GnomanEmpire.Instance.Content.Load<MaterialProperty[]>(text);
			MaterialProperty[] array2 = array;
			foreach (MaterialProperty materialDef in array2)
			{
				AddMaterialDef(materialDef);
			}
		}
		else
		{
			ParseMaterialDefs(newPath);
		}
		foreach (ModFolder mOrderedModFolder in mOrderedModFolders)
		{
			ParseMaterialDefs(GenerateFilePath(text, mOrderedModFolder.Folder, addExtension: true, mOrderedModFolder.SteamWorkshopItemID));
		}
	}

	private void ParseMaterialDefs(string path)
	{
		if (!File.Exists(path))
		{
			return;
		}
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		mLog.AppendLine($"Reading {path}");
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			if (childNode.Name == "Item")
			{
				AddMaterialDef(MaterialProperty.ParseXML(childNode));
			}
		}
	}

	private void AddMaterialDef(MaterialProperty materialDef)
	{
		if (!mMaterialDefs.ContainsKey(materialDef.ID))
		{
			mMaterialDefs.Add(materialDef.ID, materialDef);
			mMaterials.Add(materialDef.ID);
		}
		else
		{
			mLog.AppendLine($"\tIgnoring duplicate key: {materialDef.ID}");
		}
	}

	private void ReadWorkshopDefs()
	{
		mWorkshopDefs = new Dictionary<string, WorkshopDef>();
		string text = "Data/Objects/workshops";
		if (IsVanillaFile(text, out var newPath))
		{
			mLog.AppendLine("Reading vanilla workshops.xml");
			WorkshopDef[] array = GnomanEmpire.Instance.Content.Load<WorkshopDef[]>(text);
			WorkshopDef[] array2 = array;
			foreach (WorkshopDef workshopDef in array2)
			{
				AddWorkshopDef(workshopDef);
			}
		}
		else
		{
			ParseWorkshopDefs(newPath);
		}
		foreach (ModFolder mOrderedModFolder in mOrderedModFolders)
		{
			ParseWorkshopDefs(GenerateFilePath(text, mOrderedModFolder.Folder, addExtension: true, mOrderedModFolder.SteamWorkshopItemID));
		}
	}

	private void ParseWorkshopDefs(string path)
	{
		if (!File.Exists(path))
		{
			return;
		}
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		mLog.AppendLine($"Reading {path}");
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			if (childNode.Name == "Item")
			{
				AddWorkshopDef(GameLibrary.WorkshopDef.ParseXML(childNode));
			}
		}
	}

	private void AddWorkshopDef(WorkshopDef workshopDef)
	{
		if (!mWorkshopDefs.TryGetValue(workshopDef.ID, out var value))
		{
			WorkshopDef workshopDef2 = new WorkshopDef();
			workshopDef2.Copy(workshopDef);
			mWorkshopDefs.Add(workshopDef.ID, workshopDef2);
		}
		else
		{
			value.CraftableItems = value.CraftableItems.Concat(workshopDef.CraftableItems).ToArray();
			mLog.AppendLine($"\tMerging workshop with key: {workshopDef.ID}");
		}
	}

	private void ReadConstructionDefs()
	{
		mConstructionDefs = new Dictionary<string, ConstructionDef>();
		string text = "Data/Objects/constructions";
		if (IsVanillaFile(text, out var newPath))
		{
			mLog.AppendLine("Reading vanilla constructions.xml");
			ConstructionDef[] array = GnomanEmpire.Instance.Content.Load<ConstructionDef[]>(text);
			ConstructionDef[] array2 = array;
			foreach (ConstructionDef constructionDef in array2)
			{
				AddConstructionDef(constructionDef);
			}
		}
		else
		{
			ParseConstructionDefs(newPath);
		}
		foreach (ModFolder mOrderedModFolder in mOrderedModFolders)
		{
			ParseConstructionDefs(GenerateFilePath(text, mOrderedModFolder.Folder, addExtension: true, mOrderedModFolder.SteamWorkshopItemID));
		}
	}

	private void ParseConstructionDefs(string path)
	{
		if (!File.Exists(path))
		{
			return;
		}
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		mLog.AppendLine($"Reading {path}");
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			if (childNode.Name == "Item")
			{
				AddConstructionDef(GameLibrary.ConstructionDef.ParseXML(childNode));
			}
		}
	}

	private void AddConstructionDef(ConstructionDef constructionDef)
	{
		if (!mConstructionDefs.ContainsKey(constructionDef.ID))
		{
			mConstructionDefs.Add(constructionDef.ID, constructionDef);
		}
		else
		{
			mLog.AppendLine($"\tIgnoring duplicate key: {constructionDef.ID}");
		}
	}

	private void ReadSpriteDefs()
	{
		mSpriteDefs = new Dictionary<string, SpriteDef>();
		mSourceTextures = new Dictionary<string, Texture2D>();
		string text = "Data/sprites";
		if (IsVanillaFile(text, out var newPath))
		{
			mLog.AppendLine("Reading vanilla sprites.xml");
			SpriteDef[] array = GnomanEmpire.Instance.Content.Load<SpriteDef[]>(text);
			SpriteDef[] array2 = array;
			foreach (SpriteDef spriteDef in array2)
			{
				AddSpriteDef(spriteDef, GamePaths.ContentRoot, BaseModFolder.SteamWorkshopItemID);
			}
		}
		else if (BaseModFolder.SteamWorkshopItemID == 0)
		{
			ParseSpriteDefs(newPath, "Mods/" + BaseModFolder.Folder, BaseModFolder.SteamWorkshopItemID);
		}
		else
		{
			ParseSpriteDefs(newPath, BaseModFolder.Folder, BaseModFolder.SteamWorkshopItemID);
		}
		foreach (ModFolder mOrderedModFolder in mOrderedModFolders)
		{
			ParseSpriteDefs(GenerateFilePath(text, mOrderedModFolder.Folder, addExtension: true, mOrderedModFolder.SteamWorkshopItemID), mOrderedModFolder.Folder, mOrderedModFolder.SteamWorkshopItemID);
		}
	}

	private void ParseSpriteDefs(string path, string folder, ulong workshopItemID)
	{
		if (!File.Exists(path))
		{
			return;
		}
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		mLog.AppendLine($"Reading {path}");
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			if (childNode.Name == "Item")
			{
				AddSpriteDef(GameLibrary.SpriteDef.ParseXML(childNode), folder, workshopItemID);
			}
		}
	}

	private void AddSpriteDef(SpriteDef spriteDef, string folder, ulong workshopItemID)
	{
		if (!mSpriteDefs.ContainsKey(spriteDef.SpriteID))
		{
			SpriteDef spriteDef2 = GameLibrary.SpriteDef.Copy(spriteDef);
			spriteDef2.SpritePath = folder + "/Sprites/" + spriteDef2.SpritePath;
			spriteDef2.SpritePath = spriteDef2.SpritePath.Replace("\\", "/");
			mSpriteDefs.Add(spriteDef.SpriteID, spriteDef2);
			LoadTexture(spriteDef2.SpritePath);
		}
		else
		{
			mLog.AppendLine($"\tIgnoring duplicate key: {spriteDef.SpriteID}");
		}
	}

	private void ReadPlantDefs()
	{
		mPlantDefs = new Dictionary<string, PlantDef>();
		string text = "Data/Objects/plant";
		if (IsVanillaFile(text, out var newPath))
		{
			mLog.AppendLine("Reading vanilla plant.xml");
			PlantDef[] array = GnomanEmpire.Instance.Content.Load<PlantDef[]>(text);
			PlantDef[] array2 = array;
			foreach (PlantDef plantDef in array2)
			{
				AddPlantDef(plantDef);
			}
		}
		else
		{
			ParsePlantDefs(newPath);
		}
		foreach (ModFolder mOrderedModFolder in mOrderedModFolders)
		{
			ParsePlantDefs(GenerateFilePath(text, mOrderedModFolder.Folder, addExtension: true, mOrderedModFolder.SteamWorkshopItemID));
		}
	}

	private void ParsePlantDefs(string path)
	{
		if (!File.Exists(path))
		{
			return;
		}
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		mLog.AppendLine($"Reading {path}");
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			if (childNode.Name == "Item")
			{
				AddPlantDef(GameLibrary.PlantDef.ParseXML(childNode));
			}
		}
	}

	private void AddPlantDef(PlantDef plantDef)
	{
		if (!mPlantDefs.ContainsKey(plantDef.PlantID))
		{
			mPlantDefs.Add(plantDef.PlantID, plantDef);
		}
		else
		{
			mLog.AppendLine($"\tIgnoring duplicate key: {plantDef.PlantID}");
		}
	}

	private void ReadLiquidDefs()
	{
		mLiquidDefs = new Dictionary<string, LiquidDef>();
		string text = "Data/Objects/liquid";
		if (IsVanillaFile(text, out var newPath))
		{
			mLog.AppendLine("Reading vanilla liquid.xml");
			LiquidDef[] array = GnomanEmpire.Instance.Content.Load<LiquidDef[]>(text);
			LiquidDef[] array2 = array;
			foreach (LiquidDef liquidDef in array2)
			{
				AddLiquidDef(liquidDef);
			}
		}
		else
		{
			ParseLiquidDefs(newPath);
		}
		foreach (ModFolder mOrderedModFolder in mOrderedModFolders)
		{
			ParseLiquidDefs(GenerateFilePath(text, mOrderedModFolder.Folder, addExtension: true, mOrderedModFolder.SteamWorkshopItemID));
		}
	}

	private void ParseLiquidDefs(string path)
	{
		if (!File.Exists(path))
		{
			return;
		}
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		mLog.AppendLine($"Reading {path}");
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			if (childNode.Name == "Item")
			{
				AddLiquidDef(GameLibrary.LiquidDef.ParseXML(childNode));
			}
		}
	}

	private void AddLiquidDef(LiquidDef liquidDef)
	{
		if (!mLiquidDefs.ContainsKey(liquidDef.LiquidID))
		{
			mLiquidDefs.Add(liquidDef.LiquidID, liquidDef);
		}
		else
		{
			mLog.AppendLine($"\tIgnoring duplicate key: {liquidDef.LiquidID}");
		}
	}

	private void ReadStorageDefs()
	{
		mStorageDefs = new Dictionary<string, StorageDef>();
		string text = "Data/Objects/storage";
		if (IsVanillaFile(text, out var newPath))
		{
			mLog.AppendLine("Reading vanilla storage.xml");
			StorageDef[] array = GnomanEmpire.Instance.Content.Load<StorageDef[]>(text);
			StorageDef[] array2 = array;
			foreach (StorageDef storageDef in array2)
			{
				AddStorageDef(storageDef);
			}
		}
		else
		{
			ParseStorageDefs(newPath);
		}
		foreach (ModFolder mOrderedModFolder in mOrderedModFolders)
		{
			ParseStorageDefs(GenerateFilePath(text, mOrderedModFolder.Folder, addExtension: true, mOrderedModFolder.SteamWorkshopItemID));
		}
	}

	private void ParseStorageDefs(string path)
	{
		if (!File.Exists(path))
		{
			return;
		}
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		mLog.AppendLine($"Reading {path}");
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			if (childNode.Name == "Item")
			{
				AddStorageDef(GameLibrary.StorageDef.ParseXML(childNode));
			}
		}
	}

	private void AddStorageDef(StorageDef storageDef)
	{
		if (!mStorageDefs.TryGetValue(storageDef.StorageID, out var value))
		{
			mStorageDefs.Add(storageDef.StorageID, storageDef);
			return;
		}
		foreach (string allowedItem in storageDef.AllowedItems.AllowedItems)
		{
			value.AllowedItems.AddItem(allowedItem);
		}
		mLog.AppendLine($"\tMerging storage with key: {storageDef.StorageID}");
	}

	private void ReadAmmoDefs()
	{
		mAmmoDefs = new Dictionary<string, AmmoDef>();
		string text = "Data/Objects/ammo";
		if (IsVanillaFile(text, out var newPath))
		{
			mLog.AppendLine("Reading vanilla ammo.xml");
			AmmoDef[] array = GnomanEmpire.Instance.Content.Load<AmmoDef[]>(text);
			AmmoDef[] array2 = array;
			foreach (AmmoDef ammoDef in array2)
			{
				AddAmmoDef(ammoDef);
			}
		}
		else
		{
			ParseAmmoDefs(newPath);
		}
		foreach (ModFolder mOrderedModFolder in mOrderedModFolders)
		{
			ParseAmmoDefs(GenerateFilePath(text, mOrderedModFolder.Folder, addExtension: true, mOrderedModFolder.SteamWorkshopItemID));
		}
	}

	private void ParseAmmoDefs(string path)
	{
		if (!File.Exists(path))
		{
			return;
		}
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		mLog.AppendLine($"Reading {path}");
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			if (childNode.Name == "Item")
			{
				AddAmmoDef(GameLibrary.AmmoDef.ParseXML(childNode));
			}
		}
	}

	private void AddAmmoDef(AmmoDef ammoDef)
	{
		if (!mAmmoDefs.ContainsKey(ammoDef.AmmoID))
		{
			mAmmoDefs.Add(ammoDef.AmmoID, ammoDef);
		}
		else
		{
			mLog.AppendLine($"\tIgnoring duplicate key: {ammoDef.AmmoID}");
		}
	}

	private void ReadMechanismDefs()
	{
		mMechanismDefs = new Dictionary<string, MechanismDef>();
		string text = "Data/Objects/mechanism";
		if (IsVanillaFile(text, out var newPath))
		{
			mLog.AppendLine("Reading vanilla mechanism.xml");
			MechanismDef[] array = GnomanEmpire.Instance.Content.Load<MechanismDef[]>(text);
			MechanismDef[] array2 = array;
			foreach (MechanismDef mechanismDef in array2)
			{
				AddMechanismDef(mechanismDef);
			}
		}
		else
		{
			ParseMechanismDefs(newPath);
		}
		foreach (ModFolder mOrderedModFolder in mOrderedModFolders)
		{
			ParseMechanismDefs(GenerateFilePath(text, mOrderedModFolder.Folder, addExtension: true, mOrderedModFolder.SteamWorkshopItemID));
		}
	}

	private void ParseMechanismDefs(string path)
	{
		if (!File.Exists(path))
		{
			return;
		}
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		mLog.AppendLine($"Reading {path}");
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			if (childNode.Name == "Item")
			{
				AddMechanismDef(GameLibrary.MechanismDef.ParseXML(childNode));
			}
		}
	}

	private void AddMechanismDef(MechanismDef mechanismDef)
	{
		if (!mMechanismDefs.ContainsKey(mechanismDef.MechanismID))
		{
			mMechanismDefs.Add(mechanismDef.MechanismID, mechanismDef);
		}
		else
		{
			mLog.AppendLine($"\tIgnoring duplicate key: {mechanismDef.MechanismID}");
		}
	}

	private void ReadTrapDefs()
	{
		mTrapDefs = new Dictionary<string, TrapDef>();
		string text = "Data/Objects/trap";
		if (IsVanillaFile(text, out var newPath))
		{
			mLog.AppendLine("Reading vanilla trap.xml");
			TrapDef[] array = GnomanEmpire.Instance.Content.Load<TrapDef[]>(text);
			TrapDef[] array2 = array;
			foreach (TrapDef trapDef in array2)
			{
				AddTrapDef(trapDef);
			}
		}
		else
		{
			ParseTrapDefs(newPath);
		}
		foreach (ModFolder mOrderedModFolder in mOrderedModFolders)
		{
			ParseTrapDefs(GenerateFilePath(text, mOrderedModFolder.Folder, addExtension: true, mOrderedModFolder.SteamWorkshopItemID));
		}
	}

	private void ParseTrapDefs(string path)
	{
		if (!File.Exists(path))
		{
			return;
		}
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		mLog.AppendLine($"Reading {path}");
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			if (childNode.Name == "Item")
			{
				AddTrapDef(GameLibrary.TrapDef.ParseXML(childNode));
			}
		}
	}

	private void AddTrapDef(TrapDef trapDef)
	{
		if (!mTrapDefs.ContainsKey(trapDef.TrapID))
		{
			mTrapDefs.Add(trapDef.TrapID, trapDef);
		}
		else
		{
			mLog.AppendLine($"\tIgnoring duplicate key: {trapDef.TrapID}");
		}
	}

	private void ReadResearchDefs()
	{
		mResearchDefs = new Dictionary<string, ResearchDef>();
		string text = "Data/Objects/research";
		if (IsVanillaFile(text, out var newPath))
		{
			mLog.AppendLine("Reading vanilla research.xml");
			ResearchDef[] array = GnomanEmpire.Instance.Content.Load<ResearchDef[]>(text);
			ResearchDef[] array2 = array;
			foreach (ResearchDef researchDef in array2)
			{
				AddResearchDef(researchDef);
			}
		}
		else
		{
			ParseResearchDefs(newPath);
		}
		foreach (ModFolder mOrderedModFolder in mOrderedModFolders)
		{
			ParseResearchDefs(GenerateFilePath(text, mOrderedModFolder.Folder, addExtension: true, mOrderedModFolder.SteamWorkshopItemID));
		}
	}

	private void ParseResearchDefs(string path)
	{
		if (!File.Exists(path))
		{
			return;
		}
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		mLog.AppendLine($"Reading {path}");
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			if (childNode.Name == "Item")
			{
				AddResearchDef(GameLibrary.ResearchDef.ParseXML(childNode));
			}
		}
	}

	private void AddResearchDef(ResearchDef researchDef)
	{
		if (!mResearchDefs.ContainsKey(researchDef.ResearchID))
		{
			mResearchDefs.Add(researchDef.ResearchID, researchDef);
		}
		else
		{
			mLog.AppendLine($"\tIgnoring duplicate key: {researchDef.ResearchID}");
		}
	}

	private void ReadBlueprintDefs()
	{
		mBlueprintDefs = new Dictionary<string, BlueprintDef>();
		string text = "Data/Objects/blueprint";
		if (IsVanillaFile(text, out var newPath))
		{
			mLog.AppendLine("Reading vanilla blueprint.xml");
			BlueprintDef[] array = GnomanEmpire.Instance.Content.Load<BlueprintDef[]>(text);
			BlueprintDef[] array2 = array;
			foreach (BlueprintDef blueprintDef in array2)
			{
				AddBlueprintDef(blueprintDef);
			}
		}
		else
		{
			ParseBluePrintDefs(newPath);
		}
		foreach (ModFolder mOrderedModFolder in mOrderedModFolders)
		{
			ParseBluePrintDefs(GenerateFilePath(text, mOrderedModFolder.Folder, addExtension: true, mOrderedModFolder.SteamWorkshopItemID));
		}
	}

	private void ParseBluePrintDefs(string path)
	{
		if (!File.Exists(path))
		{
			return;
		}
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		mLog.AppendLine($"Reading {path}");
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			if (childNode.Name == "Item")
			{
				AddBlueprintDef(GameLibrary.BlueprintDef.ParseXML(childNode));
			}
		}
	}

	private void AddBlueprintDef(BlueprintDef blueprintDef)
	{
		if (!mBlueprintDefs.ContainsKey(blueprintDef.BlueprintID))
		{
			mBlueprintDefs.Add(blueprintDef.BlueprintID, blueprintDef);
		}
		else
		{
			mLog.AppendLine($"\tIgnoring duplicate key: {blueprintDef.BlueprintID}");
		}
	}

	private void ReadSkillDefs()
	{
		mSkillDefs = new Dictionary<string, SkillDef>();
		string text = "Data/Characters/skill";
		if (IsVanillaFile(text, out var newPath))
		{
			mLog.AppendLine("Reading vanilla skill.xml");
			SkillDef[] array = GnomanEmpire.Instance.Content.Load<SkillDef[]>(text);
			SkillDef[] array2 = array;
			foreach (SkillDef skillDef in array2)
			{
				AddSkillDef(skillDef);
			}
		}
		else
		{
			ParseSkillDefs(newPath);
		}
		foreach (ModFolder mOrderedModFolder in mOrderedModFolders)
		{
			ParseSkillDefs(GenerateFilePath(text, mOrderedModFolder.Folder, addExtension: true, mOrderedModFolder.SteamWorkshopItemID));
		}
	}

	private void ParseSkillDefs(string path)
	{
		if (!File.Exists(path))
		{
			return;
		}
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		mLog.AppendLine($"Reading {path}");
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			if (childNode.Name == "Item")
			{
				AddSkillDef(GameLibrary.SkillDef.ParseXML(childNode));
			}
		}
	}

	private void AddSkillDef(SkillDef skillDef)
	{
		if (!mSkillDefs.ContainsKey(skillDef.ID))
		{
			mSkillDefs.Add(skillDef.ID, skillDef);
		}
		else
		{
			mLog.AppendLine($"\tIgnoring duplicate key: {skillDef.ID}");
		}
	}

	private void ReadRaceDefs()
	{
		mRaceDefs = new Dictionary<string, RaceDef>();
		string text = "Data/Characters/race";
		if (IsVanillaFile(text, out var newPath))
		{
			mLog.AppendLine("Reading vanilla race.xml");
			RaceDef[] array = GnomanEmpire.Instance.Content.Load<RaceDef[]>(text);
			RaceDef[] array2 = array;
			foreach (RaceDef raceDef in array2)
			{
				AddRaceDef(raceDef);
			}
		}
		else
		{
			ParseRaceDefs(newPath);
		}
		foreach (ModFolder mOrderedModFolder in mOrderedModFolders)
		{
			ParseRaceDefs(GenerateFilePath(text, mOrderedModFolder.Folder, addExtension: true, mOrderedModFolder.SteamWorkshopItemID));
		}
	}

	private void ParseRaceDefs(string path)
	{
		if (!File.Exists(path))
		{
			return;
		}
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		mLog.AppendLine($"Reading {path}");
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			if (childNode.Name == "Item")
			{
				AddRaceDef(GameLibrary.RaceDef.ParseXML(childNode));
			}
		}
	}

	private void AddRaceDef(RaceDef raceDef)
	{
		if (!mRaceDefs.ContainsKey(raceDef.ID))
		{
			mRaceDefs.Add(raceDef.ID, raceDef);
		}
		else
		{
			mLog.AppendLine($"\tIgnoring duplicate key: {raceDef.ID}");
		}
	}

	private void ReadFactionDefs()
	{
		mFactionDefs = new Dictionary<string, FactionDef>();
		string text = "Data/Characters/faction";
		if (IsVanillaFile(text, out var newPath))
		{
			mLog.AppendLine("Reading vanilla faction.xml");
			FactionDef[] array = GnomanEmpire.Instance.Content.Load<FactionDef[]>(text);
			FactionDef[] array2 = array;
			foreach (FactionDef factionDef in array2)
			{
				AddFactionDef(factionDef);
			}
		}
		else
		{
			ParseFactionDefs(newPath);
		}
		foreach (ModFolder mOrderedModFolder in mOrderedModFolders)
		{
			ParseFactionDefs(GenerateFilePath(text, mOrderedModFolder.Folder, addExtension: true, mOrderedModFolder.SteamWorkshopItemID));
		}
	}

	private void ParseFactionDefs(string path)
	{
		if (!File.Exists(path))
		{
			return;
		}
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		mLog.AppendLine($"Reading {path}");
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			if (childNode.Name == "Item")
			{
				AddFactionDef(GameLibrary.FactionDef.ParseXML(childNode));
			}
		}
	}

	private void AddFactionDef(FactionDef factionDef)
	{
		if (!mFactionDefs.TryGetValue(factionDef.ID, out var value))
		{
			mFactionDefs.Add(factionDef.ID, factionDef);
			return;
		}
		mLog.AppendLine($"\tMerging squads in Faction with key: {factionDef.ID}");
		foreach (SquadDef squad in factionDef.Squads)
		{
			value.Squads.Add(squad);
		}
	}

	private void ReadBodyPartDefs()
	{
		mBodyPartDefs = new Dictionary<string, BodyPartDef>();
		string text = "Data/Characters/bodypart";
		if (IsVanillaFile(text, out var newPath))
		{
			mLog.AppendLine("Reading vanilla bodypart.xml");
			BodyPartDef[] array = GnomanEmpire.Instance.Content.Load<BodyPartDef[]>(text);
			BodyPartDef[] array2 = array;
			foreach (BodyPartDef bodyPartDef in array2)
			{
				AddBodyPartDef(bodyPartDef);
			}
		}
		else
		{
			ParseBodyPartDefs(newPath);
		}
		foreach (ModFolder mOrderedModFolder in mOrderedModFolders)
		{
			ParseBodyPartDefs(GenerateFilePath(text, mOrderedModFolder.Folder, addExtension: true, mOrderedModFolder.SteamWorkshopItemID));
		}
	}

	private void ParseBodyPartDefs(string path)
	{
		if (!File.Exists(path))
		{
			return;
		}
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		mLog.AppendLine($"Reading {path}");
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			if (childNode.Name == "Item")
			{
				AddBodyPartDef(GameLibrary.BodyPartDef.ParseXML(childNode));
			}
		}
	}

	private void AddBodyPartDef(BodyPartDef bodyPartDef)
	{
		if (!mBodyPartDefs.ContainsKey(bodyPartDef.ID))
		{
			mBodyPartDefs.Add(bodyPartDef.ID, bodyPartDef);
		}
		else
		{
			mLog.AppendLine($"\tIgnoring duplicate key: {bodyPartDef.ID}");
		}
	}

	private void ReadBodyDefs()
	{
		mBodyDefs = new Dictionary<string, BodyDef>();
		string text = "Data/Characters/body";
		if (IsVanillaFile(text, out var newPath))
		{
			mLog.AppendLine("Reading vanilla body.xml");
			BodyDef[] array = GnomanEmpire.Instance.Content.Load<BodyDef[]>(text);
			BodyDef[] array2 = array;
			foreach (BodyDef bodyDef in array2)
			{
				AddBodyDef(bodyDef);
			}
		}
		else
		{
			ParseBodyDefs(newPath);
		}
		foreach (ModFolder mOrderedModFolder in mOrderedModFolders)
		{
			ParseBodyDefs(GenerateFilePath(text, mOrderedModFolder.Folder, addExtension: true, mOrderedModFolder.SteamWorkshopItemID));
		}
	}

	private void ParseBodyDefs(string path)
	{
		if (!File.Exists(path))
		{
			return;
		}
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		mLog.AppendLine($"Reading {path}");
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			if (childNode.Name == "Item")
			{
				AddBodyDef(GameLibrary.BodyDef.ParseXML(childNode));
			}
		}
	}

	private void AddBodyDef(BodyDef bodyDef)
	{
		if (!mBodyDefs.ContainsKey(bodyDef.ID))
		{
			mBodyDefs.Add(bodyDef.ID, bodyDef);
		}
		else
		{
			mLog.AppendLine($"\tIgnoring duplicate key: {bodyDef.ID}");
		}
	}

	private void ReadItemSettings()
	{
		if (IsVanillaFile("Data/Objects/itemsettings", out var newPath))
		{
			mLog.AppendLine("Reading vanilla itemsettings.xml");
			mItemSettings.ReadDefsVanilla("Data/Objects/itemsettings");
		}
		else
		{
			mLog.AppendLine($"Reading {newPath}");
			mItemSettings.ReadDefsMod(newPath);
		}
		foreach (ModFolder mOrderedModFolder in mOrderedModFolders)
		{
			mItemSettings.AddDefsMod(GenerateFilePath("Data/Objects/itemsettings", mOrderedModFolder.Folder, addExtension: true, mOrderedModFolder.SteamWorkshopItemID), mLog);
		}
	}

	private void ReadRightClickMenuSettings()
	{
		if (IsVanillaFile("Data/UI/rightclickmenusettings", out var newPath))
		{
			mLog.AppendLine("Reading vanilla rightclickmenusettings.xml");
			mRightClickMenuSettings = new RightClickMenuSettings();
			mRightClickMenuSettings.MenuItems = new List<RightClickMenuSettings.MenuItem>();
			mRightClickMenuSettings.AddMenuItems(GnomanEmpire.Instance.Content.Load<RightClickMenuSettings>("Data/UI/rightclickmenusettings").MenuItems);
		}
		else
		{
			mLog.AppendLine($"Reading {newPath}");
			mRightClickMenuSettings = RightClickMenuSettings.ParseXML(newPath);
		}
		foreach (ModFolder mOrderedModFolder in mOrderedModFolders)
		{
			newPath = GenerateFilePath("Data/UI/rightclickmenusettings", mOrderedModFolder.Folder, addExtension: true, mOrderedModFolder.SteamWorkshopItemID);
			if (File.Exists(newPath))
			{
				mLog.AppendLine($"Reading {newPath}");
				mRightClickMenuSettings.AddMenuItems(RightClickMenuSettings.ParseXML(newPath).MenuItems);
			}
		}
	}

	private void ReadStockMenuSettings()
	{
		if (IsVanillaFile("Data/UI/stockmenusettings", out var newPath))
		{
			mLog.AppendLine("Reading vanilla stockmenusettings.xml");
			mStockMenuSettings = new StockMenuSettings();
			mStockMenuSettings.DefaultTrackedItems = new List<StockMenuSettings.TrackedItem>();
			mStockMenuSettings.MenuItems = new List<StockMenuSettings.MenuItem>();
			mStockMenuSettings.AddStockMenuSettings(GnomanEmpire.Instance.Content.Load<StockMenuSettings>("Data/UI/stockmenusettings"));
		}
		else
		{
			mLog.AppendLine($"Reading {newPath}");
			mStockMenuSettings = StockMenuSettings.ParseXML(newPath);
		}
		foreach (ModFolder mOrderedModFolder in mOrderedModFolders)
		{
			newPath = GenerateFilePath("Data/UI/stockmenusettings", mOrderedModFolder.Folder, addExtension: true, mOrderedModFolder.SteamWorkshopItemID);
			if (File.Exists(newPath))
			{
				mLog.AppendLine($"Reading {newPath}");
				mStockMenuSettings.AddStockMenuSettings(StockMenuSettings.ParseXML(newPath));
			}
		}
	}

	private void ReadUniformSettings()
	{
		if (IsVanillaFile("Data/Characters/uniformsettings", out var newPath))
		{
			mLog.AppendLine("Reading vanilla uniformsettings.xml");
			mUniformSettings.ReadDefsVanilla("Data/Characters/uniformsettings");
		}
		else
		{
			mLog.AppendLine($"Reading {newPath}");
			mUniformSettings.ReadDefsMod(newPath);
		}
		foreach (ModFolder mOrderedModFolder in mOrderedModFolders)
		{
			mUniformSettings.AddDefsMod(GenerateFilePath("Data/Characters/uniformsettings", mOrderedModFolder.Folder, addExtension: true, mOrderedModFolder.SteamWorkshopItemID), mLog);
		}
	}

	private void ReadConstructionSettings()
	{
		if (IsVanillaFile("Data/Objects/constructionsettings", out var newPath))
		{
			mLog.AppendLine("Reading vanilla constructionsettings.xml");
			mConstructionSettings.ReadDefsVanilla("Data/Objects/constructionsettings");
		}
		else
		{
			mLog.AppendLine($"Reading {newPath}");
			mConstructionSettings.ReadDefsMod(newPath);
		}
		foreach (ModFolder mOrderedModFolder in mOrderedModFolders)
		{
			mConstructionSettings.AddDefsMod(GenerateFilePath("Data/Objects/constructionsettings", mOrderedModFolder.Folder, addExtension: true, mOrderedModFolder.SteamWorkshopItemID), mLog);
		}
	}

	private void ReadWorkshopSettings()
	{
		if (IsVanillaFile("Data/Objects/workshopsettings", out var newPath))
		{
			mLog.AppendLine("Reading vanilla workshopsettings.xml");
			mWorkshopSettings = GnomanEmpire.Instance.Content.Load<WorkshopSettings>("Data/Objects/workshopsettings");
		}
		else
		{
			mLog.AppendLine($"Reading {newPath}");
			mWorkshopSettings = WorkshopSettings.ParseXML(newPath);
		}
		foreach (ModFolder mOrderedModFolder in mOrderedModFolders)
		{
			newPath = GenerateFilePath("Data/Objects/workshopsettings", mOrderedModFolder.Folder, addExtension: true, mOrderedModFolder.SteamWorkshopItemID);
			if (File.Exists(newPath))
			{
				mLog.AppendLine($"Reading {newPath}");
				mWorkshopSettings.AddWorkshopSettings(WorkshopSettings.ParseXML(newPath));
			}
		}
	}

	private void ReadProspectorSettings()
	{
		if (IsVanillaFile("Data/Objects/prospectorsettings", out var newPath))
		{
			mLog.AppendLine("Reading vanilla prospectorsettings.xml");
			mProspectorSettings = GnomanEmpire.Instance.Content.Load<ProspectorSettings>("Data/Objects/prospectorsettings");
		}
		else
		{
			mLog.AppendLine($"Reading {newPath}");
			mProspectorSettings = ProspectorSettings.ParseXML(newPath);
		}
		foreach (ModFolder mOrderedModFolder in mOrderedModFolders)
		{
			newPath = GenerateFilePath("Data/Objects/prospectorsettings", mOrderedModFolder.Folder, addExtension: true, mOrderedModFolder.SteamWorkshopItemID);
			if (File.Exists(newPath))
			{
				mLog.AppendLine($"Reading {newPath}");
				mProspectorSettings.AddProspectorSettings(ProspectorSettings.ParseXML(newPath));
			}
		}
	}

	private void ReadDesignationSettings()
	{
		if (IsVanillaFile("Data/designationsettings", out var newPath))
		{
			mLog.AppendLine("Reading vanilla designationsettings.xml");
			mDesignationSettings = GnomanEmpire.Instance.Content.Load<DesignationSettings>("Data/designationsettings");
		}
		else
		{
			mLog.AppendLine($"Reading {newPath}");
			mDesignationSettings = DesignationSettings.ParseXML(newPath);
		}
	}

	private void ReadCharacterSettings()
	{
		if (IsVanillaFile("Data/Characters/charactersettings", out var newPath))
		{
			mLog.AppendLine("Reading vanilla charactersettings.xml");
			mCharacterSettings = GnomanEmpire.Instance.Content.Load<CharacterSettings>("Data/Characters/charactersettings");
		}
		else
		{
			mLog.AppendLine($"Reading {newPath}");
			mCharacterSettings = CharacterSettings.ParseXML(newPath);
		}
		foreach (ModFolder mOrderedModFolder in mOrderedModFolders)
		{
			newPath = GenerateFilePath("Data/Characters/charactersettings", mOrderedModFolder.Folder, addExtension: true, mOrderedModFolder.SteamWorkshopItemID);
			if (File.Exists(newPath))
			{
				mLog.AppendLine($"Reading {newPath}");
				mCharacterSettings.AddCharacterSettings(CharacterSettings.ParseXML(newPath));
			}
		}
	}

	private void ReadGoblinSettings()
	{
		if (IsVanillaFile("Data/Characters/goblinsettings", out var newPath))
		{
			mLog.AppendLine("Reading vanilla goblinsettings.xml");
			mGoblinSettings = GnomanEmpire.Instance.Content.Load<GoblinSettings>("Data/Characters/goblinsettings");
		}
		else
		{
			mLog.AppendLine($"Reading {newPath}");
			mGoblinSettings = GoblinSettings.ParseXML(newPath);
		}
		foreach (ModFolder mOrderedModFolder in mOrderedModFolders)
		{
			newPath = GenerateFilePath("Data/Characters/goblinsettings", mOrderedModFolder.Folder, addExtension: true, mOrderedModFolder.SteamWorkshopItemID);
			if (File.Exists(newPath))
			{
				mLog.AppendLine($"Reading {newPath}");
				mGoblinSettings.AddGoblinSettings(GoblinSettings.ParseXML(newPath));
			}
		}
	}

	private void ReadMantSettings()
	{
		if (IsVanillaFile("Data/Characters/mantsettings", out var newPath))
		{
			mLog.AppendLine("Reading vanilla mantsettings.xml");
			mMantSettings = GnomanEmpire.Instance.Content.Load<MantSettings>("Data/Characters/mantsettings");
		}
		else
		{
			mLog.AppendLine($"Reading {newPath}");
			mMantSettings = MantSettings.ParseXML(newPath);
		}
		foreach (ModFolder mOrderedModFolder in mOrderedModFolders)
		{
			newPath = GenerateFilePath("Data/Characters/mantsettings", mOrderedModFolder.Folder, addExtension: true, mOrderedModFolder.SteamWorkshopItemID);
			if (File.Exists(newPath))
			{
				mLog.AppendLine($"Reading {newPath}");
				mMantSettings.AddMantSettings(MantSettings.ParseXML(newPath));
			}
		}
	}

	private void ReadGolemSettings()
	{
		if (IsVanillaFile("Data/Characters/golemsettings", out var newPath))
		{
			mLog.AppendLine("Reading vanilla golemsettings.xml");
			mGolemSettings = GnomanEmpire.Instance.Content.Load<GolemSettings>("Data/Characters/golemsettings");
		}
		else
		{
			mLog.AppendLine($"Reading {newPath}");
			mGolemSettings = GolemSettings.ParseXML(newPath);
		}
		foreach (ModFolder mOrderedModFolder in mOrderedModFolders)
		{
			newPath = GenerateFilePath("Data/Characters/golemsettings", mOrderedModFolder.Folder, addExtension: true, mOrderedModFolder.SteamWorkshopItemID);
			if (File.Exists(newPath))
			{
				mLog.AppendLine($"Reading {newPath}");
				mGolemSettings.AddGolemSettings(GolemSettings.ParseXML(newPath));
			}
		}
	}

	private void ReadAutomatonSettings()
	{
		if (IsVanillaFile("Data/Characters/automatonsettings", out var newPath))
		{
			mLog.AppendLine("Reading vanilla automatonsettings.xml");
			mAutomatonSettings = GnomanEmpire.Instance.Content.Load<AutomatonSettings>("Data/Characters/automatonsettings");
		}
		else
		{
			mLog.AppendLine($"Reading {newPath}");
			mAutomatonSettings = AutomatonSettings.ParseXML(newPath);
		}
	}

	private void ReadGrassSettings()
	{
		if (IsVanillaFile("Data/grasssettings", out var newPath))
		{
			mLog.AppendLine("Reading vanilla grasssettings.xml");
			mGrassSettings = GnomanEmpire.Instance.Content.Load<GrassSettings>("Data/grasssettings");
		}
		else
		{
			mLog.AppendLine($"Reading {newPath}");
			mGrassSettings = GrassSettings.ParseXML(newPath);
		}
		foreach (ModFolder mOrderedModFolder in mOrderedModFolders)
		{
			newPath = GenerateFilePath("Data/grasssettings", mOrderedModFolder.Folder, addExtension: true, mOrderedModFolder.SteamWorkshopItemID);
			if (File.Exists(newPath))
			{
				mLog.AppendLine($"Reading {newPath}");
				mGrassSettings.AddGrassSettings(GrassSettings.ParseXML(newPath));
			}
		}
	}

	private void ReadBloodSettings()
	{
		if (IsVanillaFile("Data/Characters/bloodsettings", out var newPath))
		{
			mLog.AppendLine("Reading vanilla bloodsettings.xml");
			mBloodSettings = GnomanEmpire.Instance.Content.Load<BloodSettings>("Data/Characters/bloodsettings");
		}
		else
		{
			mLog.AppendLine($"Reading {newPath}");
			mBloodSettings = BloodSettings.ParseXML(newPath);
		}
		foreach (ModFolder mOrderedModFolder in mOrderedModFolders)
		{
			newPath = GenerateFilePath("Data/Characters/bloodsettings", mOrderedModFolder.Folder, addExtension: true, mOrderedModFolder.SteamWorkshopItemID);
			if (File.Exists(newPath))
			{
				mLog.AppendLine($"Reading {newPath}");
				mBloodSettings.AddBloodSettings(BloodSettings.ParseXML(newPath));
			}
		}
	}

	private void ReadTerrainSettings()
	{
		if (IsVanillaFile("Data/terrainsettings", out var newPath))
		{
			mLog.AppendLine("Reading vanilla terrainsettings.xml");
			mTerrainSettings.ReadDefsVanilla("Data/terrainsettings");
		}
		else
		{
			mLog.AppendLine($"Reading {newPath}");
			mTerrainSettings.ReadDefsMod(newPath);
		}
		foreach (ModFolder mOrderedModFolder in mOrderedModFolders)
		{
			mTerrainSettings.AddDefsMod(GenerateFilePath("Data/terrainsettings", mOrderedModFolder.Folder, addExtension: true, mOrderedModFolder.SteamWorkshopItemID), mLog);
		}
	}

	private void ReadJobSettings()
	{
		if (IsVanillaFile("Data/jobsettings", out var newPath))
		{
			mLog.AppendLine("Reading vanilla jobsettings.xml");
			mJobSettings.ReadDefsVanilla("Data/jobsettings");
		}
		else
		{
			mLog.AppendLine($"Reading {newPath}");
			mJobSettings.ReadDefsMod(newPath);
		}
		foreach (ModFolder mOrderedModFolder in mOrderedModFolders)
		{
			mJobSettings.AddDefsMod(GenerateFilePath("Data/jobsettings", mOrderedModFolder.Folder, addExtension: true, mOrderedModFolder.SteamWorkshopItemID));
		}
	}

	private void ReadNewGameSettings()
	{
		if (IsVanillaFile("Data/newgamesettings", out var newPath))
		{
			mLog.AppendLine("Reading vanilla newgamesettings.xml");
			mNewGameSettings = new NewGameSettings();
			mNewGameSettings.Initialize();
			mNewGameSettings.AddNewGameSettings(GnomanEmpire.Instance.Content.Load<NewGameSettings>("Data/newgamesettings"));
		}
		else
		{
			mLog.AppendLine($"Reading {newPath}");
			mNewGameSettings = NewGameSettings.ParseXML(newPath);
		}
		foreach (ModFolder mOrderedModFolder in mOrderedModFolders)
		{
			newPath = GenerateFilePath("Data/newgamesettings", mOrderedModFolder.Folder, addExtension: true, mOrderedModFolder.SteamWorkshopItemID);
			if (File.Exists(newPath))
			{
				mLog.AppendLine($"Reading {newPath}");
				mNewGameSettings.AddNewGameSettings(NewGameSettings.ParseXML(newPath));
			}
		}
	}

	private void ReadPlantSettings()
	{
		if (IsVanillaFile("Data/Objects/plantsettings", out var newPath))
		{
			mLog.AppendLine("Reading vanilla plantsettings.xml");
			mPlantSettings = GnomanEmpire.Instance.Content.Load<PlantSettings>("Data/Objects/plantsettings");
		}
		else
		{
			mLog.AppendLine($"Reading {newPath}");
			mPlantSettings = PlantSettings.ParseXML(newPath);
		}
		foreach (ModFolder mOrderedModFolder in mOrderedModFolders)
		{
			newPath = GenerateFilePath("Data/Objects/plantsettings", mOrderedModFolder.Folder, addExtension: true, mOrderedModFolder.SteamWorkshopItemID);
			if (File.Exists(newPath))
			{
				mLog.AppendLine($"Reading {newPath}");
				mPlantSettings.AddPlantSettings(PlantSettings.ParseXML(newPath));
			}
		}
	}

	private void ReadLiquidSettings()
	{
		if (IsVanillaFile("Data/Objects/liquidsettings", out var newPath))
		{
			mLog.AppendLine("Reading vanilla liquidsettings.xml");
			mLiquidSettings = GnomanEmpire.Instance.Content.Load<LiquidSettings>("Data/Objects/liquidsettings");
		}
		else
		{
			mLog.AppendLine($"Reading {newPath}");
			mLiquidSettings = LiquidSettings.ParseXML(newPath);
		}
		foreach (ModFolder mOrderedModFolder in mOrderedModFolders)
		{
			newPath = GenerateFilePath("Data/Objects/liquidsettings", mOrderedModFolder.Folder, addExtension: true, mOrderedModFolder.SteamWorkshopItemID);
			if (File.Exists(newPath))
			{
				mLog.AppendLine($"Reading {newPath}");
				mLiquidSettings.AddLiquidSettings(LiquidSettings.ParseXML(newPath));
			}
		}
	}

	private void ReadMechanismSettings()
	{
		if (IsVanillaFile("Data/Objects/mechanismsettings", out var newPath))
		{
			mLog.AppendLine("Reading vanilla mechanismsettings.xml");
			mMechanismSettings.ReadDefsVanilla("Data/Objects/mechanismsettings");
		}
		else
		{
			mLog.AppendLine($"Reading {newPath}");
			mMechanismSettings.ReadDefsMod(newPath);
		}
		foreach (ModFolder mOrderedModFolder in mOrderedModFolders)
		{
			mMechanismSettings.AddDefsMod(GenerateFilePath("Data/Objects/mechanismsettings", mOrderedModFolder.Folder, addExtension: true, mOrderedModFolder.SteamWorkshopItemID), mLog);
		}
	}

	private void ReadLanguageSettings()
	{
		mLanguageSettings = new LanguageSettings();
		string text = "Data/Names/language";
		if (IsVanillaFile(text, out var newPath))
		{
			mLog.AppendLine("Reading vanilla language.xml");
			mLanguageSettings.ReadLanguageDefsVanilla(text);
		}
		else
		{
			mLanguageSettings.ReadLanguageDefsMod(newPath, mLog);
		}
		foreach (ModFolder mOrderedModFolder in mOrderedModFolders)
		{
			mLanguageSettings.ReadLanguageDefsMod(GenerateFilePath(text, mOrderedModFolder.Folder, addExtension: true, mOrderedModFolder.SteamWorkshopItemID), mLog);
		}
		text = "Data/Names/name";
		if (IsVanillaFile(text, out newPath))
		{
			mLog.AppendLine("Reading vanilla name.xml");
			mLanguageSettings.ReadNameDefsVanilla(text);
		}
		else
		{
			mLanguageSettings.ReadNameDefsMod(newPath, mLog);
		}
		foreach (ModFolder mOrderedModFolder2 in mOrderedModFolders)
		{
			mLanguageSettings.ReadNameDefsMod(GenerateFilePath(text, mOrderedModFolder2.Folder, addExtension: true, mOrderedModFolder2.SteamWorkshopItemID), mLog);
		}
		text = "Data/Names/word";
		if (IsVanillaFile(text, out newPath))
		{
			mLog.AppendLine("Reading vanilla word.xml");
			mLanguageSettings.ReadWordDefsVanilla(text);
		}
		else
		{
			mLanguageSettings.ReadWordDefsMod(newPath, mLog);
		}
		foreach (ModFolder mOrderedModFolder3 in mOrderedModFolders)
		{
			mLanguageSettings.ReadWordDefsMod(GenerateFilePath(text, mOrderedModFolder3.Folder, addExtension: true, mOrderedModFolder3.SteamWorkshopItemID), mLog);
		}
		text = "Data/Names/namerules";
		if (IsVanillaFile(text, out newPath))
		{
			mLog.AppendLine("Reading vanilla namerules.xml");
			mLanguageSettings.ReadNameRulesVanilla(text);
		}
		else
		{
			mLanguageSettings.ReadNameRulesMod(newPath, mLog);
		}
		foreach (ModFolder mOrderedModFolder4 in mOrderedModFolders)
		{
			mLanguageSettings.AddNameRulesMod(GenerateFilePath(text, mOrderedModFolder4.Folder, addExtension: true, mOrderedModFolder4.SteamWorkshopItemID), mLog);
		}
	}

	private void ReadProfessionMenuSettings()
	{
		if (IsVanillaFile("Data/UI/professionmenusettings", out var newPath))
		{
			mLog.AppendLine("Reading vanilla professionmenusettings.xml");
			mProfessionMenuSettings = GnomanEmpire.Instance.Content.Load<ProfessionMenuSettings>("Data/UI/professionmenusettings");
		}
		else
		{
			mLog.AppendLine($"Reading {newPath}");
			mProfessionMenuSettings = ProfessionMenuSettings.ParseXML(newPath);
		}
		foreach (ModFolder mOrderedModFolder in mOrderedModFolders)
		{
			newPath = GenerateFilePath("Data/UI/professionmenusettings", mOrderedModFolder.Folder, addExtension: true, mOrderedModFolder.SteamWorkshopItemID);
			if (File.Exists(newPath))
			{
				mLog.AppendLine($"Reading {newPath}");
				mProfessionMenuSettings.AddProfessionMenuSettings(ProfessionMenuSettings.ParseXML(newPath));
			}
		}
	}

	public ItemDef ItemDef(string itemID)
	{
		if (mItemDefs.TryGetValue(itemID, out var value))
		{
			return value;
		}
		return null;
	}

	public MaterialProperty MaterialDef(string id)
	{
		if (mMaterialDefs.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public MaterialProperty MaterialDef(int index)
	{
		if (mMaterialDefs.TryGetValue(MaterialFromIndex(index), out var value))
		{
			return value;
		}
		return null;
	}

	public int IndexOfMaterial(string id)
	{
		return mMaterials.IndexOf(id);
	}

	public string MaterialFromIndex(int index)
	{
		if (index < 0 || index > mMaterials.Count)
		{
			return "MATERIALID_NONE";
		}
		return mMaterials[index];
	}

	public WorkshopDef WorkshopDef(string workshopID)
	{
		if (mWorkshopDefs.TryGetValue(workshopID, out var value))
		{
			return value;
		}
		return null;
	}

	public ConstructionDef ConstructionDef(string constructionID)
	{
		if (mConstructionDefs.TryGetValue(constructionID, out var value))
		{
			return value;
		}
		return null;
	}

	public SpriteDef SpriteDef(string id)
	{
		if (mSpriteDefs.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public PlantDef PlantDef(string id)
	{
		if (mPlantDefs.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public PlantDef PlantDefFromMaterial(string materialID)
	{
		return PlantDef(mPlantSettings.MaterialIDToPlantID(materialID));
	}

	public LiquidDef LiquidDef(string id)
	{
		if (mLiquidDefs.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public LiquidDef LiquidDefFromMaterial(string materialID)
	{
		return LiquidDef(mLiquidSettings.MaterialIDToLiquidID(materialID));
	}

	public StorageDef StorageDef(string id)
	{
		if (mStorageDefs.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public AmmoDef AmmoDef(string id)
	{
		if (mAmmoDefs.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public MechanismDef MechanismDef(string id)
	{
		if (mMechanismDefs.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public TrapDef TrapDef(string id)
	{
		if (mTrapDefs.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public TrapDef TrapDefFromMechanismID(string mechanismID)
	{
		return TrapDef(mMechanismSettings.MechanismIDToTrapID(mechanismID));
	}

	public ResearchDef ResearchDef(string id)
	{
		if (mResearchDefs.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public BlueprintDef BlueprintDef(string id)
	{
		if (mBlueprintDefs.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public SkillDef SkillDef(string id)
	{
		if (mSkillDefs.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public RaceDef RaceDef(string raceID)
	{
		if (mRaceDefs.TryGetValue(raceID, out var value))
		{
			return value;
		}
		return null;
	}

	public FactionDef FactionDef(string factionID)
	{
		if (mFactionDefs.TryGetValue(factionID, out var value))
		{
			return value;
		}
		return null;
	}

	public List<FactionDef> GetPlayerFactions()
	{
		List<FactionDef> list = new List<FactionDef>();
		foreach (KeyValuePair<string, FactionDef> mFactionDef in mFactionDefs)
		{
			FactionDef value = mFactionDef.Value;
			if (value.Type == FactionType.PlayerCiv)
			{
				list.Add(value);
			}
		}
		return list;
	}

	public BodyPartDef BodyPartDef(string bodypartID)
	{
		if (mBodyPartDefs.TryGetValue(bodypartID, out var value))
		{
			return value;
		}
		return null;
	}

	public BodyDef BodyDef(string bodyID)
	{
		if (mBodyDefs.TryGetValue(bodyID, out var value))
		{
			return value;
		}
		return null;
	}

	public string ConstructionIDToWorkshopID(string constructionID)
	{
		if (mWorkshopSettings.ConstructionIDToWorkshopID.TryGetValue(constructionID, out var value))
		{
			return value;
		}
		return "WORKSHOPID_NONE";
	}

	public bool IsGolemOrAutomatonCore(string itemID)
	{
		return mAutomatonSettings.CoreItemID == itemID || mGolemSettings.CoreItemID == itemID;
	}

	private void PopulateDefaultWeapon()
	{
		if (mItemSettings.DefaultWeapon == null)
		{
			mLog.AppendLine("\tDefaultWeapon not set!");
			return;
		}
		foreach (KeyValuePair<string, ItemDef> mItemDef in mItemDefs)
		{
			if (mItemDef.Value.WeaponDef == null)
			{
				mItemDef.Value.WeaponDef = mItemSettings.DefaultWeapon;
			}
		}
	}

	public bool IsVanillaFile(string basePath, out string newPath, bool addExtension = true)
	{
		newPath = GetFilePath(basePath, addExtension);
		if (BaseModFolder.Folder == "")
		{
			return true;
		}
		if (File.Exists(newPath))
		{
			return false;
		}
		return true;
	}

	private string GetFilePath(string basePath, bool addExtension)
	{
		return GetFilePath(basePath, BaseModFolder.Folder, BaseModFolder.SteamWorkshopItemID, addExtension);
	}

	private string GetFilePath(string basePath, string modFolder, ulong workshopItemID, bool addExtension)
	{
		if (modFolder == "")
		{
			return basePath;
		}
		if (workshopItemID == 0)
		{
			modFolder = "Mods/" + modFolder;
		}
		return GenerateFilePath(basePath, modFolder, addExtension, workshopItemID);
	}

	private void WriteLog()
	{
		if (BaseModFolder.Folder == "")
		{
			return;
		}
		string text = ((BaseModFolder.SteamWorkshopItemID != 0) ? $"{BaseModFolder.Folder}\\log.txt" : $"Mods/{BaseModFolder.Folder}/log.txt");
		text = text.Replace("\\", "/");
		using StreamWriter streamWriter = new StreamWriter(text);
		streamWriter.Write(mLog.ToString());
	}

	private void LoadTexture(string path)
	{
		if (!mSourceTextures.ContainsKey(path))
		{
			mLog.AppendLine($"\tLoading texture: {path}");
			FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read);
			mSourceTextures.Add(path, Texture2D.FromStream(GnomanEmpire.Instance.GraphicsDevice, stream));
		}
	}

	public void PackTextures()
	{
		GraphicsDevice graphicsDevice = GnomanEmpire.Instance.GraphicsDevice;
		RenderTarget2D renderTarget2D = new RenderTarget2D(graphicsDevice, 2048, 2048, mipMap: false, SurfaceFormat.Color, DepthFormat.None);
		graphicsDevice.SetRenderTarget(renderTarget2D);
		graphicsDevice.Clear(new Color(1f, 1f, 1f, 0f));
		using (SpriteBatch spriteBatch = new SpriteBatch(graphicsDevice))
		{
			spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.NonPremultiplied, SamplerState.PointClamp, null, null, null, Matrix.Identity);
			RenderSprites(spriteBatch);
			spriteBatch.End();
		}
		graphicsDevice.SetRenderTarget(null);
		mTilesheet = new Texture2D(graphicsDevice, 2048, 2048);
		Color[] data = new Color[4194304];
		renderTarget2D.GetData(data);
		mTilesheet.SetData(data);
#if ANDROID
		mTilesheetBackup = new TextureBackup(data);
#endif
		renderTarget2D.Dispose();
		foreach (KeyValuePair<string, Texture2D> mSourceTexture in mSourceTextures)
		{
			mSourceTexture.Value.Dispose();
		}
		mSourceTextures.Clear();
	}

#if ANDROID
	public void RestorePackedTexture()
	{
		// Preserve the Texture2D object referenced by maps and sprite controls.
		if (mTilesheet != null && mTilesheetBackup != null)
		{
			mTilesheet.SetData(mTilesheetBackup.GetPixels());
		}
	}
#endif

	private void RenderSprites(SpriteBatch spriteBatch)
	{
		IOrderedEnumerable<KeyValuePair<string, SpriteDef>> orderedEnumerable = mSpriteDefs.OrderByDescending((KeyValuePair<string, SpriteDef> spriteDef) => spriteDef.Value.SourceRectangle.Width * spriteDef.Value.SourceRectangle.Height);
		TextureNode textureNode = new TextureNode();
		textureNode.Rect = new Rectangle(0, 0, 2048, 2048);
		foreach (KeyValuePair<string, SpriteDef> item in orderedEnumerable)
		{
			TextureNode textureNode2 = textureNode.Insert(item.Value.SourceRectangle);
			if (textureNode2 != null)
			{
				spriteBatch.Draw(mSourceTextures[item.Value.SpritePath], textureNode2.Rect, item.Value.SourceRectangle, Color.White);
				textureNode2.Open = false;
				item.Value.SourceRectangle = new Rectangle(textureNode2.Rect.X, textureNode2.Rect.Y, textureNode2.Rect.Width, textureNode2.Rect.Height);
			}
		}
	}

	public void SetBaseMod(ModFolder modFolder)
	{
		mModFolders.Clear();
		mModFolders.Add(modFolder);
	}

	public void SetModFolders(List<ModFolder> modFolder)
	{
		mModFolders = new List<ModFolder>(modFolder);
	}

	private void BuildOrderedMods()
	{
		if (BaseModFolder.Folder == "")
		{
			return;
		}
		foreach (ModFolder mModFolder in mModFolders)
		{
			string path = ((mModFolder.SteamWorkshopItemID != 0) ? $"{mModFolder.Folder}\\Included Mods\\" : $"Mods/{mModFolder.Folder}/Included Mods/");
			ParseIncludedModsFile(path, mModFolder.SteamWorkshopItemID);
		}
	}

	private void ParseIncludedModsFile(string path, ulong steamWorkshopItemID)
	{
		path = path.Replace("\\", "/");
		string path2 = path + "modmergeorder.ini";
		if (!File.Exists(path2))
		{
			return;
		}
		using StreamReader streamReader = new StreamReader(path2);
		while (streamReader.Peek() != -1)
		{
			string text = path + streamReader.ReadLine().Trim();
			mOrderedModFolders.Add(new ModFolder(text, steamWorkshopItemID));
			if (steamWorkshopItemID == 0)
			{
				ParseIncludedModsFile($"{text}/Included Mods/", steamWorkshopItemID);
			}
			else
			{
				ParseIncludedModsFile($"{text}\\Included Mods\\", steamWorkshopItemID);
			}
		}
	}

	public static string GenerateFilePath(string basePath, string modPath, bool addExtension, ulong steamWorkshopItemID = 0uL)
	{
		string text = ((steamWorkshopItemID != 0) ? $"{modPath}\\{basePath.Replace('/', '\\')}" : $"{modPath}/{basePath}");
		text = text.Replace("\\", "/");
		if (addExtension)
		{
			return text + ".xml";
		}
		return text;
	}

	public static void ParseSettingsFile(string path, out string name, out string description)
	{
		name = "";
		description = "";
		if (!File.Exists(path))
		{
			return;
		}
		using StreamReader streamReader = new StreamReader(path);
		while (streamReader.Peek() != -1)
		{
			string[] array = streamReader.ReadLine().Split(new char[1] { '=' }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length == 0)
			{
				continue;
			}
			switch (array[0].Trim())
			{
			case "Name":
				if (array.Length > 1)
				{
					string[] array2 = array[1].Split(new char[1] { '"' }, StringSplitOptions.RemoveEmptyEntries);
					if (array2.Length > 0)
					{
						name = array2[0].Trim();
					}
				}
				break;
			case "Description":
				if (array.Length > 1)
				{
					string[] array2 = array[1].Split(new char[1] { '"' }, StringSplitOptions.RemoveEmptyEntries);
					if (array2.Length > 0)
					{
						description = array2[0].Trim();
					}
				}
				break;
			}
		}
	}
}
