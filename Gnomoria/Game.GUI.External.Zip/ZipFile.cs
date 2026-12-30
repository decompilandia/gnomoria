using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;

namespace Game.GUI.External.Zip;

internal class ZipFile : IEnumerable<ZipEntry>, IEnumerable, IDisposable
{
	private string _name;

	private bool _TrimVolumeFromFullyQualifiedPaths = true;

	private Stream _readstream;

	private FileStream _writestream;

	private bool _Debug = false;

	private bool _disposed = false;

	private List<ZipEntry> _entries = null;

	private List<ZipDirEntry> _direntries = null;

	public string Name => _name;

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

	private Stream ReadStream
	{
		get
		{
			if (_readstream == null)
			{
				_readstream = File.OpenRead(_name);
			}
			return _readstream;
		}
	}

	private FileStream WriteStream
	{
		get
		{
			if (_writestream == null)
			{
				_writestream = new FileStream(_name, FileMode.CreateNew);
			}
			return _writestream;
		}
	}

	public ZipEntry this[string filename]
	{
		get
		{
			foreach (ZipEntry entry in _entries)
			{
				if (entry.FileName == filename)
				{
					return entry;
				}
			}
			return null;
		}
	}

	private ZipFile()
	{
	}

	public ZipFile(string NewZipFileName)
	{
		_name = NewZipFileName;
		if (File.Exists(_name))
		{
			throw new Exception($"That file ({NewZipFileName}) already exists.");
		}
		_entries = new List<ZipEntry>();
	}

	public void AddItem(string FileOrDirectoryName)
	{
		AddItem(FileOrDirectoryName, WantVerbose: false);
	}

	public void AddItem(string FileOrDirectoryName, bool WantVerbose)
	{
		if (File.Exists(FileOrDirectoryName))
		{
			AddFile(FileOrDirectoryName, WantVerbose);
			return;
		}
		if (Directory.Exists(FileOrDirectoryName))
		{
			AddDirectory(FileOrDirectoryName, WantVerbose);
			return;
		}
		throw new Exception($"That file or directory ({FileOrDirectoryName}) does not exist!");
	}

	public void AddFile(string FileName)
	{
		AddFile(FileName, WantVerbose: false);
	}

	public void AddFile(string FileName, bool WantVerbose)
	{
		ZipEntry zipEntry = ZipEntry.Create(FileName);
		zipEntry.TrimVolumeFromFullyQualifiedPaths = TrimVolumeFromFullyQualifiedPaths;
		if (WantVerbose)
		{
			Console.WriteLine("adding {0}...", FileName);
		}
		zipEntry.Write(WriteStream);
		_entries.Add(zipEntry);
	}

	public void AddDirectory(string DirectoryName)
	{
		AddDirectory(DirectoryName, WantVerbose: false);
	}

	public void AddDirectory(string DirectoryName, bool WantVerbose)
	{
		string[] files = Directory.GetFiles(DirectoryName);
		string[] array = files;
		foreach (string text in array)
		{
			if (WantVerbose)
			{
				Console.WriteLine("adding {0}...", text);
			}
			AddFile(text);
		}
	}

	public void Save()
	{
		WriteCentralDirectoryStructure();
		WriteStream.Close();
		_writestream = null;
	}

	private void WriteCentralDirectoryStructure()
	{
		long length = WriteStream.Length;
		foreach (ZipEntry entry in _entries)
		{
			entry.WriteCentralDirectoryEntry(WriteStream);
		}
		long length2 = WriteStream.Length;
		WriteCentralDirectoryFooter(length, length2);
	}

