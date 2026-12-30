using System;
using System.Threading;
using Android.App;
using Android.Content.PM;
using Android.Graphics;
using Android.OS;
using Android.Runtime;
using Android.Text.Method;
using Android.Util;
using Android.Views;
using Android.Widget;
using Game;
using Microsoft.Xna.Framework.Content;

namespace Gnomoria.Android
{
	[Activity(
		Label = "Gnomoria",
		MainLauncher = true,
		Exported = true,
		AlwaysRetainTaskState = true,
		LaunchMode = LaunchMode.SingleInstance,
		ScreenOrientation = ScreenOrientation.Landscape,
		Theme = "@android:style/Theme.NoTitleBar.Fullscreen",
		ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.Keyboard | ConfigChanges.KeyboardHidden | ConfigChanges.ScreenSize | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize)]
	public class MainActivity : Microsoft.Xna.Framework.AndroidGameActivity
	{
		private const string Tag = "Gnomoria";

		private GnomanEmpire _game;

		private FrameLayout _root;

		private TextView _status;

		private string _stageMessage = "Gnomoria: preparando dados...";

		private string _progressMessage = "";

		private bool _overlayHidden;

		private bool _errorShown;

		private string _lastError;

		private long _lastProgressTick;

		protected override void OnCreate(Bundle bundle)
		{
			base.OnCreate(bundle);
			Window.AddFlags(WindowManagerFlags.KeepScreenOn);
			AndroidEnvironment.UnhandledExceptionRaiser += OnUnhandledException;
			AppDomain.CurrentDomain.UnhandledException += OnDomainUnhandledException;
			RegisterContentTypeReaders();

			_root = new FrameLayout(this);
			_root.SetBackgroundColor(Color.Black);
			_status = new TextView(this);
			_status.SetTextColor(Color.White);
			_status.SetTextSize(ComplexUnitType.Sp, 16f);
			_status.SetBackgroundColor(Color.Argb(200, 0, 0, 0));
			_status.Gravity = GravityFlags.Center;
			_status.SetPadding(24, 24, 24, 24);
			_status.SetTextIsSelectable(true);
			_status.MovementMethod = new ScrollingMovementMethod();
			_root.AddView(_status, new FrameLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.MatchParent));
			SetContentView(_root);

			GameDiagnostics.Stage = delegate(string message)
			{
				Log.Info(Tag, "[stage] " + message);
				RunOnUiThread(delegate
				{
					if (message == "primeiro frame")
					{
						HideOverlay();
						return;
					}
					_stageMessage = message;
					RenderStatus();
				});
			};
			GameDiagnostics.Error = OnGameError;

			ShowStatus("Gnomoria: preparando dados...");

			// Copiar Content (168MB) na thread principal estoura o ANR.
			// Nucleo (<1MB, sem Audio) e copiado aqui; Audio vai em background.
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
					RunOnUiThread(delegate
					{
						if (_progressMessage.StartsWith("extraindo audio"))
						{
							_progressMessage = "";
							RenderStatus();
						}
					});
				});
				audioThread.IsBackground = true;
				audioThread.Start();
			});
			thread.IsBackground = true;
			thread.Start();
		}

		private static void RegisterContentTypeReaders()
		{
			// Default.skin embute XNB com type readers do assembly "Gnomoria".
			// Registro explicito independe do nome do assembly Android.
			ContentTypeReaderManager.AddTypeCreator("Game.GUI.Controls.SkinReader, Gnomoria", () => new Game.GUI.Controls.SkinReader());
			ContentTypeReaderManager.AddTypeCreator("Game.GUI.Controls.CursorReader, Gnomoria", () => new Game.GUI.Controls.CursorReader());
			ContentTypeReaderManager.AddTypeCreator("Game.GUI.Controls.LayoutReader, Gnomoria", () => new Game.GUI.Controls.LayoutReader());
		}

		private void OnCoreProgress(int done, int total, string path)
		{
			long now = System.Environment.TickCount64;
			if (done != total && now - _lastProgressTick < 100)
			{
				return;
			}
			_lastProgressTick = now;
			_progressMessage = "extraindo dados " + done + "/" + total + "\n" + path;
			RunOnUiThread(RenderStatus);
		}

		private void OnAudioProgress(int done, int total, string path)
		{
			long now = System.Environment.TickCount64;
			if (done != total && now - _lastProgressTick < 250)
			{
				return;
			}
			_lastProgressTick = now;
			_progressMessage = "extraindo audio " + done + "/" + total + "\n" + path;
			RunOnUiThread(RenderStatus);
		}

		private void ShowStatus(string message)
		{
			_stageMessage = message;
			RenderStatus();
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
			if (!_overlayHidden)
			{
				_status.Visibility = ViewStates.Visible;
				_status.Gravity = GravityFlags.Center;
			}
		}

		private void HideOverlay()
		{
			_overlayHidden = true;
			_status.Visibility = ViewStates.Gone;
		}

		private void OnGameError(Exception exception)
		{
			Log.Error(Tag, "error: " + exception);
			RunOnUiThread(delegate
			{
				string text = exception.ToString();
				if (_errorShown && text == _lastError)
				{
					return;
				}
				_errorShown = true;
				_lastError = text;
				_overlayHidden = false;
				_status.Visibility = ViewStates.Visible;
				_status.Gravity = GravityFlags.Top | GravityFlags.Left;
				_status.Text = "ERRO:\n" + text;
			});
		}

		private void OnUnhandledException(object sender, RaiseThrowableEventArgs args)
		{
			Log.Error(Tag, "unhandled: " + args.Exception);
			args.Handled = true;
			OnGameError(args.Exception);
		}

		private void OnDomainUnhandledException(object sender, UnhandledExceptionEventArgs args)
		{
			Log.Error(Tag, "domain unhandled: " + args.ExceptionObject);
			if (args.ExceptionObject is Exception exception)
			{
				OnGameError(exception);
			}
		}

		private void StartGame()
		{
			if (_game != null)
			{
				return;
			}
			try
			{
				_progressMessage = "";
				ShowStatus("Gnomoria: iniciando jogo...");
				_game = GnomanEmpire.Instance;
				View view = (View)_game.Services.GetService(typeof(View));
				if (view == null)
				{
					throw new InvalidOperationException("MonoGame game view nao encontrado nos Services");
				}
				view.LayoutParameters = new FrameLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.MatchParent);
				_root.AddView(view, 0);
				_root.BringChildToFront(_status);
				_game.Run();
			}
			catch (Exception ex)
			{
				Log.Error(Tag, "start failed: " + ex);
				OnGameError(ex);
			}
		}
	}
}
