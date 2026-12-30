using Microsoft.Xna.Framework.Input;

namespace XnaInput;

public class KeyboardHelper
{
	public KeyboardState State;

	public KeyboardState PreviousState;

	public void Update()
	{
		PreviousState = State;
		State = Keyboard.GetState();
	}

	public Keys[] GetPressedKeys()
	{
		return State.GetPressedKeys();
	}

	public bool JustPressed(Keys key)
	{
		return State.IsKeyDown(key) && PreviousState.IsKeyUp(key);
	}

	public bool JustReleased(Keys key)
	{
		return State.IsKeyUp(key) && PreviousState.IsKeyDown(key);
	}

	public bool Up(Keys key)
	{
		return State.IsKeyUp(key);
	}

	public bool Down(Keys key)
	{
		return State.IsKeyDown(key);
	}

	public bool NoModifierHeld()
	{
		return !Down(Keys.LeftControl) && !Down(Keys.RightControl) && !Down(Keys.LeftAlt) && !Down(Keys.RightAlt) && !Down(Keys.LeftShift) && !Down(Keys.RightShift);
	}

	public InputMethod JustPressedDelegate(Keys key)
	{
		return () => (State.IsKeyDown(key) && PreviousState.IsKeyUp(key) && NoModifierHeld()) ? 1f : 0f;
	}

	public InputMethod JustReleasedDelegate(Keys key)
	{
		return () => (State.IsKeyUp(key) && PreviousState.IsKeyDown(key)) ? 1f : 0f;
	}

	public InputMethod UpDelegate(Keys key)
	{
		return () => State.IsKeyUp(key) ? 1f : 0f;
	}

	public InputMethod DownDelegate(Keys key)
	{
		return () => State.IsKeyDown(key) ? 1f : 0f;
	}

	public InputMethod TwoKeyJustPressedDelegate(Keys high, Keys low)
	{
		return () => (Down(high) && JustPressed(low)) ? 1f : 0f;
	}

	public InputMethod TwoKeyJustReleasedDelegate(Keys high, Keys low)
	{
		return delegate
		{
			if (PreviousState.IsKeyDown(high) && JustReleased(low))
			{
				return 1f;
			}
			return (JustReleased(high) && Down(low)) ? 1f : 0f;
		};
	}

	public InputMethod TwoKeyDown(Keys high, Keys low)
	{
		return () => (Down(high) && Down(low)) ? 1f : 0f;
	}
}
