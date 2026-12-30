using System.Collections.Generic;
using System.IO;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class BuildFloorStairsUpJob : Job
{
	private Job mCurrentJob;

	public override bool Adjacent => mCurrentJob.Adjacent;

	public override bool AdjacentComponents => mCurrentJob.AdjacentComponents;

	public BuildFloorStairsUpJob(Vector3 position, BuildConstructionJobData data)
		: base(JobType.BuildFloorStairsUp, position, adjacent: false, 3f, data)
	{
		mAttributeUsed = CharacterAttributeType.Focus;
		mAdjacentComponents = true;
		CreateJob();
	}

	public BuildFloorStairsUpJob(BinaryReader reader)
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
		mCurrentJob = new BuildStairsUpJob(mPosition, mData as BuildConstructionJobData, setInCell: false);
		foreach (JobComponent mRequiredComponent2 in mRequiredComponents)
		{
			mCurrentJob.RequiredComponents.Add(mRequiredComponent2);
		}
		if (mClaimedBy != null)
		{
			mClaimedBy.CancelJob();
		}
	}

	public void AddComponents(List<JobComponent> components)
	{
		foreach (JobComponent component in components)
		{
			mRequiredComponents.Add(component);
			mCurrentJob.RequiredComponents.Add(component);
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
			DrawStairs(spriteBatch, position);
		}
	}

	private void DrawStairs(SpriteBatch spriteBatch, Vector3 position)
	{
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		Vector2 pos = GnomanEmpire.Instance.Camera.MapIndexToScreenCoords(position);
		Color color = new Color(0.75f, 0.75f, 0f, 0.5f);
		if (base.Claimed)
		{
			color = new Color(0f, 0.75f, 0f, 0.5f);
		}
		else if (IsSuspended())
		{
			color = new Color(0.75f, 0f, 0f, 0.5f);
		}
		BuildConstructionJobData data = GetData();
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		ConstructionDef constructionDef = gameDefs.ConstructionDef(data.ConstructionID);
		SpriteDesc[] spriteIDs = constructionDef.SpriteIDs;
		foreach (SpriteDesc spriteDesc in spriteIDs)
		{
			string text = spriteDesc.SpriteID;
			if (constructionDef.Rotates)
			{
				text += GnomanEmpire.Instance.Camera.RotationSpriteSuffix(data.Orientation);
			}
			entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(text), pos, color);
		}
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

	public override bool CanReach(Character character)
	{
		return character.CanReach(Position, Adjacent);
	}

	public override bool PathTo(Character character)
	{
		return character.PathTo(Position, Adjacent);
	}

	public override bool AtSite(Vector3 position)
	{
		if (Adjacent)
		{
			return Pathfinder.IsAdjacent(position, Position);
		}
		return position == Position;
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
}
