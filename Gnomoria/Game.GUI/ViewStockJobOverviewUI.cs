using Game.GUI.Controls;

namespace Game.GUI;

public class ViewStockJobOverviewUI : TabbedWindowPanel
{
	private Job mJob;

	public ViewStockJobOverviewUI(Manager manager, Job job)
		: base(manager)
	{
		mJob = job;
	}

	public override void SetupPanel()
	{
		Label label = new Label(Manager);
		label.Init();
		label.Height = 20;
		label.Width = 300;
		label.Top = label.Margins.Top;
		label.Left = label.Margins.Left;
		label.Text = $"Task: {mJob.JobName()}";
		Add(label);
		Label label2 = new Label(Manager);
		label2.Init();
		label2.Height = 20;
		label2.Width = 75;
		label2.Top = label.Top + label.Height + label.Margins.Bottom + label2.Margins.Top;
		label2.Left = label2.Margins.Left;
		label2.Text = "Worker:";
		Add(label2);
		if (mJob.Claimed)
		{
			Button button = CreateDetailsButton(mJob.ClaimedBy);
			button.Top = label2.Top;
			button.Left = label2.Left + label2.Width + label2.Margins.Right + button.Margins.Left;
			Add(button);
		}
		else
		{
			Label label3 = new Label(Manager);
			label3.Init();
			label3.Height = 20;
			label3.Width = 150;
			label3.Top = label2.Top;
			label3.Left = label2.Left + label2.Width + label2.Margins.Right + label3.Margins.Left;
			label3.Text = "Open";
			Add(label3);
		}
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		Label label4 = new Label(Manager);
		label4.Init();
		label4.Height = 20;
		label4.Width = 300;
		label4.Top = label2.Top + label2.Height + label2.Margins.Bottom + label4.Margins.Top;
		label4.Left = label4.Margins.Left;
		label4.Text = $"Required {GnomanEmpire.Instance.GameDefs.SkillDef(mJob.SkillUsed).Name}: {mJob.RequiredSkillLevel}";
		Add(label4);
		Label label5 = new Label(Manager);
		label5.Init();
		label5.Height = 20;
		label5.Width = 100;
		label5.Top = label4.Top + label4.Height + label4.Margins.Bottom + label5.Margins.Top;
		label5.Left = label5.Margins.Left;
		label5.Text = "Stocking:";
		Add(label5);
		Item item = mJob.NextComponent();
		if (item != null)
		{
			Button button2 = CreateDetailsButton(item);
			button2.Top = label5.Top;
			button2.Left = label5.Left + label5.Width + label5.Margins.Right + button2.Margins.Left;
			Add(button2);
		}
		Button button3 = new Button(Manager);
		button3.Init();
		button3.Margins = new Margins(4, 4, 4, 0);
		button3.Left = button3.Margins.Left;
		button3.Top = label5.Top + label5.Height + label5.Margins.Bottom + button3.Margins.Top;
		button3.Text = "Move To";
		button3.Width = 125;
		button3.Height = 20;
		button3.Click += delegate
		{
			GnomanEmpire.Instance.Camera.MoveTo(mJob.Position);
		};
		Add(button3);
	}

	private Button CreateDetailsButton(GameEntity ent)
	{
		Button button = new Button(GnomanEmpire.Instance.GuiManager.Manager);
		button.Init();
		button.Text = ent.Name();
		button.Height = 20;
		button.Width = 200;
		button.Margins = new Margins(0, 1, 0, 1);
		button.Tag = ent;
		button.Click += delegate
		{
			((GameEntity)button.Tag).ShowDetailsUI();
		};
		return button;
	}
}
