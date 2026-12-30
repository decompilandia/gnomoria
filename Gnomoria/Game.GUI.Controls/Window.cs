using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game.GUI.Controls;

public class Window : ModalContainer
{
	private const string skWindow = "Window";

	private const string lrWindow = "Control";

	private const string lrCaption = "Caption";

	private const string lrFrameTop = "FrameTop";

	private const string lrFrameLeft = "FrameLeft";

	private const string lrFrameRight = "FrameRight";

	private const string lrFrameBottom = "FrameBottom";

	private const string lrIcon = "Icon";

	private const string skButton = "Window.CloseButton";

	private const string lrButton = "Control";

	private const string skShadow = "Window.Shadow";

	private const string lrShadow = "Control";

	private Button btnClose;

	private bool closeButtonVisible = true;

	private bool iconVisible = false;

	private Texture2D icon = null;

	private bool shadow = true;

	private bool captionVisible = true;

	private bool borderVisible = true;

	private byte oldAlpha = byte.MaxValue;

	private byte dragAlpha = 200;

	public virtual Texture2D Icon
	{
		get
		{
			return icon;
		}
		set
		{
			icon = value;
		}
	}

	public virtual bool Shadow
	{
		get
		{
			return shadow;
		}
		set
		{
			shadow = value;
		}
	}

	public virtual bool CloseButtonVisible
	{
		get
		{
			return closeButtonVisible;
		}
		set
		{
			closeButtonVisible = value;
			if (btnClose != null)
			{
				btnClose.Visible = value;
			}
		}
	}

	public virtual bool IconVisible
	{
		get
		{
			return iconVisible;
		}
		set
		{
			iconVisible = value;
		}
	}

	public virtual bool CaptionVisible
	{
		get
		{
			return captionVisible;
		}
		set
		{
			captionVisible = value;
			AdjustMargins();
		}
	}

	public virtual bool BorderVisible
	{
		get
		{
			return borderVisible;
		}
		set
		{
			borderVisible = value;
			AdjustMargins();
		}
	}

	public virtual byte DragAlpha
	{
		get
		{
			return dragAlpha;
		}
		set
		{
			dragAlpha = value;
		}
	}

	public Window(Manager manager)
		: base(manager)
	{
		CheckLayer(Skin, "Control");
		CheckLayer(Skin, "Caption");
		CheckLayer(Skin, "FrameTop");
		CheckLayer(Skin, "FrameLeft");
		CheckLayer(Skin, "FrameRight");
		CheckLayer(Skin, "FrameBottom");
		CheckLayer(Manager.Skin.Controls["Window.CloseButton"], "Control");
		CheckLayer(Manager.Skin.Controls["Window.Shadow"], "Control");
		SetDefaultSize(640, 480);
		SetMinimumSize(100, 75);
		btnClose = new Button(manager);
		btnClose.Skin = new SkinControl(Manager.Skin.Controls["Window.CloseButton"]);
		btnClose.Init();
		btnClose.Detached = true;
		btnClose.CanFocus = false;
		btnClose.Text = null;
		btnClose.Click += btnClose_Click;
		btnClose.SkinChanged += btnClose_SkinChanged;
		AdjustMargins();
		AutoScroll = true;
		Movable = true;
		Resizable = true;
		Center();
		Add(btnClose, client: false);
		oldAlpha = Alpha;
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
#if ANDROID
		MinimumWidth = 100;
		MinimumHeight = 75;
		HorizontalScrollBarEnabled = false;
		Resizable = false;
#endif
		SkinLayer skinLayer = btnClose.Skin.Layers["Control"];
		btnClose.Width = skinLayer.Width - btnClose.Skin.OriginMargins.Horizontal;
		btnClose.Height = skinLayer.Height - btnClose.Skin.OriginMargins.Vertical;
		btnClose.Left = OriginWidth - Skin.OriginMargins.Right - btnClose.Width + skinLayer.OffsetX;
		btnClose.Top = Skin.OriginMargins.Top + skinLayer.OffsetY;
		btnClose.Anchor = Anchors.Top | Anchors.Right;
#if ANDROID
		int closeSize = 32;
		btnClose.Width = closeSize;
		btnClose.Height = closeSize;
		btnClose.Left = OriginWidth - Skin.OriginMargins.Right - closeSize - 2;
		btnClose.Top = Math.Max(0, (Skin.Layers["Caption"].Height - closeSize) / 2);
#endif
	}

