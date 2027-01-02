using System;
using System.Collections.Generic;
using System.Threading;
using GameLibrary;
using IrrKlang;
using Microsoft.Xna.Framework;

namespace Game;

public class AudioManager
{
	protected ISoundEngine mAudioEngine;

	protected ISound mCurrentSong;

	protected string mCurrentSongName;

	private Dictionary<string, SFXEventDef> mSFXEventDefs;

	private float mMusicVolume;

	private float mSFXVolume;

	private uint mMusicStyle;

	private List<Music> mSongStack;

	private Dictionary<string, List<ISound>> mSFXs;

	private readonly HashSet<string> mSFXWarnings = new HashSet<string>();

	private float mFadeTimer;

	private float mFadeTime;

	private bool mFadeOut;

	private const int AudioBootstrapTimeoutMs = 4000;

	private readonly object mAudioLock = new object();

	// 0 = inicializando em background, 1 = pronto, 2 = desativado.
	private volatile int mAudioState;

	private long mAudioBootstrapStart;

	private string mPendingSongName;

	private float mPendingSongFadeIn;

	public float MusicVolume
	{
		get
		{
			return mMusicVolume;
		}
		set
		{
			SetMusicVolume(value);
		}
	}

	public float SFXVolume
	{
		get
		{
			return mSFXVolume;
		}
		set
		{
			SetSFXVolume(value);
		}
	}

	public uint MusicStyle
	{
		get
		{
			return mMusicStyle;
		}
		set
		{
			SetMusicStyle(value);
		}
	}

	public AudioManager()
	{
		mMusicVolume = 1f;
		mSFXVolume = 1f;
		mSongStack = new List<Music>();
		mSFXs = new Dictionary<string, List<ISound>>();
		mFadeTimer = 0f;
		mFadeTime = 0f;
		mFadeOut = false;
		mAudioState = 2;
		mAudioEngine = null;
		if (Environment.GetEnvironmentVariable("GNOMORIA_NO_AUDIO") == "1")
		{
			Console.WriteLine("[audio] disabled via GNOMORIA_NO_AUDIO");
		}
		else if (OperatingSystem.IsAndroid())
		{
			StartAudioBootstrap();
		}
		else
		{
			try
			{
				mAudioEngine = new ISoundEngine(0);
				mAudioState = 1;
				Console.WriteLine($"Audio Engine Driver: {mAudioEngine.Name}");
			}
			catch (Exception ex)
			{
				mAudioEngine = null;
				Console.WriteLine($"[audio] init failed: {ex.GetType().Name}: {ex.Message}");
			}
		}
		mCurrentSong = null;
		mCurrentSongName = null;
	}

	private void StartAudioBootstrap()
	{
		ISoundEngine engine;
		try
		{
			engine = new ISoundEngine(0);
		}
		catch (Exception ex)
		{
			Console.WriteLine($"[audio] init failed: {ex.GetType().Name}: {ex.Message}");
			return;
		}
		mAudioEngine = engine;
		mAudioState = 0;
		mAudioBootstrapStart = Environment.TickCount64;
		Console.WriteLine($"[audio] Android: bootstrap em background (timeout {AudioBootstrapTimeoutMs}ms)");
		Thread thread = new Thread((ThreadStart)delegate
		{
			AudioBootstrapWorker(engine);
		});
		thread.IsBackground = true;
		thread.Name = "AudioBootstrap";
		thread.Start();
	}

	private void AudioBootstrapWorker(ISoundEngine engine)
	{
		bool ok = false;
		try
		{
			Console.WriteLine("[audio] bootstrap: warmup OpenAL (WAV + stream)...");
			ok = engine.Warmup();
			Console.WriteLine("[audio] bootstrap: warmup " + (ok ? "ok" : "falhou"));
		}
		catch (Exception ex)
		{
			Console.WriteLine($"[audio] bootstrap failed: {ex.GetType().Name}: {ex.Message}");
		}
		lock (mAudioLock)
		{
			if (mAudioState != 0)
			{
				// Watchdog ja desativou; nao ressuscita o audio.
				return;
			}
			if (ok)
			{
				mAudioState = 1;
			}
			else
			{
				mAudioState = 2;
				mAudioEngine = null;
			}
		}
		Console.WriteLine(ok ? "[audio] pronto" : "[audio] desativado (warmup falhou)");
	}

