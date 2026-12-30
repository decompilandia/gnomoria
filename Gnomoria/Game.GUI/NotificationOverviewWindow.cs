using Game.GUI.Controls;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class NotificationOverviewWindow : TabbedWindow
{
	private static int mWidth = 640;

	private static int mHeight = 480;

	private static Vector2 mPosition = new Vector2(-1f);

	public static int DefaultWidth
	{
		get
		{
			return mWidth;
		}
		set
		{
			mWidth = value;
		}
	}

	public static int DefaultHeight
	{
		get
		{
			return mHeight;
		}
		set
		{
			mHeight = value;
		}
	}

	public static Vector2 DefaultPosition
	{
		get
		{
			return mPosition;
		}
		set
		{
			mPosition = value;
		}
	}

	public NotificationOverviewWindow(Manager manager)
		: base(manager)
	{
		Text = "Events";
		Width = 640;
		Resizable = false;
		Center();
		if (mWidth < MinimumWidth)
		{
			mWidth = MinimumWidth;
		}
		if (mHeight < MinimumHeight)
		{
			mHeight = MinimumHeight;
		}
		if (mPosition.X < 0f || mPosition.Y < 0f || mPosition.X + (float)mWidth >= (float)Manager.ScreenWidth || mPosition.Y + (float)mHeight >= (float)Manager.ScreenHeight)
		{
			mWidth = Width;
			mHeight = Height;
			mPosition.X = Left;
			mPosition.Y = Top;
		}
		AddPage("Events", new NotificationOverviewUI(Manager));
		CombatLogUI combatLogUI = new CombatLogUI(Manager);
		AddPage("Combat", combatLogUI);
		combatLogUI.ClearButton.Enabled = false;
		combatLogUI.SaveButton.Enabled = false;
		Width = mWidth;
		Height = mHeight;
		Left = (int)mPosition.X;
		Top = (int)mPosition.Y;
		base.Resize += delegate
		{
			mWidth = Width;
			mHeight = Height;
			mPosition.X = Left;
			mPosition.Y = Top;
		};
		base.Move += delegate
		{
			mPosition.X = Left;
			mPosition.Y = Top;
		};
	}

	public override void Close()
	{
		base.Close();
		GnomanEmpire.Instance.Settings.ApplyUIChanges();
	}
}
