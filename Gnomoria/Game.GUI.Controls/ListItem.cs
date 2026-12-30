namespace Game.GUI.Controls;

public class ListItem
{
	private string mText;

	private string mToolTipText;

	public string Text
	{
		get
		{
			return mText;
		}
		set
		{
			mText = value;
		}
	}

	public string ToolTipText
	{
		get
		{
			return mToolTipText;
		}
		set
		{
			mToolTipText = value;
		}
	}

	public ListItem(string text, string toolTip = "")
	{
		mText = text;
		mToolTipText = toolTip;
	}

	public override string ToString()
	{
		return mText;
	}
}
