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

	// Inicializa o backend de audio (OpenAL no Android) fora da thread principal.
	// Pode travar em algumas versoes do Android; o AudioManager usa watchdog.
	public bool Warmup()
	{
		try
		{
			byte[] wav = BuildSilenceWav();
			using (MemoryStream stream = new MemoryStream(wav, writable: false))
			using (SoundEffect effect = SoundEffect.FromStream(stream))
			{
				SoundEffectInstance instance = effect.CreateInstance();
				instance.Play();
				instance.Stop();
				instance.Dispose();
			}
			using (DynamicSoundEffectInstance streamInstance = new DynamicSoundEffectInstance(44100, AudioChannels.Mono))
			{
				streamInstance.Play();
				streamInstance.Stop();
			}
			return true;
		}
		catch (Exception ex)
		{
			Console.WriteLine($"[audio] warmup failed: {ex.GetType().Name}: {ex.Message}");
			return false;
		}
	}

	private static byte[] BuildSilenceWav()
	{
		const int sampleRate = 44100;
		const int sampleCount = 16;
		int dataSize = sampleCount * 2;
		using MemoryStream stream = new MemoryStream();
		using BinaryWriter writer = new BinaryWriter(stream);
		writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
		writer.Write(36 + dataSize);
		writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVE"));
		writer.Write(System.Text.Encoding.ASCII.GetBytes("fmt "));
		writer.Write(16);
		writer.Write((short)1);
		writer.Write((short)1);
		writer.Write(sampleRate);
		writer.Write(sampleRate * 2);
		writer.Write((short)2);
		writer.Write((short)16);
		writer.Write(System.Text.Encoding.ASCII.GetBytes("data"));
		writer.Write(dataSize);
		writer.Write(new byte[dataSize]);
		writer.Flush();
		return stream.ToArray();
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
		if (!File.Exists(path))
		{
			return null;
		}
		if (path.EndsWith(".ogg"))
		{
			if (playingSong != null)
			{
				playingSong.Dispose();
			}
			playingSong = new ISound(path);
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
		ISound sound = new ISound(soundEffectInstance, stopwatch, (int)sounds[path].Duration.TotalMilliseconds);
		playingSFX.Add(sound);
		return sound;
	}
}
