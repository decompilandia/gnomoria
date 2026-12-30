using System;
using System.Collections.Generic;
using Game.GUI.Controls;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class ConsoleWindow : TabControl
{
	public enum Channel
	{
		General,
		System,
		Combat
	}

	private Game.GUI.Controls.Console mConsole;

	private Dictionary<string, Action<string[]>> mConsoleCommands;

	public ConsoleWindow(Manager manager)
		: base(manager)
	{
		Text = "Console";
		Width = 480;
		Height = 240;
		Top = Manager.TargetHeight - Height - Margins.Bottom;
		Left = Manager.TargetWidth - Width - Margins.Right;
		Init();
		AddPage("System");
		AddPage("Combat");
		Movable = true;
		Resizable = true;
		MinimumHeight = 96;
		MinimumWidth = 160;
		mConsole = new Game.GUI.Controls.Console(Manager);
		Game.GUI.Controls.Console console = new Game.GUI.Controls.Console(Manager);
		base.TabPages[0].Add(mConsole);
		base.TabPages[1].Add(console);
		mConsole.Init();
		console.Init();
		console.Width = (mConsole.Width = base.TabPages[0].ClientWidth);
		console.Height = (mConsole.Height = base.TabPages[0].ClientHeight);
		console.Anchor = (mConsole.Anchor = Anchors.All);
		mConsole.Channels.Add(new ConsoleChannel(0, "General", Color.White));
		mConsole.Channels.Add(new ConsoleChannel(1, "System", Color.Yellow));
		mConsole.ChannelsVisible = false;
		console.Channels.Add(new ConsoleChannel(2, "Combat", Color.Orange));
		console.ChannelsVisible = false;
		console.TextBoxVisible = false;
		console.MessageBuffer = mConsole.MessageBuffer;
		mConsole.ChannelFilter.Add(0);
		mConsole.ChannelFilter.Add(1);
		console.ChannelFilter.Add(2);
		mConsole.SelectedChannel = 0;
		console.SelectedChannel = 2;
		mConsole.MessageFormat = ConsoleMessageFormats.None;
		console.MessageFormat = ConsoleMessageFormats.TimeStamp;
		mConsole.MessageSent += Console_MessageSent;
		AddMessage("Enter 'help' to see all available commands.", Channel.System);
		mConsoleCommands = new Dictionary<string, Action<string[]>>();
		AddCommand("Help", Help);
		AddCommand("ShowAllTiles", ShowAllTiles);
		AddCommand("DrawEntireNavGraph", DrawEntireNavGraph);
		AddCommand("DrawNavGraphAtCursor", DrawNavGraphAtCursor);
		AddCommand("DrawNavHoles", DrawNavHoles);
		AddCommand("DrawCharacterPaths", DrawCharacterPaths);
		AddCommand("Rain", Rain);
		AddCommand("ResearchLevel", ResearchLevel);
		AddCommand("GameSpeed", GameSpeed);
		AddCommand("AlwaysShowTile", AlwaysShowTile);
		AddCommand("TeleportCharacters", TeleportCharacters);
	}

	protected internal override void InitSkin()
	{
		if (Manager != null && Manager.Skin != null && Manager.Skin.Controls != null)
		{
			SkinControl skinControl = Manager.Skin.Controls["TabControl"];
			if (skinControl != null)
			{
				Skin = new SkinControl(skinControl);
			}
			else
			{
				Skin = new SkinControl(Manager.Skin.Controls["Control"]);
			}
			return;
		}
		throw new Exception("Control skin cannot be initialized. No skin loaded.");
	}

	public void AddMessage(string msg, Channel channel)
	{
		mConsole.MessageBuffer.Add(new ConsoleMessage(msg, (byte)channel));
	}

	private void Console_MessageSent(object sender, ConsoleMessageEventArgs e)
	{
		string[] array = e.Message.Text.Split(' ');
		if (array.Length >= 1 && mConsoleCommands.TryGetValue(array[0].ToLower(), out var value))
		{
			value(array);
		}
	}

	private void AddCommand(string command, Action<string[]> callback)
	{
		mConsoleCommands.Add(command.ToLower(), callback);
	}

	private void Help(string[] strings)
	{
		foreach (KeyValuePair<string, Action<string[]>> mConsoleCommand in mConsoleCommands)
		{
			AddMessage(mConsoleCommand.Key, Channel.System);
		}
	}

	private void ShowAllTiles(string[] strings)
	{
		int result;
		if (strings.Length != 2)
		{
			AddMessage("'ShowAllTiles bool' ex ShowAllTiles 1", Channel.System);
		}
		else if (int.TryParse(strings[1], out result))
		{
			GnomanEmpire.Instance.Map.ShowAllTiles = result != 0;
		}
	}

	private void DrawEntireNavGraph(string[] strings)
	{
		int result;
		if (strings.Length != 2)
		{
			AddMessage("'DrawEntireNavGraph bool' ex DrawEntireNavGraph 1", Channel.System);
		}
		else if (int.TryParse(strings[1], out result))
		{
			GnomanEmpire.Instance.Map.DrawEntireNavGraph = result != 0;
		}
	}

	private void DrawNavGraphAtCursor(string[] strings)
	{
		int result;
		if (strings.Length != 2)
		{
			AddMessage("'DrawNavGraphAtCursor bool' ex DrawNavGraphAtCursor 1", Channel.System);
		}
		else if (int.TryParse(strings[1], out result))
		{
			GnomanEmpire.Instance.Map.DrawNavGraphAtCursor = result != 0;
		}
	}

	private void DrawNavHoles(string[] strings)
	{
		int result;
		if (strings.Length != 2)
		{
			AddMessage("'DrawNavHoles bool' ex DrawNavHoles 1", Channel.System);
		}
		else if (int.TryParse(strings[1], out result))
		{
			GnomanEmpire.Instance.Map.DrawNavHoles = result != 0;
		}
	}

	private void DrawCharacterPaths(string[] strings)
	{
		int result;
		if (strings.Length != 2)
		{
			AddMessage("'DrawCharacterPaths bool' ex DrawCharacterPaths 1", Channel.System);
		}
		else if (int.TryParse(strings[1], out result))
		{
			Character.DrawCharacterPaths = result != 0;
		}
	}

	private void Rain(string[] strings)
	{
		int result;
		if (strings.Length != 2)
		{
			AddMessage("'Rain bool' ex Rain 1", Channel.System);
		}
		else if (int.TryParse(strings[1], out result))
		{
			GnomanEmpire.Instance.Region.Rain = result != 0;
		}
	}

	private void ResearchLevel(string[] strings)
	{
		int result;
		if (strings.Length != 2)
		{
			AddMessage("'ResearchLevel int' ex ResearchLevel 1", Channel.System);
		}
		else if (int.TryParse(strings[1], out result))
		{
			GnomanEmpire.Instance.Fortress.BlueprintManager.DebugSetResearchLevel(result);
		}
	}

	private void GameSpeed(string[] strings)
	{
		float result;
		if (strings.Length != 2)
		{
			AddMessage("'GameSpeed float' ex GameSpeed 1.0", Channel.System);
		}
		else if (float.TryParse(strings[1], out result))
		{
			GnomanEmpire.Instance.World.GameSpeed.Value = result;
		}
	}

	private void AlwaysShowTile(string[] strings)
	{
		int result;
		if (strings.Length != 2)
		{
			AddMessage("'AlwaysShowTile bool' ex AlwaysShowTile 1", Channel.System);
		}
		else if (int.TryParse(strings[1], out result))
		{
			GnomanEmpire.Instance.World.Region.TileSelectionManager.AlwaysShowTile = result != 0;
		}
	}

	private void TeleportCharacters(string[] strings)
	{
		int result;
		if (strings.Length != 2)
		{
			AddMessage("'TeleportCharacters bool' ex TeleportCharacters 1", Channel.System);
		}
		else if (int.TryParse(strings[1], out result))
		{
			Character.TeleportCharacters = result != 0;
		}
	}
}
