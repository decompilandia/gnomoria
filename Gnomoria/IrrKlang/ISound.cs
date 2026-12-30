using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.Xna.Framework.Audio;
using NVorbis;

namespace IrrKlang;

public class ISound
{
	private const int MAX_SAMPLES = 192000;

	private SoundEffectInstance sfi;

	private Stopwatch sfiTime;

	private TimeSpan arbitraryStart = TimeSpan.Zero;

	private DynamicSoundEffectInstance soundStream;

	private VorbisReader vorbisReader;
	private float[] floatBuffer = new float[48000];

	private static byte[] vorbisBuffer = new byte[192000];

	private static GCHandle bufferHandle = GCHandle.Alloc(vorbisBuffer, GCHandleType.Pinned);

	private static IntPtr bufferPtr = bufferHandle.AddrOfPinnedObject();

	public bool Finished => sfi == null || sfi.State == SoundState.Stopped;

	public bool Looped
	{
		get
		{
			return sfi != null && sfi.IsLooped;
		}
		set
		{
			if (sfi != null)
			{
				sfi.IsLooped = value;
			}
		}
	}

	public bool Paused
	{
		get
		{
			return sfi == null || sfi.State == SoundState.Paused;
		}
		set
		{
			if (sfi != null)
			{
				if (value && sfi.State == SoundState.Playing)
				{
					sfi.Pause();
					sfiTime.Stop();
				}
				else if (!value && sfi.State == SoundState.Paused)
				{
					sfi.Resume();
					sfiTime.Start();
				}
			}
		}
	}

	public uint PlayPosition
	{
		get
		{
			return (uint)((arbitraryStart.TotalMilliseconds + (double)sfiTime.ElapsedMilliseconds) % (double)PlayLength);
		}
		set
		{
			if (soundStream == null)
			{
				throw new InvalidOperationException();
			}
			sfiTime.Stop();
			sfiTime.Reset();
			arbitraryStart = TimeSpan.FromMilliseconds(value);
			soundStream.Stop();
			vorbisReader.TimePosition = TimeSpan.FromMilliseconds(value);
			soundStream.Play(); sfiTime.Start();
		}
	}

	public uint PlayLength { get; private set; }

	public float Volume
	{
		get
		{
			return (sfi == null) ? 0f : sfi.Volume;
		}
		set
		{
			if (sfi != null)
			{
				sfi.Volume = value;
			}
		}
	}

	public void Stop()
	{
		if (sfi != null)
		{
			sfi.Stop();
			sfiTime.Stop();
			sfiTime.Reset();
			arbitraryStart = TimeSpan.Zero;
		}
	}

	public ISound(SoundEffectInstance sfi, Stopwatch sfiTime, int ms)
	{
		this.sfi = sfi;
		this.sfiTime = sfiTime;
		PlayLength = (uint)ms;
	}

	public ISound(string path)
	{
		vorbisReader = new VorbisReader(path); PlayLength = (uint)vorbisReader.TotalTime.TotalMilliseconds;
		soundStream = new DynamicSoundEffectInstance(vorbisReader.SampleRate, (AudioChannels)vorbisReader.Channels);
		soundStream.BufferNeeded += QueueBuffer;
		soundStream.Play(); sfiTime = Stopwatch.StartNew();
		sfi = soundStream;
	}

	public void Dispose()
	{
		Stop();
		if (soundStream != null)
		{
			soundStream.Dispose();
			soundStream = null;
			vorbisReader?.Dispose();
			vorbisReader = null;
		}
		else
		{
			sfi.Dispose();
		}
		sfi = null;
	}

	private void QueueBuffer(object sender, EventArgs e)
	{
		int read = vorbisReader.ReadSamples(floatBuffer, 0, floatBuffer.Length);
		if (read == 0)
		{
			soundStream.BufferNeeded -= QueueBuffer;
			return;
		}
		int bytes = read * 2;
		for (int i = 0; i < read; i++)
		{
			short sample = (short)Math.Clamp(floatBuffer[i] * 32767f, -32768f, 32767f);
			vorbisBuffer[i * 2] = (byte)(sample & 0xFF);
			vorbisBuffer[i * 2 + 1] = (byte)((sample >> 8) & 0xFF);
		}
		soundStream.SubmitBuffer(vorbisBuffer, 0, bytes);
	}
}
