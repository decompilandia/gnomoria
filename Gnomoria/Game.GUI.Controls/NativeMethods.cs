using System;
using System.Runtime.InteropServices;

namespace Game.GUI.Controls;

internal static class NativeMethods
{
	[DllImport("User32.dll", CharSet = CharSet.Unicode)]
	internal static extern IntPtr LoadImage(IntPtr instance, string fileName, uint type, int width, int height, uint load);

	[DllImport("User32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool DestroyCursor(IntPtr cursor);

	internal static IntPtr LoadCursor(string fileName)
	{
		return LoadImage(IntPtr.Zero, fileName, 2u, 0, 0, 16u);
	}

	[DllImport("user32.dll")]
	internal static extern short GetKeyState(int key);
}
