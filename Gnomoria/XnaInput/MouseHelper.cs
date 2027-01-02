using System;
using System.Collections.Generic;
using Game;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
#if ANDROID
using Microsoft.Xna.Framework.Input.Touch;
#endif

namespace XnaInput;

public class MouseHelper
{
	public enum Button
	{
		Left,
		Right,
		Middle,
		XButton1,
		XButton2
	}

	private MouseState _previousState;

	private MouseState _state;

#if ANDROID
	private int _touchX;

	private int _touchY;

	private bool _touchDown;

	private int _trackedTouchId = -1;

	private int _trackedSecondTouchId = -1;

	private bool _multiTouchGesture;

	private Vector2 _previousCentroid;

	private float _previousPinchDistance;

	private bool _suppressTouchUntilRelease;

	private bool _singleTouchPanValid;

	private Vector2 _singleTouchPanLast;

	private Vector2 _worldTouchStart;

	private bool _worldTouchMoved;

	/// <summary>Sticky through release: a pan/pinch can never become a world tap.</summary>
	public static bool WorldTouchCanceled { get; private set; }

	private static MouseState _androidState;

	private static readonly Queue<MouseState> _androidStates = new Queue<MouseState>();

	private readonly HashSet<int> _blockedTouchIds = new HashSet<int>();

	private static int _displayWidth;

	private static int _displayHeight;

	public static MouseState AndroidState => _androidState;

	/// <summary>
	/// Single per-frame snapshot of TouchPanel.GetState(). MonoGame ages touches
	/// (Pressed -> Moved, Released -> removed) on every GetState call, so the
	/// whole game must share one poll per frame (MouseHelper.Update does it).
	/// </summary>
	public static TouchCollection CurrentTouches { get; private set; }

	public static Vector2 PanDelta { get; private set; }

	public static float PinchScale { get; private set; } = 1f;

	/// <summary>Current two-finger center in backbuffer pixels, without rounding.</summary>
	public static Vector2 TouchCentroid { get; private set; }

	public static bool MultiTouchActive { get; private set; }

#if ANDROID
	/// <summary>Mobile UI hook: returns true when a touch belongs to the mobile chrome/page/sheet.</summary>
	public static Func<Vector2, bool> TouchFilter { get; set; }
#endif

	public static bool SingleTouchPan { get; private set; }

	public static bool GestureActive { get; private set; }

	public static bool TryDequeueAndroidState(out MouseState state)
	{
		if (_androidStates.Count == 0)
		{
			state = default(MouseState);
			return false;
		}
		state = _androidStates.Dequeue();
		return true;
	}

	public static void ConfigureTouchMapping(GraphicsDevice graphicsDevice)
	{
		_displayWidth = Gnomoria.Android.AndroidDisplay.Width;
		_displayHeight = Gnomoria.Android.AndroidDisplay.Height;
		if (_displayWidth <= 0 || _displayHeight <= 0)
		{
			Rectangle clientBounds = GnomanEmpire.Instance.Window.ClientBounds;
			_displayWidth = clientBounds.Width;
			_displayHeight = clientBounds.Height;
		}
		TouchPanel.DisplayWidth = _displayWidth;
		TouchPanel.DisplayHeight = _displayHeight;
		TouchPanel.DisplayOrientation = graphicsDevice.PresentationParameters.DisplayOrientation;
	}
#endif

	public MouseState PreviousState => _previousState;

	public MouseState State => _state;

	public void Update()
	{
		_previousState = State;
#if ANDROID
		UpdateFromTouch();
#else
		_state = Mouse.GetState();
#endif
	}

#if ANDROID
	// Toque emulado como mouse: primeiro dedo = botao esquerdo.
	// Um dedo arrasta o mapa sem ferramenta; dois dedos sempre arrastam/pinçam.
	private void UpdateFromTouch()
	{
		ProcessTouches(TouchPanel.GetState());
	}

