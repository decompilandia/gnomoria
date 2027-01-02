// Used only by validation/touch/verify.py. The production Android paths compile
// against desktop MonoGame so managed input/map/job code can run without Android.
using System;
namespace Gnomoria.Android
{
	public static class AndroidDisplay
	{
		public static int Width = 1080;
		public static int Height = 2400;
		public static float UIScale = 3;
	}
}
namespace Microsoft.Xna.Framework
{
	public static class AndroidGameActivity
	{
		public static event EventHandler Paused;
		public static event EventHandler Resumed;
	}
}
