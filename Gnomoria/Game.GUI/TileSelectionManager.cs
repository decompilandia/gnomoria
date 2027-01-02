using System;
using System.Collections.Generic;
using System.Linq;
using Game.GUI.Controls;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Game.GUI;

public class TileSelectionManager
{
	private Vector3 mSelectionClickPoint;

	private Vector3 mSelectionStartPos;

	private Vector3 mSelectionEndPos;

	private Vector3 mNextActionPos;

	private bool mSelecting;

	private bool mMultiselect;

	private bool mDragging;

	private bool mRotatable;

	private bool mSnapToGround;

	private bool mGroundSelect;

	private bool mAlwaysShowTile;

	private CameraOrientation mOrientation;

	private JobType mNextJob;

	private JobData mNextJobData;

	private string mNextConstructionID;

	private List<string> mMaterialIDsSelected;

	private MapCell mHoveredCell;

	private List<Vector3> mWaypoints;

	private bool mRightClickMenuWasVisible;

	private Vector2 mLeftClickPos;

	private Vector2 mRightClickPos;

	private Label mDimensionsLabel;

#if ANDROID
	private const float ClickSlop = 44f;
	private bool mTouchPointerDown;
	private bool mTouchHasPreview;
	private bool mTouchTapStarted;
	private uint mTouchActionCount;
	private float mTouchCountAge;

	public bool TouchHasPreview => mTouchHasPreview;
	public bool TouchRotatable => mRotatable;
	public bool TouchCanConfirm => mTouchHasPreview && !mTouchPointerDown && mTouchActionCount > 0;
	public Vector3 TouchSelectionStart => mMultiselect ? mSelectionStartPos : mSelectionClickPoint;
	public Vector3 TouchSelectionEnd => mMultiselect ? mSelectionEndPos : mSelectionClickPoint;
	public bool TouchAreaSelection => mMultiselect;
	public bool TouchPlacementValid => mTouchActionCount > 0;
	public string TouchStatus => !mTouchHasPreview ? (mNextJob == JobType.CreatePatrolRoute && mWaypoints.Count > 0
		? $"{mWaypoints.Count} waypoints | repeat one to finish" : mMultiselect ? "Drag to select an area" : "Touch and drag to position")
		: mMultiselect ? $"{(int)(mSelectionEndPos.X - mSelectionStartPos.X) + 1} x {(int)(mSelectionEndPos.Y - mSelectionStartPos.Y) + 1} tiles | {mTouchActionCount} eligible"
		: mTouchActionCount > 0 ? "Ready to confirm" : "Blocked here - choose another tile";
#else
	private const float ClickSlop = 3f;
#endif

	public bool AlwaysShowTile
	{
		get
		{
			return mAlwaysShowTile;
		}
		set
		{
			mAlwaysShowTile = value;
		}
	}

	public JobType NextJob => mNextJob;

	public bool RightClickMenuWasVisible
	{
		get
		{
			return mRightClickMenuWasVisible;
		}
		set
		{
			mRightClickMenuWasVisible = value;
		}
	}

	public bool HasFocus
	{
		get
		{
			if (mNextJob == JobType.Invalid)
			{
				return false;
			}
			InputManager inputManager = GnomanEmpire.Instance.InputManager;
			if (inputManager.IsDown(MouseButtons.Right))
			{
				return false;
			}
			if (inputManager.IsDown(MouseButtons.Left) && !mDragging)
			{
				return false;
			}
			return true;
		}
	}

	public TileSelectionManager()
	{
		mSelecting = false;
		mMultiselect = false;
		mDragging = false;
		mRotatable = false;
		mSnapToGround = false;
		mGroundSelect = false;
		mAlwaysShowTile = false;
		mOrientation = CameraOrientation.FrontLeft;
		mNextJob = JobType.Invalid;
		mNextConstructionID = "CONSTRUCTIONID_NONE";
		mWaypoints = new List<Vector3>();
		mLeftClickPos = new Vector2(0f, 0f);
		mRightClickPos = new Vector2(0f, 0f);
		mDimensionsLabel = new Label(GnomanEmpire.Instance.GuiManager.Manager);
		mDimensionsLabel.Init();
		mDimensionsLabel.Visible = false;
		mDimensionsLabel.Width = 100;
		GnomanEmpire.Instance.GuiManager.Add(mDimensionsLabel);
	}

	public void HandleInput(float dt)
	{
#if ANDROID
		HandleTouchInput(dt);
#else
		GuiManager guiManager = GnomanEmpire.Instance.GuiManager;
		InputManager inputManager = GnomanEmpire.Instance.InputManager;
		if (guiManager.MouseOver)
		{
			ClearHoveredCell();
			return;
		}
		if (mNextJob == JobType.Invalid)
		{
			if (inputManager.IsPressed(MouseButtons.Left))
			{
				mLeftClickPos = inputManager.MousePosition;
			}
			else if (inputManager.IsReleased(MouseButtons.Left))
			{
				if (!mRightClickMenuWasVisible && Math.Abs(mLeftClickPos.X - inputManager.MousePosition.X) <= ClickSlop && Math.Abs(mLeftClickPos.Y - inputManager.MousePosition.Y) <= ClickSlop)
				{
					Map map = GnomanEmpire.Instance.Map;
					Camera camera = GnomanEmpire.Instance.Camera;
					Vector3 cellPos = camera.PickCellToGround();
					CreateViewTileUI(map.GetCell(cellPos), cellPos);
				}
				mRightClickMenuWasVisible = false;
				ClearSelection();
			}
			CheckHoveredCell();
			return;
		}
		if (mNextJob == JobType.RemoveDesignation)
		{
			CheckHoveredCell();
		}
		else
		{
			ClearHoveredCell();
		}
		if (!mSelecting)
		{
			SetSelectionPoint();
		}
		else if (mDragging || mMultiselect)
		{
			Vector3 vector = PickCell();
			Map map = GnomanEmpire.Instance.Map;
			if (vector.X >= 0f && vector.Y >= 0f && vector.Z >= 0f && vector.X < (float)map.MapWidth && vector.Y < (float)map.mMapHeight && vector.Z < (float)map.mMapDepth)
			{
				if (vector.X <= mSelectionClickPoint.X)
				{
					mSelectionStartPos.X = vector.X;
				}
				if (vector.Y <= mSelectionClickPoint.Y)
				{
					mSelectionStartPos.Y = vector.Y;
				}
				if (vector.X >= mSelectionClickPoint.X)
				{
					mSelectionEndPos.X = vector.X;
				}
				if (vector.Y >= mSelectionClickPoint.Y)
				{
					mSelectionEndPos.Y = vector.Y;
				}
			}
		}
		if (mRotatable && inputManager.IsActionFired(KeyboardActions.RotateObject))
		{
			mOrientation = (CameraOrientation)((int)(mOrientation + 1) % 4);
		}
		if (inputManager.IsPressed(MouseButtons.Left))
		{
			mLeftClickPos = inputManager.MousePosition;
			if (mSelecting && !mDragging)
			{
				mNextActionPos = mSelectionStartPos;
				AddJobsFromSelection();
				return;
			}
			StartSelecting();
			if (!mMultiselect)
			{
				mDragging = false;
				mNextActionPos = mSelectionStartPos;
				AddJobsFromSelection();
			}
		}
		else if (inputManager.IsReleased(MouseButtons.Left))
		{
			if (mDragging)
			{
				Vector3 vector = PickCell();
				if (vector == mSelectionClickPoint)
				{
					mDragging = false;
					return;
				}
				mNextActionPos = mSelectionStartPos;
				AddJobsFromSelection();
			}
		}
		else if (inputManager.IsPressed(MouseButtons.Right))
		{
			mRightClickPos = inputManager.MousePosition;
		}
		else if (inputManager.IsReleased(MouseButtons.Right))
		{
			if (Math.Abs(mRightClickPos.X - inputManager.MousePosition.X) < ClickSlop && Math.Abs(mRightClickPos.Y - inputManager.MousePosition.Y) < ClickSlop)
			{
				if (mSelecting)
				{
					ClearSelection();
				}
				else
				{
					CancelCreatingJob();
				}
			}
		}
		else if (inputManager.IsPressed(Keys.Escape))
		{
			CancelCreatingJob();
		}
#endif
	}

#if ANDROID
	private void HandleTouchInput(float dt)
	{
		InputManager input = GnomanEmpire.Instance.InputManager;
		if (XnaInput.MouseHelper.MultiTouchActive || XnaInput.MouseHelper.WorldTouchCanceled)
		{
			// Navigation freezes the last valid world-space preview. The synthetic
			// release and the remaining finger must neither move nor confirm it.
			if (mTouchPointerDown)
			{
				mTouchPointerDown = false;
				mDragging = false;
				RefreshTouchCount();
			}
			mTouchTapStarted = false;
			ClearHoveredCell();
			return;
		}
		if (Mobile.MobileUI.Instance?.MapInputBlocked ?? false)
		{
			if (mTouchPointerDown) ClearSelection();
			mTouchTapStarted = false;
			ClearHoveredCell();
			return;
		}
		if (mNextJob == JobType.Invalid)
		{
			if (input.IsPressed(MouseButtons.Left))
			{
				mTouchTapStarted = true;
				mLeftClickPos = input.MousePosition;
			}
			if (input.IsReleased(MouseButtons.Left))
			{
				if (mTouchTapStarted && !mRightClickMenuWasVisible)
				{
					Vector3 pos = GnomanEmpire.Instance.Camera.PickCellToGround();
					if (!(Mobile.MobileUI.Instance?.TrySelectCharacter(input.MousePosition) ?? false))
						CreateViewTileUI(GnomanEmpire.Instance.Map.GetCell(pos), pos);
				}
				mTouchTapStarted = false;
				mRightClickMenuWasVisible = false;
			}
			return;
		}
		ClearHoveredCell();
		if (input.IsPressed(MouseButtons.Left))
		{
			ClearSelection();
			Vector3 point = PickCell();
			if (!GnomanEmpire.Instance.Map.InBounds(point)) return;
			mSelectionClickPoint = point;
			mSelectionStartPos = mSelectionEndPos = point;
			mSelecting = mMultiselect;
			mTouchHasPreview = mTouchPointerDown = true;
			GnomanEmpire.Instance.Camera.FollowTarget = null;
			RefreshTouchCount();
		}
		if (mTouchPointerDown)
		{
			Vector3 oldStart = mSelectionStartPos;
			Vector3 oldEnd = mSelectionEndPos;
			Vector3 point = PickCell();
			if (GnomanEmpire.Instance.Map.InBounds(point))
			{
				if (mMultiselect)
				{
					// Recompute both ends so reversing a drag also shrinks the rectangle.
					mSelectionStartPos = new Vector3(Math.Min(point.X, mSelectionClickPoint.X), Math.Min(point.Y, mSelectionClickPoint.Y), mSelectionClickPoint.Z);
					mSelectionEndPos = new Vector3(Math.Max(point.X, mSelectionClickPoint.X), Math.Max(point.Y, mSelectionClickPoint.Y), mSelectionClickPoint.Z);
				}
				else mSelectionStartPos = mSelectionEndPos = mSelectionClickPoint = point;
			}
			if (oldStart != mSelectionStartPos || oldEnd != mSelectionEndPos || (mTouchCountAge += dt) >= 0.25f
				|| input.IsReleased(MouseButtons.Left)) RefreshTouchCount();
			if (input.IsReleased(MouseButtons.Left) || input.IsUp(MouseButtons.Left)) mTouchPointerDown = false;
		}
		else if (mTouchHasPreview && (mTouchCountAge += dt) >= 0.25f) RefreshTouchCount();
	}

	private void RefreshTouchCount()
	{
		mTouchCountAge = 0f;
		mTouchActionCount = 0;
		if (!mTouchHasPreview) return;
		if (mNextJob == JobType.BuildWorkshop)
		{
			WorkshopDef def = GnomanEmpire.Instance.GameDefs.WorkshopDef(((BuildWorkshopJobData)mNextJobData).WorkshopID);
			Rectangle bounds = GnomanEmpire.Instance.Camera.GetRotatedRect(def.Bounds, mOrientation);
			for (int y = bounds.Left; y <= bounds.Right; y++)
				for (int x = bounds.Top; x <= bounds.Bottom; x++)
					if (!CanPerformAction(mSelectionClickPoint + new Vector3(x, y, 0))) return;
			mTouchActionCount = 1;
			return;
		}
		for (int y = (int)mSelectionStartPos.Y; y <= (int)mSelectionEndPos.Y; y++)
			for (int x = (int)mSelectionStartPos.X; x <= (int)mSelectionEndPos.X; x++)
			{
				Vector3 point = new Vector3(x, y, mSelectionStartPos.Z);
				if (mGroundSelect) point = FindGround(new Vector3(x, y, (int)GnomanEmpire.Instance.Camera.Level));
				if (CanPerformAction(point)) mTouchActionCount++;
			}
	}