	private void WriteCentralDirectoryFooter(long StartOfCentralDirectory, long EndOfCentralDirectory)
	{
		byte[] array = new byte[1024];
		int count = 0;
		uint num = 101010256u;
		array[count++] = (byte)(num & 0xFFu);
		array[count++] = (byte)((num & 0xFF00) >> 8);
		array[count++] = (byte)((num & 0xFF0000) >> 16);
		array[count++] = (byte)((num & 0xFF000000u) >> 24);
		array[count++] = 0;
		array[count++] = 0;
		array[count++] = 0;
		array[count++] = 0;
		array[count++] = (byte)((uint)_entries.Count & 0xFFu);
		array[count++] = (byte)((_entries.Count & 0xFF00) >> 8);
		array[count++] = (byte)((uint)_entries.Count & 0xFFu);
		array[count++] = (byte)((_entries.Count & 0xFF00) >> 8);
		int num2 = (int)(EndOfCentralDirectory - StartOfCentralDirectory);
		array[count++] = (byte)((uint)num2 & 0xFFu);
		array[count++] = (byte)((num2 & 0xFF00) >> 8);
		array[count++] = (byte)((num2 & 0xFF0000) >> 16);
		array[count++] = (byte)((num2 & 0xFF000000u) >> 24);
		int num3 = (int)StartOfCentralDirectory;
		array[count++] = (byte)((uint)num3 & 0xFFu);
		array[count++] = (byte)((num3 & 0xFF00) >> 8);
		array[count++] = (byte)((num3 & 0xFF0000) >> 16);
		array[count++] = (byte)((num3 & 0xFF000000u) >> 24);
		array[count++] = 0;
		array[count++] = 0;
		WriteStream.Write(array, 0, count);
	}

	internal static ZipFile Read(string zipfilename)
	{
		return Read(zipfilename, TurnOnDebug: false);
	}

	internal static ZipFile Read(string zipfilename, bool TurnOnDebug)
	{
		ZipFile zipFile = new ZipFile();
		zipFile._Debug = TurnOnDebug;
		zipFile._name = zipfilename;
		zipFile._entries = new List<ZipEntry>();
		ZipEntry zipEntry;
		while ((zipEntry = ZipEntry.Read(zipFile.ReadStream, zipFile._Debug)) != null)
		{
			if (zipFile._Debug)
			{
				Console.WriteLine("  ZipFile::Read(): ZipEntry: {0}", zipEntry.FileName);
			}
			zipFile._entries.Add(zipEntry);
		}
		zipFile._direntries = new List<ZipDirEntry>();
		ZipDirEntry zipDirEntry;
		while ((zipDirEntry = ZipDirEntry.Read(zipFile.ReadStream, zipFile._Debug)) != null)
		{
			if (zipFile._Debug)
			{
				Console.WriteLine("  ZipFile::Read(): ZipDirEntry: {0}", zipDirEntry.FileName);
			}
			zipFile._direntries.Add(zipDirEntry);
		}
		return zipFile;
	}

	public IEnumerator<ZipEntry> GetEnumerator()
	{
		foreach (ZipEntry entry in _entries)
		{
			yield return entry;
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void ExtractAll(string path)
	{
		ExtractAll(path, WantVerbose: false);
	}

	public void ExtractAll(string path, bool WantVerbose)
	{
		bool flag = WantVerbose;
		foreach (ZipEntry entry in _entries)
		{
			if (flag)
			{
				Console.WriteLine("\n{1,-22} {2,-6} {3,4}   {4,-8}  {0}", "Name", "Modified", "Size", "Ratio", "Packed");
				Console.WriteLine(new string('-', 72));
				flag = false;
			}
			if (WantVerbose)
			{
				Console.WriteLine("{1,-22} {2,-6} {3,4:F0}%   {4,-8} {0}", entry.FileName, entry.LastModified.ToString("yyyy-MM-dd HH:mm:ss"), entry.UncompressedSize, entry.CompressionRatio, entry.CompressedSize);
			}
			entry.Extract(path);
		}
	}

	public void Extract(string filename)
	{
		this[filename].Extract();
	}

	public void Extract(string filename, Stream s)
	{
		this[filename].Extract(s);
	}

	~ZipFile()
	{
		Dispose(disposeManagedResources: false);
	}

	public void Dispose()
	{
		Dispose(disposeManagedResources: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposeManagedResources)
	{
		if (_disposed)
		{
			return;
		}
		if (disposeManagedResources)
		{
			if (_readstream != null)
			{
				_readstream.Dispose();
				_readstream = null;
			}
			if (_writestream != null)
			{
				_writestream.Dispose();
				_writestream = null;
			}
		}
		_disposed = true;
	}
}
