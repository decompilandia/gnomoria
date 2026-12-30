using System;
using System.IO;
using System.IO.Compression;

namespace Game.GUI.External.Zip;

internal class ZipEntry
{
	private const int ZipEntrySignature = 67324752;

	private const int ZipEntryDataDescriptorSignature = 134695760;

	private bool _Debug = false;

	private DateTime _LastModified;

	private bool _TrimVolumeFromFullyQualifiedPaths = true;

	private string _FileName;

	private short _VersionNeeded;

	private short _BitField;

	private short _CompressionMethod;

	private int _CompressedSize;

	private int _UncompressedSize;

	private int _LastModDateTime;

	private int _Crc32;

	private byte[] _Extra;

	private byte[] __filedata;

	private MemoryStream _UnderlyingMemoryStream;

	private DeflateStream _CompressedStream;

	private byte[] _header;

	private int _RelativeOffsetOfHeader;

	public DateTime LastModified => _LastModified;

	public bool TrimVolumeFromFullyQualifiedPaths
	{
		get
		{
			return _TrimVolumeFromFullyQualifiedPaths;
		}
		set
		{
			_TrimVolumeFromFullyQualifiedPaths = value;
		}
	}

	public string FileName => _FileName;

	public short VersionNeeded => _VersionNeeded;

	public short BitField => _BitField;

	public short CompressionMethod => _CompressionMethod;

	public int CompressedSize => _CompressedSize;

	public int UncompressedSize => _UncompressedSize;

	public double CompressionRatio => 100.0 * (1.0 - 1.0 * (double)CompressedSize / (1.0 * (double)UncompressedSize));

	private byte[] _FileData
	{
		get
		{
			if (__filedata == null)
			{
			}
			return __filedata;
		}
	}

	private DeflateStream CompressedStream
	{
		get
		{
			if (_CompressedStream == null)
			{
				_UnderlyingMemoryStream = new MemoryStream();
				bool leaveOpen = true;
				_CompressedStream = new DeflateStream(_UnderlyingMemoryStream, CompressionMode.Compress, leaveOpen);
			}
			return _CompressedStream;
		}
	}

	internal byte[] Header => _header;

	private static bool ReadHeader(Stream s, ZipEntry ze)
	{
		int num = Shared.ReadSignature(s);
		if (SignatureIsNotValid(num))
		{
			s.Seek(-4L, SeekOrigin.Current);
			if (ze._Debug)
			{
				Console.WriteLine("  ZipEntry::Read(): Bad signature ({0:X8}) at position {1}", num, s.Position);
			}
			return false;
		}
		byte[] array = new byte[26];
		int num2 = s.Read(array, 0, array.Length);
		if (num2 != array.Length)
		{
			return false;
		}
		int num3 = 0;
		ze._VersionNeeded = (short)(array[num3++] + array[num3++] * 256);
		ze._BitField = (short)(array[num3++] + array[num3++] * 256);
		ze._CompressionMethod = (short)(array[num3++] + array[num3++] * 256);
		ze._LastModDateTime = array[num3++] + array[num3++] * 256 + array[num3++] * 256 * 256 + array[num3++] * 256 * 256 * 256;
		if ((ze._BitField & 8) != 8)
		{
			ze._Crc32 = array[num3++] + array[num3++] * 256 + array[num3++] * 256 * 256 + array[num3++] * 256 * 256 * 256;
			ze._CompressedSize = array[num3++] + array[num3++] * 256 + array[num3++] * 256 * 256 + array[num3++] * 256 * 256 * 256;
			ze._UncompressedSize = array[num3++] + array[num3++] * 256 + array[num3++] * 256 * 256 + array[num3++] * 256 * 256 * 256;
		}
		else
		{
			num3 += 12;
		}
		short num4 = (short)(array[num3++] + array[num3++] * 256);
		short num5 = (short)(array[num3++] + array[num3++] * 256);
		array = new byte[num4];
		num2 = s.Read(array, 0, array.Length);
		ze._FileName = Shared.StringFromBuffer(array, 0, array.Length);
		ze._Extra = new byte[num5];
		num2 = s.Read(ze._Extra, 0, ze._Extra.Length);
		ze._LastModified = Shared.PackedToDateTime(ze._LastModDateTime);
		if ((ze._BitField & 8) == 8)
		{
			long position = s.Position;
			long num6 = Shared.FindSignature(s, 134695760);
			if (num6 == -1)
			{
				return false;
			}
			array = new byte[12];
			num2 = s.Read(array, 0, array.Length);
			if (num2 != 12)
			{
				return false;
			}
			num3 = 0;
			ze._Crc32 = array[num3++] + array[num3++] * 256 + array[num3++] * 256 * 256 + array[num3++] * 256 * 256 * 256;
			ze._CompressedSize = array[num3++] + array[num3++] * 256 + array[num3++] * 256 * 256 + array[num3++] * 256 * 256 * 256;
			ze._UncompressedSize = array[num3++] + array[num3++] * 256 + array[num3++] * 256 * 256 + array[num3++] * 256 * 256 * 256;
			if (num6 != ze._CompressedSize)
			{
				throw new Exception("Data format error (bit 3 is set)");
			}
			s.Seek(position, SeekOrigin.Begin);
		}
		return true;
	}

