using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using SDL2;

namespace Game.GUI.Controls;

public class InputSystem : Disposable
{
	private class InputKey
	{
		public Keys Key = Keys.None;

		public bool Pressed = false;

		public double Countdown = 500.0;
	}

	private class InputMouseButton
	{
		public MouseButton Button = MouseButton.None;

		public bool Pressed = false;

		public double Countdown = 500.0;

		public InputMouseButton()
		{
		}

		public InputMouseButton(MouseButton button)
		{
			Button = button;
		}
	}

	private class InputMouse
	{
		public MouseState State = default(MouseState);

		public Point Position = new Point(0, 0);
	}

	private class InputGamePadButton
	{
		public GamePadButton Button = GamePadButton.None;

		public bool Pressed = false;

		public double Countdown = 500.0;

		public InputGamePadButton()
		{
		}

		public InputGamePadButton(GamePadButton button)
		{
			Button = button;
		}
	}

	private const int RepeatDelay = 500;

	private const int RepeatRate = 50;

	private float ClickThreshold = 0.5f;

	private List<InputKey> keys = new List<InputKey>();

	private List<InputMouseButton> mouseButtons = new List<InputMouseButton>();

	private List<InputGamePadButton> gamePadButtons = new List<InputGamePadButton>();

	private MouseState mouseState = default(MouseState);

	private GamePadState gamePadState = default(GamePadState);

	private Manager manager = null;

	private InputOffset inputOffset = new InputOffset(0, 0, 1f, 1f);

	private InputMethods inputMethods = InputMethods.All;

	private ActivePlayer activePlayer = ActivePlayer.None;

	public virtual InputOffset InputOffset
	{
		get
		{
			return inputOffset;
		}
		set
		{
			inputOffset = value;
		}
	}

	public virtual InputMethods InputMethods
	{
		get
		{
			return inputMethods;
		}
		set
		{
			inputMethods = value;
		}
	}

	public virtual ActivePlayer ActivePlayer
	{
		get
		{
			return activePlayer;
		}
		set
		{
			activePlayer = value;
		}
	}

	public event KeyEventHandler KeyDown;

	public event KeyEventHandler KeyPress;

	public event KeyEventHandler KeyUp;

	public event MouseEventHandler MouseDown;

	public event MouseEventHandler MousePress;

	public event MouseEventHandler MouseUp;

	public event MouseEventHandler MouseMove;

	public event MouseEventHandler MouseWheel;

	public event GamePadEventHandler GamePadUp;

	public event GamePadEventHandler GamePadDown;

	public event GamePadEventHandler GamePadPress;

	public event GamePadEventHandler GamePadMove;

	public InputSystem(Manager manager, InputOffset offset)
	{
		inputOffset = offset;
		this.manager = manager;
	}

	public InputSystem(Manager manager)
		: this(manager, new InputOffset(0, 0, 1f, 1f))
	{
	}

	public virtual void Initialize()
	{
		keys.Clear();
		mouseButtons.Clear();
		gamePadButtons.Clear();
		string[] names = Enum.GetNames(typeof(Keys));
		foreach (string value in names)
		{
			InputKey inputKey = new InputKey();
			inputKey.Key = (Keys)Enum.Parse(typeof(Keys), value);
			keys.Add(inputKey);
		}
		names = Enum.GetNames(typeof(MouseButton));
		foreach (string value in names)
		{
			InputMouseButton inputMouseButton = new InputMouseButton();
			inputMouseButton.Button = (MouseButton)Enum.Parse(typeof(MouseButton), value);
			mouseButtons.Add(inputMouseButton);
		}
		names = Enum.GetNames(typeof(GamePadButton));
		foreach (string value in names)
		{
			InputGamePadButton inputGamePadButton = new InputGamePadButton();
			inputGamePadButton.Button = (GamePadButton)Enum.Parse(typeof(GamePadButton), value);
			gamePadButtons.Add(inputGamePadButton);
		}
	}

