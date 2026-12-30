using System;

namespace Game.GUI.Controls;

[Flags]
public enum ConsoleMessageFormats
{
	None = 0,
	ChannelName = 1,
	TimeStamp = 2,
	All = 3
}
