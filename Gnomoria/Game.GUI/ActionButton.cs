using System.Collections.Generic;
using Game.GUI.Controls;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class ActionButton
{
	public string ToolTip;

	public Rectangle SourceRect;

	public EventHandler OnClick;

	public List<ActionButton> ChildButtons;

	public List<ActionButton> PreviousButtons;

	public object Tag = null;

	public ActionButton(string toolTip, Rectangle sourceRect, EventHandler onClick = null, List<ActionButton> previousButtons = null)
	{
		ToolTip = toolTip;
		SourceRect = sourceRect;
		OnClick = onClick;
		PreviousButtons = previousButtons;
		ChildButtons = new List<ActionButton>();
	}

	public void AddChild(ActionButton actionButton)
	{
		ChildButtons.Add(actionButton);
	}
}
