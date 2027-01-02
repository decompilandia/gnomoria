using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class Body
{
	private Character mCharacter;

	private uint mCharacterID;

	private List<BodySection> mBodySections;

	private bool mIsDead;

	private Dictionary<BodyFunction, int> mBodyFunctionTotal;

	private Dictionary<BodyFunction, int> mBodyFunctionCurrent;

	private Dictionary<BodyFunction, bool> mDamagedFunction;

	private Dictionary<BodyFunction, bool> mLostFunction;

	private Dictionary<EquipmentType, List<BodySection>> mEquipmentSlots;

	private Dictionary<EquipmentType, Item> mAdditionalEquipmentSlots;

	private List<KeyValuePair<EquipmentType, uint>> mAdditionalEquipmentIDs;

	private List<Item> mHeldItems;

	private List<uint> mHeldItemIDs;

	private List<Item> mEquippedItems;

	private List<uint> mEquippedItemIDs;

	private List<Item> mItemsToDrop;

	private List<uint> mItemToDropIDs;

	private List<Weapon> mHeldWeapons;

	private List<Weapon> mNaturalWeapons;

	private Dictionary<HealthStatusAilment, HealthStatusEffect> mStatusEffects;

	private readonly List<HealthStatusAilment> mExpiredStatusEffects = new List<HealthStatusAilment>();

	private int mRaceVisualIndex;

	private Color mSkinColor;

	private Color mHairColor;

	private float mBloodLevel;

	private float mBloodLossRate;

	private float mSpawnBloodTimer;

	private bool mIsSleeping;

	private float mRestLevel;

	private float mRestRate;

	private float mSleepToLevel;

	private float mHungerLevel;

	private float mThirstLevel;

	private float mLungCapacity;

	private List<float> mFarmedItemRegrowTimes;

	private float mGestationTime;

	private bool mReadyToMate;

	private float mDodgeTimer;

	private float mPickupWeaponTimer;

	private float mCombatValue;

	private float mMovementPenalty;

	private float mJobPenalty;

	private bool mLookingForFood;

	private bool mLookingForDrink;

	private Random mRand = new Random(GnomanEmpire.Instance.Rand.Next());

	private SFXEvent mBleedingSFX = null;

	public Character Character => mCharacter;

	public List<BodySection> BodySections => mBodySections;

	public bool IsDead => mIsDead;

	public Dictionary<EquipmentType, List<BodySection>> EquipmentSlots => mEquipmentSlots;

	public Dictionary<EquipmentType, Item> AdditionalEquipmentSlots => mAdditionalEquipmentSlots;

	public List<Item> HeldItems => mHeldItems;

	public List<Item> EquippedItems => mEquippedItems;

	public List<Item> ItemsToDrop => mItemsToDrop;

	public List<Weapon> HeldWeapons => mHeldWeapons;

	public List<Weapon> NaturalWeapons => mNaturalWeapons;

	public Dictionary<HealthStatusAilment, HealthStatusEffect> StatusEffects => mStatusEffects;

	public int RaceVisualIndex => mRaceVisualIndex;

	public Color SkinColor => mSkinColor;

	public Color HairColor => mHairColor;

	public float BloodLevel => mBloodLevel;

	public bool IsBleeding => mBloodLossRate > 0f;

	public bool IsBleedingALot => mBloodLossRate > 1.5f;

	public bool IsSleeping => mIsSleeping;

	public float RestLevel => mRestLevel;

	public bool IsTired => mRestLevel < mCharacter.RaceDef.TiredLevel;

	public bool IsExhausted => mRestLevel <= 0f;

	public bool ShouldPassOut => mRestLevel <= mCharacter.RaceDef.PassOutLevel;

	public float HungerLevel => mHungerLevel;

	public bool IsHungry => mHungerLevel < mCharacter.RaceDef.HungerLevel;

	public bool IsStarving => mHungerLevel < mCharacter.RaceDef.StarvationLevel;

	public float ThirstLevel => mThirstLevel;

	public bool IsThirsty => mThirstLevel < mCharacter.RaceDef.ThirstLevel;

	public bool IsDyingOfThirst => mThirstLevel < mCharacter.RaceDef.DyingOfThirstLevel;

	public bool IsSuffocating => mLungCapacity < 100f;

	public float LungCapacity => mLungCapacity;

	public bool IsPregnant => mGestationTime > 0f;

	public bool ReadyToMate
	{
		get
		{
			return mReadyToMate;
		}
		set
		{
			mReadyToMate = value;
		}
	}

	public bool CanDodge => mDodgeTimer <= 0f;

	public bool CanPickupWeapon => mPickupWeaponTimer <= 0f;

	public bool IsLookingForFood => mLookingForFood;

	public bool IsLookingForDrink => mLookingForDrink;

	public Body(Character character)
	{
		mCharacter = character;
		mNaturalWeapons = new List<Weapon>();
		mBodyFunctionTotal = new Dictionary<BodyFunction, int>();
		mBodyFunctionCurrent = new Dictionary<BodyFunction, int>();
		InitializeCounts(ref mBodyFunctionTotal);
		InitializeCounts(ref mBodyFunctionCurrent);
		mBodySections = new List<BodySection>();
		mEquipmentSlots = new Dictionary<EquipmentType, List<BodySection>>();
		mAdditionalEquipmentSlots = new Dictionary<EquipmentType, Item>();
		mCombatValue = 0f;
		mMovementPenalty = 0f;
		mJobPenalty = 0f;
		mDodgeTimer = 0f;
		mPickupWeaponTimer = 0f;
		mRaceVisualIndex = mCharacter.RaceDef.RandomRaceVisualIndex(mRand);
		RaceVisual raceVisual = mCharacter.RaceDef.RaceVisuals[mRaceVisualIndex];
		Vector4 vector;
		if (raceVisual.SkinColorTemplateIndex == -1)
		{
			vector = raceVisual.RandomSkinColor(mRand);
		}
		else
		{
			string id = mCharacter.TemplateMaterialIDs[raceVisual.SkinColorTemplateIndex];
			vector = GnomanEmpire.Instance.GameDefs.MaterialDef(id).Color;
		}
		mSkinColor = new Color((int)vector.X, (int)vector.Y, (int)vector.Z, (int)vector.W);
		Vector4 vector2 = raceVisual.RandomHairColor(mRand);
		mHairColor = new Color((int)vector2.X, (int)vector2.Y, (int)vector2.Z, (int)vector2.W);
		BodyDef bodyDef = GnomanEmpire.Instance.GameDefs.BodyDef(mCharacter.RaceDef.BodyID);
		foreach (EquipmentType additionalEquipmentSlot in bodyDef.AdditionalEquipmentSlots)
		{
			AddAdditionalEquipmentSlot(additionalEquipmentSlot);
		}
		BodySection bodySection = new BodySection(this, bodyDef.MainBody);
		mIsDead = false;
		mStatusEffects = new Dictionary<HealthStatusAilment, HealthStatusEffect>();
		mBloodLevel = 100f;
		mBloodLossRate = 0f;
		mSpawnBloodTimer = 0f;
		mIsSleeping = false;
		mRestLevel = 100f;
		mRestRate = 0f;
		mSleepToLevel = 100f;
		mHungerLevel = 100f;
		mThirstLevel = 100f;
		mLungCapacity = 100f;
		mDamagedFunction = new Dictionary<BodyFunction, bool>();
		mLostFunction = new Dictionary<BodyFunction, bool>();
		mHeldItems = new List<Item>();
		mHeldWeapons = new List<Weapon>();
		mEquippedItems = new List<Item>();
		mItemsToDrop = new List<Item>();
		mFarmedItemRegrowTimes = new List<float>();
		foreach (FarmedAnimalItemDef farmedItem in bodyDef.FarmedItems)
		{
			mFarmedItemRegrowTimes.Add(0f);
		}
		mGestationTime = 0f;
		mReadyToMate = false;
		mLookingForFood = false;
		mLookingForDrink = false;
	}

	public Body(Body body)
	{
		mCharacter = body.mCharacter;
		mNaturalWeapons = body.mNaturalWeapons;
		mBodyFunctionTotal = body.mBodyFunctionTotal;
		mBodyFunctionCurrent = new Dictionary<BodyFunction, int>();
		InitializeCounts(ref mBodyFunctionTotal);
		InitializeCounts(ref mBodyFunctionCurrent);
		mBodySections = new List<BodySection>();
		mEquipmentSlots = new Dictionary<EquipmentType, List<BodySection>>();
		mAdditionalEquipmentSlots = new Dictionary<EquipmentType, Item>();
		mCombatValue = 0f;
		mMovementPenalty = 0f;
		mJobPenalty = 0f;
		mDodgeTimer = 0f;
		mPickupWeaponTimer = 0f;
		mLookingForFood = false;
		mLookingForDrink = false;
	}

	public Body(string bodyID, BinaryReader reader)
	{
		mCharacterID = reader.ReadUInt32();
		mNaturalWeapons = new List<Weapon>();
		mEquipmentSlots = new Dictionary<EquipmentType, List<BodySection>>();
		mAdditionalEquipmentSlots = new Dictionary<EquipmentType, Item>();
		BodyDef bodyDef = GnomanEmpire.Instance.GameDefs.BodyDef(bodyID);
		foreach (EquipmentType additionalEquipmentSlot in bodyDef.AdditionalEquipmentSlots)
		{
			AddAdditionalEquipmentSlot(additionalEquipmentSlot);
		}
		mBodySections = new List<BodySection>();
		BodySection bodySection = new BodySection(this, bodyDef.MainBody, "", reader);
		mRaceVisualIndex = reader.ReadInt32();
		mSkinColor = new Color(reader.ReadByte(), reader.ReadByte(), reader.ReadByte(), reader.ReadByte());
		mHairColor = new Color(reader.ReadByte(), reader.ReadByte(), reader.ReadByte(), reader.ReadByte());
		mIsDead = reader.ReadBoolean();
		int num = reader.ReadInt32();
		mStatusEffects = new Dictionary<HealthStatusAilment, HealthStatusEffect>(num);
		for (int i = 0; i < num; i++)
		{
			HealthStatusEffect healthStatusEffect = new HealthStatusEffect(reader);
			mStatusEffects.Add(healthStatusEffect.Ailment, healthStatusEffect);
		}
		mBloodLevel = reader.ReadSingle();
		mBloodLossRate = reader.ReadSingle();
		mSpawnBloodTimer = reader.ReadSingle();
		mIsSleeping = reader.ReadBoolean();
		mRestLevel = reader.ReadSingle();
		mRestRate = reader.ReadSingle();
		mSleepToLevel = reader.ReadSingle();
		mHungerLevel = reader.ReadSingle();
		mThirstLevel = reader.ReadSingle();
		num = reader.ReadInt32();
		mBodyFunctionTotal = new Dictionary<BodyFunction, int>(num);
		for (int i = 0; i < num; i++)
		{
			mBodyFunctionTotal.Add((BodyFunction)reader.ReadInt32(), reader.ReadInt32());
		}
		num = reader.ReadInt32();
		mBodyFunctionCurrent = new Dictionary<BodyFunction, int>(num);
		for (int i = 0; i < num; i++)
		{
			mBodyFunctionCurrent.Add((BodyFunction)reader.ReadInt32(), reader.ReadInt32());
		}
		num = reader.ReadInt32();
		mDamagedFunction = new Dictionary<BodyFunction, bool>(num);
		for (int i = 0; i < num; i++)
		{
			mDamagedFunction.Add((BodyFunction)reader.ReadInt32(), reader.ReadBoolean());
		}
		num = reader.ReadInt32();
		mLostFunction = new Dictionary<BodyFunction, bool>(num);
		for (int i = 0; i < num; i++)
		{
			mLostFunction.Add((BodyFunction)reader.ReadInt32(), reader.ReadBoolean());
		}
		num = reader.ReadInt32();
		mHeldItemIDs = new List<uint>(num);
		mHeldItems = new List<Item>(num);
		for (int i = 0; i < num; i++)
		{
			mHeldItemIDs.Add(reader.ReadUInt32());
		}
		num = reader.ReadInt32();
		mHeldWeapons = new List<Weapon>(num);
		for (int i = 0; i < num; i++)
		{
			mHeldWeapons.Add(new Weapon(reader));
		}
		num = reader.ReadInt32();
		mEquippedItemIDs = new List<uint>(num);
		mEquippedItems = new List<Item>(num);
		for (int i = 0; i < num; i++)
		{
			mEquippedItemIDs.Add(reader.ReadUInt32());
		}
		num = reader.ReadInt32();
		mItemToDropIDs = new List<uint>(num);
		mItemsToDrop = new List<Item>(num);
		for (int i = 0; i < num; i++)
		{
			mItemToDropIDs.Add(reader.ReadUInt32());
		}
		num = reader.ReadInt32();
		mFarmedItemRegrowTimes = new List<float>(num);
		for (int i = 0; i < num; i++)
		{
			mFarmedItemRegrowTimes.Add(reader.ReadSingle());
		}
		mGestationTime = reader.ReadSingle();
		mReadyToMate = reader.ReadBoolean();
		mCombatValue = reader.ReadSingle();
		mDodgeTimer = reader.ReadSingle();
		mPickupWeaponTimer = reader.ReadSingle();
		mAdditionalEquipmentIDs = new List<KeyValuePair<EquipmentType, uint>>();
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 5 && mAdditionalEquipmentSlots.Count > 0)
		{
			int num2 = 1;
			if (GnomanEmpire.Instance.LoadingSaveVersion >= 29)
			{
				num2 = 2;
			}
			for (int i = 0; i < num2; i++)
			{
				mAdditionalEquipmentIDs.Add(new KeyValuePair<EquipmentType, uint>((EquipmentType)reader.ReadInt32(), reader.ReadUInt32()));
			}
		}
		if (AbilityLevel(BodyFunction.Stand) > 0.5f)
		{
			RemoveStatusAilment(HealthStatusAilment.FallenOver);
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 36)
		{
			mLookingForFood = false;
			mLookingForDrink = false;
		}
		else
		{
			mLookingForFood = reader.ReadBoolean();
			mLookingForDrink = reader.ReadBoolean();
		}
	}

	public void Serialize(BinaryWriter writer)
	{
		if (mCharacter == null)
		{
			writer.Write(uint.MaxValue);
		}
		else
		{
			writer.Write(mCharacter.ID);
		}
		foreach (BodySection mBodySection in mBodySections)
		{
			mBodySection.Serialize(writer);
		}
		writer.Write(mRaceVisualIndex);
		writer.Write(mSkinColor.R);
		writer.Write(mSkinColor.G);
		writer.Write(mSkinColor.B);
		writer.Write(mSkinColor.A);
		writer.Write(mHairColor.R);
		writer.Write(mHairColor.G);
		writer.Write(mHairColor.B);
		writer.Write(mHairColor.A);
		writer.Write(mIsDead);
		writer.Write(mStatusEffects.Count);
		foreach (KeyValuePair<HealthStatusAilment, HealthStatusEffect> mStatusEffect in mStatusEffects)
		{
			mStatusEffect.Value.Serialize(writer);
		}
		writer.Write(mBloodLevel);
		writer.Write(mBloodLossRate);
		writer.Write(mSpawnBloodTimer);
		writer.Write(mIsSleeping);
		writer.Write(mRestLevel);
		writer.Write(mRestRate);
		writer.Write(mSleepToLevel);
		writer.Write(mHungerLevel);
		writer.Write(mThirstLevel);
		writer.Write(mBodyFunctionTotal.Count);
		foreach (KeyValuePair<BodyFunction, int> item in mBodyFunctionTotal)
		{
			writer.Write((int)item.Key);
			writer.Write(item.Value);
		}
		writer.Write(mBodyFunctionCurrent.Count);
		foreach (KeyValuePair<BodyFunction, int> item2 in mBodyFunctionCurrent)
		{
			writer.Write((int)item2.Key);
			writer.Write(item2.Value);
		}
		writer.Write(mDamagedFunction.Count);
		foreach (KeyValuePair<BodyFunction, bool> item3 in mDamagedFunction)
		{
			writer.Write((int)item3.Key);
			writer.Write(item3.Value);
		}
		writer.Write(mLostFunction.Count);
		foreach (KeyValuePair<BodyFunction, bool> item4 in mLostFunction)
		{
			writer.Write((int)item4.Key);
			writer.Write(item4.Value);
		}
		writer.Write(mHeldItems.Count);
		foreach (Item mHeldItem in mHeldItems)
		{
			writer.Write(mHeldItem.ID);
		}
		writer.Write(mHeldWeapons.Count);
		foreach (Weapon mHeldWeapon in mHeldWeapons)
		{
			mHeldWeapon.Serialize(writer);
		}
		writer.Write(mEquippedItems.Count);
		foreach (Item mEquippedItem in mEquippedItems)
		{
			writer.Write(mEquippedItem.ID);
		}
		writer.Write(mItemsToDrop.Count);
		foreach (Item item5 in mItemsToDrop)
		{
			writer.Write(item5.ID);
		}
		writer.Write(mFarmedItemRegrowTimes.Count);
		foreach (float mFarmedItemRegrowTime in mFarmedItemRegrowTimes)
		{
			float value = mFarmedItemRegrowTime;
			writer.Write(value);
		}
		writer.Write(mGestationTime);
		writer.Write(mReadyToMate);
		writer.Write(mCombatValue);
		writer.Write(mDodgeTimer);
		writer.Write(mPickupWeaponTimer);
		foreach (KeyValuePair<EquipmentType, Item> mAdditionalEquipmentSlot in mAdditionalEquipmentSlots)
		{
			writer.Write((int)mAdditionalEquipmentSlot.Key);
			if (mAdditionalEquipmentSlot.Value == null)
			{
				writer.Write(uint.MaxValue);
			}
			else
			{
				writer.Write(mAdditionalEquipmentSlot.Value.ID);
			}
		}
		writer.Write(mLookingForFood);
		writer.Write(mLookingForDrink);
	}

	public void OnSerializationComplete()
	{
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		mCharacter = entityManager.Entity(mCharacterID) as Character;
		foreach (uint mHeldItemID in mHeldItemIDs)
		{
			if (entityManager.Entity(mHeldItemID) is Item item)
			{
				mHeldItems.Add(item);
			}
		}
		mHeldItemIDs = null;
		foreach (uint mEquippedItemID in mEquippedItemIDs)
		{
			if (entityManager.Entity(mEquippedItemID) is Item item2)
			{
				mMovementPenalty += item2.MovementPenalty();
				mJobPenalty += item2.JobPenalty();
				mEquippedItems.Add(item2);
			}
		}
		mEquippedItemIDs = null;
		foreach (uint mItemToDropID in mItemToDropIDs)
		{
			if (entityManager.Entity(mItemToDropID) is Item item3)
			{
				mItemsToDrop.Add(item3);
			}
		}
		mItemToDropIDs = null;
		foreach (BodySection mBodySection in mBodySections)
		{
			mBodySection.OnSerializationComplete();
		}
		foreach (Weapon mHeldWeapon in mHeldWeapons)
		{
			mHeldWeapon.OnSerializationComplete();
		}
		int num = 0;
		while (num < mHeldWeapons.Count)
		{
			if (mHeldWeapons[num].Item != null)
			{
				num++;
				continue;
			}
			bool flag = false;
			AttackDef[] attackMoves = mHeldWeapons[num].AttackMoves;
			foreach (AttackDef attackDef in attackMoves)
			{
				if (attackDef.RequiresAmmo)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				mHeldWeapons.RemoveAt(num);
			}
			else
			{
				num++;
			}
		}
		foreach (KeyValuePair<EquipmentType, uint> mAdditionalEquipmentID in mAdditionalEquipmentIDs)
		{
			mAdditionalEquipmentSlots[mAdditionalEquipmentID.Key] = entityManager.Entity(mAdditionalEquipmentID.Value) as Item;
		}
		mAdditionalEquipmentIDs = null;
	}

	public void OnDelete()
	{
		mCharacter = null;
		foreach (BodySection mBodySection in mBodySections)
		{
			mBodySection.OnDelete();
		}
	}

	public bool Update(float dt)
	{
		if (mIsDead)
		{
			return false;
		}
		mBloodLevel -= mBloodLossRate * mCharacter.RaceDef.BloodLossRate * dt;
		if (mBloodLevel < 0f)
		{
			mIsDead = true;
			return true;
		}
		if (mBloodLossRate > 0f)
		{
			mCharacter.Mind.AdjustHappiness(1f / 12f * (0f - dt));
			mSpawnBloodTimer -= dt * mBloodLossRate;
			if (mSpawnBloodTimer < 0f)
			{
				mSpawnBloodTimer = GnomanEmpire.Instance.RandomInRange(0f, 0.5f);
				if (!mCharacter.Cell().HasBlood())
				{
					GnomanEmpire.Instance.EntityManager.SpawnEntity(new Blood(mCharacter.Position, mCharacter.ID, IsBleedingALot));
				}
			}
		}
		if (mIsSleeping)
		{
			mRestLevel += 100f / (600f * mCharacter.RaceDef.RestTime / mRestRate) * dt;
		}
		else if (mCharacter.RaceDef.ExhaustionTime > 0f)
		{
			mRestLevel -= 100f / (600f * mCharacter.RaceDef.ExhaustionTime) * dt / mCharacter.AttributeLevel(CharacterAttributeType.Fitness);
		}
		if (mCharacter.RaceDef.HungerRate > 0f)
		{
			mHungerLevel -= 100f / (600f * mCharacter.RaceDef.HungerRate) * dt / mCharacter.AttributeLevel(CharacterAttributeType.Fitness);
		}
		if (mHungerLevel < 0f)
		{
			mIsDead = true;
			return true;
		}
		if (IsStarving)
		{
			mCharacter.Mind.AdjustHappiness(1f / 12f * (0f - dt));
		}
		if (mCharacter.RaceDef.ThirstRate > 0f)
		{
			mThirstLevel -= 100f / (600f * mCharacter.RaceDef.ThirstRate) * dt / mCharacter.AttributeLevel(CharacterAttributeType.Fitness);
		}
		if (mThirstLevel < 0f)
		{
			mIsDead = true;
			return true;
		}
		if (IsDyingOfThirst)
		{
			mCharacter.Mind.AdjustHappiness(1f / 12f * (0f - dt));
		}
		if (mBodyFunctionTotal[BodyFunction.Breathe] != 0 && mCharacter.Cell().WillSuffocate())
		{
			mLungCapacity -= dt * 10f;
			if (mLungCapacity < 0f)
			{
				mIsDead = true;
				return true;
			}
		}
		else
		{
			mLungCapacity = 100f;
		}
		if (mStatusEffects.Count > 0)
		{
			List<HealthStatusAilment> list = mExpiredStatusEffects;
			list.Clear();
			foreach (KeyValuePair<HealthStatusAilment, HealthStatusEffect> mStatusEffect in mStatusEffects)
			{
				if (mStatusEffect.Value.Update(dt))
				{
					list.Add(mStatusEffect.Key);
				}
			}
			foreach (HealthStatusAilment item in list)
			{
				mStatusEffects.Remove(item);
			}
		}
		for (int i = 0; i < mFarmedItemRegrowTimes.Count; i++)
		{
			if (mFarmedItemRegrowTimes[i] > 0f)
			{
				mFarmedItemRegrowTimes[i] -= dt;
			}
		}
		if (mGestationTime > 0f)
		{
			mGestationTime -= dt;
			if (mGestationTime <= 0f)
			{
				GiveBirth();
			}
		}
		float num = mCharacter.AttributeLevel(CharacterAttributeType.Nimbleness);
		foreach (HealthStatusAilment key in mStatusEffects.Keys)
		{
			if (key == HealthStatusAilment.Unconcious)
			{
				num = 0f;
				break;
			}
			num *= 0.9f;
		}
		SquadPosition squadPosition = mCharacter.SquadPosition();
		float num2 = 1f;
		if (squadPosition != null && squadPosition.Perk == SquadPositionPerk.WayOfTheGnome && mEquippedItems.Count == 0 && mHeldItems.Count == 0)
		{
			float num3 = mCharacter.SkillLevel(GnomanEmpire.Instance.GameDefs.CharacterSettings.DodgeSkill);
			num3 *= 1f + num3 / 200f;
			num2 = 1f + num3 / 100f;
		}
		if (mDodgeTimer > 0f)
		{
			mDodgeTimer -= dt * num * num2;
		}
		if (mPickupWeaponTimer > 0f)
		{
			mPickupWeaponTimer -= dt * num;
		}
		StockManager stockManager = GnomanEmpire.Instance.Fortress.StockManager;
		UniformSettings uniformSettings = GnomanEmpire.Instance.GameDefs.UniformSettings;
		foreach (Weapon mHeldWeapon in mHeldWeapons)
		{
			float num4 = 1f;
			if (squadPosition != null)
			{
				if (squadPosition.Perk == SquadPositionPerk.Frenzy && mHeldItems.Count == 2 && !uniformSettings.IsShield(mHeldItems[0].ItemID) && !uniformSettings.IsShield(mHeldItems[1].ItemID))
				{
					num4 = 1.2f;
				}
				if (mCharacter.Squad.Formation != null && mCharacter.Squad.Formation.Perk == FormationPerk.FireAtWill && mHeldWeapon.MaxRange(mCharacter) > 2f)
				{
					num4 = mCharacter.Squad.FormationAttackSpeedBonus();
				}
			}
			mHeldWeapon.Update(dt * num * num4);
		}
		float num5 = 1f;
		if (squadPosition != null && squadPosition.Perk == SquadPositionPerk.WayOfTheGnome && mEquippedItems.Count == 0)
		{
			num5 = 1f + (float)mCharacter.SkillLevel(CharacterSkillType.NaturalAttack.ToString()) / 100f;
		}
		foreach (Weapon mNaturalWeapon in mNaturalWeapons)
		{
			mNaturalWeapon.Update(dt * num * num5);
		}
		if (mBleedingSFX != null)
		{
			if (mCharacter != null)
			{
				mBleedingSFX.Position = mCharacter.Position;
			}
			mBleedingSFX.Update();
			if (GnomanEmpire.Instance.World.Paused.Value)
			{
				mBleedingSFX.Paused = true;
			}
			else if (mBleedingSFX.Paused)
			{
				mBleedingSFX.Paused = false;
			}
		}
		return false;
	}

	public void AddSection(BodySection section)
	{
		mBodySections.Add(section);
		AddEquipmentSlot(section);
	}

	public void AddFunction(BodyPart bodyPart)
	{
		if (bodyPart.Function != 0)
		{
			mBodyFunctionTotal[bodyPart.Function]++;
			mBodyFunctionCurrent[bodyPart.Function]++;
		}
	}

	public void RemoveFunction(BodyFunction function)
	{
		if (function != 0)
		{
			mBodyFunctionTotal[function]--;
			mBodyFunctionCurrent[function]--;
		}
	}

	public void RegainFunction(BodyPart bodyPart)
	{
		if (bodyPart.Function != 0)
		{
			mBodyFunctionCurrent[bodyPart.Function]++;
			if (bodyPart.Function == BodyFunction.Stand && AbilityLevel(BodyFunction.Stand) > 0.5f)
			{
				RemoveStatusAilment(HealthStatusAilment.FallenOver);
			}
		}
	}

	public void LostFunction(BodyPart bodyPart)
	{
		if (bodyPart.Function != 0)
		{
			if (bodyPart.Function == BodyFunction.Grip && bodyPart.BodySection.HeldItem != null && !mItemsToDrop.Contains(bodyPart.BodySection.HeldItem))
			{
				mItemsToDrop.Add(bodyPart.BodySection.HeldItem);
			}
			mLostFunction[bodyPart.Function] = true;
			mBodyFunctionCurrent[bodyPart.Function]--;
			if (mBodyFunctionCurrent[bodyPart.Function] <= 0)
			{
				CompletelyLostFunction(bodyPart.Function);
			}
		}
	}

	public void DamageFunction(BodyPart bodyPart)
	{
		if (bodyPart.Function == BodyFunction.None)
		{
			return;
		}
		if (bodyPart.Function == BodyFunction.Grip && bodyPart.BodySection.HeldItem != null && !mItemsToDrop.Contains(bodyPart.BodySection.HeldItem))
		{
			ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(bodyPart.BodySection.HeldItem.ItemID);
			if (mRand.NextDouble() > (double)((0.5f + mCharacter.SkillModifier(itemDef.WeaponDef.Skill)) * mCharacter.AttributeLevel(CharacterAttributeType.Fitness)))
			{
				mItemsToDrop.Add(bodyPart.BodySection.HeldItem);
			}
		}
		mDamagedFunction[bodyPart.Function] = true;
	}

	private void InitializeCounts(ref Dictionary<BodyFunction, int> functions)
	{
		for (BodyFunction bodyFunction = BodyFunction.Thought; bodyFunction < BodyFunction.Count; bodyFunction++)
		{
			functions[bodyFunction] = 0;
		}
	}

	public float AbilityLevel(BodyFunction bodyFunction)
	{
		if (mBodyFunctionTotal[bodyFunction] == 0)
		{
			if (bodyFunction == BodyFunction.Wing)
			{
				return 0f;
			}
			return 1f;
		}
		return (float)mBodyFunctionCurrent[bodyFunction] / (float)mBodyFunctionTotal[bodyFunction];
	}

	public float MoveSpeed()
	{
		if (mIsSleeping)
		{
			return 0f;
		}
		float num = mCharacter.RaceDef.MoveSpeed * ExhaustionModifier() * mCharacter.AttributeLevel(CharacterAttributeType.Nimbleness);
		if (mStatusEffects.ContainsKey(HealthStatusAilment.FallenOver))
		{
			num *= 0.1f;
		}
		num *= MovementPenalty();
		SquadPosition squadPosition = mCharacter.SquadPosition();
		if (squadPosition != null)
		{
			if (squadPosition.Perk == SquadPositionPerk.Scout)
			{
				num *= 1.2f;
			}
			else if (squadPosition.Perk == SquadPositionPerk.SurvivalInstinct && IsBleeding)
			{
				num *= 1.4f;
			}
		}
		return num;
	}

	public float ExhaustionModifier()
	{
		return MathHelper.Clamp(mRestLevel / mCharacter.RaceDef.TiredLevel, 0.5f, 1f);
	}

	public float StarvationModifier()
	{
		return MathHelper.Clamp(mHungerLevel / mCharacter.RaceDef.StarvationLevel, 0.5f, 1f);
	}

	public float ThirstModifier()
	{
		return MathHelper.Clamp(mThirstLevel / mCharacter.RaceDef.DyingOfThirstLevel, 0.5f, 1f);
	}

	private void CompletelyLostFunction(BodyFunction bodyFunction)
	{
		switch (bodyFunction)
		{
		case BodyFunction.Thought:
		case BodyFunction.Circulation:
		case BodyFunction.Breathe:
		case BodyFunction.Throat:
			mIsDead = true;
			break;
		case BodyFunction.Sight:
			break;
		}
	}

	public void AddNaturalWeapon(Weapon weapon)
	{
		mNaturalWeapons.Add(weapon);
	}

	public void LoseNaturalWeapon(Weapon weapon)
	{
		mNaturalWeapons.Remove(weapon);
	}

	public List<Weapon> Weapons()
	{
		return Weapons(rangeCheck: false);
	}

	private List<Weapon> Weapons(bool rangeCheck, float distanceSquared = 0f)
	{
		List<Weapon> list = new List<Weapon>();
		foreach (Weapon mHeldWeapon in mHeldWeapons)
		{
			if (mHeldWeapon.CanAttack() && (!rangeCheck || mHeldWeapon.WithinRange(distanceSquared, mCharacter)))
			{
				list.Add(mHeldWeapon);
			}
		}
		if (mHeldWeapons.Count > 0)
		{
			return list;
		}
		foreach (Weapon mNaturalWeapon in mNaturalWeapons)
		{
			if (mNaturalWeapon.CanAttack() && (!rangeCheck || mNaturalWeapon.WithinRange(distanceSquared, mCharacter)))
			{
				list.Add(mNaturalWeapon);
			}
		}
		return list;
	}

	public List<Weapon> Weapons(float distanceSquared)
	{
		return Weapons(rangeCheck: true, distanceSquared);
	}

	public List<Weapon> DefenseWeapons()
	{
		List<Weapon> list = new List<Weapon>();
		foreach (Weapon mHeldWeapon in mHeldWeapons)
		{
			if (mHeldWeapon.CanDefend())
			{
				list.Add(mHeldWeapon);
			}
		}
		if (mHeldWeapons.Count > 0)
		{
			return list;
		}
		foreach (Weapon mNaturalWeapon in mNaturalWeapons)
		{
			if (mNaturalWeapon.CanDefend())
			{
				list.Add(mNaturalWeapon);
			}
		}
		return list;
	}

	public bool HasWeaponInRange(float distanceSquared)
	{
		foreach (Weapon mHeldWeapon in mHeldWeapons)
		{
			if (mHeldWeapon.WithinRange(distanceSquared, mCharacter))
			{
				return true;
			}
		}
		if (mHeldWeapons.Count > 0)
		{
			return false;
		}
		foreach (Weapon mNaturalWeapon in mNaturalWeapons)
		{
			if (mNaturalWeapon.WithinRange(distanceSquared, mCharacter))
			{
				return true;
			}
		}
		return false;
	}

	public float MaxRange()
	{
		float num = 1f;
		foreach (Weapon mHeldWeapon in mHeldWeapons)
		{
			float num2 = mHeldWeapon.MaxRange(mCharacter);
			if (num2 > num)
			{
				num = num2;
			}
		}
		if (mHeldWeapons.Count > 0)
		{
			return num;
		}
		foreach (Weapon mNaturalWeapon in mNaturalWeapons)
		{
			float num2 = mNaturalWeapon.MaxRange(mCharacter);
			if (num2 > num)
			{
				num = num2;
			}
		}
		return num;
	}

	public bool HasAmmo(Weapon weapon)
	{
		if (weapon.WeaponDef.AmmoItemID == "ITEMID_NONE")
		{
			return true;
		}
		ItemSettings itemSettings = GnomanEmpire.Instance.GameDefs.ItemSettings;
		List<Item> list = EquippedItemsInSlot(EquipmentType.Back);
		foreach (Item item in list)
		{
			if (!itemSettings.ContainersByAmmoItemID(weapon.WeaponDef.AmmoItemID).Contains(item.ItemID) || !(item is StorageContainer storageContainer) || storageContainer.ContainedResources.Count <= 0)
			{
				continue;
			}
			return true;
		}
		return false;
	}

	public Item ConsumeAmmo(string ammoType, bool deleteAmmo = true)
	{
		if (GnomanEmpire.Instance.GameDefs.ItemSettings.ItemIDToAmmoID(ammoType) == "AMMOID_NONE")
		{
			return null;
		}
		List<Item> list = EquippedItemsInSlot(EquipmentType.Back);
		foreach (Item item2 in list)
		{
			if (!(item2 is StorageContainer storageContainer) || storageContainer.ContainedResources.Count == 0)
			{
				continue;
			}
			Item item = storageContainer.ContainedResources[storageContainer.ContainedResources.Count - 1];
			if (!(item.ItemID == ammoType))
			{
				continue;
			}
			if (deleteAmmo)
			{
				storageContainer.RemoveItem(item);
				item.Destroy();
			}
			return item;
		}
		return null;
	}

	public void Dodged()
	{
		mDodgeTimer += mCharacter.RaceDef.DodgeTime;
	}

	public void Damage(Attack attack, BodySection sectionHit, ref List<string> hitEffects, ref List<string> statusEffects)
	{
		if (!mBodySections.Contains(sectionHit))
		{
			return;
		}
		WakeUp();
		mDamagedFunction.Clear();
		mLostFunction.Clear();
		mItemsToDrop.Clear();
		List<HealthStatusAilment> list = new List<HealthStatusAilment>();
		foreach (HealthStatusAilment key in mStatusEffects.Keys)
		{
			list.Add(key);
		}
		BodySectionStatus status = sectionHit.Status;
		sectionHit.Damage(attack, ref hitEffects);
		mBloodLossRate = CombinedBloodLossRate();
		CombineStatusEffects(status, sectionHit, ref statusEffects);
		CombineDamageFunctions(ref statusEffects);
		CombineLostFunctions(ref statusEffects);
		CombineAilments(list, ref statusEffects);
	}

	private void CombineStatusEffects(BodySectionStatus oldStatus, BodySection section, ref List<string> statusEffects)
	{
		BodySectionStatus status = section.Status;
		if (oldStatus == status)
		{
			return;
		}
		string text = "";
		if (!mCharacter.HasUniqueName())
		{
			text = "The ";
		}
		text += mCharacter.Name();
		statusEffects.Add(text);
		foreach (BodySectionStatus value in Enum.GetValues(typeof(BodySectionStatus)))
		{
			if (oldStatus.HasFlag(value) || !status.HasFlag(value))
			{
				continue;
			}
			switch (value)
			{
			case BodySectionStatus.Destroyed:
				if (statusEffects.Count == 1)
				{
					statusEffects[0] += "'s";
					statusEffects.Add($"{section.Name} has been mangled");
				}
				else
				{
					statusEffects.Add($"{mCharacter.History.PossessivePronoun()} {section.Name} has been mangled");
				}
				break;
			case BodySectionStatus.Missing:
				if (section.IsConnection)
				{
					foreach (BodySection item in section.ConnectsTo)
					{
						statusEffects.Add($"lost {mCharacter.History.PossessivePronoun()} {item.Name}");
						mCharacter.LostLimb(item);
					}
				}
				else
				{
					statusEffects.Add($"lost {mCharacter.History.PossessivePronoun()} {section.Name}");
					mCharacter.LostLimb(section);
				}
				break;
			case BodySectionStatus.Bleeding:
				if (statusEffects.Count == 1)
				{
					statusEffects[0] += "'s";
					statusEffects.Add($"{section.Name} is bleeding");
				}
				else
				{
					statusEffects.Add($"{mCharacter.History.PossessivePronoun()} {section.Name} is bleeding");
				}
				break;
			case BodySectionStatus.StruckArtery:
				statusEffects.Add("an artery has been struck");
				break;
			case BodySectionStatus.InternalBleeding:
				statusEffects.Add($"has internal bleeding");
				break;
			}
		}
	}

	private void CombineDamageFunctions(ref List<string> statusEffects)
	{
		if (statusEffects.Count == 0 && mDamagedFunction.Count > 0)
		{
			string text = "";
			if (!mCharacter.HasUniqueName())
			{
				text = "The ";
			}
			text += mCharacter.Name();
			statusEffects.Add(text);
		}
		using Dictionary<BodyFunction, bool>.KeyCollection.Enumerator enumerator = mDamagedFunction.Keys.GetEnumerator();
		while (enumerator.MoveNext())
		{
			switch (enumerator.Current)
			{
			case BodyFunction.Thought:
				statusEffects.Add("is dazed");
				AddStatusAilment(HealthStatusAilment.Dazed, (float)mRand.NextDouble() * 2f + 2f, (float)mRand.NextDouble() * 0.5f + 1f, effectRecoveryRate: false);
				break;
			case BodyFunction.Circulation:
				if (mCharacter is Automaton)
				{
					statusEffects.Add("is losing power");
				}
				else
				{
					statusEffects.Add("is feeling faint");
				}
				AddStatusAilment(HealthStatusAilment.Faint, (float)mRand.NextDouble() * 2f + 2f, (float)mRand.NextDouble() * 0.5f + 1f, effectRecoveryRate: false);
				break;
			case BodyFunction.Breathe:
				statusEffects.Add("is having trouble breathing");
				AddStatusAilment(HealthStatusAilment.Winded, (float)mRand.NextDouble() * 2f + 2f, (float)mRand.NextDouble() * 0.5f + 1f, effectRecoveryRate: false);
				break;
			case BodyFunction.Throat:
				statusEffects.Add("is suffocating");
				AddStatusAilment(HealthStatusAilment.Winded, (float)mRand.NextDouble() * 2f + 2f, (float)mRand.NextDouble() * 0.5f + 1f, effectRecoveryRate: false);
				break;
			case BodyFunction.Stand:
				if (!(AbilityLevel(BodyFunction.Stand) > 0.5f))
				{
					break;
				}
				if (!mStatusEffects.ContainsKey(HealthStatusAilment.FallenOver))
				{
					statusEffects.Add("falls to the ground");
					if (mCharacter != null)
					{
						GnomanEmpire.Instance.AudioManager.FireSFXEvent3D("FALL_DOWN", mCharacter.Position);
					}
				}
				AddStatusAilment(HealthStatusAilment.FallenOver, (float)mRand.NextDouble() * 2f + 2f, (float)mRand.NextDouble() * 0.5f + 1f, effectRecoveryRate: false);
				break;
			case BodyFunction.Wing:
				if (AbilityLevel(BodyFunction.Wing) > 0.5f)
				{
					if (!mStatusEffects.ContainsKey(HealthStatusAilment.FallenOver))
					{
						statusEffects.Add("falls to the ground");
					}
					AddStatusAilment(HealthStatusAilment.FallenOver, (float)mRand.NextDouble() * 2f + 2f, (float)mRand.NextDouble() * 0.5f + 1f, effectRecoveryRate: false);
				}
				break;
			}
		}
	}

	private void CombineLostFunctions(ref List<string> statusEffects)
	{
		if (statusEffects.Count == 0 && mLostFunction.Count > 0)
		{
			string text = "";
			if (!mCharacter.HasUniqueName())
			{
				text = "The ";
			}
			text += mCharacter.Name();
			statusEffects.Add(text);
		}
		using Dictionary<BodyFunction, bool>.KeyCollection.Enumerator enumerator = mLostFunction.Keys.GetEnumerator();
		while (enumerator.MoveNext())
		{
			switch (enumerator.Current)
			{
			case BodyFunction.Thought:
				if (mBodyFunctionCurrent[BodyFunction.Thought] > 0)
				{
					statusEffects.Add("is wracked with pain");
					AddStatusAilment(HealthStatusAilment.Dazed, (float)mRand.NextDouble() * 2f + 2f, (float)mRand.NextDouble() * 0.5f + 1f, effectRecoveryRate: false);
				}
				break;
			case BodyFunction.Circulation:
				if (mBodyFunctionCurrent[BodyFunction.Circulation] > 0)
				{
					if (mCharacter is Automaton)
					{
						statusEffects.Add("is losing power");
					}
					else
					{
						statusEffects.Add("is feeling faint");
					}
					AddStatusAilment(HealthStatusAilment.Faint, (float)mRand.NextDouble() * 2f + 2f, (float)mRand.NextDouble() * 0.5f + 1f, effectRecoveryRate: false);
				}
				break;
			case BodyFunction.Breathe:
				if (mBodyFunctionCurrent[BodyFunction.Breathe] == 0)
				{
					statusEffects.Add("is suffocating");
					break;
				}
				statusEffects.Add("is having trouble breathing");
				AddStatusAilment(HealthStatusAilment.Winded, (float)mRand.NextDouble() * 2f + 2f, (float)mRand.NextDouble() * 0.5f + 1f, effectRecoveryRate: false);
				break;
			case BodyFunction.Throat:
				statusEffects.Add("is suffocating");
				break;
			case BodyFunction.Sight:
				if (mBodyFunctionCurrent[BodyFunction.Sight] == 0)
				{
					statusEffects.Add("is blind");
					AddStatusAilment(HealthStatusAilment.Blind, 1f, 0f, effectRecoveryRate: true);
				}
				else
				{
					statusEffects.Add($"{mCharacter.History.Pronoun()} is temporarily blinded");
					AddStatusAilment(HealthStatusAilment.Blind, (float)mRand.NextDouble() * 2f + 2f, (float)mRand.NextDouble() * 0.5f + 1f, effectRecoveryRate: false);
				}
				break;
			case BodyFunction.Stand:
				if (AbilityLevel(BodyFunction.Stand) <= 0.5f)
				{
					string text2 = "";
					if (statusEffects.Count > 0)
					{
						text2 = $"{mCharacter.History.Pronoun()} ";
					}
					text2 += "can no longer walk";
					statusEffects.Add(text2);
					AddStatusAilment(HealthStatusAilment.FallenOver, 1f, 0f, effectRecoveryRate: true);
				}
				break;
			case BodyFunction.Wing:
				if (AbilityLevel(BodyFunction.Wing) <= 0.5f)
				{
					string text2 = "";
					if (statusEffects.Count > 0)
					{
						text2 = $"{mCharacter.History.Pronoun()} ";
					}
					text2 += "can no longer fly";
					statusEffects.Add(text2);
					AddStatusAilment(HealthStatusAilment.FallenOver, 1f, 0f, effectRecoveryRate: true);
				}
				break;
			}
		}
	}

	private void CombineAilments(List<HealthStatusAilment> currentStatus, ref List<string> statusEffects)
	{
		if (currentStatus.Count == mStatusEffects.Count)
		{
			return;
		}
		if (statusEffects.Count == 0)
		{
			string text = "";
			if (!mCharacter.HasUniqueName())
			{
				text = "The ";
			}
			text += mCharacter.Name();
			statusEffects.Add(text);
		}
		foreach (KeyValuePair<HealthStatusAilment, HealthStatusEffect> mStatusEffect in mStatusEffects)
		{
			if (!currentStatus.Contains(mStatusEffect.Key))
			{
				HealthStatusAilment key = mStatusEffect.Key;
				if (key == HealthStatusAilment.ZombieVirus)
				{
					statusEffects.Add("is infected with the zombie virus");
				}
			}
		}
	}

	public BodySection RandomSection(Character attacker = null)
	{
		float num = 0f;
		SquadPosition squadPosition = null;
		if (attacker != null)
		{
			squadPosition = attacker.SquadPosition();
		}
		foreach (BodySection mBodySection in mBodySections)
		{
			if (!mBodySection.Status.HasFlag(BodySectionStatus.Missing) && !mBodySection.Status.HasFlag(BodySectionStatus.Destroyed))
			{
				float num2 = mBodySection.ToHitWeight;
				if (squadPosition != null)
				{
					num2 *= AdjustHitWeightByPerk(attacker, squadPosition.Perk, mBodySection);
				}
				num += num2;
			}
		}
		float num3 = (float)mRand.NextDouble() * num;
		float num4 = 0f;
		foreach (BodySection mBodySection2 in mBodySections)
		{
			if (!mBodySection2.Status.HasFlag(BodySectionStatus.Missing) && !mBodySection2.Status.HasFlag(BodySectionStatus.Destroyed))
			{
				float num2 = mBodySection2.ToHitWeight;
				if (squadPosition != null)
				{
					num2 *= AdjustHitWeightByPerk(attacker, squadPosition.Perk, mBodySection2);
				}
				num4 += num2;
				if (num3 < num4)
				{
					return mBodySection2;
				}
			}
		}
		return null;
	}

	private float AdjustHitWeightByPerk(Character attacker, SquadPositionPerk perk, BodySection section)
	{
		switch (perk)
		{
		case SquadPositionPerk.Highlander:
			if (attacker.Body.HeldItems.Count == 1 && attacker.Body.EquippedItems.Count == 0)
			{
				ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(attacker.Body.HeldItems[0].ItemID);
				if (itemDef.TwoHanded)
				{
					return 3f;
				}
			}
			break;
		case SquadPositionPerk.Cripple:
			if (section.HasFunction(BodyFunction.Stand) || section.DirectlyConnectsToFunction(BodyFunction.Stand))
			{
				return 1.5f;
			}
			break;
		case SquadPositionPerk.Disarm:
			if (section.HasFunction(BodyFunction.Grip) || section.DirectlyConnectsToFunction(BodyFunction.Grip))
			{
				return 1.5f;
			}
			break;
		case SquadPositionPerk.Blind:
			if (section.HasFunction(BodyFunction.Sight))
			{
				return 1.5f;
			}
			break;
		}
		return 1f;
	}

	public void AddStatusAilment(HealthStatusAilment ailment, float amount, float recoveryRate, bool effectRecoveryRate)
	{
		if (mStatusEffects.TryGetValue(ailment, out var value))
		{
			value.Amount += amount;
			if (effectRecoveryRate)
			{
				value.RecoveryRate = recoveryRate;
			}
		}
		else
		{
			mStatusEffects[ailment] = new HealthStatusEffect(ailment, amount, recoveryRate);
		}
	}

	private void RemoveStatusAilment(HealthStatusAilment ailment)
	{
		mStatusEffects.Remove(ailment);
	}

	private float CombinedBloodLossRate()
	{
		float num = 0f;
		foreach (BodySection mBodySection in mBodySections)
		{
			num += mBodySection.BloodLossRate;
		}
		if (mCharacter != null)
		{
			if (num > 0f && mBleedingSFX == null)
			{
				mBleedingSFX = new SFXEvent("BLEEDING", mCharacter.Position);
			}
			else if (num <= 0f && mBleedingSFX != null)
			{
				mBleedingSFX.Stop();
				mBleedingSFX = null;
			}
		}
		return num;
	}

	public void Sleep(float rate, float level = 100f)
	{
		mIsSleeping = true;
		mRestRate = rate;
		mSleepToLevel = level;
	}

	public bool ShouldWakeUp()
	{
		return mRestLevel >= mSleepToLevel || IsStarving || IsDyingOfThirst || IsSuffocating || (bool)GnomanEmpire.Instance.Fortress.LockDown;
	}

	public void WakeUp()
	{
		mCharacter.CurrentNeedGoal = null;
		mIsSleeping = false;
	}

	public void EatFood(Item item)
	{
		if (!mCharacter.RaceDef.AdditionalDiet.TryGetValue(item.ItemID, out var value))
		{
			value = 0f;
		}
		mHungerLevel += (item.EffectAmount(ItemEffectType.Food) + value) * mCharacter.RaceDef.FoodRatio;
		DropItem(item);
		if (mHungerLevel > 100f)
		{
			mLookingForFood = false;
		}
	}

	public void EatFromTrough(Trough trough)
	{
		string key = "ITEMID_NONE";
		if (trough.ContainedResources.Count > 0)
		{
			key = trough.ContainedResources[0].ItemID;
		}
		if (trough.EatFromTrough())
		{
			if (!mCharacter.RaceDef.AdditionalDiet.TryGetValue(key, out var value))
			{
				value = 0f;
			}
			mHungerLevel += value * mCharacter.RaceDef.FoodRatio;
			if (mHungerLevel > 100f)
			{
				mLookingForFood = false;
			}
		}
	}

	public void LookingForFood()
	{
		mLookingForFood = true;
	}

	public void BenchRefillNeeds()
	{
		mHungerLevel = 100f;
		mThirstLevel = 100f;
	}

	public void DrinkItem(Item item)
	{
		mThirstLevel += item.EffectAmount(ItemEffectType.Drink) * mCharacter.RaceDef.DrinkRatio;
		DropItem(item);
		if (mThirstLevel > 100f)
		{
			mLookingForDrink = false;
		}
	}

	public void DrinkFromWell(Well well)
	{
		well.GetDrink();
		mThirstLevel += well.EffectAmount(ItemEffectType.Drink) * mCharacter.RaceDef.DrinkRatio;
		if (mThirstLevel > 100f)
		{
			mLookingForDrink = false;
		}
	}

	public void LookingForDrink()
	{
		mLookingForDrink = true;
	}

	private void AddEquipmentSlot(BodySection section)
	{
		if (section.EquipType != EquipmentType.None)
		{
			AddEquipmentSlot(section, section.EquipType);
		}
	}

	private void AddAdditionalEquipmentSlot(EquipmentType equipType)
	{
		if (equipType != EquipmentType.None && !mAdditionalEquipmentSlots.ContainsKey(equipType))
		{
			mAdditionalEquipmentSlots.Add(equipType, null);
		}
	}

	public void AddEquipmentSlot(BodySection section, EquipmentType equipType)
	{
		if (!mEquipmentSlots.ContainsKey(equipType))
		{
			mEquipmentSlots.Add(equipType, new List<BodySection>());
		}
		if (!mEquipmentSlots[equipType].Contains(section))
		{
			mEquipmentSlots[equipType].Add(section);
		}
	}

	public void RemoveEquipmentSlot(BodySection section, EquipmentType equipType)
	{
		mEquipmentSlots[equipType]?.Remove(section);
	}

	public bool CanCarry(EquipmentType equipType)
	{
		if (!mEquipmentSlots.ContainsKey(equipType))
		{
			return false;
		}
		return CanCarry(mEquipmentSlots[equipType]);
	}

	public bool CanCarry()
	{
		return CanCarry(EquipmentType.LeftHand) || CanCarry(EquipmentType.RightHand);
	}

	public bool CanCarry(Item item)
	{
		ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(item.ItemID);
		if (itemDef.TwoHanded)
		{
			return CanCarry(EquipmentType.LeftHand) && CanCarry(EquipmentType.RightHand);
		}
		return CanCarry();
	}

	private bool CanCarry(List<BodySection> sectionList)
	{
		foreach (BodySection section in sectionList)
		{
			if (section.CanCarry())
			{
				return true;
			}
		}
		return false;
	}

	public bool IsHandMissing(EquipmentType equipType)
	{
		if (equipType != EquipmentType.LeftHand && equipType != EquipmentType.RightHand)
		{
			return false;
		}
		if (!mEquipmentSlots.ContainsKey(equipType))
		{
			return true;
		}
		return IsAnyMissing(mEquipmentSlots[equipType]);
	}

	private bool IsAnyMissing(List<BodySection> sectionList)
	{
		foreach (BodySection section in sectionList)
		{
			if (section.Status.HasFlag(BodySectionStatus.Missing))
			{
				return true;
			}
		}
		return false;
	}

	public bool PickupItem(Item item)
	{
		ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(item.ItemID);
		if (itemDef.TwoHanded)
		{
			return PickupTwoHandedItem(item);
		}
		if (PickupItem(item, EquipmentType.LeftHand))
		{
			return true;
		}
		return PickupItem(item, EquipmentType.RightHand);
	}

	public bool PickupItem(Item item, EquipmentType equipType)
	{
		if (!mEquipmentSlots.ContainsKey(equipType))
		{
			return false;
		}
		ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(item.ItemID);
		if (itemDef.TwoHanded)
		{
			return PickupTwoHandedItem(item);
		}
		return PickupItem(item, mEquipmentSlots[equipType]);
	}

	private bool PickupTwoHandedItem(Item item)
	{
		BodySection bodySection = null;
		BodySection bodySection2 = null;
		foreach (BodySection item2 in mEquipmentSlots[EquipmentType.LeftHand])
		{
			if (item2.CanCarry())
			{
				bodySection = item2;
				break;
			}
		}
		if (bodySection == null)
		{
			return false;
		}
		foreach (BodySection item3 in mEquipmentSlots[EquipmentType.RightHand])
		{
			if (item3.CanCarry())
			{
				bodySection2 = item3;
				break;
			}
		}
		if (bodySection2 == null)
		{
			return false;
		}
		ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(item.ItemID);
		if (itemDef.WeaponSize > 0f)
		{
			mCombatValue += item.CombatValue();
			mHeldWeapons.Add(new Weapon(item));
		}
		bodySection.CarryItem(item);
		bodySection2.CarryItem(item);
		mHeldItems.Add(item);
		return true;
	}

	private bool PickupItem(Item item, List<BodySection> sectionList)
	{
		foreach (BodySection section in sectionList)
		{
			if (section.CanCarry())
			{
				ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(item.ItemID);
				if (itemDef.WeaponSize > 0f)
				{
					mCombatValue += item.CombatValue();
					mHeldWeapons.Add(new Weapon(item));
				}
				section.CarryItem(item);
				mHeldItems.Add(item);
				return true;
			}
		}
		return false;
	}

	private void ItemDropped()
	{
		mPickupWeaponTimer += 3f;
	}

	public bool DropItem(Item item)
	{
		if (!mHeldItems.Contains(item))
		{
			return false;
		}
		ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(item.ItemID);
		if (itemDef.TwoHanded)
		{
			return DropTwoHandedItem(item);
		}
		if (mEquipmentSlots.ContainsKey(EquipmentType.LeftHand) && DropItem(item, mEquipmentSlots[EquipmentType.LeftHand]))
		{
			return true;
		}
		return mEquipmentSlots.ContainsKey(EquipmentType.RightHand) && DropItem(item, mEquipmentSlots[EquipmentType.RightHand]);
	}

	private bool DropTwoHandedItem(Item item)
	{
		BodySection bodySection = null;
		BodySection bodySection2 = null;
		foreach (BodySection item2 in mEquipmentSlots[EquipmentType.LeftHand])
		{
			if (item2.HeldItem == item)
			{
				bodySection = item2;
				break;
			}
		}
		foreach (BodySection item3 in mEquipmentSlots[EquipmentType.RightHand])
		{
			if (item3.HeldItem == item)
			{
				bodySection2 = item3;
				break;
			}
		}
		ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(item.ItemID);
		if (itemDef.WeaponSize > 0f)
		{
			mCombatValue -= item.CombatValue();
			foreach (Weapon mHeldWeapon in mHeldWeapons)
			{
				if (mHeldWeapon.Item == item)
				{
					mHeldWeapons.Remove(mHeldWeapon);
					break;
				}
			}
		}
		bodySection?.DropItem();
		bodySection2?.DropItem();
		ItemDropped();
		mHeldItems.Remove(item);
		return true;
	}

	private bool DropItem(Item item, List<BodySection> sectionList)
	{
		if (sectionList == null)
		{
			return false;
		}
		foreach (BodySection section in sectionList)
		{
			if (section.HeldItem != item)
			{
				continue;
			}
			ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(item.ItemID);
			if (itemDef.WeaponSize > 0f)
			{
				mCombatValue -= item.CombatValue();
				foreach (Weapon mHeldWeapon in mHeldWeapons)
				{
					if (mHeldWeapon.Item == item)
					{
						mHeldWeapons.Remove(mHeldWeapon);
						break;
					}
				}
			}
			ItemDropped();
			section.DropItem();
			mHeldItems.Remove(item);
			return true;
		}
		return false;
	}

	public List<Item> DropItem(EquipmentType equipType)
	{
		List<Item> list = new List<Item>();
		if (equipType != EquipmentType.LeftHand && equipType != EquipmentType.RightHand)
		{
			return list;
		}
		if (!mEquipmentSlots.ContainsKey(equipType))
		{
			return list;
		}
		List<BodySection> list2 = mEquipmentSlots[equipType];
		foreach (BodySection item in list2)
		{
			if (item.HeldItem != null)
			{
				Item heldItem = item.HeldItem;
				if (DropItem(item.HeldItem))
				{
					list.Add(heldItem);
				}
			}
		}
		return list;
	}

	public List<Item> DropItems()
	{
		List<Item> droppedItems = new List<Item>();
		if (mEquipmentSlots.TryGetValue(EquipmentType.LeftHand, out var value))
		{
			DropItems(ref droppedItems, value);
		}
		if (mEquipmentSlots.TryGetValue(EquipmentType.RightHand, out value))
		{
			DropItems(ref droppedItems, value);
		}
		return droppedItems;
	}

	private void DropItems(ref List<Item> droppedItems, List<BodySection> sectionList)
	{
		foreach (BodySection section in sectionList)
		{
			if (section.HeldItem != null && !droppedItems.Contains(section.HeldItem))
			{
				Item heldItem = section.HeldItem;
				if (DropItem(section.HeldItem))
				{
					droppedItems.Add(heldItem);
				}
			}
		}
	}

	public bool HasItem(Item item)
	{
		return mHeldItems.Contains(item);
	}

	public bool HasItem(string itemID)
	{
		foreach (Item mHeldItem in mHeldItems)
		{
			if (mHeldItem.ItemID == itemID)
			{
				return true;
			}
		}
		return false;
	}

	public List<Item> HeldItemsInSlot(EquipmentType equipType)
	{
		List<Item> list = new List<Item>();
		if (!mEquipmentSlots.ContainsKey(equipType))
		{
			return list;
		}
		List<BodySection> list2 = mEquipmentSlots[equipType];
		foreach (BodySection item in list2)
		{
			if (item.HeldItem != null)
			{
				list.Add(item.HeldItem);
			}
		}
		return list;
	}

	public List<Item> EquippedItemsInSlot(EquipmentType equipType)
	{
		List<Item> list = new List<Item>();
		if (!mEquipmentSlots.ContainsKey(equipType))
		{
			return AdditionalEquippedItemsInSlot(equipType);
		}
		List<BodySection> list2 = mEquipmentSlots[equipType];
		foreach (BodySection item in list2)
		{
			if (item.EquippedItem != null)
			{
				list.Add(item.EquippedItem);
			}
		}
		return list;
	}

	private List<Item> AdditionalEquippedItemsInSlot(EquipmentType equipType)
	{
		List<Item> list = new List<Item>();
		Item value = null;
		if (mAdditionalEquipmentSlots.TryGetValue(equipType, out value) && value != null)
		{
			list.Add(value);
		}
		return list;
	}

	public bool CanEquip(Item item)
	{
		ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(item.ItemID);
		if (itemDef.EquipSlot == EquipmentType.None)
		{
			return false;
		}
		if (!mEquipmentSlots.ContainsKey(itemDef.EquipSlot))
		{
			return CanEquipAdditional(item);
		}
		List<BodySection> list = mEquipmentSlots[itemDef.EquipSlot];
		foreach (BodySection item2 in list)
		{
			if (item2.CanEquip(item))
			{
				return true;
			}
		}
		return false;
	}

	private bool CanEquipAdditional(Item item)
	{
		ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(item.ItemID);
		if (itemDef.EquipSlot == EquipmentType.None)
		{
			return false;
		}
		Item value = null;
		if (mAdditionalEquipmentSlots.TryGetValue(itemDef.EquipSlot, out value))
		{
			return value == null;
		}
		return false;
	}

	public bool Equip(Item item)
	{
		ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(item.ItemID);
		if (itemDef.EquipSlot == EquipmentType.None)
		{
			return false;
		}
		if (!mEquipmentSlots.ContainsKey(itemDef.EquipSlot))
		{
			return EquipAdditional(item);
		}
		List<BodySection> list = mEquipmentSlots[itemDef.EquipSlot];
		foreach (BodySection item2 in list)
		{
			if (item2.CanEquip(item))
			{
				mCombatValue += item.CombatValue();
				mMovementPenalty += item.MovementPenalty();
				mJobPenalty += item.JobPenalty();
				item2.Equip(item);
				mEquippedItems.Add(item);
				return true;
			}
		}
		return false;
	}

	private bool EquipAdditional(Item item)
	{
		ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(item.ItemID);
		if (itemDef.EquipSlot == EquipmentType.None)
		{
			return false;
		}
		Item value = null;
		if (!mAdditionalEquipmentSlots.TryGetValue(itemDef.EquipSlot, out value))
		{
			return false;
		}
		if (value != null)
		{
			return false;
		}
		mAdditionalEquipmentSlots[itemDef.EquipSlot] = item;
		mCombatValue += item.CombatValue();
		mMovementPenalty += item.MovementPenalty();
		mJobPenalty += item.JobPenalty();
		mEquippedItems.Add(item);
		return true;
	}

	public bool SheathItem()
	{
		Item value = null;
		if (!mAdditionalEquipmentSlots.TryGetValue(EquipmentType.Belt, out value))
		{
			return false;
		}
		if (value != null)
		{
			return false;
		}
		List<Item> list = new List<Item>();
		if (!CanCarry(EquipmentType.RightHand))
		{
			list.AddRange(DropItem(EquipmentType.RightHand));
		}
		if (list.Count == 0 && !CanCarry(EquipmentType.LeftHand))
		{
			list.AddRange(DropItem(EquipmentType.LeftHand));
		}
		if (list.Count == 0)
		{
			return false;
		}
		mAdditionalEquipmentSlots[EquipmentType.Belt] = list[0];
		mCombatValue += list[0].CombatValue();
		mMovementPenalty += list[0].MovementPenalty();
		mJobPenalty += list[0].JobPenalty();
		mEquippedItems.Add(list[0]);
		return true;
	}

	public bool DrawItem()
	{
		List<Item> list = EquippedItemsInSlot(EquipmentType.Belt);
		if (list.Count == 0)
		{
			return false;
		}
		if (!CanCarry(list[0]))
		{
			return false;
		}
		Remove(list[0]);
		mAdditionalEquipmentSlots[EquipmentType.Belt] = null;
		return PickupItem(list[0]);
	}

	public bool Remove(Item item)
	{
		if (mEquippedItems.Remove(item))
		{
			mCombatValue -= item.CombatValue();
			mMovementPenalty -= item.MovementPenalty();
			mJobPenalty -= item.JobPenalty();
			return true;
		}
		return false;
	}

	public bool Unequip(Item item)
	{
		if (!mEquippedItems.Contains(item))
		{
			return false;
		}
		ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(item.ItemID);
		if (!mEquipmentSlots.ContainsKey(itemDef.EquipSlot))
		{
			return UnequipAdditional(item);
		}
		List<BodySection> list = mEquipmentSlots[itemDef.EquipSlot];
		foreach (BodySection item2 in list)
		{
			if (item2.EquippedItem == item)
			{
				Remove(item);
				item2.Unequip(item);
				return true;
			}
		}
		return false;
	}

	private bool UnequipAdditional(Item item)
	{
		if (!mEquippedItems.Contains(item))
		{
			return false;
		}
		ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(item.ItemID);
		Item value = null;
		if (!mAdditionalEquipmentSlots.TryGetValue(itemDef.EquipSlot, out value))
		{
			return false;
		}
		if (value != item)
		{
			return false;
		}
		Remove(value);
		mAdditionalEquipmentSlots[itemDef.EquipSlot] = null;
		return true;
	}

	public List<Item> Unequip(EquipmentType equipType)
	{
		List<Item> unequippedItems = new List<Item>();
		Unequip(ref unequippedItems, equipType);
		return unequippedItems;
	}

	public List<Item> UnequipAllAttached()
	{
		List<Item> unequippedItems = new List<Item>();
		Unequip(ref unequippedItems, EquipmentType.Head, attached: true);
		Unequip(ref unequippedItems, EquipmentType.Body, attached: true);
		Unequip(ref unequippedItems, EquipmentType.Arm, attached: true);
		Unequip(ref unequippedItems, EquipmentType.Glove, attached: true);
		Unequip(ref unequippedItems, EquipmentType.Leg, attached: true);
		Unequip(ref unequippedItems, EquipmentType.Foot, attached: true);
		Unequip(ref unequippedItems, EquipmentType.Back, attached: true);
		return unequippedItems;
	}

	private void Unequip(ref List<Item> unequippedItems, EquipmentType equipType, bool attached = false)
	{
		if (!mEquipmentSlots.ContainsKey(equipType))
		{
			UnequipAdditional(ref unequippedItems, equipType);
			return;
		}
		List<BodySection> list = mEquipmentSlots[equipType];
		foreach (BodySection item in list)
		{
			if ((!attached || !item.Status.HasFlag(BodySectionStatus.Missing)) && item.EquippedItem != null)
			{
				Remove(item.EquippedItem);
				unequippedItems.Add(item.EquippedItem);
				item.Unequip();
			}
		}
	}

	private void UnequipAdditional(ref List<Item> unequippedItems, EquipmentType equipType)
	{
		Item value = null;
		if (mAdditionalEquipmentSlots.TryGetValue(equipType, out value) && value != null)
		{
			Remove(value);
			unequippedItems.Add(value);
			mAdditionalEquipmentSlots[equipType] = null;
		}
	}

	public bool HasEmptyEquipSlot()
	{
		for (EquipmentType equipmentType = EquipmentType.Head; equipmentType <= EquipmentType.Foot; equipmentType++)
		{
			if (!mEquipmentSlots.ContainsKey(equipmentType))
			{
				continue;
			}
			List<BodySection> list = mEquipmentSlots[equipmentType];
			foreach (BodySection item in list)
			{
				if (item.EquippedItem == null)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CanBeFarmed()
	{
		if (mFarmedItemRegrowTimes.Count == 0)
		{
			return false;
		}
		BodyDef bodyDef = GnomanEmpire.Instance.GameDefs.BodyDef(mCharacter.RaceDef.BodyID);
		for (int i = 0; i < mFarmedItemRegrowTimes.Count; i++)
		{
			if (mFarmedItemRegrowTimes[i] <= 0f && bodyDef.FarmedItems[i].Genders.Contains(mCharacter.History.Gender))
			{
				return true;
			}
		}
		return false;
	}

	public void FarmItems(ref List<Item> farmedItems)
	{
		BodyDef bodyDef = GnomanEmpire.Instance.GameDefs.BodyDef(mCharacter.RaceDef.BodyID);
		for (int i = 0; i < mFarmedItemRegrowTimes.Count; i++)
		{
			if (mFarmedItemRegrowTimes[i] <= 0f)
			{
				FarmedAnimalItemDef farmedAnimalItemDef = bodyDef.FarmedItems[i];
				mFarmedItemRegrowTimes[i] = GnomanEmpire.Instance.RandomInRange(farmedAnimalItemDef.RegrowRateMin, farmedAnimalItemDef.RegrowRateMax) * 600f;
				for (int j = 0; j < farmedAnimalItemDef.Quantity; j++)
				{
					Item item = new Item(mCharacter.Position, farmedAnimalItemDef.ItemID, farmedAnimalItemDef.MaterialID);
					farmedItems.Add(item);
				}
			}
		}
	}

	public bool Impregnate(Character mate)
	{
		if (mate == null || !mReadyToMate || mCharacter.History.Gender != GenderType.Male)
		{
			return false;
		}
		if (!mate.Body.IsPregnant && !mate.Body.IsDead && mate.History.Gender == GenderType.Female)
		{
			mate.Body.mGestationTime = 600f * GnomanEmpire.Instance.RandomInRange(mCharacter.RaceDef.GestationTimeMin, mCharacter.RaceDef.GestationTimeMax);
			mReadyToMate = false;
			return true;
		}
		return false;
	}

	private void GiveBirth()
	{
		Faction neutralFaction = GnomanEmpire.Instance.World.AIDirector.NeutralFaction;
		Character character = neutralFaction.SpawnMember(mCharacter.Position, mCharacter.RaceClassDef);
		string text = character.Name();
		text = ((!LanguageSettings.IsLowerCaseVowel(text[0])) ? $"A {text} is born" : $"An {text} is born");
		GnomanEmpire.Instance.World.NotificationManager.AddNotification(text, mCharacter.Position);
	}

	public float CombatValue()
	{
		return mCombatValue;
	}

	public float MovementPenalty()
	{
		return 1f - mMovementPenalty * 0.01f;
	}

	public float JobPenalty()
	{
		return 1f - mJobPenalty * 0.01f;
	}

	public bool NeedsBandage()
	{
		foreach (BodySection mBodySection in mBodySections)
		{
			if (mBodySection.NeedsBandage())
			{
				return true;
			}
		}
		return false;
	}

	public bool NeedsCast()
	{
		foreach (BodySection mBodySection in mBodySections)
		{
			if (mBodySection.NeedsCast())
			{
				return true;
			}
		}
		return false;
	}

	public BodySection NeedsArtificialLimb()
	{
		foreach (BodySection mBodySection in mBodySections)
		{
			if (mBodySection.NeedsArtificialLimb())
			{
				return mBodySection;
			}
		}
		return null;
	}

	public Item NeedsArtificialLimbRemoved()
	{
		foreach (BodySection mBodySection in mBodySections)
		{
			if (mBodySection.NeedsArtificialLimbRemoved())
			{
				return mBodySection.BodyPart.ProstheticPart;
			}
		}
		return null;
	}

	public void SetArtificialLimbToBeRemoved(Item item)
	{
		foreach (BodySection mBodySection in mBodySections)
		{
			if (mBodySection.BodyPart.ProstheticPart == item)
			{
				mBodySection.SetArtificialLimbToBeRemoved();
				break;
			}
		}
	}

	public bool InstallArtificialLimb(Item limb)
	{
		BodySection bodySection = NeedsArtificialLimb();
		if (bodySection == null)
		{
			return false;
		}
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		if (gameDefs.ItemSettings.BodyPartToItemID(bodySection.BodyPartID) != limb.ItemID)
		{
			return false;
		}
		BodyPartDef bodyPartDef = gameDefs.BodyPartDef(gameDefs.ItemSettings.ItemIDToArtificialLimb(limb.ItemID));
		return bodySection.InstallArtificialPart(bodyPartDef, limb);
	}

	public void UninstallArtificialLimb(Item limb)
	{
		if (limb.Parent != mCharacter && limb.Parent != null)
		{
			UninstallArtificialLimb(limb.Parent as Item);
			return;
		}
		foreach (BodySection mBodySection in mBodySections)
		{
			if (mBodySection.BodyPart.ProstheticPart == limb)
			{
				mBodySection.RemoveArtificialPart();
				limb.MoveTo(mCharacter.Position);
				limb.Abandon();
				break;
			}
		}
	}

	public void RemoveArtificialLimb(Item limb)
	{
		if (limb.Parent != mCharacter && limb.Parent != null)
		{
			RemoveArtificialLimb(limb.Parent as Item);
			return;
		}
		foreach (BodySection mBodySection in mBodySections)
		{
			if (mBodySection.BodyPart.ProstheticPart == limb)
			{
				mBodySection.RemoveArtificialPart();
				limb.MoveTo(mCharacter.Position);
				limb.Deconstruct();
				break;
			}
		}
	}

	public List<Item> RemoveArtificialLimbs()
	{
		List<Item> list = new List<Item>();
		foreach (BodySection mBodySection in mBodySections)
		{
			Item item = mBodySection.RemoveArtificialPart();
			if (item != null)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public void UseBandage(Item item)
	{
		foreach (BodySection mBodySection in mBodySections)
		{
			if (mBodySection.NeedsBandage())
			{
				mBodySection.UseBandage();
				break;
			}
		}
		DropItem(item);
		mBloodLossRate = CombinedBloodLossRate();
		if (mBloodLossRate <= 0f)
		{
			mBloodLevel = 100f;
		}
	}

	public void RepairDestroyedBodySection()
	{
		foreach (BodySection mBodySection in mBodySections)
		{
			if (mBodySection.NeedsCast() || mBodySection.NeedsBandage())
			{
				mBodySection.RepairDestroyedBodySection();
				break;
			}
		}
		mBloodLossRate = CombinedBloodLossRate();
		if (mBloodLossRate <= 0f)
		{
			mBloodLevel = 100f;
		}
	}

	public void RepairEquipment()
	{
		foreach (BodySection mBodySection in mBodySections)
		{
			mBodySection.RepairEquipment();
		}
	}

	public string OverallStatusText()
	{
		if (IsSleeping)
		{
			return "Sleeping";
		}
		if (IsSuffocating)
		{
			return "Suffocating";
		}
		if (IsBleeding)
		{
			return "Bleeding";
		}
		if (IsDyingOfThirst)
		{
			return "Dying of Thirst";
		}
		if (IsStarving)
		{
			return "Starving";
		}
		if (IsExhausted)
		{
			return "Exhausted";
		}
		if (IsThirsty)
		{
			return "Thirsty";
		}
		if (IsHungry)
		{
			return "Hungry";
		}
		if (IsTired)
		{
			return "Tired";
		}
		if (mStatusEffects.Count > 0)
		{
			return "Injured";
		}
		return "Good";
	}

	public string AilmentText()
	{
		List<HealthStatusAilment> list = mStatusEffects.Keys.ToList();
		if (list.Count == 0)
		{
			return null;
		}
		string text = "";
		if (!mCharacter.HasUniqueName())
		{
			text = "The ";
		}
		text += mCharacter.Name();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("{0} {1}", text, AilmentText(list[0]));
		for (int i = 1; i < list.Count; i++)
		{
			if (i == list.Count - 1)
			{
				stringBuilder.Append(" and ");
			}
			else
			{
				stringBuilder.Append(", ");
			}
			stringBuilder.Append(AilmentText(list[i]));
		}
		return stringBuilder.ToString();
	}

	private string AilmentText(HealthStatusAilment ailmnent)
	{
		switch (ailmnent)
		{
		case HealthStatusAilment.Unconcious:
			return "is unconcious";
		case HealthStatusAilment.Dazed:
			return "is dazed";
		case HealthStatusAilment.Faint:
			if (mCharacter is Automaton)
			{
				return "is losing power";
			}
			return "is feeling faint";
		case HealthStatusAilment.Winded:
			return "is having trouble breathing";
		case HealthStatusAilment.Dizzy:
			return "is dizzy";
		case HealthStatusAilment.FallenOver:
			if (AbilityLevel(BodyFunction.Stand) <= 0.5f)
			{
				return "can no longer walk";
			}
			return "has fallen over";
		case HealthStatusAilment.Blind:
			return "is blind";
		case HealthStatusAilment.ZombieVirus:
			return "is infected with the zombie virus";
		default:
			return null;
		}
	}

	public void SectionStatusText(out string bleedingText, out string missingText, out string injuredText, out string destroyedText, out string prostheticText)
	{
		List<string> bleedingSections = new List<string>();
		List<string> missingSections = new List<string>();
		List<string> injuredSections = new List<string>();
		List<string> destroyedSections = new List<string>();
		List<string> prostheticSections = new List<string>();
		SectionStatusTextRecursive(mBodySections[0], ref bleedingSections, ref missingSections, ref injuredSections, ref destroyedSections, ref prostheticSections);
		bleedingText = FormatStatusText($"is bleeding from {mCharacter.History.PossessivePronoun()}", bleedingSections);
		missingText = FormatStatusText($"is missing {mCharacter.History.PossessivePronoun()}", missingSections);
		injuredText = FormatStatusText($"has an injured", injuredSections);
		destroyedText = FormatStatusText($"has seriously injured {mCharacter.History.PossessivePronoun()}", destroyedSections);
		prostheticText = FormatStatusText($"has a prosthetic", prostheticSections);
	}

	private void SectionStatusTextRecursive(BodySection section, ref List<string> bleedingSections, ref List<string> missingSections, ref List<string> injuredSections, ref List<string> destroyedSections, ref List<string> prostheticSections)
	{
		if (section.Status.HasFlag(BodySectionStatus.Bleeding))
		{
			bleedingSections.Add(section.Name);
		}
		if (section.Status.HasFlag(BodySectionStatus.Missing))
		{
			missingSections.Add(section.Name);
			return;
		}
		if (section.Status.HasFlag(BodySectionStatus.Artificial))
		{
			prostheticSections.Add(section.Name);
		}
		if (section.Status.HasFlag(BodySectionStatus.Destroyed))
		{
			destroyedSections.Add(section.Name);
		}
		else if (section.NeedsBandage() && !section.Status.HasFlag(BodySectionStatus.Bleeding))
		{
			injuredSections.Add(section.Name);
		}
		foreach (BodySection item in section.ConnectsTo)
		{
			SectionStatusTextRecursive(item, ref bleedingSections, ref missingSections, ref injuredSections, ref destroyedSections, ref prostheticSections);
		}
	}

	private string FormatStatusText(string intro, List<string> sections)
	{
		if (sections.Count == 0)
		{
			return null;
		}
		string text = "";
		if (!mCharacter.HasUniqueName())
		{
			text = "The ";
		}
		text += mCharacter.Name();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("{0} {1} {2}", text, intro, sections[0]);
		for (int i = 1; i < sections.Count; i++)
		{
			if (i == sections.Count - 1)
			{
				stringBuilder.Append(" and ");
			}
			else
			{
				stringBuilder.Append(", ");
			}
			stringBuilder.Append(sections[i]);
		}
		return stringBuilder.ToString();
	}

	public List<BodySectionTiles> GetTiles()
	{
		List<BodySectionTiles> tiles = new List<BodySectionTiles>();
		mBodySections[0].GetTiles(ref tiles);
		mBodySections[0].GetEquipmentTiles(ref tiles);
		GetAdditionalEquipmentTiles(ref tiles);
		return tiles;
	}

	public List<BodyPartEquipmentTile> GetCorpseTiles()
	{
		List<BodyPartEquipmentTile> tiles = new List<BodyPartEquipmentTile>();
		mBodySections[0].GetCorpseTiles(ref tiles);
		return tiles;
	}

	private void GetAdditionalEquipmentTiles(ref List<BodySectionTiles> tiles)
	{
		foreach (KeyValuePair<EquipmentType, Item> mAdditionalEquipmentSlot in mAdditionalEquipmentSlots)
		{
			if (mAdditionalEquipmentSlot.Value != null)
			{
				ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(mAdditionalEquipmentSlot.Value.ItemID);
				if (itemDef.EquippedSpriteID != "SPRITEID_NONE")
				{
					MaterialProperty materialProperty = GnomanEmpire.Instance.GameDefs.MaterialDef(mAdditionalEquipmentSlot.Value.MaterialID);
					BodySectionTiles bodySectionTiles = new BodySectionTiles(color: new Color((int)materialProperty.Color.X, (int)materialProperty.Color.Y, (int)materialProperty.Color.Z, (int)materialProperty.Color.W), tile: itemDef.EquippedSpriteID, left: false);
					bodySectionTiles.DrawOrder = 9f;
					tiles.Add(bodySectionTiles);
				}
			}
		}
	}

	public BodySection FindRightSection(string name)
	{
		BodySection result = null;
		foreach (BodySection mBodySection in mBodySections)
		{
			string text = mBodySection.Name.Replace("right ", "");
			if (text == name)
			{
				return mBodySection;
			}
		}
		return result;
	}

	public void GetBodyPartsWithFuction(BodyFunction bodyFunction, ref List<BodyPart> bodyParts)
	{
		foreach (BodySection mBodySection in mBodySections)
		{
			mBodySection.BodyPart.GetBodyPartsWithFuction(bodyFunction, ref bodyParts);
		}
	}

	public BodyDef BodyDef()
	{
		return GnomanEmpire.Instance.GameDefs.BodyDef(mCharacter.RaceDef.BodyID);
	}

	public RaceVisual GetRaceVisual()
	{
		return mCharacter.RaceDef.RaceVisuals[mRaceVisualIndex];
	}

	public void MatchMissingSections(Body body)
	{
		if (mBodySections.Count != body.mBodySections.Count)
		{
			return;
		}
		for (int i = 0; i < mBodySections.Count; i++)
		{
			if (body.mBodySections[i].Status.HasFlag(BodySectionStatus.Missing))
			{
				mBodySections[i].SetMissing();
			}
		}
	}

	public void MatchDecorations(Body body)
	{
		if (mBodySections.Count != body.mBodySections.Count)
		{
			return;
		}
		for (int i = 0; i < mBodySections.Count; i++)
		{
			if (mBodySections[i].SectionTile != null)
			{
				mBodySections[i].SectionTile.MatchDecorations(body.mBodySections[i].SectionTile);
			}
		}
	}

	public void SetCharacter(Character character)
	{
		if (character.Body == this)
		{
			mCharacter = character;
		}
	}
}
