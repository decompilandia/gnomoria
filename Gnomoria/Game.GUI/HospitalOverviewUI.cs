using Game.GUI.Controls;

namespace Game.GUI;

public class HospitalOverviewUI : TabbedWindowPanel
{
	private Hospital mHospital;

	private HospitalUI mWindow;

	public HospitalOverviewUI(Manager manager, Hospital hospital, HospitalUI window)
		: base(manager)
	{
		mHospital = hospital;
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
		nameTextBox.Text = mHospital.Name;
		nameTextBox.Top = nameTextBox.Margins.Top;
		nameTextBox.Left = nameTextBox.Margins.Left;
		nameTextBox.Width = 200;
		nameTextBox.TextChanged += delegate
		{
			mHospital.Name = nameTextBox.Text;
			mWindow.Text = mHospital.Name;
		};
		Add(nameTextBox);
		SpinBox priorityBox = new SpinBox(Manager, SpinBoxMode.Range);
		priorityBox.Init();
		priorityBox.Top = nameTextBox.Top + nameTextBox.Height + nameTextBox.Margins.Bottom + priorityBox.Margins.Top;
		priorityBox.Left = priorityBox.Margins.Left;
		priorityBox.Width = 75;
		priorityBox.Step = 1f;
		priorityBox.Minimum = 1f;
		priorityBox.Maximum = 100f;
		priorityBox.Rounding = 0;
		priorityBox.ReverseDirection = true;
		priorityBox.Value = mHospital.Priority;
		priorityBox.ValueChanged += delegate
		{
			mHospital.Priority = (int)priorityBox.Value;
		};
		Add(priorityBox);
		Label label = new Label(Manager);
		label.Init();
		label.Left = priorityBox.Left + priorityBox.Width + priorityBox.Margins.Right + label.Margins.Left;
		label.Top = priorityBox.Top;
		label.Width = 200 - label.Left;
		label.Text = "Priority";
		Add(label);
		CheckBox suspendBox = new CheckBox(Manager);
		suspendBox.Init();
		suspendBox.Left = suspendBox.Margins.Left;
		suspendBox.Top = priorityBox.Top + priorityBox.Height + priorityBox.Margins.Bottom + suspendBox.Margins.Top;
		suspendBox.Width = 200;
		suspendBox.Text = "Suspend";
		suspendBox.Checked = mHospital.Suspended;
		suspendBox.CheckedChanged += delegate
		{
			mHospital.Suspended = suspendBox.Checked;
		};
		Add(suspendBox);
		Button button = new Button(Manager);
		button.Init();
		button.Margins = new Margins(4);
		button.Left = button.Margins.Left;
		button.Top = suspendBox.Top + suspendBox.Height * 2 + suspendBox.Margins.Bottom + button.Margins.Top;
		button.Text = "Move To";
		button.Width = 125;
		button.Click += delegate
		{
			GnomanEmpire.Instance.Camera.MoveTo(mHospital.CenterPosition());
		};
		Add(button);
		LoweredPanel loweredPanel = new LoweredPanel(Manager);
		loweredPanel.Init();
		loweredPanel.Left = nameTextBox.Left + nameTextBox.Width + nameTextBox.Margins.Right + loweredPanel.Margins.Left;
		loweredPanel.Top = loweredPanel.Margins.Top;
		loweredPanel.Width = ClientWidth - loweredPanel.Left - loweredPanel.Margins.Right;
		loweredPanel.Height = ClientHeight - loweredPanel.Top - loweredPanel.Margins.Bottom;
		Add(loweredPanel);
		int num = 0;
		foreach (Construction item in mHospital.Furniture)
		{
			if (item.Claimed)
			{
				num++;
			}
		}
		Label label2 = new Label(manager);
		label2.Init();
		label2.Text = $"Beds: {num}/{mHospital.Furniture.Count}";
		label2.Left = label2.Margins.Left;
		label2.Top = label2.Margins.Top;
		label2.Width = loweredPanel.ClientWidth - label2.Left - label2.Margins.Right;
		label2.Height = 16;
		loweredPanel.Add(label2);
	}
}
