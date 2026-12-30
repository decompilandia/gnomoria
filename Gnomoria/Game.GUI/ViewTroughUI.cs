using Game.GUI.Controls;

namespace Game.GUI;

public class ViewTroughUI : TabbedWindow
{
	private Trough mTrough;

	public ViewTroughUI(Manager manager, Trough trough)
		: base(manager)
	{
		mTrough = trough;
		Text = mTrough.Name();
		Resizable = false;
		Center();
		AddPage("Overview", new TroughOverviewUI(manager, mTrough));
		AddPage("Contents", new TroughContentsUI(manager, mTrough));
	}
}
