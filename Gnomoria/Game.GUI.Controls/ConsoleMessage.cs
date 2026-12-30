using System;

namespace Game.GUI.Controls;

public struct ConsoleMessage
{
	public string Text;

	public byte Channel;

	public DateTime Time;

	public ConsoleMessage(string text, byte channel)
	{
		Text = text;
		Channel = channel;
		Time = DateTime.Now;
	}
}
