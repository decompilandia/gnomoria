using System.IO;

namespace Game.GUI.External.Zip;

internal class CRC32
{
	private const int BUFFER_SIZE = 8192;

	private uint[] crc32Table;

	private int _TotalBytesRead = 0;

	public int TotalBytesRead => _TotalBytesRead;

	public uint GetCrc32(Stream input)
	{
		return GetCrc32AndCopy(input, null);
	}

	public uint GetCrc32AndCopy(Stream input, Stream output)
	{
		uint num = uint.MaxValue;
		byte[] array = new byte[8192];
		int count = 8192;
		_TotalBytesRead = 0;
		int num2 = input.Read(array, 0, count);
		output?.Write(array, 0, num2);
		_TotalBytesRead += num2;
		while (num2 > 0)
		{
			for (int i = 0; i < num2; i++)
			{
				num = (num >> 8) ^ crc32Table[array[i] ^ (num & 0xFF)];
			}
			num2 = input.Read(array, 0, count);
			output?.Write(array, 0, num2);
			_TotalBytesRead += num2;
		}
		return ~num;
	}

	public CRC32()
	{
		uint num = 3988292384u;
		crc32Table = new uint[256];
		for (uint num2 = 0u; num2 < 256; num2++)
		{
			uint num3 = num2;
			for (uint num4 = 8u; num4 != 0; num4--)
			{
				num3 = (((num3 & 1) != 1) ? (num3 >> 1) : ((num3 >> 1) ^ num));
			}
			crc32Table[num2] = num3;
		}
	}
}
