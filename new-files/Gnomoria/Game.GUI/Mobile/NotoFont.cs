#if ANDROID
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Game;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game.GUI.Mobile;

/// <summary>
/// Noto Sans glyph atlas renderer (Regular + Bold) for the mobile UI.
/// Atlas PNG (2048x2048, white-on-transparent, 48px) + TSV metrics are
/// generated at build-prep time from the system TTF by
/// Content-src/Fonts/Scripts/gen_atlas.py (PIL). Runtime falls back to the
/// skin SpriteFont when the atlas is missing/unparseable.
/// Load order: GamePaths.ContentRoot/Fonts/*, then Content/Fonts/*,
/// then the same relative to the executable directory.
/// </summary>
public sealed class NotoFont : IDisposable
{
	private sealed class Glyph
	{
		public Rectangle Source;
		public int BearingX;
		public int BearingY;
		public float Advance;
	}

	private const float AtlasSize = 48f;

	private Texture2D mAtlas;

	private readonly Dictionary<int, Glyph> mRegular = new Dictionary<int, Glyph>();

	private readonly Dictionary<int, Glyph> mBold = new Dictionary<int, Glyph>();

	public bool Available { get; private set; }

	private NotoFont()
	{
	}

	public static NotoFont TryLoad(GraphicsDevice device, MobileCanvas canvas)
	{
		NotoFont font = new NotoFont();
		try
		{
			string png = FindFile("NotoSans-Atlas.png");
			string tsv = FindFile("NotoSans-Metrics.tsv");
			if (png == null || tsv == null)
			{
				return font;
			}
			using (FileStream stream = new FileStream(png, FileMode.Open, FileAccess.Read))
			{
				font.mAtlas = Texture2D.FromStream(device, stream);
			}
			if (!font.ParseTsv(tsv))
			{
				font.mAtlas.Dispose();
				font.mAtlas = null;
				return font;
			}
			font.Available = font.mRegular.Count > 0;
		}
		catch (Exception ex)
		{
			Console.WriteLine("[mobile] Noto atlas load failed: " + ex.Message);
			try { font.mAtlas?.Dispose(); } catch { }
			font.mAtlas = null;
			font.Available = false;
		}
		return font;
	}

	private static string FindFile(string name)
	{
		string[] roots = new string[]
		{
			GamePaths.ContentRoot != null ? Path.Combine(GamePaths.ContentRoot, "Fonts") : null,
			Path.Combine("Content", "Fonts"),
			Path.Combine(AppContext.BaseDirectory ?? ".", "Content", "Fonts"),
			Path.Combine(AppContext.BaseDirectory ?? ".", "Fonts")
		};
		foreach (string root in roots)
		{
			if (root == null)
			{
				continue;
			}
			string path = Path.Combine(root, name);
			if (File.Exists(path))
			{
				return path;
			}
		}
		return null;
	}

	private bool ParseTsv(string path)
	{
		bool ok = false;
		foreach (string line in File.ReadLines(path))
		{
			if (string.IsNullOrEmpty(line) || line[0] == '#')
			{
				continue;
			}
			string[] p = line.Split('\t');
			if (p.Length < 9)
			{
				continue;
			}
			if (!int.TryParse(p[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int cp))
			{
				continue;
			}
			if (!int.TryParse(p[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out int x)
				|| !int.TryParse(p[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out int y)
				|| !int.TryParse(p[4], NumberStyles.Integer, CultureInfo.InvariantCulture, out int w)
				|| !int.TryParse(p[5], NumberStyles.Integer, CultureInfo.InvariantCulture, out int h)
				|| !int.TryParse(p[6], NumberStyles.Integer, CultureInfo.InvariantCulture, out int bx)
				|| !int.TryParse(p[7], NumberStyles.Integer, CultureInfo.InvariantCulture, out int by)
				|| !float.TryParse(p[8], NumberStyles.Float, CultureInfo.InvariantCulture, out float adv))
			{
				continue;
			}
			Glyph g = new Glyph { Source = new Rectangle(x, y, w, h), BearingX = bx, BearingY = by, Advance = adv };
			if (p[0] == "B")
			{
				mBold[cp] = g;
			}
			else
			{
				mRegular[cp] = g;
			}
			ok = true;
		}
		return ok;
	}

	private Dictionary<int, Glyph> Table(MobileTextStyle style)
	{
		return style == MobileTextStyle.Bold ? mBold : mRegular;
	}

	private Glyph Lookup(int cp, MobileTextStyle style)
	{
		Dictionary<int, Glyph> t = Table(style);
		if (t.TryGetValue(cp, out Glyph g))
		{
			return g;
		}
		if (style == MobileTextStyle.Bold && mRegular.TryGetValue(cp, out g))
		{
			return g;
		}
		if (mRegular.TryGetValue('?', out g))
		{
			return g;
		}
		return null;
	}

	public float MeasureWidth(string text, MobileTextStyle style, float sizePx)
	{
		if (string.IsNullOrEmpty(text))
		{
			return 0f;
		}
		float scale = sizePx / AtlasSize;
		float w = 0f;
		foreach (char ch in text)
		{
			Glyph g = Lookup(ch, style);
			w += (g != null ? g.Advance : AtlasSize * 0.5f) * scale;
		}
		return w;
	}

	public void Draw(SpriteBatch batch, string text, float x, float y, float sizePx, MobileTextStyle style, Color color)
	{
		if (!Available || string.IsNullOrEmpty(text))
		{
			return;
		}
		float scale = sizePx / AtlasSize;
		float penX = x;
		foreach (char ch in text)
		{
			Glyph g = Lookup(ch, style);
			if (g == null)
			{
				penX += AtlasSize * 0.5f * scale;
				continue;
			}
			if (g.Source.Width > 0 && g.Source.Height > 0)
			{
				// Bearing (bb0,bb1) is the glyph bbox offset from the PIL
				// ascender-top origin; the atlas sprite is cropped to that
				// bbox. Use float position/scale so glyph advances are not
				// quantized to the logical (UI-scale) pixel grid.
				Vector2 position = new Vector2(penX + g.BearingX * scale, y + g.BearingY * scale);
				batch.Draw(mAtlas, position, g.Source, color, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
			}
			penX += g.Advance * scale;
		}
	}

	public void Dispose()
	{
		try { mAtlas?.Dispose(); } catch { }
		mAtlas = null;
	}
}
#endif
