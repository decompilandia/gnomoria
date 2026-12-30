using System;
using System.Threading.Tasks;
using Game.GUI.Controls;

namespace Game.GUI;

public class LoadingGameScreen : LoadScreen
{
	private Task mTask;

	private Label mStatusLabel;

	private ProgressBar mProgressBar;

	public LoadingGameScreen(Manager manager, string saveFile, bool fallenKingdom = false)
		: base(manager)
	{
		TaskFactory factory = Task.Factory;
		Action<object> action = delegate
		{
			GnomanEmpire.Instance.LoadGame(saveFile, fallenKingdom);
		};
		mTask = factory.StartNew(action, "LoadGame");
		mStatusLabel = new Label(Manager);
		mStatusLabel.Width = 200;
		mStatusLabel.Alignment = Alignment.TopCenter;
		mStatusLabel.Text = "Loading";
		Add(mStatusLabel);
		mProgressBar = new ProgressBar(Manager);
		mProgressBar.Mode = ProgressBarMode.Infinite;
		mProgressBar.Width = 200;
		mProgressBar.Top = mStatusLabel.Top + mStatusLabel.Height + mStatusLabel.Margins.Bottom + mProgressBar.Margins.Top;
		Add(mProgressBar);
		Width = mProgressBar.Width;
		Height = mProgressBar.Top + mProgressBar.Height;
		Left = (Manager.ScreenWidth - Width) / 2;
		Top = (Manager.ScreenHeight - Height) / 2;
		GnomanEmpire.Instance.GuiManager.Add(this);
	}

	public override void Update(float dt)
	{
		base.Update(dt);
		if (mTask.IsCompleted)
		{
			GnomanEmpire.Instance.FinishLoadingGame();
		}
	}
}
