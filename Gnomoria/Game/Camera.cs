using System;
using System.IO;
using Game.Common;
using Game.GUI;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Game;

public class Camera
{
	private Vector2 mPosition;

	private GameProperty<int> mLevel;

	private Matrix mTransform;

	private int mDesiredZoom;

	private float mZoom;

#if ANDROID
	// Zero selects the discrete desktop-style target. Pinch keeps its exact
	// zoom after release, using the existing serialized mZoom field.
	private float mTouchZoom;
#endif

	private float[] mZoomLevels;

	private CameraOrientation mOrientation;

	private GameEntity mFollowTarget;

	public Vector2 Position => mPosition;

	public GameProperty<int> Level
	{
		get
		{
			return mLevel;
		}
		set
		{
			mLevel = value;
		}
	}

	public Matrix Transform => mTransform;

	public int DesiredZoomIndex
	{
		get
		{
			return mDesiredZoom;
		}
		set
		{
			mDesiredZoom = (int)MathHelper.Clamp(value, 0f, mZoomLevels.Length - 1);
#if ANDROID
			mTouchZoom = 0f;
#endif
		}
	}

	public float Zoom => mZoom;

	public CameraOrientation Orientation => mOrientation;

	public GameEntity FollowTarget
	{
		get
		{
			return mFollowTarget;
		}
		set
		{
			mFollowTarget = value;
		}
	}

	public Camera()
	{
		mPosition = new Vector2(0f, 0f);
		mLevel = new GameProperty<int>(0);
		mTransform = default(Matrix);
		mZoomLevels = new float[3] { 1f, 2f, 4f };
		mDesiredZoom = 1;
		mZoom = 2f;
		mOrientation = CameraOrientation.FrontLeft;
		mFollowTarget = null;
	}

	public Camera(BinaryReader reader)
	{
		mPosition = new Vector2(reader.ReadSingle(), reader.ReadSingle());
		mLevel = new GameProperty<int>(reader.ReadInt32());
		mTransform = default(Matrix);
		mZoomLevels = new float[3] { 1f, 2f, 4f };
		mDesiredZoom = (int)MathHelper.Clamp(reader.ReadInt32(), 0, mZoomLevels.Length - 1);
		mZoom = reader.ReadSingle();
#if ANDROID
		mTouchZoom = mZoom;
#endif
		mOrientation = (CameraOrientation)reader.ReadInt32();
		mFollowTarget = null;
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(mPosition.X);
		writer.Write(mPosition.Y);
		writer.Write(mLevel.Value);
		writer.Write(mDesiredZoom);
		writer.Write(mZoom);
		writer.Write((int)mOrientation);
	}

	public void Update(float dt)
	{
		if (GnomanEmpire.Instance.IsActive)
		{
			HandleInput(dt);
		}
		UpdatePosition(dt);
	}

