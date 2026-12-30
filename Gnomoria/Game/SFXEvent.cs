using GameLibrary;
using IrrKlang;
using Microsoft.Xna.Framework;

namespace Game;

public class SFXEvent
{
	private SFXEventDef mEventDef;

	private bool mPlayIntro;

	private ISound mSFX;

	private Vector3 mPosition;

	public Vector3 Position
	{
		get
		{
			return mPosition;
		}
		set
		{
			mPosition = value;
		}
	}

	public bool Paused
	{
		get
		{
			if (mSFX == null)
			{
				return true;
			}
			return mSFX.Paused;
		}
		set
		{
			if (mSFX != null)
			{
				mSFX.Paused = value;
			}
		}
	}

	public SFXEvent(string eventID, Vector3 position)
	{
		mEventDef = GnomanEmpire.Instance.AudioManager.GetSFXEventDef(eventID);
		mPlayIntro = false;
		mPosition = position;
		if (mEventDef != null)
		{
			if (mEventDef.IntroList.Count > 0)
			{
				mPlayIntro = true;
			}
			PlayNext();
		}
	}

	public void Update()
	{
		if (mSFX != null)
		{
			if (mSFX.Finished)
			{
				PlayNext();
			}
			Camera camera = GnomanEmpire.Instance.Camera;
			if (!camera.IsCellVisible(mPosition))
			{
				mSFX.Volume = 0f;
			}
			else
			{
				mSFX.Volume = GnomanEmpire.Instance.AudioManager.ComputeAdjustedSFXVolume(mPosition);
			}
		}
	}

	public void Stop()
	{
		if (mSFX != null)
		{
			mSFX.Stop();
		}
	}

	private void PlayNext()
	{
		if (mPlayIntro)
		{
			mSFX = GnomanEmpire.Instance.AudioManager.CreateSFX(mEventDef.IntroList[GnomanEmpire.Instance.Rand.Next(mEventDef.IntroList.Count)], mPosition);
			mPlayIntro = false;
		}
		else if (mEventDef.Loop != null)
		{
			mSFX = GnomanEmpire.Instance.AudioManager.CreateSFX(mEventDef.Loop, mPosition);
			if (mSFX != null)
			{
				mSFX.Looped = true;
			}
		}
		else
		{
			mSFX = GnomanEmpire.Instance.AudioManager.CreateSFX(mEventDef.ShuffeList[GnomanEmpire.Instance.Rand.Next(mEventDef.ShuffeList.Count)], mPosition);
		}
		if (mSFX != null)
		{
			mSFX.Paused = true;
		}
	}
}
