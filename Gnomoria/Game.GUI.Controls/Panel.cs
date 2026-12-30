using Microsoft.Xna.Framework;

namespace Game.GUI.Controls;

public class Panel : Container
{
	private Bevel bevel = null;

	private BevelStyle bevelStyle = BevelStyle.None;

	private BevelBorder bevelBorder = BevelBorder.None;

	private int bevelMargin = 0;

	private Color bevelColor = Color.Transparent;

	public BevelStyle BevelStyle
	{
		get
		{
			return bevelStyle;
		}
		set
		{
			if (this.bevelStyle != value)
			{
				BevelStyle bevelStyle2 = (bevel.Style = value);
				this.bevelStyle = bevelStyle2;
				AdjustMargins();
				if (!Suspended)
				{
					OnBevelStyleChanged(new EventArgs());
				}
			}
		}
	}

	public BevelBorder BevelBorder
	{
		get
		{
			return bevelBorder;
		}
		set
		{
			if (this.bevelBorder != value)
			{
				BevelBorder bevelBorder2 = (bevel.Border = value);
				this.bevelBorder = bevelBorder2;
				bevel.Visible = this.bevelBorder != BevelBorder.None;
				AdjustMargins();
				if (!Suspended)
				{
					OnBevelBorderChanged(new EventArgs());
				}
			}
		}
	}

	public int BevelMargin
	{
		get
		{
			return bevelMargin;
		}
		set
		{
			if (bevelMargin != value)
			{
				bevelMargin = value;
				AdjustMargins();
				if (!Suspended)
				{
					OnBevelMarginChanged(new EventArgs());
				}
			}
		}
	}

	public virtual Color BevelColor
	{
		get
		{
			return bevelColor;
		}
		set
		{
			bevel.Color = (bevelColor = value);
		}
	}

	public event EventHandler BevelBorderChanged;

	public event EventHandler BevelStyleChanged;

	public event EventHandler BevelMarginChanged;

	public Panel(Manager manager)
		: base(manager)
	{
		Passive = false;
		CanFocus = false;
		Width = 64;
		Height = 64;
		bevel = new Bevel(Manager);
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		if (disposing)
		{
			bevel.Dispose();
		}
	}

	public override void Init()
	{
		base.Init();
		bevel.Init();
		bevel.Style = bevelStyle;
		bevel.Border = bevelBorder;
		bevel.Left = 0;
		bevel.Top = 0;
		bevel.Width = Width;
		bevel.Height = Height;
		bevel.Color = bevelColor;
		bevel.Visible = bevelBorder != BevelBorder.None;
		bevel.Anchor = Anchors.All;
		Add(bevel, client: false);
		AdjustMargins();
	}

	protected internal override void InitSkin()
	{
		base.InitSkin();
		Skin = new SkinControl(Manager.Skin.Controls["Panel"]);
	}

	protected override void AdjustMargins()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = bevelMargin;
		if (bevelBorder != 0)
		{
			num5 = ((bevelStyle == BevelStyle.Flat) ? (num5 + 1) : (num5 + 2));
			if (bevelBorder == BevelBorder.Left || bevelBorder == BevelBorder.All)
			{
				num = num5;
			}
			if (bevelBorder == BevelBorder.Top || bevelBorder == BevelBorder.All)
			{
				num2 = num5;
			}
			if (bevelBorder == BevelBorder.Right || bevelBorder == BevelBorder.All)
			{
				num3 = num5;
			}
			if (bevelBorder == BevelBorder.Bottom || bevelBorder == BevelBorder.All)
			{
				num4 = num5;
			}
		}
		ClientMargins = new Margins(Skin.ClientMargins.Left + num, Skin.ClientMargins.Top + num2, Skin.ClientMargins.Right + num3, Skin.ClientMargins.Bottom + num4);
		base.AdjustMargins();
	}

	protected override void DrawControl(Renderer renderer, Rectangle rect, GameTime gameTime)
	{
		int num = rect.Left;
		int num2 = rect.Top;
		int num3 = rect.Width;
		int num4 = rect.Height;
		int num5 = bevelMargin;
		if (bevelBorder != 0)
		{
			num5 = ((bevelStyle == BevelStyle.Flat) ? (num5 + 1) : (num5 + 2));
			if (bevelBorder == BevelBorder.Left || bevelBorder == BevelBorder.All)
			{
				num += num5;
				num3 -= num5;
			}
			if (bevelBorder == BevelBorder.Top || bevelBorder == BevelBorder.All)
			{
				num2 += num5;
				num4 -= num5;
			}
			if (bevelBorder == BevelBorder.Right || bevelBorder == BevelBorder.All)
			{
				num3 -= num5;
			}
			if (bevelBorder == BevelBorder.Bottom || bevelBorder == BevelBorder.All)
			{
				num4 -= num5;
			}
		}
		base.DrawControl(renderer, new Rectangle(num, num2, num3, num4), gameTime);
	}

	protected virtual void OnBevelBorderChanged(EventArgs e)
	{
		if (this.BevelBorderChanged != null)
		{
			this.BevelBorderChanged(this, e);
		}
	}

	protected virtual void OnBevelStyleChanged(EventArgs e)
	{
		if (this.BevelStyleChanged != null)
		{
			this.BevelStyleChanged(this, e);
		}
	}

	protected virtual void OnBevelMarginChanged(EventArgs e)
	{
		if (this.BevelMarginChanged != null)
		{
			this.BevelMarginChanged(this, e);
		}
	}
}