	private void CheckAudioBootstrapTimeout()
	{
		if (mAudioState != 0)
		{
			return;
		}
		long elapsed = Environment.TickCount64 - mAudioBootstrapStart;
		if (elapsed < AudioBootstrapTimeoutMs)
		{
			return;
		}
		lock (mAudioLock)
		{
			if (mAudioState != 0)
			{
				return;
			}
			mAudioState = 2;
			mAudioEngine = null;
		}
		Console.WriteLine($"[audio] bootstrap timeout ({elapsed}ms); audio desativado");
		GameDiagnostics.ReportStage("audio: timeout, desativado");
	}

	private void UpdatePendingSong()
	{
		if (mAudioState != 1)
		{
			return;
		}
		string songName = null;
		float fadeIn = 0f;
		lock (mAudioLock)
		{
			if (!string.IsNullOrEmpty(mPendingSongName))
			{
				songName = mPendingSongName;
				fadeIn = mPendingSongFadeIn;
				mPendingSongName = null;
			}
		}
		if (songName != null)
		{
			PlaySong(songName, fadeIn);
		}
	}

	private void DisableAudio(string where, Exception ex)
	{
		string message = $"[audio] disabled at {where}: {ex}";
		Console.WriteLine(message);
		FreezeWatchdog.Write(message);
		mAudioState = 2;
		mAudioEngine = null;
		mCurrentSong = null;
		lock (mAudioLock)
		{
			mPendingSongName = null;
		}
	}

	private void BuildEventTable()
	{
		mSFXEventDefs = new Dictionary<string, SFXEventDef>();
		SFXEventDef[] array = GnomanEmpire.Instance.Content.Load<SFXEventDef[]>("Data/audioevents");
		SFXEventDef[] array2 = array;
		foreach (SFXEventDef sFXEventDef in array2)
		{
			if (!mSFXEventDefs.ContainsKey(sFXEventDef.ID))
			{
				mSFXEventDefs.Add(sFXEventDef.ID, sFXEventDef);
			}
			else
			{
				Console.WriteLine($"ERROR: Trying to add duplicate SFXEventDef ID({sFXEventDef.ID})");
			}
		}
	}

	public void LoadContent()
	{
		BuildEventTable();
	}

	public void Update(float dt)
	{
		CheckAudioBootstrapTimeout();
		UpdatePendingSong();
		UpdateSongs(dt);
		UpdateSFX(dt);
	}

	private void UpdateSongs(float dt)
	{
		if (mAudioState != 1 || mAudioEngine == null)
		{
			return;
		}
		if (mCurrentSong == null || mCurrentSong.Finished)
		{
			if (mSongStack.Count > 0)
			{
				PlaySong(mSongStack[0].SongName, mSongStack[0].FadeTime);
				mSongStack.RemoveAt(0);
			}
			else
			{
				PlayNewSong();
			}
		}
		else
		{
			if (mCurrentSong == null)
			{
				return;
			}
			if (mFadeTimer > 0f)
			{
				mFadeTimer = Math.Max(mFadeTimer - dt, 0f);
				if (mFadeOut)
				{
					if (mFadeTimer <= 0f)
					{
						mCurrentSong.Stop();
					}
					float num = Math.Clamp(mFadeTimer / mFadeTime, 0f, 1f);
					mCurrentSong.Volume = mMusicVolume * num;
				}
				else
				{
					float num = 1f - Math.Clamp(mFadeTimer / mFadeTime, 0f, 1f);
					mCurrentSong.Volume = mMusicVolume * num;
				}
			}
			else if (mCurrentSong.PlayPosition + 2500 >= mCurrentSong.PlayLength)
			{
				mFadeTimer = 2.5f;
				mFadeTime = 2.5f;
				mFadeOut = true;
			}
		}
	}

	private void UpdateSFX(float dt)
	{
		if (mAudioState == 1 && mAudioEngine != null)
		{
			mAudioEngine.Update();
		}
	}

	public void PlaySong(string songName, float fadeIn = 0f)
	{
		if (mAudioState == 0)
		{
			lock (mAudioLock)
			{
				mPendingSongName = songName;
				mPendingSongFadeIn = fadeIn;
			}
			GameDiagnostics.ReportStage("audio: musica enfileirada (" + songName + ")");
			return;
		}
		if (mAudioState != 1 || mAudioEngine == null)
		{
			return;
		}
		if (mCurrentSong == null || mCurrentSong.Finished)
		{
			GameDiagnostics.ReportStage("audio: iniciando musica " + songName + "...");
			try
			{
				mCurrentSong = mAudioEngine.Play2D(GetSongPath(songName), loop: false, pause: true);
			}
			catch (Exception ex)
			{
				DisableAudio("PlaySong", ex);
				return;
			}
			if (mCurrentSong != null)
			{
				Console.WriteLine($"[audio] PlaySong {songName} length={mCurrentSong.PlayLength}ms");
				mFadeOut = false;
				mFadeTime = 0f;
				mFadeTimer = 0f;
				if (fadeIn > 0f)
				{
					mFadeTime = fadeIn;
					mFadeTimer = fadeIn;
					mCurrentSong.Volume = 0f;
				}
				else
				{
					mCurrentSong.Volume = mMusicVolume;
				}
				mCurrentSong.Paused = false;
				mCurrentSongName = songName;
			}
		}
		else
		{
			mFadeOut = true;
			mFadeTime = 10f;
			mFadeTimer = 10f;
			mSongStack.Clear();
			mSongStack.Add(new Music(songName, fadeIn));
		}
	}