	public void RotateTouchPreview()
	{
		if (!mRotatable) return;
		mOrientation = (CameraOrientation)((int)(mOrientation + 1) % 4);
		RefreshTouchCount();
	}

	public void ConfirmTouchSelection()
	{
		RefreshTouchCount();
		if (!TouchCanConfirm) return;
		mNextActionPos = mSelectionStartPos;
		AddJobsFromSelection();
		Mobile.MobileUI.Instance?.Toast(mNextJob == JobType.CreatePatrolRoute
			? mWaypoints.Count > 0 ? "Waypoint added; repeat a point to finish route" : "Patrol route created" : "Order confirmed");
	}

	public void CancelTouchTool() => CancelCreatingJob();
	public void ClearTouchPreview() => ClearSelection();

	public Vector3[] TouchPreviewCorners()
	{
		Vector3 start = TouchSelectionStart;
		Vector3 end = TouchSelectionEnd;
		if (mNextJob == JobType.BuildWorkshop)
		{
			WorkshopDef def = GnomanEmpire.Instance.GameDefs.WorkshopDef(((BuildWorkshopJobData)mNextJobData).WorkshopID);
			Rectangle bounds = GnomanEmpire.Instance.Camera.GetRotatedRect(def.Bounds, mOrientation);
			start += new Vector3(bounds.Top, bounds.Left, 0);
			end += new Vector3(bounds.Bottom, bounds.Right, 0);
		}
		return new[] { new Vector3(start.X - 0.5f, start.Y - 0.5f, start.Z),
			new Vector3(end.X + 0.5f, start.Y - 0.5f, start.Z),
			new Vector3(end.X + 0.5f, end.Y + 0.5f, start.Z),
			new Vector3(start.X - 0.5f, end.Y + 0.5f, start.Z) };
	}
#endif

	public bool AutoScrollWindow()
	{
#if ANDROID
		// Two fingers pan at any time; frozen previews must not cause edge scroll.
		return false;
#else
		bool flag = false;
		if (mDragging)
		{
			Vector3 vector = PickCell();
			flag = vector == mSelectionClickPoint;
		}
		return HasFocus && mSelecting && (!mDragging || !flag);
#endif
	}

	private void AddJobsFromSelection()
	{
		if (mNextJob == JobType.CreateStockpile)
		{
			Rectangle area = new Rectangle((int)mSelectionStartPos.X, (int)mSelectionStartPos.Y, (int)(mSelectionEndPos.X - mSelectionStartPos.X), (int)(mSelectionEndPos.Y - mSelectionStartPos.Y));
			GnomanEmpire.Instance.Fortress.StockManager.CreateStockpile(area, (int)mSelectionEndPos.Z);
			AddingJobsFinished();
			return;
		}
		if (mNextJob == JobType.CreateFarm)
		{
			Rectangle area = new Rectangle((int)mSelectionStartPos.X, (int)mSelectionStartPos.Y, (int)(mSelectionEndPos.X - mSelectionStartPos.X), (int)(mSelectionEndPos.Y - mSelectionStartPos.Y));
			GnomanEmpire.Instance.Fortress.FarmManager.CreateFarm(area, (int)mSelectionEndPos.Z);
			AddingJobsFinished();
			return;
		}
		if (mNextJob == JobType.CreateUndergroundFarm)
		{
			Rectangle area = new Rectangle((int)mSelectionStartPos.X, (int)mSelectionStartPos.Y, (int)(mSelectionEndPos.X - mSelectionStartPos.X), (int)(mSelectionEndPos.Y - mSelectionStartPos.Y));
			GnomanEmpire.Instance.Fortress.FarmManager.CreateUndergroundFarm(area, (int)mSelectionEndPos.Z);
			AddingJobsFinished();
			return;
		}
		if (mNextJob == JobType.CreatePasture)
		{
			Rectangle area = new Rectangle((int)mSelectionStartPos.X, (int)mSelectionStartPos.Y, (int)(mSelectionEndPos.X - mSelectionStartPos.X), (int)(mSelectionEndPos.Y - mSelectionStartPos.Y));
			GnomanEmpire.Instance.Fortress.PastureManager.CreatePasture(area, (int)mSelectionEndPos.Z);
			AddingJobsFinished();
			return;
		}
		if (mNextJob == JobType.CreateGrove)
		{
			Rectangle area = new Rectangle((int)mSelectionStartPos.X, (int)mSelectionStartPos.Y, (int)(mSelectionEndPos.X - mSelectionStartPos.X), (int)(mSelectionEndPos.Y - mSelectionStartPos.Y));
			GnomanEmpire.Instance.Fortress.GroveManager.CreateGrove(area, (int)mSelectionEndPos.Z);
			AddingJobsFinished();
			return;
		}
		if (mNextJob == JobType.CreatePersonalQuarters)
		{
			Rectangle area = new Rectangle((int)mSelectionStartPos.X, (int)mSelectionStartPos.Y, (int)(mSelectionEndPos.X - mSelectionStartPos.X), (int)(mSelectionEndPos.Y - mSelectionStartPos.Y));
			GnomanEmpire.Instance.Fortress.RoomManager.CreateRoom(RoomType.PersonalQuarters, area, (int)mSelectionEndPos.Z);
			AddingJobsFinished();
			return;
		}
		if (mNextJob == JobType.CreateDormitory)
		{
			Rectangle area = new Rectangle((int)mSelectionStartPos.X, (int)mSelectionStartPos.Y, (int)(mSelectionEndPos.X - mSelectionStartPos.X), (int)(mSelectionEndPos.Y - mSelectionStartPos.Y));
			GnomanEmpire.Instance.Fortress.RoomManager.CreateRoom(RoomType.Dormitory, area, (int)mSelectionEndPos.Z);
			AddingJobsFinished();
			return;
		}
		if (mNextJob == JobType.CreateDiningRoom)
		{
			Rectangle area = new Rectangle((int)mSelectionStartPos.X, (int)mSelectionStartPos.Y, (int)(mSelectionEndPos.X - mSelectionStartPos.X), (int)(mSelectionEndPos.Y - mSelectionStartPos.Y));
			GnomanEmpire.Instance.Fortress.RoomManager.CreateRoom(RoomType.DiningRoom, area, (int)mSelectionEndPos.Z);
			AddingJobsFinished();
			return;
		}
		if (mNextJob == JobType.CreateHospital)
		{
			Rectangle area = new Rectangle((int)mSelectionStartPos.X, (int)mSelectionStartPos.Y, (int)(mSelectionEndPos.X - mSelectionStartPos.X), (int)(mSelectionEndPos.Y - mSelectionStartPos.Y));
			GnomanEmpire.Instance.Fortress.RoomManager.CreateRoom(RoomType.Hospital, area, (int)mSelectionEndPos.Z);
			AddingJobsFinished();
			return;
		}
		if (mNextJob == JobType.CreateGuardArea)
		{
			Rectangle area = new Rectangle((int)mSelectionStartPos.X, (int)mSelectionStartPos.Y, (int)(mSelectionEndPos.X - mSelectionStartPos.X), (int)(mSelectionEndPos.Y - mSelectionStartPos.Y));
			GnomanEmpire.Instance.Fortress.Military.CreateGuardStation(area, (int)mSelectionEndPos.Z);
			AddingJobsFinished();
			return;
		}
		if (mNextJob == JobType.CreatePatrolRoute)
		{
			if (mWaypoints.Contains(mNextActionPos))
			{
				GnomanEmpire.Instance.Fortress.Military.CreatePatrolRoute(mWaypoints);
				AddingJobsFinished();
				mWaypoints.Clear();
			}
			else if (CanPerformAction(mNextActionPos))
			{
				mWaypoints.Add(mNextActionPos);
				ClearSelection();
			}
			return;
		}
		if (mNextJob == JobType.RemoveDesignation)
		{
			List<Designation> list = new List<Designation>();
			Map map = GnomanEmpire.Instance.Map;
			Rectangle area = new Rectangle((int)mSelectionStartPos.X, (int)mSelectionStartPos.Y, (int)(mSelectionEndPos.X - mSelectionStartPos.X), (int)(mSelectionEndPos.Y - mSelectionStartPos.Y));
			for (int i = area.Top; i <= area.Bottom; i++)
			{
				for (int j = area.Left; j <= area.Right; j++)
				{
					MapCell cell = map.GetCell((int)mSelectionEndPos.Z, i, j);
					if (cell.Designation != null && !list.Contains(cell.Designation))
					{
						list.Add(cell.Designation);
					}
				}
			}
			foreach (Designation item2 in list)
			{
				item2.RemoveArea(area);
			}
			AddingJobsFinished();
			return;
		}
		if (mNextJob == JobType.BuildWorkshop)
		{
			WorkshopDef workshopDef = GnomanEmpire.Instance.GameDefs.WorkshopDef((mNextJobData as BuildWorkshopJobData).WorkshopID);
			Rectangle rotatedRect = GnomanEmpire.Instance.Camera.GetRotatedRect(workshopDef.Bounds, mOrientation);
			for (int i = rotatedRect.Left; i <= rotatedRect.Right; i++)
			{
				for (int j = rotatedRect.Top; j <= rotatedRect.Bottom; j++)
				{
					if (!CanPerformAction(new Vector3(j, i, 0f) + mNextActionPos))
					{
						AddingJobsFinished();
						return;
					}
				}
			}
			AddNextJob(mNextActionPos);
			AddingJobsFinished();
			return;
		}
		if (mNextJob == JobType.DigHole || mNextJob == JobType.RemoveFloor || mNextJob == JobType.BuildWall)
		{
			Rectangle area = new Rectangle((int)mSelectionStartPos.X, (int)mSelectionStartPos.Y, (int)(mSelectionEndPos.X - mSelectionStartPos.X), (int)(mSelectionEndPos.Y - mSelectionStartPos.Y));
			if (mNextJob == JobType.BuildWall)
			{
				GnomanEmpire.Instance.Fortress.JobBoard.AddGroupJobs(area, (int)mSelectionEndPos.Z, JobType.BuildWallFloor, mNextConstructionID, mOrientation, CreateJobComponents());
			}
			else
			{
				GnomanEmpire.Instance.Fortress.JobBoard.AddGroupJobs(area, (int)mSelectionEndPos.Z, mNextJob);
			}
			AddingJobsFinished();
			return;
		}
		if (mNextJob == JobType.CancelJob)
		{
			Rectangle area = new Rectangle((int)mSelectionStartPos.X, (int)mSelectionStartPos.Y, (int)(mSelectionEndPos.X - mSelectionStartPos.X), (int)(mSelectionEndPos.Y - mSelectionStartPos.Y));
			for (int i = area.Top; i <= area.Bottom; i++)
			{
				for (int j = area.Left; j <= area.Right; j++)
				{
					Vector3 pos = new Vector3(j, i, mSelectionEndPos.Z);
					if (CanPerformAction(pos))
					{
						MapCell cell = GnomanEmpire.Instance.Map.GetCell(pos);
						cell.ProposedJob.RemoveJob();
					}
				}
			}
			AddingJobsFinished();
			return;
		}
		if (mNextJob == JobType.Hide)
		{
			Map map = GnomanEmpire.Instance.Map;
			Rectangle area = new Rectangle((int)mSelectionStartPos.X, (int)mSelectionStartPos.Y, (int)(mSelectionEndPos.X - mSelectionStartPos.X), (int)(mSelectionEndPos.Y - mSelectionStartPos.Y));
			for (int i = area.Top; i <= area.Bottom; i++)
			{
				for (int j = area.Left; j <= area.Right; j++)
				{
					Vector3 pos = new Vector3(j, i, mSelectionEndPos.Z);
					if (CanPerformAction(pos))
					{
						MapCell cell = GnomanEmpire.Instance.Map.GetCell(pos);
						cell.IsVisible = false;
					}
				}
			}
			AddingJobsFinished();
			return;
		}
		if (mNextJob == JobType.SuspendJob)
		{
			Rectangle area = new Rectangle((int)mSelectionStartPos.X, (int)mSelectionStartPos.Y, (int)(mSelectionEndPos.X - mSelectionStartPos.X), (int)(mSelectionEndPos.Y - mSelectionStartPos.Y));
			for (int i = area.Top; i <= area.Bottom; i++)
			{
				for (int j = area.Left; j <= area.Right; j++)
				{
					Vector3 pos = new Vector3(j, i, mSelectionEndPos.Z);
					if (!CanPerformAction(pos))
					{
						continue;
					}
					MapCell cell = GnomanEmpire.Instance.Map.GetCell(pos);
					if (cell.ProposedJob != null)
					{
						cell.ProposedJob.Suspend(suspend: true);
					}
					if (cell.HasDesignation())
					{
						if (cell.Designation is Farm)
						{
							(cell.Designation as Farm).Suspended = true;
						}
						else if (cell.Designation is Grove)
						{
							(cell.Designation as Grove).Suspended = true;
						}
						else if (cell.Designation is Pasture)
						{
							(cell.Designation as Pasture).Suspended = true;
						}
						else if (cell.Designation is Stockpile)
						{
							(cell.Designation as Stockpile).Suspended = true;
						}
					}
					else if (cell.EmbeddedWall is Workshop)
					{
						(cell.EmbeddedWall as Workshop).Suspended = true;
					}
				}
			}
			AddingJobsFinished();
			return;
		}
		if (mNextJob == JobType.ResumeJob)
		{
			Map map = GnomanEmpire.Instance.Map;
			Rectangle area = new Rectangle((int)mSelectionStartPos.X, (int)mSelectionStartPos.Y, (int)(mSelectionEndPos.X - mSelectionStartPos.X), (int)(mSelectionEndPos.Y - mSelectionStartPos.Y));
			for (int i = area.Top; i <= area.Bottom; i++)
			{
				for (int j = area.Left; j <= area.Right; j++)
				{
					Vector3 pos = new Vector3(j, i, mSelectionEndPos.Z);
					if (!CanPerformAction(pos))
					{
						continue;
					}
					MapCell cell = map.GetCell(pos);
					if (cell.ProposedJob != null)
					{
						cell.ProposedJob.Suspend(suspend: false);
					}
					if (cell.HasDesignation())
					{
						if (cell.Designation is Farm)
						{
							(cell.Designation as Farm).Suspended = false;
						}
						else if (cell.Designation is Grove)
						{
							(cell.Designation as Grove).Suspended = false;
						}
						else if (cell.Designation is Pasture)
						{
							(cell.Designation as Pasture).Suspended = false;
						}
						else if (cell.Designation is Stockpile)
						{
							(cell.Designation as Stockpile).Suspended = false;
						}
					}
					else if (cell.EmbeddedWall is Workshop)
					{
						(cell.EmbeddedWall as Workshop).Suspended = false;
					}
				}
			}
			AddingJobsFinished();
			return;
		}
		if (mNextJob == JobType.SpawnLiquid)
		{
			Map map = GnomanEmpire.Instance.Map;
			Rectangle area = new Rectangle((int)mSelectionStartPos.X, (int)mSelectionStartPos.Y, (int)(mSelectionEndPos.X - mSelectionStartPos.X), (int)(mSelectionEndPos.Y - mSelectionStartPos.Y));
			for (int i = area.Top; i <= area.Bottom; i++)
			{
				for (int j = area.Left; j <= area.Right; j++)
				{
					Vector3 pos = new Vector3(j, i, mSelectionEndPos.Z);
					if (CanPerformAction(pos))
					{
						Liquid gameEnt = new Liquid(pos, mMaterialIDsSelected[0], 1f, Vector3.Zero, infinite: false);
						GnomanEmpire.Instance.EntityManager.SpawnEntity(gameEnt);
					}
				}
			}
			AddingJobsFinished();
			return;
		}
		if (mNextJob == JobType.RemoveLiquid)
		{
			Map map = GnomanEmpire.Instance.Map;
			GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
			Rectangle area = new Rectangle((int)mSelectionStartPos.X, (int)mSelectionStartPos.Y, (int)(mSelectionEndPos.X - mSelectionStartPos.X), (int)(mSelectionEndPos.Y - mSelectionStartPos.Y));
			for (int i = area.Top; i <= area.Bottom; i++)
			{
				for (int j = area.Left; j <= area.Right; j++)
				{
					Vector3 pos = new Vector3(j, i, mSelectionEndPos.Z);
					if (CanPerformAction(pos))
					{
						MapCell cell = map.GetCell(pos);
						cell.Liquid.ActivateNeighbours();
						entityManager.DeleteEntity(cell.Liquid);
					}
				}
			}
			AddingJobsFinished();
			return;
		}
		if (mNextJob == JobType.RemoveItems)
		{
			Map map = GnomanEmpire.Instance.Map;
			GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
			Rectangle area = new Rectangle((int)mSelectionStartPos.X, (int)mSelectionStartPos.Y, (int)(mSelectionEndPos.X - mSelectionStartPos.X), (int)(mSelectionEndPos.Y - mSelectionStartPos.Y));
			for (int i = area.Top; i <= area.Bottom; i++)
			{
				for (int j = area.Left; j <= area.Right; j++)
				{
					Vector3 pos = new Vector3(j, i, mSelectionEndPos.Z);
					if (!CanPerformAction(pos))
					{
						continue;
					}
					MapCell cell = map.GetCell(pos);
					foreach (GameEntity @object in cell.Objects)
					{
						if (@object is Item item)
						{
							item.Destroy();
						}
					}
				}
			}
			AddingJobsFinished();
			return;
		}
		Camera camera = GnomanEmpire.Instance.Camera;
		InputManager inputManager = GnomanEmpire.Instance.InputManager;
		for (int k = (int)mNextActionPos.Z; (float)k <= mSelectionEndPos.Z; k++)
		{
			for (int i = (int)mNextActionPos.Y; (float)i <= mSelectionEndPos.Y; i++)
			{
				for (int j = (int)mNextActionPos.X; (float)j <= mSelectionEndPos.X; j++)
				{
					Vector3 pos = new Vector3(j, i, k);
					if (mGroundSelect && !inputManager.IsDown(Keys.LeftShift) && !inputManager.IsDown(Keys.RightShift))
					{
						pos.Z = (int)camera.Level;
						pos = FindGround(pos);
					}
					if (!AddNextJob(pos))
					{
						AddingJobsFinished();
						return;
					}
				}
			}
		}
		AddingJobsFinished();
	}

