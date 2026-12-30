using System.Collections.Generic;
using Microsoft.Xna.Framework.Input;

namespace Game.GUI.Controls;

public class KeyboardLayout
{
	private string name = "English";

	public List<int> LayoutList = new List<int>();

	public virtual string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	public KeyboardLayout()
	{
		LayoutList.Add(1033);
	}

	public virtual string GetKey(KeyEventArgs args)
	{
		string result = "";
		if (args.Caps && !args.Shift)
		{
			result = KeyToString(args).ToUpper();
		}
		else if (!args.Caps && args.Shift)
		{
			result = KeyToString(args).ToUpper();
		}
		else if (args.Caps && args.Shift)
		{
			result = KeyToString(args).ToLower();
		}
		else if (!args.Caps && !args.Shift)
		{
			result = KeyToString(args).ToLower();
		}
		return result;
	}

	protected virtual string KeyToString(KeyEventArgs args)
	{
		return args.Key switch
		{
			Keys.A => "a", 
			Keys.B => "b", 
			Keys.C => "c", 
			Keys.D => "d", 
			Keys.E => "e", 
			Keys.F => "f", 
			Keys.G => "g", 
			Keys.H => "h", 
			Keys.I => "i", 
			Keys.J => "j", 
			Keys.K => "k", 
			Keys.L => "l", 
			Keys.M => "m", 
			Keys.N => "n", 
			Keys.O => "o", 
			Keys.P => "p", 
			Keys.Q => "q", 
			Keys.R => "r", 
			Keys.S => "s", 
			Keys.T => "t", 
			Keys.U => "u", 
			Keys.V => "v", 
			Keys.W => "w", 
			Keys.X => "x", 
			Keys.Y => "y", 
			Keys.Z => "z", 
			Keys.D0 => args.Shift ? ")" : "0", 
			Keys.D1 => args.Shift ? "!" : "1", 
			Keys.D2 => args.Shift ? "@" : "2", 
			Keys.D3 => args.Shift ? "#" : "3", 
			Keys.D4 => args.Shift ? "$" : "4", 
			Keys.D5 => args.Shift ? "%" : "5", 
			Keys.D6 => args.Shift ? "^" : "6", 
			Keys.D7 => args.Shift ? "&" : "7", 
			Keys.D8 => args.Shift ? "*" : "8", 
			Keys.D9 => args.Shift ? "(" : "9", 
			Keys.OemPlus => args.Shift ? "+" : "=", 
			Keys.OemMinus => args.Shift ? "_" : "-", 
			Keys.OemOpenBrackets => args.Shift ? "{" : "[", 
			Keys.OemCloseBrackets => args.Shift ? "}" : "]", 
			Keys.OemQuestion => args.Shift ? "?" : "/", 
			Keys.OemPeriod => args.Shift ? ">" : ".", 
			Keys.OemComma => args.Shift ? "<" : ",", 
			Keys.OemPipe => args.Shift ? "|" : "\\", 
			Keys.Space => " ", 
			Keys.OemSemicolon => args.Shift ? ":" : ";", 
			Keys.OemQuotes => args.Shift ? "\"" : "'", 
			Keys.OemTilde => args.Shift ? "~" : "`", 
			Keys.NumPad0 => args.Shift ? "" : "0", 
			Keys.NumPad1 => args.Shift ? "" : "1", 
			Keys.NumPad2 => args.Shift ? "" : "2", 
			Keys.NumPad3 => args.Shift ? "" : "3", 
			Keys.NumPad4 => args.Shift ? "" : "4", 
			Keys.NumPad5 => args.Shift ? "" : "5", 
			Keys.NumPad6 => args.Shift ? "" : "6", 
			Keys.NumPad7 => args.Shift ? "" : "7", 
			Keys.NumPad8 => args.Shift ? "" : "8", 
			Keys.NumPad9 => args.Shift ? "" : "9", 
			Keys.Decimal => args.Shift ? "" : ".", 
			Keys.Divide => args.Shift ? "/" : "/", 
			Keys.Multiply => args.Shift ? "*" : "*", 
			Keys.Subtract => args.Shift ? "-" : "-", 
			Keys.Add => args.Shift ? "+" : "+", 
			_ => "", 
		};
	}
}
