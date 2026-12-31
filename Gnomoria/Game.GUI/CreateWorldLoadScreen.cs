using System;
using System.Threading.Tasks;
using Game.GUI.Controls;

namespace Game.GUI;

public class CreateWorldLoadScreen : LoadScreen
{
	private static readonly bool sTraceLoad = Environment.GetEnvironmentVariable("GNOMORIA_TRACE") == "1";

	private enum CreateWorldState
	{
		GeneratingMap,
		SettlingLiquids
	}

	private CreateWorldState mState;

	private CreateWorldOptions mWorldOptions;

	private Task mTask;

	private Label mStatusLabel;

	private ProgressBar mProgressBar;

	private long mTraceSecond;

	public CreateWorldLoadScreen(Manager manager, CreateWorldOptions worldOptions)
		: base(manager)
	{
		mState = CreateWorldState.GeneratingMap;
		mWorldOptions = worldOptions;
		World world = GnomanEmpire.Instance.World;
		world.CreateRegion(mWorldOptions);
		mTask = Task.Factory.StartNew(delegate
		{
			world.Region.Map.GenerateMap(mWorldOptions);
		}, "GenerateMap");
		mStatusLabel = new Label(Manager);
		mStatusLabel.Width = 200;
		mStatusLabel.Alignment = Alignment.TopCenter;
		mStatusLabel.Text = "Generating Map";
		Add(mStatusLabel);
		mProgressBar = new ProgressBar(Manager);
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
		bool traceLoad = sTraceLoad;
		if (traceLoad && (Environment.TickCount64 / 1000) != mTraceSecond)
		{
			mTraceSecond = Environment.TickCount64 / 1000;
			System.Console.WriteLine($"[load] state={mState} taskStatus={(mTask != null ? mTask.Status.ToString() : "null")}");
		}
		if (mTask.IsCompleted)
		{
			if (traceLoad && mTask.IsFaulted)
			{
				System.Console.WriteLine("[load] task faulted: " + mTask.Exception);
			}
			switch (mState)
			{
			case CreateWorldState.GeneratingMap:
				if (traceLoad)
				{
					System.Console.WriteLine("[load] generating done -> settle");
				}
				mTask = Task.Factory.StartNew(delegate
				{
					GnomanEmpire.Instance.SettleLiquids();
				}, "SettleLiquids");
				mStatusLabel.Text = "Settling Liquids";
				mState = CreateWorldState.SettlingLiquids;
				break;
			case CreateWorldState.SettlingLiquids:
				if (traceLoad)
				{
					System.Console.WriteLine("[load] settle done -> finish");
				}
				GnomanEmpire.Instance.FinishGeneratingWorld(mWorldOptions);
				return;
			}
		}
		if (mState == CreateWorldState.GeneratingMap)
		{
			mProgressBar.Value = (int)(GnomanEmpire.Instance.Map.CreatePercent * 100f);
		}
	}
}
