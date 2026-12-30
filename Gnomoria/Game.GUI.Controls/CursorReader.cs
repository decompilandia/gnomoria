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
				using (Texture2D tex = Texture2D.FromStream(GnomanEmpire.Instance.GraphicsDevice, memoryStream))
				{
					width = tex.Width;
					height = tex.Height;
					pixels = new byte[width * height * 4];
					tex.GetData(pixels);
				}
				if (pixels == null)
				{
					System.Console.WriteLine("Problem reading cursor " + input.AssetName);
					return new Cursor(IntPtr.Zero);
				}
				memoryStream.Seek(10L, SeekOrigin.Begin);
				using BinaryReader binaryReader = new BinaryReader(memoryStream);
				hot_x = binaryReader.ReadInt16();
				hot_y = binaryReader.ReadInt16();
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
