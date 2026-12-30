using Game.GUI.Controls;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class MilitaryUI : TabbedWindow
{
	private static int mWidth = 700;

	private static int mHeight = 400;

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

	public MilitaryUI(Manager manager)
		: base(manager)
	{
		Text = "Military";
		MinimumWidth = 300;
		Width = 700;
		Height = 400;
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
		AddPage("Overview", new MilitaryOverviewUI(Manager));
		AddPage("Enemies", new EnemiesUI(Manager));
		AddPage("Squads", new SquadUI(Manager));
		AddPage("Formations", new FormationUI(Manager));
		AddPage("Positions", new SquadPositionUI(Manager));
		AddPage("Uniforms", new UniformUI(Manager));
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
