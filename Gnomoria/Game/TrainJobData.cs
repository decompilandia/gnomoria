using System.IO;

namespace Game;

public class TrainJobData : JobData
{
	private TrainingGrounds mTrainingGrounds;

	public TrainingGrounds TrainingGrounds => mTrainingGrounds;

	public TrainJobData(TrainingGrounds trainingGrounds)
	{
		mTrainingGrounds = trainingGrounds;
	}

	public TrainJobData(BinaryReader reader)
	{
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		mTrainingGrounds = entityManager.Entity(reader.ReadUInt32()) as TrainingGrounds;
	}

	public override void Serialize(BinaryWriter writer)
	{
		writer.Write(mTrainingGrounds.ID);
	}
}
