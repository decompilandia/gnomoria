using System;
using Microsoft.Xna.Framework;

namespace Game.GUI.Controls;

internal static class Utilities
{
	public static string DeriveControlName(Control control)
	{
		if (control != null)
		{
			try
			{
				string text = control.ToString();
				int num = text.LastIndexOf(".");
				return text.Remove(0, num + 1);
			}
			catch
			{
				return control.ToString();
			}
		}
		return control.ToString();
	}

	public static Color ParseColor(string str)
	{
		string[] array = str.Split(';');
		byte r = byte.MaxValue;
		byte g = byte.MaxValue;
		byte b = byte.MaxValue;
		byte a = byte.MaxValue;
		if (array.Length >= 1)
		{
			r = byte.Parse(array[0]);
		}
		if (array.Length >= 2)
		{
			g = byte.Parse(array[1]);
		}
		if (array.Length >= 3)
		{
			b = byte.Parse(array[2]);
		}
		if (array.Length >= 4)
		{
			a = byte.Parse(array[3]);
		}
		return Color.FromNonPremultiplied(r, g, b, a);
	}

	public static BevelStyle ParseBevelStyle(string str)
	{
		return (BevelStyle)Enum.Parse(typeof(BevelStyle), str, ignoreCase: true);
	}
}
