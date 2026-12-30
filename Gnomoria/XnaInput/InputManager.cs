using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace XnaInput;

public class InputManager : IInputService
{
	private Dictionary<PlayerIndex, Dictionary<string, InputMethod>> PlayerControls;

	private MouseHelper _mouse;

	private KeyboardHelper _keyboard;

	public Dictionary<PlayerIndex, Pad> GamePads;

	public MouseHelper Mouse => _mouse;

	public KeyboardHelper Keyboard => _keyboard;

	public InputMethod ControlGen(PlayerIndex player, Pad.Generator gen)
	{
		return gen(player);
	}

	public InputMethod ControlGen(PlayerIndex player, Buttons button)
	{
		return () => (GamePads[player].IsConnected && GamePads[player].Down(button)) ? 1f : 0f;
	}

	public InputMethod ControlGen(PlayerIndex player, Buttons high, Buttons low)
	{
		return () => ControlGen(player, high)() - ControlGen(player, low)();
	}

	public InputMethod ControlGen(Keys key)
	{
		return () => Keyboard.State.IsKeyDown(key) ? 1f : 0f;
	}

	public InputMethod ControlGen(Keys high, Keys low)
	{
		return () => ControlGen(high)() - ControlGen(low)();
	}

	public InputMethod ControlGen(PlayerIndex player, string source)
	{
		string[] array = source.Split('.');
		return array[0] switch
		{
			"Mouse" => MapMouseString(string.Join(".", array, 1, array.Length - 1)), 
			"Keyboard" => MapKeyboardString(string.Join(".", array, 1, array.Length - 1)), 
			"Pad" => MapPadString(player, string.Join(".", array, 1, array.Length - 1)), 
			_ => throw new Exception("No delegate could be found that matched the string"), 
		};
	}

	public InputMethod ControlGen(PlayerIndex player, string high, string low)
	{
		string[] array = high.Split('.');
		string[] array2 = low.Split('.');
		InputMethod high_del;
		if (array[0] == "GamePad")
		{
			high_del = MapPadString(player, string.Join(".", array, 1, array.Length - 1));
		}
		else
		{
			high_del = MapKeyboardString(string.Join(".", array, 1, array.Length - 1));
		}
		InputMethod low_del;
		if (array2[0] == "GamePad")
		{
			low_del = MapPadString(player, string.Join(".", array2, 1, array2.Length - 1));
		}
		else
		{
			low_del = MapKeyboardString(string.Join(".", array2, 1, array2.Length - 1));
		}
		return () => high_del() - low_del();
	}

	public InputMethod MapPadString(PlayerIndex player, string source)
	{
		string[] array = source.Split('.');
		Buttons pad_button;
		switch (array[0])
		{
		case "ThumbSticks":
			switch (array[1])
			{
			case "Left":
				return (array[2] == "X") ? ControlGen(player, Pad.ThumbSticks.Left.X) : ControlGen(player, Pad.ThumbSticks.Left.Y);
			case "Right":
				return (array[2] == "X") ? ControlGen(player, Pad.ThumbSticks.Right.X) : ControlGen(player, Pad.ThumbSticks.Right.Y);
			}
			break;
		case "Triggers":
			switch (array[1])
			{
			case "Left":
				return ControlGen(player, Pad.Triggers.Left);
			case "Right":
				return ControlGen(player, Pad.Triggers.Right);
			}
			break;
		case "JustPressed":
			pad_button = (Buttons)Enum.Parse(typeof(Buttons), array[1]);
			return () => GamePads[player].JustPressed(pad_button) ? 1f : 0f;
		case "JustReleased":
			pad_button = (Buttons)Enum.Parse(typeof(Buttons), array[1]);
			return () => GamePads[player].JustReleased(pad_button) ? 1f : 0f;
		case "Up":
			pad_button = (Buttons)Enum.Parse(typeof(Buttons), array[1]);
			return () => GamePads[player].Up(pad_button) ? 1f : 0f;
		case "Down":
			pad_button = (Buttons)Enum.Parse(typeof(Buttons), array[1]);
			return () => GamePads[player].Down(pad_button) ? 1f : 0f;
		}
		throw new Exception("No delegate could be found that matched the string");
	}

	public InputMethod MapKeyboardString(string source)
	{
		string[] array = source.Split('.');
		Keys key = (Keys)Enum.Parse(typeof(Keys), array[array.Length - 1]);
		return array[0] switch
		{
			"JustPressed" => () => Keyboard.JustPressed(key) ? 1f : 0f, 
			"JustReleased" => () => Keyboard.JustReleased(key) ? 1f : 0f, 
			"Up" => () => Keyboard.Up(key) ? 1f : 0f, 
			"Down" => () => Keyboard.Down(key) ? 1f : 0f, 
			_ => throw new Exception("No delegate could be found that matched the string"), 
		};
	}

	public InputMethod MapMouseString(string source)
	{
		string[] array = source.Split('.');
		if (array.Length == 2)
		{
			MouseHelper.Button button = (MouseHelper.Button)Enum.Parse(typeof(MouseHelper.Button), array[1]);
			switch (array[0])
			{
			case "JustPressed":
				return Mouse.JustPressed(button);
			case "JustReleased":
				return Mouse.JustReleased(button);
			case "Down":
				return Mouse.Down(button);
			case "Up":
				return Mouse.Up(button);
			}
		}
		return array[0] switch
		{
			"X" => Mouse.X, 
			"Y" => Mouse.Y, 
			"ScrollWheelValue" => Mouse.ScrollWheelValue, 
			"DeltaX" => Mouse.DeltaX, 
			"DeltaY" => Mouse.DeltaY, 
			"DeltaScrollWheelValue" => Mouse.DeltaScrollWheelValue, 
			_ => throw new Exception("No delegate could be found that matched the string"), 
		};
	}