	public void ChangeSong()
	{
		if (mCurrentSong == null || mCurrentSong.Finished)
		{
			PlayNewSong();
			return;
		}
		mFadeOut = true;
		mFadeTime = 10f;
		mFadeTimer = 10f;
		mSongStack.Clear();
		mSongStack.Add(new Music(NewSong()));
	}

	private void PlaySameSong()
	{
		if (mAudioState == 1 && mAudioEngine != null && mCurrentSong != null && !mCurrentSong.Finished)
		{
			uint playPosition = mCurrentSong.PlayPosition;
			mCurrentSong.Stop();
			try
			{
				mCurrentSong = mAudioEngine.Play2D(GetSongPath(mCurrentSongName), loop: false, pause: true);
			}
			catch (Exception ex)
			{
				DisableAudio("PlaySameSong", ex);
				return;
			}
			if (mCurrentSong == null)
			{
				return;
			}
			mCurrentSong.PlayPosition = playPosition;
			mCurrentSong.Volume = mMusicVolume;
			mCurrentSong.Paused = false;
		}
	}

	private void PlayNewSong()
	{
		PlaySong(NewSong(), 2.5f);
	}

	private string NewSong()
	{
		List<string> list = new List<string>();
		if (GnomanEmpire.Instance.Region == null)
		{
			list.Add("title");
		}
		else if (GnomanEmpire.Instance.Region.IsDayTime())
		{
			list.Add("title");
			list.Add("day0");
			list.Add("day1");
			list.Add("day2");
			list.Add("day3");
			list.Add("day4");
			if (list.Contains(mCurrentSongName))
			{
				list.Remove(mCurrentSongName);
			}
		}
		else
		{
			list.Add("night0");
			list.Add("night1");
			list.Add("night2");
			list.Add("night3");
			list.Add("night4");
			list.Add("night5");
			if (list.Contains(mCurrentSongName))
			{
				list.Remove(mCurrentSongName);
			}
		}
		return list[GnomanEmpire.Instance.Rand.Next(list.Count)];
	}

	private string GetSongPath(string songName)
	{
		return GamePaths.Content("Audio/Music/" + GetSongFolder() + SongTitle(songName) + ".ogg");
	}

	private string GetSongFolder()
	{
		return GnomanEmpire.Instance.Settings.MusicStyle switch
		{
			0u => "Classic/", 
			1u => "Orchestral/", 
			_ => "Classic/", 
		};
	}

	private string SongTitle(string songName)
	{
		return songName switch
		{
			"title" => "World-building", 
			"day0" => "Village Groove", 
			"day1" => "Tilling in the Name Of", 
			"day2" => "Forage with Friends", 
			"day3" => "Farming Groove", 
			"day4" => "Sound of the Underground", 
			"night0" => "Deep Mine Dance", 
			"night1" => "Days Work", 
			"night2" => "Village at Peace", 
			"night3" => "Deep Long Night Song", 
			"night4" => "4 Post Bed", 
			"night5" => "Weird Yak Milk Dreams", 
			"danger" => "Big Boss Evil", 
			_ => "", 
		};
	}

	private string GetSFXPath(string sfxName)
	{
		return GamePaths.Content("Audio/SFX/" + sfxName + ".wav");
	}

	public void FadeOutSong(string songName, float fadeTime)
	{
		if (mCurrentSong != null && !mCurrentSong.Finished && mCurrentSongName == songName)
		{
			if (fadeTime <= 0f)
			{
				mCurrentSong.Stop();
				mFadeTimer = 0f;
				return;
			}
			mFadeOut = true;
			mFadeTime = fadeTime;
			mFadeTimer = fadeTime;
			return;
		}
		for (int i = 0; i < mSongStack.Count; i++)
		{
			if (songName == mSongStack[i].SongName)
			{
				mSongStack.RemoveAt(i);
				break;
			}
		}
	}

	public void FadeOutAllSongs()
	{
		mFadeOut = true;
		mFadeTime = 10f;
		mFadeTimer = 10f;
		mSongStack.Clear();
	}