	private void HandleInput(float dt)
	{
#if ANDROID
		HandleTouchGestures();
#endif
		if (GnomanEmpire.Instance.GuiManager.MouseOver)
		{
			return;
		}
		InputManager inputManager = GnomanEmpire.Instance.InputManager;
		GameSettings settings = GnomanEmpire.Instance.Settings;
		Vector2 vector = mPosition;
		if (inputManager.IsActionFired(KeyboardActions.PanCameraRight))
		{
			mPosition.X += dt * 500f / mZoom;
			mFollowTarget = null;
		}
		else if (inputManager.IsActionFired(KeyboardActions.PanCameraLeft))
		{
			mPosition.X -= dt * 500f / mZoom;
			mFollowTarget = null;
		}
		if (inputManager.IsActionFired(KeyboardActions.PanCameraUp))
		{
			mPosition.Y -= dt * 500f / mZoom;
			mFollowTarget = null;
		}
		else if (inputManager.IsActionFired(KeyboardActions.PanCameraDown))
		{
			mPosition.Y += dt * 500f / mZoom;
			mFollowTarget = null;
		}
		Map map = GnomanEmpire.Instance.Map;
#if !ANDROID
		if (inputManager.IsPressed(MouseButtons.Left))
		{
			Vector2 vector2 = ScreenCoordsToIsoMapIndex(inputManager.MousePosition);
			Console.WriteLine("MousePos: ({0},{1}) Tile Index: ({2},{3})", inputManager.MouseX, inputManager.MouseY, vector2.X, vector2.Y);
		}
#endif
		if (GnomanEmpire.Instance.Region.TileSelectionManager.AutoScrollWindow())
		{
			Vector2 mousePosition = inputManager.MousePosition;
			Rectangle rectangle = new Rectangle(0, 0, settings.ScreenWidth, settings.ScreenHeight);
			float num = (float)rectangle.Width * 0.1f;
			float num2 = (float)rectangle.Height * 0.1f;
			if (mousePosition.X > (float)rectangle.Right - num)
			{
				mPosition.X += dt * 500f / mZoom;
				mFollowTarget = null;
			}
			else if (mousePosition.X < (float)rectangle.Left + num)
			{
				mPosition.X -= dt * 500f / mZoom;
				mFollowTarget = null;
			}
			if (mousePosition.Y < (float)rectangle.Top + num2)
			{
				mPosition.Y -= dt * 500f / mZoom;
				mFollowTarget = null;
			}
			else if (mousePosition.Y > (float)rectangle.Bottom - num2)
			{
				mPosition.Y += dt * 500f / mZoom;
				mFollowTarget = null;
			}
		}
#if !ANDROID
		else if (!GnomanEmpire.Instance.Region.TileSelectionManager.HasFocus && (inputManager.IsDown(MouseButtons.Left) || inputManager.IsDown(MouseButtons.Right)))
		{
			Vector2 mouseDelta = inputManager.MouseDelta;
			mPosition.X -= mouseDelta.X / mZoom;
			mPosition.Y -= mouseDelta.Y / mZoom;
			mFollowTarget = null;
		}
#endif
		GuiManager guiManager = GnomanEmpire.Instance.GuiManager;
		if (vector != mPosition && guiManager.HUD != null)
		{
			guiManager.HUD.CloseWindow();
		}
		if (inputManager.IsActionFired(KeyboardActions.ZoomIn))
		{
			DesiredZoomIndex = mDesiredZoom + 1;
		}
		else if (inputManager.IsActionFired(KeyboardActions.ZoomOut))
		{
			DesiredZoomIndex = mDesiredZoom - 1;
		}
		else if (inputManager.IsActionFired(KeyboardActions.IncreaseDepth))
		{
			mLevel.Value++;
			mFollowTarget = null;
		}
		else if (inputManager.IsActionFired(KeyboardActions.DecreaseDepth))
		{
			mLevel.Value--;
			mFollowTarget = null;
		}
		if (inputManager.IsDown(Keys.LeftControl))
		{
			if (inputManager.MouseWheelDelta > 0f)
			{
				DesiredZoomIndex = mDesiredZoom + 1;
			}
			else if (inputManager.MouseWheelDelta < 0f)
			{
				DesiredZoomIndex = mDesiredZoom - 1;
			}
		}
		else if (inputManager.MouseWheelDelta < 0f)
		{
			mLevel.Value++;
			mFollowTarget = null;
		}
		else if (inputManager.MouseWheelDelta > 0f)
		{
			mLevel.Value--;
			mFollowTarget = null;
		}
		if (inputManager.IsActionFired(KeyboardActions.RotateCameraRight))
		{
			RotateCamera(right: true);
		}
		else if (inputManager.IsActionFired(KeyboardActions.RotateCameraLeft))
		{
			RotateCamera(right: false);
		}
	}

#if ANDROID
	private void HandleTouchGestures()
	{
		// TouchFilter in MouseHelper only tracks touches that start on the map,
		// so any PanDelta here is safe to apply even if the desktop toolkit
		// thinks the mouse is over a control.
		Vector2 delta = XnaInput.MouseHelper.PanDelta;
		if (delta != Vector2.Zero)
		{
			mPosition -= delta / mZoom;
			mFollowTarget = null;
		}
		if (XnaInput.MouseHelper.MultiTouchActive)
		{
			Vector2 center = XnaInput.MouseHelper.TouchCentroid;
			GameSettings settings = GnomanEmpire.Instance.Settings;
			Vector2 screenCenter = new Vector2(settings.ScreenWidth, settings.ScreenHeight) * 0.5f;
			float oldZoom = mZoom;
			mZoom = MathHelper.Clamp(oldZoom * XnaInput.MouseHelper.PinchScale,
				mZoomLevels[0], mZoomLevels[mZoomLevels.Length - 1]);
			// Pan above moves the old center onto the new one. Keep that world
			// point under the new center when applying the actual (clamped) zoom.
			mPosition += (center - screenCenter) * (1f / oldZoom - 1f / mZoom);
			mTouchZoom = mZoom;
			mFollowTarget = null;
			for (int i = 0; i < mZoomLevels.Length; i++)
				if (Math.Abs(mZoomLevels[i] - mZoom) < Math.Abs(mZoomLevels[mDesiredZoom] - mZoom)) mDesiredZoom = i;
		}
	}
#endif

