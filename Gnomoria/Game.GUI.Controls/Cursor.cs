using System;
using SDL2;

namespace Game.GUI.Controls;

public class Cursor
{
	public readonly IntPtr Handle;

	public Cursor(IntPtr handle)
	{
		Handle = handle;
	}

	~Cursor()
	{
		SDL.SDL_FreeCursor(Handle);
	}
}
