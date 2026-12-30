using System;

namespace Game.Common;

public class GamePropertyEventArgs<T> : EventArgs
{
	public readonly T Value;

	public GamePropertyEventArgs(T value)
	{
		Value = value;
	}
}