	private void UpdatePosition(float dt)
	{
		Map map = GnomanEmpire.Instance.Map;
		float num = DesiredZoom() - mZoom;
		if (Math.Abs(num) < 0.05f)
		{
			mZoom = DesiredZoom();
		}
		else
		{
			float num2 = DesiredZoom();
			if (num > 0f)
			{
				mZoom = MathHelper.Clamp(mZoom + num * dt * 10f, mZoomLevels[mDesiredZoom - 1], DesiredZoom());
			}
			else
			{
				mZoom = MathHelper.Clamp(mZoom + num * dt * 10f, DesiredZoom(), mZoomLevels[mDesiredZoom + 1]);
			}
		}
		Vector2 vector = HalfScreenSize();
		if (mFollowTarget != null)
		{
			MoveTo(mFollowTarget.Position, stopFollowing: false);
		}
		else
		{
			Vector2 mTileSize = map.TileSet.mTileSize;
			float num3 = (float)map.mMapWidth * mTileSize.X * 0.5f;
			mPosition.X = MathHelper.Clamp(mPosition.X, 0f - num3, num3);
			mPosition.Y = MathHelper.Clamp(mPosition.Y, 0f, (float)map.mMapHeight * mTileSize.Y);
			mLevel.Value = (int)MathHelper.Clamp((int)mLevel, 0f, map.mMapDepth - 1);
		}
		if (mZoom == 1f
#if ANDROID
			&& mTouchZoom == 0f
#endif
		)
		{
			mPosition.X = (int)Position.X;
			mPosition.Y = (int)Position.Y;
		}
		mTransform = Matrix.CreateTranslation(new Vector3(-Position + vector, 0f)) * Matrix.CreateScale(new Vector3(mZoom, mZoom, 1f));
	}

	public Rectangle TileRange()
	{
		Map map = GnomanEmpire.Instance.Map;
		if (map == null)
		{
			return new Rectangle(0, 0, 0, 0);
		}
		Vector2 vector = HalfScreenSize();
		Vector2 mTileSize = map.TileSet.mTileSize;
		Vector2 vector2 = new Vector2((float)(int)mPosition.X - vector.X, (float)(int)mPosition.Y - vector.Y);
		int num = (int)(vector2.X / mTileSize.X);
		int num2 = (int)(vector2.Y / mTileSize.Y);
		Vector2 vector3 = new Vector2((float)(int)mPosition.X + vector.X, (float)(int)mPosition.Y + vector.Y);
		int num3 = (int)(vector3.X / mTileSize.X) + ((vector3.X % mTileSize.X != 0f) ? 1 : 0);
		int num4 = (int)(vector3.Y / mTileSize.Y) + ((vector3.Y % mTileSize.Y != 0f) ? 1 : 0);
		return new Rectangle(num, num2, num3 - num, num4 - num2);
	}

