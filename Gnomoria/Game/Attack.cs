using System.Collections.Generic;
using GameLibrary;

namespace Game;

public class Attack
{
	private Weapon mWeapon;

	private AttackDef mAttackDef;

	private List<Damage> mDamages;

	private WeaponStatusEffectType mStatusEffect;

	public Weapon Weapon => mWeapon;

	public AttackDef AttackDef => mAttackDef;

	public List<Damage> Damages => mDamages;

	public WeaponStatusEffectType StatusEffect => mStatusEffect;

	public Attack(Weapon weapon, AttackDef attackDef, float baseDamage, float velocity)
	{
		mWeapon = weapon;
		mAttackDef = attackDef;
		mStatusEffect = weapon.WeaponDef.StatusEffect;
		baseDamage *= mAttackDef.DamageScale;
		mDamages = new List<Damage>();
		DamageType[] damageTypes;
		if (mAttackDef.RequiresAmmo)
		{
			GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
			AmmoDef ammoDef = gameDefs.AmmoDef(gameDefs.ItemSettings.ItemIDToAmmoID(mWeapon.WeaponDef.AmmoItemID));
			damageTypes = ammoDef.DamageTypes;
			foreach (DamageType damageType in damageTypes)
			{
				mDamages.Add(new Damage(damageType, baseDamage * mWeapon.CalculateProjectileDamage(ammoDef, damageType)));
			}
			return;
		}
		damageTypes = attackDef.DamageTypes;
		foreach (DamageType damageType in damageTypes)
		{
			if (mAttackDef.IsPhysicalAttack())
			{
				mDamages.Add(new Damage(damageType, baseDamage * mWeapon.CalculatePhysicalDamage(damageType, velocity)));
			}
			else
			{
				mDamages.Add(new Damage(damageType, baseDamage));
			}
		}
	}
}
