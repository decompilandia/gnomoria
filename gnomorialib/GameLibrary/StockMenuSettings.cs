using System.Collections.Generic;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class StockMenuSettings
{
	public class MenuItem
	{
		[ContentSerializer(Optional = true)]
		public string Text = null;

		[ContentSerializer(FlattenContent = true, Optional = true, CollectionItemName = "MenuItem")]
		public List<MenuItem> Children = null;

		[ContentSerializer(Optional = true)]
		public string ItemID = null;

		public void Copy(MenuItem newItem)
		{
			Text = newItem.Text;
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
			ItemID = newItem.ItemID;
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
				case "MenuItem":
					menuItem.Children.Add(ParseXML(childNode));
					break;
				case "ItemID":
					menuItem.ItemID = childNode.InnerText;
					break;
				}
			}
			return menuItem;
		}
	}

	public class TrackedItem
	{
		public string Name;

		[ContentSerializer(FlattenContent = true, CollectionItemName = "TrackedItemID")]
		public List<string> TrackedItemIDs;

		public static TrackedItem ParseXML(XmlNode xmlNode)
		{
			TrackedItem trackedItem = new TrackedItem();
			trackedItem.TrackedItemIDs = new List<string>();
			foreach (XmlNode childNode in xmlNode.ChildNodes)
			{
				switch (childNode.Name)
				{
				case "Name":
					trackedItem.Name = childNode.InnerText;
					break;
				case "TrackedItemID":
					trackedItem.TrackedItemIDs.Add(childNode.InnerText);
					break;
				}
			}
			return trackedItem;
		}
	}

	[ContentSerializer(FlattenContent = true, CollectionItemName = "MenuItem")]
	public List<MenuItem> MenuItems;

	[ContentSerializer(FlattenContent = true, CollectionItemName = "TrackedItems")]
	public List<TrackedItem> DefaultTrackedItems;

	public void AddStockMenuSettings(StockMenuSettings newStockMenuSettings)
	{
		AddMenuItems(MenuItems, newStockMenuSettings.MenuItems);
		AddTrackedItems(newStockMenuSettings.DefaultTrackedItems);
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
				AddIfDifferentItem(menuItems, newMenuItem);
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

	private void AddIfDifferentItem(List<MenuItem> menuItems, MenuItem newItem)
	{
		if (newItem.ItemID == null)
		{
			return;
		}
		foreach (MenuItem menuItem2 in menuItems)
		{
			if (menuItem2.ItemID == newItem.ItemID)
			{
				return;
			}
		}
		MenuItem menuItem = new MenuItem();
		menuItem.Copy(newItem);
		menuItems.Add(menuItem);
	}

	private void AddTrackedItems(List<TrackedItem> newTrackedItems)
	{
		foreach (TrackedItem newTrackedItem in newTrackedItems)
		{
			bool flag = false;
			foreach (TrackedItem defaultTrackedItem in DefaultTrackedItems)
			{
				if (!(defaultTrackedItem.Name == newTrackedItem.Name))
				{
					continue;
				}
				foreach (string trackedItemID in newTrackedItem.TrackedItemIDs)
				{
					if (!defaultTrackedItem.TrackedItemIDs.Contains(trackedItemID))
					{
						defaultTrackedItem.TrackedItemIDs.Add(trackedItemID);
					}
				}
				flag = true;
				break;
			}
			if (!flag)
			{
				DefaultTrackedItems.Add(newTrackedItem);
			}
		}
	}

	public static StockMenuSettings ParseXML(string path)
	{
		StockMenuSettings stockMenuSettings = new StockMenuSettings();
		stockMenuSettings.MenuItems = new List<MenuItem>();
		stockMenuSettings.DefaultTrackedItems = new List<TrackedItem>();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "MenuItem":
				stockMenuSettings.MenuItems.Add(MenuItem.ParseXML(childNode));
				break;
			case "TrackedItems":
				stockMenuSettings.DefaultTrackedItems.Add(TrackedItem.ParseXML(childNode));
				break;
			}
		}
		return stockMenuSettings;
	}
}