	private void ProcessTouches(TouchCollection touches)
	{
		PanDelta = Vector2.Zero;
		PinchScale = 1f;
		SingleTouchPan = false;
		GestureActive = false;
		MultiTouchActive = _multiTouchGesture;
		CurrentTouches = touches;
		PruneBlockedTouches(touches);
		foreach (TouchLocation touch in touches)
		{
			if (touch.State == TouchLocationState.Pressed && TouchFilter != null && TouchFilter(touch.Position))
			{
				_blockedTouchIds.Add(touch.Id);
			}
		}
		if (_suppressTouchUntilRelease)
		{
			_suppressTouchUntilRelease = HasDownTouches(touches);
			_touchDown = false;
			_singleTouchPanValid = false;
			PublishState();
			return;
		}
		int previousFirstId = _trackedTouchId;
		int previousSecondId = _trackedSecondTouchId;
		TouchLocation? activeTouch = FindTouch(touches, _trackedTouchId);
		if (activeTouch.HasValue && _blockedTouchIds.Contains(activeTouch.Value.Id))
		{
			_trackedTouchId = -1;
			activeTouch = null;
		}
		if (!activeTouch.HasValue)
		{
			activeTouch = FindNewTouch(touches);
			if (activeTouch.HasValue)
			{
				_trackedTouchId = activeTouch.Value.Id;
			}
		}
		TouchLocation? secondTouch = FindTouch(touches, _trackedSecondTouchId);
		if (secondTouch.HasValue && (secondTouch.Value.Id == _trackedTouchId || _blockedTouchIds.Contains(secondTouch.Value.Id)))
		{
			_trackedSecondTouchId = -1;
			secondTouch = null;
		}
		if (!secondTouch.HasValue && activeTouch.HasValue)
		{
			secondTouch = FindSecondTouch(touches, _trackedTouchId);
			if (secondTouch.HasValue)
			{
				_trackedSecondTouchId = secondTouch.Value.Id;
			}
		}
		if (activeTouch.HasValue && secondTouch.HasValue && IsDown(activeTouch.Value) && IsDown(secondTouch.Value))
		{
			WorldTouchCanceled = true;
			Vector2 first = activeTouch.Value.Position;
			Vector2 second = secondTouch.Value.Position;
			Vector2 centroid = (first + second) * 0.5f;
			float distance = Vector2.Distance(first, second);
			// A replacement finger establishes a new baseline, just like entry.
			if (!_multiTouchGesture || previousFirstId != _trackedTouchId || previousSecondId != _trackedSecondTouchId)
			{
				_multiTouchGesture = true;
				_previousCentroid = centroid;
				_previousPinchDistance = distance;
				_singleTouchPanValid = false;
				_touchDown = false;
			}
			else
			{
				PanDelta = ScaleGestureDelta(centroid - _previousCentroid);
				UpdatePinch(distance);
				_previousCentroid = centroid;
			}
			MultiTouchActive = true;
			TouchCentroid = ScaleGestureDelta(centroid);
			MapTouchPosition(centroid);
			GestureActive = true;
			PublishState();
			return;
		}
		if (_multiTouchGesture)
		{
			ResetGesture();
			_suppressTouchUntilRelease = HasDownTouches(touches);
			MultiTouchActive = false;
			_touchDown = false;
			PublishState();
			return;
		}
		if (activeTouch.HasValue)
		{
			TouchLocation touch = activeTouch.Value;
			bool released = touch.State == TouchLocationState.Released || touch.State == TouchLocationState.Invalid;
			MapTouchPosition(touch.Position);
			Vector2 mapped = new Vector2(_touchX, _touchY);
			if (touch.State == TouchLocationState.Pressed)
			{
				_worldTouchStart = mapped;
				_worldTouchMoved = false;
				WorldTouchCanceled = false;
			}
			float slop = 12f * GnomanEmpire.Instance.Settings.UIScale;
			if (Vector2.DistanceSquared(mapped, _worldTouchStart) > slop * slop) _worldTouchMoved = true;
			if (_worldTouchMoved && CanPanWithOneFinger()) WorldTouchCanceled = true;
			GestureActive = !released;
			if (released)
			{
				_touchDown = _previousState.LeftButton == ButtonState.Released;
				_singleTouchPanValid = false;
				_trackedTouchId = -1;
				if (_touchDown)
				{
					CompleteTapAfterRelease();
				}
				else
				{
					PublishState();
				}
				return;
			}
			_touchDown = true;
			SingleTouchPan = CanPanWithOneFinger() && _worldTouchMoved;
			if (SingleTouchPan)
			{
				if (_singleTouchPanValid)
				{
					PanDelta = mapped - _singleTouchPanLast;
				}
				_singleTouchPanLast = mapped;
				_singleTouchPanValid = true;
			}
			else
			{
				_singleTouchPanValid = false;
			}
		}
		else
		{
			_touchDown = false;
			_singleTouchPanValid = false;
			_trackedTouchId = -1;
		}
		PublishState();
	}

