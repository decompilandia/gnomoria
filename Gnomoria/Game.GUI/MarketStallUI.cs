using Game.GUI.Controls;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class MarketStallUI : TabbedWindow
{
	private static int mWidth = 770;

	private static int mHeight = 430;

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

	public MarketStallUI(Manager manager, MarketStall marketStall)
		: base(manager)
	{
		WorkshopDef workshopDef = GnomanEmpire.Instance.GameDefs.WorkshopDef(marketStall.WorkshopID);
		Init();
		MinimumHeight = 430;
		MinimumWidth = 770;
		Height = 430;
		Width = 770;
		Resizable = true;
		if (!marketStall.HasMerchant)
		{
			Text = $"Vacant {workshopDef.Name}";
		}
		else
		{
			Merchant merchant = marketStall.Merchant;
			Text = $"{merchant.Name()}'s {workshopDef.Name}";
		}
		AddPage("Trade", new MarketStallTradeUI(Manager, marketStall));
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
