using System.Collections.Generic;
using System.Linq;
using Game.GUI.Controls;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class TreeView : Panel
{
	private bool mExpanded;

	private TextButton mExpandLabel;

	private Control mMainControl;

	private int mChildrenIndentAmount = 10;

	private int mExpandLabelWidth = 12;

	private int mFullHeight;

	protected List<Control> mChildrenControls;

	public override string Text
	{
		set
		{
			base.Text = value;
			SetText(Text);
		}
	}

	public bool Expanded
	{
		get
		{
			return mExpanded;
		}
		set
		{
			if (mExpanded != value)
			{
				ToggleExpand();
			}
		}
	}

	public virtual Control MainControl
	{
		get
		{
			return mMainControl;
		}
		set
		{
			SetMainControl(value);
		}
	}

	public int IndentAmount
	{
		get
		{
			return mChildrenIndentAmount;
		}
		set
		{
			mChildrenIndentAmount = value;
		}
	}

	public int ExpandLabelWidth
	{
		get
		{
			return mExpandLabelWidth;
		}
		set
		{
			mExpandLabelWidth = value;
		}
	}

	public TreeView(Manager manager)
		: base(manager)
	{
		Init();
		Margins = new Margins(2);
		Color = Color.Transparent;
		Passive = true;
		CanFocus = false;
		mExpanded = false;
		Height = 0;
		mFullHeight = Height;
		mChildrenControls = new List<Control>();
	}

	public TreeView(Manager manager, Control mainControl)
		: this(manager)
	{
		SetMainControl(mainControl);
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		if (disposing)
		{
			mChildrenControls.Clear();
		}
	}

	protected override void OnMouseWheel(MouseEventArgs e)
	{
		base.OnMouseWheel(e);
		if (Parent != null)
		{
			Parent.SendMessage(Message.MouseWheel, e);
		}
	}

	protected virtual void SetText(string text)
	{
		if (MainControl != null)
		{
			MainControl.Text = Text;
		}
		else if (text != null)
		{
			Label label = new Label(Manager);
			label.Init();
			label.Margins = new Margins(1);
			label.Text = Text;
			label.Width = Width;
			label.Height = 20;
			MainControl = label;
		}
	}

	private void CreateExpandLabel()
	{
		mExpandLabel = new TextButton(Manager);
		mExpandLabel.Init();
		mExpandLabel.Margins = new Margins(0);
		mExpandLabel.Left = mExpandLabel.Margins.Left;
		mExpandLabel.Top = mExpandLabel.Margins.Top;
		mExpandLabel.Alignment = Alignment.MiddleLeft;
		mExpandLabel.Width = 12;
		mExpandLabel.Text = (mExpanded ? "-" : "+");
		mExpandLabel.Click += delegate
		{
			ToggleExpand();
		};
		Add(mExpandLabel);
	}

	private void SetMainControl(Control control)
	{
		if (mExpandLabel == null)
		{
			CreateExpandLabel();
		}
		mMainControl = control;
		mMainControl.Top = mMainControl.Margins.Top;
		mMainControl.Left = mExpandLabelWidth + mMainControl.Margins.Left;
		Add(mMainControl);
		mExpandLabel.Top = mMainControl.Top;
		mExpandLabel.Height = mMainControl.Height;
		Height = mMainControl.Top + mMainControl.Height + mMainControl.Margins.Bottom;
		RecalculateHeight();
	}

	private void RecalculateHeight()
	{
		mFullHeight = ((mMainControl != null) ? (mMainControl.Top + mMainControl.Height + mMainControl.Margins.Bottom) : 0);
		foreach (Control mChildrenControl in mChildrenControls)
		{
			mFullHeight += mChildrenControl.Margins.Top;
			mChildrenControl.Top = mFullHeight;
			mFullHeight += mChildrenControl.Height + mChildrenControl.Margins.Bottom;
		}
		if (mExpanded)
		{
			Height = mFullHeight;
		}
	}

	private void ToggleExpand()
	{
		if (mExpanded)
		{
			mExpanded = false;
			Height = ((mMainControl != null) ? (mMainControl.Top + mMainControl.Height + mMainControl.Margins.Bottom) : 0);
			if (mExpandLabel != null)
			{
				mExpandLabel.Text = "+";
			}
		}
		else
		{
			mExpanded = true;
			Height = mFullHeight;
			if (mExpandLabel != null)
			{
				mExpandLabel.Text = "-";
			}
		}
	}

	public virtual void AddChild(Control control)
	{
		Control control2 = mMainControl;
		if (mChildrenControls.Count > 0)
		{
			control2 = mChildrenControls.Last();
		}
		control.Left = ((mMainControl != null) ? mChildrenIndentAmount : 0) + control.Margins.Left;
		control.Top = control.Margins.Top;
		if (control2 != null)
		{
			control.Top += control2.Top + control2.Height + control2.Margins.Bottom;
		}
		mFullHeight = control.Top + control.Height + control.Margins.Bottom;
		TreeView treeView = control as TreeView;
		if (treeView == null)
		{
			control.Left += mExpandLabelWidth;
		}
		control.Resize += delegate
		{
			RecalculateHeight();
		};
		Add(control);
		mChildrenControls.Add(control);
		if (mExpanded)
		{
			Height = mFullHeight;
		}
	}
}
