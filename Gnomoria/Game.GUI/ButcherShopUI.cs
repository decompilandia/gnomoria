using Game.GUI.Controls;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class ButcherShopUI : TabbedWindow
{
	private static int mWidth = 560;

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

	public ButcherShopUI(Manager manager, ButcherShop workshop)
		: base(manager)
	{
		WorkshopDef workshopDef = GnomanEmpire.Instance.GameDefs.WorkshopDef(workshop.WorkshopID);
		Text = workshopDef.Name;
		MinimumWidth = 560;
		MinimumHeight = 400;
		Width = 560;
		Height = 400;
		Resizable = true;
		AddPage("Overview", new ButcherShopOverviewUI(Manager, workshop));
		AddPage("Butcher", new ButcherShopCraftUI(Manager, workshop));
		mTabControl.SelectedIndex = 1;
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
		if (workshopDef.AudioEventClick != "")
		{
			GnomanEmpire.Instance.AudioManager.FireSFXEvent2D(workshopDef.AudioEventClick);
		}
	}

	public override void Close()
	{
		base.Close();
		GnomanEmpire.Instance.Settings.ApplyUIChanges();
	}
}
