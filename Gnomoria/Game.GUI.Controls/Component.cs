using System;
using Microsoft.Xna.Framework;

namespace Game.GUI.Controls;

public class Component : Disposable
{
	private Manager manager = null;

	private bool initialized = false;

	public virtual Manager Manager
	{
		get
		{
			return manager;
		}
		set
		{
			manager = value;
		}
	}

	public virtual bool Initialized => initialized;

	public Component(Manager manager)
	{
		if (manager != null)
		{
			this.manager = manager;
			return;
		}
		throw new Exception("Component cannot be created. Manager instance is needed.");
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
		}
		base.Dispose(disposing);
	}

	public virtual void Init()
	{
		initialized = true;
	}

	protected internal virtual void Update(GameTime gameTime)
	{
	}
}
