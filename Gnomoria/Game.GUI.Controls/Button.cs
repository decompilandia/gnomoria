using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game.GUI.Controls;

public class Button : ButtonBase
{
	private const string skButton = "Button";

	private const string lrButton = "Control";

	private Glyph glyph = null;

	private ModalResult modalResult = ModalResult.None;

	private ButtonMode mode = ButtonMode.Normal;

	private bool pushed = false;

	public Glyph Glyph
	{
		get
		{
			return glyph;
		}
		set
		{
			glyph = value;
			if (!Suspended)
			{
				OnGlyphChanged(new EventArgs());
			}
		}
	}

	public ModalResult ModalResult
	{
		get
		{
			return modalResult;
		}
		set
		{
			modalResult = value;
		}
	}

	public ButtonMode Mode
	{
		get
		{
			return mode;
		}
		set
		{
			mode = value;
		}
	}

	public bool Pushed
	{
		get
		{
			return pushed;
		}
		set
		{
			pushed = value;
			Invalidate();
		}
	}

	public event EventHandler GlyphChanged;

	public Button(Manager manager)
		: base(manager)
	{
		SetDefaultSize(72, 24);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
		}
		base.Dispose(disposing);
	}

	public override void Init()
	{
		base.Init();
	}

	protected internal override void InitSkin()
	{
		base.InitSkin();
		Skin = new SkinControl(Manager.Skin.Controls["Button"]);
	}

	protected override void DrawControl(Renderer renderer, Rectangle rect, GameTime gameTime)
	{
		if (mode == ButtonMode.PushButton && pushed)
		{
			SkinLayer skinLayer = Skin.Layers["Control"];
			renderer.DrawLayer(skinLayer, rect, skinLayer.States.Pressed.Color, skinLayer.States.Pressed.Index);
			if (skinLayer.States.Pressed.Overlay)
			{
				renderer.DrawLayer(skinLayer, rect, skinLayer.Overlays.Pressed.Color, skinLayer.Overlays.Pressed.Index);
			}
		}
		else
		{
			base.DrawControl(renderer, rect, gameTime);
		}
		SkinLayer skinLayer2 = Skin.Layers["Control"];
		SpriteFont spriteFont = ((skinLayer2.Text != null && skinLayer2.Text.Font != null) ? skinLayer2.Text.Font.Resource : null);
		Color white = Color.White;
		int ox = 0;
		int oy = 0;
		if (ControlState == ControlState.Pressed)
		{
			if (skinLayer2.Text != null)
			{
				white = skinLayer2.Text.Colors.Pressed;
			}
			ox = 1;
			oy = 1;
		}
		if (glyph != null)
		{
			Margins contentMargins = skinLayer2.ContentMargins;
			renderer.DrawGlyph(rect: new Rectangle(rect.Left + contentMargins.Left, rect.Top + contentMargins.Top, rect.Width - contentMargins.Horizontal, rect.Height - contentMargins.Vertical), glyph: glyph);
		}
		else
		{
			renderer.DrawString(this, skinLayer2, Text, rect, margins: true, ox, oy);
		}
	}

	private void OnGlyphChanged(EventArgs e)
	{
		if (this.GlyphChanged != null)
		{
			this.GlyphChanged(this, e);
		}
	}

	protected override void OnClick(EventArgs e)
	{
		MouseEventArgs mouseEventArgs = ((e is MouseEventArgs) ? ((MouseEventArgs)e) : new MouseEventArgs());
		if (mouseEventArgs.Button == MouseButton.Left || mouseEventArgs.Button == MouseButton.None)
		{
			pushed = !pushed;
		}
		base.OnClick(e);
		if ((mouseEventArgs.Button == MouseButton.Left || mouseEventArgs.Button == MouseButton.None) && Root != null && Root is Window)
		{
			Window window = (Window)Root;
			if (ModalResult != 0)
			{
				window.Close(ModalResult);
			}
		}
	}
}