	private bool AddNextJob(Vector3 pos)
	{
		if (!CanPerformAction(pos))
		{
			return true;
		}
		List<JobComponent> list = CreateJobComponents();
		Map map = GnomanEmpire.Instance.Map;
		switch (mNextJob)
		{
		case JobType.Mine:
			GnomanEmpire.Instance.Fortress.JobBoard.AddJob(new MineJob(pos));
			break;
		case JobType.MineStairsUp:
		{
			MapCell cell = map.GetCell(pos);
			GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
			GnomanEmpire.Instance.Fortress.JobBoard.AddJob(new MineStairsUp(pos, new BuildConstructionJobData(gameDefs.TerrainSettings.MaterialToStairID(gameDefs.MaterialFromIndex(cell.Wall)), mOrientation)));
			break;
		}
		case JobType.MineRampUp:
			GnomanEmpire.Instance.Fortress.JobBoard.AddJob(new MineRampUp(pos));
			break;
		case JobType.DigHole:
			GnomanEmpire.Instance.Fortress.JobBoard.AddJob(new DigFloorJob(pos));
			break;
		case JobType.DigRampDown:
			GnomanEmpire.Instance.Fortress.JobBoard.AddJob(new DigRampDownJob(pos));
			break;
		case JobType.DigStairsDown:
		{
			GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
			MapCell cell2 = map.GetCell((int)pos.Z + 1, (int)pos.Y, (int)pos.X);
			GnomanEmpire.Instance.Fortress.JobBoard.AddJob(new DigStairsDown(pos, new BuildConstructionJobData(gameDefs.TerrainSettings.MaterialToStairID(gameDefs.MaterialFromIndex(cell2.Wall)), mOrientation)));
			break;
		}
		case JobType.RemoveFloor:
			GnomanEmpire.Instance.Fortress.JobBoard.AddJob(new RemoveFloorJob(pos));
			break;
		case JobType.RemoveRamp:
			GnomanEmpire.Instance.Fortress.JobBoard.AddJob(new FlattenJob(pos));
			break;
		case JobType.FellTree:
			GnomanEmpire.Instance.Fortress.JobBoard.AddJob(new FellTreeJob(pos));
			break;
		case JobType.CutClipping:
			GnomanEmpire.Instance.Fortress.JobBoard.AddJob(new TakeClippingJob(pos));
			break;
		case JobType.PlantTree:
		{
			if (list == null || list.Count <= 0)
			{
				break;
			}
			PlantTreeJob plantTreeJob = new PlantTreeJob(pos);
			foreach (JobComponent item in list)
			{
				plantTreeJob.RequiredComponents.Add(item);
			}
			GnomanEmpire.Instance.Fortress.JobBoard.AddJob(plantTreeJob);
			break;
		}
		case JobType.Forage:
			GnomanEmpire.Instance.Fortress.JobBoard.AddJob(new ForageJob(pos));
			break;
		case JobType.BuildWall:
			if (list != null && list.Count > 0)
			{
				mNextJobData = new BuildConstructionJobData(mNextConstructionID, mOrientation);
				BuildWallFloorJob buildWallFloorJob = new BuildWallFloorJob(pos, mNextJobData as BuildConstructionJobData);
				buildWallFloorJob.AddComponents(list);
				GnomanEmpire.Instance.Fortress.JobBoard.AddJob(buildWallFloorJob);
			}
			break;
		case JobType.ReplaceWall:
		{
			if (list == null || list.Count <= 0)
			{
				break;
			}
			mNextJobData = new BuildConstructionJobData(mNextConstructionID, mOrientation);
			ReplaceWallJob replaceWallJob = new ReplaceWallJob(pos, mNextJobData as BuildConstructionJobData);
			foreach (JobComponent item2 in list)
			{
				replaceWallJob.RequiredComponents.Add(item2);
			}
			GnomanEmpire.Instance.Fortress.JobBoard.AddJob(replaceWallJob);
			break;
		}
		case JobType.FillHole:
		{
			if (list == null || list.Count <= 0)
			{
				break;
			}
			mNextJobData = new BuildConstructionJobData(mNextConstructionID, mOrientation);
			FillHoleJob fillHoleJob = new FillHoleJob(pos, mNextJobData as BuildConstructionJobData);
			foreach (JobComponent item3 in list)
			{
				fillHoleJob.RequiredComponents.Add(item3);
			}
			GnomanEmpire.Instance.Fortress.JobBoard.AddJob(fillHoleJob);
			break;
		}
		case JobType.BuildFloor:
		{
			if (list == null || list.Count <= 0)
			{
				break;
			}
			mNextJobData = new BuildConstructionJobData(mNextConstructionID, mOrientation);
			BuildFloorJob buildFloorJob = new BuildFloorJob(pos, mNextJobData as BuildConstructionJobData);
			foreach (JobComponent item4 in list)
			{
				buildFloorJob.RequiredComponents.Add(item4);
			}
			GnomanEmpire.Instance.Fortress.JobBoard.AddJob(buildFloorJob);
			break;
		}
		case JobType.ReplaceFloor:
		{
			if (list == null || list.Count <= 0)
			{
				break;
			}
			mNextJobData = new BuildConstructionJobData(mNextConstructionID, mOrientation);
			ReplaceFloorJob replaceFloorJob = new ReplaceFloorJob(pos, mNextJobData as BuildConstructionJobData);
			foreach (JobComponent item5 in list)
			{
				replaceFloorJob.RequiredComponents.Add(item5);
			}
			GnomanEmpire.Instance.Fortress.JobBoard.AddJob(replaceFloorJob);
			break;
		}
		case JobType.BuildStairsUp:
		case JobType.BuildInclineUp:
			if (list != null && list.Count > 0)
			{
				mNextJobData = new BuildConstructionJobData(mNextConstructionID, mOrientation);
				BuildFloorStairsUpJob buildFloorStairsUpJob = new BuildFloorStairsUpJob(pos, mNextJobData as BuildConstructionJobData);
				buildFloorStairsUpJob.AddComponents(list);
				GnomanEmpire.Instance.Fortress.JobBoard.AddJob(buildFloorStairsUpJob);
			}
			break;
		case JobType.BuildStairsDown:
		case JobType.BuildInclineDown:
		{
			if (list == null || list.Count <= 0)
			{
				break;
			}
			mNextJobData = new BuildConstructionJobData(mNextConstructionID, mOrientation);
			BuildStairsDownJob buildStairsDownJob = new BuildStairsDownJob(pos, mNextJobData as BuildConstructionJobData);
			foreach (JobComponent item6 in list)
			{
				buildStairsDownJob.RequiredComponents.Add(item6);
			}
			GnomanEmpire.Instance.Fortress.JobBoard.AddJob(buildStairsDownJob);
			break;
		}
		case JobType.BuildScaffolding:
		{
			if (list == null || list.Count <= 0)
			{
				break;
			}
			mNextJobData = new BuildConstructionJobData(mNextConstructionID, mOrientation);
			BuildScaffoldingJob buildScaffoldingJob = new BuildScaffoldingJob(pos, mNextJobData as BuildConstructionJobData);
			foreach (JobComponent item7 in list)
			{
				buildScaffoldingJob.RequiredComponents.Add(item7);
			}
			GnomanEmpire.Instance.Fortress.JobBoard.AddJob(buildScaffoldingJob);
			break;
		}
		case JobType.BuildRampUp:
		{
			if (list == null || list.Count <= 0)
			{
				break;
			}
			mNextJobData = new BuildConstructionJobData(mNextConstructionID, mOrientation);
			BuildRampUpJob buildRampUpJob = new BuildRampUpJob(pos, mNextJobData as BuildConstructionJobData);
			foreach (JobComponent item8 in list)
			{
				buildRampUpJob.RequiredComponents.Add(item8);
			}
			GnomanEmpire.Instance.Fortress.JobBoard.AddJob(buildRampUpJob);
			break;
		}
		case JobType.BuildRampDown:
		{
			if (list == null || list.Count <= 0)
			{
				break;
			}
			mNextJobData = new BuildConstructionJobData(mNextConstructionID, mOrientation);
			BuildRampDownJob buildRampDownJob = new BuildRampDownJob(pos, mNextJobData as BuildConstructionJobData);
			foreach (JobComponent item9 in list)
			{
				buildRampDownJob.RequiredComponents.Add(item9);
			}
			GnomanEmpire.Instance.Fortress.JobBoard.AddJob(buildRampDownJob);
			break;
		}
		case JobType.BuildDoor:
		{
			if (list == null || list.Count <= 0)
			{
				break;
			}
			BuildDoorJob buildDoorJob = new BuildDoorJob(pos, mNextConstructionID);
			foreach (JobComponent item10 in list)
			{
				buildDoorJob.RequiredComponents.Add(item10);
			}
			GnomanEmpire.Instance.Fortress.JobBoard.AddJob(buildDoorJob);
			break;
		}
		case JobType.BuildTrough:
		{
			if (list == null || list.Count <= 0)
			{
				break;
			}
			mNextJobData = new BuildConstructionJobData(mNextConstructionID, mOrientation);
			BuildTroughJob buildTroughJob = new BuildTroughJob(pos, mNextJobData as BuildConstructionJobData);
			foreach (JobComponent item11 in list)
			{
				buildTroughJob.RequiredComponents.Add(item11);
			}
			GnomanEmpire.Instance.Fortress.JobBoard.AddJob(buildTroughJob);
			break;
		}
		case JobType.BuildWell:
		{
			if (list == null || list.Count <= 0)
			{
				break;
			}
			mNextJobData = new BuildConstructionJobData(mNextConstructionID, mOrientation);
			BuildWellJob buildWellJob = new BuildWellJob(pos, mNextJobData as BuildConstructionJobData);
			foreach (JobComponent item12 in list)
			{
				buildWellJob.RequiredComponents.Add(item12);
			}
			GnomanEmpire.Instance.Fortress.JobBoard.AddJob(buildWellJob);
			break;
		}
		case JobType.BuildConstruction:
		{
			if (list == null || list.Count <= 0)
			{
				break;
			}
			mNextJobData = new BuildConstructionJobData(mNextConstructionID, mOrientation);
			BuildConstructionJob buildConstructionJob = new BuildConstructionJob(pos, mNextJobData as BuildConstructionJobData);
			foreach (JobComponent item13 in list)
			{
				buildConstructionJob.RequiredComponents.Add(item13);
			}
			GnomanEmpire.Instance.Fortress.JobBoard.AddJob(buildConstructionJob);
			break;
		}
		case JobType.BuildContainer:
		{
			if (list == null || list.Count <= 0)
			{
				break;
			}
			mNextJobData = new BuildConstructionJobData(mNextConstructionID, mOrientation);
			BuildConstructionJob buildConstructionJob = new BuildConstructionJob(pos, mNextJobData as BuildConstructionJobData);
			foreach (JobComponent item14 in list)
			{
				buildConstructionJob.RequiredComponents.Add(item14);
			}
			GnomanEmpire.Instance.Fortress.JobBoard.AddJob(buildConstructionJob);
			break;
		}
		case JobType.BuildMechanism:
		{
			if (list == null || list.Count <= 0)
			{
				break;
			}
			mNextJobData = new BuildMechanismJobData((mNextJobData as BuildMechanismJobData).MechanismID, mOrientation);
			BuildMechanismJob buildMechanismJob = new BuildMechanismJob(pos, mNextJobData as BuildMechanismJobData);
			foreach (JobComponent item15 in list)
			{
				buildMechanismJob.RequiredComponents.Add(item15);
			}
			GnomanEmpire.Instance.Fortress.JobBoard.AddJob(buildMechanismJob);
			break;
		}
		case JobType.Deconstruct:
		{
			MapCell cell = map.GetCell(pos);
			if (cell.EmbeddedWall is Workshop)
			{
				if (cell.EmbeddedWall.Position == pos || cell.ProposedJob == null)
				{
					GnomanEmpire.Instance.Fortress.JobBoard.AddJob(new DeconstructJob(cell.EmbeddedWall.Position));
				}
			}
			else
			{
				GnomanEmpire.Instance.Fortress.JobBoard.AddJob(new DeconstructJob(pos));
			}
			break;
		}
		case JobType.BuildWorkshop:
		{
			if (list == null || list.Count <= 0)
			{
				break;
			}
			BuildWorkshopJobData buildWorkshopJobData = mNextJobData as BuildWorkshopJobData;
			BuildWorkshopJob buildWorkshopJob = new BuildWorkshopJob(pos, new BuildWorkshopJobData(buildWorkshopJobData.WorkshopID, mOrientation));
			foreach (JobComponent item16 in list)
			{
				buildWorkshopJob.RequiredComponents.Add(item16);
			}
			GnomanEmpire.Instance.Fortress.JobBoard.AddJob(buildWorkshopJob);
			break;
		}
		case JobType.AttackOrder:
			GnomanEmpire.Instance.Fortress.JobBoard.AddJob(new AttackOrder(pos));
			break;
		case JobType.CleanFloor:
			GnomanEmpire.Instance.Fortress.JobBoard.AddJob(new ClearTileJob(pos));
			break;
		}
		return true;
	}

