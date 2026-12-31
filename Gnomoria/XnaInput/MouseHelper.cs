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

	private int _pinchZoomSteps;

	private static MouseState _androidState;

	private static readonly Queue<MouseState> _androidStates = new Queue<MouseState>();

	private static int _displayWidth;

	private static int _displayHeight;

	public static MouseState AndroidState => _androidState;

	public static Vector2 PanDelta { get; private set; }

	public static int ZoomSteps { get; private set; }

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
		PanDelta = Vector2.Zero;
		ZoomSteps = 0;
		SingleTouchPan = false;
		GestureActive = false;
		MultiTouchActive = _multiTouchGesture;
		TouchCollection touches = TouchPanel.GetState();
		TouchLocation? activeTouch = FindTouch(touches, _trackedTouchId);
		TouchLocation? secondTouch = FindTouch(touches, _trackedSecondTouchId);
		if (activeTouch.HasValue && TouchFilter != null && TouchFilter(activeTouch.Value.Position))
		{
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
		if (!secondTouch.HasValue && touches.Count >= 2)
		{
			foreach (TouchLocation touch in touches)
			{
				if (touch.Id != _trackedTouchId && touch.State == TouchLocationState.Pressed)
				{
					secondTouch = touch;
					_trackedSecondTouchId = touch.Id;
					break;
				}
			}
		}
		if (activeTouch.HasValue && secondTouch.HasValue)
		{
			Vector2 first = activeTouch.Value.Position;
			Vector2 second = secondTouch.Value.Position;
			Vector2 centroid = (first + second) * 0.5f;
			float distance = Vector2.Distance(first, second);
			if (!_multiTouchGesture)
			{
				_multiTouchGesture = true;
				_previousCentroid = centroid;
				_previousPinchDistance = distance;
				_pinchZoomSteps = 0;
				_touchDown = false;
			}
			else
			{
				PanDelta = ScaleGestureDelta(centroid - _previousCentroid);
				UpdatePinch(distance);
				_previousCentroid = centroid;
			}
			MapTouchPosition(centroid);
			GestureActive = true;
			PublishState();
			return;
		}
		if (_multiTouchGesture)
		{
			if (!activeTouch.HasValue)
			{
				ResetGesture();
			}
			_touchDown = false;
			PublishState();
			return;
		}
		if (activeTouch.HasValue)
		{
			TouchLocation touch = activeTouch.Value;
			bool released = touch.State == TouchLocationState.Released || touch.State == TouchLocationState.Invalid;
			MapTouchPosition(touch.Position);
		GestureActive = !released;
			if (released)
			{
				_touchDown = _previousState.LeftButton == ButtonState.Released;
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
			if (_previousState.LeftButton == ButtonState.Pressed)
			{
				SingleTouchPan = CanPanWithOneFinger();
			}
		}
		else
		{
			_touchDown = false;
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

	private static TouchLocation? FindNewTouch(TouchCollection touches)
	{
		foreach (TouchLocation touch in touches)
		{
			if (touch.State == TouchLocationState.Pressed)
			{
				if (TouchFilter != null && TouchFilter(touch.Position))
				{
					continue;
				}
				return touch;
			}
		}
		return null;
	}

	private bool CanPanWithOneFinger()
	{
		GnomanEmpire game = GnomanEmpire.Instance;
		return game.IsSinglePlayer() && game.Region.TileSelectionManager.NextJob == GameLibrary.JobType.Invalid;
	}

	private void UpdatePinch(float distance)
	{
		if (_previousPinchDistance < 16f)
		{
			_previousPinchDistance = distance;
			return;
		}
		int steps = (int)Math.Floor(Math.Log(distance / _previousPinchDistance, 2.0));
		if (steps != _pinchZoomSteps)
		{
			ZoomSteps = Math.Sign(steps - _pinchZoomSteps);
			_pinchZoomSteps = steps;
		}
	}

	private Vector2 ScaleGestureDelta(Vector2 delta)
	{
		PresentationParameters presentation = GnomanEmpire.Instance.GraphicsDevice.PresentationParameters;
		return new Vector2(ScaleToBackBuffer(delta.X, _displayWidth, presentation.BackBufferWidth), ScaleToBackBuffer(delta.Y, _displayHeight, presentation.BackBufferHeight));
	}

	private void ResetGesture()
	{
		_trackedTouchId = -1;
		_trackedSecondTouchId = -1;
		_multiTouchGesture = false;
		_touchDown = false;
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
