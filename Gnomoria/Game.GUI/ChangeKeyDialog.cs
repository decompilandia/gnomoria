using System;
using System.Linq;
using Game.GUI.Controls;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Game.GUI;

public class ChangeKeyDialog : Window
{
	private Tuple<Keys, Keys> mKey;

	private Keys mHeldKey;

	public ChangeKeyDialog(Manager manager, Button button, KeyboardActions action)
		: base(manager)
	{
		ChangeKeyDialog changeKeyDialog = this;
		Init();
		Text = "Assign new key";
		Width = 300;
		Height = 150;
		Resizable = false;
		Center();
		Label label = new Label(Manager);
		label.Init();
		label.Top = label.Margins.Top;
		label.Left = label.Margins.Left;
		label.Text = "Press a key to assign to:";
		label.Width = ClientWidth - label.Margins.Horizontal;
		label.Alignment = Alignment.MiddleCenter;
		Add(label);
		Label label2 = new Label(Manager);
		label2.Init();
		label2.Text = ControlOptions.KeyboardActionFriendlyName(action);
		label2.Width = ClientWidth - label2.Margins.Horizontal;
		label2.Alignment = Alignment.MiddleCenter;
		label2.Top = label.Top + label.Height;
		label2.Left = label2.Margins.Left;
		Add(label2);
		Button button2 = new Button(Manager);
		button2.Top = label2.Top + label2.Height + label2.Margins.Bottom + button2.Margins.Top;
		button2.Left = (ClientWidth - button2.Width) / 2;
		button2.Text = "Cancel";
		Game.GUI.Controls.EventHandler value = delegate
		{
			Close();
		};
		button2.Click += value;
		Add(button2);
		mKey = GnomanEmpire.Instance.Settings.ActionKeyMap[action];
		mHeldKey = Keys.None;
		base.Closing += delegate
		{
			GameSettings settings = GnomanEmpire.Instance.Settings;
			if (changeKeyDialog.mKey.Item2 == Keys.None)
			{
				settings.AssignAction(action, changeKeyDialog.mKey.Item1);
			}
			else
			{
				settings.AssignAction(action, changeKeyDialog.mKey.Item1, changeKeyDialog.mKey.Item2);
			}
			button.Text = settings.GetFriendlyKeyString(action);
			settings.ApplyControlChanges();
			GnomanEmpire.Instance.GuiManager.Remove(changeKeyDialog);
		};
		GnomanEmpire.Instance.GuiManager.Add(this);
	}

	protected internal override void Update(GameTime gameTime)
	{
		base.Update(gameTime);
		InputManager inputManager = GnomanEmpire.Instance.InputManager;
		Keys[] pressedKeys = inputManager.GetPressedKeys();
		Keys[] array = new Keys[6]
		{
			Keys.LeftControl,
			Keys.RightControl,
			Keys.LeftShift,
			Keys.RightShift,
			Keys.LeftAlt,
			Keys.RightAlt
		};
		mHeldKey = Keys.None;
		Keys[] array2 = array;
		foreach (Keys value in array2)
		{
			if (pressedKeys.Contains(value))
			{
				mHeldKey = value;
				break;
			}
		}
		array2 = pressedKeys;
		foreach (Keys value in array2)
		{
			if (array.Contains(value))
			{
				continue;
			}
			if (value == Keys.Escape)
			{
				mKey = new Tuple<Keys, Keys>(Keys.None, Keys.None);
				Close();
				break;
			}
			if (mHeldKey == Keys.None)
			{
				mKey = new Tuple<Keys, Keys>(value, mHeldKey);
			}
			else
			{
				mKey = new Tuple<Keys, Keys>(mHeldKey, value);
			}
			Close();
			break;
		}
	}
}