	private void AddingJobsFinished()
	{
		if (mDragging)
		{
			CancelCreatingJob();
		}
		else
		{
			ClearSelection();
		}
	}

	public void ClearOrCancel()
	{
#if ANDROID
		if (mTouchHasPreview)
#else
		if (mSelecting)
#endif
		{
			ClearSelection();
		}
		else
		{
			CancelCreatingJob();
		}
	}

	private void ClearSelection()
	{
		mDragging = false;
		mSelecting = false;
#if ANDROID
		mTouchPointerDown = false;
		mTouchHasPreview = false;
		mTouchActionCount = 0;
#endif
	}

	private void CancelCreatingJob()
	{
		ClearSelection();
		mDragging = false;
		mSelecting = false;
		mMultiselect = false;
		mRotatable = false;
		mSnapToGround = false;
		mGroundSelect = false;
		mNextJob = JobType.Invalid;
		mWaypoints.Clear();
		mNextConstructionID = "CONSTRUCTIONID_NONE";
		mMaterialIDsSelected = null;
	}

	private Vector3 PickCell()
	{
		InputManager inputManager = GnomanEmpire.Instance.InputManager;
		Camera camera = GnomanEmpire.Instance.Camera;
		Vector2 mousePosition = inputManager.MousePosition;
		Vector3 result = new Vector3(camera.ScreenCoordsToIsoMapIndex(new Vector2(mousePosition.X, mousePosition.Y)), (int)camera.Level);
		if (mSnapToGround || inputManager.IsDown(Keys.LeftShift))
		{
			return camera.PickCellToGround(PickCellFloor(), CheckGroundWhenPicking());
		}
		return result;
	}

	private bool PickCellFloor()
	{
		return mNextJob != JobType.Mine && mNextJob != JobType.MineStairsUp && mNextJob != JobType.MineRampUp;
	}

	private bool CheckGroundWhenPicking()
	{
		return mNextJob == JobType.DigHole || mNextJob == JobType.DigRampDown || mNextJob == JobType.DigStairsDown;
	}

	private void SetSelectionPoint()
	{
		Vector3 vector = PickCell();
		Map map = GnomanEmpire.Instance.Map;
		if (vector.X >= 0f && vector.Y >= 0f && vector.Z >= 0f && vector.X < (float)map.MapWidth && vector.Y < (float)map.mMapHeight && vector.Z < (float)map.mMapDepth)
		{
			mSelectionClickPoint = vector;
		}
	}

	private void StartSelecting()
	{
		mSelectionStartPos = new Vector3(mSelectionClickPoint.X, mSelectionClickPoint.Y, mSelectionClickPoint.Z);
		mSelectionEndPos = new Vector3(mSelectionClickPoint.X, mSelectionClickPoint.Y, mSelectionClickPoint.Z);
		mSelecting = true;
	}

