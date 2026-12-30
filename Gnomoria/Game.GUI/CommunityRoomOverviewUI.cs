using Game.GUI.Controls;

namespace Game.GUI;

public class CommunityRoomOverviewUI : TabbedWindowPanel
{
	private CommunityRoom mRoom;

	private CommunityRoomUI mWindow;

	public CommunityRoomOverviewUI(Manager manager, CommunityRoom room, CommunityRoomUI window)
		: base(manager)
	{
		mRoom = room;
		mWindow = window;
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		if (disposing)
		{
			mWindow = null;
		}
	}

	public override void SetupPanel()
	{
		Manager manager = GnomanEmpire.Instance.GuiManager.Manager;
		int num = 0;
		if (mRoom.RoomType == RoomType.DiningRoom)
		{
			CheckBox greatHallCheckBox = new CheckBox(manager);
			greatHallCheckBox.Init();
			greatHallCheckBox.Text = "Great Hall";
			greatHallCheckBox.Left = greatHallCheckBox.Margins.Left;
			greatHallCheckBox.Top = greatHallCheckBox.Margins.Top;
			greatHallCheckBox.Width = 150;
			greatHallCheckBox.ToolTip.Text = "Idle gnomes gather in the Great Hall\nThe worth of your Great Hall helps attract gnomads\nOnly one dining room can be designated as the Great Hall";
			greatHallCheckBox.Checked = mRoom == GnomanEmpire.Instance.Fortress.RoomManager.GreatHall;
			greatHallCheckBox.CheckedChanged += delegate
			{
				if (greatHallCheckBox.Checked)
				{
					GnomanEmpire.Instance.Fortress.RoomManager.SetGreatHall(mRoom);
				}
				else
				{
					GnomanEmpire.Instance.Fortress.RoomManager.SetGreatHall(null);
				}
				mWindow.Text = mRoom.Name;
			};
			Add(greatHallCheckBox);
			num += greatHallCheckBox.Top + greatHallCheckBox.Height + greatHallCheckBox.Margins.Bottom;
		}
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		Label label = new Label(manager);
		label.Init();
		label.Text = $"Worth: {mRoom.TotalWorth()}";
		label.Left = label.Margins.Left;
		label.Top = num + label.Margins.Top;
		label.Width = 150;
		Add(label);
		Button button = new Button(Manager);
		button.Init();
		button.Margins = new Margins(4, 8, 4, 4);
		button.Left = button.Margins.Left;
		button.Top = label.Top + label.Height + label.Margins.Bottom + button.Margins.Top;
		button.Text = "Move To";
		button.Width = 125;
		button.Click += delegate
		{
			GnomanEmpire.Instance.Camera.MoveTo(mRoom.CenterPosition());
		};
		Add(button);
	}
}