	protected internal override void InitSkin()
	{
		base.InitSkin();
		Skin = new SkinControl(Manager.Skin.Controls["Window"]);
		AdjustMargins();
	}

#if ANDROID
	public override void ShowModal()
	{
		MobileLayout.PrepareWindow(this);
		base.ShowModal();
	}
#endif

	private void btnClose_SkinChanged(object sender, EventArgs e)
	{
		btnClose.Skin = new SkinControl(Manager.Skin.Controls["Window.CloseButton"]);
	}

	internal override void Render(Renderer renderer, GameTime gameTime)
	{
		if (Visible && Shadow)
		{
			SkinControl skinControl = Manager.Skin.Controls["Window.Shadow"];
			SkinLayer skinLayer = skinControl.Layers["Control"];
			Color color = Color.FromNonPremultiplied(skinLayer.States.Enabled.Color.R, skinLayer.States.Enabled.Color.G, skinLayer.States.Enabled.Color.B, Alpha);
			renderer.Begin(BlendingMode.Default);
			renderer.DrawLayer(skinLayer, new Rectangle(Left - skinControl.OriginMargins.Left, Top - skinControl.OriginMargins.Top, Width + skinControl.OriginMargins.Horizontal, Height + skinControl.OriginMargins.Vertical), color, 0);
			renderer.End();
		}
		base.Render(renderer, gameTime);
	}

	private Rectangle GetIconRect()
	{
		SkinLayer skinLayer = Skin.Layers["Caption"];
		SkinLayer skinLayer2 = Skin.Layers["Icon"];
		int num = skinLayer.Height - skinLayer.ContentMargins.Vertical;
		return new Rectangle(base.DrawingRect.Left + skinLayer.ContentMargins.Left + skinLayer2.OffsetX, base.DrawingRect.Top + skinLayer.ContentMargins.Top + skinLayer2.OffsetY, num, num);
	}

	protected override void DrawControl(Renderer renderer, Rectangle rect, GameTime gameTime)
	{
		SkinLayer skinLayer = (captionVisible ? Skin.Layers["Caption"] : Skin.Layers["FrameTop"]);
		SkinLayer skinLayer2 = Skin.Layers["FrameLeft"];
		SkinLayer skinLayer3 = Skin.Layers["FrameRight"];
		SkinLayer skinLayer4 = Skin.Layers["FrameBottom"];
		SkinLayer skinLayer5 = Skin.Layers["Icon"];
		SpriteFont resource = skinLayer.Text.Font.Resource;
		Color color = skinLayer.Text.Colors.Enabled;
		LayerStates layerStates;
		LayerStates layerStates2;
		LayerStates layerStates3;
		LayerStates layerStates4;
		if ((Focused || (Manager.FocusedControl != null && Manager.FocusedControl.Root == Root)) && ControlState != ControlState.Disabled)
		{
			layerStates = skinLayer.States.Focused;
			layerStates2 = skinLayer2.States.Focused;
			layerStates3 = skinLayer3.States.Focused;
			layerStates4 = skinLayer4.States.Focused;
			color = skinLayer.Text.Colors.Focused;
		}
		else if (ControlState == ControlState.Disabled)
		{
			layerStates = skinLayer.States.Disabled;
			layerStates2 = skinLayer2.States.Disabled;
			layerStates3 = skinLayer3.States.Disabled;
			layerStates4 = skinLayer4.States.Disabled;
			color = skinLayer.Text.Colors.Disabled;
		}
		else
		{
			layerStates = skinLayer.States.Enabled;
			layerStates2 = skinLayer2.States.Enabled;
			layerStates3 = skinLayer3.States.Enabled;
			layerStates4 = skinLayer4.States.Enabled;
			color = skinLayer.Text.Colors.Enabled;
		}
		renderer.DrawLayer(Skin.Layers["Control"], rect, Skin.Layers["Control"].States.Enabled.Color, Skin.Layers["Control"].States.Enabled.Index);
		if (borderVisible)
		{
			renderer.DrawLayer(skinLayer, new Rectangle(rect.Left, rect.Top, rect.Width, skinLayer.Height), layerStates.Color, layerStates.Index);
			renderer.DrawLayer(skinLayer2, new Rectangle(rect.Left, rect.Top + skinLayer.Height, skinLayer2.Width, rect.Height - skinLayer.Height - skinLayer4.Height), layerStates2.Color, layerStates2.Index);
			renderer.DrawLayer(skinLayer3, new Rectangle(rect.Right - skinLayer3.Width, rect.Top + skinLayer.Height, skinLayer3.Width, rect.Height - skinLayer.Height - skinLayer4.Height), layerStates3.Color, layerStates3.Index);
			renderer.DrawLayer(skinLayer4, new Rectangle(rect.Left, rect.Bottom - skinLayer4.Height, rect.Width, skinLayer4.Height), layerStates4.Color, layerStates4.Index);
			if (iconVisible && (icon != null || skinLayer5 != null) && captionVisible)
			{
				Texture2D texture = ((icon != null) ? icon : skinLayer5.Image.Resource);
				renderer.Draw(texture, GetIconRect(), Color.White);
			}
			int num = 0;
			if (skinLayer5 != null && iconVisible && captionVisible)
			{
				num = skinLayer.Height - skinLayer.ContentMargins.Vertical + 4 + skinLayer5.OffsetX;
			}
			int num2 = 0;
			if (btnClose.Visible)
			{
				num2 = btnClose.Width - btnClose.Skin.Layers["Control"].OffsetX;
			}
			Rectangle rect2 = new Rectangle(rect.Left + skinLayer.ContentMargins.Left + num, rect.Top + skinLayer.ContentMargins.Top, rect.Width - skinLayer.ContentMargins.Horizontal - num2 - num, skinLayer.Height - skinLayer.ContentMargins.Top - skinLayer.ContentMargins.Bottom);
			int offsetX = skinLayer.Text.OffsetX;
			int offsetY = skinLayer.Text.OffsetY;
			renderer.DrawString(resource, Text, rect2, color, skinLayer.Text.Alignment, offsetX, offsetY, ellipsis: true);
		}
	}