	public void Draw(SpriteBatch spriteBatch)
	{
		GnomanEmpire.Instance.IsMouseVisible = true;
		mDimensionsLabel.Visible = false;
#if ANDROID
		if ((!mTouchHasPreview && (mNextJob != JobType.CreatePatrolRoute || mWaypoints.Count == 0)) || (Mobile.MobileUI.Instance?.MapInputBlocked ?? false)) return;
#endif
		if ((!mAlwaysShowTile && mNextJob == JobType.Invalid) || GnomanEmpire.Instance.GuiManager.HUD.ActiveWindow != null
#if !ANDROID
			|| GnomanEmpire.Instance.GuiManager.MouseOver
#endif
			)
		{
			return;
		}
		GnomanEmpire.Instance.IsMouseVisible = !GnomanEmpire.Instance.Settings.HideMouseCursorWhileSelecting;
		TileSet tileSet = GnomanEmpire.Instance.Map.TileSet;
		SpriteDesc[] array = JobSprite();
		Vector3 vector = ((mNextJob == JobType.Invalid) ? GnomanEmpire.Instance.Camera.PickCellToGround() : new Vector3(mSelectionClickPoint.X, mSelectionClickPoint.Y, mSelectionClickPoint.Z));
		Camera camera = GnomanEmpire.Instance.Camera;
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		Map map = GnomanEmpire.Instance.Map;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		if (!mSelecting)
		{
			Color color = SelectionColor(new Vector3(mSelectionClickPoint.X, mSelectionClickPoint.Y, mSelectionClickPoint.Z));
			Vector2 pos = camera.MapIndexToScreenCoords(vector);
			SpriteDesc[] array2;
			if (mNextJob == JobType.BuildWorkshop)
			{
				WorkshopDef workshopDef = gameDefs.WorkshopDef((mNextJobData as BuildWorkshopJobData).WorkshopID);
				Rectangle rotatedRect = GnomanEmpire.Instance.Camera.GetRotatedRect(workshopDef.Bounds, mOrientation);
				List<MapPos> list = new List<MapPos>();
				for (int i = rotatedRect.Left; i <= rotatedRect.Right; i++)
				{
					for (int j = rotatedRect.Top; j <= rotatedRect.Bottom; j++)
					{
						list.Add(new MapPos(new Vector3(j, i, 0f) + mSelectionClickPoint, map.mMapWidth, map.mMapHeight));
					}
				}
				IOrderedEnumerable<MapPos> orderedEnumerable = list.OrderBy((MapPos m) => m.mRank);
				{
					foreach (MapPos item in orderedEnumerable)
					{
						Vector2 vector2 = camera.RotateMapVector(new Vector2(item.mPosition.X - mSelectionClickPoint.X, item.mPosition.Y - mSelectionClickPoint.Y), mOrientation);
						Vector2 vector3 = camera.MapIndexToScreenCoords(item.mPosition);
						DrawBottomUp(spriteBatch, item.mPosition);
						array2 = array;
						foreach (SpriteDesc spriteDesc in array2)
						{
							entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.SpriteID), vector3, SelectionColor(item.mPosition));
						}
						WorkshopTile[] tiles = workshopDef.Tiles;
						foreach (WorkshopTile workshopTile in tiles)
						{
							if (!(workshopTile.Position == vector2))
							{
								continue;
							}
							WorkshopTilePart[] tileParts = workshopTile.TileParts;
							foreach (WorkshopTilePart workshopTilePart in tileParts)
							{
								string text = workshopTilePart.SpriteID;
								if (workshopTilePart.Orientation != CameraOrientation.Count)
								{
									text += GnomanEmpire.Instance.Camera.RotationSpriteSuffix((int)mOrientation + (int)workshopTilePart.Orientation);
								}
								entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(text), vector3 + workshopTilePart.Offset, SelectionColor(item.mPosition));
							}
							break;
						}
					}
					return;
				}
			}
			if (mNextJob == JobType.CreatePatrolRoute)
			{
				array2 = array;
				foreach (SpriteDesc spriteDesc in array2)
				{
					entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.SpriteID), pos, color);
				}
				Color color2 = new Color(0f, 0.75f, 0f, 0.5f);
				{
					foreach (Vector3 mWaypoint in mWaypoints)
					{
						array2 = array;
						foreach (SpriteDesc spriteDesc in array2)
						{
							entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.SpriteID), camera.MapIndexToScreenCoords(mWaypoint), color2);
						}
					}
					return;
				}
			}
			SpriteDesc[] value;
			MapCell cell2;
			if (mNextJob == JobType.BuildStairsDown || mNextJob == JobType.DigStairsDown || mNextJob == JobType.BuildInclineDown)
			{
				Vector3 pos2 = new Vector3(vector.X, vector.Y, vector.Z + 1f);
				MapCell cell = map.GetCell(pos2);
				if (cell == null) return;
				string text2 = gameDefs.TerrainSettings.MaterialToStairID(gameDefs.MaterialFromIndex(cell.Wall));
				SpriteDesc[] array3 = null;
				if (mNextJob == JobType.BuildInclineDown || mNextJob == JobType.BuildStairsDown)
				{
					array3 = gameDefs.ConstructionDef(mNextConstructionID).SpriteIDs;
				}
				else if (text2 != null)
				{
					array3 = gameDefs.ConstructionDef(text2).SpriteIDs;
				}
				Vector2 pos3 = camera.MapIndexToScreenCoords(pos2);
				if (array3 != null)
				{
					array2 = array3;
					foreach (SpriteDesc spriteDesc in array2)
					{
						string spriteID = spriteDesc.SpriteID;
						spriteID += camera.RotationSpriteSuffix(mOrientation);
						entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteID), pos3, color);
					}
				}
				cell2 = GnomanEmpire.Instance.Map.GetCell(vector);
				if (mNextJob == JobType.DigStairsDown && cell2.HasNaturalWall())
				{
					JobSetting jobSetting = gameDefs.JobSettings.GetJobSetting(mNextJob);
					if (jobSetting != null && jobSetting.StateSprites.TryGetValue("Wall", out value))
					{
						array2 = value;
						foreach (SpriteDesc spriteDesc in array2)
						{
							entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.SpriteID), pos, color);
						}
					}
				}
				else
				{
					array2 = array;
					foreach (SpriteDesc spriteDesc in array2)
					{
						entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.SpriteID), pos, color);
					}
				}
				return;
			}
			if (mNextJob == JobType.DigRampDown)
			{
				cell2 = GnomanEmpire.Instance.Map.GetCell(vector);
				if (cell2.HasNaturalWall())
				{
					JobSetting jobSetting = gameDefs.JobSettings.GetJobSetting(mNextJob);
					if (jobSetting != null && jobSetting.StateSprites.TryGetValue("Wall", out value))
					{
						array2 = value;
						foreach (SpriteDesc spriteDesc in array2)
						{
							entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.SpriteID), pos, color);
						}
					}
				}
				else
				{
					array2 = array;
					foreach (SpriteDesc spriteDesc in array2)
					{
						entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.SpriteID), pos, color);
					}
				}
				return;
			}
			if (mNextJob == JobType.BuildWell)
			{
				DrawBottomUp(spriteBatch, vector);
				array2 = array;
				foreach (SpriteDesc spriteDesc in array2)
				{
					entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.SpriteID), pos, color);
				}
				return;
			}
			if (mNextJob == JobType.BuildConstruction || mNextJob == JobType.BuildMechanism || mNextJob == JobType.BuildContainer || mNextJob == JobType.BuildTrough)
			{
				ConstructionDef constructionDef = null;
				bool flag = false;
				if (mNextJob == JobType.BuildConstruction || mNextJob == JobType.BuildContainer || mNextJob == JobType.BuildTrough)
				{
					BuildConstructionJobData buildConstructionJobData = mNextJobData as BuildConstructionJobData;
					constructionDef = gameDefs.ConstructionDef(buildConstructionJobData.ConstructionID);
				}
				else
				{
					BuildMechanismJobData buildMechanismJobData = mNextJobData as BuildMechanismJobData;
					MechanismDef mechanismDef = gameDefs.MechanismDef(buildMechanismJobData.MechanismID);
					constructionDef = gameDefs.ConstructionDef(mechanismDef.ConstructionID);
				}
				DrawBottomUp(spriteBatch, vector);
				array2 = constructionDef.SpriteIDs;
				foreach (SpriteDesc spriteDesc in array2)
				{
					string text3 = spriteDesc.SpriteID;
					if (mRotatable || flag)
					{
						text3 += camera.RotationSpriteSuffix(mOrientation);
					}
					entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(text3), pos, color);
				}
				return;
			}
			cell2 = map.GetCell(vector);
			if (cell2.HasDesignation())
			{
				switch (mNextJob)
				{
				case JobType.CreateStockpile:
					if (cell2.Designation is Stockpile)
					{
						color = new Color(0f, 0f, 0.75f, 0.25f);
					}
					break;
				case JobType.CreateFarm:
					if (cell2.Designation is Farm)
					{
						color = new Color(0f, 0f, 0.75f, 0.25f);
					}
					break;
				case JobType.CreateUndergroundFarm:
					if (cell2.Designation is Farm)
					{
						color = new Color(0f, 0f, 0.75f, 0.25f);
					}
					break;
				case JobType.CreatePasture:
					if (cell2.Designation is Pasture)
					{
						color = new Color(0f, 0f, 0.75f, 0.25f);
					}
					break;
				case JobType.CreateGrove:
					if (cell2.Designation is Grove)
					{
						color = new Color(0f, 0f, 0.75f, 0.25f);
					}
					break;
				case JobType.CreatePersonalQuarters:
					if (cell2.Designation is PersonalQuarters)
					{
						color = new Color(0f, 0f, 0.75f, 0.25f);
					}
					break;
				case JobType.CreateDormitory:
					if (cell2.Designation is CommunityRoom)
					{
						CommunityRoom communityRoom = cell2.Designation as CommunityRoom;
						if (communityRoom.RoomType == RoomType.Dormitory)
						{
							color = new Color(0f, 0f, 0.75f, 0.25f);
						}
					}
					break;
				case JobType.CreateDiningRoom:
					if (cell2.Designation is CommunityRoom)
					{
						CommunityRoom communityRoom = cell2.Designation as CommunityRoom;
						if (communityRoom.RoomType == RoomType.DiningRoom)
						{
							color = new Color(0f, 0f, 0.75f, 0.25f);
						}
					}
					break;
				case JobType.CreateHospital:
					if (cell2.Designation is CommunityRoom)
					{
						CommunityRoom communityRoom = cell2.Designation as CommunityRoom;
						if (communityRoom.RoomType == RoomType.Hospital)
						{
							color = new Color(0f, 0f, 0.75f, 0.25f);
						}
					}
					break;
				case JobType.CreateGuardArea:
					if (cell2.Designation is GuardStation)
					{
						color = new Color(0f, 0f, 0.75f, 0.25f);
					}
					break;
				}
			}
			DrawBottomUp(spriteBatch, vector);
			array2 = array;
			foreach (SpriteDesc spriteDesc in array2)
			{
				string text3 = spriteDesc.SpriteID;
				if (mRotatable)
				{
					text3 += camera.RotationSpriteSuffix(mOrientation);
				}
				entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(text3), pos, color);
			}
			return;
		}
		InputManager inputManager = GnomanEmpire.Instance.InputManager;
		bool flag2 = false;
		Color color3 = new Color(0f, 0f, 0.75f, 0.25f);
		Designation designation = null;
		int num = (int)(mSelectionEndPos.X - mSelectionStartPos.X) + 1;
		int num2 = (int)(mSelectionEndPos.Y - mSelectionStartPos.Y) + 1;
#if !ANDROID
		if (num > 1 || num2 > 1)
		{
			mDimensionsLabel.Visible = true;
			mDimensionsLabel.Text = $"{num} x {num2}";
			mDimensionsLabel.Left = (int)inputManager.MousePosition.X + 16;
			mDimensionsLabel.Top = (int)inputManager.MousePosition.Y - 16;
		}
