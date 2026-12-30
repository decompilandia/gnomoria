using Game.GUI.Controls;

namespace Game.GUI;

public class ViewJobUI : TabbedWindow
{
	public ViewJobUI(Manager manager, Job job)
		: base(manager)
	{
		Text = job.JobName();
		Height = 300;
		Resizable = false;
		Center();
		AddPage("Overview", new ViewJobOverviewUI(manager, job));
	}
}
