using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.Xna.Framework.Audio;

namespace IrrKlang;

public class ISound
{
	private const int MAX_SAMPLES = 192000;

	private SoundEffectInstance sfi;

	private Stopwatch sfiTime;

	private TimeSpan arbitraryStart = TimeSpan.Zero;

	private DynamicSoundEffectInstance soundStream;

	private IntPtr vorbisFile;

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
			Vorbisfile.ov_time_seek(vorbisFile, (double)value / 1000.0);
			soundStream.Play();
			sfiTime.Start();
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

	public ISound(IntPtr vorbis)
	{
		vorbisFile = vorbis;
		PlayLength = (uint)Vorbisfile.ov_time_total(vorbisFile, 0) * 1000;
		Vorbisfile.vorbis_info vorbis_info = Vorbisfile.ov_info(vorbisFile, 0);
		soundStream = new DynamicSoundEffectInstance((int)vorbis_info.rate, (AudioChannels)vorbis_info.channels);
		soundStream.BufferNeeded += QueueBuffer;
		soundStream.Play();
		sfiTime = Stopwatch.StartNew();
		sfi = soundStream;
	}

	public void Dispose()
	{
		Stop();
		if (soundStream != null)
		{
			soundStream.Dispose();
			soundStream = null;
			Vorbisfile.ov_clear(ref vorbisFile);
		}
		else
		{
			sfi.Dispose();
		}
		sfi = null;
	}

	private void QueueBuffer(object sender, EventArgs e)
	{
		int num = 0;
		int num2 = 0;
		do
		{
			num = (int)Vorbisfile.ov_read(vorbisFile, bufferPtr + num2, 4096, 0, 2, 1, out var _);
			num2 += num;
		}
		while (num > 0 && num2 < 187904);
		if (num2 == 0)
		{
			soundStream.BufferNeeded -= QueueBuffer;
		}
		else
		{
			soundStream.SubmitBuffer(vorbisBuffer, 0, num2);
		}
	}
}
