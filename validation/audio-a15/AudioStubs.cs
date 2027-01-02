// Test doubles for native playback only. Production audio classes are compiled unchanged.
using System;
using System.Collections.Generic;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Microsoft.Xna.Framework.Audio
{
	public enum SoundState { Playing, Paused, Stopped }
	public enum AudioChannels { Mono = 1, Stereo = 2 }
	public class SoundEffectInstance : IDisposable
	{
		public static readonly List<SoundEffectInstance> Instances = new();
		public static int VoiceLimit = 32;
		public static int ActiveVoices => Instances.FindAll(i => !i.Disposed && i.State != SoundState.Stopped).Count;
		public SoundEffectInstance() { Instances.Add(this); }
		public SoundState State { get; private set; } = SoundState.Stopped;
		public bool IsLooped { get; set; }
		public bool Disposed { get; private set; }
		private float volume = 1f;
		public float Volume
		{
			get => volume;
			set
			{
				if (!float.IsFinite(value) || value < 0f || value > 1f)
					throw new ArgumentOutOfRangeException(nameof(value));
				volume = value;
			}
		}
		public void Play()
		{
			if (State == SoundState.Stopped && ActiveVoices >= VoiceLimit)
				throw new InstancePlayLimitException();
			State = SoundState.Playing;
		}
		public void Pause() { State = SoundState.Paused; }
		public void Resume() { State = SoundState.Playing; }
		public void Stop() { State = SoundState.Stopped; }
		public void Dispose()
		{
			if (Disposed) throw new InvalidOperationException("backend disposed twice");
			Disposed = true;
			Stop();
		}
	}
	public class InstancePlayLimitException : Exception { }
	public class SoundEffect : IDisposable
	{
		public static Exception Failure;
		public TimeSpan Duration => TimeSpan.FromMilliseconds(1234);
		public static SoundEffect FromStream(Stream stream)
		{
			if (Failure != null) throw Failure;
			return new SoundEffect();
		}
		public SoundEffectInstance CreateInstance() => new();
		public void Dispose() { }
	}
	public class DynamicSoundEffectInstance : SoundEffectInstance
	{
		public event EventHandler<EventArgs> BufferNeeded;
		public DynamicSoundEffectInstance(int rate, AudioChannels channels) { }
		public void SubmitBuffer(byte[] bytes, int offset, int length) { }
	}
}

namespace NVorbis
{
	public class VorbisReader : IDisposable
	{
		public VorbisReader(string path) { }
		public TimeSpan TotalTime => TimeSpan.FromSeconds(10);
		public int SampleRate => 44100;
		public int Channels => 2;
		public TimeSpan TimePosition { get; set; }
		public int ReadSamples(float[] buffer, int offset, int count) => 0;
		public void Dispose() { }
	}
}

namespace Game
{
	public class Camera
	{
		public bool Visible = true;
		public float Zoom = 2f;
		public bool IsCellVisible(Vector3 position) => Visible;
		public float MappedDistanceFromCenterScreen(Vector3 position) => 1f;
	}
	public class Region { public bool IsDayTime() => true; }
	public class GameSettings { public uint MusicStyle; }
	public class TestContent
	{
		public SFXEventDef[] Definitions = Array.Empty<SFXEventDef>();
		public Exception Failure;
		public T Load<T>(string path)
		{
			if (Failure != null) throw Failure;
			return (T)(object)Definitions;
		}
	}
	public class GnomanEmpire
	{
		public static GnomanEmpire Instance = new();
		public AudioManager AudioManager;
		public Camera Camera = new();
		public Random Rand = new(42);
		public Region Region;
		public GameSettings Settings = new();
		public TestContent Content = new();
	}
	public static class GameDiagnostics { public static void ReportStage(string message) { } }
	public static class FreezeWatchdog
	{
		public static readonly List<string> Messages = new();
		public static void Write(string message) { Messages.Add(message); }
	}
}
