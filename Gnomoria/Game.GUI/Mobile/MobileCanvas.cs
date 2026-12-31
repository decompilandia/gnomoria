#if ANDROID
using System;
using System.Collections.Generic;
using System.IO;
using Game.GUI.Controls;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game.GUI.Mobile;

public enum MobileTextStyle
{
	Regular,
	Bold
}

/// <summary>
/// Android-only immediate-mode drawing surface for the mobile UI.
/// Coordinates are logical units (Manager.TargetWidth/Height); a scale
/// transform maps them to the backbuffer. Desktop never compiles this file.
///
/// Visual layer (2026-12 design): slate/gold palette, Noto Sans glyph atlas
/// (code-generated from TTF, see Content-src/Fonts), rounded panels with
/// dark edge + top bevel, size styles scaled from the 1080-wide mockups.
/// Every Draw flushes the batch (MonoGame has no state-change sorting);
/// fills, clips and text therefore always appear in call order.
/// </summary>
public sealed class MobileCanvas : IDisposable
{
	public struct HitRegion
	{
		public Rectangle Rect;
		public Rectangle Clip;
		public Action Action;
	}

	public sealed class ScrollZone
	{
		public string Id;
		public Rectangle Rect;
		public float MaxScroll;
	}

	public readonly List<HitRegion> Hits = new List<HitRegion>();

	public readonly List<ScrollZone> Zones = new List<ScrollZone>();

	private readonly SpriteBatch mBatch;

	private readonly GraphicsDevice mDevice;

	private readonly RasterizerState mClipState = new RasterizerState
	{
		ScissorTestEnable = true,
		CullMode = CullMode.None
	};

	private readonly Stack<Rectangle> mClips = new Stack<Rectangle>();

	private Matrix mTransform;

	private float mPixelScaleX;

	private float mPixelScaleY;

	private Texture2D mPixel;

	private Texture2D mRoundSmall;

	private Texture2D mRoundLarge;

	private Texture2D mGradient;

	private SamplerState mSampler;

	private bool mBatching;

	private bool mDisposed;

	private NotoFont mFont;

	/// <summary>Scale from mockup space (1080 wide) to logical space.</summary>
	public float U { get; private set; } = 1f;

	/// <summary>Legacy fallback font (pixel skin font). Only used if the Noto atlas fails to load.</summary>
	public SpriteFont Font { get; private set; }

	public int Width { get; private set; }

	public int Height { get; private set; }

	public MobileCanvas(GraphicsDevice device, SpriteFont fallbackFont, int logicalWidth, int logicalHeight)
	{
		mDevice = device;
		Font = fallbackFont;
		Width = logicalWidth;
		Height = logicalHeight;
		UpdateProjection(device);
		mBatch = new SpriteBatch(device);
		mPixel = new Texture2D(device, 1, 1);
		mPixel.SetData(new Color[1] { Color.White });
		mRoundSmall = CreateRoundTexture(device, 8);
		mRoundLarge = CreateRoundTexture(device, 32);
		mGradient = CreateGradientTexture(device);
		mSampler = SamplerState.LinearClamp;
		mFont = NotoFont.TryLoad(device, this);
	}

	public void Reload(GraphicsDevice device, SpriteFont fallbackFont, int logicalWidth, int logicalHeight)
	{
		Font = fallbackFont;
		Width = logicalWidth;
		Height = logicalHeight;
		UpdateProjection(device ?? mDevice);
	}

	private void UpdateProjection(GraphicsDevice device)
	{
		if (device == null)
		{
			return;
		}
		int backWidth = Math.Max(1, device.PresentationParameters.BackBufferWidth);
		int backHeight = Math.Max(1, device.PresentationParameters.BackBufferHeight);
		mPixelScaleX = (float)backWidth / Math.Max(1, Width);
		mPixelScaleY = (float)backHeight / Math.Max(1, Height);
		mTransform = Matrix.CreateScale(mPixelScaleX, mPixelScaleY, 1f);
		U = Width > 0 ? Width / 1080f : 1f;
		if (U <= 0f)
		{
			U = 1f;
		}
	}

	/// <summary>Convert a 1080-wide mockup size to logical units.</summary>
	public int Ux(float mockupPx)
	{
		return (int)Math.Round(mockupPx * U);
	}

	private static Texture2D CreateRoundTexture(GraphicsDevice device, int radius)
	{
		int size = radius * 2 + 1;
		Texture2D texture = new Texture2D(device, size, size);
		Color[] data = new Color[size * size];
		for (int y = 0; y < size; y++)
		{
			for (int x = 0; x < size; x++)
			{
				float dx = 0f;
				float dy = 0f;
				if (x < radius)
				{
					dx = (float)(radius - x) - 0.5f;
				}
				else if (x > radius)
				{
					dx = (float)(x - radius) - 0.5f;
				}
				if (y < radius)
				{
					dy = (float)(radius - y) - 0.5f;
				}
				else if (y > radius)
				{
					dy = (float)(y - radius) - 0.5f;
				}
				float distance = (float)Math.Sqrt(dx * dx + dy * dy);
				float alpha = MathHelper.Clamp((float)radius - distance + 0.5f, 0f, 1f);
				data[y * size + x] = new Color(255, 255, 255, (int)(alpha * 255f));
			}
		}
		texture.SetData(data);
		return texture;
	}

