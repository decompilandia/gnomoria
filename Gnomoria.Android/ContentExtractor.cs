using System;
using System.IO;
using Android.Content;
using Android.Content.Res;
using Android.Util;
using Game;

namespace Gnomoria.Android
{
	// XNB e carregado direto dos assets pelo ContentManager do MonoGame;
	// arquivos crus (audio, sprites, skin) o jogo abre via System.IO, entao
	// copiamos Content/ para FilesDir na primeira execucao.
	internal static class ContentExtractor
	{
		private const string Tag = "Gnomoria";

		private const string Version = "1";

		public static void Prepare(Context context)
		{
			string filesDir = context.FilesDir.AbsolutePath;
			string contentDir = Path.Combine(filesDir, "Content");
			string marker = Path.Combine(filesDir, "content.version");
			if (!File.Exists(marker) || File.ReadAllText(marker).Trim() != Version)
			{
				Log.Info(Tag, "[content] extracting assets to " + contentDir);
				CopyDirectory(context.Assets, "Content", contentDir);
				File.WriteAllText(marker, Version);
				Log.Info(Tag, "[content] extraction done");
			}
			GamePaths.ContentRoot = contentDir;
			GamePaths.SaveRoot = Path.Combine(filesDir, "Gnomoria") + "/";
			Log.Info(Tag, "[content] root=" + GamePaths.ContentRoot + " save=" + GamePaths.SaveRoot);
		}

		private static void CopyDirectory(AssetManager assets, string assetDir, string destDir)
		{
			Directory.CreateDirectory(destDir);
			string[] entries = assets.List(assetDir);
			if (entries == null)
			{
				return;
			}
			foreach (string entry in entries)
			{
				string assetPath = assetDir + "/" + entry;
				string destPath = Path.Combine(destDir, entry);
				string[] children = assets.List(assetPath);
				if (children != null && children.Length > 0)
				{
					CopyDirectory(assets, assetPath, destPath);
				}
				else
				{
					using Stream input = assets.Open(assetPath);
					using FileStream output = File.Create(destPath);
					input.CopyTo(output);
				}
			}
		}
	}
}
