using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class RefuelJob : Job
{
	public RefuelJob(Vector3 position, PowersourceJobData data)
		: base(JobType.Refuel, position, adjacent: true, 1f, data)
	{
		AdjacentComponents = true;
	}

	public RefuelJob(BinaryReader reader)
		: base(reader)
	{
		if (GnomanEmpire.Instance.LoadingSaveVersion >= 17)
		{
			mData = new PowersourceJobData(reader);
			return;
		}
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(Position);
		SteamEngine powersource = cell.EmbeddedWall as SteamEngine;
		mData = new PowersourceJobData(powersource);
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		mData.Serialize(writer);
	}

	public override void Complete(Character character)
	{
		base.Complete(character);
		SteamEngine steamEngine = GetData().Powersource as SteamEngine;
		Fortress fortress = GnomanEmpire.Instance.Fortress;
		foreach (Item claimedComponent in base.ClaimedComponents)
		{
			claimedComponent.Cell().RemoveObject(claimedComponent);
			fortress.RemoveItem(claimedComponent);
			steamEngine.AddFuel(claimedComponent);
		}
	}

	private PowersourceJobData GetData()
	{
		return base.Data as PowersourceJobData;
	}
}
