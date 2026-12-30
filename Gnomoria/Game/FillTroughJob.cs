using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class FillTroughJob : Job
{
	public FillTroughJob(Vector3 position)
		: base(JobType.FillTrough, position, adjacent: false, 1f, null, setInCell: false)
	{
	}

	public FillTroughJob(BinaryReader reader)
		: base(reader)
	{
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(Position);
		if (cell.ProposedJob == this)
		{
			cell.ProposedJob = null;
		}
		if (cell.EmbeddedWall is Trough)
		{
			Trough trough = cell.EmbeddedWall as Trough;
			trough.SetCurrentJob(this);
		}
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
	}

	public override void Cancel()
	{
		base.Cancel();
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(Position);
		if (cell.EmbeddedWall is Trough)
		{
			Trough trough = cell.EmbeddedWall as Trough;
			trough.JobCompleted(this);
		}
	}

	public override void Complete(Character character)
	{
		base.Complete(character);
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(Position);
		Trough trough = null;
		if (cell.EmbeddedWall is Trough)
		{
			trough = cell.EmbeddedWall as Trough;
			trough.JobCompleted(this);
		}
		if (trough == null || !AreComponentsGathered())
		{
			return;
		}
		Fortress fortress = GnomanEmpire.Instance.Fortress;
		foreach (Item claimedComponent in base.ClaimedComponents)
		{
			cell.RemoveObject(claimedComponent);
			fortress.RemoveItem(claimedComponent);
			trough.AddItem(claimedComponent);
		}
		character.IncreaseAttribute(CharacterAttributeType.Fitness, 0.3f * mDifficulty);
		IncreaseSkills(character);
	}
}
