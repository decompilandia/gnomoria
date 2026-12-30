using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class ResetTrapJob : Job
{
	public ResetTrapJob(Vector3 position, TrapJobData data)
		: base(JobType.ResetTrap, position, adjacent: true, 1f, data, setInCell: false)
	{
	}

	public ResetTrapJob(BinaryReader reader)
		: base(reader)
	{
		mData = new TrapJobData(reader);
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(Position);
		if (cell.ProposedJob == this)
		{
			cell.ProposedJob = null;
		}
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		mData.Serialize(writer);
	}

	public override void Complete(Character character)
	{
		base.Complete(character);
		GetData().Trap?.Reset();
		character.IncreaseAttribute(CharacterAttributeType.Focus, 0.3f * mDifficulty);
		IncreaseSkills(character);
	}

	private TrapJobData GetData()
	{
		return base.Data as TrapJobData;
	}
}