	public virtual void SendMouseState(MouseState state, GameTime gameTime)
	{
		UpdateMouse(state, gameTime);
	}

	public virtual void SendKeyboardState(KeyboardState state, GameTime gameTime)
	{
		UpdateKeys(state, gameTime);
	}

	public virtual void SendGamePadState(PlayerIndex playerIndex, GamePadState state, GameTime gameTime)
	{
		UpdateGamePad(playerIndex, state, gameTime);
	}

	public virtual void Update(GameTime gameTime)
	{
		_ = manager.UseGuide;
		bool flag = 0 == 0;
#if ANDROID
		MouseState state = XnaInput.MouseHelper.AndroidState;
#else
		MouseState state = CheckOSMouseButtonSwap(Mouse.GetState());
#endif
		KeyboardState state2 = Keyboard.GetState(PlayerIndex.One);
		if ((inputMethods & InputMethods.Mouse) == InputMethods.Mouse)
		{
#if ANDROID
			while (XnaInput.MouseHelper.TryDequeueAndroidState(out MouseState touchState))
			{
				UpdateMouse(touchState, gameTime);
			}
#else
			UpdateMouse(state, gameTime);
#endif
		}
		if ((inputMethods & InputMethods.Keyboard) == InputMethods.Keyboard)
		{
			UpdateKeys(state2, gameTime);
		}
		if ((inputMethods & InputMethods.GamePad) == InputMethods.GamePad)
		{
			PlayerIndex playerIndex = PlayerIndex.One;
			GamePadState state3 = GamePad.GetState(playerIndex);
			UpdateGamePad(playerIndex, state3, gameTime);
		}
	}

	private MouseState CheckOSMouseButtonSwap(MouseState mouseState)
	{
		return mouseState;
	}

	private ButtonState GetVectorState(GamePadButton button, GamePadState state)
	{
		ButtonState buttonState = ButtonState.Released;
		bool flag = false;
		float clickThreshold = ClickThreshold;
		switch (button)
		{
		case GamePadButton.LeftStickLeft:
			flag = state.ThumbSticks.Left.X < 0f - clickThreshold;
			break;
		case GamePadButton.LeftStickRight:
			flag = state.ThumbSticks.Left.X > clickThreshold;
			break;
		case GamePadButton.LeftStickUp:
			flag = state.ThumbSticks.Left.Y > clickThreshold;
			break;
		case GamePadButton.LeftStickDown:
			flag = state.ThumbSticks.Left.Y < 0f - clickThreshold;
			break;
		case GamePadButton.RightStickLeft:
			flag = state.ThumbSticks.Right.X < 0f - clickThreshold;
			break;
		case GamePadButton.RightStickRight:
			flag = state.ThumbSticks.Right.X > clickThreshold;
			break;
		case GamePadButton.RightStickUp:
			flag = state.ThumbSticks.Right.Y > clickThreshold;
			break;
		case GamePadButton.RightStickDown:
			flag = state.ThumbSticks.Right.Y < 0f - clickThreshold;
			break;
		case GamePadButton.LeftTrigger:
			flag = state.Triggers.Left > clickThreshold;
			break;
		case GamePadButton.RightTrigger:
			flag = state.Triggers.Right > clickThreshold;
			break;
		}
		return flag ? ButtonState.Pressed : ButtonState.Released;
	}

