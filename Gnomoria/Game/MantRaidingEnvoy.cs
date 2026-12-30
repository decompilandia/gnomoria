using System.IO;
using GameLibrary;

namespace Game;

public class MantRaidingEnvoy : Envoy
{
	private float mGatheredValue;

	public float GatheredValue => mGatheredValue;

	public MantRaidingEnvoy(float time, float strength, EnvoyState state = EnvoyState.Departing)
		: base(EnvoyType.MantRaid, time, strength, state)
	{
		mGatheredValue = 0f;
	}

	public MantRaidingEnvoy(BinaryReader reader)
		: base(reader)
	{
		mGatheredValue = reader.ReadSingle();
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(mGatheredValue);
	}

	public void Collected(Item item)
	{
		if (item != null)
		{
			mGatheredValue += item.EffectAmount(ItemEffectType.Food) + item.EffectAmount(ItemEffectType.Drink);
		}
	}

	public bool FinishedRaiding()
	{
		return mGatheredValue >= DesiredRaidValue();
	}

	public float DesiredRaidValue()
	{
		return MantFaction.DesiredRaidValue(base.Strength);
	}
}
