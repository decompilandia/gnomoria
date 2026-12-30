using Game.GUI.Controls;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class ViewFactionUI : TabbedWindow
{
	private static int mWidth = 550;

	private static int mHeight = 420;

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

	public ViewFactionUI(Manager manager, Faction faction)
		: base(manager)
	{
		Text = faction.Name;
		MinimumHeight = 420;
		MinimumWidth = 550;
		Height = 420;
		Width = 550;
		Resizable = true;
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
		AddPage("Overview", new FactionOverviewUI(Manager, faction));
		OnActivate();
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