	private void UpdateGamePad(PlayerIndex playerIndex, GamePadState state, GameTime gameTime)
	{
		GamePadEventArgs e = new GamePadEventArgs(playerIndex);
		if (state.ThumbSticks.Left != gamePadState.ThumbSticks.Left || state.ThumbSticks.Right != gamePadState.ThumbSticks.Right || state.Triggers.Left != gamePadState.Triggers.Left || state.Triggers.Right != gamePadState.Triggers.Right)
		{
			BuildGamePadEvent(state, GamePadButton.None, ref e);
			if (this.GamePadMove != null)
			{
				this.GamePadMove(this, e);
			}
		}
		foreach (InputGamePadButton gamePadButton in gamePadButtons)
		{
			ButtonState buttonState = ButtonState.Released;
			if (gamePadButton.Button == GamePadButton.None)
			{
				continue;
			}
			buttonState = ((gamePadButton.Button == GamePadButton.A) ? state.Buttons.A : ((gamePadButton.Button == GamePadButton.B) ? state.Buttons.B : ((gamePadButton.Button == GamePadButton.Back) ? state.Buttons.Back : ((gamePadButton.Button == GamePadButton.Down) ? state.DPad.Down : ((gamePadButton.Button == GamePadButton.Left) ? state.DPad.Left : ((gamePadButton.Button == GamePadButton.Right) ? state.DPad.Right : ((gamePadButton.Button == GamePadButton.Start) ? state.Buttons.Start : ((gamePadButton.Button == GamePadButton.Up) ? state.DPad.Up : ((gamePadButton.Button == GamePadButton.X) ? state.Buttons.X : ((gamePadButton.Button == GamePadButton.Y) ? state.Buttons.Y : ((gamePadButton.Button == GamePadButton.BigButton) ? state.Buttons.BigButton : ((gamePadButton.Button == GamePadButton.LeftShoulder) ? state.Buttons.LeftShoulder : ((gamePadButton.Button == GamePadButton.RightShoulder) ? state.Buttons.RightShoulder : ((gamePadButton.Button == GamePadButton.LeftStick) ? state.Buttons.LeftStick : ((gamePadButton.Button != GamePadButton.RightStick) ? GetVectorState(gamePadButton.Button, state) : state.Buttons.RightStick)))))))))))))));
			bool flag = buttonState == ButtonState.Pressed;
			if (flag)
			{
				double totalMilliseconds = gameTime.ElapsedGameTime.TotalMilliseconds;
				if (flag)
				{
					gamePadButton.Countdown -= totalMilliseconds;
				}
			}
			if (flag && !gamePadButton.Pressed)
			{
				gamePadButton.Pressed = true;
				BuildGamePadEvent(state, gamePadButton.Button, ref e);
				if (this.GamePadDown != null)
				{
					this.GamePadDown(this, e);
				}
				if (this.GamePadPress != null)
				{
					this.GamePadPress(this, e);
				}
			}
			else if (!flag && gamePadButton.Pressed)
			{
				gamePadButton.Pressed = false;
				gamePadButton.Countdown = 500.0;
				BuildGamePadEvent(state, gamePadButton.Button, ref e);
				if (this.GamePadUp != null)
				{
					this.GamePadUp(this, e);
				}
			}
			else if (gamePadButton.Pressed && gamePadButton.Countdown < 0.0)
			{
				e.Button = gamePadButton.Button;
				gamePadButton.Countdown = 50.0;
				BuildGamePadEvent(state, gamePadButton.Button, ref e);
				if (this.GamePadPress != null)
				{
					this.GamePadPress(this, e);
				}
			}
		}
		gamePadState = state;
	}

	private void BuildGamePadEvent(GamePadState state, GamePadButton button, ref GamePadEventArgs e)
	{
		e.State = state;
		e.Button = button;
		e.Vectors.LeftStick = new Vector2(state.ThumbSticks.Left.X, state.ThumbSticks.Left.Y);
		e.Vectors.RightStick = new Vector2(state.ThumbSticks.Right.X, state.ThumbSticks.Right.Y);
		e.Vectors.LeftTrigger = state.Triggers.Left;
		e.Vectors.RightTrigger = state.Triggers.Right;
	}