#endif
		if (mNextJob == JobType.CreateStockpile)
		{
			Rectangle area = new Rectangle((int)mSelectionStartPos.X, (int)mSelectionStartPos.Y, (int)(mSelectionEndPos.X - mSelectionStartPos.X), (int)(mSelectionEndPos.Y - mSelectionStartPos.Y));
			List<Stockpile> list2 = GnomanEmpire.Instance.Fortress.StockManager.ConnectedStockpiles(area, (int)mSelectionEndPos.Z);
			if (list2.Count == 1)
			{
				flag2 = true;
				designation = list2[0];
			}
		}
		else if (mNextJob == JobType.CreateFarm)
		{
			Rectangle area = new Rectangle((int)mSelectionStartPos.X, (int)mSelectionStartPos.Y, (int)(mSelectionEndPos.X - mSelectionStartPos.X), (int)(mSelectionEndPos.Y - mSelectionStartPos.Y));
			List<Farm> list3 = GnomanEmpire.Instance.Fortress.FarmManager.ConnectedFarms(area, (int)mSelectionEndPos.Z);
			if (list3.Count == 1 && !list3[0].Underground)
			{
				flag2 = true;
				designation = list3[0];
			}
		}
		else if (mNextJob == JobType.CreateUndergroundFarm)
		{
			Rectangle area = new Rectangle((int)mSelectionStartPos.X, (int)mSelectionStartPos.Y, (int)(mSelectionEndPos.X - mSelectionStartPos.X), (int)(mSelectionEndPos.Y - mSelectionStartPos.Y));
			List<Farm> list3 = GnomanEmpire.Instance.Fortress.FarmManager.ConnectedFarms(area, (int)mSelectionEndPos.Z);
			if (list3.Count == 1 && list3[0].Underground)
			{
				flag2 = true;
				designation = list3[0];
			}
		}
		else if (mNextJob == JobType.CreatePasture)
		{
			Rectangle area = new Rectangle((int)mSelectionStartPos.X, (int)mSelectionStartPos.Y, (int)(mSelectionEndPos.X - mSelectionStartPos.X), (int)(mSelectionEndPos.Y - mSelectionStartPos.Y));
			List<Pasture> list4 = GnomanEmpire.Instance.Fortress.PastureManager.ConnectedPastures(area, (int)mSelectionEndPos.Z);
			if (list4.Count == 1)
			{
				flag2 = true;
				designation = list4[0];
			}
		}
		else if (mNextJob == JobType.CreateGrove)
		{
			Rectangle area = new Rectangle((int)mSelectionStartPos.X, (int)mSelectionStartPos.Y, (int)(mSelectionEndPos.X - mSelectionStartPos.X), (int)(mSelectionEndPos.Y - mSelectionStartPos.Y));
			List<Grove> list5 = GnomanEmpire.Instance.Fortress.GroveManager.ConnectedGroves(area, (int)mSelectionEndPos.Z);
			if (list5.Count == 1)
			{
				flag2 = true;
				designation = list5[0];
			}
		}
		else if (mNextJob == JobType.CreatePersonalQuarters)
		{
			Rectangle area = new Rectangle((int)mSelectionStartPos.X, (int)mSelectionStartPos.Y, (int)(mSelectionEndPos.X - mSelectionStartPos.X), (int)(mSelectionEndPos.Y - mSelectionStartPos.Y));
			List<Room> list6 = GnomanEmpire.Instance.Fortress.RoomManager.ConnectedRooms(RoomType.PersonalQuarters, area, (int)mSelectionEndPos.Z);
			if (list6.Count == 1)
			{
				flag2 = true;
				designation = list6[0];
			}
		}
		else if (mNextJob == JobType.CreateDormitory)
		{
			Rectangle area = new Rectangle((int)mSelectionStartPos.X, (int)mSelectionStartPos.Y, (int)(mSelectionEndPos.X - mSelectionStartPos.X), (int)(mSelectionEndPos.Y - mSelectionStartPos.Y));
			List<Room> list6 = GnomanEmpire.Instance.Fortress.RoomManager.ConnectedRooms(RoomType.Dormitory, area, (int)mSelectionEndPos.Z);
			if (list6.Count == 1)
			{
				flag2 = true;
				designation = list6[0];
			}
		}
		else if (mNextJob == JobType.CreateDiningRoom)
		{
			Rectangle area = new Rectangle((int)mSelectionStartPos.X, (int)mSelectionStartPos.Y, (int)(mSelectionEndPos.X - mSelectionStartPos.X), (int)(mSelectionEndPos.Y - mSelectionStartPos.Y));
			List<Room> list6 = GnomanEmpire.Instance.Fortress.RoomManager.ConnectedRooms(RoomType.DiningRoom, area, (int)mSelectionEndPos.Z);
			if (list6.Count == 1)
			{
				flag2 = true;
				designation = list6[0];
			}
		}
		else if (mNextJob == JobType.CreateHospital)
		{
			Rectangle area = new Rectangle((int)mSelectionStartPos.X, (int)mSelectionStartPos.Y, (int)(mSelectionEndPos.X - mSelectionStartPos.X), (int)(mSelectionEndPos.Y - mSelectionStartPos.Y));
			List<Room> list6 = GnomanEmpire.Instance.Fortress.RoomManager.ConnectedRooms(RoomType.Hospital, area, (int)mSelectionEndPos.Z);
			if (list6.Count == 1)
			{
				flag2 = true;
				designation = list6[0];
			}
		}
		else if (mNextJob == JobType.CreateGuardArea)
		{
			Rectangle area = new Rectangle((int)mSelectionStartPos.X, (int)mSelectionStartPos.Y, (int)(mSelectionEndPos.X - mSelectionStartPos.X), (int)(mSelectionEndPos.Y - mSelectionStartPos.Y));
			List<GuardStation> list7 = GnomanEmpire.Instance.Fortress.Military.ConnectedGuardStations(area, (int)mSelectionEndPos.Z);
			if (list7.Count == 1)
			{
				flag2 = true;
				designation = list7[0];
			}
		}
		for (int n = (int)mSelectionStartPos.Z; (float)n <= mSelectionEndPos.Z; n++)
		{
			for (int i = (int)mSelectionStartPos.Y; (float)i <= mSelectionEndPos.Y; i++)
			{
				for (int j = (int)mSelectionStartPos.X; (float)j <= mSelectionEndPos.X; j++)
				{
					vector.X = j;
					vector.Y = i;
					vector.Z = n;
					if (mGroundSelect && !inputManager.IsDown(Keys.LeftShift) && !inputManager.IsDown(Keys.RightShift))
					{
						vector = FindGround(new Vector3(vector.X, vector.Y, (int)camera.Level));
					}
					else
					{
						DrawBottomUp(spriteBatch, vector);
					}
					Color color = SelectionColor(vector);
					if (!CanPerformAction(vector) && flag2 && map.GetCell(vector).Designation == designation)
					{
						color = color3;
					}
					Vector2 pos = camera.MapIndexToScreenCoords(vector);
					SpriteDesc[] array2 = array;
					foreach (SpriteDesc spriteDesc in array2)
					{
						entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.SpriteID), pos, color);
					}
				}
			}
		}
	}

	private void DrawBottomUp(SpriteBatch spriteBatch, Vector3 topPos)
	{
		Vector3 pos = FindGround(topPos);
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		JobSettings jobSettings = gameDefs.JobSettings;
		Color heightIndicatorColor = jobSettings.HeightIndicatorColor;
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		SpriteDef tileDef = gameDefs.SpriteDef(jobSettings.HeightIndicatorSpriteID);
		while (pos.Z > topPos.Z)
		{
			Vector2 pos2 = GnomanEmpire.Instance.Camera.MapIndexToScreenCoords(pos);
			entityManager.DrawObjectIsoTile(spriteBatch, tileDef, pos2, heightIndicatorColor);
			pos.Z -= 1f;
		}
	}

	private Vector3 FindGround(Vector3 topPos)
	{
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(topPos);
		if (cell != null && cell.IsAir() && cell.ProposedJob == null && !cell.HasAxle())
		{
			Vector3 vector = new Vector3(topPos.X, topPos.Y, topPos.Z + 1f);
			cell = map.GetCell(vector);
			while (cell != null && cell.IsAir())
			{
				vector.Z += 1f;
				cell = map.GetCell(vector);
			}
			if (cell == null)
			{
				vector.Z -= 1f;
			}
			return vector;
		}
		return topPos;
	}

	private Color SelectionColor(Vector3 pos)
	{
		if (CanPerformAction(pos))
		{
			return new Color(0f, 0.75f, 0f, 0.5f);
		}
		return new Color(0.75f, 0f, 0f, 0.5f);
	}

	private SpriteDesc[] JobSprite()
	{
		JobSetting jobSetting = GnomanEmpire.Instance.GameDefs.JobSettings.GetJobSetting(mNextJob);
		if (jobSetting != null && jobSetting.StateSprites.TryGetValue("Selection", out var value))
		{
			return value;
		}
		switch (mNextJob)
		{
		case JobType.MineStairsUp:
		{
			Map map = GnomanEmpire.Instance.Map;
			MapCell cell5 = map.GetCell(mSelectionClickPoint);
			if (cell5.HasNaturalWall())
			{
				GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
				return gameDefs.ConstructionDef(gameDefs.TerrainSettings.MaterialToStairID(gameDefs.MaterialFromIndex(cell5.Wall))).SpriteIDs;
			}
			return jobSetting.Sprites;
		}
		case JobType.BuildStairsUp:
		case JobType.BuildWell:
		case JobType.BuildInclineUp:
		case JobType.BuildScaffolding:
			return GnomanEmpire.Instance.GameDefs.ConstructionDef(mNextConstructionID).SpriteIDs;
		case JobType.BuildRampUp:
		{
			Map map = GnomanEmpire.Instance.Map;
			MapCell cell5 = map.GetCell(mSelectionClickPoint);
			Camera camera = GnomanEmpire.Instance.Camera;
			MapCell cell = map.GetCell(mSelectionClickPoint + camera.RotateMapVector3(new Vector2(-1f, 0f)));
			MapCell cell2 = map.GetCell(mSelectionClickPoint + camera.RotateMapVector3(new Vector2(1f, 0f)));
			MapCell cell3 = map.GetCell(mSelectionClickPoint + camera.RotateMapVector3(new Vector2(0f, -1f)));
			MapCell cell4 = map.GetCell(mSelectionClickPoint + camera.RotateMapVector3(new Vector2(0f, 1f)));
			bool flag = cell?.HasSupport() ?? false;
			bool flag2 = cell2?.HasSupport() ?? false;
			bool flag3 = cell3?.HasSupport() ?? false;
			bool flag4 = cell4?.HasSupport() ?? false;
			string text = "";
			text = ((flag && flag3) ? "TopLeftAndRightRamp" : ((flag && flag4) ? "TopAndBottomLeftRamp" : ((flag3 && flag2) ? "TopAndBottomRightRamp" : ((flag4 && flag2) ? "BottomLeftAndRightRamp" : ((flag && flag2) ? "TopLeftAndBottomRightRamp" : ((flag3 && flag4) ? "TopRightAndBottomLeftRamp" : (flag ? "TopLeftRamp" : (flag3 ? "TopRightRamp" : (flag4 ? "BottomLeftRamp" : ((!flag2) ? "TopLeftRamp" : "BottomRightRamp"))))))))));
			return GnomanEmpire.Instance.GameDefs.ConstructionDef(mNextConstructionID).StateSprites[text];
		}
		case JobType.BuildDoor:
		{
			Map map = GnomanEmpire.Instance.Map;
			Camera camera = GnomanEmpire.Instance.Camera;
			MapCell cell = map.GetCell(mSelectionClickPoint + camera.RotateMapVector3(new Vector2(-1f, 0f)));
			MapCell cell2 = map.GetCell(mSelectionClickPoint + camera.RotateMapVector3(new Vector2(1f, 0f)));
			MapCell cell3 = map.GetCell(mSelectionClickPoint + camera.RotateMapVector3(new Vector2(0f, -1f)));
			MapCell cell4 = map.GetCell(mSelectionClickPoint + camera.RotateMapVector3(new Vector2(0f, 1f)));
			bool flag = cell?.HasSupport() ?? false;
			bool flag2 = cell2?.HasSupport() ?? false;
			bool flag3 = cell3?.HasSupport() ?? false;
			bool flag4 = cell4?.HasSupport() ?? false;
			string key = ((flag && flag2) ? "Left" : ((flag3 && flag4) ? "Right" : ((!flag && !flag2) ? ((!flag3 && !flag4) ? "Left" : "Right") : "Left")));
			return GnomanEmpire.Instance.GameDefs.ConstructionDef(mNextConstructionID).StateSprites[key];
		}
		case JobType.BuildContainer:
		{
			BuildConstructionJobData buildConstructionJobData = mNextJobData as BuildConstructionJobData;
			return GnomanEmpire.Instance.GameDefs.ConstructionDef(buildConstructionJobData.ConstructionID).SpriteIDs;
		}
		case JobType.PlantTree:
		{
			if (mMaterialIDsSelected.Count == 0)
			{
				break;
			}
			string materialID = mMaterialIDsSelected[0];
			PlantDef plantDef = GnomanEmpire.Instance.GameDefs.PlantDefFromMaterial(materialID);
			if (plantDef != null && plantDef.StateSprites.TryGetValue("Sapling", out value))
			{
				return value;
			}
			return jobSetting.Sprites;
		}
		}
		return GnomanEmpire.Instance.GameDefs.JobSettings.DefaultJobSprite;
	}

	private bool CanPerformAction(Vector3 pos)
	{
		Map map = GnomanEmpire.Instance.Map;
		MapCell cell = map.GetCell(pos);
		if (cell == null)
		{
			return false;
		}
		switch (mNextJob)
		{
		case JobType.Mine:
			if (cell.HasNaturalWall())
			{
				return true;
			}
			break;
		case JobType.MineStairsUp:
		{
			MapCell cell3 = map.GetCell((int)pos.Z - 1, (int)pos.Y, (int)pos.X);
			if (cell.HasNaturalWall() && cell.ProposedJob == null && cell3 != null && (cell3.IsAir() || cell3.HasNaturalFloor()))
			{
				return true;
			}
			break;
		}
		case JobType.MineRampUp:
		{
			MapCell cell3 = map.GetCell((int)pos.Z - 1, (int)pos.Y, (int)pos.X);
			if (cell.HasNaturalWall() && cell.ProposedJob == null && cell3 != null && (cell3.IsAir() || cell3.HasNaturalFloor()))
			{
				return true;
			}
			break;
		}
		case JobType.DigHole:
		{
			MapCell cell2 = map.GetCell((int)pos.Z + 1, (int)pos.Y, (int)pos.X);
			if (!cell.HasWall() && (cell.HasNaturalFloor() || cell.HasRampTop() || (!cell.HasFloor() && cell2 != null && cell2.HasNaturalWall())) && !cell.HasDesignation())
			{
				return true;
			}
			break;
		}
		case JobType.DigRampDown:
		{
			MapCell cell2 = map.GetCell((int)pos.Z + 1, (int)pos.Y, (int)pos.X);
			if (cell2 != null && cell2.HasNaturalWall() && (!cell.HasEmbeddedWall() || cell.EmbeddedWall is ConstructedTerrain) && (cell.HasNaturalFloor() || !cell.HasFloor()) && !cell.HasDesignation())
			{
				return true;
			}
			break;
		}
		case JobType.DigStairsDown:
		{
			MapCell cell2 = map.GetCell((int)pos.Z + 1, (int)pos.Y, (int)pos.X);
			if (cell2 != null && cell2.HasNaturalWall() && (!cell.HasEmbeddedWall() || cell.EmbeddedWall is ConstructedTerrain) && (cell.HasNaturalFloor() || !cell.HasFloor()) && !cell.HasDesignation())
			{
				return true;
			}
			break;
		}
		case JobType.RemoveFloor:
			if (!cell.HasWall() && cell.HasNaturalFloor() && !cell.HasDesignation())
			{
				return true;
			}
			break;
		case JobType.RemoveRamp:
			if (cell.Ramp != null && cell.Ramp.Position == pos)
			{
				return true;
			}
			break;
		case JobType.BuildWall:
			if (cell.IsAir() || (!cell.HasWall() && cell.HasFloor() && !cell.HasRamp() && !cell.HasDesignation() && map.IsWalkable(pos)))
			{
				return true;
			}
			break;
		case JobType.ReplaceWall:
			if (((cell.HasNaturalWall() && !cell.HasEmbeddedWall()) || cell.EmbeddedWall is ConstructedTerrain) && cell.HasFloor())
			{
				return true;
			}
			break;
		case JobType.FillHole:
			if (cell.IsAir())
			{
				Vector3 pos2 = new Vector3((int)pos.X, (int)pos.Y, (int)pos.Z + 1);
				MapCell cell2 = map.GetCell(pos2);
				if (cell2 != null && !cell2.HasWall() && cell2.HasFloor() && !cell2.HasRamp() && !cell2.HasDesignation() && map.IsWalkable(pos2))
				{
					return true;
				}
			}
			break;
		case JobType.BuildFloor:
			if (cell.IsAir())
			{
				return true;
			}
			break;
		case JobType.ReplaceFloor:
			if ((cell.HasNaturalFloor() || cell.EmbeddedFloor is ConstructedTerrain) && (!cell.HasDesignation() || cell.Designation.AllowConstructions || cell.Designation is Stockpile || cell.Designation is MilitaryStation))
			{
				if (!cell.HasWall())
				{
					return true;
				}
				if (cell.HasEmbeddedWall() && !(cell.EmbeddedWall is ConstructedTerrain) && !(cell.EmbeddedWall is Tree) && !(cell.EmbeddedWall is Crop) && !(cell.EmbeddedWall is Sapling))
				{
					return true;
				}
			}
			break;
		case JobType.BuildStairsUp:
		case JobType.BuildInclineUp:
			if (cell.IsAir() || (!cell.HasWall() && cell.HasFloor() && (!cell.HasDesignation() || cell.Designation.AllowConstructions) && map.IsWalkable(pos)))
			{
				return true;
			}
			break;
		case JobType.BuildStairsDown:
		case JobType.BuildInclineDown:
			if (cell.IsAir())
			{
				Vector3 pos2 = new Vector3((int)pos.X, (int)pos.Y, (int)pos.Z + 1);
				MapCell cell2 = map.GetCell(pos2);
				if (cell2 != null && !cell2.HasWall() && cell2.HasFloor() && !cell2.HasRamp() && (!cell2.HasDesignation() || cell2.Designation.AllowConstructions) && map.IsWalkable(pos2))
				{
					return true;
				}
			}
			break;
		case JobType.BuildScaffolding:
			if (cell.IsAir() || (!cell.HasWall() && cell.HasFloor() && (!cell.HasDesignation() || cell.Designation.AllowConstructions) && map.IsWalkable(pos)))
			{
				return true;
			}
			break;
		case JobType.BuildRampUp:
			if (!cell.HasWall() && !cell.HasRamp() && cell.HasFloor() && !cell.HasDesignation() && map.IsWalkable(pos))
			{
				Camera camera = GnomanEmpire.Instance.Camera;
				MapCell cell4 = map.GetCell(pos + camera.RotateMapVector3(new Vector2(-1f, 0f)));
				MapCell cell5 = map.GetCell(pos + camera.RotateMapVector3(new Vector2(1f, 0f)));
				MapCell cell6 = map.GetCell(pos + camera.RotateMapVector3(new Vector2(0f, -1f)));
				MapCell cell7 = map.GetCell(pos + camera.RotateMapVector3(new Vector2(0f, 1f)));
				bool flag = cell4?.HasSupport() ?? false;
				bool flag2 = cell5?.HasSupport() ?? false;
				bool flag3 = cell6?.HasSupport() ?? false;
				bool flag4 = cell7?.HasSupport() ?? false;
				return flag || flag2 || flag3 || flag4;
			}
			break;
		case JobType.BuildRampDown:
			if (cell.IsAir())
			{
				return true;
			}
			break;
		case JobType.BuildDoor:
			if (!cell.HasWall() && cell.HasFloor() && (!cell.HasDesignation() || cell.Designation.AllowConstructions) && map.IsWalkable(pos))
			{
				Camera camera = GnomanEmpire.Instance.Camera;
				MapCell cell4 = map.GetCell(pos + camera.RotateMapVector3(new Vector2(-1f, 0f)));
				MapCell cell5 = map.GetCell(pos + camera.RotateMapVector3(new Vector2(1f, 0f)));
				MapCell cell6 = map.GetCell(pos + camera.RotateMapVector3(new Vector2(0f, -1f)));
				MapCell cell7 = map.GetCell(pos + camera.RotateMapVector3(new Vector2(0f, 1f)));
				bool flag = cell4?.HasSupport() ?? false;
				bool flag2 = cell5?.HasSupport() ?? false;
				bool flag3 = cell6?.HasSupport() ?? false;
				bool flag4 = cell7?.HasSupport() ?? false;
				return flag || flag2 || flag3 || flag4;
			}
			break;
		case JobType.BuildTrough:
			if (!cell.HasWall() && cell.HasFloor() && cell.HasDesignation() && cell.Designation is Pasture && map.IsWalkable(pos))
			{
				return true;
			}
			break;
		case JobType.BuildWell:
			if (cell.IsAir())
			{
				MapCell cell2 = map.GetCell((int)pos.Z + 1, (int)pos.Y, (int)pos.X);
				return cell2 != null && !cell2.HasWall();
			}
			break;
		case JobType.BuildConstruction:
		{
			if (cell.HasWall() || (cell.HasDesignation() && !cell.Designation.AllowConstructions))
			{
				break;
			}
			BuildConstructionJobData buildConstructionJobData = mNextJobData as BuildConstructionJobData;
			ConstructionDef constructionDef = GnomanEmpire.Instance.GameDefs.ConstructionDef(buildConstructionJobData.ConstructionID);
			if ((constructionDef.RequiresFloor && !cell.HasFloor()) || (!constructionDef.BuildAdjacent && !map.IsWalkable(pos)))
			{
				break;
			}
			if (constructionDef.RequiresSupportWall)
			{
				Vector2 value = GnomanEmpire.Instance.Camera.InverseRotateMapVector(new Vector2(-1f, 0f), mOrientation);
				MapCell cell8 = map.GetCell(pos + new Vector3(value, 0f));
				if (cell8 == null || !cell8.HasSupport())
				{
					return false;
				}
			}
			return true;
		}
		case JobType.BuildContainer:
			if (!cell.HasWall() && cell.HasFloor() && cell.Designation is Stockpile && map.IsWalkable(pos))
			{
				return true;
			}
			break;
		case JobType.BuildMechanism:
		{
			if (cell.HasWall() || cell.HasDesignation() || cell.HasAxle())
			{
				break;
			}
			BuildMechanismJobData buildMechanismJobData = mNextJobData as BuildMechanismJobData;
			GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
			MechanismDef mechanismDef = gameDefs.MechanismDef(buildMechanismJobData.MechanismID);
			if (mechanismDef.RequiresAir())
			{
				MapCell cell2 = map.GetCell((int)pos.Z + 1, (int)pos.Y, (int)pos.X);
				if (cell2 == null || cell.HasFloor() || cell2.HasRamp() || (gameDefs.MechanismSettings.IsPump(buildMechanismJobData.MechanismID) && cell2.HasWall()))
				{
					break;
				}
			}
			else if (!mechanismDef.RequiresFloor)
			{
				MapCell cell2 = map.GetCell((int)pos.Z + 1, (int)pos.Y, (int)pos.X);
				if (cell2 == null || cell2.HasRamp())
				{
					break;
				}
			}
			else if (!map.IsWalkable(pos))
			{
				break;
			}
			return true;
		}
		case JobType.Deconstruct:
			if (cell.EmbeddedWall is Construction || cell.EmbeddedFloor is Construction || cell.EmbeddedWall is Workshop || cell.HasAxle() || cell.EmbeddedWall is GoblinTunnel)
			{
				return true;
			}
			break;
		case JobType.BuildWorkshop:
			if (cell != null && !cell.HasWall() && map.IsWalkable(pos) && !cell.HasRamp() && !cell.HasDesignation() && cell.ProposedJob == null)
			{
				return true;
			}
			break;
		case JobType.CreateStockpile:
			if (!cell.HasWall() && cell.HasFloor() && !cell.HasDesignation() && cell.ProposedJob == null && !cell.HasRamp())
			{
				return true;
			}
			break;
		case JobType.FellTree:
			if (cell.HasEmbeddedWall() && cell.EmbeddedWall is Tree)
			{
				return true;
			}
			break;
		case JobType.CutClipping:
			if (cell.EmbeddedWall is Tree { HasClipping: not false })
			{
				return true;
			}
			if (cell.EmbeddedWall is Sapling)
			{
				return true;
			}
			break;
		case JobType.PlantTree:
		{
			GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
			if (!cell.HasWall() && cell.HasFloor() && (!cell.HasDesignation() || cell.Designation is Grove) && map.IsWalkable(pos) && cell.Floor == gameDefs.IndexOfMaterial(gameDefs.DesignationSettings.GroveMaterialID))
			{
				return true;
			}
			break;
		}
		case JobType.Forage:
			if (cell.HasEmbeddedWall())
			{
				if (cell.EmbeddedWall is Crop { Wild: not false })
				{
					return true;
				}
				if (cell.EmbeddedWall is Tree { HasFruit: not false })
				{
					return true;
				}
			}
			break;
		case JobType.CreateFarm:
		{
			GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
			if (!cell.HasWall() && cell.HasFloor() && !cell.HasDesignation() && !cell.HasRamp() && cell.ProposedJob == null && cell.Floor == gameDefs.IndexOfMaterial(gameDefs.DesignationSettings.FarmMaterialID) && cell.Outside)
			{
				return true;
			}
			break;
		}
		case JobType.CreateUndergroundFarm:
		{
			GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
			if (!cell.HasWall() && cell.HasFloor() && !cell.HasDesignation() && !cell.HasRamp() && cell.ProposedJob == null && cell.Floor == gameDefs.IndexOfMaterial(gameDefs.DesignationSettings.UndergroundFarmMaterialID) && !cell.Outside)
			{
				return true;
			}
			break;
		}
		case JobType.CreatePasture:
			if (!cell.HasWall() && cell.HasFloor() && !cell.HasDesignation() && !cell.HasRamp() && cell.ProposedJob == null && cell.EmbeddedFloor is Grass)
			{
				return true;
			}
			break;
		case JobType.CreateGrove:
		{
			GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
			if ((!cell.HasWall() || cell.EmbeddedWall is Tree || cell.EmbeddedWall is Sapling) && cell.HasFloor() && !cell.HasDesignation() && !cell.HasRamp() && cell.ProposedJob == null && cell.Floor == gameDefs.IndexOfMaterial(gameDefs.DesignationSettings.GroveMaterialID))
			{
				return true;
			}
			break;
		}
		case JobType.CreatePersonalQuarters:
		case JobType.CreateDormitory:
		case JobType.CreateDiningRoom:
		case JobType.CreateHospital:
			if (!cell.HasNaturalWall() && !(cell.EmbeddedWall is ConstructedTerrain) && !cell.HasDesignation() && cell.ProposedJob == null && !cell.HasRamp())
			{
				return true;
			}
			break;
		case JobType.CreateGuardArea:
			if (map.IsWalkable(pos) && !cell.HasWall() && cell.ProposedJob == null && !cell.HasDesignation())
			{
				return true;
			}
			break;
		case JobType.CreatePatrolRoute:
			if (map.IsWalkable(pos) && !cell.HasWall() && cell.ProposedJob == null && !cell.HasDesignation())
			{
				return true;
			}
			break;
		case JobType.RemoveDesignation:
			if (cell.HasDesignation())
			{
				return true;
			}
			break;
		case JobType.CancelJob:
			if (cell.ProposedJob != null)
			{
				return true;
			}
			break;
		case JobType.CleanFloor:
			if (map.IsWalkable(pos) && cell.ProposedJob == null && cell.Objects.Count > 0)
			{
				if (cell.Objects.Count == 1 && cell.HasBlood())
				{
					return false;
				}
				return true;
			}
			break;
		case JobType.Hide:
			if (cell.IsVisible && !cell.Outside && (cell.HasNaturalWall() || (!cell.HasEmbeddedWall() && cell.HasNaturalFloor()) || cell.IsAir()) && !map.HasOutsideAdjacentNonWallNeighbour(pos))
			{
				return true;
			}
			break;
		case JobType.SuspendJob:
			if (cell.HasDesignation())
			{
				if (cell.Designation is Farm)
				{
					return !(cell.Designation as Farm).Suspended;
				}
				if (cell.Designation is Grove)
				{
					return !(cell.Designation as Grove).Suspended;
				}
				if (cell.Designation is Pasture)
				{
					return !(cell.Designation as Pasture).Suspended;
				}
				if (cell.Designation is Stockpile)
				{
					return !(cell.Designation as Stockpile).Suspended;
				}
			}
			else if (cell.ProposedJob != null && !cell.ProposedJob.IsSuspended())
			{
				return true;
			}
			if (cell.EmbeddedWall is Workshop)
			{
				Workshop workshop = cell.EmbeddedWall as Workshop;
				if (!workshop.Suspended)
				{
					return true;
				}
			}
			break;
		case JobType.ResumeJob:
			if (cell.HasDesignation())
			{
				if (cell.Designation is Farm)
				{
					return (cell.Designation as Farm).Suspended;
				}
				if (cell.Designation is Grove)
				{
					return (cell.Designation as Grove).Suspended;
				}
				if (cell.Designation is Pasture)
				{
					return (cell.Designation as Pasture).Suspended;
				}
				if (cell.Designation is Stockpile)
				{
					return (cell.Designation as Stockpile).Suspended;
				}
			}
			else if (cell.ProposedJob != null && cell.ProposedJob.IsSuspended())
			{
				return true;
			}
			if (cell.EmbeddedWall is Workshop)
			{
				Workshop workshop = cell.EmbeddedWall as Workshop;
				if (workshop.Suspended)
				{
					return true;
				}
			}
			break;
		case JobType.SpawnLiquid:
			if (!cell.HasWall() && cell.Liquid == null)
			{
				return true;
			}
			break;
		case JobType.RemoveLiquid:
			if (cell.Liquid != null)
			{
				return true;
			}
			break;
		case JobType.RemoveItems:
			if (cell.Objects.Count > 0)
			{
				return true;
			}
			break;
		}
		return false;
	}

	public void SetMouseAction(JobType job, bool multiselect, bool rotatable = false, bool groundSelect = false)
	{
		SetMouseAction(job, null, multiselect, rotatable, groundSelect, groundSelect);
	}

	public void SetMouseAction(JobType job, JobData data, bool multiselect, bool rotatable = false, bool groundSelect = false)
	{
		SetMouseAction(job, data, multiselect, rotatable, groundSelect, groundSelect);
	}

	public void SetMouseAction(JobType job, bool multiselect, bool rotatable, bool groundSelect, bool snapToGround)
	{
		SetMouseAction(job, null, multiselect, rotatable, groundSelect, snapToGround);
	}

	public void SetMouseAction(JobType job, JobData data, bool multiselect, bool rotatable, bool groundSelect, bool snapToGround)
	{
#if ANDROID
		CancelCreatingJob();
#endif
		mNextJob = job;
		mNextJobData = data;
		mMultiselect = multiselect;
		mRotatable = rotatable;
		mGroundSelect = groundSelect;
		mSnapToGround = snapToGround;
		CreateComponentSelector();
		SetSelectionPoint();
	}

	private void CheckHoveredCell()
	{
		ClearHoveredCell();
		mHoveredCell = GnomanEmpire.Instance.Map.GetCell(GnomanEmpire.Instance.Camera.PickCellToGround());
		if (mHoveredCell != null)
		{
			if (mHoveredCell.HasDesignation())
			{
				mHoveredCell.Designation.MouseHover = true;
			}
			else if (mHoveredCell.EmbeddedWall is Workshop)
			{
				(mHoveredCell.EmbeddedWall as Workshop).MouseHover = true;
			}
		}
	}

	private void ClearHoveredCell()
	{
		if (mHoveredCell != null)
		{
			if (mHoveredCell.HasDesignation())
			{
				mHoveredCell.Designation.MouseHover = false;
			}
			else if (mHoveredCell.EmbeddedWall is Workshop)
			{
				(mHoveredCell.EmbeddedWall as Workshop).MouseHover = false;
			}
		}
		mHoveredCell = null;
	}

	public uint NumJobsInSelection()
	{
		uint num = 0u;
		Rectangle rectangle = new Rectangle((int)mSelectionStartPos.X, (int)mSelectionStartPos.Y, (int)(mSelectionEndPos.X - mSelectionStartPos.X), (int)(mSelectionEndPos.Y - mSelectionStartPos.Y));
		for (int i = rectangle.Top; i <= rectangle.Bottom; i++)
		{
			for (int j = rectangle.Left; j <= rectangle.Right; j++)
			{
				Vector3 pos = new Vector3(j, i, mSelectionEndPos.Z);
				if (CanPerformAction(pos))
				{
					num++;
				}
			}
		}
		return num;
	}

	public void SetJobMaterial(string materialID)
	{
		mMaterialIDsSelected = new List<string>();
		mMaterialIDsSelected.Add(materialID);
	}

	public void ComponentsSelected(string constructionID, List<string> materialIDs)
	{
		mNextConstructionID = constructionID;
		mMaterialIDsSelected = materialIDs;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		ConstructionSettings constructionSettings = gameDefs.ConstructionSettings;
		if (mNextJob == JobType.BuildFurniture)
		{
			if (constructionSettings.IsDoor(mNextConstructionID))
			{
				mNextJob = JobType.BuildDoor;
			}
			else if (constructionSettings.IsTrough(mNextConstructionID))
			{
				mNextJob = JobType.BuildTrough;
				mNextJobData = new BuildConstructionJobData(mNextConstructionID);
				ConstructionDef constructionDef = gameDefs.ConstructionDef(mNextConstructionID);
				mRotatable = constructionDef.Rotates;
			}
			else
			{
				mNextJob = JobType.BuildConstruction;
				mNextJobData = new BuildConstructionJobData(mNextConstructionID);
				ConstructionDef constructionDef = gameDefs.ConstructionDef(mNextConstructionID);
				mRotatable = constructionDef.Rotates;
			}
		}
		else if (mNextJob == JobType.BuildContainers)
		{
			mNextJob = JobType.BuildContainer;
			mNextJobData = new BuildConstructionJobData(mNextConstructionID);
		}
		else if (mNextJob == JobType.BuildWorkshops)
		{
			if (constructionSettings.IsWell(mNextConstructionID))
			{
				mNextJob = JobType.BuildWell;
				mNextJobData = null;
				mMultiselect = false;
				mRotatable = false;
				mGroundSelect = false;
				mSnapToGround = false;
			}
			else
			{
				mNextJob = JobType.BuildWorkshop;
				mNextJobData = new BuildWorkshopJobData(GnomanEmpire.Instance.GameDefs.ConstructionIDToWorkshopID(mNextConstructionID));
			}
		}
		else if (mNextJob == JobType.BuildMechanisms)
		{
			string text = gameDefs.MechanismSettings.ConstructionIDToMechanismID(mNextConstructionID);
			mNextJob = JobType.BuildMechanism;
			mNextJobData = new BuildMechanismJobData(text);
			MechanismDef mechanismDef = gameDefs.MechanismDef(text);
			mGroundSelect = !mechanismDef.RequiresAir() && mechanismDef.RequiresFloor;
			mSnapToGround = mGroundSelect;
			ConstructionDef constructionDef = gameDefs.ConstructionDef(mNextConstructionID);
			mRotatable = constructionDef.Rotates;
		}
	}

	private List<JobComponent> CreateJobComponents()
	{
		if (mMaterialIDsSelected == null || mNextConstructionID == "CONSTRUCTIONID_NONE")
		{
			return null;
		}
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		ConstructionDef constructionDef = gameDefs.ConstructionDef(mNextConstructionID);
		List<JobComponent> list = new List<JobComponent>();
		if (constructionDef.Components.Length != mMaterialIDsSelected.Count)
		{
			return null;
		}
		for (int i = 0; i < constructionDef.Components.Length; i++)
		{
			string itemID = constructionDef.Components[i].ItemID;
			string materialID = mMaterialIDsSelected[i];
			for (int j = 0; j < constructionDef.Components[i].Quantity; j++)
			{
				list.Add(new JobComponent(itemID, materialID));
			}
		}
		return list;
	}

	private void CreateComponentSelector()
	{
		switch (mNextJob)
		{
		case JobType.BuildConstruction:
		case JobType.BuildTrough:
		{
			BuildConstructionJobData buildConstructionJobData = mNextJobData as BuildConstructionJobData;
			List<string> list = new List<string>();
			list.Add(buildConstructionJobData.ConstructionID);
			CreateComponentSelector(list);
			break;
		}
		case JobType.BuildContainer:
		{
			BuildConstructionJobData buildConstructionJobData = mNextJobData as BuildConstructionJobData;
			List<string> list = new List<string>();
			list.Add(buildConstructionJobData.ConstructionID);
			CreateComponentSelector(list);
			break;
		}
		case JobType.BuildMechanism:
		{
			BuildMechanismJobData buildMechanismJobData = mNextJobData as BuildMechanismJobData;
			MechanismDef mechanismDef = GnomanEmpire.Instance.GameDefs.MechanismDef(buildMechanismJobData.MechanismID);
			List<string> list = new List<string>();
			list.Add(mechanismDef.ConstructionID);
			CreateComponentSelector(list);
			break;
		}
		case JobType.BuildWorkshop:
		{
			BuildWorkshopJobData buildWorkshopJobData = mNextJobData as BuildWorkshopJobData;
			WorkshopDef workshopDef = GnomanEmpire.Instance.GameDefs.WorkshopDef(buildWorkshopJobData.WorkshopID);
			List<string> list = new List<string>();
			list.Add(workshopDef.ConstructionID);
			CreateComponentSelector(list);
			break;
		}
		case JobType.BuildMechanisms:
		{
			List<string> list = new List<string>();
			GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
			BlueprintManager blueprintManager = GnomanEmpire.Instance.Fortress.BlueprintManager;
			JobSetting jobSetting = GnomanEmpire.Instance.GameDefs.JobSettings.GetJobSetting(mNextJob);
			if (jobSetting != null && jobSetting.ConstructionIDs.Count > 0)
			{
				foreach (string constructionID in jobSetting.ConstructionIDs)
				{
					ConstructionDef constructionDef = gameDefs.ConstructionDef(constructionID);
					if (blueprintManager.UnlockedBlueprint(constructionDef.BlueprintID))
					{
						list.Add(constructionID);
					}
				}
			}
			if (list.Count > 0)
			{
				CreateComponentSelector(list);
			}
			else
			{
				CancelCreatingJob();
			}
			break;
		}
		default:
		{
			JobSetting jobSetting = GnomanEmpire.Instance.GameDefs.JobSettings.GetJobSetting(mNextJob);
			if (jobSetting != null && jobSetting.ConstructionIDs.Count > 0)
			{
				CreateComponentSelector(jobSetting.ConstructionIDs);
			}
			break;
		}
		}
	}

	private void CreateComponentSelector(List<string> constructionIDs)
	{
#if ANDROID
		if (Mobile.MobileUI.Instance != null)
		{
			Mobile.MobileUI.Instance.OpenConstructionPicker(constructionIDs);
			return;
		}
#endif
		BuildConstructionUI buildConstructionUI = new BuildConstructionUI(GnomanEmpire.Instance.GuiManager.Manager, constructionIDs, 1u);
		buildConstructionUI.Closing += BuildUIClosing;
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(buildConstructionUI);
	}

	private void CreateViewTileUI(MapCell cell, Vector3 cellPos)
	{
		if (cell != null)
		{
#if ANDROID
			if (Mobile.MobileUI.Instance != null)
			{
				Mobile.MobileUI.Instance.OpenCellSheet(cellPos);
				return;
			}
#endif
			GuiManager guiManager = GnomanEmpire.Instance.GuiManager;
			ViewTileUI viewTileUI = new ViewTileUI(guiManager.Manager, cell);
			viewTileUI.Left = guiManager.Manager.ScreenWidth - viewTileUI.Width - viewTileUI.Margins.Right;
			guiManager.HUD.ShowWindow(viewTileUI, pause: false);
		}
	}

	private void BuildUIClosing(object sender, WindowClosingEventArgs eventArgs)
	{
		if (mNextConstructionID == "CONSTRUCTIONID_NONE")
		{
			CancelCreatingJob();
		}
	}
}