	public Rectangle SafeTileRange()
	{
		Map map = GnomanEmpire.Instance.Map;
		Rectangle result = TileRange();
		result.X = Math.Max(0, result.X);
		result.Y = Math.Max(0, result.Y);
		result.Width = Math.Min(result.Right - result.Left, map.mMapWidth);
		result.Height = Math.Min(result.Bottom - result.Top, map.mMapHeight);
		return result;
	}

	public Rectangle SafeIsometricTileRange()
	{
		Map map = GnomanEmpire.Instance.Map;
		if (map == null)
		{
			return new Rectangle(0, 0, 0, 0);
		}
		GameSettings settings = GnomanEmpire.Instance.Settings;
		Vector2[] array = new Vector2[4]
		{
			ScreenCoordsToIsoMapIndex(new Vector2(0f, 0f)),
			ScreenCoordsToIsoMapIndex(new Vector2(settings.ScreenWidth, 0f)),
			ScreenCoordsToIsoMapIndex(new Vector2(0f, settings.ScreenHeight)),
			ScreenCoordsToIsoMapIndex(new Vector2(settings.ScreenWidth, settings.ScreenHeight))
		};
		int num = -1;
		int num2 = -1;
		int num3 = 1;
		int num4 = 1;
		Vector2[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			Vector2 vector = array2[i];
			if (vector.X < (float)num)
			{
				num = (int)vector.X;
			}
			if (vector.Y < (float)num2)
			{
				num2 = (int)vector.Y;
			}
			if (vector.X > (float)num3)
			{
				num3 = (int)vector.X;
			}
			if (vector.Y > (float)num4)
			{
				num4 = (int)vector.Y;
			}
		}
		return new Rectangle(num, num2, num3 - num, num4 - num2);
	}

	public Vector2 ScreenCoordsToMapIndex(Vector2 mousePos)
	{
		Map map = GnomanEmpire.Instance.Map;
		if (map == null)
		{
			return new Vector2(0f, 0f);
		}
		Vector2 mTileSize = map.TileSet.mTileSize;
		Vector2 vector = HalfScreenSize();
		return new Vector2((int)((mousePos.X / mZoom + mPosition.X - vector.X) / mTileSize.X), (int)((mousePos.Y / mZoom + mPosition.Y - vector.Y) / mTileSize.Y));
	}

	public Vector2 ScreenCoordsToIsoMapIndex(Vector2 mousePos)
	{
		Map map = GnomanEmpire.Instance.Map;
		if (map == null)
		{
			return new Vector2(0f, 0f);
		}
		Vector2 mTileSize = map.TileSet.mTileSize;
		Vector2 vector = HalfScreenSize();
		Vector2 vector2 = new Vector2(mousePos.X / mZoom - vector.X + mTileSize.X * 0.5f, mousePos.Y / mZoom - vector.Y + mTileSize.Y * 0.5f + 4f);
		vector2 += mPosition;
		return InverseRotateMapCoords(new Vector2((int)Math.Round(vector2.X / mTileSize.X + vector2.Y / mTileSize.Y - 1f), (int)Math.Round((0f - vector2.X) / mTileSize.X + vector2.Y / mTileSize.Y)));
	}

	public Vector2 MapIndexToScreenCoords(Vector2 pos)
	{
		Vector2 pos2 = RotateMapCoords(pos);
		return RawMapIndexToScreenCoords(pos2);
	}

	public Vector2 MapIndexToScreenCoords(Vector3 pos)
	{
		Vector2 value = RotateMapCoords(new Vector2(pos.X, pos.Y));
		return RawMapIndexToScreenCoords(new Vector3(value, pos.Z));
	}

	private Vector2 RawMapIndexToScreenCoords(Vector2 pos)
	{
		return RawMapIndexToScreenCoords(new Vector3(pos.X, pos.Y, (int)mLevel));
	}

