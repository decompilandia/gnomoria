using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class Item : GameEntity
{
	private ItemHistory mHistory;

	private float mDamageTaken;

	private bool mInStockpile;

	private Character mCharacter;

	private GameEntity mParent;

	private uint mParentID;

	private uint mCharacterID;

	private Vector3 mStartingFallPosition;

	private float mFallCounter;

	protected ItemDef mItemDef;

	protected bool mHasSpawned = false;

	public override uint ID
	{
		get
		{
			return base.ID;
		}
		set
		{
			base.ID = value;
			AddItemHistory();
		}
	}

	public override Vector3 Position
	{
		get
		{
			return (mParent != null) ? mParent.Position : base.Position;
		}
		set
		{
			base.Position = value;
		}
	}

	public ItemHistory History
	{
		get
		{
			return mHistory;
		}
		set
		{
			SetHistory(value);
		}
	}

	public string ItemID => mHistory.ItemID;

	public string MaterialID => mHistory.MaterialID;

	public ItemQuality Quality
	{
		get
		{
			return mHistory.Quality;
		}
		set
		{
			mHistory.Quality = value;
		}
	}

	public float DamageTaken
	{
		get
		{
			return mDamageTaken;
		}
		set
		{
			mDamageTaken = value;
		}
	}

	public bool InStockpile
	{
		get
		{
			return mInStockpile;
		}
		set
		{
			SetStockedState(value);
		}
	}

	public virtual bool Claimed => mCharacter != null;

	public Character ClaimedBy => mCharacter;

	public CharacterHistory CrafterHistory
	{
		get
		{
			return mHistory.CrafterHistory;
		}
		set
		{
			mHistory.CrafterHistory = value;
		}
	}

	public GameEntity Parent
	{
		get
		{
			return mParent;
		}
		set
		{
			SetParent(value);
		}
	}

	public uint ParentID => mParentID;

	public ItemDef ItemDef => mItemDef;

	public bool HasSpawned => mHasSpawned;

	public Item(Vector3 pos, string id, string materialID)
		: base(pos)
	{
		mHistory = new ItemHistory(id, materialID);
		mDamageTaken = 0f;
		mInStockpile = false;
		mCharacter = null;
		mCharacterID = uint.MaxValue;
		mParent = null;
		mParentID = uint.MaxValue;
		mStartingFallPosition = -Vector3.One;
		mFallCounter = 0f;
		mItemDef = GnomanEmpire.Instance.GameDefs.ItemDef(ItemID);
	}

	public Item(Vector3 pos, string id, List<Item> components)
		: base(pos)
	{
		foreach (Item component in components)
		{
			component.Parent = this;
		}
		mHistory = new ItemHistory(id, components);
		mDamageTaken = 0f;
		mInStockpile = false;
		mCharacter = null;
		mCharacterID = uint.MaxValue;
		mParent = null;
		mParentID = uint.MaxValue;
		mStartingFallPosition = -Vector3.One;
		mFallCounter = 0f;
		mItemDef = GnomanEmpire.Instance.GameDefs.ItemDef(ItemID);
	}

	public Item(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
		mDamageTaken = 0f;
		if (GnomanEmpire.Instance.LoadingSaveVersion < 47)
		{
			int num = reader.ReadInt32();
			float[] array = ((num <= 0) ? null : new float[num]);
			for (int i = 0; i < num; i++)
			{
				array[i] = reader.ReadSingle();
			}
		}
		else
		{
			mDamageTaken = reader.ReadSingle();
		}
		mInStockpile = reader.ReadBoolean();
		mCharacter = null;
		mCharacterID = reader.ReadUInt32();
		mParent = null;
		mParentID = reader.ReadUInt32();
		mStartingFallPosition = new Vector3(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());
		mFallCounter = reader.ReadSingle();
		entMan.AddToSerializationFinishedCallback(this);
		mHasSpawned = true;
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
		if (mHistory == null)
		{
			return;
		}
		if (!IsValid())
		{
			GnomanEmpire.Instance.Fortress.RemoveItem(this);
		}
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		if (mCharacterID != uint.MaxValue)
		{
			mCharacter = entityManager.Entity(mCharacterID) as Character;
		}
		mCharacterID = uint.MaxValue;
		if (mParentID != uint.MaxValue)
		{
			mParent = entityManager.Entity(mParentID);
			if (mParent == null)
			{
				Destroy();
			}
		}
		mParentID = uint.MaxValue;
		if (ID != uint.MaxValue && !base.IsOffMap && Cell().Objects.Contains(this))
		{
			FallCheck();
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 35 && ItemID == GameLibrary.ItemID.Bar.ToString() && mHistory.Components.Count > 0 && mHistory.Components[0].ItemID == GameLibrary.ItemID.MetalSliver.ToString())
		{
			for (int i = 0; i < 8; i++)
			{
				Item item = mHistory.Components[0];
				if (item.ItemID == GameLibrary.ItemID.MetalSliver.ToString())
				{
					mHistory.Components.Remove(item);
					item.Destroy();
				}
			}
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 19 && !base.IsOffMap)
		{
			if (!GnomanEmpire.Instance.Fortress.StockManager.IsItemInStocks(this) && Cell().Objects.Contains(this))
			{
				Destroy();
			}
			if (mParent == null && !Cell().Objects.Contains(this) && GnomanEmpire.Instance.Fortress.StockManager.IsItemInStocks(this))
			{
				MoveTo(Position);
			}
		}
		StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
		if (GnomanEmpire.Instance.LoadingSaveVersion < 67 && GnomanEmpire.Instance.GameDefs.ItemSettings.IsArtificialLimb(ItemID) && mParent is Character && !stockManager.IsItemInStocks(this))
		{
			Claim(mParent as Character);
			GnomanEmpire.Instance.Fortress.AddItem(this);
			foreach (Item component in History.Components)
			{
				if (component.Parent != this)
				{
					GnomanEmpire.Instance.Fortress.RemoveItem(component);
					component.Abandon();
					component.mParent = this;
					component.mParentID = uint.MaxValue;
				}
			}
		}
		ResourcePileCheck();
		if (InStockpile && !(Cell().Designation is Stockpile))
		{
			InStockpile = false;
		}
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mDamageTaken);
		writer.Write(mInStockpile);
		if (mCharacter == null)
		{
			writer.Write(uint.MaxValue);
		}
		else
		{
			writer.Write(mCharacter.ID);
		}
		if (mParent == null)
		{
			writer.Write(uint.MaxValue);
		}
		else
		{
			writer.Write(mParent.ID);
		}
		writer.Write((int)mStartingFallPosition.X);
		writer.Write((int)mStartingFallPosition.Y);
		writer.Write((int)mStartingFallPosition.Z);
		writer.Write(mFallCounter);
	}

	public void FixClaimedItems()
	{
		if (mCharacter != null && mCharacter.CurrentNeedGoal != this && !mCharacter.HasItem(this) && !mCharacter.Body.EquippedItems.Contains(this) && (Parent == null || !mCharacter.Body.EquippedItems.Contains(Parent as Item)) && (mCharacter.Job == null || !mCharacter.Job.ClaimedComponents.Contains(this)))
		{
			Abandon();
		}
	}

	public override int TypeID()
	{
		return 23;
	}

	private void SetHistory(ItemHistory history)
	{
		mHistory = history;
		mItemDef = GnomanEmpire.Instance.GameDefs.ItemDef(ItemID);
	}

	public override string Name()
	{
		return mHistory.Name();
	}

	public string GenericName()
	{
		return mHistory.GenericName();
	}

	public bool HasUniqueName()
	{
		return mHistory.HasUniqueName();
	}

	public string MaterialName()
	{
		return mHistory.MaterialName();
	}

	public static string Name(string itemID, string materialID, Item item = null)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		ItemDef itemDef = gameDefs.ItemDef(itemID);
		MaterialProperty materialProperty = gameDefs.MaterialDef(materialID);
		StringBuilder stringBuilder = new StringBuilder();
		if (itemDef.Prefix != null)
		{
			stringBuilder.AppendFormat("{0} ", itemDef.Prefix);
		}
		if (item != null)
		{
			stringBuilder.Append(item.MaterialName());
		}
		else if (materialProperty.GroupName != null)
		{
			stringBuilder.Append(materialProperty.GroupName);
		}
		else
		{
			stringBuilder.Append(materialProperty.Name);
		}
		if (itemDef.Name != null)
		{
			stringBuilder.AppendFormat("{0}{1}", (stringBuilder.Length == 0) ? "" : " ", itemDef.Name);
		}
		if (itemDef.Suffix != null)
		{
			stringBuilder.AppendFormat("{0}{1}", (stringBuilder.Length == 0) ? "" : " ", itemDef.Suffix);
		}
		return stringBuilder.ToString();
	}

	public static string GroupName(string itemID)
	{
		ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(itemID);
		if (itemDef == null)
		{
			return "";
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (itemDef.Prefix != null)
		{
			stringBuilder.AppendFormat("{0} ", itemDef.Prefix);
		}
		if (itemDef.GroupName != null)
		{
			stringBuilder.AppendFormat("{0}", itemDef.GroupName);
		}
		else if (itemDef.Name != null)
		{
			stringBuilder.AppendFormat("{0}", itemDef.Name);
		}
		if (itemDef.Suffix != null)
		{
			stringBuilder.AppendFormat(" {0}", itemDef.Prefix);
		}
		return stringBuilder.ToString();
	}

	public virtual uint Value()
	{
		return (uint)(ValueIntermmediate() + 0.5f);
	}

	private float ValueIntermmediate()
	{
		if (History.Components.Count == 0)
		{
			return Value(History.ItemID, History.MaterialID, History.Quality);
		}
		float num = 0f;
		foreach (Item component in History.Components)
		{
			num += component.ValueIntermmediate();
		}
		ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(History.ItemID);
		return num * ValueMultiplier(History.ItemID, History.Quality) + itemDef.BaseValue;
	}

	public void PrintValue(int indent = 0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < indent; i++)
		{
			stringBuilder.Append("   ");
		}
		stringBuilder.AppendFormat("{0} value: ", Name());
		float num = 0f;
		if (History.Components.Count == 0)
		{
			num = Value(History.ItemID, History.MaterialID, History.Quality);
			stringBuilder.Append(num);
			Console.WriteLine(stringBuilder.ToString());
			return;
		}
		float num2 = 0f;
		foreach (Item component in History.Components)
		{
			num2 += (float)component.Value();
			component.PrintValue(indent + 1);
		}
		ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(History.ItemID);
		num = num2 * ValueMultiplier(History.ItemID, History.Quality) + itemDef.BaseValue + 0.5f;
		stringBuilder.Append(num);
		Console.WriteLine(stringBuilder.ToString());
	}

	public static float ValueMultiplier(string itemID, ItemQuality quality = ItemQuality.Average)
	{
		ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(itemID);
		if (GnomanEmpire.Instance.GameDefs.ItemSettings.IsWeaponOrArmor(itemID))
		{
			return ItemDef.EquipmentValueModifier(quality) * itemDef.Value;
		}
		return ItemDef.ValueModifier(quality) * itemDef.Value;
	}

	public static float Value(string itemID, string materialID, ItemQuality quality = ItemQuality.Average)
	{
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		ItemDef itemDef = gameDefs.ItemDef(itemID);
		MaterialProperty materialProperty = gameDefs.MaterialDef(materialID);
		return ItemDef.ValueModifier(quality) * itemDef.Value * materialProperty.Value;
	}

	public override void ShowDetailsUI()
	{
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new ViewItemUI(GnomanEmpire.Instance.GuiManager.Manager, this));
	}

	public override float EffectAmount(ItemEffectType effectType)
	{
		return mItemDef.EffectAmount(effectType) * ItemDef.EffectModifier(History.Quality);
	}

	public bool HasEffect(ItemEffectType effectType)
	{
		return mItemDef.HasEffect(effectType);
	}

	public virtual void Claim(Character owner)
	{
		mCharacter = owner;
	}

	public virtual void Abandon()
	{
		mCharacter = null;
		mCharacterID = uint.MaxValue;
	}

	public override void OnSpawn()
	{
		base.OnSpawn();
		mHasSpawned = true;
		if (mHistory == null)
		{
			GnomanEmpire.Instance.EntityManager.DeleteEntity(this);
			return;
		}
		FallCheck();
		ResourcePileCheck();
	}

	private void AddItemHistory()
	{
		HistoryManager historyManager = GnomanEmpire.Instance.Fortress.HistoryManager;
		historyManager.AddItemHistory(ID, mHistory);
	}

	public override void PrepareForDeletion(bool cleanUp = false)
	{
		base.PrepareForDeletion(cleanUp);
		Abandon();
		if (Quality != ItemQuality.Legendary)
		{
			GnomanEmpire.Instance.Fortress.HistoryManager.RemoveItemHistory(ID);
		}
	}

	public virtual void Deconstruct()
	{
		if (!IsValid())
		{
			return;
		}
		GnomanEmpire.Instance.Fortress.RemoveItem(this);
		GnomanEmpire.Instance.EntityManager.DeleteEntity(this);
		Fortress fortress = GnomanEmpire.Instance.Fortress;
		foreach (Item component in History.Components)
		{
			component.Parent = null;
			component.MoveTo(Position);
			fortress.AddItem(component);
		}
		History.Components.Clear();
	}

	public virtual void Destroy()
	{
		if (!IsValid())
		{
			return;
		}
		SetParent(null);
		GnomanEmpire.Instance.Fortress.RemoveItem(this);
		GnomanEmpire.Instance.EntityManager.DeleteEntity(this);
		Fortress fortress = GnomanEmpire.Instance.Fortress;
		foreach (Item component in History.Components)
		{
			component.Parent = null;
			component.Destroy();
		}
		History.Components.Clear();
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 position)
	{
		Draw(spriteBatch, position, SpriteEffects.None);
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 position, SpriteEffects spriteEffect)
	{
		Map map = GnomanEmpire.Instance.Map;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		MapCell mapCell = ((Parent == null) ? Cell() : Parent.Cell());
		float lightLevel = mapCell.LightLevel;
		Color color = gameDefs.MaterialDef(MaterialID).ConvertColor(lightLevel);
		Color color2 = GameEntity.Darken(SpriteDef.NoTintColor, lightLevel);
		Vector2 pos = GnomanEmpire.Instance.Camera.MapIndexToScreenCoords(Position);
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		SpriteDesc[] spriteIDs = mItemDef.SpriteIDs;
		SpriteDesc[] array = spriteIDs;
		foreach (SpriteDesc spriteDesc in array)
		{
			string text = History.MaterialAtIndex(spriteDesc.MaterialIndex);
			entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.GetSpriteID(text)), pos, (spriteDesc.MaterialIndex == -1) ? color2 : gameDefs.MaterialDef(text).ConvertColor(lightLevel), spriteEffect);
		}
		base.Draw(spriteBatch, position, spriteEffect);
	}

	public override void Update(float dt)
	{
		Map map = GnomanEmpire.Instance.Map;
		if (mStartingFallPosition == -Vector3.One)
		{
			GnomanEmpire.Instance.EntityManager.RemoveFromUpdateList(this);
			return;
		}
		mFallCounter += 20f * dt;
		int fallGuard = 0;
		while (mFallCounter > 1f)
		{
			if (++fallGuard > 256)
			{
				FreezeWatchdog.BoundHit("Item.Update.fall", fallGuard, "z=" + Position.Z);
				mFallCounter = 0f;
				break;
			}
			mFallCounter -= 1f;
			if (Position.Z + 1f == (float)map.mMapDepth)
			{
				Destroy();
			}
			else
			{
				MoveTo(new Vector3(Position.X, Position.Y, Position.Z + 1f));
			}
			if (mStartingFallPosition == -Vector3.One)
			{
				break;
			}
		}
	}

	public override void MoveTo(Vector3 position, bool stopPathing = false)
	{
		base.MoveTo(position, stopPathing);
		FallCheck();
		ResourcePileCheck();
	}

	public override void OnFloorRemoved(MapCell cell)
	{
		base.OnFloorRemoved(cell);
		FallCheck();
	}

	protected void FallCheck()
	{
		if (mStartingFallPosition != -Vector3.One)
		{
			HasLanded();
			return;
		}
		Map map = GnomanEmpire.Instance.Map;
		if (!map.IsWalkable(Position) && !Cell().HasFloor())
		{
			mFallCounter = 0f;
			mStartingFallPosition = Position;
			GnomanEmpire.Instance.EntityManager.AddToUpdateList(this);
		}
	}

	protected bool HasLanded()
	{
		Map map = GnomanEmpire.Instance.Map;
		if (map.IsWalkable(Position) || Cell().HasFloor())
		{
			GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
			List<Character> characters = Cell().Characters;
			int num = (int)(Position.Z - mStartingFallPosition.Z);
			if (num > 1 && characters.Count > 0)
			{
				Character character = characters[GnomanEmpire.Instance.Rand.Next(characters.Count)];
				character.EntityLandedOnCharacter(this, num);
			}
			if (Cell().HasNaturalWall())
			{
				GnomanEmpire.Instance.Map.RemoveWall(Position);
			}
			else if (Cell().EmbeddedWall is Construction construction && construction.Properties.HasFlag(ConstructionProperty.BlocksMovement))
			{
				construction.Deconstruct();
			}
			mStartingFallPosition = -Vector3.One;
			entityManager.RemoveFromUpdateList(this);
			return true;
		}
		return false;
	}

	public void ResourcePileCheck()
	{
		if (GnomanEmpire.Instance.GameDefs.ItemSettings.ConvertsToResourcePile(ItemID) && Parent == null && Cell().Objects.Contains(this))
		{
			ResourcePile resourcePile = new ResourcePile(Position, this);
			GnomanEmpire.Instance.EntityManager.SpawnEntityImmediate(resourcePile);
			GnomanEmpire.Instance.Fortress.AddItem(resourcePile);
		}
	}

	public void Repair()
	{
		mDamageTaken = 0f;
	}

	public float CombatValue()
	{
		MaterialProperty materialProperty = GnomanEmpire.Instance.GameDefs.MaterialDef(MaterialID);
		return mItemDef.CombatRatingModifier * materialProperty.Strength;
	}

	public float MovementPenalty()
	{
		return mItemDef.EquippedMovePenalty;
	}

	public float JobPenalty()
	{
		return mItemDef.EquippedJobPenalty;
	}

	private void SetStockedState(bool inStockpile)
	{
		if (mInStockpile != inStockpile)
		{
			mInStockpile = inStockpile;
			if (Cell().Designation is Stockpile stockpile)
			{
				stockpile.StockStateChanged(this);
			}
			else if (mInStockpile)
			{
				mInStockpile = false;
			}
			GnomanEmpire.Instance.Fortress.StockManager.StockStateChanged(this);
		}
	}

	protected virtual void SetParent(GameEntity parent)
	{
		if (mParent != null && mParent != parent && mParent is StorageContainer)
		{
			(mParent as StorageContainer).RemoveItem(this);
		}
		mParent = parent;
		if (mParent != null)
		{
			mStartingFallPosition = -Vector3.One;
		}
	}

	public static string ConvertItemID(int itemID, bool skipCount = false)
	{
		if (GnomanEmpire.Instance.LoadingSaveVersion < 73)
		{
			return ConvertItemIDPre74((int)ConvertItemIDPre73(itemID, skipCount));
		}
		return ConvertItemIDPre74(itemID);
	}

	public static string ConvertItemIDPre74(int itemID)
	{
		return itemID switch
		{
			191 => "ITEMID_NONE", 
			192 => "ITEMID_ANY", 
			193 => "ITEMID_ANY2H", 
			_ => ((ItemID)itemID).ToString(), 
		};
	}

	public static ItemID ConvertItemIDPre73(int itemID, bool skipCount = false)
	{
		if (GnomanEmpire.Instance.LoadingSaveVersion < 5)
		{
			int num = 83;
			int num2 = 84;
			if (itemID == num)
			{
				return GameLibrary.ItemID.Any;
			}
			if (itemID == num2)
			{
				return GameLibrary.ItemID.Count;
			}
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 10)
		{
			int num2 = 92;
			int num = 93;
			int num3 = 94;
			if (itemID == num2)
			{
				return GameLibrary.ItemID.Count;
			}
			if (itemID == num)
			{
				return GameLibrary.ItemID.Any;
			}
			if (itemID == num3)
			{
				return GameLibrary.ItemID.Any2H;
			}
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 22)
		{
			int num2 = 93;
			int num = 94;
			int num3 = 95;
			if (itemID == num2)
			{
				return GameLibrary.ItemID.Count;
			}
			if (itemID == num)
			{
				return GameLibrary.ItemID.Any;
			}
			if (itemID == num3)
			{
				return GameLibrary.ItemID.Any2H;
			}
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 24)
		{
			int num2 = 144;
			int num = 145;
			int num3 = 146;
			if (itemID == num2)
			{
				return GameLibrary.ItemID.Count;
			}
			if (itemID == num)
			{
				return GameLibrary.ItemID.Any;
			}
			if (itemID == num3)
			{
				return GameLibrary.ItemID.Any2H;
			}
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 26 && !skipCount)
		{
			int num2 = 144;
			int num = 145;
			int num3 = 146;
			if (itemID == num2)
			{
				return GameLibrary.ItemID.Count;
			}
			if (itemID == num)
			{
				return GameLibrary.ItemID.Any;
			}
			if (itemID == num3)
			{
				return GameLibrary.ItemID.Any2H;
			}
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 33)
		{
			int num2 = 149;
			int num = 150;
			int num3 = 151;
			if (itemID == num2)
			{
				return GameLibrary.ItemID.Count;
			}
			if (itemID == num)
			{
				return GameLibrary.ItemID.Any;
			}
			if (itemID == num3)
			{
				return GameLibrary.ItemID.Any2H;
			}
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 34)
		{
			int num2 = 162;
			int num = 163;
			int num3 = 164;
			if (itemID == num2)
			{
				return GameLibrary.ItemID.Count;
			}
			if (itemID == num)
			{
				return GameLibrary.ItemID.Any;
			}
			if (itemID == num3)
			{
				return GameLibrary.ItemID.Any2H;
			}
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 35)
		{
			int num2 = 163;
			int num = 164;
			int num3 = 165;
			if (itemID == num2)
			{
				return GameLibrary.ItemID.Count;
			}
			if (itemID == num)
			{
				return GameLibrary.ItemID.Any;
			}
			if (itemID == num3)
			{
				return GameLibrary.ItemID.Any2H;
			}
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 36)
		{
			int num2 = 164;
			int num = 165;
			int num3 = 166;
			if (itemID == num2)
			{
				return GameLibrary.ItemID.Count;
			}
			if (itemID == num)
			{
				return GameLibrary.ItemID.Any;
			}
			if (itemID == num3)
			{
				return GameLibrary.ItemID.Any2H;
			}
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 38)
		{
			int num2 = 170;
			int num = 171;
			int num3 = 172;
			if (itemID == num2)
			{
				return GameLibrary.ItemID.Count;
			}
			if (itemID == num)
			{
				return GameLibrary.ItemID.Any;
			}
			if (itemID == num3)
			{
				return GameLibrary.ItemID.Any2H;
			}
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 48)
		{
			int num2 = 171;
			int num = 172;
			int num3 = 173;
			if (itemID == num2)
			{
				return GameLibrary.ItemID.Count;
			}
			if (itemID == num)
			{
				return GameLibrary.ItemID.Any;
			}
			if (itemID == num3)
			{
				return GameLibrary.ItemID.Any2H;
			}
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 49)
		{
			int num2 = 172;
			int num = 173;
			int num3 = 174;
			if (itemID == num2)
			{
				return GameLibrary.ItemID.Count;
			}
			if (itemID == num)
			{
				return GameLibrary.ItemID.Any;
			}
			if (itemID == num3)
			{
				return GameLibrary.ItemID.Any2H;
			}
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 58)
		{
			int num2 = 178;
			int num = 179;
			int num3 = 180;
			if (itemID == num2)
			{
				return GameLibrary.ItemID.Count;
			}
			if (itemID == num)
			{
				return GameLibrary.ItemID.Any;
			}
			if (itemID == num3)
			{
				return GameLibrary.ItemID.Any2H;
			}
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 61)
		{
			int num2 = 180;
			int num = 181;
			int num3 = 182;
			if (itemID == num2)
			{
				return GameLibrary.ItemID.Count;
			}
			if (itemID == num)
			{
				return GameLibrary.ItemID.Any;
			}
			if (itemID == num3)
			{
				return GameLibrary.ItemID.Any2H;
			}
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 65)
		{
			int num2 = 184;
			int num = 185;
			int num3 = 186;
			if (itemID == num2)
			{
				return GameLibrary.ItemID.Count;
			}
			if (itemID == num)
			{
				return GameLibrary.ItemID.Any;
			}
			if (itemID == num3)
			{
				return GameLibrary.ItemID.Any2H;
			}
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 68)
		{
			int num2 = 188;
			int num = 189;
			int num3 = 190;
			if (itemID == num2)
			{
				return GameLibrary.ItemID.Count;
			}
			if (itemID == num)
			{
				return GameLibrary.ItemID.Any;
			}
			if (itemID == num3)
			{
				return GameLibrary.ItemID.Any2H;
			}
		}
		else if (GnomanEmpire.Instance.LoadingSaveVersion < 73)
		{
			int num2 = 190;
			int num = 191;
			int num3 = 192;
			if (itemID == num2)
			{
				return GameLibrary.ItemID.Count;
			}
			if (itemID == num)
			{
				return GameLibrary.ItemID.Any;
			}
			if (itemID == num3)
			{
				return GameLibrary.ItemID.Any2H;
			}
		}
		return (ItemID)itemID;
	}
}
