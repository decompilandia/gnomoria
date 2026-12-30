using System;
using System.Collections.Generic;
using System.IO;
using GameLibrary;

namespace Game;

public class Weapon
{
	private string mName;

	private float mSize;

	private string mMaterialID;

	private Item mItem;

	private uint mItemID;

	private WeaponDef mWeaponDef;

	private float mAttackTimer;

	private float mDefendTimer;

	public string Name => (mItem == null) ? mName : mItem.Name();

	public string MaterialID
	{
		get
		{
			return mMaterialID;
		}
		set
		{
			mMaterialID = value;
		}
	}

	public Item Item => mItem;

	public WeaponDef WeaponDef => mWeaponDef;

	public AttackDef[] AttackMoves => mWeaponDef.AttackMoves;

	public DefendDef[] DefendMoves => mWeaponDef.DefendMoves;

	public Weapon(NaturalWeaponDef naturalWeapon)
	{
		mName = naturalWeapon.Name;
		mSize = naturalWeapon.Size;
		mMaterialID = naturalWeapon.MaterialID;
		mWeaponDef = naturalWeapon.WeaponDef;
		mItem = null;
		mAttackTimer = 0f;
		mDefendTimer = 0f;
	}

	public Weapon(Item item)
	{
		mName = item.Name();
		ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(item.ItemID);
		mSize = itemDef.WeaponSize;
		mMaterialID = item.MaterialID;
		mWeaponDef = itemDef.WeaponDef;
		mItem = item;
		mAttackTimer = 0f;
		mDefendTimer = 0f;
	}

	public Weapon(Character character)
	{
		mName = (character.HasUniqueName() ? character.Name() : $"The {character.Name()}");
		mSize = character.RaceDef.Size;
		mMaterialID = character.Body.BodySections[0].MaterialID;
		mWeaponDef = NaturalWeaponDef.GroundWeapon.WeaponDef;
		mItem = null;
		mAttackTimer = 0f;
		mDefendTimer = 0f;
	}

	public Weapon(Trap trap)
	{
		mName = trap.Name();
		TrapDef trapDef = GnomanEmpire.Instance.GameDefs.TrapDefFromMechanismID(trap.MechanismID);
		mSize = trapDef.WeaponSize;
		mMaterialID = trap.MaterialID;
		mWeaponDef = trapDef.WeaponDef;
		mItem = null;
		mAttackTimer = 0f;
		mDefendTimer = 0f;
	}

