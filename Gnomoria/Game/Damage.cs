using GameLibrary;

namespace Game;

public class Damage
{
	public DamageType mType;

	public float mDamage;

	public Damage(DamageType type, float damage)
	{
		mType = type;
		mDamage = damage;
	}
}
