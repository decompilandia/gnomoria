namespace Game;

public class Music
{
	private string mSongName;

	private float mFadeTime;

	public string SongName => mSongName;

	public float FadeTime => mFadeTime;

	public Music(string songName, float fadeTime = 0f)
	{
		mSongName = songName;
		mFadeTime = fadeTime;
	}
}