	private Vector2 RawMapIndexToScreenCoords(Vector3 pos)
	{
		Map map = GnomanEmpire.Instance.Map;
		return new Vector2((pos.X - pos.Y) * map.TileSet.mTileSize.X * 0.5f, (pos.X + pos.Y) * map.TileSet.mTileSize.Y * 0.5f + (pos.Z - (float)(int)Level) * (map.TileSet.mTileSize.Y + 4f));
	}

	public Vector2 RotateMapCoords(Vector2 pos)
	{
		Map map = GnomanEmpire.Instance.Map;
		return mOrientation switch
		{
			CameraOrientation.FrontRight => new Vector2((float)map.mMapHeight - pos.Y, pos.X), 
			CameraOrientation.BackRight => new Vector2((float)map.mMapWidth - pos.X, (float)map.mMapHeight - pos.Y), 
			CameraOrientation.BackLeft => new Vector2(pos.Y, (float)map.mMapWidth - pos.X), 
			_ => pos, 
		};
	}

	private Vector2 InverseRotateMapCoords(Vector2 pos)
	{
		Map map = GnomanEmpire.Instance.Map;
		return mOrientation switch
		{
			CameraOrientation.FrontRight => new Vector2(pos.Y, (float)map.mMapWidth - pos.X), 
			CameraOrientation.BackRight => new Vector2((float)map.mMapWidth - pos.X, (float)map.mMapHeight - pos.Y), 
			CameraOrientation.BackLeft => new Vector2((float)map.mMapHeight - pos.Y, pos.X), 
			_ => pos, 
		};
	}

	public Vector2 RotateMapVector(Vector2 pos)
	{
		return RotateMapVector(pos, mOrientation);
	}

	public Vector2 RotateMapVector(Vector2 pos, CameraOrientation orientation)
	{
		return orientation switch
		{
			CameraOrientation.FrontRight => new Vector2(pos.Y, 0f - pos.X), 
			CameraOrientation.BackRight => new Vector2(0f - pos.X, 0f - pos.Y), 
			CameraOrientation.BackLeft => new Vector2(0f - pos.Y, pos.X), 
			_ => pos, 
		};
	}

	public Vector3 InverseRotateMapVector(Vector3 pos, CameraOrientation orientation)
	{
		return orientation switch
		{
			CameraOrientation.FrontRight => new Vector3(0f - pos.Y, pos.X, pos.Z), 
			CameraOrientation.BackRight => new Vector3(0f - pos.X, 0f - pos.Y, pos.Z), 
			CameraOrientation.BackLeft => new Vector3(pos.Y, 0f - pos.X, pos.Z), 
			_ => pos, 
		};
	}

	public Vector2 InverseRotateMapVector(Vector2 pos, CameraOrientation orientation)
	{
		return orientation switch
		{
			CameraOrientation.FrontRight => new Vector2(0f - pos.Y, pos.X), 
			CameraOrientation.BackRight => new Vector2(0f - pos.X, 0f - pos.Y), 
			CameraOrientation.BackLeft => new Vector2(pos.Y, 0f - pos.X), 
			_ => pos, 
		};
	}

	public Vector3 RotateMapVector3(Vector2 pos)
	{
		return RotateMapVector3(pos, mOrientation);
	}

	public Vector3 RotateMapVector3(Vector2 pos, CameraOrientation orientation)
	{
		return RotateMapVector3(new Vector3(pos, 0f), orientation);
	}

	public Vector3 RotateMapVector3(Vector3 pos, CameraOrientation orientation)
	{
		return orientation switch
		{
			CameraOrientation.FrontRight => new Vector3(pos.Y, 0f - pos.X, pos.Z), 
			CameraOrientation.BackRight => new Vector3(0f - pos.X, 0f - pos.Y, pos.Z), 
			CameraOrientation.BackLeft => new Vector3(0f - pos.Y, pos.X, pos.Z), 
			_ => pos, 
		};
	}

