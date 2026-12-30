using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game.GUI.Controls;

public class Renderer : Component
{
	private SpriteBatch sb = null;

	private DeviceStates states = new DeviceStates();

	public virtual SpriteBatch SpriteBatch => sb;

	public Renderer(Manager manager)
		: base(manager)
	{
		sb = new SpriteBatch(Manager.GraphicsDevice);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && sb != null)
		{
			sb.Dispose();
			sb = null;
		}
		base.Dispose(disposing);
	}

	public override void Init()
	{
		base.Init();
	}

	public virtual void Begin(BlendingMode mode)
	{
		if (mode != BlendingMode.None)
		{
			sb.Begin(SpriteSortMode.Immediate, states.BlendState, states.SamplerState, states.DepthStencilState, states.RasterizerState);
		}
		else
		{
			sb.Begin(SpriteSortMode.Immediate, BlendState.Opaque, states.SamplerState, states.DepthStencilState, states.RasterizerState);
		}
	}

	public virtual void End()
	{
		sb.End();
	}

	public virtual void Draw(Texture2D texture, Rectangle destination, Color color)
	{
		if (destination.Width > 0 && destination.Height > 0)
		{
			sb.Draw(texture, destination, null, color, 0f, Vector2.Zero, SpriteEffects.None, Manager.GlobalDepth);
		}
	}

	public virtual void Draw(Texture2D texture, Rectangle destination, Rectangle source, Color color)
	{
		if (source.Width > 0 && source.Height > 0 && destination.Width > 0 && destination.Height > 0)
		{
			sb.Draw(texture, destination, source, color, 0f, Vector2.Zero, SpriteEffects.None, Manager.GlobalDepth);
		}
	}

	public virtual void Draw(Texture2D texture, int left, int top, Color color)
	{
		sb.Draw(texture, new Vector2(left, top), null, color, 0f, Vector2.Zero, 1f, SpriteEffects.None, Manager.GlobalDepth);
	}

	public virtual void Draw(Texture2D texture, int left, int top, Rectangle source, Color color)
	{
		if (source.Width > 0 && source.Height > 0)
		{
			sb.Draw(texture, new Vector2(left, top), source, color, 0f, Vector2.Zero, 1f, SpriteEffects.None, Manager.GlobalDepth);
		}
	}

	public virtual void DrawString(SpriteFont font, string text, int left, int top, Color color)
	{
		sb.DrawString(font, text, new Vector2(left, top), color, 0f, Vector2.Zero, 1f, SpriteEffects.None, Manager.GlobalDepth);
	}

	public virtual void DrawString(SpriteFont font, string text, Rectangle rect, Color color, Alignment alignment)
	{
		DrawString(font, text, rect, color, alignment, 0, 0, ellipsis: true);
	}

	public virtual void DrawString(SpriteFont font, string text, Rectangle rect, Color color, Alignment alignment, bool ellipsis)
	{
		DrawString(font, text, rect, color, alignment, 0, 0, ellipsis);
	}

	public virtual void DrawString(Control control, SkinLayer layer, string text, Rectangle rect)
	{
		DrawString(control, layer, text, rect, margins: true, 0, 0, ellipsis: true);
	}

	public virtual void DrawString(Control control, SkinLayer layer, string text, Rectangle rect, ControlState state)
	{
		DrawString(control, layer, text, rect, state, margins: true, 0, 0, ellipsis: true);
	}

	public virtual void DrawString(Control control, SkinLayer layer, string text, Rectangle rect, bool margins)
	{
		DrawString(control, layer, text, rect, margins, 0, 0, ellipsis: true);
	}

	public virtual void DrawString(Control control, SkinLayer layer, string text, Rectangle rect, ControlState state, bool margins)
	{
		DrawString(control, layer, text, rect, state, margins, 0, 0, ellipsis: true);
	}

	public virtual void DrawString(Control control, SkinLayer layer, string text, Rectangle rect, bool margins, int ox, int oy)
	{
		DrawString(control, layer, text, rect, margins, ox, oy, ellipsis: true);
	}

	public virtual void DrawString(Control control, SkinLayer layer, string text, Rectangle rect, ControlState state, bool margins, int ox, int oy)
	{
		DrawString(control, layer, text, rect, state, margins, ox, oy, ellipsis: true);
	}

	public virtual void DrawString(Control control, SkinLayer layer, string text, Rectangle rect, bool margins, int ox, int oy, bool ellipsis)
	{
		DrawString(control, layer, text, rect, control.ControlState, margins, ox, oy, ellipsis);
	}

	public virtual void DrawString(Control control, SkinLayer layer, string text, Rectangle rect, ControlState state, bool margins, int ox, int oy, bool ellipsis)
	{
		Color white = Color.White;
		if (layer.Text == null)
		{
			return;
		}
		if (margins)
		{
			Margins contentMargins = layer.ContentMargins;
			rect = new Rectangle(rect.Left + contentMargins.Left, rect.Top + contentMargins.Top, rect.Width - contentMargins.Horizontal, rect.Height - contentMargins.Vertical);
		}
		white = ((state == ControlState.Hovered && layer.States.Hovered.Index != -1) ? layer.Text.Colors.Hovered : ((state == ControlState.Pressed) ? layer.Text.Colors.Pressed : ((state == ControlState.Focused || (control.Focused && state == ControlState.Hovered && layer.States.Hovered.Index == -1)) ? layer.Text.Colors.Focused : ((state != ControlState.Disabled) ? layer.Text.Colors.Enabled : layer.Text.Colors.Disabled))));
		if (text != null && text != "")
		{
			SkinText text2 = layer.Text;
			if (control.TextColor != Control.UndefinedColor && control.ControlState != ControlState.Disabled)
			{
				white = control.TextColor;
			}
			DrawString(text2.Font.Resource, text, rect, white, text2.Alignment, text2.OffsetX + ox, text2.OffsetY + oy, ellipsis);
		}
	}

	public virtual void DrawString(SpriteFont font, string text, Rectangle rect, Color color, Alignment alignment, int offsetX, int offsetY, bool ellipsis)
	{
		if (ellipsis)
		{
			int num = (int)Math.Ceiling(font.MeasureString(text).X);
			if (num > rect.Width)
			{
				int num2 = (int)Math.Ceiling(font.MeasureString("...").X);
				for (int num3 = text.Length - 1; num3 > 0; num3--)
				{
					int num4 = 1;
					if (char.IsWhiteSpace(text[num3 - 1]))
					{
						num4 = 2;
						num3--;
					}
					text = text.Remove(num3, num4);
					num = (int)Math.Ceiling(font.MeasureString(text).X);
					if (num + num2 <= rect.Width)
					{
						break;
					}
				}
				text += "...";
			}
		}
		if (rect.Width > 0 && rect.Height > 0)
		{
			Vector2 vector = new Vector2(rect.Left, rect.Top);
			Vector2 vector2 = font.MeasureString(text);
			int num5 = 0;
			int num6 = 0;
			switch (alignment)
			{
			case Alignment.TopCenter:
				num5 = GetTextCenter(rect.Width, vector2.X);
				break;
			case Alignment.TopRight:
				num5 = rect.Width - (int)vector2.X;
				break;
			case Alignment.MiddleLeft:
				num6 = GetTextCenter(rect.Height, vector2.Y);
				break;
			case Alignment.MiddleRight:
				num5 = rect.Width - (int)vector2.X;
				num6 = GetTextCenter(rect.Height, vector2.Y);
				break;
			case Alignment.BottomLeft:
				num6 = rect.Height - (int)vector2.Y;
				break;
			case Alignment.BottomCenter:
				num5 = GetTextCenter(rect.Width, vector2.X);
				num6 = rect.Height - (int)vector2.Y;
				break;
			case Alignment.BottomRight:
				num5 = rect.Width - (int)vector2.X;
				num6 = rect.Height - (int)vector2.Y;
				break;
			default:
				num5 = GetTextCenter(rect.Width, vector2.X);
				num6 = GetTextCenter(rect.Height, vector2.Y);
				break;
			case Alignment.TopLeft:
				break;
			}
			vector.X = (int)(vector.X + (float)num5);
			vector.Y = (int)(vector.Y + (float)num6);
			DrawString(font, text, (int)vector.X + offsetX, (int)vector.Y + offsetY, color);
		}
	}

	private static int GetTextCenter(float size1, float size2)
	{
		return (int)Math.Ceiling(size1 / 2f - size2 / 2f);
	}

	public virtual void DrawLayer(SkinLayer layer, Rectangle rect, Color color, int index)
	{
		Size imageSize = new Size(layer.Image.Resource.Width, layer.Image.Resource.Height);
		Size partSize = new Size(layer.Width, layer.Height);
		Draw(layer.Image.Resource, GetDestinationArea(rect, layer.SizingMargins, Alignment.TopLeft), GetSourceArea(imageSize, partSize, layer.SizingMargins, Alignment.TopLeft, index), color);
		Draw(layer.Image.Resource, GetDestinationArea(rect, layer.SizingMargins, Alignment.TopCenter), GetSourceArea(imageSize, partSize, layer.SizingMargins, Alignment.TopCenter, index), color);
		Draw(layer.Image.Resource, GetDestinationArea(rect, layer.SizingMargins, Alignment.TopRight), GetSourceArea(imageSize, partSize, layer.SizingMargins, Alignment.TopRight, index), color);
		Draw(layer.Image.Resource, GetDestinationArea(rect, layer.SizingMargins, Alignment.MiddleLeft), GetSourceArea(imageSize, partSize, layer.SizingMargins, Alignment.MiddleLeft, index), color);
		Draw(layer.Image.Resource, GetDestinationArea(rect, layer.SizingMargins, Alignment.MiddleCenter), GetSourceArea(imageSize, partSize, layer.SizingMargins, Alignment.MiddleCenter, index), color);
		Draw(layer.Image.Resource, GetDestinationArea(rect, layer.SizingMargins, Alignment.MiddleRight), GetSourceArea(imageSize, partSize, layer.SizingMargins, Alignment.MiddleRight, index), color);
		Draw(layer.Image.Resource, GetDestinationArea(rect, layer.SizingMargins, Alignment.BottomLeft), GetSourceArea(imageSize, partSize, layer.SizingMargins, Alignment.BottomLeft, index), color);
		Draw(layer.Image.Resource, GetDestinationArea(rect, layer.SizingMargins, Alignment.BottomCenter), GetSourceArea(imageSize, partSize, layer.SizingMargins, Alignment.BottomCenter, index), color);
		Draw(layer.Image.Resource, GetDestinationArea(rect, layer.SizingMargins, Alignment.BottomRight), GetSourceArea(imageSize, partSize, layer.SizingMargins, Alignment.BottomRight, index), color);
	}

	private static Rectangle GetSourceArea(Size imageSize, Size partSize, Margins margins, Alignment alignment, int index)
	{
		Rectangle result = default(Rectangle);
		int num = (int)((float)imageSize.Width / (float)partSize.Width);
		int num2 = (int)((float)imageSize.Height / (float)partSize.Height);
		int num3 = index % num;
		int num4 = index / num;
		int num5 = 1;
		margins.Left += ((margins.Left > 0) ? num5 : 0);
		margins.Top += ((margins.Top > 0) ? num5 : 0);
		margins.Right += ((margins.Right > 0) ? num5 : 0);
		margins.Bottom += ((margins.Bottom > 0) ? num5 : 0);
		margins = new Margins(margins.Left, margins.Top, margins.Right, margins.Bottom);
		switch (alignment)
		{
		case Alignment.TopLeft:
			result = new Rectangle(num3 * partSize.Width, num4 * partSize.Height, margins.Left, margins.Top);
			break;
		case Alignment.TopCenter:
			result = new Rectangle(num3 * partSize.Width + margins.Left, num4 * partSize.Height, partSize.Width - margins.Left - margins.Right, margins.Top);
			break;
		case Alignment.TopRight:
			result = new Rectangle(partSize.Width + num3 * partSize.Width - margins.Right, num4 * partSize.Height, margins.Right, margins.Top);
			break;
		case Alignment.MiddleLeft:
			result = new Rectangle(num3 * partSize.Width, num4 * partSize.Height + margins.Top, margins.Left, partSize.Height - margins.Top - margins.Bottom);
			break;
		case Alignment.MiddleCenter:
			result = new Rectangle(num3 * partSize.Width + margins.Left, num4 * partSize.Height + margins.Top, partSize.Width - margins.Left - margins.Right, partSize.Height - margins.Top - margins.Bottom);
			break;
		case Alignment.MiddleRight:
			result = new Rectangle(partSize.Width + num3 * partSize.Width - margins.Right, num4 * partSize.Height + margins.Top, margins.Right, partSize.Height - margins.Top - margins.Bottom);
			break;
		case Alignment.BottomLeft:
			result = new Rectangle(num3 * partSize.Width, partSize.Height + num4 * partSize.Height - margins.Bottom, margins.Left, margins.Bottom);
			break;
		case Alignment.BottomCenter:
			result = new Rectangle(num3 * partSize.Width + margins.Left, partSize.Height + num4 * partSize.Height - margins.Bottom, partSize.Width - margins.Left - margins.Right, margins.Bottom);
			break;
		case Alignment.BottomRight:
			result = new Rectangle(partSize.Width + num3 * partSize.Width - margins.Right, partSize.Height + num4 * partSize.Height - margins.Bottom, margins.Right, margins.Bottom);
			break;
		}
		return result;
	}

	public static Rectangle GetDestinationArea(Rectangle area, Margins margins, Alignment alignment)
	{
		Rectangle result = default(Rectangle);
		int num = 1;
		margins.Left += ((margins.Left > 0) ? num : 0);
		margins.Top += ((margins.Top > 0) ? num : 0);
		margins.Right += ((margins.Right > 0) ? num : 0);
		margins.Bottom += ((margins.Bottom > 0) ? num : 0);
		margins = new Margins(margins.Left, margins.Top, margins.Right, margins.Bottom);
		switch (alignment)
		{
		case Alignment.TopLeft:
			result = new Rectangle(area.Left, area.Top, margins.Left, margins.Top);
			break;
		case Alignment.TopCenter:
			result = new Rectangle(area.Left + margins.Left, area.Top, area.Width - margins.Left - margins.Right, margins.Top);
			break;
		case Alignment.TopRight:
			result = new Rectangle(area.Left + area.Width - margins.Right, area.Top, margins.Right, margins.Top);
			break;
		case Alignment.MiddleLeft:
			result = new Rectangle(area.Left, area.Top + margins.Top, margins.Left, area.Height - margins.Top - margins.Bottom);
			break;
		case Alignment.MiddleCenter:
			result = new Rectangle(area.Left + margins.Left, area.Top + margins.Top, area.Width - margins.Left - margins.Right, area.Height - margins.Top - margins.Bottom);
			break;
		case Alignment.MiddleRight:
			result = new Rectangle(area.Left + area.Width - margins.Right, area.Top + margins.Top, margins.Right, area.Height - margins.Top - margins.Bottom);
			break;
		case Alignment.BottomLeft:
			result = new Rectangle(area.Left, area.Top + area.Height - margins.Bottom, margins.Left, margins.Bottom);
			break;
		case Alignment.BottomCenter:
			result = new Rectangle(area.Left + margins.Left, area.Top + area.Height - margins.Bottom, area.Width - margins.Left - margins.Right, margins.Bottom);
			break;
		case Alignment.BottomRight:
			result = new Rectangle(area.Left + area.Width - margins.Right, area.Top + area.Height - margins.Bottom, margins.Right, margins.Bottom);
			break;
		}
		return result;
	}

	public void DrawGlyph(Glyph glyph, Rectangle rect)
	{
		Size size = new Size(glyph.Image.Width, glyph.Image.Height);
		if (!glyph.SourceRect.IsEmpty)
		{
			size = new Size(glyph.SourceRect.Width, glyph.SourceRect.Height);
		}
		if (glyph.SizeMode == SizeMode.Centered)
		{
			rect = new Rectangle(rect.X + (rect.Width - size.Width) / 2 + glyph.Offset.X, rect.Y + (rect.Height - size.Height) / 2 + glyph.Offset.Y, size.Width, size.Height);
		}
		else if (glyph.SizeMode == SizeMode.Normal)
		{
			rect = new Rectangle(rect.X + glyph.Offset.X, rect.Y + glyph.Offset.Y, size.Width, size.Height);
		}
		else if (glyph.SizeMode == SizeMode.Auto)
		{
			rect = new Rectangle(rect.X + glyph.Offset.X, rect.Y + glyph.Offset.Y, size.Width, size.Height);
		}
		if (glyph.SourceRect.IsEmpty)
		{
			Draw(glyph.Image, rect, glyph.Color);
		}
		else
		{
			Draw(glyph.Image, rect, glyph.SourceRect, glyph.Color);
		}
	}

	public virtual void DrawLayer(Control control, SkinLayer layer, Rectangle rect)
	{
		DrawLayer(control, layer, rect, control.ControlState);
	}

	public virtual void DrawLayer(Control control, SkinLayer layer, Rectangle rect, ControlState state)
	{
		Color white = Color.White;
		Color color = Color.White;
		int num = 0;
		int num2 = -1;
		if (state == ControlState.Hovered && layer.States.Hovered.Index != -1)
		{
			white = layer.States.Hovered.Color;
			num = layer.States.Hovered.Index;
			if (layer.States.Hovered.Overlay)
			{
				color = layer.Overlays.Hovered.Color;
				num2 = layer.Overlays.Hovered.Index;
			}
		}
		else if (state == ControlState.Focused || (control.Focused && state == ControlState.Hovered && layer.States.Hovered.Index == -1))
		{
			white = layer.States.Focused.Color;
			num = layer.States.Focused.Index;
			if (layer.States.Focused.Overlay)
			{
				color = layer.Overlays.Focused.Color;
				num2 = layer.Overlays.Focused.Index;
			}
		}
		else
		{
			switch (state)
			{
			case ControlState.Pressed:
				white = layer.States.Pressed.Color;
				num = layer.States.Pressed.Index;
				if (layer.States.Pressed.Overlay)
				{
					color = layer.Overlays.Pressed.Color;
					num2 = layer.Overlays.Pressed.Index;
				}
				break;
			case ControlState.Disabled:
				white = layer.States.Disabled.Color;
				num = layer.States.Disabled.Index;
				if (layer.States.Disabled.Overlay)
				{
					color = layer.Overlays.Disabled.Color;
					num2 = layer.Overlays.Disabled.Index;
				}
				break;
			default:
				white = layer.States.Enabled.Color;
				num = layer.States.Enabled.Index;
				if (layer.States.Enabled.Overlay)
				{
					color = layer.Overlays.Enabled.Color;
					num2 = layer.Overlays.Enabled.Index;
				}
				break;
			}
		}
		if (control.Color != Control.UndefinedColor)
		{
			white = control.Color * ((float)(int)control.Color.A / 255f);
		}
		DrawLayer(layer, rect, white, num);
		if (num2 != -1)
		{
			DrawLayer(layer, rect, color, num2);
		}
	}
}
