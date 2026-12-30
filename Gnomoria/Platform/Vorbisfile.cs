using System;
using System.Runtime.InteropServices;

// Shim do Vorbisfile (vinha dentro do FNA) via libvorbisfile do sistema.
public static class Vorbisfile
{
	private const string Lib = "vorbisfile";

	[StructLayout(LayoutKind.Sequential)]
	public struct vorbis_info
	{
		public int version;
		public int channels;
		public int rate;
		public int bitrate_upper;
		public int bitrate_nominal;
		public int bitrate_lower;
		public IntPtr codec_setup;
	}

	[DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
	public static extern int ov_open(IntPtr f, IntPtr vf, IntPtr initial, int ibytes);

	[DllImport(Lib, EntryPoint = "ov_fopen", CallingConvention = CallingConvention.Cdecl)]
	private static extern int ov_fopen_native(string path, IntPtr vf);

	// FNA alocava o OggVorbis_File e devolvia o ponteiro; replicamos.
	public static int ov_fopen(string path, out IntPtr vf)
	{
		vf = Marshal.AllocHGlobal(1024);
		for (int i = 0; i < 1024; i++)
		{
			Marshal.WriteByte(vf, i, 0);
		}
		int result = ov_fopen_native(path, vf);
		if (result != 0)
		{
			Marshal.FreeHGlobal(vf);
			vf = IntPtr.Zero;
		}
		return result;
	}

	[DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
	public static extern int ov_clear(IntPtr vf);

	public static int ov_clear(ref IntPtr vf)
	{
		int result = ov_clear(vf);
		vf = IntPtr.Zero;
		return result;
	}

	[DllImport(Lib, EntryPoint = "ov_info", CallingConvention = CallingConvention.Cdecl)]
	private static extern IntPtr ov_info_native(IntPtr vf, int link);

	public static vorbis_info ov_info(IntPtr vf, int link)
	{
		IntPtr ptr = ov_info_native(vf, link);
		return ptr == IntPtr.Zero ? default : Marshal.PtrToStructure<vorbis_info>(ptr);
	}

	[DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
	public static extern double ov_time_total(IntPtr vf, int link);

	[DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
	public static extern int ov_time_seek(IntPtr vf, double pos);

	[DllImport(Lib, CallingConvention = CallingConvention.Cdecl)]
	public static extern long ov_read(IntPtr vf, IntPtr buffer, int length, int bigendianp, int word, int sgned, out int bitstream);
}
