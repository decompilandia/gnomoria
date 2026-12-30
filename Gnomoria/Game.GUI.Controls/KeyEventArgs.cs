using Microsoft.Xna.Framework.Input;

namespace Game.GUI.Controls;

public class KeyEventArgs : EventArgs
{
	public Keys Key = Keys.None;

	public bool Control = false;

	public bool Shift = false;

	public bool Alt = false;

	public bool Caps = false;

	public KeyEventArgs()
	{
	}

	public KeyEventArgs(Keys key)
	{
		Key = key;
		Control = false;
		Shift = false;
		Alt = false;
		Caps = false;
	}

	public KeyEventArgs(Keys key, bool control, bool shift, bool alt, bool caps)
	{
		Key = key;
		Control = control;
		Shift = shift;
		Alt = alt;
		Caps = caps;
	}
}
