using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class RightClickMenuSettings
{
	public class Action
	{
		public JobType Type;

		[ContentSerializer(Optional = true)]
		public string ID = null;

		public static Action ParseXML(XmlNode xmlNode)
		{
			Action action = new Action();
			foreach (XmlNode item in xmlNode)
			{
				switch (item.Name)
				{
				case "Type":
				{
					if (Enum.TryParse<JobType>(item.InnerText, out var result))
					{
						action.Type = result;
					}
					break;
				}
				case "ID":
					action.ID = item.InnerText;
					break;
				}
			}
			return action;
		}
	}

	public class MenuItem
	{
		public string Text;

		[ContentSerializer(Optional = true)]
		public string ToolTip = null;

		[ContentSerializer(FlattenContent = true, Optional = true, CollectionItemName = "MenuItem")]
		public List<MenuItem> Children = null;

		[ContentSerializer(Optional = true)]
		public Action Action = null;

		public void Copy(MenuItem newItem)
		{
			Text = newItem.Text;
			ToolTip = newItem.ToolTip;
			if (newItem.Children != null)
			{
				Children = new List<MenuItem>();
				foreach (MenuItem child in newItem.Children)
				{
					MenuItem menuItem = new MenuItem();
					menuItem.Copy(child);
					Children.Add(menuItem);
				}
			}
			Action = newItem.Action;
		}

		public static MenuItem ParseXML(XmlNode xmlNode)
		{
			MenuItem menuItem = new MenuItem();
			menuItem.Children = new List<MenuItem>();
			foreach (XmlNode childNode in xmlNode.ChildNodes)
			{
				switch (childNode.Name)
				{
				case "Text":
					menuItem.Text = childNode.InnerText;
					break;
				case "ToolTip":
					menuItem.ToolTip = childNode.InnerText;
					break;
				case "MenuItem":
					menuItem.Children.Add(ParseXML(childNode));
					break;
				case "Action":
					menuItem.Action = Action.ParseXML(childNode);
					break;
				}
			}
			return menuItem;
		}
	}

	[ContentSerializer(FlattenContent = true, CollectionItemName = "MenuItem")]
	public List<MenuItem> MenuItems;

	public void AddMenuItems(List<MenuItem> newMenu)
	{
		AddMenuItems(MenuItems, newMenu);
	}

	private void AddMenuItems(List<MenuItem> menuItems, List<MenuItem> newMenuItems)
	{
		foreach (MenuItem newMenuItem in newMenuItems)
		{
			if (newMenuItem.Children.Count > 0)
			{
				AddIfDifferentText(menuItems, newMenuItem);
			}
			else
			{
				AddIfDifferentAction(menuItems, newMenuItem);
			}
		}
	}

	private void AddIfDifferentText(List<MenuItem> menuItems, MenuItem newItem)
	{
		if (newItem.Children.Count == 0)
		{
			return;
		}
		foreach (MenuItem menuItem2 in menuItems)
		{
			if (menuItem2.Children.Count > 0 && menuItem2.Text == newItem.Text)
			{
				AddMenuItems(menuItem2.Children, newItem.Children);
				return;
			}
		}
		MenuItem menuItem = new MenuItem();
		menuItem.Copy(newItem);
		menuItems.Add(menuItem);
	}

	private void AddIfDifferentAction(List<MenuItem> menuItems, MenuItem newItem)
	{
		if (newItem.Action == null)
		{
			return;
		}
		foreach (MenuItem menuItem2 in menuItems)
		{
			if (menuItem2.Action == newItem.Action)
			{
				return;
			}
		}
		MenuItem menuItem = new MenuItem();
		menuItem.Copy(newItem);
		menuItems.Add(menuItem);
	}

	public static RightClickMenuSettings ParseXML(string path)
	{
		RightClickMenuSettings rightClickMenuSettings = new RightClickMenuSettings();
		rightClickMenuSettings.MenuItems = new List<MenuItem>();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			string name = childNode.Name;
			if (name != null && name == "MenuItem")
			{
				rightClickMenuSettings.MenuItems.Add(MenuItem.ParseXML(childNode));
			}
		}
		return rightClickMenuSettings;
	}
}
