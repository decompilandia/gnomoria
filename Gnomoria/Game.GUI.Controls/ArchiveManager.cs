using System;
using System.Collections.Generic;
using System.IO;
using Game.GUI.External.Zip;
using Microsoft.Xna.Framework.Content;

namespace Game.GUI.Controls;

public class ArchiveManager : ContentManager
{
	private string archivePath = null;

	private ZipFile archive = null;

	private bool useArchive = false;

	public virtual string ArchivePath => archivePath;

	public bool UseArchive
	{
		get
		{
			return useArchive;
		}
		set
		{
			useArchive = value;
		}
	}

	public ArchiveManager(IServiceProvider serviceProvider)
		: this(serviceProvider, null)
	{
	}

	public ArchiveManager(IServiceProvider serviceProvider, string archive)
		: base(serviceProvider)
	{
		if (archive != null)
		{
			this.archive = ZipFile.Read(archive);
			archivePath = archive;
			useArchive = true;
		}
	}

	protected override Stream OpenStream(string assetName)
	{
		if (useArchive && archive != null)
		{
			assetName = assetName.Replace("\\", "/");
			if (assetName.StartsWith("/"))
			{
				assetName = assetName.Remove(0, 1);
			}
			string text = (assetName + ".xnb").ToLower();
			foreach (ZipEntry item in archive)
			{
				ZipDirEntry zipDirEntry = new ZipDirEntry(item);
				string text2 = item.FileName.ToLower();
				if (text2 == text)
				{
					return item.GetStream();
				}
			}
			throw new Exception("Cannot find asset \"" + assetName + "\" in the archive.");
		}
		return base.OpenStream(assetName);
	}

	public string[] GetAssetNames()
	{
		if (useArchive && archive != null)
		{
			List<string> list = new List<string>();
			foreach (ZipEntry item in archive)
			{
				string fileName = item.FileName;
				if (fileName.EndsWith(".xnb"))
				{
					fileName = fileName.Remove(fileName.Length - 4, 4);
					list.Add(fileName);
				}
			}
			return list.ToArray();
		}
		return null;
	}

	public string[] GetAssetNames(string path)
	{
		if (useArchive && archive != null)
		{
			if (path != null && path != "" && path != "\\" && path != "/")
			{
				List<string> list = new List<string>();
				foreach (ZipEntry item in archive)
				{
					string text = item.FileName;
					if (text.EndsWith(".xnb"))
					{
						text = text.Remove(text.Length - 4, 4);
					}
					string[] array = text.Split('/');
					string text2 = "";
					for (int i = 0; i < array.Length - 1; i++)
					{
						text2 = text2 + array[i] + '/';
					}
					path = path.Replace("\\", "/");
					if (path.StartsWith("/"))
					{
						path = path.Remove(0, 1);
					}
					if (!path.EndsWith("/"))
					{
						path += '/';
					}
					if (text2.ToLower() == path.ToLower() && !text.EndsWith("/"))
					{
						list.Add(text);
					}
				}
				return list.ToArray();
			}
			return GetAssetNames();
		}
		return null;
	}

	public Stream GetFileStream(string filename)
	{
		if (useArchive && archive != null)
		{
			filename = filename.Replace("\\", "/").ToLower();
			if (filename.StartsWith("/"))
			{
				filename = filename.Remove(0, 1);
			}
			foreach (ZipEntry item in archive)
			{
				string text = item.FileName.ToLower();
				if (text.Equals(filename))
				{
					return item.GetStream();
				}
			}
			throw new Exception("Cannot find file \"" + filename + "\" in the archive.");
		}
		return null;
	}

	public string[] GetDirectories(string path)
	{
		if (useArchive && archive != null)
		{
			if (path != null && path != "" && path != "\\" && path != "/")
			{
				List<string> list = new List<string>();
				path = path.Replace("\\", "/");
				if (path.StartsWith("/"))
				{
					path = path.Remove(0, 1);
				}
				if (!path.EndsWith("/"))
				{
					path += '/';
				}
				foreach (ZipEntry item2 in archive)
				{
					string fileName = item2.FileName;
					if (fileName.ToLower().StartsWith(path.ToLower()))
					{
						int num = fileName.IndexOf("/", path.Length);
						string item = fileName.Substring(path.Length, num - path.Length) + Path.DirectorySeparatorChar;
						if (!list.Contains(item))
						{
							list.Add(item);
						}
					}
				}
				return list.ToArray();
			}
			return GetAssetNames();
		}
		if (Directory.Exists(path))
		{
			string[] directories = Directory.GetDirectories(path);
			for (int num = 0; num < directories.Length; num++)
			{
				string[] array = directories[num].Split(Path.DirectorySeparatorChar);
				directories[num] = array[array.Length - 1] + Path.DirectorySeparatorChar;
			}
			return directories;
		}
		return null;
	}
}