	public void AssignControl(PlayerIndex player, string name, InputMethod method)
	{
		PlayerControls[player][name] = method;
	}

	public void AssignControl(PlayerIndex player, string name, Pad.Generator gen)
	{
		PlayerControls[player][name] = gen(player);
	}

	public void AssignControl(PlayerIndex player, string name, PlayerIndex padPlayer, Pad.Generator gen)
	{
		PlayerControls[player][name] = gen(padPlayer);
	}

	public void AssignControl(PlayerIndex player, string name, Buttons button)
	{
		PlayerControls[player][name] = ControlGen(player, button);
	}

	public void AssignControl(PlayerIndex player, string name, Buttons high, Buttons low)
	{
		PlayerControls[player][name] = ControlGen(player, high, low);
	}

	public void AssignControl(PlayerIndex player, string name, Keys key)
	{
		PlayerControls[player][name] = ControlGen(key);
	}

	public void AssignControl(PlayerIndex player, string name, Keys high, Keys low)
	{
		PlayerControls[player][name] = ControlGen(high, low);
	}

	public void AssignControl(PlayerIndex player, string name, string source)
	{
		PlayerControls[player][name] = ControlGen(player, source);
	}

	public void AssignControl(PlayerIndex player, string name, string high, string low)
	{
		PlayerControls[player][name] = ControlGen(player, high, low);
	}

	public void AssignControl(string name, InputMethod method)
	{
		AssignControl(PlayerIndex.One, name, method);
		AssignControl(PlayerIndex.Two, name, method);
		AssignControl(PlayerIndex.Three, name, method);
		AssignControl(PlayerIndex.Four, name, method);
	}

	public void AssignControl(string name, Pad.Generator gen)
	{
		AssignControl(PlayerIndex.One, name, gen);
		AssignControl(PlayerIndex.Two, name, gen);
		AssignControl(PlayerIndex.Three, name, gen);
		AssignControl(PlayerIndex.Four, name, gen);
	}

	public void AssignControl(string name, PlayerIndex padPlayer, Pad.Generator gen)
	{
		AssignControl(PlayerIndex.One, name, padPlayer, gen);
		AssignControl(PlayerIndex.Two, name, padPlayer, gen);
		AssignControl(PlayerIndex.Three, name, padPlayer, gen);
		AssignControl(PlayerIndex.Four, name, padPlayer, gen);
	}

	public void AssignControl(string name, Buttons button)
	{
		AssignControl(PlayerIndex.One, name, button);
		AssignControl(PlayerIndex.Two, name, button);
		AssignControl(PlayerIndex.Three, name, button);
		AssignControl(PlayerIndex.Four, name, button);
	}

	public void AssignControl(string name, Buttons high, Buttons low)
	{
		AssignControl(PlayerIndex.One, name, high, low);
		AssignControl(PlayerIndex.Two, name, high, low);
		AssignControl(PlayerIndex.Three, name, high, low);
		AssignControl(PlayerIndex.Four, name, high, low);
	}

	public void AssignControl(string name, Keys key)
	{
		AssignControl(PlayerIndex.One, name, key);
		AssignControl(PlayerIndex.Two, name, key);
		AssignControl(PlayerIndex.Three, name, key);
		AssignControl(PlayerIndex.Four, name, key);
	}

	public void AssignControl(string name, Keys high, Keys low)
	{
		AssignControl(PlayerIndex.One, name, high, low);
		AssignControl(PlayerIndex.Two, name, high, low);
		AssignControl(PlayerIndex.Three, name, high, low);
		AssignControl(PlayerIndex.Four, name, high, low);
	}

	public void AssignControl(string name, string source)
	{
		AssignControl(PlayerIndex.One, name, source);
		AssignControl(PlayerIndex.Two, name, source);
		AssignControl(PlayerIndex.Three, name, source);
		AssignControl(PlayerIndex.Four, name, source);
	}

	public void AssignControl(string name, string high, string low)
	{
		AssignControl(PlayerIndex.One, name, high, low);
		AssignControl(PlayerIndex.Two, name, high, low);
		AssignControl(PlayerIndex.Three, name, high, low);
		AssignControl(PlayerIndex.Four, name, high, low);
	}

	public float ControlState(PlayerIndex player, string name)
	{
		if (PlayerControls[player].ContainsKey(name))
		{
			return PlayerControls[player][name]();
		}
		return 0f;
	}

	public InputManager()
	{
		PlayerControls = new Dictionary<PlayerIndex, Dictionary<string, InputMethod>>();
		PlayerControls[PlayerIndex.One] = new Dictionary<string, InputMethod>();
		PlayerControls[PlayerIndex.Two] = new Dictionary<string, InputMethod>();
		PlayerControls[PlayerIndex.Three] = new Dictionary<string, InputMethod>();
		PlayerControls[PlayerIndex.Four] = new Dictionary<string, InputMethod>();
		GamePads = new Dictionary<PlayerIndex, Pad>();
		GamePads[PlayerIndex.One] = new Pad(PlayerIndex.One);
		GamePads[PlayerIndex.Two] = new Pad(PlayerIndex.Two);
		GamePads[PlayerIndex.Three] = new Pad(PlayerIndex.Three);
		GamePads[PlayerIndex.Four] = new Pad(PlayerIndex.Four);
		_mouse = new MouseHelper();
		_keyboard = new KeyboardHelper();
	}

	public void Update(GameTime gameTime)
	{
		GamePads[PlayerIndex.One].Update();
		GamePads[PlayerIndex.Two].Update();
		GamePads[PlayerIndex.Three].Update();
		GamePads[PlayerIndex.Four].Update();
		Mouse.Update();
		Keyboard.Update();
	}
}
