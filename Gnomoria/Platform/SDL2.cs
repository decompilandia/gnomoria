using System;
using System.Runtime.InteropServices;

// Shim minimo do SDL2 (o FNA expunha SDL2-CS; o MonoGame nao expoe).
// Chama a libSDL2 do sistema quando presente; degrada sem quebrar.
namespace SDL2;

public static class SDL
{
	[Flags]
	public enum SDL_Keymod
	{
		KMOD_NONE = 0,
		KMOD_LSHIFT = 1,
		KMOD_RSHIFT = 2,
		KMOD_LCTRL = 64,
		KMOD_RCTRL = 128,
		KMOD_LALT = 256,
		KMOD_RALT = 512,
		KMOD_CAPS = 8192
	}

#if ANDROID
	// Android nao tem libSDL2: clipboard/cursor viram no-op e a plataforma
	// e fixa. O SDL real so existe no build DesktopGL.
	public static int SDL_SetCursor(IntPtr cursor)
	{
		return 0;
	}

	public static void SDL_FreeCursor(IntPtr cursor)
	{
	}

	public static void SDL_FreeSurface(IntPtr surface)
	{
	}

	public static IntPtr SDL_CreateRGBSurfaceFrom(IntPtr pixels, int width, int height, int depth, int pitch, uint rmask, uint gmask, uint bmask, uint amask)
	{
		return IntPtr.Zero;
	}

	public static IntPtr SDL_CreateColorCursor(IntPtr surface, int hot_x, int hot_y)
	{
		return IntPtr.Zero;
	}

	public static string SDL_GetClipboardText()
	{
		return "";
	}

	public static int SDL_SetClipboardText(string text)
	{
		return 0;
	}

	public static SDL_Keymod SDL_GetModState()
	{
		return SDL_Keymod.KMOD_NONE;
	}

	public static string SDL_GetPlatform()
	{
		return "Android";
	}
#else
	private const string Lib = "libSDL2-2.0.so.0";

	[DllImport(Lib, EntryPoint = "SDL_GetClipboardText", CallingConvention = CallingConvention.Cdecl)]
	private static extern IntPtr SDL_GetClipboardTextPtr();

	[DllImport(Lib, EntryPoint = "SDL_SetClipboardText", CallingConvention = CallingConvention.Cdecl)]
	private static extern int SDL_SetClipboardTextNative(string text);

	[DllImport(Lib, EntryPoint = "SDL_GetModState", CallingConvention = CallingConvention.Cdecl)]
	private static extern SDL_Keymod SDL_GetModStateNative();

	[DllImport(Lib, EntryPoint = "SDL_GetPlatform", CallingConvention = CallingConvention.Cdecl)]
	private static extern IntPtr SDL_GetPlatformNative();

	[DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
	public static extern int SDL_SetCursor(IntPtr cursor);

	[DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
	public static extern void SDL_FreeCursor(IntPtr cursor);

	[DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
	public static extern void SDL_FreeSurface(IntPtr surface);

	[DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
	public static extern IntPtr SDL_CreateRGBSurfaceFrom(IntPtr pixels, int width, int height, int depth, int pitch, uint rmask, uint gmask, uint bmask, uint amask);

	[DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
	public static extern IntPtr SDL_CreateColorCursor(IntPtr surface, int hot_x, int hot_y);

	public static string SDL_GetClipboardText()
	{
		try
		{
			IntPtr ptr = SDL_GetClipboardTextPtr();
			return ptr == IntPtr.Zero ? "" : Marshal.PtrToStringUTF8(ptr) ?? "";
		}
		catch
		{
			return "";
		}
	}

	public static int SDL_SetClipboardText(string text)
	{
		try
		{
			return SDL_SetClipboardTextNative(text);
		}
		catch
		{
			return -1;
		}
	}

	public static SDL_Keymod SDL_GetModState()
	{
		try
		{
			return SDL_GetModStateNative();
		}
		catch
		{
			return SDL_Keymod.KMOD_NONE;
		}
	}

	public static string SDL_GetPlatform()
	{
		try
		{
			IntPtr ptr = SDL_GetPlatformNative();
			return ptr == IntPtr.Zero ? "Unknown" : Marshal.PtrToStringUTF8(ptr) ?? "Unknown";
		}
		catch
		{
			return "Unknown";
		}
	}
#endif
}