	public void FireSFXEvent2D(string eventID)
	{
		SFXEventDef sFXEventDef = GetSFXEventDef(eventID);
		if (sFXEventDef != null && sFXEventDef.IntroList.Count != 0)
		{
			PlaySFX2D(sFXEventDef.IntroList[GnomanEmpire.Instance.Rand.Next(sFXEventDef.IntroList.Count)]);
		}
	}

	public void FireSFXEvent3D(string eventID, Vector3 position)
	{
		if (eventID != null)
		{
			SFXEventDef sFXEventDef = GetSFXEventDef(eventID);
			if (sFXEventDef != null && sFXEventDef.IntroList.Count != 0 && GnomanEmpire.Instance.Camera.IsCellVisible(position))
			{
				PlaySFX3D(sFXEventDef.IntroList[GnomanEmpire.Instance.Rand.Next(sFXEventDef.IntroList.Count)], position);
			}
		}
	}

	private void PlaySFX2D(string sfxName)
	{
		if (mAudioState == 1 && mAudioEngine != null)
		{
			try
			{
				float num = 0.5f;
				ISound sound = mAudioEngine.Play2D(GetSFXPath(sfxName), loop: false, pause: true);
				if (sound != null)
				{
					sound.Volume = mSFXVolume * num;
					sound.Paused = false;
				}
			}
			catch (Exception ex)
			{
				DisableAudio("PlaySFX2D", ex);
			}
		}
	}

	private void PlaySFX3D(string sfxName, Vector3 position)
	{
		if (mAudioState == 1 && mAudioEngine != null)
		{
			try
			{
				ISound sound = mAudioEngine.Play2D(GetSFXPath(sfxName), loop: false, pause: true);
				if (sound != null)
				{
					sound.Volume = ComputeAdjustedSFXVolume(position);
					sound.Paused = false;
				}
			}
			catch (Exception ex)
			{
				DisableAudio("PlaySFX3D", ex);
			}
		}
	}

	public ISound CreateSFX(string sfxName, Vector3 position)
	{
		if (mAudioState != 1 || mAudioEngine == null)
		{
			WarnSFXOnce("state:" + mAudioState, $"[audio] CreateSFX '{sfxName}' unavailable: state={mAudioState} (0=initializing, 1=ready, 2=disabled)");
			return null;
		}
		ISound sound;
		try
		{
			sound = mAudioEngine.Play2D(GetSFXPath(sfxName), loop: false, pause: true);
		}
		catch (Exception ex)
		{
			DisableAudio("CreateSFX '" + sfxName + "'", ex);
			return null;
		}
		if (sound != null)
		{
			sound.Volume = ComputeAdjustedSFXVolume(position);
		}
		else
		{
			string path = GetSFXPath(sfxName);
			WarnSFXOnce("file:" + path, $"[audio] CreateSFX '{sfxName}' missing file: {path}");
		}
		return sound;
	}

	private void WarnSFXOnce(string key, string message)
	{
		if (mSFXWarnings.Add(key))
		{
			Console.WriteLine(message);
			FreezeWatchdog.Write(message);
		}
	}

	public float ComputeAdjustedSFXVolume(Vector3 position)
	{
		Camera camera = GnomanEmpire.Instance.Camera;
		float num = 0.5f;
		float num2 = mSFXVolume * num * camera.MappedDistanceFromCenterScreen(position);
		if (camera.Zoom < 2f)
		{
			num2 *= MathHelper.Lerp(0.75f, 1f, camera.Zoom - 1f);
		}
		else if (camera.Zoom > 2f)
		{
			num2 *= MathHelper.Lerp(1f, 1.5f, (camera.Zoom - 2f) * 0.5f);
		}
		return num2;
	}

	public void SetMusicVolume(float volume)
	{
		volume = float.IsNaN(volume) ? 0f : Math.Clamp(volume, 0f, 1f);
		if (volume != mMusicVolume)
		{
			mMusicVolume = volume;
			if (mCurrentSong != null)
			{
				mCurrentSong.Volume = mMusicVolume;
			}
		}
	}

	public void SetSFXVolume(float volume)
	{
		volume = float.IsNaN(volume) ? 0f : Math.Clamp(volume, 0f, 1f);
		if (volume != mSFXVolume)
		{
			mSFXVolume = volume;
		}
	}

	private void SetMusicStyle(uint style)
	{
		if (style != mMusicStyle)
		{
			mMusicStyle = style;
			PlaySameSong();
		}
	}

	public SFXEventDef GetSFXEventDef(string id)
	{
		if (id != null && mSFXEventDefs != null && mSFXEventDefs.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}
}
