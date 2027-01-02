using System;
using System.IO;
using System.IO.Compression;
using System.Runtime.InteropServices;
using Microsoft.Xna.Framework;

namespace Game;

// ContentManager restores XNB textures, but cannot restore our packed atlas.
// Keep its final pixels compressed: repacking would reuse already remapped
// SpriteDef rectangles and the source textures have already been disposed.
internal sealed class TextureBackup
{
	private readonly byte[] mCompressedPixels;

	private readonly int mPixelCount;

	public TextureBackup(Color[] pixels)
	{
		mPixelCount = pixels.Length;
		using MemoryStream output = new MemoryStream();
		using (GZipStream gzip = new GZipStream(output, CompressionLevel.Fastest, leaveOpen: true))
		{
			gzip.Write(MemoryMarshal.AsBytes(pixels.AsSpan()));
		}
		mCompressedPixels = output.ToArray();
	}

	public Color[] GetPixels()
	{
		Color[] pixels = new Color[mPixelCount];
		using MemoryStream input = new MemoryStream(mCompressedPixels, writable: false);
		using GZipStream gzip = new GZipStream(input, CompressionMode.Decompress);
		gzip.ReadExactly(MemoryMarshal.AsBytes(pixels.AsSpan()));
		return pixels;
	}
}