	private static bool SignatureIsNotValid(int signature)
	{
		return signature != 67324752;
	}

	public static ZipEntry Read(Stream s)
	{
		return Read(s, TurnOnDebug: false);
	}

	internal static ZipEntry Read(Stream s, bool TurnOnDebug)
	{
		ZipEntry zipEntry = new ZipEntry();
		zipEntry._Debug = TurnOnDebug;
		if (!ReadHeader(s, zipEntry))
		{
			return null;
		}
		zipEntry.__filedata = new byte[zipEntry.CompressedSize];
		int num = s.Read(zipEntry._FileData, 0, zipEntry._FileData.Length);
		if (num != zipEntry._FileData.Length)
		{
			throw new Exception("badly formatted zip file.");
		}
		if ((zipEntry._BitField & 8) == 8)
		{
			s.Seek(16L, SeekOrigin.Current);
		}
		return zipEntry;
	}

	internal static ZipEntry Create(string filename)
	{
		ZipEntry zipEntry = new ZipEntry();
		zipEntry._FileName = filename;
		zipEntry._LastModified = File.GetLastWriteTime(filename);
		if (zipEntry._LastModified.IsDaylightSavingTime())
		{
			DateTime time = zipEntry._LastModified - new TimeSpan(1, 0, 0);
			zipEntry._LastModDateTime = Shared.DateTimeToPacked(time);
		}
		else
		{
			zipEntry._LastModDateTime = Shared.DateTimeToPacked(zipEntry._LastModified);
		}
		return zipEntry;
	}

	public void Extract()
	{
		Extract(".");
	}

	public void Extract(Stream s)
	{
		Extract(null, s);
	}

	public void Extract(string basedir)
	{
		Extract(basedir, null);
	}

	internal Stream GetStream()
	{
		MemoryStream memoryStream = new MemoryStream(_FileData);
		if (CompressedSize == UncompressedSize)
		{
			return memoryStream;
		}
		return new DeflateStream(memoryStream, CompressionMode.Decompress);
	}

	private void Extract(string basedir, Stream s)
	{
		string text = null;
		if (basedir != null)
		{
			text = Path.Combine(basedir, FileName);
			if (FileName.EndsWith("/"))
			{
				if (!Directory.Exists(text))
				{
					Directory.CreateDirectory(text);
				}
				return;
			}
		}
		else
		{
			if (s == null)
			{
				throw new Exception("Invalid input.");
			}
			if (FileName.EndsWith("/"))
			{
				return;
			}
		}
		using MemoryStream memoryStream = new MemoryStream(_FileData);
		Stream stream = null;
		try
		{
			stream = ((CompressedSize != UncompressedSize) ? ((Stream)new DeflateStream(memoryStream, CompressionMode.Decompress)) : ((Stream)memoryStream));
			if (text != null && !Directory.Exists(Path.GetDirectoryName(text)))
			{
				Directory.CreateDirectory(Path.GetDirectoryName(text));
			}
			Stream stream2 = null;
			try
			{
				stream2 = ((text == null) ? s : new FileStream(text, FileMode.CreateNew));
				byte[] array = new byte[4096];
				int num;
				if (_Debug)
				{
					Console.WriteLine("{0}: _FileData.Length= {1}", text, _FileData.Length);
					Console.WriteLine("{0}: memstream.Position: {1}", text, memoryStream.Position);
					num = _FileData.Length;
					if (num > 1000)
					{
						num = 500;
						Console.WriteLine("{0}: truncating dump from {1} to {2} bytes...", text, _FileData.Length, num);
					}
					for (int i = 0; i < num; i += 2)
					{
						if (i > 0 && i % 40 == 0)
						{
							Console.WriteLine();
						}
						Console.Write(" {0:X2}", _FileData[i]);
						if (i + 1 < num)
						{
							Console.Write("{0:X2}", _FileData[i + 1]);
						}
					}
					Console.WriteLine("\n");
				}
				num = 1;
				while (num != 0)
				{
					if (_Debug)
					{
						Console.WriteLine("{0}: about to read...", text);
					}
					num = stream.Read(array, 0, array.Length);
					if (_Debug)
					{
						Console.WriteLine("{0}: got {1} bytes", text, num);
					}
					if (num > 0)
					{
						if (_Debug)
						{
							Console.WriteLine("{0}: about to write...", text);
						}
						stream2.Write(array, 0, num);
					}
				}
			}
			finally
			{
				if (stream2 != null && text != null)
				{
					stream2.Close();
					stream2.Dispose();
				}
			}
			if (text != null)
			{
				if (LastModified.IsDaylightSavingTime())
				{
					DateTime lastWriteTime = LastModified + new TimeSpan(1, 0, 0);
					File.SetLastWriteTime(text, lastWriteTime);
				}
				else
				{
					File.SetLastWriteTime(text, LastModified);
				}
			}
		}
		finally
		{
			if (stream != null && stream != memoryStream)
			{
				stream.Close();
				stream.Dispose();
			}
		}
	}

