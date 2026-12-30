using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class MakeCocoonJob : Job
{
	public MakeCocoonJob(Vector3 position)
		: base(JobType.MakeCocoon, position, adjacent: false, 3f, null, setInCell: false)
	{
		mAttributeUsed = CharacterAttributeType.Charm;
	}

	public MakeCocoonJob(BinaryReader reader)
		: base(reader)
	{
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(Position);
		if (cell.ProposedJob == this)
		{
			cell.ProposedJob = null;
		}
	}

	public override void Complete(Character character)
	{
		base.Complete(character);
		if (character is Beetle beetle)
		{
			beetle.LayEgg();
		}
	}
}
