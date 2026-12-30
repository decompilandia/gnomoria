using Microsoft.Xna.Framework.Input;

namespace Game.GUI.Controls;

public class CzechKeyboardLayout : KeyboardLayout
{
	public CzechKeyboardLayout()
	{
		Name = "Czech";
		LayoutList.Clear();
		LayoutList.Add(1029);
	}

	protected override string KeyToString(KeyEventArgs args)
	{
		return args.Key switch
		{
			Keys.D0 => args.Shift ? "0" : "é", 
			Keys.D1 => args.Shift ? "1" : "+", 
			Keys.D2 => args.Shift ? "2" : "ì", 
			Keys.D3 => args.Shift ? "3" : "š", 
			Keys.D4 => args.Shift ? "4" : "è", 
			Keys.D5 => args.Shift ? "5" : "ø", 
			Keys.D6 => args.Shift ? "6" : "ž", 
			Keys.D7 => args.Shift ? "7" : "ý", 
			Keys.D8 => args.Shift ? "8" : "á", 
			Keys.D9 => args.Shift ? "9" : "í", 
			Keys.OemPlus => args.Shift ? "¡" : "\u00b4", 
			Keys.OemMinus => args.Shift ? "%" : "=", 
			Keys.OemOpenBrackets => args.Shift ? "/" : "ú", 
			Keys.OemCloseBrackets => args.Shift ? "(" : ")", 
			Keys.OemQuestion => args.Shift ? "_" : "-", 
			Keys.OemPeriod => args.Shift ? ":" : ".", 
			Keys.OemComma => args.Shift ? "?" : ",", 
			Keys.OemPipe => args.Shift ? "'" : "\u00a8", 
			Keys.Space => " ", 
			Keys.OemSemicolon => args.Shift ? "\"" : "ù", 
			Keys.OemQuotes => args.Shift ? "!" : "§", 
			Keys.OemTilde => args.Shift ? "°" : ";", 
			Keys.Decimal => args.Shift ? "" : ",", 
			_ => base.KeyToString(args), 
		};
	}
}
