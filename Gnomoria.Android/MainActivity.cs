using System;
using System.Threading;
using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Runtime;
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
		AlwaysRetainTaskState = true,
		LaunchMode = LaunchMode.SingleInstance,
		ScreenOrientation = ScreenOrientation.Landscape,
		Theme = "@android:style/Theme.NoTitleBar.Fullscreen",
		ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.Keyboard | ConfigChanges.KeyboardHidden | ConfigChanges.ScreenSize | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize)]
	public class MainActivity : Microsoft.Xna.Framework.AndroidGameActivity
	{
		private const string Tag = "Gnomoria";

		private GnomanEmpire _game;

		protected override void OnCreate(Bundle bundle)
		{
			base.OnCreate(bundle);
			AndroidEnvironment.UnhandledExceptionRaiser += delegate(object sender, RaiseThrowableEventArgs args)
			{
				Log.Error(Tag, "unhandled: " + args.Exception);
			};
			AppDomain.CurrentDomain.UnhandledException += delegate(object sender, UnhandledExceptionEventArgs args)
			{
				Log.Error(Tag, "domain unhandled: " + args.ExceptionObject);
			};

			TextView loading = new TextView(this);
			loading.Text = "Gnomoria: preparando dados...";
			loading.Gravity = GravityFlags.Center;
			SetContentView(loading);

			// Copiar Content (168MB) na thread principal estoura o ANR. Prepara
			// em background e so cria/roda o jogo quando terminar.
			Thread thread = new Thread((ThreadStart)delegate
			{
				try
				{
					ContentExtractor.Prepare(this);
				}
				catch (Exception ex)
				{
					Log.Error(Tag, "content prepare failed: " + ex);
				}
				RunOnUiThread(StartGame);
			});
			thread.IsBackground = true;
			thread.Start();
		}

		private void StartGame()
		{
			if (_game != null)
			{
				return;
			}
			try
			{
				_game = GnomanEmpire.Instance;
				View view = (View)_game.Services.GetService(typeof(View));
				SetContentView(view);
				_game.Run();
			}
			catch (Exception ex)
			{
				Log.Error(Tag, "start failed: " + ex);
				Toast.MakeText(this, "Falha ao iniciar: " + ex.Message, ToastLength.Long).Show();
			}
		}
	}
}
