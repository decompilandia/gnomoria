using System.Collections.Generic;
using System.IO;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class BuildWallFloorJob : OrderedJob
{
	private Job mCurrentJob;

	public override uint Priority
	{
		get
		{
			if (mCurrentJob.Type == JobType.BuildFloor)
			{
				return uint.MaxValue;
			}
			OrderedJob orderedJob = mCurrentJob as OrderedJob;
			return orderedJob.Priority;
		}
	}

	public JobType CurrentJobType => mCurrentJob.Type;

	public BuildWallFloorJob(Vector3 position, BuildConstructionJobData data)
		: base(JobType.BuildWallFloor, position, adjacent: true, 3f, data)
	{
		mAttributeUsed = CharacterAttributeType.Fitness;
		mAdjacentComponents = true;
		CreateJob();
	}

	public BuildWallFloorJob(BinaryReader reader)
		: base(reader)
	{
		mData = new BuildConstructionJobData(reader);
		mCurrentJob = JobBoard.CreateJob(reader);
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		mData.Serialize(writer);
		JobBoard.SerializeJob(writer, mCurrentJob);
	}

	private void CreateJob()
	{
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(mPosition);
		if (cell == null)
		{
			return;
		}
		if (cell.IsAir())
		{
			mCurrentJob = new BuildFloorJob(mPosition, new BuildConstructionJobData(FloorConstructionID()), setInCell: false);
			{
				foreach (JobComponent mRequiredComponent in mRequiredComponents)
				{
					mCurrentJob.RequiredComponents.Add(mRequiredComponent);
				}
				return;
			}
		}
		mCurrentJob = new BuildWallJob(mPosition, mData as BuildConstructionJobData, setInCell: false);
		foreach (JobComponent mRequiredComponent2 in mRequiredComponents)
		{
			mCurrentJob.RequiredComponents.Add(mRequiredComponent2);
		}
		(mCurrentJob as BuildWallJob).UpdatePriority();
		if (mClaimedBy != null)
		{
			mClaimedBy.CancelJob();
		}
	}

	public void AddComponents(List<JobComponent> components)
	{
		BuildConstructionJobData buildConstructionJobData = mCurrentJob.Data as BuildConstructionJobData;
		ConstructionDef constructionDef = GnomanEmpire.Instance.GameDefs.ConstructionDef(buildConstructionJobData.ConstructionID);
		foreach (JobComponent component in components)
		{
			mRequiredComponents.Add(component);
			ItemComponent[] components2 = constructionDef.Components;
			foreach (ItemComponent itemComponent in components2)
			{
				if (itemComponent.ItemID == component.ItemID)
				{
					mCurrentJob.RequiredComponents.Add(component);
					break;
				}
			}
		}
	}

	private string FloorConstructionID()
	{
		BuildConstructionJobData buildConstructionJobData = mData as BuildConstructionJobData;
		ConstructionSettings constructionSettings = GnomanEmpire.Instance.GameDefs.ConstructionSettings;
		return constructionSettings.GetMatchingFloor(buildConstructionJobData.ConstructionID);
	}

	public override void Claim(Character character)
	{
		mClaimedBy = character;
		mCurrentJob.Claim(character);
	}

	public override bool Progress(Character character, float dt)
	{
		if (mCurrentJob.Progress(character, dt))
		{
			if (mCurrentJob.Type == JobType.BuildFloor)
			{
				mCurrentJob.Complete(character);
				mCurrentJob.ClearClaimedComponents();
				CreateJob();
				return false;
			}
			return true;
		}
		return false;
	}

	public override void Complete(Character character)
	{
		base.Complete(character);
		mCurrentJob.Complete(character);
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 position)
	{
		mCurrentJob.Draw(spriteBatch, position);
		if (mCurrentJob.Type == JobType.BuildFloor)
		{
			DrawWall(spriteBatch, position);
		}
	}

	private void DrawWall(SpriteBatch spriteBatch, Vector3 position)
	{
		Camera camera = GnomanEmpire.Instance.Camera;
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		Vector2 pos = camera.MapIndexToScreenCoords(position);
		Color color = new Color(0.75f, 0.75f, 0f, 0.5f);
		if (base.Claimed)
		{
			color = new Color(0f, 0.75f, 0f, 0.5f);
		}
		else if (IsSuspended())
		{
			color = new Color(0.75f, 0f, 0f, 0.5f);
		}
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		ConstructionDef constructionDef = gameDefs.ConstructionDef(GetData().ConstructionID);
		SpriteDesc[] spriteIDs = constructionDef.SpriteIDs;
		foreach (SpriteDesc spriteDesc in spriteIDs)
		{
			entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.SpriteID), pos, color);
		}
	}

	public override void Suspend(bool suspend)
	{
		base.Suspend(suspend);
		mCurrentJob.Suspend(suspend);
	}

	public override void Cancel()
	{
		base.Cancel();
		mCurrentJob.Cancel();
	}

	public override void Clear()
	{
		base.Clear();
		mCurrentJob.Clear();
	}

	public override Item NextComponent()
	{
		return mCurrentJob.NextComponent();
	}

	public override bool AreComponentsGathered()
	{
		return mCurrentJob.AreComponentsGathered();
	}

	public override void ClearClaimedComponents()
	{
		base.ClearClaimedComponents();
		mCurrentJob.ClearClaimedComponents();
	}

	public override void ShowUI()
	{
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new ViewBuildJobUI(GnomanEmpire.Instance.GuiManager.Manager, mCurrentJob));
	}

	public override string JobName()
	{
		return mCurrentJob.JobName();
	}

	public override string JobActionName()
	{
		return mCurrentJob.JobActionName();
	}

	private BuildConstructionJobData GetData()
	{
		return base.Data as BuildConstructionJobData;
	}

	public override void UpdatePriority(bool ignoreNeighbors)
	{
		if (mCurrentJob.Type == JobType.BuildWall)
		{
			OrderedJob orderedJob = mCurrentJob as OrderedJob;
			orderedJob.UpdatePriority(ignoreNeighbors);
		}
	}
}
