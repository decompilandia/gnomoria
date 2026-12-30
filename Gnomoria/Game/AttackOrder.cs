using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class AttackOrder : Job
{
	public AttackOrder(Vector3 pos)
		: base(JobType.AttackOrder, pos, adjacent: false, 1f, null, setInCell: false)
	{
	}

	public AttackOrder(BinaryReader reader)
		: base(reader)
	{
	}
}