	internal void WriteCentralDirectoryEntry(Stream s)
	{
		byte[] array = new byte[4096];
		int num = 0;
		array[num++] = 80;
		array[num++] = 75;
		array[num++] = 1;
		array[num++] = 2;
		array[num++] = Header[4];
		array[num++] = Header[5];
		int num2 = 0;
		for (num2 = 0; num2 < 26; num2++)
		{
			array[num + num2] = Header[4 + num2];
		}
		num += num2;
		array[num++] = 0;
		array[num++] = 0;
		array[num++] = 0;
		array[num++] = 0;
		array[num++] = 1;
		array[num++] = 0;
		array[num++] = 32;
		array[num++] = 0;
		array[num++] = 182;
		array[num++] = 129;
		array[num++] = (byte)((uint)_RelativeOffsetOfHeader & 0xFFu);
		array[num++] = (byte)((_RelativeOffsetOfHeader & 0xFF00) >> 8);
		array[num++] = (byte)((_RelativeOffsetOfHeader & 0xFF0000) >> 16);
		array[num++] = (byte)((_RelativeOffsetOfHeader & 0xFF000000u) >> 24);
		if (_Debug)
		{
			Console.WriteLine("\ninserting filename into CDS: (length= {0})", Header.Length - 30);
		}
		for (num2 = 0; num2 < Header.Length - 30; num2++)
		{
			array[num + num2] = Header[30 + num2];
			if (_Debug)
			{
				Console.Write(" {0:X2}", array[num + num2]);
			}
		}
		if (_Debug)
		{
			Console.WriteLine();
		}
		num += num2;
		s.Write(array, 0, num);
	}

