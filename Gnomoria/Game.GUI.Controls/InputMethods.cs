using System;

namespace Game.GUI.Controls;

[Flags]
public enum InputMethods
{
	None = 0,
	Keyboard = 1,
	Mouse = 2,
	GamePad = 4,
	All = 7
}
