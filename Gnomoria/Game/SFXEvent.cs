using GameLibrary;
using IrrKlang;
using Microsoft.Xna.Framework;

namespace Game;

public class SFXEvent
{
	private SFXEventDef mEventDef;

	private bool mPlayIntro;

	private ISound mSFX;

	private bool mPaused = true;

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
			return mPaused;
		}
		set
		{
			if (value)
			{
				// Pause no OpenAL retém a voz. Trabalhos cancelados/em espera
				// liberam o som e reiniciam a sequência quando voltarem a progredir.
				Stop();
			}
			else if (mPaused)
			{
				mPaused = false;
				PlayNext();
				if (mSFX != null)
				{
					mSFX.Paused = false;
				}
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
			// Não reservar uma voz por trabalho enfileirado: só ao despausar.
		}
	}

	public void Update()
	{
		if (mPaused || mEventDef == null)
		{
			return;
		}
		if (mSFX == null || mSFX.Finished)
		{
			PlayNext();
		}
		// A sequência pode terminar, ou o backend pode não criar o próximo som.
		if (mSFX == null)
		{
			return;
		}
		mSFX.Paused = false;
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

	public void Stop()
	{
		mPaused = true;
		if (mSFX != null)
		{
			mSFX.Stop();
			mSFX = null;
		}
		mPlayIntro = mEventDef != null && mEventDef.IntroList.Count > 0;
	}

	private void PlayNext()
	{
		if (mEventDef == null)
		{
			return;
		}
		if (mPlayIntro)
		{
			mSFX = GnomanEmpire.Instance.AudioManager.CreateSFX(mEventDef.IntroList[GnomanEmpire.Instance.Rand.Next(mEventDef.IntroList.Count)], mPosition);
			mPlayIntro = mSFX == null;
		}
		else if (!string.IsNullOrEmpty(mEventDef.Loop))
		{
			mSFX = GnomanEmpire.Instance.AudioManager.CreateSFX(mEventDef.Loop, mPosition);
			if (mSFX != null)
			{
				mSFX.Looped = true;
			}
		}
		else if (mEventDef.ShuffeList.Count > 0)
		{
			mSFX = GnomanEmpire.Instance.AudioManager.CreateSFX(mEventDef.ShuffeList[GnomanEmpire.Instance.Rand.Next(mEventDef.ShuffeList.Count)], mPosition);
		}
		else
		{
			// Eventos só com Intro terminam aqui; não há Shuffle para sortear.
			mSFX = null;
		}
		if (mSFX != null)
		{
			mSFX.Paused = true;
		}
	}
}
