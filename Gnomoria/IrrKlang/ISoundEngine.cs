using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Microsoft.Xna.Framework.Audio;

namespace IrrKlang;

public class ISoundEngine
{
	private Dictionary<string, SoundEffect> sounds;

	private List<ISound> playingSFX;

	private ISound playingSong;

	public string Name => "FNA AudioDevice";

	public ISoundEngine(int whatever)
	{
		sounds = new Dictionary<string, SoundEffect>();
		playingSFX = new List<ISound>();
	}

	public void Update()
	{
		for (int i = 0; i < playingSFX.Count; i++)
		{
			if (playingSFX[i].Finished)
			{
				playingSFX[i].Dispose();
				playingSFX.RemoveAt(i);
				i--;
			}
		}
	}

	public ISound Play2D(string path, bool loop, bool pause)
	{
		if (path.EndsWith(".ogg"))
		{
			Vorbisfile.ov_fopen(path, out var vf);
			if (vf == IntPtr.Zero)
			{
				return null;
			}
			if (playingSong != null)
			{
				playingSong.Dispose();
			}
			playingSong = new ISound(vf);
			return playingSong;
		}
		if (!sounds.ContainsKey(path))
		{
			using FileStream stream = File.OpenRead(path);
			sounds.Add(path, SoundEffect.FromStream(stream));
		}
		SoundEffectInstance soundEffectInstance = sounds[path].CreateInstance();
		soundEffectInstance.IsLooped = loop;
		soundEffectInstance.Play();
		Stopwatch stopwatch = Stopwatch.StartNew();
		if (pause)
		{
			soundEffectInstance.Pause();
			stopwatch.Stop();
		}
		ISound sound = new ISound(soundEffectInstance, stopwatch, sounds[path].Duration.Milliseconds);
		playingSFX.Add(sound);
		return sound;
	}
}
