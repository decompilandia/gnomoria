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
	// copiamos Content/ para FilesDir. O nucleo (sem Audio, <1MB) e extraido
	// antes do jogo iniciar; Audio (166MB) e extraido em background para nao
	// atrasar o primeiro frame.
	internal static class ContentExtractor
	{
		private const string Tag = "Gnomoria";

		private const string Version = "2";

		private const string ContentAsset = "Content";

		private const string AudioEntry = "Audio";

		private const string LegacyMarker = "content.version";

		private const string CoreMarker = "content.core.version";

		private const string AudioMarker = "content.audio.version";

		private static readonly string[] RequiredCoreFiles = { "UI/Default.skin", "Sprites/default.png" };

		public static void PrepareCore(Context context, Action<int, int, string> progress)
		{
			string filesDir = context.FilesDir.AbsolutePath;
			string contentDir = Path.Combine(filesDir, "Content");
			string coreMarker = Path.Combine(filesDir, CoreMarker);
			string audioMarker = Path.Combine(filesDir, AudioMarker);
			string legacyMarker = Path.Combine(filesDir, LegacyMarker);
			if (MarkerMatches(legacyMarker, "1"))
			{
				// Instalacao antiga extraiu tudo (inclusive Audio) antes de gravar
				// o marcador; migra para os marcadores novos sem recopiar.
				WriteMarker(coreMarker, Version);
				WriteMarker(audioMarker, Version);
			}
			if (!MarkerMatches(coreMarker, Version) || !CoreFilesExist(contentDir))
			{
				Log.Info(Tag, "[content] extraindo nucleo para " + contentDir);
				Directory.CreateDirectory(contentDir);
				int total = CountFiles(context.Assets, ContentAsset);
				int done = 0;
				CopyTree(context.Assets, ContentAsset, contentDir, skipAudioAtRoot: true, progress, ref done, total);
				ValidateCore(contentDir);
				WriteMarker(coreMarker, Version);
				Log.Info(Tag, "[content] nucleo extraido: " + done + "/" + total + " arquivos");
			}
			else
			{
				Log.Info(Tag, "[content] nucleo ja extraido");
			}
			GamePaths.ContentRoot = contentDir;
			GamePaths.SaveRoot = Path.Combine(filesDir, "Gnomoria") + "/";
			Directory.CreateDirectory(GamePaths.SaveRoot);
			try
			{
				Java.IO.File external = context.GetExternalFilesDir(null);
				if (external != null)
				{
					string externalRoot = Path.Combine(external.AbsolutePath, "Gnomoria");
					Directory.CreateDirectory(externalRoot);
					GamePaths.ExternalLogRoot = externalRoot + "/";
					Log.Info(Tag, "[content] external log root=" + GamePaths.ExternalLogRoot);
				}
			}
			catch (Exception ex)
			{
				Log.Warn(Tag, "[content] external dir unavailable: " + ex.Message);
			}
			Log.Info(Tag, "[content] root=" + GamePaths.ContentRoot + " save=" + GamePaths.SaveRoot);
		}

		public static void ExtractAudio(Context context, Action<int, int, string> progress)
		{
			string filesDir = context.FilesDir.AbsolutePath;
			string contentDir = Path.Combine(filesDir, "Content");
			string audioMarker = Path.Combine(filesDir, AudioMarker);
			if (MarkerMatches(audioMarker, Version))
			{
				Log.Info(Tag, "[content] audio ja extraido");
				return;
			}
			string audioAsset = ContentAsset + "/" + AudioEntry;
			string audioDest = Path.Combine(contentDir, AudioEntry);
			Log.Info(Tag, "[content] extraindo audio para " + audioDest);
			Directory.CreateDirectory(audioDest);
			int total = CountFiles(context.Assets, audioAsset);
			int done = 0;
			CopyTree(context.Assets, audioAsset, audioDest, skipAudioAtRoot: false, progress, ref done, total);
			WriteMarker(audioMarker, Version);
			Log.Info(Tag, "[content] audio extraido: " + done + "/" + total + " arquivos");
		}

		private static int CountFiles(AssetManager assets, string assetDir)
		{
			int total = 0;
			CountFilesRec(assets, assetDir, assetDir == ContentAsset, ref total);
			return total;
		}

		private static void CountFilesRec(AssetManager assets, string assetDir, bool skipAudioAtRoot, ref int total)
		{
			string[] entries = assets.List(assetDir);
			if (entries == null)
			{
				return;
			}
			foreach (string entry in entries)
			{
				if (skipAudioAtRoot && entry == AudioEntry)
				{
					continue;
				}
				string assetPath = assetDir + "/" + entry;
				string[] children = assets.List(assetPath);
				if (children != null && children.Length > 0)
				{
					CountFilesRec(assets, assetPath, skipAudioAtRoot: false, ref total);
				}
				else
				{
					total++;
				}
			}
		}

		private static void CopyTree(AssetManager assets, string assetDir, string destDir, bool skipAudioAtRoot, Action<int, int, string> progress, ref int done, int total)
		{
			string[] entries = assets.List(assetDir);
			if (entries == null)
			{
				return;
			}
			foreach (string entry in entries)
			{
				if (skipAudioAtRoot && entry == AudioEntry)
				{
					continue;
				}
				string assetPath = assetDir + "/" + entry;
				string destPath = Path.Combine(destDir, entry);
				string[] children = assets.List(assetPath);
				if (children != null && children.Length > 0)
				{
					Directory.CreateDirectory(destPath);
					CopyTree(assets, assetPath, destPath, skipAudioAtRoot: false, progress, ref done, total);
				}
				else
				{
					CopyFile(assets, assetPath, destPath);
					done++;
					string relative = assetPath.StartsWith(ContentAsset + "/") ? assetPath.Substring(ContentAsset.Length + 1) : assetPath;
					progress?.Invoke(done, total, relative);
					if (done % 25 == 0 || done == total)
					{
						Log.Info(Tag, "[content] " + done + "/" + total + " " + relative);
					}
				}
			}
		}

		private static void CopyFile(AssetManager assets, string assetPath, string destPath)
		{
			string tmpPath = destPath + ".part";
			try
			{
				using (Stream input = assets.Open(assetPath))
				using (FileStream output = new FileStream(tmpPath, FileMode.Create, FileAccess.Write, FileShare.None, 65536))
				{
					input.CopyTo(output, 65536);
					output.Flush();
				}
				if (File.Exists(destPath))
				{
					File.Delete(destPath);
				}
				File.Move(tmpPath, destPath);
			}
			catch (Exception ex)
			{
				try
				{
					if (File.Exists(tmpPath))
					{
						File.Delete(tmpPath);
					}
				}
				catch
				{
				}
				throw new IOException("falha ao extrair asset '" + assetPath + "': " + ex.Message, ex);
			}
		}

		private static bool CoreFilesExist(string contentDir)
		{
			foreach (string required in RequiredCoreFiles)
			{
				string path = Path.Combine(contentDir, required.Replace('/', Path.DirectorySeparatorChar));
				if (!File.Exists(path) || new FileInfo(path).Length == 0)
				{
					return false;
				}
			}
			return true;
		}

		private static void ValidateCore(string contentDir)
		{
			foreach (string required in RequiredCoreFiles)
			{
				string path = Path.Combine(contentDir, required.Replace('/', Path.DirectorySeparatorChar));
				if (!File.Exists(path) || new FileInfo(path).Length == 0)
				{
					throw new FileNotFoundException("arquivo obrigatorio ausente apos extracao: " + required, path);
				}
			}
		}

		private static bool MarkerMatches(string path, string value)
		{
			try
			{
				return File.Exists(path) && File.ReadAllText(path).Trim() == value;
			}
			catch
			{
				return false;
			}
		}

		private static void WriteMarker(string path, string value)
		{
			string tmpPath = path + ".tmp";
			File.WriteAllText(tmpPath, value);
			if (File.Exists(path))
			{
				File.Delete(path);
			}
			File.Move(tmpPath, path);
		}
	}
}
