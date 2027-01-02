using System;
using System.Threading;
using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.Graphics;
using Android.OS;
using Android.Runtime;
using Android.Text.Method;
using Android.Util;
using Android.Views;
using Android.Widget;
using Game;

namespace Gnomoria.Android
{
	[Activity(
		Label = "Gnomoria",
		MainLauncher = true,
		Exported = true,
		LaunchMode = LaunchMode.SingleTask,
		ScreenOrientation = ScreenOrientation.Unspecified,
		Theme = "@android:style/Theme.NoTitleBar.Fullscreen",
		ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.Keyboard | ConfigChanges.KeyboardHidden | ConfigChanges.ScreenSize | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize)]
	public class BootActivity : Activity
	{
		private const string Tag = "Gnomoria";

		private bool _gameStarted;

		private bool _errorShown;

		private TextView _status;

		private string _stageMessage = "Gnomoria: preparando dados...";

		private string _progressMessage = "";

		private long _lastProgressTick;

		protected override void OnCreate(Bundle bundle)
		{
			base.OnCreate(bundle);
			Window.AddFlags(WindowManagerFlags.KeepScreenOn);
			AndroidEnvironment.UnhandledExceptionRaiser += OnUnhandledException;
			AppDomain.CurrentDomain.UnhandledException += OnDomainUnhandledException;

			_status = new TextView(this);
			_status.SetTextColor(Color.White);
			_status.SetTextSize(ComplexUnitType.Sp, 16f);
			_status.SetBackgroundColor(Color.Black);
			_status.Gravity = GravityFlags.Center;
			_status.SetPadding(24, 24, 24, 24);
			_status.SetTextIsSelectable(true);
			_status.MovementMethod = new ScrollingMovementMethod();
			SetContentView(_status);
			RenderStatus();

			Thread thread = new Thread((ThreadStart)delegate
			{
				try
				{
					ContentExtractor.PrepareCore(this, OnCoreProgress);
				}
				catch (Exception ex)
				{
					Log.Error(Tag, "content prepare failed: " + ex);
					OnGameError(ex);
					return;
				}
				RunOnUiThread(StartGame);
				Thread audioThread = new Thread((ThreadStart)delegate
				{
					try
					{
						ContentExtractor.ExtractAudio(this, OnAudioProgress);
					}
					catch (Exception ex)
					{
						// Audio e opcional: o jogo roda sem musica/SFX.
						Log.Error(Tag, "audio extraction failed: " + ex);
					}
				});
				audioThread.IsBackground = true;
				audioThread.Start();
			});
			thread.IsBackground = true;
			thread.Start();
		}

		private void OnCoreProgress(int done, int total, string path)
		{
			UpdateProgress("extraindo dados ", 100, done, total, path);
		}

		protected override void OnDestroy()
		{
			AndroidEnvironment.UnhandledExceptionRaiser -= OnUnhandledException;
			AppDomain.CurrentDomain.UnhandledException -= OnDomainUnhandledException;
			base.OnDestroy();
		}

		private void OnAudioProgress(int done, int total, string path)
		{
			UpdateProgress("extraindo audio ", 250, done, total, path);
		}

		private void UpdateProgress(string prefix, int interval, int done, int total, string path)
		{
			long now = System.Environment.TickCount64;
			if (done != total && now - _lastProgressTick < interval)
			{
				return;
			}
			_lastProgressTick = now;
			_progressMessage = prefix + done + "/" + total + "\n" + path;
			RunOnUiThread(RenderStatus);
		}

		private void RenderStatus()
		{
			if (_errorShown)
			{
				return;
			}
			string text = _stageMessage;
			if (!string.IsNullOrEmpty(_progressMessage))
			{
				text = text + "\n" + _progressMessage;
			}
			_status.Text = text;
		}

		private void OnGameError(Exception exception)
		{
			Log.Error(Tag, "error: " + exception);
			RunOnUiThread(delegate
			{
				_errorShown = true;
				_status.Gravity = GravityFlags.Top | GravityFlags.Left;
				_status.Text = "ERRO em " + _stageMessage + ":\n" + exception;
			});
		}

		private void OnUnhandledException(object sender, RaiseThrowableEventArgs args)
		{
			Log.Error(Tag, "unhandled: " + args.Exception);
			FreezeWatchdog.ReportException(args.Exception);
			OnGameError(args.Exception);
		}

		private void OnDomainUnhandledException(object sender, UnhandledExceptionEventArgs args)
		{
			Log.Error(Tag, "domain unhandled: " + args.ExceptionObject);
			if (args.ExceptionObject is Exception exception)
			{
				FreezeWatchdog.ReportException(exception);
				OnGameError(exception);
			}
		}

		private void StartGame()
		{
			if (_gameStarted)
			{
				return;
			}
			_gameStarted = true;
			try
			{
				_stageMessage = "Gnomoria: abrindo jogo...";
				RenderStatus();
				StartActivity(new Intent(this, typeof(MainActivity)));
				Finish();
			}
			catch (Exception ex)
			{
				Log.Error(Tag, "start activity failed: " + ex);
				OnGameError(ex);
			}
		}
	}
}
