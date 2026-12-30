using System.Collections.Generic;
using Game.GUI.Controls;

namespace Game.GUI;

public class MenuStack
{
	private Stack<Control> mMenuStack;

	public MenuStack()
	{
		mMenuStack = new Stack<Control>();
	}

	public virtual void Update(float dt)
	{
	}

	public void PushWindow(Control window)
	{
		if (mMenuStack.Count > 0)
		{
			mMenuStack.Peek().Visible = false;
		}
		mMenuStack.Push(window);
	}

	public void PopWindow()
	{
		RemoveWindow();
		if (mMenuStack.Count > 0)
		{
			mMenuStack.Peek().Visible = true;
		}
	}

	private void RemoveWindow()
	{
		Control control = mMenuStack.Pop();
		GnomanEmpire.Instance.GuiManager.Remove(control);
	}

	public Control PeekTop()
	{
		if (mMenuStack.Count > 0)
		{
			return mMenuStack.Peek();
		}
		return null;
	}

	public virtual void Clear()
	{
		GuiManager guiManager = GnomanEmpire.Instance.GuiManager;
		while (mMenuStack.Count > 0)
		{
			RemoveWindow();
		}
	}
}
