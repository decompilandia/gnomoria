using Game.GUI.Controls;

namespace Game.GUI;

public class ViewBuildJobUI : TabbedWindow
{
	public ViewBuildJobUI(Manager manager, Job job)
		: base(manager)
	{
		Text = job.JobName();
		Height = 300;
		if (job.RequiredComponents.Count > 0)
		{
			Width = 650;
		}
		Resizable = false;
		Center();
		AddPage("Overview", new ViewBuildJobOverviewUI(manager, job));
	}
}