	public Weapon(BinaryReader reader)
	{
		mName = reader.ReadString();
		mSize = reader.ReadSingle();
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
		mItemID = reader.ReadUInt32();
		mWeaponDef = new WeaponDef(reader, GnomanEmpire.Instance.LoadingSaveVersion);
		mAttackTimer = reader.ReadSingle();
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 47)
		{
			mDefendTimer = reader.ReadSingle();
		}
		else
		{
			mDefendTimer = 0f;
		}
	}

	private void ConvertWeaponDef48()
	{
		if (GnomanEmpire.Instance.LoadingSaveVersion < 48 && mItem != null)
		{
			ItemDef itemDef = GnomanEmpire.Instance.GameDefs.ItemDef(mItem.ItemID);
			mWeaponDef = itemDef.WeaponDef;
		}
	}

	public void OnSerializationComplete()
	{
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		mItem = entityManager.Entity(mItemID) as Item;
		if (GnomanEmpire.Instance.LoadingSaveVersion < 5 && mItem != null && mItem.ItemID == ItemID.Shield.ToString())
		{
			mWeaponDef.DefendMoves[0].DefendTypes = new AttackType[4]
			{
				AttackType.PhysicalStart,
				AttackType.Thrust,
				AttackType.HandToHand,
				AttackType.Projectile
			};
		}
		ConvertWeaponDef48();
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(mName);
		writer.Write(mSize);
		writer.Write(mMaterialID);
		if (mItem == null)
		{
			writer.Write(uint.MaxValue);
		}
		else
		{
			writer.Write(mItem.ID);
		}
		mWeaponDef.Serialize(writer);
		writer.Write(mAttackTimer);
		writer.Write(mDefendTimer);
	}

	public float CalculatePhysicalDamage(DamageType damageType, float velocity)
	{
		MaterialProperty materialProperty = GnomanEmpire.Instance.GameDefs.MaterialDef(mMaterialID);
		return damageType switch
		{
			DamageType.Pierce => mSize * materialProperty.Strength * mWeaponDef.VelocityModifier * velocity * materialProperty.PierceModifier * mWeaponDef.Point * QualityModifier(), 
			DamageType.Slash => mSize * materialProperty.Strength * mWeaponDef.VelocityModifier * velocity * materialProperty.SlashModifier * mWeaponDef.Edge * QualityModifier(), 
			DamageType.Blunt => mSize * materialProperty.Strength * mWeaponDef.VelocityModifier * velocity * materialProperty.BluntModifier * mWeaponDef.BluntModifier * QualityModifier(), 
			_ => mSize * materialProperty.Strength * mWeaponDef.VelocityModifier * velocity * QualityModifier(), 
		};
	}

	public float CalculateProjectileDamage(AmmoDef ammoDef, DamageType damageType)
	{
		Character claimedBy = mItem.ClaimedBy;
		if (claimedBy == null)
		{
			return 0f;
		}
		List<Item> list = claimedBy.Body.EquippedItemsInSlot(EquipmentType.Back);
		if (list.Count == 0)
		{
			return 0f;
		}
		if (!(list[0] is StorageContainer storageContainer) || storageContainer.ContainedResources.Count == 0)
		{
			return 0f;
		}
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		Item item = storageContainer.ContainedResources[0];
		MaterialProperty materialProperty = gameDefs.MaterialDef(item.MaterialID);
		MaterialProperty materialProperty2 = gameDefs.MaterialDef(mMaterialID);
		float num = materialProperty2.Strength;
		if (materialProperty.Type != MaterialType.Stone)
		{
			num += materialProperty.Strength;
		}
		return damageType switch
		{
			DamageType.Pierce => ammoDef.WeaponSize * num * mWeaponDef.ProjectileModifier * ammoDef.VelocityModifier * materialProperty2.PierceModifier * ammoDef.Point * QualityModifier(), 
			DamageType.Slash => ammoDef.WeaponSize * num * mWeaponDef.ProjectileModifier * ammoDef.VelocityModifier * materialProperty2.SlashModifier * ammoDef.Edge * QualityModifier(), 
			DamageType.Blunt => ammoDef.WeaponSize * num * mWeaponDef.ProjectileModifier * ammoDef.VelocityModifier * materialProperty2.BluntModifier * ammoDef.BluntModifier * QualityModifier(), 
			_ => ammoDef.WeaponSize * materialProperty2.Strength * mWeaponDef.ProjectileModifier * ammoDef.VelocityModifier * QualityModifier(), 
		};
	}

	private float QualityModifier()
	{
		if (mItem == null)
		{
			return 1f;
		}
		return mItem.Quality switch
		{
			ItemQuality.Poor => 0.9f, 
			ItemQuality.Fine => 1.1f, 
			ItemQuality.Superior => 1.2f, 
			ItemQuality.Masterful => 1.4f, 
			ItemQuality.Legendary => 1.8f, 
			_ => 1f, 
		};
	}

	public void Update(float dt)
	{
		if (mAttackTimer > 0f)
		{
			mAttackTimer -= dt;
		}
		if (mDefendTimer > 0f)
		{
			mDefendTimer -= dt;
		}
	}

	public bool CanAttack()
	{
		return mAttackTimer <= 0f;
	}

	public bool CanDefend()
	{
		return mDefendTimer <= 0f && mWeaponDef.DefendMoves.Length > 0;
	}

	public void Attack(AttackDef attackDef)
	{
		mAttackTimer += attackDef.AttackTime;
	}

	public void Defend(DefendDef defendDef, float modifier = 1f)
	{
		mDefendTimer += defendDef.DefendTime;
		DelayAttack(defendDef.AttackDelay * modifier);
	}

	public void DelayAttack(float delay)
	{
		mAttackTimer += delay;
	}

	public bool WithinRange(float distanceSquared, Character character)
	{
		SquadPosition squadPosition = character.SquadPosition();
		AttackDef[] attackMoves = mWeaponDef.AttackMoves;
		foreach (AttackDef attackDef in attackMoves)
		{
			float num = attackDef.AttackRange.Y;
			if (squadPosition != null && squadPosition.Perk == SquadPositionPerk.Marksgnome && num > 2f)
			{
				num *= 2.25f;
			}
			if (attackDef.AttackRange.X <= distanceSquared && num >= distanceSquared && (!attackDef.RequiresAmmo || character.Body.HasAmmo(this)))
			{
				return true;
			}
		}
		return false;
	}

	public float MaxRange(Character character)
	{
		float num = 1f;
		SquadPosition squadPosition = character.SquadPosition();
		AttackDef[] attackMoves = mWeaponDef.AttackMoves;
		foreach (AttackDef attackDef in attackMoves)
		{
			float num2 = attackDef.AttackRange.Y;
			if (squadPosition != null && squadPosition.Perk == SquadPositionPerk.Marksgnome && num2 > 2f)
			{
				num2 *= 2.25f;
			}
			if (num2 > num && (!attackDef.RequiresAmmo || character.Body.HasAmmo(this)))
			{
				num = num2;
			}
		}
		return num;
	}

	public AttackDef RandomAttackInRange(float distanceSquared, Random rand, Character character)
	{
		SquadPosition squadPosition = character.SquadPosition();
		List<AttackDef> list = new List<AttackDef>();
		AttackDef[] attackMoves = mWeaponDef.AttackMoves;
		foreach (AttackDef attackDef in attackMoves)
		{
			float num = attackDef.AttackRange.Y;
			if (squadPosition != null && squadPosition.Perk == SquadPositionPerk.Marksgnome && num > 2f)
			{
				num *= 2.25f;
			}
			if (attackDef.AttackRange.X <= distanceSquared && num >= distanceSquared && character.SkillLevel(mWeaponDef.Skill) >= attackDef.MinimumSkillLevel && (!attackDef.RequiresAmmo || character.Body.HasAmmo(this)))
			{
				list.Add(attackDef);
			}
		}
		return WeightedAttackMove(rand, list);
	}

	public AttackDef BestAttackInRange(float distanceSquared, Random rand, Character character, BodySection sectionHit)
	{
		SquadPosition squadPosition = character.SquadPosition();
		MaterialProperty materialProperty = sectionHit.BodyPart.MaterialProperty;
		if (sectionHit.EquippedItem != null)
		{
			materialProperty = GnomanEmpire.Instance.GameDefs.MaterialDef(sectionHit.EquippedItem.MaterialID);
		}
		List<AttackDef> list = new List<AttackDef>();
		TargetedAttackDef[] targetedAttackMoves = mWeaponDef.TargetedAttackMoves;
		foreach (TargetedAttackDef targetedAttackDef in targetedAttackMoves)
		{
			if (targetedAttackDef.TargetedMaterials.Contains(materialProperty.Type))
			{
				float num = targetedAttackDef.AttackDef.AttackRange.Y;
				if (squadPosition != null && squadPosition.Perk == SquadPositionPerk.Marksgnome && num > 2f)
				{
					num *= 2.25f;
				}
				if (targetedAttackDef.AttackDef.AttackRange.X <= distanceSquared && num >= distanceSquared && (!targetedAttackDef.AttackDef.RequiresAmmo || character.Body.HasAmmo(this)) && character.SkillLevel(mWeaponDef.Skill) >= targetedAttackDef.AttackDef.MinimumSkillLevel)
				{
					list.Add(targetedAttackDef.AttackDef);
				}
			}
		}
		if (list.Count == 0)
		{
			return RandomAttackInRange(distanceSquared, rand, character);
		}
		return WeightedAttackMove(rand, list);
	}

	private AttackDef WeightedAttackMove(Random rand, List<AttackDef> attackMoves)
	{
		float num = 0f;
		foreach (AttackDef attackMove in attackMoves)
		{
			num += attackMove.Weight;
		}
		float num2 = (float)rand.NextDouble() * num;
		float num3 = 0f;
		foreach (AttackDef attackMove2 in attackMoves)
		{
			num3 += attackMove2.Weight;
			if (num2 < num3)
			{
				return attackMove2;
			}
		}
		return null;
	}
}
