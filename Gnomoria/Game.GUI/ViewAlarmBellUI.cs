using Game.GUI.Controls;

namespace Game.GUI;

public class ViewAlarmBellUI : TabbedWindow
{
	private AlarmBell mAlarmBell;

	public ViewAlarmBellUI(Manager manager, AlarmBell construction)
		: base(manager)
	{
		mAlarmBell = construction;
		Text = mAlarmBell.Name();
		AddPage("Overview", new AlarmBellOverviewUI(manager, mAlarmBell));
	}
}