	private void UpdateKeys(KeyboardState state, GameTime gameTime)
	{
		KeyEventArgs keyEventArgs = new KeyEventArgs();
		keyEventArgs.Caps = (SDL.SDL_GetModState() & SDL.SDL_Keymod.KMOD_CAPS) == SDL.SDL_Keymod.KMOD_CAPS;
		Keys[] pressedKeys = state.GetPressedKeys();
		foreach (Keys keys in pressedKeys)
		{
			if (keys == Keys.LeftAlt || keys == Keys.RightAlt)
			{
				keyEventArgs.Alt = true;
			}
			else if (keys == Keys.LeftShift || keys == Keys.RightShift)
			{
				keyEventArgs.Shift = true;
			}
			else if (keys == Keys.LeftControl || keys == Keys.RightControl)
			{
				keyEventArgs.Control = true;
			}
		}
		foreach (InputKey key in this.keys)
		{
			if (key.Key == Keys.LeftAlt || key.Key == Keys.RightAlt || key.Key == Keys.LeftShift || key.Key == Keys.RightShift || key.Key == Keys.LeftControl || key.Key == Keys.RightControl)
			{
				continue;
			}
			bool flag = state.IsKeyDown(key.Key);
			double totalMilliseconds = gameTime.ElapsedGameTime.TotalMilliseconds;
			if (flag)
			{
				key.Countdown -= totalMilliseconds;
			}
			if (flag && !key.Pressed)
			{
				key.Pressed = true;
				keyEventArgs.Key = key.Key;
				if (this.KeyDown != null)
				{
					this.KeyDown(this, keyEventArgs);
				}
				if (this.KeyPress != null)
				{
					this.KeyPress(this, keyEventArgs);
				}
			}
			else if (!flag && key.Pressed)
			{
				key.Pressed = false;
				key.Countdown = 500.0;
				keyEventArgs.Key = key.Key;
				if (this.KeyUp != null)
				{
					this.KeyUp(this, keyEventArgs);
				}
			}
			else if (key.Pressed && key.Countdown < 0.0)
			{
				key.Countdown = 50.0;
				keyEventArgs.Key = key.Key;
				if (this.KeyPress != null)
				{
					this.KeyPress(this, keyEventArgs);
				}
			}
		}
	}

	private Point RecalcPosition(Point pos)
	{
		return new Point((int)((float)(pos.X - InputOffset.X) / InputOffset.RatioX), (int)((float)(pos.Y - InputOffset.Y) / InputOffset.RatioY));
	}

	private void AdjustPosition(ref MouseEventArgs e)
	{
		Rectangle clientBounds = manager.Game.Window.ClientBounds;
		if (e.Position.X < 0)
		{
			e.Position.X = 0;
		}
		if (e.Position.Y < 0)
		{
			e.Position.Y = 0;
		}
		if (e.Position.X >= clientBounds.Width)
		{
			e.Position.X = clientBounds.Width - 1;
		}
		if (e.Position.Y >= clientBounds.Height)
		{
			e.Position.Y = clientBounds.Height - 1;
		}
	}

	private void BuildMouseEvent(MouseState state, MouseButton button, ref MouseEventArgs e)
	{
		e.State = state;
		e.Button = button;
		e.ScrollWheelValue = state.ScrollWheelValue;
		e.DeltaScrollWheelValue = e.ScrollWheelValue - mouseState.ScrollWheelValue;
		e.Position = new Point(state.X, state.Y);
		AdjustPosition(ref e);
		e.Position = RecalcPosition(e.Position);
		e.State = new MouseState(e.Position.X, e.Position.Y, e.State.ScrollWheelValue, e.State.LeftButton, e.State.MiddleButton, e.State.RightButton, e.State.XButton1, e.State.XButton2);
		Point point = RecalcPosition(new Point(mouseState.X, mouseState.Y));
		e.Difference = new Point(e.Position.X - point.X, e.Position.Y - point.Y);
	}

