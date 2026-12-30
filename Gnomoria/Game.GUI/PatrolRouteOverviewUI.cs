using Game.GUI.Controls;

namespace Game.GUI;

public class PatrolRouteOverviewUI : TabbedWindowPanel
{
	private PatrolRoute mPatrolRoute;

	private PatrolRouteUI mWindow;

	public PatrolRouteOverviewUI(Manager manager, PatrolRoute station, PatrolRouteUI window)
		: base(manager)
	{
		mPatrolRoute = station;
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
		TextBox nameTextBox = new TextBox(manager);
		nameTextBox.Init();
		nameTextBox.Text = mPatrolRoute.Name;
		nameTextBox.Top = nameTextBox.Margins.Top;
		nameTextBox.Left = nameTextBox.Margins.Left;
		nameTextBox.Width = ClientWidth - nameTextBox.Left - nameTextBox.Margins.Right;
		nameTextBox.Anchor = Anchors.Horizontal | Anchors.Top;
		nameTextBox.TextChanged += delegate
		{
			mPatrolRoute.Name = nameTextBox.Text;
			mWindow.Text = mPatrolRoute.Name;
		};
		Add(nameTextBox);
		Label label = new Label(manager);
		label.Init();
		label.Text = "Shift";
		label.Margins = new Margins(4, 4, 4, 0);
		label.Left = label.Margins.Left;
		label.Top = nameTextBox.Top + nameTextBox.Height + nameTextBox.Margins.Bottom + label.Margins.Top;
		label.Width = 125;
		Add(label);
		Label label2 = new Label(manager);
		label2.Init();
		label2.Text = "Squad";
		label2.Margins = new Margins(4, 4, 4, 0);
		label2.Left = label.Left + label.Width + label.Margins.Right + label2.Margins.Left;
		label2.Top = label.Top;
		label2.Width = 125;
		Add(label2);
		int num = label2.Top + label2.Height + label2.Margins.Bottom;
		CreateShiftBox(0, ref num);
		CreateShiftBox(1, ref num);
		CreateShiftBox(2, ref num);
		CheckBox loopBox = new CheckBox(manager);
		loopBox.Init();
		loopBox.Text = "Loop";
		loopBox.ToolTip.Text = "Connect the last waypoint to the first";
		loopBox.Margins = new Margins(4, 4, 4, 4);
		loopBox.Top = num + loopBox.Margins.Top;
		loopBox.Left = loopBox.Margins.Left;
		loopBox.Checked = mPatrolRoute.Loop;
		loopBox.CheckedChanged += delegate
		{
			mPatrolRoute.Loop = loopBox.Checked;
		};
		Add(loopBox);
		Button button = new Button(Manager);
		button.Init();
		button.Margins = new Margins(4);
		button.Left = button.Margins.Left;
		button.Top = loopBox.Top + loopBox.Height * 2 + loopBox.Margins.Bottom + button.Margins.Top;
		button.Text = "Move To";
		button.Width = 125;
		button.Click += delegate
		{
			GnomanEmpire.Instance.Camera.MoveTo(mPatrolRoute.CenterPosition());
		};
		Add(button);
	}

	private void CreateShiftBox(int shift, ref int top)
	{
		Label label = new Label(Manager);
		label.Init();
		switch (shift)
		{
		case 0:
			label.Text = "6:00 - 14:00";
			break;
		case 1:
			label.Text = "14:00 - 22:00";
			break;
		case 2:
			label.Text = "22:00 - 6:00";
			break;
		}
		top += label.Margins.Top;
		label.Margins = new Margins(4, 0, 4, 0);
		label.Left = label.Margins.Left;
		label.Top = top;
		label.Width = 125;
		Add(label);
		top += label.Height + label.Margins.Bottom;
		ComboBox shiftBox = new ComboBox(Manager);
		shiftBox.Init();
		shiftBox.ReadOnly = true;
		shiftBox.Margins = new Margins(4, 0, 4, 4);
		shiftBox.Top = label.Top;
		shiftBox.Left = label.Left + label.Width + label.Margins.Right + shiftBox.Margins.Left;
		shiftBox.Width = ClientWidth - shiftBox.Left - shiftBox.Margins.Right;
		shiftBox.Anchor = Anchors.Horizontal | Anchors.Top;
		int num = 0;
		int itemIndex = 0;
		shiftBox.Items.Add("None");
		foreach (Squad squad in GnomanEmpire.Instance.Fortress.Military.Squads)
		{
			shiftBox.Items.Add(squad.Name);
			num++;
			if (squad == mPatrolRoute.GetAssignedSquad(shift))
			{
				itemIndex = num;
			}
		}
		shiftBox.ItemIndex = itemIndex;
		shiftBox.ItemIndexChanged += delegate
		{
			if (shiftBox.ItemIndex != -1)
			{
				if (shiftBox.ItemIndex == 0)
				{
					mPatrolRoute.UnassignSquad(shift);
				}
				else
				{
					mPatrolRoute.AssignSquad(GnomanEmpire.Instance.Fortress.Military.Squads[shiftBox.ItemIndex - 1], shift);
				}
			}
		};
		Add(shiftBox);
	}
}
