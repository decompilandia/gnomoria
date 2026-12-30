using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class BodyPartItem : StorageContainer
{
	private CharacterHistory mCharacterHistory;

	private uint mCharacterID;

	private string mSectionName;

	private List<Item> mHarvestedItems;

	private ButcherShop mButcherShop;

	private uint mButcherShopID;

	private float mDecayTime;

	private List<BodySectionTiles> mTiles;

	private float mRotation;

	private SpriteEffects mSpriteEffect;

	private Vector2 mOffset;

	private List<BodyPartEquipmentTile> mEquipmentTiles;

	private Zombie mZombie;

	public CharacterHistory CharacterHistory => mCharacterHistory;

	public List<Item> HarvestedItems => mHarvestedItems;

	public ButcherShop ButcherShop
	{
		get
		{
			return mButcherShop;
		}
		set
		{
			mButcherShop = value;
		}
	}

	public BodyPartItem(Vector3 position, Character character, BodySection limb, string itemID)
		: base(position, itemID, (limb == null) ? character.Body.BodySections[0].MaterialID : limb.MaterialID)
	{
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(position);
		mCharacterHistory = character.History;
		mSectionName = ((limb == null) ? "corpse" : limb.Name);
		mTiles = new List<BodySectionTiles>();
		mOffset = new Vector2(0f, 0f);
		string baseSprite = character.Body.BodyDef().BaseSprite;
		if (baseSprite == "SPRITEID_NONE")
		{
			mTiles.Add(new BodySectionTiles(character.Body.GetRaceVisual().SpriteID, character.Body.SkinColor, left: false));
		}
		mRotation = 0f;
		mSpriteEffect = SpriteEffects.None;
		mEquipmentTiles = new List<BodyPartEquipmentTile>();
		mZombie = null;
		if (limb == null)
		{
			if (character.Body.StatusEffects.ContainsKey(HealthStatusAilment.ZombieVirus) && character.Body.AbilityLevel(BodyFunction.Thought) > 0f)
			{
				mZombie = GnomanEmpire.Instance.World.AIDirector.SpawnZombie(character);
			}
			List<float> corpseAngles = character.Body.BodyDef().CorpseAngles;
			mRotation = MathHelper.ToRadians(corpseAngles[GnomanEmpire.Instance.Rand.Next(corpseAngles.Count)]);
			if (GnomanEmpire.Instance.Rand.NextDouble() >= 0.5)
			{
				mSpriteEffect = SpriteEffects.FlipHorizontally;
			}
			if (baseSprite != "SPRITEID_NONE")
			{
				character.Body.BodySections[0].GetOffset(ref mOffset);
				List<BodySectionTiles> tiles = new List<BodySectionTiles>();
				character.Body.BodySections[0].GetTiles(ref tiles);
				mEquipmentTiles = character.Body.GetCorpseTiles();
				foreach (BodySectionTiles item in tiles)
				{
					mTiles.Add(item);
				}
			}
			List<Item> list = character.Body.UnequipAllAttached().Concat(character.Body.RemoveArtificialLimbs()).ToList();
			foreach (Item item2 in list)
			{
				item2.Abandon();
				item2.MoveTo(position);
				GnomanEmpire.Instance.Fortress.AddItem(item2);
				if (!(item2 is StorageContainer))
				{
					cell.RemoveObject(item2);
					base.ActuallyAddItem(item2);
				}
			}
		}
		else
		{
			if (baseSprite != "SPRITEID_NONE")
			{
				limb.GetOffset(ref mOffset);
				List<BodySectionTiles> tiles2 = new List<BodySectionTiles>();
				limb.GetTiles(ref tiles2, getMissing: true);
				IOrderedEnumerable<BodySectionTiles> orderedEnumerable = tiles2.OrderByDescending((BodySectionTiles tile) => tile.DrawOrder);
				foreach (BodySectionTiles item3 in orderedEnumerable)
				{
					mTiles.Add(item3);
				}
			}
			List<Item> list = limb.UnequipAllAttached();
			foreach (Item item4 in list)
			{
				item4.Abandon();
				item4.MoveTo(Position);
				GnomanEmpire.Instance.Fortress.AddItem(item4);
				if (!(item4 is StorageContainer))
				{
					cell.RemoveObject(item4);
					base.ActuallyAddItem(item4);
				}
			}
		}
		mHarvestedItems = Harvest(character, limb);
		mButcherShop = null;
		if (mZombie != null)
		{
			mDecayTime = GnomanEmpire.Instance.RandomInRange(0.1f, 0.25f) * 600f;
		}
		else
		{
			mDecayTime = EffectAmount(ItemEffectType.Rots) * GnomanEmpire.Instance.RandomInRange(0.75f, 1.25f) * 600f;
		}
	}

	public BodyPartItem(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
		mCharacterID = reader.ReadUInt32();
		mSectionName = reader.ReadString();
		int num = reader.ReadInt32();
		mHarvestedItems = new List<Item>(num);
		for (int i = 0; i < num; i++)
		{
			Item item = new Item(reader, entMan);
			mHarvestedItems.Add(item);
			if (GnomanEmpire.Instance.LoadingSaveVersion >= 2)
			{
				item.History = new ItemHistory(reader);
			}
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 2)
		{
			mHarvestedItems.Clear();
		}
		mButcherShopID = reader.ReadUInt32();
		mButcherShop = null;
		mDecayTime = reader.ReadSingle();
		num = reader.ReadInt32();
		mTiles = new List<BodySectionTiles>(num);
		for (int i = 0; i < num; i++)
		{
			mTiles.Add(new BodySectionTiles(reader));
		}
		mRotation = reader.ReadSingle();
		if (GnomanEmpire.Instance.LoadingSaveVersion < 13)
		{
			mSpriteEffect = SpriteEffects.None;
		}
		else
		{
			mSpriteEffect = (SpriteEffects)reader.ReadInt32();
		}
		mOffset = new Vector2(reader.ReadSingle(), reader.ReadSingle());
		mEquipmentTiles = new List<BodyPartEquipmentTile>();
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 10)
		{
			num = reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				mEquipmentTiles.Add(new BodyPartEquipmentTile(reader, mTiles));
			}
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 14)
		{
			mZombie = null;
		}
		else if (reader.ReadBoolean())
		{
			mZombie = new Zombie(reader, entMan);
			mZombie.History = new CharacterHistory(reader);
		}
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		HistoryManager historyManager = GnomanEmpire.Instance.Fortress.HistoryManager;
		mButcherShop = entityManager.Entity(mButcherShopID) as ButcherShop;
		mCharacterHistory = historyManager.History(mCharacterID);
		foreach (BodyPartEquipmentTile mEquipmentTile in mEquipmentTiles)
		{
			mEquipmentTile.OnSerializationComplete();
		}
		int num = 0;
		while (num < mEquipmentTiles.Count)
		{
			if (mEquipmentTiles[num].EquippedItem == null)
			{
				mEquipmentTiles.RemoveAt(num);
			}
			else
			{
				num++;
			}
		}
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mCharacterHistory.CharacterID);
		writer.Write(mSectionName);
		writer.Write(mHarvestedItems.Count);
		foreach (Item mHarvestedItem in mHarvestedItems)
		{
			mHarvestedItem.Serialize(writer);
			mHarvestedItem.History.Serialize(writer);
		}
		if (mButcherShop == null)
		{
			writer.Write(uint.MaxValue);
		}
		else
		{
			writer.Write(mButcherShop.ID);
		}
		writer.Write(mDecayTime);
		writer.Write(mTiles.Count);
		foreach (BodySectionTiles mTile in mTiles)
		{
			mTile.Serialize(writer);
		}
		writer.Write(mRotation);
		writer.Write((int)mSpriteEffect);
		writer.Write(mOffset.X);
		writer.Write(mOffset.Y);
		writer.Write(mEquipmentTiles.Count);
		foreach (BodyPartEquipmentTile mEquipmentTile in mEquipmentTiles)
		{
			mEquipmentTile.Serialize(writer, mTiles);
		}
		if (mZombie == null)
		{
			writer.Write(value: false);
			return;
		}
		writer.Write(value: true);
		mZombie.Serialize(writer);
		mZombie.History.Serialize(writer);
	}

	public override int TypeID()
	{
		return 33;
	}

	public override void OnSpawn()
	{
		base.OnSpawn();
		GnomanEmpire.Instance.EntityManager.AddToUpdateList(this);
	}

	public override string Name()
	{
		StringBuilder stringBuilder = new StringBuilder(mCharacterHistory.Name());
		if (mCharacterHistory.HasUniqueName())
		{
			stringBuilder.Append("'s");
		}
		stringBuilder.AppendFormat(" {0}", mSectionName);
		return stringBuilder.ToString();
	}

	public override void ShowDetailsUI()
	{
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new ViewBodyPartUI(GnomanEmpire.Instance.GuiManager.Manager, this));
	}

	public override bool CanContain(Item item)
	{
		return false;
	}

	public override void RemoveItem(Item item)
	{
		base.RemoveItem(item);
		if (mEquipmentTiles == null)
		{
			return;
		}
		foreach (BodyPartEquipmentTile mEquipmentTile in mEquipmentTiles)
		{
			if (mEquipmentTile.EquippedItem == item)
			{
				if (mEquipmentTile.SectionTile != null)
				{
					mEquipmentTile.SectionTile.DrawDecorations = true;
				}
				mEquipmentTiles.Remove(mEquipmentTile);
				break;
			}
		}
	}

	public override void DropAllItems()
	{
		if (mEquipmentTiles != null)
		{
			foreach (Item mContainedResource in mContainedResources)
			{
				foreach (BodyPartEquipmentTile mEquipmentTile in mEquipmentTiles)
				{
					if (mEquipmentTile.EquippedItem == mContainedResource)
					{
						if (mEquipmentTile.SectionTile != null)
						{
							mEquipmentTile.SectionTile.DrawDecorations = true;
						}
						mEquipmentTiles.Remove(mEquipmentTile);
						break;
					}
				}
			}
		}
		base.DropAllItems();
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 position, SpriteEffects spriteEffect)
	{
		Vector2 pos = GnomanEmpire.Instance.Camera.MapIndexToScreenCoords(Position) + mOffset;
		float lightLevel = Cell().LightLevel;
		List<BodySectionTiles> tiles = new List<BodySectionTiles>();
		foreach (BodySectionTiles mTile in mTiles)
		{
			tiles.Add(mTile);
		}
		if (mEquipmentTiles != null)
		{
			foreach (BodyPartEquipmentTile mEquipmentTile in mEquipmentTiles)
			{
				mEquipmentTile.GetTile(ref tiles);
			}
		}
		IOrderedEnumerable<BodySectionTiles> orderedEnumerable = tiles.OrderByDescending((BodySectionTiles tile) => tile.DrawOrder);
		foreach (BodySectionTiles item in orderedEnumerable)
		{
			item.Draw(spriteBatch, pos, lightLevel, mSpriteEffect, mRotation);
		}
	}

	public override void Update(float dt)
	{
		base.Update(dt);
		GnomanEmpire.Instance.EntityManager.AddToUpdateList(this);
		if (!Claimed && mButcherShop == null)
		{
			mDecayTime -= dt;
		}
		if (!(mDecayTime < 0f))
		{
			return;
		}
		if (mZombie != null)
		{
			mZombie.Body.SetCharacter(mZombie);
			mZombie.Mind.SetCharacter(mZombie);
			List<Item> list = new List<Item>(base.ContainedResources);
			foreach (Item item in list)
			{
				mZombie.EquipItem(item);
			}
			GnomanEmpire.Instance.EntityManager.SpawnEntityImmediate(mZombie);
			mZombie.MoveTo(Position);
			GnomanEmpire.Instance.World.NotificationManager.AddNotification($"{mCharacterHistory.Name()} has risen from the dead", Position);
		}
		DropAllItems();
		GnomanEmpire.Instance.Fortress.RemoveItem(this);
		GnomanEmpire.Instance.EntityManager.DeleteEntity(this);
	}

	private List<Item> Harvest(Character character, BodySection limb)
	{
		List<Item> harvestedItems = new List<Item>();
		List<BodySection> list = null;
		if (limb != null)
		{
			limb.BodyPart.HarvestItems(ref harvestedItems);
			list = limb.ConnectsTo;
		}
		else
		{
			list = character.Body.BodySections;
		}
		foreach (BodySection item in list)
		{
			if (!item.Status.HasFlag(BodySectionStatus.Missing))
			{
				item.BodyPart.HarvestItems(ref harvestedItems);
			}
		}
		return harvestedItems;
	}

	public int HarvestableItemsCount()
	{
		return mHarvestedItems.Count;
	}
}
