using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class DefendOrder : Job
{
	public DefendOrder(Vector3 pos)
		: base(JobType.DefendOrder, pos, adjacent: false, 1f, null, setInCell: false)
	{
	}

	public DefendOrder(BinaryReader reader)
		: base(reader)
	{
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(Position);
		if (cell.ProposedJob == this)
		{
			cell.ProposedJob = null;
		}
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 position)
	{
	}
}