	private static Texture2D CreateGradientTexture(GraphicsDevice device)
	{
		int height = 256;
		Texture2D texture = new Texture2D(device, 1, height);
		Color[] data = new Color[height];
		for (int y = 0; y < height; y++)
		{
			float t = (float)y / (height - 1);
			data[y] = new Color(
				(int)MathHelper.Lerp(31f, 17f, t),
				(int)MathHelper.Lerp(37f, 21f, t),
				(int)MathHelper.Lerp(45f, 27f, t),
				255);
		}
		texture.SetData(data);
		return texture;
	}

	public void Background(Rectangle rect)
	{
		if (rect.Width > 0 && rect.Height > 0)
		{
			mBatch.Draw(mGradient, rect, Color.White);
		}
	}

	public void Begin()
	{
		Hits.Clear();
		Zones.Clear();
		mClips.Clear();
		mBatching = true;
		BeginBatch();
	}

	public void End()
	{
		if (mBatching)
		{
			mBatch.End();
			mBatching = false;
		}
	}

	private void BeginBatch()
	{
		RasterizerState state = null;
		if (mClips.Count > 0)
		{
			mDevice.ScissorRectangle = ToPixels(mClips.Peek());
			state = mClipState;
		}
		mBatch.Begin(SpriteSortMode.Deferred, BlendState.NonPremultiplied, mSampler, null, state, null, mTransform);
		mBatching = true;
	}

	public void FlushForSampler(SamplerState sampler)
	{
		if (mSampler == sampler)
		{
			return;
		}
		if (mBatching)
		{
			mBatch.End();
		}
		mSampler = sampler;
		if (mBatching)
		{
			BeginBatch();
		}
	}

	/// <summary>Flush now (clip/texture-boundary safety) and restart with the current clip.</summary>
	public void Flush()
	{
		if (!mBatching)
		{
			return;
		}
		mBatch.End();
		BeginBatch();
	}

	private Rectangle ToPixels(Rectangle logical)
	{
		int left = (int)Math.Floor(logical.Left * mPixelScaleX);
		int top = (int)Math.Floor(logical.Top * mPixelScaleY);
		int right = (int)Math.Ceiling(logical.Right * mPixelScaleX);
		int bottom = (int)Math.Ceiling(logical.Bottom * mPixelScaleY);
		return new Rectangle(left, top, Math.Max(0, right - left), Math.Max(0, bottom - top));
	}

	public void PushClip(Rectangle rect)
	{
		Rectangle clip = rect;
		if (mClips.Count > 0)
		{
			Rectangle parent = mClips.Peek();
			int left = Math.Max(parent.Left, clip.Left);
			int top = Math.Max(parent.Top, clip.Top);
			int right = Math.Min(parent.Right, clip.Right);
			int bottom = Math.Min(parent.Bottom, clip.Bottom);
			clip = new Rectangle(left, top, Math.Max(0, right - left), Math.Max(0, bottom - top));
		}
		mClips.Push(clip);
		Flush();
	}

	public void PopClip()
	{
		if (mClips.Count > 0)
		{
			mClips.Pop();
		}
		Flush();
	}

	public bool HasNoto => mFont != null && mFont.Available;

	// ------------------------------------------------------------- primitives

	public void Fill(Rectangle rect, Color color)
	{
		if (rect.Width > 0 && rect.Height > 0)
		{
			mBatch.Draw(mPixel, rect, color);
		}
	}

	/// <summary>Straight line of arbitrary angle (for clean chevrons/hairlines).</summary>
	public void Line(Vector2 a, Vector2 b, Color color, float thickness)
	{
		Vector2 delta = b - a;
		float length = delta.Length();
		if (length <= 0.001f || thickness <= 0f)
		{
			return;
		}
		float angle = (float)Math.Atan2(delta.Y, delta.X);
		mBatch.Draw(mPixel, a, null, color, angle, new Vector2(0f, 0.5f), new Vector2(length, thickness), SpriteEffects.None, 0f);
	}

	/// <summary>Filled rounded rectangle (colour only).</summary>
	public void Round(Rectangle rect, Color color, bool large = false)
	{
		DrawRoundedFill(rect, color, large);
	}

	public void Round(Rectangle rect, Color color, int radius)
	{
		DrawRoundedFillRadius(rect, color, radius);
	}

	private void DrawRoundedFill(Rectangle rect, Color color, bool large)
	{
		DrawRoundedCore(rect, color, large ? Math.Max(2, Ux(18)) : Math.Max(1, Ux(8)));
	}

	private void DrawRoundedFillRadius(Rectangle rect, Color color, int radius)
	{
		DrawRoundedCore(rect, color, Math.Max(0, radius));
	}

