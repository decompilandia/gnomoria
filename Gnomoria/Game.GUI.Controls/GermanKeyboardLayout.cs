using Microsoft.Xna.Framework.Input;

namespace Game.GUI.Controls;

public class GermanKeyboardLayout : KeyboardLayout
{
	public GermanKeyboardLayout()
	{
		Name = "German";
		LayoutList.Clear();
		LayoutList.Add(1031);
	}

	protected override string KeyToString(KeyEventArgs args)
	{
		return args.Key switch
		{
			Keys.D0 => args.Shift ? "=" : "0", 
			Keys.D1 => args.Shift ? "!" : "1", 
			Keys.D2 => args.Shift ? "\"" : "2", 
			Keys.D3 => args.Shift ? "§" : "3", 
			Keys.D4 => args.Shift ? "$" : "4", 
			Keys.D5 => args.Shift ? "%" : "5", 
			Keys.D6 => args.Shift ? "&" : "6", 
			Keys.D7 => args.Shift ? "/" : "7", 
			Keys.D8 => args.Shift ? "*" : "8", 
			Keys.D9 => args.Shift ? "(" : "9", 
			Keys.OemPlus => args.Shift ? "*" : "+", 
			Keys.OemMinus => args.Shift ? "_" : "-", 
			Keys.OemOpenBrackets => args.Shift ? "?" : "ß", 
			Keys.OemCloseBrackets => args.Shift ? "`" : "\u00b4", 
			Keys.OemQuestion => args.Shift ? "'" : "#", 
			Keys.OemPeriod => args.Shift ? ":" : ".", 
			Keys.OemComma => args.Shift ? ";" : ",", 
			Keys.OemPipe => args.Shift ? "°" : "^", 
			Keys.Space => " ", 
			Keys.OemSemicolon => args.Shift ? "Ü" : "ü", 
			Keys.OemQuotes => args.Shift ? "Ä" : "ä", 
			Keys.OemTilde => args.Shift ? "Ö" : "ö", 
			Keys.Decimal => args.Shift ? "" : ".", 
			_ => base.KeyToString(args), 
		};
	}
}
