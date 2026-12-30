using System.Collections.Generic;

namespace Game.GUI.Controls;

public class ControlsList : EventedList<Control>
{
	public ControlsList()
	{
	}

	public ControlsList(int capacity)
		: base(capacity)
	{
	}

	public ControlsList(IEnumerable<Control> collection)
		: base(collection)
	{
	}
}
