using System;
using System.Collections.Generic;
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

	private float mFadeTimer;

	private float mFadeTime;

	private bool mFadeOut;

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
		if (Environment.GetEnvironmentVariable("GNOMORIA_NO_AUDIO") == "1")
		{
			mAudioEngine = null;
			Console.WriteLine("[audio] disabled via GNOMORIA_NO_AUDIO");
		}
		else
		{
			try
			{
				mAudioEngine = new ISoundEngine(0);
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

	private void DisableAudio(string where, Exception ex)
	{
		if (mAudioEngine != null)
		{
			Console.WriteLine($"[audio] disabled at {where}: {ex.GetType().Name}: {ex.Message}");
		}
		mAudioEngine = null;
		mCurrentSong = null;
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
		try
		{
			BuildEventTable();
		}
		catch
		{
		}
	}

	public void Update(float dt)
	{
		UpdateSongs(dt);
		UpdateSFX(dt);
	}

	private void UpdateSongs(float dt)
	{
		if (mAudioEngine == null)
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
				mFadeTimer -= dt;
				if (mFadeOut)
				{
					if (mFadeTimer < 0f)
					{
						mCurrentSong.Stop();
					}
					float num = Math.Max(mFadeTimer / mFadeTime, 0f);
					mCurrentSong.Volume = mMusicVolume * num;
				}
				else
				{
					float num = 1f - Math.Max(mFadeTimer / mFadeTime, 0f);
					mCurrentSong.Volume = mMusicVolume * num;
				}
			}
			else if (mCurrentSong.PlayPosition + 2500 >= mCurrentSong.PlayLength)
			{
				mFadeTimer = 2.5f;
				mFadeOut = true;
			}
		}
	}

	private void UpdateSFX(float dt)
	{
		mAudioEngine?.Update();
	}

	public void PlaySong(string songName, float fadeIn = 0f)
	{
		if (mAudioEngine == null)
		{
			return;
		}
		if (mCurrentSong == null || mCurrentSong.Finished)
		{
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
				if (fadeIn > 0f)
				{
					mFadeOut = false;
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
		if (mCurrentSong != null && !mCurrentSong.Finished && mAudioEngine != null)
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
		if (mAudioEngine != null)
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
		if (mAudioEngine != null)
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
		if (mAudioEngine == null)
		{
			return null;
		}
		ISound sound;
		try
		{
			sound = mAudioEngine.Play2D(GetSFXPath(sfxName), loop: false, pause: true);
		}
		catch (Exception ex)
		{
			DisableAudio("CreateSFX", ex);
			return null;
		}
		if (sound != null)
		{
			sound.Volume = ComputeAdjustedSFXVolume(position);
		}
		else
		{
			Console.WriteLine($"ERROR: mAudioEngine.Play2D() returned null");
		}
		return sound;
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
		if (mSFXEventDefs.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}
}
