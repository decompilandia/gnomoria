using System;
using Game.GUI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using XnaInput;

namespace Game;

public class InputManager
{
	private XnaInput.InputManager mXnaInput;

	private Vector2 mMousePosition;

	private Vector2 mMouseDelta;

	private int mLastTraceX = int.MinValue;

	private int mLastTraceY = int.MinValue;

	private bool mLastTraceLeft;

	private bool mLastTraceRight;

	private bool mLastTraceMiddle;

	private string mLastTraceKeys = "";

	public float MouseX
	{
		get
		{
			return mXnaInput.Mouse.X();
		}
		set
		{
			mXnaInput.Mouse.X((int)value);
		}
	}

	public float MouseY
	{
		get
		{
			return mXnaInput.Mouse.Y();
		}
		set
		{
			mXnaInput.Mouse.Y((int)value);
		}
	}

	public Vector2 MousePosition
	{
		get
		{
			return mMousePosition;
		}
		set
		{
			MouseX = value.X;
			MouseY = value.Y;
		}
	}

	public float MouseDeltaX => mXnaInput.Mouse.DeltaX();

	public float MouseDeltaY => mXnaInput.Mouse.DeltaY();

	public Vector2 MouseDelta => mMouseDelta;

	public float MouseWheelDelta => mXnaInput.Mouse.DeltaScrollWheelValue();

	public InputManager()
	{
		mXnaInput = new XnaInput.InputManager();
		mMousePosition = new Vector2(0f, 0f);
		mMouseDelta = new Vector2(0f, 0f);
	}

	public void Update(GameTime gameTime)
	{
		mXnaInput.Update(gameTime);
		mMousePosition.X = mXnaInput.Mouse.X();
		mMousePosition.Y = mXnaInput.Mouse.Y();
		mMouseDelta.X = mXnaInput.Mouse.DeltaX();
		mMouseDelta.Y = mXnaInput.Mouse.DeltaY();
		if (Environment.GetEnvironmentVariable("GNOMORIA_TRACE_INPUT") == "1")
		{
			MouseState mouse = mXnaInput.Mouse.State;
			KeyboardState keyboard = mXnaInput.Keyboard.State;
			bool left = mouse.LeftButton == ButtonState.Pressed;
			bool right = mouse.RightButton == ButtonState.Pressed;
			bool middle = mouse.MiddleButton == ButtonState.Pressed;
			string keys = string.Join(",", keyboard.GetPressedKeys());
			if (mouse.X != mLastTraceX || mouse.Y != mLastTraceY || left != mLastTraceLeft || right != mLastTraceRight || middle != mLastTraceMiddle || keys != mLastTraceKeys)
			{
				Console.WriteLine($"[input] mouse=({mouse.X},{mouse.Y}) left={left} right={right} middle={middle} keys=[{keys}]");
				mLastTraceX = mouse.X;
				mLastTraceY = mouse.Y;
				mLastTraceLeft = left;
				mLastTraceRight = right;
				mLastTraceMiddle = middle;
				mLastTraceKeys = keys;
			}
		}
	}

	public static MouseButtons SwapButton(MouseButtons button)
	{
		return button;
	}

	public bool IsPressed(MouseButtons button)
	{
		return mXnaInput.Mouse.JustPressed((MouseHelper.Button)SwapButton(button))() == 1f;
	}

	public bool IsReleased(MouseButtons button)
	{
		return mXnaInput.Mouse.JustReleased((MouseHelper.Button)SwapButton(button))() == 1f;
	}

	public bool IsUp(MouseButtons button)
	{
		return mXnaInput.Mouse.Up((MouseHelper.Button)SwapButton(button))() == 1f;
	}

	public bool IsDown(MouseButtons button)
	{
		return mXnaInput.Mouse.Down((MouseHelper.Button)SwapButton(button))() == 1f;
	}

	public Keys[] GetPressedKeys()
	{
		return mXnaInput.Keyboard.GetPressedKeys();
	}

	public bool IsPressed(Keys key)
	{
		return mXnaInput.Keyboard.JustPressed(key);
	}

	public bool IsReleased(Keys key)
	{
		return mXnaInput.Keyboard.JustReleased(key);
	}

	public bool IsUp(Keys key)
	{
		return mXnaInput.Keyboard.Up(key);
	}

	public bool IsDown(Keys key)
	{
		return mXnaInput.Keyboard.Down(key);
	}

	public void AssignAction(KeyboardActions action, Keys key)
	{
		if (action >= KeyboardActions.PanCameraUp && action <= KeyboardActions.PanCameraRight)
		{
			mXnaInput.AssignControl(action.ToString(), mXnaInput.Keyboard.DownDelegate(key));
		}
		else
		{
			mXnaInput.AssignControl(action.ToString(), mXnaInput.Keyboard.JustPressedDelegate(key));
		}
	}

	public void AssignAction(KeyboardActions action, Keys held, Keys pressed)
	{
		if (action >= KeyboardActions.PanCameraUp && action <= KeyboardActions.PanCameraRight)
		{
			mXnaInput.AssignControl(action.ToString(), mXnaInput.Keyboard.TwoKeyDown(held, pressed));
		}
		else
		{
			mXnaInput.AssignControl(action.ToString(), mXnaInput.Keyboard.TwoKeyJustPressedDelegate(held, pressed));
		}
	}

	public bool IsActionFired(KeyboardActions action)
	{
		InGameHUD hUD = GnomanEmpire.Instance.GuiManager.HUD;
		if (hUD != null && hUD.ActiveWindow != null)
		{
			return false;
		}
		return mXnaInput.ControlState(PlayerIndex.One, action.ToString()) == 1f;
	}
}
