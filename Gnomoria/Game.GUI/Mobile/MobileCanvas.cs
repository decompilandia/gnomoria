#if ANDROID
using System;
using System.Collections.Generic;
using Game.GUI.Controls;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game.GUI.Mobile;

/// <summary>
/// Android-only immediate-mode drawing surface for the mobile UI. Coordinates
/// are logical units (Manager.TargetWidth/Height); a scale transform maps them
/// to the backbuffer. Desktop never compiles this file.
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

	private float mPixelScale;

	private Texture2D mPixel;

	private Texture2D mRoundSmall;

	private Texture2D mRoundLarge;

	private bool mBatching;

	private bool mDisposed;

	public SpriteFont Font { get; private set; }

	public int Width { get; private set; }

	public int Height { get; private set; }

	public MobileCanvas(GraphicsDevice device, SpriteFont font, int logicalWidth, int logicalHeight)
	{
		mDevice = device;
		Font = font;
		Width = logicalWidth;
		Height = logicalHeight;
		UpdateProjection(device);
		mBatch = new SpriteBatch(device);
		mPixel = new Texture2D(device, 1, 1);
		mPixel.SetData(new Color[1] { Color.White });
		mRoundSmall = CreateRoundTexture(device, 6);
		mRoundLarge = CreateRoundTexture(device, 10);
	}

	public void Reload(GraphicsDevice device, SpriteFont font, int logicalWidth, int logicalHeight)
	{
		Font = font;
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
		mPixelScale = (float)backWidth / Math.Max(1, Width);
		mTransform = Matrix.CreateScale(mPixelScale, (float)backHeight / Math.Max(1, Height), 1f);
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

	public void Begin()
	{
		Hits.Clear();
		Zones.Clear();
		mClips.Clear();
		mBatching = true;
		mBatch.Begin(SpriteSortMode.Deferred, BlendState.NonPremultiplied, SamplerState.LinearClamp, null, null, null, mTransform);
	}

	public void End()
	{
		if (mBatching)
		{
			mBatch.End();
			mBatching = false;
		}
	}

	private void RestartBatch()
	{
		if (!mBatching)
		{
			return;
		}
		mBatch.End();
		RasterizerState state = null;
		if (mClips.Count > 0)
		{
			Rectangle clip = mClips.Peek();
			mDevice.ScissorRectangle = ToPixels(clip);
			state = mClipState;
		}
		mBatch.Begin(SpriteSortMode.Deferred, BlendState.NonPremultiplied, SamplerState.LinearClamp, null, state, null, mTransform);
	}

	private Rectangle ToPixels(Rectangle logical)
	{
		int left = (int)Math.Floor(logical.Left * mPixelScale);
		int top = (int)Math.Floor(logical.Top * mPixelScale);
		int right = (int)Math.Ceiling(logical.Right * mPixelScale);
		int bottom = (int)Math.Ceiling(logical.Bottom * mPixelScale);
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
		RestartBatch();
	}

	public void PopClip()
	{
		if (mClips.Count > 0)
		{
			mClips.Pop();
		}
		RestartBatch();
	}

	public void Fill(Rectangle rect, Color color)
	{
		if (rect.Width > 0 && rect.Height > 0)
		{
			mBatch.Draw(mPixel, rect, color);
		}
	}

	public void Round(Rectangle rect, Color color, bool large = false)
	{
		if (rect.Width <= 0 || rect.Height <= 0)
		{
			return;
		}
		Texture2D texture = (large && Math.Min(rect.Width, rect.Height) >= 28) ? mRoundLarge : mRoundSmall;
		int margin = (texture == mRoundLarge) ? 10 : 6;
		int sourceMargin = margin;
		int sourceCenter = sourceMargin;
		int sourceSize = sourceMargin * 2 + 1;
		if (rect.Width <= sourceMargin * 2 || rect.Height <= sourceMargin * 2)
		{
			Fill(rect, color);
			return;
		}
		int x = rect.X;
		int y = rect.Y;
		int w = rect.Width;
		int h = rect.Height;
		// corners
		mBatch.Draw(texture, new Rectangle(x, y, margin, margin), new Rectangle(0, 0, sourceMargin, sourceMargin), color);
		mBatch.Draw(texture, new Rectangle(x + w - margin, y, margin, margin), new Rectangle(sourceCenter + 1, 0, sourceMargin, sourceMargin), color);
		mBatch.Draw(texture, new Rectangle(x, y + h - margin, margin, margin), new Rectangle(0, sourceCenter + 1, sourceMargin, sourceMargin), color);
		mBatch.Draw(texture, new Rectangle(x + w - margin, y + h - margin, margin, margin), new Rectangle(sourceCenter + 1, sourceCenter + 1, sourceMargin, sourceMargin), color);
		// edges
		mBatch.Draw(texture, new Rectangle(x + margin, y, w - margin * 2, margin), new Rectangle(sourceCenter, 0, 1, sourceMargin), color);
		mBatch.Draw(texture, new Rectangle(x + margin, y + h - margin, w - margin * 2, margin), new Rectangle(sourceCenter, sourceCenter + 1, 1, sourceMargin), color);
		mBatch.Draw(texture, new Rectangle(x, y + margin, margin, h - margin * 2), new Rectangle(0, sourceCenter, sourceMargin, 1), color);
		mBatch.Draw(texture, new Rectangle(x + w - margin, y + margin, margin, h - margin * 2), new Rectangle(sourceCenter + 1, sourceCenter, sourceMargin, 1), color);
		// center
		mBatch.Draw(texture, new Rectangle(x + margin, y + margin, w - margin * 2, h - margin * 2), new Rectangle(sourceCenter, sourceCenter, 1, 1), color);
		_ = sourceSize;
	}

	public Vector2 Measure(string text, float scale = 1f)
	{
		if (string.IsNullOrEmpty(text))
		{
			return Vector2.Zero;
		}
		return Font.MeasureString(text) * scale;
	}

	public float LineHeight(float scale = 1f)
	{
		return Font.LineSpacing * scale;
	}

	public void Text(string text, float x, float y, float scale, Color color)
	{
		if (!string.IsNullOrEmpty(text))
		{
			mBatch.DrawString(Font, text, new Vector2(x, y), color, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
		}
	}

	public void TextIn(string text, Rectangle rect, float scale, Color color, int align = 0, int padLeft = 0)
	{
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		string fitted = Fit(text, rect.Width - padLeft, scale);
		Vector2 size = Font.MeasureString(fitted) * scale;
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
		mBatch.DrawString(Font, fitted, new Vector2(x, y), color, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
	}

	public string Fit(string text, float maxWidth, float scale)
	{
		if (string.IsNullOrEmpty(text) || maxWidth <= 0f)
		{
			return text ?? "";
		}
		if (Font.MeasureString(text).X * scale <= maxWidth)
		{
			return text;
		}
		string ellipse = "...";
		float ellipseWidth = Font.MeasureString(ellipse).X * scale;
		int length = text.Length;
		while (length > 1)
		{
			length--;
			string candidate = text.Substring(0, length).TrimEnd() + ellipse;
			if (Font.MeasureString(candidate).X * scale <= maxWidth)
			{
				return candidate;
			}
		}
		return ellipse;
	}

	public float Paragraph(string text, Rectangle rect, float scale, Color color)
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
				if (Font.MeasureString(candidate).X * scale > rect.Width && line.Length > 0)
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

	public float ParagraphHeight(string text, float width, float scale)
	{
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
				if (Font.MeasureString(candidate).X * scale > width && line.Length > 0)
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

	public void SectionHeader(Rectangle rect, string title)
	{
		TextIn(title.ToUpperInvariant(), rect, 0.95f, MobileColors.Accent, 0, 0);
		Fill(new Rectangle(rect.Left, rect.Bottom - 2, rect.Width, 1), new Color((byte)226, (byte)152, (byte)74, (byte)90));
	}

	public void ListRow(Rectangle rect, string title, string subtitle, string value, int icon, Action action, bool chevron = true, bool selected = false, bool accent = false)
	{
		Color bg = selected ? MobileColors.RowActive : (accent ? MobileColors.RowAccent : MobileColors.Row);
		Round(rect, bg, large: false);
		if (selected || accent)
		{
			Fill(new Rectangle(rect.Left, rect.Top + 8, 3, rect.Height - 16), MobileColors.Accent);
		}
		int textLeft = rect.Left + 12;
		if (icon >= 0)
		{
			Rectangle iconRect = new Rectangle(rect.Left + 8, rect.Top + (rect.Height - 28) / 2, 28, 28);
			Round(iconRect, MobileColors.IconBg, large: false);
			DrawGlyph(icon, new Rectangle(iconRect.Left + 5, iconRect.Top + 5, 18, 18), MobileColors.Accent);
			textLeft = rect.Left + 44;
		}
		int rightReserve = 0;
		if (!string.IsNullOrEmpty(value))
		{
			Vector2 vSize = Measure(value, 1f);
			rightReserve = (int)vSize.X + 14;
			TextIn(value, new Rectangle(rect.Right - rightReserve - 4, rect.Top, rightReserve, rect.Height), 1f, MobileColors.Text, 2);
		}
		if (chevron)
		{
			rightReserve += 22;
			DrawGlyph(MobileGlyphs.ChevronRight, new Rectangle(rect.Right - 22, rect.Top + (rect.Height - 16) / 2, 16, 16), MobileColors.TextSecondary);
		}
		int titleWidth = rect.Right - textLeft - rightReserve - 6;
		if (!string.IsNullOrEmpty(subtitle))
		{
			float titleScale = 1.02f;
			float subScale = 0.92f;
			float titleH = LineHeight(titleScale);
			float subH = LineHeight(subScale);
			float total = titleH + subH;
			float top = rect.Top + (rect.Height - total) * 0.5f;
			TextIn(title, new Rectangle(textLeft, (int)top, Math.Max(10, titleWidth), (int)titleH + 2), titleScale, MobileColors.Text);
			TextIn(subtitle, new Rectangle(textLeft, (int)(top + titleH), Math.Max(10, titleWidth), (int)subH + 2), subScale, MobileColors.TextSecondary);
		}
		else
		{
			TextIn(title, new Rectangle(textLeft, rect.Top, Math.Max(10, titleWidth), rect.Height), 1.05f, MobileColors.Text);
		}
		if (action != null)
		{
			Hit(rect, action);
		}
	}

	public void Toggle(Rectangle rect, bool on)
	{
		Round(rect, on ? MobileColors.Accent : MobileColors.Track, large: false);
		int knob = rect.Height - 8;
		int kx = on ? rect.Right - knob - 4 : rect.Left + 4;
		Round(new Rectangle(kx, rect.Top + 4, knob, knob), Color.White, large: false);
	}

	public void Dispose()
	{
		if (mDisposed)
		{
			return;
		}
		mDisposed = true;
		mBatch?.Dispose();
		mPixel?.Dispose();
		mRoundSmall?.Dispose();
		mRoundLarge?.Dispose();
	}
}

public static class MobileColors
{
	public static readonly Color Accent = new Color(226, 152, 74, 255);

	public static readonly Color AccentDim = new Color(150, 96, 44, 255);

	public static readonly Color Background = new Color(14, 15, 18, 248);

	public static readonly Color BackgroundSolid = new Color(14, 15, 18, 255);

	public static readonly Color Sheet = new Color(26, 28, 33, 252);

	public static readonly Color Panel = new Color(20, 22, 26, 235);

	public static readonly Color Row = new Color(40, 43, 50, 255);

	public static readonly Color RowActive = new Color(58, 54, 46, 255);

	public static readonly Color RowAccent = new Color(52, 46, 38, 255);

	public static readonly Color IconBg = new Color(28, 30, 36, 255);

	public static readonly Color Track = new Color(64, 68, 78, 255);

	public static readonly Color Text = new Color(242, 238, 229, 255);

	public static readonly Color TextSecondary = new Color(168, 173, 182, 255);

	public static readonly Color TextDim = new Color(120, 126, 136, 255);

	public static readonly Color Positive = new Color(150, 214, 136, 255);

	public static readonly Color Negative = new Color(238, 106, 86, 255);

	public static readonly Color Info = new Color(132, 190, 238, 255);

	public static readonly Color Scrim = new Color(0, 0, 0, 145);

	public static readonly Color TopBar = new Color(8, 10, 13, 225);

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
		new string[9] { "...###...", "..#####..", ".#######.", ".#######.", "#########", "#########", ".........", "....#....", "...###..." },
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
					batch.Draw(pixel, new Rectangle((int)(offsetX + c * cell), (int)(offsetY + r * cell), (int)Math.Ceiling(cell), (int)Math.Ceiling(cell)), color);
				}
			}
		}
	}
}
#endif
