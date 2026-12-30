using Game.GUI.Controls;

namespace Game.GUI;

public class ViewTrapUI : TabbedWindow
{
	private Trap mTrap;

	public ViewTrapUI(Manager manager, Trap trap)
		: base(manager)
	{
		mTrap = trap;
		Text = mTrap.Name();
		AddPage("Overview", new TrapOverviewUI(manager, mTrap));
	}
}
