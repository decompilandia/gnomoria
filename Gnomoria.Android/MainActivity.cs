using System;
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
	public static class AndroidDisplay
	{
		public static int Width { get; private set; }

		public static int Height { get; private set; }

		public static float DensityDpi { get; private set; }

		public static float UIScale
		{
			get
			{
				float density = DensityDpi > 0f ? DensityDpi : 160f;
				return Math.Max(2f, density * 7f / (25.4f * 32f));
			}
		}

		public static void Capture(Activity activity)
		{
			DisplayMetrics metrics = activity.Resources.DisplayMetrics;
			int width = metrics.WidthPixels;
			int height = metrics.HeightPixels;
			if (width <= 0 || height <= 0)
			{
				return;
			}
			Width = width;
			Height = height;
			DensityDpi = (float)metrics.DensityDpi;
			GameDiagnostics.ReportStage($"display={Width}x{Height} dpi={DensityDpi} uiScale={UIScale:0.00}");
		}
	}

	[Activity(
		Label = "Gnomoria",
		Exported = false,
		AlwaysRetainTaskState = true,
		LaunchMode = LaunchMode.SingleInstance,
		ScreenOrientation = ScreenOrientation.Unspecified,
		Theme = "@android:style/Theme.NoTitleBar.Fullscreen",
		ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.Keyboard | ConfigChanges.KeyboardHidden | ConfigChanges.ScreenSize | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize)]
	public class MainActivity : Microsoft.Xna.Framework.AndroidGameActivity
	{
		private const string Tag = "Gnomoria";

		private GnomanEmpire _game;

		private FrameLayout _root;

		private TextView _status;

		private string _stageMessage = "Gnomoria: iniciando jogo...";

		private bool _overlayHidden;

		private bool _errorShown;

		private string _lastError;

		private Action<string> _stageHandler;

		private Handler _uiHandler;

		private Java.Lang.Runnable _uiHeartbeat;

		private SurfaceView _surfaceView;

		private SurfaceObserver _surfaceObserver;

		private sealed class SurfaceObserver : Java.Lang.Object, ISurfaceHolderCallback
		{
			public void SurfaceCreated(ISurfaceHolder holder)
			{
				FreezeWatchdog.Info("surface created valid=" + holder.Surface?.IsValid);
			}

			public void SurfaceChanged(ISurfaceHolder holder, Format format, int width, int height)
			{
				FreezeWatchdog.Info($"surface changed valid={holder.Surface?.IsValid} size={width}x{height} format={format}");
			}

			public void SurfaceDestroyed(ISurfaceHolder holder)
			{
				FreezeWatchdog.Info("surface destroyed");
			}
		}

		protected override void OnCreate(Bundle bundle)
		{
			base.OnCreate(bundle);
			_uiHandler = new Handler(Looper.MainLooper);
			_uiHeartbeat = new Java.Lang.Runnable(delegate
			{
				FreezeWatchdog.BeatUi();
				_uiHandler.PostDelayed(_uiHeartbeat, 500);
			});
			Game.GUI.Mobile.MobileUI.TextInputHandler = delegate(string initial, Action<string> done)
			{
				NativeTextInput.Show(this, "Kingdom Name", initial, done);
			};
			Window.AddFlags(WindowManagerFlags.KeepScreenOn);
			AndroidEnvironment.UnhandledExceptionRaiser += OnUnhandledException;
			AppDomain.CurrentDomain.UnhandledException += OnDomainUnhandledException;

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

			_stageHandler = delegate(string message)
			{
				Log.Info(Tag, "[stage] " + message);
				RunOnUiThread(delegate
				{
					if (message == "primeiro frame")
					{
						HideOverlay();
						return;
					}
					ShowStatus(message);
				});
			};
			GameDiagnostics.Stage = _stageHandler;
			GameDiagnostics.Error = OnGameError;

			// MonoGame Android: criar a View, instalar conteudo e chamar Run
			// dentro de OnCreate, antes de OnResume; nao apos um callback tardio.
			StartGame();
		}

		protected override void OnResume()
		{
			FreezeWatchdog.SetBackground(false);
			base.OnResume();
			_uiHandler.RemoveCallbacks(_uiHeartbeat);
			_uiHandler.Post(_uiHeartbeat);
			StartGame();
		}

		protected override void OnPause()
		{
			_uiHandler.RemoveCallbacks(_uiHeartbeat);
			base.OnPause();
			// Do not suppress stalls while base.OnPause is still waiting on
			// the game loop or taking its lifecycle save snapshot.
			FreezeWatchdog.SetBackground(true);
		}

		protected override void OnDestroy()
		{
			_surfaceView?.Holder.RemoveCallback(_surfaceObserver);
			_surfaceObserver?.Dispose();
			_uiHandler.RemoveCallbacks(_uiHeartbeat);
			_uiHeartbeat.Dispose();
			_uiHandler.Dispose();
			AndroidEnvironment.UnhandledExceptionRaiser -= OnUnhandledException;
			AppDomain.CurrentDomain.UnhandledException -= OnDomainUnhandledException;
			if (GameDiagnostics.Stage == _stageHandler)
			{
				GameDiagnostics.Stage = null;
			}
			if (GameDiagnostics.Error == OnGameError)
			{
				GameDiagnostics.Error = null;
			}
			base.OnDestroy();
		}

		public override void OnConfigurationChanged(global::Android.Content.Res.Configuration newConfig)
		{
			base.OnConfigurationChanged(newConfig);
			StartGame();
		}

		public override void OnBackPressed()
		{
			if (Game.GUI.Mobile.MobileUI.HandleBackButton())
			{
				return;
			}
			base.OnBackPressed();
		}

		private static void RegisterContentTypeReaders()
		{
			// Default.skin embute XNB com type readers do assembly "Gnomoria".
			// Registro explicito independe do nome do assembly Android.
			ContentTypeReaderManager.AddTypeCreator("Game.GUI.Controls.SkinReader, Gnomoria", () => new Game.GUI.Controls.SkinReader());
			ContentTypeReaderManager.AddTypeCreator("Game.GUI.Controls.CursorReader, Gnomoria", () => new Game.GUI.Controls.CursorReader());
			ContentTypeReaderManager.AddTypeCreator("Game.GUI.Controls.LayoutReader, Gnomoria", () => new Game.GUI.Controls.LayoutReader());
		}

		private void ShowStatus(string message)
		{
			_stageMessage = message;
			if (_errorShown)
			{
				return;
			}
			_status.Text = message;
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
				_status.Text = "ERRO em " + _stageMessage + ":\n" + text;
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
			AndroidDisplay.Capture(this);
			if (_game != null)
			{
				_game.RequestDisplayChanges();
				return;
			}
			try
			{
				ShowStatus("Gnomoria: criando instancia...");
				RegisterContentTypeReaders();
				_game = GnomanEmpire.Instance;
				ShowStatus("Gnomoria: obtendo view...");
				View view = (View)_game.Services.GetService(typeof(View));
				if (view == null)
				{
					throw new InvalidOperationException("MonoGame game view nao encontrado nos Services");
				}
				_surfaceView = view as SurfaceView;
				if (_surfaceView != null)
				{
					_surfaceObserver = new SurfaceObserver();
					_surfaceView.Holder.AddCallback(_surfaceObserver);
				}
				ShowStatus("Gnomoria: setcontentview...");
				view.LayoutParameters = new FrameLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.MatchParent);
				_root.AddView(view, 0);
				_root.BringChildToFront(_status);
				SetContentView(_root);
				ShowStatus("Gnomoria: run...");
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
