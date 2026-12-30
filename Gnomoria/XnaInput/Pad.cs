using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace XnaInput;

public class Pad
{
	public delegate InputMethod Generator(PlayerIndex player);

	public static class ThumbSticks
	{
		public static class Left
		{
			public static InputMethod X(PlayerIndex player)
			{
				return delegate
				{
					GamePadState state = GamePad.GetState(player);
					return state.IsConnected ? state.ThumbSticks.Left.X : 0f;
				};
			}

			public static InputMethod Y(PlayerIndex player)
			{
				return delegate
				{
					GamePadState state = GamePad.GetState(player);
					return state.IsConnected ? state.ThumbSticks.Left.Y : 0f;
				};
			}
		}

		public static class Right
		{
			public static InputMethod X(PlayerIndex player)
			{
				return delegate
				{
					GamePadState state = GamePad.GetState(player);
					return state.IsConnected ? state.ThumbSticks.Right.X : 0f;
				};
			}

			public static InputMethod Y(PlayerIndex player)
			{
				return delegate
				{
					GamePadState state = GamePad.GetState(player);
					return state.IsConnected ? state.ThumbSticks.Right.Y : 0f;
				};
			}
		}
	}

	public static class Triggers
	{
		public static InputMethod Left(PlayerIndex player)
		{
			return delegate
			{
				GamePadState state = GamePad.GetState(player);
				return state.IsConnected ? state.Triggers.Left : 0f;
			};
		}

		public static InputMethod Right(PlayerIndex player)
		{
			return delegate
			{
				GamePadState state = GamePad.GetState(player);
				return state.IsConnected ? state.Triggers.Right : 0f;
			};
		}
	}

	private GamePadState _state;

	private GamePadState _previousState;

	private PlayerIndex player;

	public GamePadState State => _state;

	public GamePadState PreviousState => _previousState;

	public bool IsConnected => State.IsConnected;

	public Pad(PlayerIndex p)
	{
		player = p;
	}

	public void Update()
	{
		_previousState = State;
		_state = GamePad.GetState(player);
	}

	public bool Down(Buttons button)
	{
		return State.IsButtonDown(button);
	}

	public bool Up(Buttons button)
	{
		return State.IsButtonUp(button);
	}

	public bool JustPressed(Buttons button)
	{
		return State.IsButtonDown(button) & PreviousState.IsButtonUp(button);
	}

	public bool JustReleased(Buttons button)
	{
		return State.IsButtonUp(button) & PreviousState.IsButtonDown(button);
	}
}
