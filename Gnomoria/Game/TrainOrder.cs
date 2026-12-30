using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class TrainOrder : Job
{
	public TrainOrder(Vector3 pos, TrainingGrounds trainingGrounds)
		: base(JobType.TrainOrder, pos, adjacent: false, 1f, new TrainJobData(trainingGrounds), setInCell: false)
	{
	}

	public TrainOrder(BinaryReader reader)
		: base(reader)
	{
		mData = new TrainJobData(reader);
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

	public override bool Progress(Character character, float dt)
	{
		return false;
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 position)
	{
	}

	private TrainJobData GetData()
	{
		return base.Data as TrainJobData;
	}
}
