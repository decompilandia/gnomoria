using Game.GUI.Controls;

namespace Game.GUI;

public class TabbedWindowPanel : Panel
{
	public TabbedWindowPanel(Manager manager)
		: base(manager)
	{
	}

	public virtual void SetupPanel()
	{
	}

	public virtual void OnActivate()
	{
	}
}
