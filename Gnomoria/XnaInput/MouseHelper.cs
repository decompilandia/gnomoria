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

	private static MouseState _androidState;

	private static readonly Queue<MouseState> _androidStates = new Queue<MouseState>();

	private static int _displayWidth;

	private static int _displayHeight;

	public static MouseState AndroidState => _androidState;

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
	private void UpdateFromTouch()
	{
		TouchCollection touches = TouchPanel.GetState();
		TouchLocation? activeTouch = null;
		foreach (TouchLocation touch in touches)
		{
			if (touch.Id == _trackedTouchId)
			{
				activeTouch = touch;
				break;
			}
			if (_trackedTouchId == -1 && touch.State == TouchLocationState.Pressed)
			{
				activeTouch = touch;
				_trackedTouchId = touch.Id;
				break;
			}
		}
		if (activeTouch.HasValue)
		{
			TouchLocation touch = activeTouch.Value;
			bool released = touch.State == TouchLocationState.Released || touch.State == TouchLocationState.Invalid;
			MapTouchPosition(touch.Position);
			if (released && _previousState.LeftButton == ButtonState.Released)
			{
				CompleteTapAfterRelease();
				return;
			}
			_touchDown = !released && (touch.State == TouchLocationState.Pressed || touch.State == TouchLocationState.Moved);
			if (released)
			{
				_trackedTouchId = -1;
			}
		}
		else
		{
			_touchDown = false;
			_trackedTouchId = -1;
		}
		PublishState();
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