	public Rectangle GetRotatedRect(Rectangle originalRect)
	{
		return GetRotatedRect(originalRect, mOrientation);
	}

	public Rectangle GetRotatedRect(Rectangle originalRect, CameraOrientation orientation)
	{
		Rectangle result = new Rectangle(0, 0, 0, 0);
		Vector2[] array = new Vector2[2]
		{
			RotateMapVector(new Vector2(originalRect.X, originalRect.Y), orientation),
			RotateMapVector(new Vector2(originalRect.Right, originalRect.Bottom), orientation)
		};
		result.X = (int)Math.Min(array[0].X, array[1].X);
		result.Y = (int)Math.Min(array[0].Y, array[1].Y);
		result.Width = (int)Math.Max(array[0].X, array[1].X) - result.X;
		result.Height = (int)Math.Max(array[0].Y, array[1].Y) - result.Y;
		return result;
	}

	private int ScreenCoordYDelta()
	{
		Map map = GnomanEmpire.Instance.Map;
		return (int)(mZoom * (map.TileSet.mTileSize.Y + 4f));
	}

	public Vector3 PickCellToGround(bool pickFloor = true, bool checkGround = false)
	{
		return PickCellToGround(GnomanEmpire.Instance.InputManager.MousePosition, pickFloor, checkGround);
	}

	private Vector3 PickCellToGround(Vector2 mousePos, bool pickFloor = true, bool checkGround = false)
	{
		Map map = GnomanEmpire.Instance.Map;
		if (!pickFloor)
		{
			mousePos.Y += map.TileSet.mTileSize.Y * mZoom;
		}
		Vector3 vector = new Vector3(ScreenCoordsToIsoMapIndex(mousePos), (int)Level);
		int num = ScreenCoordYDelta();
		Vector2 vector2 = RotateMapVector(new Vector2(1f, 1f));
		MapCell cell = map.GetCell(vector);
		bool flag = ((vector2.X < 0f) ? (vector.X >= (float)map.mMapWidth) : (vector.X < 0f));
		bool flag2 = ((vector2.Y < 0f) ? (vector.Y >= (float)map.mMapHeight) : (vector.Y < 0f));
		int pickGuard = 0;
		int pickMaxSteps = map.mMapDepth + 8;
		while ((cell == null || (cell.IsAir() && cell.ProposedJob == null && !cell.HasAxle())) && (!flag || !flag2))
		{
			if (++pickGuard > pickMaxSteps)
			{
				FreezeWatchdog.BoundHit("Camera.PickCellToGround", pickGuard, "pos=" + vector);
				break;
			}
			if (vector.Z >= map.mMapDepth)
			{
				break;
			}
			if (checkGround && cell != null && cell.IsAir())
			{
				MapCell cell2 = map.GetCell(vector + Vector3.UnitZ);
				if (cell2 == null || cell.HasRampTop() || cell2.HasNaturalWall() || cell2.EmbeddedWall is ConstructedTerrain)
				{
					break;
				}
			}
			mousePos.Y -= num;
			vector = new Vector3(ScreenCoordsToIsoMapIndex(mousePos), vector.Z + 1f);
			flag = ((vector2.X < 0f) ? (vector.X >= (float)map.mMapWidth) : (vector.X < 0f));
			flag2 = ((vector2.Y < 0f) ? (vector.Y >= (float)map.mMapHeight) : (vector.Y < 0f));
			cell = map.GetCell(vector);
		}
		return vector;
	}

	public bool IsCellVisible(Vector3 pos)
	{
		if (pos.Z < (float)(int)mLevel)
		{
			return false;
		}
		GameSettings settings = GnomanEmpire.Instance.Settings;
		Vector2 position = MapIndexToScreenCoords(pos);
		Vector2 mousePos = Vector2.Transform(position, mTransform);
		if (mousePos.X < 0f || mousePos.Y < 0f || mousePos.X > (float)settings.ScreenWidth || mousePos.Y > (float)settings.ScreenHeight)
		{
			return false;
		}
		if (PickCellToGround(mousePos) == pos)
		{
			return true;
		}
		return false;
	}

