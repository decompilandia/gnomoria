using System;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using SDL2;

namespace Game.GUI.Controls;

public class CursorReader : ContentTypeReader<Cursor>
{
	protected override Cursor Read(ContentReader input, Cursor existingInstance)
	{
		if (existingInstance == null)
		{
			byte[] buffer = input.ReadBytes(input.ReadInt32());
			int width;
			int height;
			byte[] pixels;
			int hot_x;
			int hot_y;
			using (MemoryStream memoryStream = new MemoryStream(buffer))
			{
				// Buffer e um .cur (ICO): o FNA decodificava via SDL_image;
				// aqui parseamos o BMP embutido (BGRA bottom-up + mascara AND).
				// .ani (RIFF ACON): usar o primeiro frame 'icon' embutido
				if (buffer.Length > 12 && buffer[0] == (byte)'R' && buffer[8] == (byte)'A')
				{
					for (int i = 12; i + 8 < buffer.Length; i++)
					{
						if (buffer[i] == (byte)'i' && buffer[i + 1] == (byte)'c' && buffer[i + 2] == (byte)'o' && buffer[i + 3] == (byte)'n')
						{
							int size = BitConverter.ToInt32(buffer, i + 4);
							byte[] frame = new byte[size];
							Array.Copy(buffer, i + 8, frame, 0, size);
							buffer = frame;
							break;
						}
					}
					memoryStream.SetLength(0);
					memoryStream.Write(buffer, 0, buffer.Length);
					memoryStream.Seek(0, SeekOrigin.Begin);
				}
				using BinaryReader cur = new BinaryReader(memoryStream);
				cur.ReadUInt16(); // reservado
				cur.ReadUInt16(); // tipo 2 = cursor
				cur.ReadUInt16(); // contagem
				width = cur.ReadByte();
				height = cur.ReadByte();
				if (width == 0) width = 256;
				if (height == 0) height = 256;
				cur.ReadByte(); cur.ReadByte();
				hot_x = cur.ReadUInt16();
				hot_y = cur.ReadUInt16();
				cur.ReadUInt32(); // tamanho
				uint offset = cur.ReadUInt32();
				memoryStream.Seek(offset, SeekOrigin.Begin);
				uint headerSize = cur.ReadUInt32();
				int bmpWidth = cur.ReadInt32();
				int bmpHeight = cur.ReadInt32() / 2;
				cur.ReadUInt16(); // planes
				int bpp = cur.ReadUInt16();
				memoryStream.Seek(offset + headerSize, SeekOrigin.Begin);
				pixels = new byte[width * height * 4];
				if (bpp == 32)
				{
					byte[] raw = cur.ReadBytes(bmpWidth * bmpHeight * 4);
					for (int y = 0; y < height && y < bmpHeight; y++)
					{
						int srcRow = (bmpHeight - 1 - y) * bmpWidth * 4;
						for (int x = 0; x < width && x < bmpWidth; x++)
						{
							int si = srcRow + x * 4;
							int di = (y * width + x) * 4;
							pixels[di] = raw[si + 2];
							pixels[di + 1] = raw[si + 1];
							pixels[di + 2] = raw[si];
							pixels[di + 3] = raw[si + 3];
						}
					}
				}
				else
				{
					pixels = null;
				}
				if (pixels == null)
				{
					System.Console.WriteLine("Problem reading cursor " + input.AssetName);
					return new Cursor(IntPtr.Zero);
				}
			}
			for (int i = 0; i < pixels.Length; i += 4)
			{
				if (pixels[i] == 0 && pixels[i + 1] == 0 && pixels[i + 2] == 0)
				{
					pixels[i + 3] = 0;
				}
			}
			GCHandle gCHandle = GCHandle.Alloc(pixels, GCHandleType.Pinned);
			IntPtr surface = SDL.SDL_CreateRGBSurfaceFrom(gCHandle.AddrOfPinnedObject(), width, height, 32, 4 * width, 255u, 65280u, 16711680u, 4278190080u);
			gCHandle.Free();
			Cursor result = new Cursor(SDL.SDL_CreateColorCursor(surface, hot_x, hot_y));
			SDL.SDL_FreeSurface(surface);
			return result;
		}
		return existingInstance;
	}
}