	/// <summary>9-slice rounded rect using the 65x65 radius-32 mask texture.</summary>
	private void DrawRoundedCore(Rectangle rect, Color color, int radius)
	{
		if (rect.Width <= 0 || rect.Height <= 0)
		{
			return;
		}
		int r = Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2);
		if (r <= 0)
		{
			Fill(rect, color);
			return;
		}
		const int SrcR = 32;
		const int SrcC = 32;
		const int SrcRight = 33;
		const int SrcBottom = 33;
		const int SrcSide = 32;
		int x = rect.X;
		int y = rect.Y;
		int w = rect.Width;
		int h = rect.Height;
		mBatch.Draw(mRoundLarge, new Rectangle(x, y, r, r), new Rectangle(0, 0, SrcR, SrcR), color);
		mBatch.Draw(mRoundLarge, new Rectangle(x + w - r, y, r, r), new Rectangle(SrcRight, 0, SrcR, SrcR), color);
		mBatch.Draw(mRoundLarge, new Rectangle(x, y + h - r, r, r), new Rectangle(0, SrcBottom, SrcR, SrcR), color);
		mBatch.Draw(mRoundLarge, new Rectangle(x + w - r, y + h - r, r, r), new Rectangle(SrcRight, SrcBottom, SrcR, SrcR), color);
		if (w > r * 2)
		{
			mBatch.Draw(mRoundLarge, new Rectangle(x + r, y, w - r * 2, r), new Rectangle(SrcC, SrcC, 1, 1), color);
			mBatch.Draw(mRoundLarge, new Rectangle(x + r, y + h - r, w - r * 2, r), new Rectangle(SrcC, SrcC, 1, 1), color);
			mBatch.Draw(mRoundLarge, new Rectangle(x + r, y + r, w - r * 2, h - r * 2), new Rectangle(SrcC, SrcC, 1, 1), color);
		}
		if (h > r * 2)
		{
			mBatch.Draw(mRoundLarge, new Rectangle(x, y + r, r, h - r * 2), new Rectangle(SrcC, SrcC, 1, 1), color);
			mBatch.Draw(mRoundLarge, new Rectangle(x + w - r, y + r, r, h - r * 2), new Rectangle(SrcC, SrcC, 1, 1), color);
		}
	}

	/// <summary>Design panel: rounded fill + dark edge + 1px top bevel line.</summary>
	public void Panel(Rectangle rect, Color fill)
	{
		Panel(rect, fill, Ux(16));
	}

	public void Panel(Rectangle rect, Color fill, int radius)
	{
		if (rect.Width <= 0 || rect.Height <= 0)
		{
			return;
		}
		DrawRoundedFillRadius(new Rectangle(rect.X - 1, rect.Y - 1, rect.Width + 2, rect.Height + 2), MobileColors.Edge, radius + 1);
		DrawRoundedFillRadius(rect, fill, radius);
		int bevelInset = Math.Min(Ux(18), rect.Width / 4);
		int bevelY = rect.Y + Math.Max(1, Ux(2));
		Fill(new Rectangle(rect.X + bevelInset, bevelY, Math.Max(0, rect.Width - bevelInset * 2), Math.Max(1, Ux(1.5f))), MobileColors.EdgeL);
	}

	/// <summary>Square-ish filled rect with straight corners (kept for thin rules).</summary>
	public void Rule(Rectangle rect, Color color)
	{
		Fill(rect, color);
	}

	public void Image(Texture2D texture, Rectangle dest, Color color)
	{
		if (texture != null && dest.Width > 0 && dest.Height > 0)
		{
			mBatch.Draw(texture, dest, color);
		}
	}

	public void DrawAtlas(Texture2D texture, Rectangle source, Rectangle dest, Color color)
	{
		if (texture != null && source.Width > 0 && source.Height > 0 && dest.Width > 0 && dest.Height > 0)
		{
			mBatch.Draw(texture, dest, source, color);
		}
	}

	/// <summary>Nearest-neighbour atlas draw for crisp pixel-art icons.</summary>
	public void DrawAtlasCrisp(Texture2D texture, Rectangle source, Rectangle dest, Color color)
	{
		if (texture == null || source.Width <= 0 || source.Height <= 0 || dest.Width <= 0 || dest.Height <= 0)
		{
			return;
		}
		FlushForSampler(SamplerState.PointClamp);
		mBatch.Draw(texture, dest, source, color);
		FlushForSampler(SamplerState.LinearClamp);
	}

	private void DrawCharacterIcon(Character character, Rectangle dest)
	{
		GameDefs defs = GnomanEmpire.Instance.GameDefs;
		Texture2D atlas = MobileUI.Instance?.SpriteAtlas ?? defs?.Tilesheet;
		if (atlas == null || character.Body == null)
		{
			return;
		}
		List<BodySectionTiles> tiles = character.Body.GetTiles();
		if (tiles == null || tiles.Count == 0)
		{
			return;
		}
		tiles.Sort(delegate(BodySectionTiles a, BodySectionTiles b)
		{
			return b.DrawOrder.CompareTo(a.DrawOrder);
		});
		float scale = Math.Min(dest.Height / 46f, dest.Width / 38f);
		Vector2 center = new Vector2(dest.Center.X, dest.Center.Y);
		PushClip(dest);
		FlushForSampler(SamplerState.PointClamp);
		for (int i = 0; i < tiles.Count; i++)
		{
			BodySectionTiles tile = tiles[i];
			if (tile?.BodyTile == null)
			{
				continue;
			}
			SpriteDef sprite = defs.SpriteDef(tile.BodyTile.SpriteID);
			if (sprite == null || sprite.SourceRectangle.Width <= 0 || sprite.SourceRectangle.Height <= 0)
			{
				continue;
			}
			Vector2 pos = center + sprite.Offset * scale;
			Rectangle src = sprite.SourceRectangle;
			Rectangle dst = new Rectangle(
				(int)Math.Round(pos.X - src.Width * scale * 0.5f),
				(int)Math.Round(pos.Y - src.Height * scale * 0.5f),
				Math.Max(1, (int)Math.Round(src.Width * scale)),
				Math.Max(1, (int)Math.Round(src.Height * scale)));
			mBatch.Draw(atlas, dst, src, tile.BodyTile.Color);
		}
		FlushForSampler(SamplerState.LinearClamp);
		PopClip();
	}

	// ----------------------------------------------------------------- text

	/// <summary>Mockup font sizes (1080-wide). Scale with U at draw time.</summary>
	public static float SizeTitle(float u) => 64f * u;

	public static float SizeH1(float u) => 44f * u;

	public static float SizeBody(float u) => 40f * u;

	public static float SizeSmall(float u) => 33f * u;

	public static float SizeCaps(float u) => 30f * u;

	public float SizeBodyPx => SizeBody(U);

	public float SizeSmallPx => SizeSmall(U);

	public float SizeCapsPx => SizeCaps(U);

	public float SizeH1Px => SizeH1(U);

	public Vector2 Measure(string text, float sizePx, MobileTextStyle style = MobileTextStyle.Regular)
	{
		if (string.IsNullOrEmpty(text))
		{
			return Vector2.Zero;
		}
		if (HasNoto)
		{
			return new Vector2(mFont.MeasureWidth(text, style, sizePx), sizePx * 1.32f);
		}
		float scale = Math.Max(0.01f, sizePx / 12f);
		return Font != null ? Font.MeasureString(text) * scale : new Vector2(text.Length * sizePx * 0.5f, sizePx * 1.2f);
	}

	/// <summary>Legacy compat: scale 1.0 == body. Maps to Noto when available.</summary>
	public Vector2 Measure(string text, float scale = 1f)
	{
		if (HasNoto)
		{
			return Measure(text, SizeBodyPx * scale, scale >= 1.15f ? MobileTextStyle.Bold : MobileTextStyle.Regular);
		}
		if (string.IsNullOrEmpty(text))
		{
			return Vector2.Zero;
		}
		return Font != null ? Font.MeasureString(text) * scale : new Vector2(text.Length * 6f * scale, 12f * scale);
	}

	public float LineHeight(float sizePx, MobileTextStyle style = MobileTextStyle.Regular)
	{
		return sizePx * 1.32f;
	}

	public float LineHeight(float scale = 1f)
	{
		if (HasNoto)
		{
			return SizeBodyPx * 1.32f * scale;
		}
		return Font != null ? Font.LineSpacing * scale : 12f * scale;
	}

	public void Text(string text, float x, float y, float sizePx, MobileTextStyle style, Color color)
	{
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		if (HasNoto)
		{
			mFont.Draw(mBatch, text, x, y, sizePx, style, color);
			return;
		}
		if (Font != null)
		{
			float scale = Math.Max(0.01f, sizePx / 12f);
			mBatch.DrawString(Font, text, new Vector2(x, y), color, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
		}
	}

	/// <summary>Legacy compat: scale relative to body size.</summary>
	public void Text(string text, float x, float y, float scale, Color color)
	{
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		if (HasNoto)
		{
			bool bold = scale >= 1.15f;
			mFont.Draw(mBatch, text, x, y, SizeBodyPx * scale, bold ? MobileTextStyle.Bold : MobileTextStyle.Regular, color);
			return;
		}
		if (Font != null)
		{
			mBatch.DrawString(Font, text, new Vector2(x, y), color, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
		}
	}

	/// <summary>
	/// Draw text inside a rect. Never truncates: single-line rows wrap onto a
	/// second line via Paragraph-equivalent wrapping when too wide (rect height
	/// permitting); otherwise the text is drawn wrapped inside the rect.
	/// align: 0 left, 1 center, 2 right.
	/// </summary>
	public void TextIn(string text, Rectangle rect, float sizePx, MobileTextStyle style, Color color, int align = 0, int padLeft = 0)
	{
		if (string.IsNullOrEmpty(text) || rect.Width <= 0 || rect.Height <= 0)
		{
			return;
		}
		int availW = Math.Max(4, rect.Width - padLeft);
		Vector2 size = Measure(text, sizePx, style);
		if (size.X <= availW)
		{
			float x = rect.Left + padLeft;
			if (align == 1)
			{
				x = rect.Left + padLeft + (availW - size.X) * 0.5f;
			}
			else if (align == 2)
			{
				x = rect.Right - size.X;
			}
			float y = rect.Top + (rect.Height - size.Y) * 0.5f;
			Text(text, x, y, sizePx, style, color);
			return;
		}
		// Wrap: draw wrapped lines, vertically centered block.
		float blockH = ParagraphHeight(text, availW, sizePx, style);
		float top = rect.Top + Math.Max(0f, (rect.Height - blockH) * 0.5f);
		Paragraph(text, new Rectangle(rect.Left + padLeft, (int)top, availW, Math.Max(1, (int)blockH + 2)), sizePx, style, color, align);
	}

	/// <summary>Legacy compat mapping (scale, align, padLeft).</summary>
	public void TextIn(string text, Rectangle rect, float scale, Color color, int align = 0, int padLeft = 0)
	{
		if (HasNoto)
		{
			TextIn(text, rect, SizeBodyPx * scale, scale >= 1.15f ? MobileTextStyle.Bold : MobileTextStyle.Regular, color, align, padLeft);
			return;
		}
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		string fitted = Fit(text, rect.Width - padLeft, scale);
		Vector2 size = Font != null ? Font.MeasureString(fitted) * scale : Vector2.Zero;
		float x = rect.Left + padLeft;
		if (align == 1)
		{
			x = rect.Left + padLeft + (rect.Width - padLeft - size.X) * 0.5f;
		}
		else if (align == 2)
		{
			x = rect.Right - size.X;
		}
		float y = rect.Top + (rect.Height - size.Y) * 0.5f;
		if (Font != null)
		{
			mBatch.DrawString(Font, fitted, new Vector2(x, y), color, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
		}
	}

	/// <summary>Wrap text to maxWidth (no ellipsis). Returns fitted string (single segment).</summary>
	public string Fit(string text, float maxWidth, float scale)
	{
		if (string.IsNullOrEmpty(text) || maxWidth <= 0f)
		{
			return text ?? "";
		}
		Vector2 size = Measure(text, scale);
		if (size.X <= maxWidth)
		{
			return text;
		}
		// No truncation ever: return full text; callers wrap via Paragraph/TextIn.
		return text;
	}

	public float Paragraph(string text, Rectangle rect, float sizePx, MobileTextStyle style, Color color, int align = 0)
	{
		if (string.IsNullOrEmpty(text) || rect.Width <= 0)
		{
			return 0f;
		}
		float lineH = LineHeight(sizePx, style);
		float y = rect.Top;
		string[] paragraphs = text.Replace("\r", "").Split('\n');
		foreach (string paragraph in paragraphs)
		{
			if (paragraph.Length == 0)
			{
				y += lineH;
				continue;
			}
			string[] words = paragraph.Split(' ');
			string line = "";
			foreach (string word in words)
			{
				string candidate = (line.Length == 0) ? word : (line + " " + word);
				if (Measure(candidate, sizePx, style).X > rect.Width && line.Length > 0)
				{
					DrawLine(line, rect.Left, rect.Width, y, sizePx, style, color, align);
					y += lineH;
					line = word;
				}
				else
				{
					line = candidate;
				}
			}
			if (line.Length > 0)
			{
				DrawLine(line, rect.Left, rect.Width, y, sizePx, style, color, align);
				y += lineH;
			}
		}
		return y - rect.Top;
	}

	private void DrawLine(string line, int rectLeft, int rectWidth, float y, float sizePx, MobileTextStyle style, Color color, int align)
	{
		float w = Measure(line, sizePx, style).X;
		float x = rectLeft;
		if (align == 1)
		{
			x = rectLeft + (rectWidth - w) * 0.5f;
		}
		else if (align == 2)
		{
			x = rectLeft + rectWidth - w;
		}
		Text(line, x, y, sizePx, style, color);
	}

	/// <summary>Legacy compat: 4-arg Paragraph (scale, color).</summary>
	public float Paragraph(string text, Rectangle rect, float scale, Color color)
	{
		if (HasNoto)
		{
			return Paragraph(text, rect, SizeBodyPx * scale, scale >= 1.15f ? MobileTextStyle.Bold : MobileTextStyle.Regular, color, 0);
		}
		return ParagraphLegacy(text, rect, scale, color);
	}

	private float ParagraphLegacy(string text, Rectangle rect, float scale, Color color)
	{
		if (string.IsNullOrEmpty(text))
		{
			return 0f;
		}
		float lineHeight = LineHeight(scale) + 2f;
		float y = rect.Top;
		string[] paragraphs = text.Replace("\r", "").Split('\n');
		foreach (string paragraph in paragraphs)
		{
			if (paragraph.Length == 0)
			{
				y += lineHeight;
				continue;
			}
			string[] words = paragraph.Split(' ');
			string line = "";
			foreach (string word in words)
			{
				string candidate = (line.Length == 0) ? word : (line + " " + word);
				float w = Font != null ? Font.MeasureString(candidate).X * scale : candidate.Length * 6f * scale;
				if (w > rect.Width && line.Length > 0)
				{
					Text(line, rect.Left, y, scale, color);
					y += lineHeight;
					line = word;
				}
				else
				{
					line = candidate;
				}
			}
			if (line.Length > 0)
			{
				Text(line, rect.Left, y, scale, color);
				y += lineHeight;
			}
		}
		return y - rect.Top;
	}

	public float ParagraphHeight(string text, float width, float sizePx, MobileTextStyle style)
	{
		if (string.IsNullOrEmpty(text))
		{
			return 0f;
		}
		float lineH = LineHeight(sizePx, style);
		float total = 0f;
		string[] paragraphs = text.Replace("\r", "").Split('\n');
		foreach (string paragraph in paragraphs)
		{
			if (paragraph.Length == 0)
			{
				total += lineH;
				continue;
			}
			string[] words = paragraph.Split(' ');
			string line = "";
			int lines = 0;
			foreach (string word in words)
			{
				string candidate = (line.Length == 0) ? word : (line + " " + word);
				if (Measure(candidate, sizePx, style).X > width && line.Length > 0)
				{
					lines++;
					line = word;
				}
				else
				{
					line = candidate;
				}
			}
			if (line.Length > 0)
			{
				lines++;
			}
			total += lines * lineH;
		}
		return total;
	}

	/// <summary>Legacy compat.</summary>
	public float ParagraphHeight(string text, float width, float scale)
	{
		if (HasNoto)
		{
			return ParagraphHeight(text, width, SizeBodyPx * scale, scale >= 1.15f ? MobileTextStyle.Bold : MobileTextStyle.Regular);
		}
		if (string.IsNullOrEmpty(text))
		{
			return 0f;
		}
		float lineHeight = LineHeight(scale) + 2f;
		float total = 0f;
		string[] paragraphs = text.Replace("\r", "").Split('\n');
		foreach (string paragraph in paragraphs)
		{
			if (paragraph.Length == 0)
			{
				total += lineHeight;
				continue;
			}
			string[] words = paragraph.Split(' ');
			string line = "";
			int lines = 0;
			foreach (string word in words)
			{
				string candidate = (line.Length == 0) ? word : (line + " " + word);
				float w = Font != null ? Font.MeasureString(candidate).X * scale : candidate.Length * 6f * scale;
				if (w > width && line.Length > 0)
				{
					lines++;
					line = word;
				}
				else
				{
					line = candidate;
				}
			}
			if (line.Length > 0)
			{
				lines++;
			}
			total += lines * lineHeight;
		}
		return total;
	}

	// -------------------------------------------------------------- hit/zones

	public void Hit(Rectangle rect, Action action)
	{
		if (action == null || rect.Width <= 0 || rect.Height <= 0)
		{
			return;
		}
		Rectangle clip = (mClips.Count > 0) ? mClips.Peek() : new Rectangle(0, 0, Width, Height);
		Rectangle visible = Rectangle.Intersect(rect, clip);
		if (visible.Width <= 0 || visible.Height <= 0)
		{
			return;
		}
		HitRegion hit = new HitRegion
		{
			Rect = rect,
			Clip = clip,
			Action = action
		};
		Hits.Add(hit);
	}

	public bool HitTest(Vector2 point, out Action action)
	{
		for (int i = Hits.Count - 1; i >= 0; i--)
		{
			HitRegion hit = Hits[i];
			if (hit.Rect.Contains((int)point.X, (int)point.Y) && hit.Clip.Contains((int)point.X, (int)point.Y))
			{
				action = hit.Action;
				return true;
			}
		}
		action = null;
		return false;
	}

	public void AddZone(string id, Rectangle rect, float contentHeight)
	{
		Zones.Add(new ScrollZone
		{
			Id = id,
			Rect = rect,
			MaxScroll = Math.Max(0f, contentHeight - rect.Height)
		});
	}

	public ScrollZone FindZone(Vector2 point, string idOnly = null)
	{
		for (int i = Zones.Count - 1; i >= 0; i--)
		{
			ScrollZone zone = Zones[i];
			if ((idOnly == null || zone.Id == idOnly) && zone.Rect.Contains((int)point.X, (int)point.Y))
			{
				return zone;
			}
		}
		return null;
	}

	public void DrawGlyph(int glyph, Rectangle rect, Color color)
	{
		MobileGlyphs.Draw(mBatch, mPixel, glyph, rect, color);
	}

	// ------------------------------------------------------------ components

	public void SectionHeader(Rectangle rect, string title)
	{
		float caps = SizeCapsPx;
		TextIn(title.ToUpperInvariant(), rect, caps, MobileTextStyle.Bold, MobileColors.Accent, 0, 0);
	}

	public void ListRow(Rectangle rect, string title, string subtitle, string value, int icon, Action action, bool chevron = true, bool selected = false, bool accent = false, Texture2D spriteAtlas = null, Rectangle spriteSource = default(Rectangle), Character spriteCharacter = null)
	{
		Color bg = selected ? MobileColors.RowActive : (accent ? MobileColors.RowAccent : MobileColors.Row);
		Panel(rect, bg, Ux(16));
		if (selected || accent)
		{
			Fill(new Rectangle(rect.Left + Ux(2), rect.Top + Ux(10), Math.Max(2, Ux(3)), Math.Max(0, rect.Height - Ux(20))), MobileColors.Accent);
		}
		int textLeft = rect.Left + Ux(36);
		bool hasSprite = spriteCharacter != null || (spriteAtlas != null && spriteSource.Width > 0 && spriteSource.Height > 0);
		if (icon >= 0 || hasSprite)
		{
			Rectangle iconRect = new Rectangle(rect.Left + Ux(18), rect.Top + (rect.Height - Ux(60)) / 2, Ux(60), Ux(60));
			Panel(iconRect, MobileColors.Surface2, Ux(14));
			if (spriteCharacter != null)
			{
				DrawCharacterIcon(spriteCharacter, iconRect);
			}
			else if (spriteAtlas != null && spriteSource.Width > 0 && spriteSource.Height > 0)
			{
				int pad = Ux(7);
				int innerW = Math.Max(1, iconRect.Width - pad * 2);
				int innerH = Math.Max(1, iconRect.Height - pad * 2);
				float fit = Math.Min((float)innerW / spriteSource.Width, (float)innerH / spriteSource.Height);
				int drawW = Math.Max(1, (int)Math.Round(spriteSource.Width * fit));
				int drawH = Math.Max(1, (int)Math.Round(spriteSource.Height * fit));
				Rectangle spriteDest = new Rectangle(
					iconRect.Left + (iconRect.Width - drawW) / 2,
					iconRect.Top + (iconRect.Height - drawH) / 2,
					drawW,
					drawH);
				DrawAtlasCrisp(spriteAtlas, spriteSource, spriteDest, Color.White);
			}
			else
			{
				DrawGlyph(icon, new Rectangle(iconRect.Left + Ux(12), iconRect.Top + Ux(12), iconRect.Width - Ux(24), iconRect.Height - Ux(24)), MobileColors.Accent);
			}
			textLeft = rect.Left + Ux(96);
		}
		int chevronReserve = chevron ? Ux(52) : 0;
		int rightReserve = chevronReserve;
		if (!string.IsNullOrEmpty(value))
		{
			float vW = Measure(value, SizeBodyPx, MobileTextStyle.Regular).X;
			int valueW = (int)Math.Ceiling(vW);
			rightReserve += valueW + Ux(24);
			int valueRight = rect.Right - chevronReserve - (chevron ? Ux(24) : Ux(8));
			TextIn(value, new Rectangle(valueRight - valueW - Ux(6), rect.Top, valueW + Ux(6), rect.Height), SizeBodyPx, MobileTextStyle.Regular, MobileColors.Muted, 2);
		}
		if (chevron)
		{
			int cx = rect.Right - Ux(48);
			int cy = rect.Top + rect.Height / 2;
			float arm = Ux(14);
			float thick = Math.Max(2f, Ux(4));
			Line(new Vector2(cx - arm, cy - arm), new Vector2(cx, cy), MobileColors.Muted, thick);
			Line(new Vector2(cx, cy), new Vector2(cx - arm, cy + arm), MobileColors.Muted, thick);
		}
		int titleWidth = Math.Max(Ux(36), rect.Right - textLeft - rightReserve - Ux(12));
		if (!string.IsNullOrEmpty(subtitle))
		{
			float titleSize = SizeBodyPx;
			float subSize = SizeSmallPx;
			float titleH = LineHeight(titleSize, MobileTextStyle.Regular);
			float subH = LineHeight(subSize, MobileTextStyle.Regular);
			float total = titleH + subH;
			float top = rect.Top + (rect.Height - total) * 0.5f;
			TextIn(title, new Rectangle(textLeft, (int)top, titleWidth, (int)titleH + Ux(4)), titleSize, MobileTextStyle.Regular, MobileColors.Text);
			TextIn(subtitle, new Rectangle(textLeft, (int)(top + titleH + Ux(2)), titleWidth, (int)subH + Ux(4)), subSize, MobileTextStyle.Regular, MobileColors.Muted);
		}
		else
		{
			TextIn(title, new Rectangle(textLeft, rect.Top, titleWidth, rect.Height), SizeBodyPx, MobileTextStyle.Regular, MobileColors.Text);
		}
		if (action != null)
		{
			Hit(rect, action);
		}
	}

	public void Toggle(Rectangle rect, bool on)
	{
		Color track = on ? MobileColors.Accent : MobileColors.Track;
		Panel(rect, track, rect.Height / 2);
		int knob = Math.Max(4, rect.Height - Ux(10));
		int kx = on ? rect.Right - knob - Ux(5) : rect.Left + Ux(5);
		Panel(new Rectangle(kx, rect.Top + Ux(5), knob, knob), new Color(245, 247, 250, 255), knob / 2);
	}

	/// <summary>Primary gold button (dark text). Centered unless glyph requested by caller.</summary>
	public void PrimaryButton(Rectangle rect, string label, Action action)
	{
		Panel(rect, MobileColors.Accent, Ux(20));
		TextIn(label, rect, SizeH1Px, MobileTextStyle.Bold, MobileColors.DarkText, 1);
		Hit(rect, action);
	}

	/// <summary>Secondary slate button.</summary>
	public void SecondaryButton(Rectangle rect, string label, Action action)
	{
		Panel(rect, MobileColors.Surface, Ux(20));
		TextIn(label, rect, SizeH1Px, MobileTextStyle.Bold, MobileColors.Text, 1);
		Hit(rect, action);
	}

	public void Dispose()
	{
		if (mDisposed)
		{
			return;
		}
		mDisposed = true;
		mFont?.Dispose();
		mBatch?.Dispose();
		mPixel?.Dispose();
		mRoundSmall?.Dispose();
		mRoundLarge?.Dispose();
		mGradient?.Dispose();
	}
}

public static class MobileColors
{
	// Approved design palette (design/mockup.py)
	public static readonly Color Bg = new Color(24, 28, 34, 255);

	public static readonly Color Surface = new Color(43, 52, 63, 255);

	public static readonly Color Surface2 = new Color(54, 66, 79, 255);

	public static readonly Color Edge = new Color(16, 19, 24, 255);

	public static readonly Color EdgeL = new Color(92, 108, 124, 255);

	public static readonly Color Text = new Color(232, 236, 240, 255);

	public static readonly Color Muted = new Color(156, 168, 180, 255);

	public static readonly Color Accent = new Color(216, 164, 65, 255);

	public static readonly Color AccentD = new Color(146, 108, 36, 255);

	public static readonly Color Green = new Color(122, 184, 92, 255);

	public static readonly Color Blue = new Color(106, 168, 216, 255);

	public static readonly Color DarkText = new Color(32, 26, 12, 255);

	// Legacy names (mapped to design palette)
	public static readonly Color AccentDim = AccentD;

	public static readonly Color Background = new Color(24, 28, 34, 248);

	public static readonly Color BackgroundSolid = Bg;

	public static readonly Color Sheet = new Color(43, 52, 63, 252);

	public static readonly Color Panel = new Color(43, 52, 63, 235);

	public static readonly Color Row = Surface;

	public static readonly Color RowActive = new Color(54, 66, 79, 255);

	public static readonly Color RowAccent = new Color(64, 58, 44, 255);

	public static readonly Color IconBg = Surface2;

	public static readonly Color Track = new Color(70, 80, 92, 255);

	public static readonly Color TextSecondary = Muted;

	public static readonly Color TextDim = new Color(120, 130, 142, 255);

	public static readonly Color Positive = Green;

	public static readonly Color Negative = new Color(238, 106, 86, 255);

	public static readonly Color Info = Blue;

	public static readonly Color Scrim = new Color(10, 12, 16, 165);

	public static readonly Color TopBar = new Color(24, 28, 34, 235);

	public static readonly Color Danger = new Color(132, 44, 38, 255);
}

public static class MobileGlyphs
{
	public const int Back = 0;

	public const int ChevronRight = 1;

	public const int Plus = 2;

	public const int Minus = 3;

	public const int Close = 4;

	public const int Pause = 5;

	public const int Play = 6;

	public const int Fast = 7;

	public const int Center = 8;

	public const int ZUp = 9;

	public const int ZDown = 10;

	public const int Kingdom = 11;

	public const int Stocks = 12;

	public const int Population = 13;

	public const int Military = 14;

	public const int Events = 15;

	public const int Help = 16;

	public const int Food = 17;

	public const int Drink = 18;

	public const int Character = 19;

	public const int Workshop = 20;

	public const int Save = 21;

	public const int Home = 22;

	public const int Check = 23;

	public static readonly string[][] Patterns = new string[][]
	{
		new string[7] { "....#", "...##", "..##.", "###..", "..##.", "...##", "....#" },
		new string[7] { "#....", "##...", ".##..", "..###", ".##..", "##...", "#...." },
		new string[7] { "...#...", "...#...", "...#...", "#######", "...#...", "...#...", "...#..." },
		new string[7] { ".......", ".......", ".......", "#######", ".......", ".......", "......." },
		new string[7] { "##...##", ".##.##.", "..###..", "...#...", "..###..", ".##.##.", "##...##" },
		new string[8] { "###..###", "###..###", "###..###", "###..###", "###..###", "###..###", "###..###", "###..###" },
		new string[8] { "##......", "####....", "######..", "########", "########", "######..", "####....", "##......" },
		new string[8] { "#...#...#", "##..##..#", "###.###.#", "#########", "#########", "###.###.#", "##..##..#", "#...#...#" },
		new string[9] { "....#....", "....#....", "..#####..", "..#...#..", "###.#.###", "..#...#..", "..#####..", "....#....", "....#...." },
		new string[8] { "....#....", "...###...", "..#####..", ".#######.", "....#....", "....#....", "....#....", "....#...." },
		new string[8] { "....#....", "....#....", "....#....", "....#....", ".#######.", "..#####..", "...###...", "....#...." },
		new string[7] { "#.......#", "##.....##", "###...###", "####.####", "#########", "#########", "#########" },
		new string[9] { "#########", "#########", "##.....##", "#########", "#########", "##.....##", "#########", "#########", "#########" },
		new string[9] { "..#####..", ".#######.", ".#######.", "..#####..", "...###...", "..#####..", ".#######.", ".#######.", "#########" },
		new string[9] { "....#....", "....#....", "....#....", "....#....", "....#....", ".#######.", "....#....", "...###...", "....#...." },
		new string[9] { "...###...", "..#####..", ".#######.", ".#######.", "#########", ".........", "....#....", "....#....", "...###..." },
		new string[9] { "..#####..", ".##...##.", "##.....##", ".......##", ".....###.", "....###..", "....##...", ".........", "....##..." },
		new string[9] { "....#....", "...##....", "..###....", ".#####...", "#######..", "#######..", "#######..", ".#####...", "..###...." },
		new string[9] { "....#....", "....#....", "...##....", "...###...", "..#####..", ".#######.", ".#######.", "..#####..", "...###..." },
		new string[9] { "..#####..", ".#######.", ".##...##.", ".##...##.", ".##...##.", ".##...##.", ".#######.", "..#####..", "........." },
		new string[9] { "#########", "#.......#", "#.......#", "#.......#", "#########", "#...#...#", "#...#...#", "#########", "........." },
		new string[9] { "..#####..", ".##...##.", "##.....##", "##.....##", "##.....##", ".........", "#########", "#...#...#", "#########" },
		new string[9] { "...###...", "..#####..", ".#######.", "#########", "##.###.##", "##.###.##", "#########", ".#######.", "..#####.." },
		new string[9] { ".........", ".......##", "......###", "##...###.", "###.###..", ".#####...", "..###....", "...#.....", "........." }
	};

	public static void Draw(SpriteBatch batch, Texture2D pixel, int glyph, Rectangle rect, Color color)
	{
		if (glyph < 0 || glyph >= Patterns.Length)
		{
			return;
		}
		string[] rows = Patterns[glyph];
		int cols = 0;
		foreach (string row in rows)
		{
			if (row.Length > cols)
			{
				cols = row.Length;
			}
		}
		if (cols == 0 || rows.Length == 0)
		{
			return;
		}
		float cell = Math.Min((float)rect.Width / cols, (float)rect.Height / rows.Length);
		float offsetX = rect.Left + (rect.Width - cell * cols) * 0.5f;
		float offsetY = rect.Top + (rect.Height - cell * rows.Length) * 0.5f;
		for (int r = 0; r < rows.Length; r++)
		{
			string row = rows[r];
			for (int c = 0; c < row.Length; c++)
			{
				if (row[c] != '.' && row[c] != ' ')
				{
					int cw = Math.Max(1, (int)Math.Ceiling(cell));
					batch.Draw(pixel, new Rectangle((int)(offsetX + c * cell), (int)(offsetY + r * cell), cw, cw), color);
				}
			}
		}
	}
}
#endif
