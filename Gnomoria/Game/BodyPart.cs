using System;
using System.Collections.Generic;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class BodyPart
{
	private string mName;

	private BodyPartDef mBodyPartDef;

	private BodySection mBodySection;

	private MaterialProperty mMaterial;

	private Weapon mNaturalWeapon;

	private float mDamageTaken;

	private BodyFunction mBodyFunction;

	private BodyPartProperty mBodyProperties;

	private float mToHitWeight;

	private List<BodyPart> mContainedParts;

	private BodyPart mContainedBy;

	private BodyPartStatus mStatus;

	private Random mRand = new Random(GnomanEmpire.Instance.Rand.Next());

	private List<BodyPartDef> mAddBodyParts = null;

	private Item mProstheticPart;

	private uint mProstheticPartID;

	public BodyPartDef BodyPartDef => mBodyPartDef;

	public BodySection BodySection => mBodySection;

	public MaterialProperty MaterialProperty => mMaterial;

	public Weapon Weapon => mNaturalWeapon;

	public BodyFunction Function => mBodyFunction;

	public BodyPartProperty Properties => mBodyProperties;

	public float ToHitWeight => mToHitWeight;

	public List<BodyPart> Contains
	{
		get
		{
			return mContainedParts;
		}
		set
		{
			mContainedParts = value;
		}
	}

	public BodyPartStatus Status => mStatus;

	public Item ProstheticPart => mProstheticPart;

	public BodyPart(BodySection section, BodyPartDef bodyPart, string nameModifier = "", BodyPart containedBy = null, Item item = null)
	{
		mName = nameModifier + ((nameModifier == "") ? "" : " ") + bodyPart.Name;
		mBodyPartDef = bodyPart;
		mBodySection = section;
		mProstheticPart = item;
		string id = bodyPart.MaterialID;
		if (bodyPart.TemplateMaterialIndex >= 0)
		{
			id = ((mProstheticPart != null) ? mProstheticPart.History.MaterialAtIndex(bodyPart.TemplateMaterialIndex) : section.Body.Character.TemplateMaterialIDs[bodyPart.TemplateMaterialIndex]);
		}
		mMaterial = GnomanEmpire.Instance.GameDefs.MaterialDef(id);
		mNaturalWeapon = null;
		if (bodyPart.NaturalWeapon != null)
		{
			if (bodyPart.NaturalWeapon.TemplateMaterialIndex >= 0)
			{
				if (mProstheticPart == null)
				{
					bodyPart.NaturalWeapon.MaterialID = section.Body.Character.TemplateMaterialIDs[bodyPart.NaturalWeapon.TemplateMaterialIndex];
				}
				else
				{
					bodyPart.NaturalWeapon.MaterialID = mProstheticPart.History.MaterialAtIndex(bodyPart.NaturalWeapon.TemplateMaterialIndex);
				}
			}
			mNaturalWeapon = new Weapon(bodyPart.NaturalWeapon);
			mBodySection.AddWeapon(mNaturalWeapon);
		}
		mDamageTaken = 0f;
		mBodyFunction = bodyPart.BodyFunction;
		if (mProstheticPart == null)
		{
			AddFunction();
		}
		else
		{
			RegainFunction();
		}
		mBodyProperties = bodyPart.BodyProperties;
		mToHitWeight = bodyPart.ToHitWeight;
		mContainedParts = new List<BodyPart>();
		mContainedBy = containedBy;
		foreach (BodyPartDef containedPart in bodyPart.ContainedParts)
		{
			if (containedPart.Symmetrical)
			{
				mContainedParts.Add(new BodyPart(mBodySection, containedPart, "left", this, mProstheticPart));
				mContainedParts.Add(new BodyPart(mBodySection, containedPart, "right", this, mProstheticPart));
			}
			else
			{
				mContainedParts.Add(new BodyPart(mBodySection, containedPart, nameModifier, this, mProstheticPart));
			}
		}
		mStatus = BodyPartStatus.Good;
	}

	public BodyPart(BodySection section, string parentPartID, BodyPartDef bodyPart, BinaryReader reader, BodyPart containedBy = null)
	{
		mName = reader.ReadString();
		mBodyPartDef = bodyPart;
		mBodySection = section;
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 65)
		{
			mProstheticPartID = reader.ReadUInt32();
		}
		else
		{
			mProstheticPartID = uint.MaxValue;
		}
		if (reader.ReadInt32() != -1)
		{
			mNaturalWeapon = new Weapon(reader);
		}
		if (GnomanEmpire.Instance.LoadingSaveVersion < 47)
		{
			float[] array = new float[reader.ReadInt32()];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = reader.ReadSingle();
			}
			mDamageTaken = 0f;
		}
		else
		{
			mDamageTaken = reader.ReadSingle();
		}
		mBodyFunction = bodyPart.BodyFunction;
		mBodyProperties = bodyPart.BodyProperties;
		mToHitWeight = bodyPart.ToHitWeight;
		mContainedParts = new List<BodyPart>();
		mContainedBy = containedBy;
		foreach (BodyPartDef containedPart in bodyPart.ContainedParts)
		{
			if (GnomanEmpire.Instance.LoadingSaveVersion < 33 && (parentPartID == BodyPartType.MantThorax.ToString() || parentPartID == BodyPartType.BeetleThorax.ToString()) && containedPart.Name == "lung")
			{
				if (mAddBodyParts == null)
				{
					mAddBodyParts = new List<BodyPartDef>();
				}
				mAddBodyParts.Add(containedPart);
			}
			else if (containedPart.Symmetrical)
			{
				mContainedParts.Add(new BodyPart(mBodySection, parentPartID, containedPart, reader, this));
				mContainedParts.Add(new BodyPart(mBodySection, parentPartID, containedPart, reader, this));
			}
			else
			{
				mContainedParts.Add(new BodyPart(mBodySection, parentPartID, containedPart, reader, this));
			}
		}
		mStatus = (BodyPartStatus)reader.ReadInt32();
	}

	public void OnSerializationComplete()
	{
		if (mProstheticPartID != uint.MaxValue)
		{
			mProstheticPart = GnomanEmpire.Instance.EntityManager.Entity(mProstheticPartID) as Item;
		}
		string id = mBodyPartDef.MaterialID;
		if (mBodyPartDef.TemplateMaterialIndex >= 0)
		{
			id = ((mProstheticPart != null) ? mProstheticPart.History.MaterialAtIndex(mBodyPartDef.TemplateMaterialIndex) : mBodySection.Body.Character.TemplateMaterialIDs[mBodyPartDef.TemplateMaterialIndex]);
		}
		mMaterial = GnomanEmpire.Instance.GameDefs.MaterialDef(id);
		if (mNaturalWeapon != null)
		{
			mNaturalWeapon.OnSerializationComplete();
		}
		if (mNaturalWeapon != null && !mStatus.HasFlag(BodyPartStatus.Disabled))
		{
			mBodySection.AddWeapon(mNaturalWeapon);
		}
		foreach (BodyPart mContainedPart in mContainedParts)
		{
			mContainedPart.OnSerializationComplete();
		}
		if (mAddBodyParts == null)
		{
			return;
		}
		foreach (BodyPartDef mAddBodyPart in mAddBodyParts)
		{
			int num = mBodyPartDef.ContainedParts.IndexOf(mAddBodyPart);
			if (mAddBodyPart.Symmetrical)
			{
				mContainedParts.Insert(num, new BodyPart(mBodySection, mAddBodyPart, "left", this));
				mContainedParts.Insert(num + 1, new BodyPart(mBodySection, mAddBodyPart, "right", this));
			}
		}
		mAddBodyParts = null;
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(mName);
		if (mProstheticPart == null)
		{
			writer.Write(uint.MaxValue);
		}
		else
		{
			writer.Write(mProstheticPart.ID);
		}
		if (mNaturalWeapon == null)
		{
			writer.Write(-1);
		}
		else
		{
			writer.Write(0);
			mNaturalWeapon.Serialize(writer);
		}
		writer.Write(mDamageTaken);
		foreach (BodyPart mContainedPart in mContainedParts)
		{
			mContainedPart.Serialize(writer);
		}
		writer.Write((int)mStatus);
	}

	public void OnDelete()
	{
		mBodySection = null;
	}

	private void AddFunction()
	{
		mBodySection.AddFunction(this);
	}

	private void RegainFunction()
	{
		mBodySection.RegainFunction(this);
	}

	private void LostFunction()
	{
		if (!mStatus.HasFlag(BodyPartStatus.Disabled))
		{
			mStatus |= BodyPartStatus.Disabled;
			if (mNaturalWeapon != null)
			{
				mBodySection.LoseWeapon(mNaturalWeapon);
			}
			if (mContainedBy != null)
			{
				mContainedBy.ContainedPartDisabled(this);
			}
			mBodySection.LostFunction(this);
		}
	}

	private void DamageFunction()
	{
		mBodySection.DamageFunction(this);
	}

	public bool HasFunction(BodyFunction function)
	{
		if (mStatus.HasFlag(BodyPartStatus.Disabled) || mStatus.HasFlag(BodyPartStatus.Missing))
		{
			return false;
		}
		if (mBodyFunction == function)
		{
			return true;
		}
		foreach (BodyPart mContainedPart in mContainedParts)
		{
			if (mContainedPart.HasFunction(function))
			{
				return true;
			}
		}
		return false;
	}

	public void GetBodyPartsWithFuction(BodyFunction bodyFunction, ref List<BodyPart> bodyParts)
	{
		if (mBodyFunction == bodyFunction)
		{
			bodyParts.Add(this);
		}
		foreach (BodyPart mContainedPart in mContainedParts)
		{
			mContainedPart.GetBodyPartsWithFuction(bodyFunction, ref bodyParts);
		}
	}

	private void ContainedPartDisabled(BodyPart containedPart)
	{
		if (containedPart.mBodyFunction != BodyFunction.Structure && containedPart.mBodyFunction != BodyFunction.Motor)
		{
			return;
		}
		switch (mBodyFunction)
		{
		case BodyFunction.Motor:
		case BodyFunction.Grip:
		case BodyFunction.Stand:
		case BodyFunction.Wing:
			LostFunction();
			if (mContainedBy != null)
			{
				mContainedBy.ContainedPartDisabled(containedPart);
			}
			break;
		}
	}

	public void DependantPartLost(BodyPart bodyPart)
	{
		if (mBodyFunction == BodyFunction.Grip || mBodyFunction == BodyFunction.Stand || mBodyFunction == BodyFunction.Wing)
		{
			LostFunction();
		}
		foreach (BodyPart mContainedPart in mContainedParts)
		{
			mContainedPart.DependantPartLost(bodyPart);
		}
	}

	public void DependantPartDamaged(BodyPart bodyPart)
	{
		if (mBodyFunction == BodyFunction.Grip || mBodyFunction == BodyFunction.Stand || mBodyFunction == BodyFunction.Wing)
		{
			DamageFunction();
		}
		foreach (BodyPart mContainedPart in mContainedParts)
		{
			mContainedPart.DependantPartDamaged(bodyPart);
		}
	}

	public void Damage(Attack attack, int damageTypeIndex, ref List<string> hitEffects)
	{
		DamageType mType = attack.Damages[damageTypeIndex].mType;
		int num = (int)mType;
		float mDamage = attack.Damages[damageTypeIndex].mDamage;
		DamageProperty damageProperty = mMaterial.DamageProperties[num];
		float num2 = mMaterial.Sustains * mBodyPartDef.Thickness;
		if (mDamageTaken >= num2)
		{
			RandomContainedPart()?.Damage(attack, damageTypeIndex, ref hitEffects);
		}
		else if (mDamage > 0f && mDamage >= damageProperty.Blocks)
		{
			float num3 = mDamage - damageProperty.Blocks;
			float num4 = num3 * damageProperty.PercentReceived;
			mDamageTaken += num4;
			if (num4 >= damageProperty.Break)
			{
				mDamageTaken = num2 + num4;
			}
			if (mDamageTaken >= num2)
			{
				LostFunction();
				if (mType == DamageType.Heat)
				{
					mStatus |= BodyPartStatus.Missing;
				}
				if (mType == DamageType.Slash)
				{
					mStatus |= BodyPartStatus.Severed;
				}
				if (mType == DamageType.Pierce || mType == DamageType.Slash)
				{
					if (mBodyProperties.HasFlag(BodyPartProperty.HasBlood))
					{
						mStatus |= BodyPartStatus.Bleeding;
					}
					if (mBodyProperties.HasFlag(BodyPartProperty.HasArtery))
					{
						mStatus |= BodyPartStatus.StruckArtery;
					}
				}
				if (attack.StatusEffect == WeaponStatusEffectType.ZombieVirus && mBodyProperties.HasFlag(BodyPartProperty.HasBlood) && mBodySection.Body.Character.RaceDef.ZombieVirusCarrier)
				{
					mBodySection.Body.AddStatusAilment(HealthStatusAilment.ZombieVirus, 1f, 0f, effectRecoveryRate: true);
				}
				BodyPart bodyPart = RandomContainedPart();
				if (mType == DamageType.Blunt && bodyPart != null && mBodyProperties.HasFlag(BodyPartProperty.Splinters))
				{
					hitEffects.Add($"splintering the {mName}");
					NaturalWeaponDef naturalWeaponDef = new NaturalWeaponDef();
					naturalWeaponDef.Name = mName;
					naturalWeaponDef.Size = 100f;
					naturalWeaponDef.MaterialID = mMaterial.ID;
					WeaponDef weaponDef = new WeaponDef();
					weaponDef.Point = 0.5f;
					AttackDef attackDef = new AttackDef();
					attackDef.Verb = "puncturing";
					attackDef.AttackType = AttackType.Thrust;
					attackDef.DamageTypes = new DamageType[1] { DamageType.Pierce };
					weaponDef.AttackMoves = new AttackDef[1] { attackDef };
					naturalWeaponDef.WeaponDef = weaponDef;
					Weapon weapon = new Weapon(naturalWeaponDef);
					Attack attack2 = new Attack(weapon, attackDef, 1f, 1f);
					hitEffects.Add($"{attackDef.Verb} the {bodyPart.mName}");
					bodyPart.Damage(attack2, 0, ref hitEffects);
				}
				else
				{
					hitEffects.Add($"{AttackDef.DestroyString(attack.Damages[damageTypeIndex].mType)} the {mName}");
				}
				if (bodyPart != null)
				{
					attack.Damages[damageTypeIndex].mDamage = mDamageTaken - num2;
					bodyPart.Damage(attack, damageTypeIndex, ref hitEffects);
				}
				return;
			}
			if (mType == DamageType.Pierce || mType == DamageType.Slash)
			{
				if (mBodyProperties.HasFlag(BodyPartProperty.HasBlood))
				{
					mStatus |= BodyPartStatus.Bleeding;
				}
				if (mBodyProperties.HasFlag(BodyPartProperty.HasArtery))
				{
					mStatus |= BodyPartStatus.StruckArtery;
				}
			}
			if (attack.StatusEffect == WeaponStatusEffectType.ZombieVirus && mBodyProperties.HasFlag(BodyPartProperty.HasBlood) && mBodySection.Body.Character.RaceDef.ZombieVirusCarrier)
			{
				mBodySection.Body.AddStatusAilment(HealthStatusAilment.ZombieVirus, 1f, 0f, effectRecoveryRate: true);
			}
			DamageFunction();
			hitEffects.Add($"{AttackDef.DamageString(attack.Damages[damageTypeIndex].mType)} the {mName}");
			if (damageProperty.PercentTransfered > 0f)
			{
				BodyPart bodyPart = RandomContainedPart();
				if (bodyPart != null)
				{
					attack.Damages[damageTypeIndex].mDamage = num3 * damageProperty.PercentTransfered;
					bodyPart.Damage(attack, damageTypeIndex, ref hitEffects);
				}
			}
			else if (++damageTypeIndex < attack.Damages.Count)
			{
				Damage(attack, damageTypeIndex, ref hitEffects);
			}
		}
		else if (++damageTypeIndex < attack.Damages.Count)
		{
			Damage(attack, damageTypeIndex, ref hitEffects);
		}
		else
		{
			hitEffects.Add($"stopping at the {mName}");
		}
	}

	public void DamageFunctionThroughArmor(float damage)
	{
		DamageProperty damageProperty = mMaterial.DamageProperties[2];
		float num = mMaterial.Sustains * mBodyPartDef.Thickness;
		if (mDamageTaken >= num)
		{
			RandomContainedPart()?.DamageFunctionThroughArmor(damage);
		}
		else if (damage > 0f && damage >= damageProperty.Blocks)
		{
			float num2 = damage - damageProperty.Blocks;
			float num3 = num2 * damageProperty.PercentReceived;
			DamageFunction();
			if (damageProperty.PercentTransfered > 0f)
			{
				RandomContainedPart()?.DamageFunctionThroughArmor(num2 * damageProperty.PercentTransfered);
			}
			else if (num3 > num)
			{
				RandomContainedPart()?.DamageFunctionThroughArmor(num3 - num);
			}
		}
	}

	private BodyPart RandomContainedPart()
	{
		float num = 0f;
		foreach (BodyPart mContainedPart in mContainedParts)
		{
			if (!mContainedPart.IsSevered() && !mContainedPart.IsCompletelyDestroyed())
			{
				num += mContainedPart.ToHitWeight;
			}
		}
		float num2 = (float)mRand.NextDouble() * num;
		float num3 = 0f;
		foreach (BodyPart mContainedPart2 in mContainedParts)
		{
			if (!mContainedPart2.IsSevered() && !mContainedPart2.IsCompletelyDestroyed())
			{
				num3 += mContainedPart2.ToHitWeight;
				if (num2 < num3)
				{
					return mContainedPart2;
				}
			}
		}
		return null;
	}

	public float DamageLevel(DamageType damageType)
	{
		float num = mMaterial.Sustains * mBodyPartDef.Thickness;
		return mDamageTaken / num;
	}

	public void Disable()
	{
		LostFunction();
		foreach (BodyPart mContainedPart in mContainedParts)
		{
			mContainedPart.Disable();
		}
	}

	public bool IsSevered()
	{
		if (mStatus.HasFlag(BodyPartStatus.Severed))
		{
			foreach (BodyPart mContainedPart in mContainedParts)
			{
				if (!mContainedPart.IsSevered())
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	public bool IsBleeding()
	{
		if (mStatus.HasFlag(BodyPartStatus.Bleeding))
		{
			return true;
		}
		foreach (BodyPart mContainedPart in mContainedParts)
		{
			if (mContainedPart.IsBleeding())
			{
				return true;
			}
		}
		return false;
	}

	public bool IsArteryStruck()
	{
		if (mStatus.HasFlag(BodyPartStatus.StruckArtery))
		{
			return true;
		}
		foreach (BodyPart mContainedPart in mContainedParts)
		{
			if (mContainedPart.IsArteryStruck())
			{
				return true;
			}
		}
		return false;
	}

	public bool HasInternalBleeding()
	{
		if (mStatus.HasFlag(BodyPartStatus.Bleeding))
		{
			return false;
		}
		foreach (BodyPart mContainedPart in mContainedParts)
		{
			if (mContainedPart.IsBleeding())
			{
				return true;
			}
		}
		return false;
	}

	public int BleedingCount()
	{
		int num = 0;
		if (mStatus.HasFlag(BodyPartStatus.Bleeding))
		{
			num++;
		}
		foreach (BodyPart mContainedPart in mContainedParts)
		{
			num += mContainedPart.BleedingCount();
		}
		return num;
	}

	public int DamagedArteriesCount()
	{
		int num = 0;
		if (mStatus.HasFlag(BodyPartStatus.StruckArtery))
		{
			num++;
		}
		foreach (BodyPart mContainedPart in mContainedParts)
		{
			num += mContainedPart.DamagedArteriesCount();
		}
		return num;
	}

	public bool IsCompletelyDestroyed()
	{
		if (!mStatus.HasFlag(BodyPartStatus.Disabled))
		{
			return false;
		}
		foreach (BodyPart mContainedPart in mContainedParts)
		{
			if (!mContainedPart.IsCompletelyDestroyed())
			{
				return false;
			}
		}
		return true;
	}

	public int CountHarvestedItems()
	{
		int num = 0;
		if (!mStatus.HasFlag(BodyPartStatus.Missing) && mBodyPartDef.HarvestedItem != "ITEMID_NONE")
		{
			num += mBodyPartDef.HarvestedQuantity;
		}
		foreach (BodyPart mContainedPart in mContainedParts)
		{
			num += mContainedPart.CountHarvestedItems();
		}
		return num;
	}

	public void HarvestItems(ref List<Item> harvestedItems)
	{
		if (!mStatus.HasFlag(BodyPartStatus.Missing) && mBodyPartDef.HarvestedItem != "ITEMID_NONE")
		{
			for (int i = 0; i < mBodyPartDef.HarvestedQuantity; i++)
			{
				Item item = new Item(Vector3.Zero, mBodyPartDef.HarvestedItem, mBodyPartDef.MaterialID);
				harvestedItems.Add(item);
			}
		}
		foreach (BodyPart mContainedPart in mContainedParts)
		{
			mContainedPart.HarvestItems(ref harvestedItems);
		}
	}

	public bool NeedsBandage()
	{
		if (mStatus.HasFlag(BodyPartStatus.Missing))
		{
			return false;
		}
		if (mStatus.HasFlag(BodyPartStatus.Bleeding) || mStatus.HasFlag(BodyPartStatus.StruckArtery) || mStatus.HasFlag(BodyPartStatus.Disabled))
		{
			return true;
		}
		if (DamageLevel(DamageType.Slash) > 0f || DamageLevel(DamageType.Blunt) > 0f || DamageLevel(DamageType.Pierce) > 0f)
		{
			return true;
		}
		foreach (BodyPart mContainedPart in mContainedParts)
		{
			if (mContainedPart.NeedsBandage())
			{
				return true;
			}
		}
		return false;
	}

	public void HealWound()
	{
		if (mStatus.HasFlag(BodyPartStatus.Missing))
		{
			return;
		}
		if (mStatus.HasFlag(BodyPartStatus.Disabled))
		{
			if (mNaturalWeapon != null)
			{
				mBodySection.AddWeapon(mNaturalWeapon);
			}
			RegainFunction();
		}
		mStatus = BodyPartStatus.Good;
		mDamageTaken = 0f;
		foreach (BodyPart mContainedPart in mContainedParts)
		{
			mContainedPart.HealWound();
		}
	}

	public Item RemoveProstheticPart()
	{
		if (mProstheticPart == null)
		{
			return null;
		}
		LostFunction();
		foreach (BodyPart mContainedPart in mContainedParts)
		{
			mContainedPart.RemoveProstheticPart();
		}
		if (mProstheticPart.Parent is Character)
		{
			mProstheticPart.Parent = null;
		}
		return mProstheticPart;
	}
}
