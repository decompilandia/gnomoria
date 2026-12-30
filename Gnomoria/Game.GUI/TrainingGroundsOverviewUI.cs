using Game.GUI.Controls;

namespace Game.GUI;

public class TrainingGroundsOverviewUI : TabbedWindowPanel
{
	private TrainingGrounds mTrainingGrounds;

	private TrainingGroundsUI mWindow;

	public TrainingGroundsOverviewUI(Manager manager, TrainingGrounds trainingGrounds, TrainingGroundsUI window)
		: base(manager)
	{
		mTrainingGrounds = trainingGrounds;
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
		TextBox textBox = new TextBox(manager);
		textBox.Init();
		textBox.Text = mTrainingGrounds.Name();
		textBox.Top = textBox.Margins.Top;
		textBox.Left = textBox.Margins.Left;
		textBox.Width = ClientWidth - textBox.Left - textBox.Margins.Right;
		textBox.Anchor = Anchors.Horizontal | Anchors.Top;
		Add(textBox);
		Label label = new Label(manager);
		label.Init();
		label.Text = "Shift";
		label.Margins = new Margins(4, 4, 4, 0);
		label.Left = label.Margins.Left;
		label.Top = textBox.Top + textBox.Height + textBox.Margins.Bottom + label.Margins.Top;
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
		CheckBox logCombatBox = new CheckBox(Manager);
		logCombatBox.Init();
		logCombatBox.Left = logCombatBox.Margins.Left;
		logCombatBox.Top = num + logCombatBox.Margins.Top;
		logCombatBox.Text = "Record combat log";
		logCombatBox.Width = 300;
		logCombatBox.Checked = mTrainingGrounds.Station.LogCombat;
		logCombatBox.CheckedChanged += delegate
		{
			mTrainingGrounds.Station.LogCombat = logCombatBox.Checked;
		};
		Add(logCombatBox);
		Button button = new Button(Manager);
		button.Init();
		button.Margins = new Margins(4);
		button.Left = button.Margins.Left;
		button.Top = logCombatBox.Top + logCombatBox.Height * 2 + logCombatBox.Margins.Bottom + button.Margins.Top;
		button.Text = "Move To";
		button.Width = 125;
		button.Click += delegate
		{
			GnomanEmpire.Instance.Camera.MoveTo(mTrainingGrounds.Position);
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
			if (squad == mTrainingGrounds.GetAssignedSquad(shift))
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
					mTrainingGrounds.UnassignSquad(shift);
				}
				else
				{
					mTrainingGrounds.AssignSquad(GnomanEmpire.Instance.Fortress.Military.Squads[shiftBox.ItemIndex - 1], shift);
				}
			}
		};
		Add(shiftBox);
	}
}
