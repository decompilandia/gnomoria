using System;

namespace Game.GUI.Controls;

public abstract class Disposable : Unknown, IDisposable
{
	private static int count = 0;

	public static int Count => count;

	protected Disposable()
	{
		count++;
	}

	~Disposable()
	{
		Dispose(disposing: false);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing)
		{
			count--;
		}
	}
}
