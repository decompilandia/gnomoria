using System;
using System.IO;

namespace Game.GUI.External.Zip;

internal class Shared
{
	protected internal static string StringFromBuffer(byte[] buf, int start, int maxlength)
	{
		char[] array = new char[maxlength];
		int i;
		for (i = 0; i < maxlength && i < buf.Length && buf[i] != 0; i++)
		{
			array[i] = (char)buf[i];
		}
		return new string(array, 0, i);
	}

	protected internal static int ReadSignature(Stream s)
	{
		int num = 0;
		byte[] array = new byte[4];
		num = s.Read(array, 0, array.Length);
		if (num != array.Length)
		{
			throw new Exception("Could not read signature - no data!");
		}
		return ((array[3] * 256 + array[2]) * 256 + array[1]) * 256 + array[0];
	}

	protected internal static long FindSignature(Stream s, int SignatureToFind)
	{
		long position = s.Position;
		int num = 1024;
		byte[] array = new byte[4]
		{
			(byte)(SignatureToFind >> 24),
			(byte)((SignatureToFind & 0xFF0000) >> 16),
			(byte)((SignatureToFind & 0xFF00) >> 8),
			(byte)((uint)SignatureToFind & 0xFFu)
		};
		byte[] array2 = new byte[num];
		int num2 = 0;
		bool flag = false;
		while (true)
		{
			num2 = s.Read(array2, 0, array2.Length);
			if (num2 == 0)
			{
				break;
			}
			for (int i = 0; i < num2; i++)
			{
				if (array2[i] == array[3])
				{
					s.Seek(i - num2, SeekOrigin.Current);
					int num3 = ReadSignature(s);
					flag = num3 == SignatureToFind;
					if (!flag)
					{
						s.Seek(-3L, SeekOrigin.Current);
					}
					break;
				}
			}
			if (flag)
			{
				break;
			}
			bool flag2 = true;
		}
		if (!flag)
		{
			s.Seek(position, SeekOrigin.Begin);
			return -1L;
		}
		return s.Position - position - 4;
	}

	protected internal static DateTime PackedToDateTime(int packedDateTime)
	{
		short num = (short)(packedDateTime & 0xFFFF);
		short num2 = (short)((packedDateTime & 0xFFFF0000u) >> 16);
		int num3 = 1980 + ((num2 & 0xFE00) >> 9);
		int num4 = (num2 & 0x1E0) >> 5;
		int num5 = num2 & 0x1F;
		int num6 = (num & 0xF800) >> 11;
		int num7 = (num & 0x7E0) >> 5;
		int num8 = num & 0x1F;
		DateTime result = DateTime.Now;
		try
		{
			result = new DateTime(num3, num4, num5, num6, num7, num8, 0);
		}
		catch
		{
			Console.Write("\nInvalid date/time?:\nyear: {0} ", num3);
			Console.Write("month: {0} ", num4);
			Console.WriteLine("day: {0} ", num5);
			Console.WriteLine("HH:MM:SS= {0}:{1}:{2}", num6, num7, num8);
		}
		return result;
	}

	protected internal static int DateTimeToPacked(DateTime time)
	{
		ushort num = (ushort)(((uint)time.Day & 0x1Fu) | ((uint)(time.Month << 5) & 0x1E0u) | ((uint)(time.Year - 1980 << 9) & 0xFE00u));
		ushort num2 = (ushort)(((uint)time.Second & 0x1Fu) | ((uint)(time.Minute << 5) & 0x7E0u) | ((uint)(time.Hour << 11) & 0xF800u));
		return (num << 16) | num2;
	}
}
