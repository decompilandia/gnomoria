using System;
using System.IO;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class SendInsultJob : Job
{
	private Envoy mEnvoy;

	private Vector3 mReturnPos;

	private float mInsultAmount;

	public override bool CancelWhenSleeping => false;

	public SendInsultJob(Vector3 position, SendInsultJobData data)
		: base(JobType.SendInsult, position, adjacent: false, 1f, data, setInCell: false)
	{
		mEnvoy = null;
		mReturnPos = Position;
		mInsultAmount = 0f;
	}

	public SendInsultJob(BinaryReader reader)
		: base(reader)
	{
		mData = new SendInsultJobData(reader);
		if (reader.ReadBoolean())
		{
			mEnvoy = new Envoy(reader);
		}
		else
		{
			mEnvoy = null;
		}
		mReturnPos = new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
		mInsultAmount = reader.ReadSingle();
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
		if (mEnvoy == null)
		{
			writer.Write(value: false);
		}
		else
		{
			writer.Write(value: true);
			mEnvoy.Serialize(writer);
		}
		writer.Write(mReturnPos.X);
		writer.Write(mReturnPos.Y);
		writer.Write(mReturnPos.Z);
		writer.Write(mInsultAmount);
	}

	public override bool AreComponentsGathered()
	{
		return true;
	}

	public override bool Progress(Character character, float dt)
	{
		if (mEnvoy == null)
		{
			GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
			Fortress fortress = GnomanEmpire.Instance.Fortress;
			character.TravelOffMap();
			Faction faction = GnomanEmpire.Instance.World.AIDirector.Faction(GetData().FactionID);
			foreach (Item mClaimedComponent in mClaimedComponents)
			{
				if (mClaimedComponent.Parent != null && mClaimedComponent.Parent is StorageContainer)
				{
					(mClaimedComponent.Parent as StorageContainer).RemoveItem(mClaimedComponent);
				}
				mInsultAmount += GoblinFaction.InsultAmount(mClaimedComponent.ItemID);
				fortress.RemoveItem(mClaimedComponent);
				mClaimedComponent.Abandon();
				mClaimedComponent.InStockpile = false;
				mClaimedComponent.Destroy();
			}
			mClaimedComponents.Clear();
			mEnvoy = new Envoy(EnvoyType.Merchant, GnomanEmpire.Instance.Region.TotalTime() + faction.Distance, 0f);
			mEnvoy.AddMember(character.ID);
		}
		if (mEnvoy.Update(dt))
		{
			switch (mEnvoy.State)
			{
			case EnvoyState.OnLocation:
				mDifficulty = GnomanEmpire.Instance.RandomInRange(1f, 1.5f) * 600f;
				break;
			case EnvoyState.Finished:
			{
				Map map = GnomanEmpire.Instance.Map;
				MapCell cell = map.GetCell(mReturnPos);
				if (cell != null && !cell.WillSuffocate() && map.IsWalkable(mReturnPos))
				{
					return true;
				}
				Faction faction = GnomanEmpire.Instance.World.AIDirector.Faction(GetData().FactionID);
				mReturnPos = faction.FindRegionEntryPosition();
				if (mReturnPos == -Vector3.One)
				{
					return false;
				}
				return true;
			}
			}
		}
		else if (mEnvoy.State == EnvoyState.OnLocation)
		{
			mProgression += dt;
			if (mProgression > mDifficulty)
			{
				mEnvoy.MemberReturning(character.ID);
				Faction faction = GnomanEmpire.Instance.World.AIDirector.Faction(GetData().FactionID);
				mEnvoy.Return(faction.Distance);
				faction.Threaten(mInsultAmount);
			}
		}
		return false;
	}

	public override void Cancel()
	{
		base.Cancel();
		SendInsultJobData data = GetData();
		if (data != null)
		{
			Faction faction = GnomanEmpire.Instance.World.AIDirector.Faction(GetData().FactionID);
			faction.CancelSendingMerchant();
		}
	}

	public override void Complete(Character character)
	{
		base.Complete(character);
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(Position);
		SendInsultJobData data = GetData();
		if (data == null)
		{
			Console.WriteLine("SendInsultJob is missing it's JobData");
			return;
		}
		character.ReturnToMap(mReturnPos);
		Faction faction = GnomanEmpire.Instance.World.AIDirector.Faction(GetData().FactionID);
		faction.FactionGoods.SpawnGoods(mReturnPos);
		faction.GenerateGoods();
		faction.PlayerEnvoy = null;
		GnomanEmpire.Instance.World.NotificationManager.AddNotification($"{character.Name()} has returned from {faction.Name}", mReturnPos);
		if (GnomanEmpire.Instance.Settings.PauseOnMerchants)
		{
			GnomanEmpire.Instance.World.Paused.Value = true;
			GnomanEmpire.Instance.Camera.MoveTo(mReturnPos);
		}
	}

	public override void ShowUI()
	{
		Faction faction = GnomanEmpire.Instance.World.AIDirector.Faction(GetData().FactionID);
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new SendMerchantUI(GnomanEmpire.Instance.GuiManager.Manager, faction));
	}

	public override string JobActionName()
	{
		if (mEnvoy == null)
		{
			return "Departing";
		}
		return mEnvoy.State switch
		{
			EnvoyState.Departing => "En Route", 
			EnvoyState.OnLocation => "Trading", 
			EnvoyState.Returning => "Returning", 
			_ => base.JobActionName(), 
		};
	}

	private SendInsultJobData GetData()
	{
		return base.Data as SendInsultJobData;
	}
}