	public float MappedDistanceFromCenterScreen(Vector3 pos)
	{
		if (pos.Z < (float)(int)mLevel)
		{
			return 0f;
		}
		GameSettings settings = GnomanEmpire.Instance.Settings;
		Vector2 position = MapIndexToScreenCoords(pos);
		Vector2 vector = Vector2.Transform(position, mTransform);
		if (vector.X < 0f || vector.Y < 0f || vector.X > (float)settings.ScreenWidth || vector.Y > (float)settings.ScreenHeight)
		{
			return 0f;
		}
		Vector2 vector2 = new Vector2((float)settings.ScreenWidth / 2f, (float)settings.ScreenHeight / 2f);
		float num = (vector - vector2).Length();
		float num2 = 1f - Math.Min(num / Math.Max(vector2.X, vector2.Y), 1f);
		if (num2 > 0.75f)
		{
			return 1f;
		}
		return num2 + 0.25f;
	}

	private void RotateCamera(bool right)
	{
		GameSettings settings = GnomanEmpire.Instance.Settings;
		Vector2 mousePos = new Vector2((float)settings.ScreenWidth * 0.5f, (float)settings.ScreenHeight * 0.5f);
		Vector2 vector = ScreenCoordsToIsoMapIndex(mousePos);
		Vector3 vector2 = PickCellToGround(mousePos);
		Vector2 vector3 = new Vector2(vector2.X, vector2.Y);
		Vector2 vector4 = vector3 - vector;
		if (right)
		{
			mOrientation = (CameraOrientation)((int)(mOrientation + 1) % 4);
			MoveTo(vector3 + new Vector2(0f - vector4.Y, vector4.X));
		}
		else
		{
			mOrientation = ((mOrientation == CameraOrientation.FrontLeft) ? CameraOrientation.BackLeft : (mOrientation - 1));
			MoveTo(vector3 + new Vector2(vector4.Y, 0f - vector4.X));
		}
	}

	private Vector2 HalfScreenSize()
	{
		GameSettings settings = GnomanEmpire.Instance.Settings;
		return new Vector2((float)settings.ScreenWidth / (2f * mZoom), (float)settings.ScreenHeight / (2f * mZoom));
	}

	public int LevelFromSurface()
	{
		return GnomanEmpire.Instance.Map.SurfaceLevel - (int)mLevel;
	}

	private float DesiredZoom()
	{
#if ANDROID
		if (mTouchZoom > 0f) return mTouchZoom;
#endif
		return mZoomLevels[mDesiredZoom];
	}

	public void MoveTo(Vector2 pos)
	{
		MoveTo(new Vector3(pos.X, pos.Y, (int)Level), stopFollowing: false, cancelSelection: false);
	}

	public void MoveTo(Vector3 pos, bool stopFollowing = true, bool cancelSelection = true)
	{
		if (stopFollowing)
		{
			mFollowTarget = null;
		}
		mLevel.Value = (int)pos.Z;
		mPosition = MapIndexToScreenCoords(pos);
		if (cancelSelection)
		{
			GnomanEmpire.Instance.Region.TileSelectionManager.ClearOrCancel();
		}
	}

	public Vector3 MapPosition()
	{
		GameSettings settings = GnomanEmpire.Instance.Settings;
		return new Vector3(ScreenCoordsToIsoMapIndex(new Vector2((float)settings.ScreenWidth * 0.5f, (float)settings.ScreenHeight * 0.5f)), (int)mLevel);
	}

	public string RotationSpriteSuffix(int objectOrientation)
	{
		return ((int)(objectOrientation + Orientation) % 4) switch
		{
			0 => "FL", 
			1 => "FR", 
			2 => "BR", 
			3 => "BL", 
			_ => "", 
		};
	}

	public string RotationSpriteSuffix(CameraOrientation objectOrientation)
	{
		return RotationSpriteSuffix((int)objectOrientation);
	}
}
