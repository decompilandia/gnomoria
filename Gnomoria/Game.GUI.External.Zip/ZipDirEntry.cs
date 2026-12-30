using System;
using System.IO;

namespace Game.GUI.External.Zip;

internal class ZipDirEntry
{
	internal const int ZipDirEntrySignature = 33639248;

	private bool _Debug = false;

	private DateTime _LastModified;

	private string _FileName;

	private string _Comment;

	private short _VersionMadeBy;

	private short _VersionNeeded;

	private short _CompressionMethod;

	private int _CompressedSize;

	private int _UncompressedSize;

	private short _BitField;

	private int _LastModDateTime;

	private int _Crc32;

	private byte[] _Extra;

	public DateTime LastModified => _LastModified;

	public string FileName => _FileName;

	public string Comment => _Comment;

	public short VersionMadeBy => _VersionMadeBy;

	public short VersionNeeded => _VersionNeeded;

	public short CompressionMethod => _CompressionMethod;

	public int CompressedSize => _CompressedSize;

	public int UncompressedSize => _UncompressedSize;

	public double CompressionRatio => 100.0 * (1.0 - 1.0 * (double)CompressedSize / (1.0 * (double)UncompressedSize));

	private ZipDirEntry()
	{
	}

	internal ZipDirEntry(ZipEntry ze)
	{
	}

	internal static ZipDirEntry Read(Stream s)
	{
		return Read(s, TurnOnDebug: false);
	}

	internal static ZipDirEntry Read(Stream s, bool TurnOnDebug)
	{
		int num = Shared.ReadSignature(s);
		if (SignatureIsNotValid(num))
		{
			s.Seek(-4L, SeekOrigin.Current);
			if (TurnOnDebug)
			{
				Console.WriteLine("  ZipDirEntry::Read(): Bad signature ({0:X8}) at position {1}", num, s.Position);
			}
			return null;
		}
		byte[] array = new byte[42];
		int num2 = s.Read(array, 0, array.Length);
		if (num2 != array.Length)
		{
			return null;
		}
		int num3 = 0;
		ZipDirEntry zipDirEntry = new ZipDirEntry();
		zipDirEntry._Debug = TurnOnDebug;
		zipDirEntry._VersionMadeBy = (short)(array[num3++] + array[num3++] * 256);
		zipDirEntry._VersionNeeded = (short)(array[num3++] + array[num3++] * 256);
		zipDirEntry._BitField = (short)(array[num3++] + array[num3++] * 256);
		zipDirEntry._CompressionMethod = (short)(array[num3++] + array[num3++] * 256);
		zipDirEntry._LastModDateTime = array[num3++] + array[num3++] * 256 + array[num3++] * 256 * 256 + array[num3++] * 256 * 256 * 256;
		zipDirEntry._Crc32 = array[num3++] + array[num3++] * 256 + array[num3++] * 256 * 256 + array[num3++] * 256 * 256 * 256;
		zipDirEntry._CompressedSize = array[num3++] + array[num3++] * 256 + array[num3++] * 256 * 256 + array[num3++] * 256 * 256 * 256;
		zipDirEntry._UncompressedSize = array[num3++] + array[num3++] * 256 + array[num3++] * 256 * 256 + array[num3++] * 256 * 256 * 256;
		zipDirEntry._LastModified = Shared.PackedToDateTime(zipDirEntry._LastModDateTime);
		short num4 = (short)(array[num3++] + array[num3++] * 256);
		short num5 = (short)(array[num3++] + array[num3++] * 256);
		short num6 = (short)(array[num3++] + array[num3++] * 256);
		short num7 = (short)(array[num3++] + array[num3++] * 256);
		short num8 = (short)(array[num3++] + array[num3++] * 256);
		int num9 = array[num3++] + array[num3++] * 256 + array[num3++] * 256 * 256 + array[num3++] * 256 * 256 * 256;
		int num10 = array[num3++] + array[num3++] * 256 + array[num3++] * 256 * 256 + array[num3++] * 256 * 256 * 256;
		array = new byte[num4];
		num2 = s.Read(array, 0, array.Length);
		zipDirEntry._FileName = Shared.StringFromBuffer(array, 0, array.Length);
		zipDirEntry._Extra = new byte[num5];
		num2 = s.Read(zipDirEntry._Extra, 0, zipDirEntry._Extra.Length);
		array = new byte[num6];
		num2 = s.Read(array, 0, array.Length);
		zipDirEntry._Comment = Shared.StringFromBuffer(array, 0, array.Length);
		return zipDirEntry;
	}

	private static bool SignatureIsNotValid(int signature)
	{
		return signature != 33639248;
	}
}
