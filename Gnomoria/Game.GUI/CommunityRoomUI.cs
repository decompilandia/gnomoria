using Game.GUI.Controls;

namespace Game.GUI;

public class CommunityRoomUI : TabbedWindow
{
	public CommunityRoomUI(Manager manager, CommunityRoom room)
		: base(manager)
	{
		Text = room.Name;
		MinimumHeight = 175;
		MinimumWidth = 450;
		Height = 225;
		Width = 450;
		Resizable = false;
		Center();
		AddPage("Overview", new CommunityRoomOverviewUI(manager, room, this));
	}
}
