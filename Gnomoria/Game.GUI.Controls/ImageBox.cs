using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game.GUI.Controls;

public class ImageBox : Control
{
	private Texture2D image = null;

	private SizeMode sizeMode = SizeMode.Normal;

	private Rectangle sourceRect = Rectangle.Empty;

	public Texture2D Image
	{
		get
		{
			return image;
		}
		set
		{
			image = value;
			sourceRect = new Rectangle(0, 0, image.Width, image.Height);
			Invalidate();
			if (!Suspended)
			{
				OnImageChanged(new EventArgs());
			}
		}
	}

	public Rectangle SourceRect
	{
		get
		{
			return sourceRect;
		}
		set
		{
			if (image != null)
			{
				int num = value.Left;
				int num2 = value.Top;
				int num3 = value.Width;
				int num4 = value.Height;
				if (num < 0)
				{
					num = 0;
				}
				if (num2 < 0)
				{
					num2 = 0;
				}
				if (num3 > image.Width)
				{
					num3 = image.Width;
				}
				if (num4 > image.Height)
				{
					num4 = image.Height;
				}
				if (num + num3 > image.Width)
				{
					num3 = image.Width - num;
				}
				if (num2 + num4 > image.Height)
				{
					num4 = image.Height - num2;
				}
				sourceRect = new Rectangle(num, num2, num3, num4);
			}
			else if (image != null)
			{
				sourceRect = new Rectangle(0, 0, image.Width, image.Height);
			}
			else
			{
				sourceRect = Rectangle.Empty;
			}
			Invalidate();
		}
	}

	public SizeMode SizeMode
	{
		get
		{
			return sizeMode;
		}
		set
		{
			if (value == SizeMode.Auto && image != null)
			{
				Width = image.Width;
				Height = image.Height;
			}
			sizeMode = value;
			Invalidate();
			if (!Suspended)
			{
				OnSizeModeChanged(new EventArgs());
			}
		}
	}

	public event EventHandler ImageChanged;

	public event EventHandler SizeModeChanged;

	public ImageBox(Manager manager)
		: base(manager)
	{
	}

	public override void Init()
	{
		base.Init();
		CanFocus = false;
		Color = Color.White;
	}

	protected override void DrawControl(Renderer renderer, Rectangle rect, GameTime gameTime)
	{
		if (image != null)
		{
			if (sizeMode == SizeMode.Normal)
			{
				renderer.Draw(image, rect.X, rect.Y, sourceRect, Color);
			}
			else if (sizeMode == SizeMode.Auto)
			{
				renderer.Draw(image, rect.X, rect.Y, sourceRect, Color);
			}
			else if (sizeMode == SizeMode.Stretched)
			{
				renderer.Draw(image, rect, sourceRect, Color);
			}
			else if (sizeMode == SizeMode.Centered)
			{
				int num = rect.X + rect.Width / 2 - image.Width / 2;
				int num2 = rect.Y + rect.Height / 2 - image.Height / 2;
				renderer.Draw(image, num, num2, sourceRect, Color);
			}
		}
	}

	protected virtual void OnImageChanged(EventArgs e)
	{
		if (this.ImageChanged != null)
		{
			this.ImageChanged(this, e);
		}
	}

	protected virtual void OnSizeModeChanged(EventArgs e)
	{
		if (this.SizeModeChanged != null)
		{
			this.SizeModeChanged(this, e);
		}
	}
}
