using Game.GUI.Controls;

namespace Game.GUI;

public class ViewJobOverviewUI : TabbedWindowPanel
{
	private Job mJob;

	public ViewJobOverviewUI(Manager manager, Job job)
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
		CheckBox suspendBox = new CheckBox(Manager);
		suspendBox.Init();
		suspendBox.Text = "Suspend";
		suspendBox.ToolTip.Text = "Gnomes won't work on this job while it's suspended";
		suspendBox.Margins = new Margins(4);
		suspendBox.Width = 300;
		suspendBox.Left = label4.Margins.Left;
		suspendBox.Top = label4.Top + label4.Height + label4.Margins.Bottom + suspendBox.Margins.Top;
		suspendBox.Anchor = Anchors.Left | Anchors.Top;
		suspendBox.Checked = mJob.IsSuspended();
		suspendBox.Click += delegate
		{
			mJob.Suspend(suspendBox.Checked);
		};
		Add(suspendBox);
		CheckBox craftIngredients = new CheckBox(Manager);
		craftIngredients.Init();
		craftIngredients.Text = "Craft Missing Ingredients";
		craftIngredients.ToolTip.Text = "Automatically craft any missing ingredients";
		craftIngredients.Margins = new Margins(4);
		craftIngredients.Width = 300;
		craftIngredients.Left = label4.Margins.Left;
		craftIngredients.Top = suspendBox.Top + suspendBox.Height + suspendBox.Margins.Bottom + craftIngredients.Margins.Top;
		craftIngredients.Anchor = Anchors.Left | Anchors.Top;
		craftIngredients.Checked = mJob.AutoQueueCraftJobs;
		craftIngredients.Click += delegate
		{
			mJob.AutoQueueCraftJobs = craftIngredients.Checked;
		};
		Add(craftIngredients);
		Button button2 = new Button(Manager);
		button2.Init();
		button2.Margins = new Margins(4, 4, 4, 0);
		button2.Left = button2.Margins.Left;
		button2.Top = craftIngredients.Top + craftIngredients.Height + craftIngredients.Margins.Bottom + button2.Margins.Top;
		button2.Text = "Move To";
		button2.Width = 125;
		button2.Height = 20;
		button2.Click += delegate
		{
			GnomanEmpire.Instance.Camera.MoveTo(mJob.Position);
		};
		Add(button2);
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