	private void btnClose_Click(object sender, EventArgs e)
	{
		ModalResult modalResult2 = (ModalResult = ModalResult.Cancel);
		Close(modalResult2);
	}

	public virtual void Center()
	{
		Left = Manager.TargetWidth / 2 - Width / 2;
		Top = (Manager.TargetHeight - Height) / 2;
	}

	protected override void OnResize(ResizeEventArgs e)
	{
		SetMovableArea();
		base.OnResize(e);
	}

	protected override void OnMoveBegin(EventArgs e)
	{
		base.OnMoveBegin(e);
		try
		{
			oldAlpha = Alpha;
			Alpha = dragAlpha;
		}
		catch
		{
		}
	}

	protected override void OnMoveEnd(EventArgs e)
	{
		base.OnMoveEnd(e);
		try
		{
			Alpha = oldAlpha;
		}
		catch
		{
		}
	}

	protected override void OnDoubleClick(EventArgs e)
	{
		base.OnDoubleClick(e);
		MouseEventArgs mouseEventArgs = ((e is MouseEventArgs) ? ((MouseEventArgs)e) : new MouseEventArgs());
		if (IconVisible && mouseEventArgs.Button == MouseButton.Left)
		{
			Rectangle iconRect = GetIconRect();
			iconRect.Offset(AbsoluteLeft, AbsoluteTop);
			if (iconRect.Contains(mouseEventArgs.Position))
			{
				Close();
			}
		}
	}

	protected override void AdjustMargins()
	{
		if (captionVisible && borderVisible)
		{
			ClientMargins = new Margins(Skin.ClientMargins.Left, Skin.Layers["Caption"].Height, Skin.ClientMargins.Right, Skin.ClientMargins.Bottom);
		}
		else if (!captionVisible && borderVisible)
		{
			ClientMargins = new Margins(Skin.ClientMargins.Left, Skin.ClientMargins.Top, Skin.ClientMargins.Right, Skin.ClientMargins.Bottom);
		}
		else if (!borderVisible)
		{
			ClientMargins = new Margins(0, 0, 0, 0);
		}
		if (btnClose != null)
		{
			btnClose.Visible = closeButtonVisible && captionVisible && borderVisible;
		}
		SetMovableArea();
		base.AdjustMargins();
	}

	private void SetMovableArea()
	{
		if (captionVisible && borderVisible)
		{
			MovableArea = new Rectangle(Skin.OriginMargins.Left, Skin.OriginMargins.Top, Width, Skin.Layers["Caption"].Height - Skin.OriginMargins.Top);
		}
		else if (!captionVisible)
		{
			MovableArea = new Rectangle(0, 0, Width, Height);
		}
	}
}
