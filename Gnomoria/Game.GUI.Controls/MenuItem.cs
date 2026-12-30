using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;

namespace Game.GUI.Controls;

public class MenuItem : Unknown
{
	public string Text = "MenuItem";

	public List<MenuItem> Items = new List<MenuItem>();

	public bool Separated = false;

	public Texture2D Image = null;

	public bool Enabled = true;

	private object tag = null;

	private Type toolTipType = typeof(ToolTip);

	private ToolTip toolTip = null;

	public virtual object Tag
	{
		get
		{
			return tag;
		}
		set
		{
			tag = value;
		}
	}

	public virtual Type ToolTipType
	{
		get
		{
			return toolTipType;
		}
		set
		{
			toolTipType = value;
			if (toolTip != null)
			{
				toolTip.Dispose();
				toolTip = null;
			}
		}
	}

	public virtual ToolTip ToolTip
	{
		get
		{
			return toolTip;
		}
		set
		{
			toolTip = value;
		}
	}

	public event EventHandler Click;

	public event EventHandler Selected;

	public MenuItem()
	{
	}

	public MenuItem(string text)
		: this()
	{
		Text = text;
	}

	public MenuItem(string text, bool separated)
		: this(text)
	{
		Separated = separated;
	}

	public void Dispose()
	{
		if (toolTip != null)
		{
			toolTip.Dispose();
			toolTip = null;
		}
	}

	internal void ClickInvoke(EventArgs e)
	{
		if (this.Click != null)
		{
			this.Click(this, e);
		}
	}

	internal void SelectedInvoke(EventArgs e)
	{
		if (this.Selected != null)
		{
			this.Selected(this, e);
		}
	}

	public void CreateToolTip(Manager manager)
	{
		Type[] types = new Type[1] { typeof(Manager) };
		object[] parameters = new object[1] { manager };
		toolTip = (ToolTip)toolTipType.GetConstructor(types).Invoke(parameters);
		toolTip.Init();
		toolTip.Visible = false;
	}
}