	private static TouchLocation? FindTouch(TouchCollection touches, int id)
	{
		if (id < 0)
		{
			return null;
		}
		foreach (TouchLocation touch in touches)
		{
			if (touch.Id == id)
			{
				return touch;
			}
		}
		return null;
	}

	private static bool IsDown(TouchLocation touch)
	{
		return touch.State == TouchLocationState.Pressed || touch.State == TouchLocationState.Moved;
	}

	private static bool HasDownTouches(TouchCollection touches)
	{
		foreach (TouchLocation touch in touches)
			if (IsDown(touch)) return true;
		return false;
	}

	private void PruneBlockedTouches(TouchCollection touches)
	{
		if (_blockedTouchIds.Count == 0)
		{
			return;
		}
		List<int> stale = null;
		foreach (int id in _blockedTouchIds)
		{
			bool stillDown = false;
			foreach (TouchLocation touch in touches)
			{
				if (touch.Id == id && IsDown(touch))
				{
					stillDown = true;
					break;
				}
			}
			if (!stillDown)
			{
				if (stale == null)
				{
					stale = new List<int>();
				}
				stale.Add(id);
			}
		}
		if (stale != null)
		{
			foreach (int id2 in stale)
			{
				_blockedTouchIds.Remove(id2);
			}
		}
	}

	private TouchLocation? FindNewTouch(TouchCollection touches)
	{
		if (_blockedTouchIds.Count > 0)
		{
			return null;
		}
		foreach (TouchLocation touch in touches)
		{
			if (IsDown(touch) && !_blockedTouchIds.Contains(touch.Id))
			{
				return touch;
			}
		}
		return null;
	}

	private TouchLocation? FindSecondTouch(TouchCollection touches, int activeId)
	{
		foreach (TouchLocation touch in touches)
		{
			if (touch.Id != activeId && IsDown(touch) && !_blockedTouchIds.Contains(touch.Id))
			{
				return touch;
			}
		}
		return null;
	}

	private bool CanPanWithOneFinger()
	{
		GnomanEmpire game = GnomanEmpire.Instance;
		if (!game.IsSinglePlayer() || game.Region?.TileSelectionManager == null)
		{
			return false;
		}
		return game.Region.TileSelectionManager.NextJob == GameLibrary.JobType.Invalid;
	}

	private void UpdatePinch(float distance)
	{
		// Rebase at near-coincident fingers; never divide by a tiny distance.
		if (_previousPinchDistance >= 16f && distance >= 16f)
			PinchScale = distance / _previousPinchDistance;
		_previousPinchDistance = distance;
	}

	private Vector2 ScaleGestureDelta(Vector2 delta)
	{
		PresentationParameters presentation = GnomanEmpire.Instance.GraphicsDevice.PresentationParameters;
		// Deltas are signed and fractional: position clamping loses left/up pan.
		if (_displayWidth <= 0 || _displayHeight <= 0) return Vector2.Zero;
		return new Vector2(delta.X * presentation.BackBufferWidth / _displayWidth,
			delta.Y * presentation.BackBufferHeight / _displayHeight);
	}

	private void ResetGesture()
	{
		_trackedTouchId = -1;
		_trackedSecondTouchId = -1;
		_multiTouchGesture = false;
		_touchDown = false;
		_singleTouchPanValid = false;
	}

	private void CompleteTapAfterRelease()
	{
		_touchDown = true;
		PublishState();
		_touchDown = false;
		PublishState();
		_trackedTouchId = -1;
	}

	private void PublishState()
	{
		_state = MakeState();
		if (_state != _androidState)
		{
			_androidStates.Enqueue(_state);
		}
		_androidState = _state;
	}

	private void MapTouchPosition(Vector2 position)
	{
		PresentationParameters presentation = GnomanEmpire.Instance.GraphicsDevice.PresentationParameters;
		_touchX = ScaleToBackBuffer(position.X, _displayWidth, presentation.BackBufferWidth);
		_touchY = ScaleToBackBuffer(position.Y, _displayHeight, presentation.BackBufferHeight);
	}

	private static int ScaleToBackBuffer(float position, int displaySize, int backBufferSize)
	{
		if (displaySize <= 0 || backBufferSize <= 0)
		{
			return 0;
		}
		return (int)MathHelper.Clamp(position * backBufferSize / displaySize, 0f, backBufferSize - 1);
	}

