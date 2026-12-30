using System;

namespace Game.GUI.Controls;

[Flags]
public enum Anchors
{
	None = 0,
	Left = 1,
	Top = 2,
	Right = 4,
	Bottom = 8,
	Horizontal = 5,
	Vertical = 0xA,
	All = 0xF
}
