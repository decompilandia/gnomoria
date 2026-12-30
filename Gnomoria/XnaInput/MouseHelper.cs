using System;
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
		if (touches.Count > 0)
		{
			TouchLocation touch = touches[0];
			_touchX = (int)touch.Position.X;
			_touchY = (int)touch.Position.Y;
			_touchDown = touch.State == TouchLocationState.Pressed || touch.State == TouchLocationState.Moved;
		}
		else
		{
			_touchDown = false;
		}
		_state = MakeState();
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
