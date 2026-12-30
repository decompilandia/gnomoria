namespace Game.GUI.Controls;

public class ChannelList : EventedList<ConsoleChannel>
{
	public ConsoleChannel this[string name]
	{
		get
		{
			for (int i = 0; i < base.Count; i++)
			{
				ConsoleChannel consoleChannel = base[i];
				if (consoleChannel.Name.ToLower() == name.ToLower())
				{
					return consoleChannel;
				}
			}
			return null;
		}
		set
		{
			for (int i = 0; i < base.Count; i++)
			{
				ConsoleChannel consoleChannel = base[i];
				if (consoleChannel.Name.ToLower() == name.ToLower())
				{
					base[i] = value;
				}
			}
		}
	}

	public ConsoleChannel this[byte index]
	{
		get
		{
			for (int i = 0; i < base.Count; i++)
			{
				ConsoleChannel consoleChannel = base[i];
				if (consoleChannel.Index == index)
				{
					return consoleChannel;
				}
			}
			return null;
		}
		set
		{
			for (int i = 0; i < base.Count; i++)
			{
				ConsoleChannel consoleChannel = base[i];
				if (consoleChannel.Index == index)
				{
					base[i] = value;
				}
			}
		}
	}
}
