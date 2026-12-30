using System.Collections.Generic;

namespace Game.GUI.Controls;

public abstract class MenuBase : Control
{
	private int itemIndex = -1;

	private List<MenuItem> items = new List<MenuItem>();

	private MenuBase childMenu = null;

	private MenuBase rootMenu = null;

	private MenuBase parentMenu = null;

	protected internal int ItemIndex
	{
		get
		{
			return itemIndex;
		}
		set
		{
			itemIndex = value;
		}
	}

	protected internal MenuBase ChildMenu
	{
		get
		{
			return childMenu;
		}
		set
		{
			childMenu = value;
		}
	}

	protected internal MenuBase RootMenu
	{
		get
		{
			return rootMenu;
		}
		set
		{
			rootMenu = value;
		}
	}

	protected internal MenuBase ParentMenu
	{
		get
		{
			return parentMenu;
		}
		set
		{
			parentMenu = value;
		}
	}

	public List<MenuItem> Items => items;

	public MenuBase(Manager manager)
		: base(manager)
	{
		rootMenu = this;
	}
}
