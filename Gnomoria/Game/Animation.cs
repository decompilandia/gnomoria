using System.Collections.Generic;
using GameLibrary;

namespace Game;

public class Animation
{
	private float mTime;

	private int mCurrentFrame;

	private List<AnimFrame> mFrames;

	private bool mStopped;

	private bool mLoop;

	public int CurrentFrame => mCurrentFrame;

	public Animation(AnimFrame[] frames)
	{
		mFrames = new List<AnimFrame>(frames.Length);
		foreach (AnimFrame item in frames)
		{
			mFrames.Add(item);
		}
		mCurrentFrame = 0;
		mTime = 0f;
		mStopped = false;
		mLoop = true;
	}

	public void Update(float dt)
	{
		if (mStopped)
		{
			return;
		}
		mTime += dt;
		while (mTime >= mFrames[mCurrentFrame].Time)
		{
			mTime -= mFrames[mCurrentFrame++].Time;
			if (mCurrentFrame >= mFrames.Count)
			{
				if (mLoop)
				{
					mCurrentFrame %= mFrames.Count;
					continue;
				}
				mCurrentFrame = mFrames.Count - 1;
				mStopped = true;
			}
		}
	}

	public void PlayLoop()
	{
		mStopped = false;
		mLoop = false;
	}

	public void PlayOnce()
	{
		mStopped = false;
		mLoop = false;
	}

	public void Restart()
	{
		mCurrentFrame = 0;
		mTime = 0f;
	}

	public void Stop()
	{
		mStopped = true;
	}

	public void LastFrame()
	{
		mCurrentFrame = mFrames.Count - 1;
		mTime = 0f;
	}

	public SpriteDesc[] TileDescs()
	{
		if (mFrames.Count == 0)
		{
			return null;
		}
		return mFrames[mCurrentFrame].SpriteIDs;
	}
}