	private MouseState MakeState()
	{
		ButtonState left = _touchDown ? ButtonState.Pressed : ButtonState.Released;
		return new MouseState(_touchX, _touchY, 0, left, ButtonState.Released, ButtonState.Released, ButtonState.Released, ButtonState.Released);
	}
#endif

	public float X()
	{
		return State.X;
	}

	public void X(int x)
	{
#if ANDROID
		_touchX = x;
		_state = MakeState();
#else
		Mouse.SetPosition(x, (int)Y());
#endif
	}

	public float Y()
	{
		return State.Y;
	}

	public void Y(int y)
	{
#if ANDROID
		_touchY = y;
		_state = MakeState();
#else
		Mouse.SetPosition((int)X(), y);
#endif
	}

	public float ScrollWheelValue()
	{
		return State.ScrollWheelValue;
	}

	public float DeltaX()
	{
		return State.X - PreviousState.X;
	}

	public float DeltaY()
	{
		return State.Y - PreviousState.Y;
	}

	public float DeltaScrollWheelValue()
	{
		return State.ScrollWheelValue - PreviousState.ScrollWheelValue;
	}

	public InputMethod JustPressed(Button button)
	{
		return button switch
		{
			Button.Left => () => (PreviousState.LeftButton == ButtonState.Released && State.LeftButton == ButtonState.Pressed) ? 1f : 0f, 
			Button.Middle => () => (PreviousState.MiddleButton == ButtonState.Released && State.MiddleButton == ButtonState.Pressed) ? 1f : 0f, 
			Button.Right => () => (PreviousState.RightButton == ButtonState.Released && State.RightButton == ButtonState.Pressed) ? 1f : 0f, 
			Button.XButton1 => () => (PreviousState.XButton1 == ButtonState.Released && State.XButton1 == ButtonState.Pressed) ? 1f : 0f, 
			Button.XButton2 => () => (PreviousState.XButton2 == ButtonState.Released && State.XButton2 == ButtonState.Pressed) ? 1f : 0f, 
			_ => throw new Exception("No delegate could be found that matched your input"), 
		};
	}

	public InputMethod JustReleased(Button button)
	{
		return button switch
		{
			Button.Left => () => (PreviousState.LeftButton == ButtonState.Pressed && State.LeftButton == ButtonState.Released) ? 1f : 0f, 
			Button.Middle => () => (PreviousState.MiddleButton == ButtonState.Pressed && State.MiddleButton == ButtonState.Released) ? 1f : 0f, 
			Button.Right => () => (PreviousState.RightButton == ButtonState.Pressed && State.RightButton == ButtonState.Released) ? 1f : 0f, 
			Button.XButton1 => () => (PreviousState.XButton1 == ButtonState.Pressed && State.XButton1 == ButtonState.Released) ? 1f : 0f, 
			Button.XButton2 => () => (PreviousState.XButton2 == ButtonState.Pressed && State.XButton2 == ButtonState.Released) ? 1f : 0f, 
			_ => throw new Exception("No delegate could be found that matched your input"), 
		};
	}

	public InputMethod Down(Button button)
	{
		return button switch
		{
			Button.Left => () => (State.LeftButton == ButtonState.Pressed) ? 1f : 0f, 
			Button.Middle => () => (State.MiddleButton == ButtonState.Pressed) ? 1f : 0f, 
			Button.Right => () => (State.RightButton == ButtonState.Pressed) ? 1f : 0f, 
			Button.XButton1 => () => (State.XButton1 == ButtonState.Pressed) ? 1f : 0f, 
			Button.XButton2 => () => (State.XButton2 == ButtonState.Pressed) ? 1f : 0f, 
			_ => throw new Exception("No delegate could be found that matched your input"), 
		};
	}

	public InputMethod Up(Button button)
	{
		return button switch
		{
			Button.Left => () => (State.LeftButton == ButtonState.Released) ? 1f : 0f, 
			Button.Middle => () => (State.MiddleButton == ButtonState.Released) ? 1f : 0f, 
			Button.Right => () => (State.RightButton == ButtonState.Released) ? 1f : 0f, 
			Button.XButton1 => () => (State.XButton1 == ButtonState.Released) ? 1f : 0f, 
			Button.XButton2 => () => (State.XButton2 == ButtonState.Released) ? 1f : 0f, 
			_ => throw new Exception("No delegate could be found that matched your input"), 
		};
	}
}
