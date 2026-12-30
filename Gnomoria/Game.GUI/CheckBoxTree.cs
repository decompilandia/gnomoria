using Game.GUI.Controls;

namespace Game.GUI;

public class CheckBoxTree : TreeView
{
	private enum CheckState
	{
		Checked,
		PartialChecked,
		Unchecked
	}

	private CheckState mState;

	public new CheckBox MainControl
	{
		get
		{
			return base.MainControl as CheckBox;
		}
		set
		{
			base.MainControl = value;
		}
	}

	public bool Checked
	{
		get
		{
			if (MainControl != null)
			{
				return MainControl.Checked;
			}
			return false;
		}
		set
		{
			if (MainControl != null)
			{
				MainControl.Checked = value;
			}
		}
	}

	public bool PartialChecked => mState == CheckState.PartialChecked;

	public CheckBoxTree(Manager manager)
		: base(manager)
	{
		mState = CheckState.Unchecked;
	}

	protected override void SetText(string text)
	{
		if (MainControl != null)
		{
			MainControl.Text = Text;
		}
		else
		{
			if (text == null)
			{
				return;
			}
			CheckBox checkBox = new CheckBox(Manager);
			checkBox.Init();
			checkBox.Margins = new Margins(1);
			checkBox.Text = Text;
			checkBox.Width = Width;
			checkBox.Height = 20;
			checkBox.CheckedChanged += delegate
			{
				if (checkBox.Checked)
				{
					mState = CheckState.Checked;
				}
				else
				{
					mState = CheckState.Unchecked;
				}
				foreach (Control mChildrenControl in mChildrenControls)
				{
					if (mChildrenControl is CheckBoxTree checkBoxTree)
					{
						checkBoxTree.Checked = checkBox.Checked;
					}
					else if (mChildrenControl is CheckBox checkBox2)
					{
						checkBox2.Checked = checkBox.Checked;
					}
				}
			};
			MainControl = checkBox;
		}
	}

	public override void AddChild(Control control)
	{
		base.AddChild(control);
		if (control is CheckBoxTree checkBoxTree)
		{
			if (checkBoxTree.MainControl != null)
			{
				checkBoxTree.MainControl.CheckedChanged += delegate
				{
					EvaluateState();
				};
				checkBoxTree.MainControl.PartialCheckedChanged += delegate
				{
					EvaluateState();
				};
			}
		}
		else if (control is CheckBox checkBox)
		{
			checkBox.CheckedChanged += delegate
			{
				EvaluateState();
			};
		}
	}

	public void EvaluateState()
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		foreach (Control mChildrenControl in mChildrenControls)
		{
			if (mChildrenControl is CheckBoxTree checkBoxTree)
			{
				if (checkBoxTree.Checked)
				{
					flag = true;
				}
				else if (checkBoxTree.PartialChecked)
				{
					flag2 = true;
				}
				else
				{
					flag3 = true;
				}
			}
			else if (mChildrenControl is CheckBox checkBox)
			{
				if (checkBox.Checked)
				{
					flag = true;
				}
				else
				{
					flag3 = true;
				}
			}
		}
		if ((flag || flag2) && (flag3 || (!flag3 && flag2)))
		{
			mState = CheckState.PartialChecked;
		}
		else if (flag && !flag3)
		{
			mState = CheckState.Checked;
		}
		else if (!flag && flag3)
		{
			mState = CheckState.Unchecked;
		}
		if (MainControl != null)
		{
			switch (mState)
			{
			case CheckState.PartialChecked:
				MainControl.PartialChecked = true;
				break;
			case CheckState.Checked:
				MainControl.PartialChecked = false;
				MainControl.Checked = true;
				break;
			case CheckState.Unchecked:
				MainControl.PartialChecked = false;
				MainControl.Checked = false;
				break;
			}
		}
	}
}