	private void UpdateMouse(MouseState state, GameTime gameTime)
	{
		if (state.X != mouseState.X || state.Y != mouseState.Y)
		{
			MouseEventArgs e = new MouseEventArgs();
			MouseButton button = MouseButton.None;
			if (state.LeftButton == ButtonState.Pressed)
			{
				button = MouseButton.Left;
			}
			else if (state.RightButton == ButtonState.Pressed)
			{
				button = MouseButton.Right;
			}
			else if (state.MiddleButton == ButtonState.Pressed)
			{
				button = MouseButton.Middle;
			}
			else if (state.XButton1 == ButtonState.Pressed)
			{
				button = MouseButton.XButton1;
			}
			else if (state.XButton2 == ButtonState.Pressed)
			{
				button = MouseButton.XButton2;
			}
			BuildMouseEvent(state, button, ref e);
			if (this.MouseMove != null)
			{
				this.MouseMove(this, e);
			}
		}
		if (state.ScrollWheelValue != mouseState.ScrollWheelValue)
		{
			MouseEventArgs e = new MouseEventArgs();
			MouseButton button = MouseButton.None;
			if (state.LeftButton == ButtonState.Pressed)
			{
				button = MouseButton.Left;
			}
			else if (state.RightButton == ButtonState.Pressed)
			{
				button = MouseButton.Right;
			}
			else if (state.MiddleButton == ButtonState.Pressed)
			{
				button = MouseButton.Middle;
			}
			else if (state.XButton1 == ButtonState.Pressed)
			{
				button = MouseButton.XButton1;
			}
			else if (state.XButton2 == ButtonState.Pressed)
			{
				button = MouseButton.XButton2;
			}
			BuildMouseEvent(state, button, ref e);
			if (this.MouseWheel != null)
			{
				this.MouseWheel(this, e);
			}
		}
		UpdateButtons(state, gameTime);
		mouseState = state;
	}

	private void UpdateButtons(MouseState state, GameTime gameTime)
	{
		MouseEventArgs e = new MouseEventArgs();
		foreach (InputMouseButton mouseButton in mouseButtons)
		{
			ButtonState buttonState = ButtonState.Released;
			if (mouseButton.Button == MouseButton.Left)
			{
				buttonState = state.LeftButton;
			}
			else if (mouseButton.Button == MouseButton.Right)
			{
				buttonState = state.RightButton;
			}
			else if (mouseButton.Button == MouseButton.Middle)
			{
				buttonState = state.MiddleButton;
			}
			else if (mouseButton.Button == MouseButton.XButton1)
			{
				buttonState = state.XButton1;
			}
			else
			{
				if (mouseButton.Button != MouseButton.XButton2)
				{
					continue;
				}
				buttonState = state.XButton2;
			}
			bool flag = buttonState == ButtonState.Pressed;
			if (flag)
			{
				double totalMilliseconds = gameTime.ElapsedGameTime.TotalMilliseconds;
				if (flag)
				{
					mouseButton.Countdown -= totalMilliseconds;
				}
			}
			if (flag && !mouseButton.Pressed)
			{
				mouseButton.Pressed = true;
				BuildMouseEvent(state, mouseButton.Button, ref e);
				if (this.MouseDown != null)
				{
					this.MouseDown(this, e);
				}
				if (this.MousePress != null)
				{
					this.MousePress(this, e);
				}
			}
			else if (!flag && mouseButton.Pressed)
			{
				mouseButton.Pressed = false;
				mouseButton.Countdown = 500.0;
				BuildMouseEvent(state, mouseButton.Button, ref e);
				if (this.MouseUp != null)
				{
					this.MouseUp(this, e);
				}
			}
			else if (mouseButton.Pressed && mouseButton.Countdown < 0.0)
			{
				e.Button = mouseButton.Button;
				mouseButton.Countdown = 50.0;
				BuildMouseEvent(state, mouseButton.Button, ref e);
				if (this.MousePress != null)
				{
					this.MousePress(this, e);
				}
			}
		}
	}
}