	private void WriteHeader(Stream s, byte[] bytes)
	{
		int num = 0;
		bytes[num++] = 80;
		bytes[num++] = 75;
		bytes[num++] = 3;
		bytes[num++] = 4;
		short num2 = 20;
		bytes[num++] = (byte)((uint)num2 & 0xFFu);
		bytes[num++] = (byte)((num2 & 0xFF00) >> 8);
		short num3 = 0;
		bytes[num++] = (byte)((uint)num3 & 0xFFu);
		bytes[num++] = (byte)((num3 & 0xFF00) >> 8);
		short num4 = 8;
		bytes[num++] = (byte)((uint)num4 & 0xFFu);
		bytes[num++] = (byte)((num4 & 0xFF00) >> 8);
		bytes[num++] = (byte)((uint)_LastModDateTime & 0xFFu);
		bytes[num++] = (byte)((_LastModDateTime & 0xFF00) >> 8);
		bytes[num++] = (byte)((_LastModDateTime & 0xFF0000) >> 16);
		bytes[num++] = (byte)((_LastModDateTime & 0xFF000000u) >> 24);
		CRC32 cRC = new CRC32();
		uint num5 = 0u;
		using (Stream input = File.OpenRead(FileName))
		{
			num5 = cRC.GetCrc32AndCopy(input, CompressedStream);
		}
		CompressedStream.Close();
		bytes[num++] = (byte)(num5 & 0xFFu);
		bytes[num++] = (byte)((num5 & 0xFF00) >> 8);
		bytes[num++] = (byte)((num5 & 0xFF0000) >> 16);
		bytes[num++] = (byte)((num5 & 0xFF000000u) >> 24);
		int num6 = (int)_UnderlyingMemoryStream.Length;
		uint num7 = (uint)num6;
		bytes[num++] = (byte)(num7 & 0xFFu);
		bytes[num++] = (byte)((num7 & 0xFF00) >> 8);
		bytes[num++] = (byte)((num7 & 0xFF0000) >> 16);
		bytes[num++] = (byte)((num7 & 0xFF000000u) >> 24);
		if (_Debug)
		{
			Console.WriteLine("Uncompressed Size: {0}", cRC.TotalBytesRead);
		}
		bytes[num++] = (byte)((uint)cRC.TotalBytesRead & 0xFFu);
		bytes[num++] = (byte)((cRC.TotalBytesRead & 0xFF00) >> 8);
		bytes[num++] = (byte)((cRC.TotalBytesRead & 0xFF0000) >> 16);
		bytes[num++] = (byte)((cRC.TotalBytesRead & 0xFF000000u) >> 24);
		short num8 = (short)FileName.Length;
		if (TrimVolumeFromFullyQualifiedPaths && FileName[1] == ':' && FileName[2] == '\\')
		{
			num8 -= 3;
		}
		bytes[num++] = (byte)((uint)num8 & 0xFFu);
		bytes[num++] = (byte)((num8 & 0xFF00) >> 8);
		short num9 = 0;
		bytes[num++] = (byte)((uint)num9 & 0xFFu);
		bytes[num++] = (byte)((num9 & 0xFF00) >> 8);
		char[] array = ((TrimVolumeFromFullyQualifiedPaths && FileName[1] == ':' && FileName[2] == '\\') ? FileName.Substring(3).ToCharArray() : FileName.ToCharArray());
		int num10 = 0;
		if (_Debug)
		{
			Console.WriteLine("local header: writing filename, {0} chars", array.Length);
			Console.WriteLine("starting offset={0}", num);
		}
		for (num10 = 0; num10 < array.Length && num + num10 < bytes.Length; num10++)
		{
			bytes[num + num10] = BitConverter.GetBytes(array[num10])[0];
			if (_Debug)
			{
				Console.Write(" {0:X2}", bytes[num + num10]);
			}
		}
		if (_Debug)
		{
			Console.WriteLine();
		}
		num += num10;
		_RelativeOffsetOfHeader = (int)s.Length;
		if (_Debug)
		{
			Console.WriteLine("\nAll header data:");
			for (num10 = 0; num10 < num; num10++)
			{
				Console.Write(" {0:X2}", bytes[num10]);
			}
			Console.WriteLine();
		}
		s.Write(bytes, 0, num);
		_header = new byte[num];
		if (_Debug)
		{
			Console.WriteLine("preserving header of {0} bytes", _header.Length);
		}
		for (num10 = 0; num10 < num; num10++)
		{
			_header[num10] = bytes[num10];
		}
	}

	internal void Write(Stream s)
	{
		byte[] array = new byte[4096];
		WriteHeader(s, array);
		_UnderlyingMemoryStream.Position = 0L;
		if (_Debug)
		{
			Console.WriteLine("{0}: writing compressed data to zipfile...", FileName);
			Console.WriteLine("{0}: total data length: {1}", FileName, _UnderlyingMemoryStream.Length);
		}
		int num;
		while ((num = _UnderlyingMemoryStream.Read(array, 0, array.Length)) != 0)
		{
			if (_Debug)
			{
				Console.WriteLine("{0}: transferring {1} bytes...", FileName, num);
				for (int i = 0; i < num; i += 2)
				{
					if (i > 0 && i % 40 == 0)
					{
						Console.WriteLine();
					}
					Console.Write(" {0:X2}", array[i]);
					if (i + 1 < num)
					{
						Console.Write("{0:X2}", array[i + 1]);
					}
				}
				Console.WriteLine("\n");
			}
			s.Write(array, 0, num);
		}
		_UnderlyingMemoryStream.Close();
		_UnderlyingMemoryStream = null;
	}
}
