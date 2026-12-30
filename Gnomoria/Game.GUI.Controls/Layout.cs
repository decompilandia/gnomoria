using System;
using System.IO;
using System.Reflection;
using System.Xml;

namespace Game.GUI.Controls;

public static class Layout
{
	public static Container Load(Manager manager, string asset)
	{
		Container result = null;
		LayoutXmlDocument layoutXmlDocument = new LayoutXmlDocument();
		ArchiveManager archiveManager = new ArchiveManager(manager.Game.Services);
		try
		{
			archiveManager.RootDirectory = manager.LayoutDirectory;
			string text = archiveManager.RootDirectory + asset;
			if (File.Exists(text))
			{
				layoutXmlDocument.Load(text);
			}
			else
			{
				layoutXmlDocument = archiveManager.Load<LayoutXmlDocument>(asset);
			}
			if (layoutXmlDocument != null && layoutXmlDocument["Layout"]["Controls"] != null && layoutXmlDocument["Layout"]["Controls"].HasChildNodes)
			{
				XmlNode xmlNode = layoutXmlDocument["Layout"]["Controls"].GetElementsByTagName("Control").Item(0);
				string value = xmlNode.Attributes["Class"].Value;
				Type type = Type.GetType(value);
				if (type == null)
				{
					value = "Game.GUI.Controls." + value;
					type = Type.GetType(value);
				}
				result = (Container)LoadControl(manager, xmlNode, type, null);
			}
		}
		finally
		{
			archiveManager.Dispose();
		}
		return result;
	}

	private static Control LoadControl(Manager manager, XmlNode node, Type type, Control parent)
	{
		Control control = null;
		object[] args = new object[1] { manager };
		control = (Control)type.InvokeMember(null, BindingFlags.CreateInstance, null, null, args);
		if (parent != null)
		{
			control.Parent = parent;
		}
		control.Name = node.Attributes["Name"].Value;
		if (node != null && node["Properties"] != null && node["Properties"].HasChildNodes)
		{
			LoadProperties(node["Properties"].GetElementsByTagName("Property"), control);
		}
		if (node != null && node["Controls"] != null && node["Controls"].HasChildNodes)
		{
			foreach (XmlElement item in node["Controls"].GetElementsByTagName("Control"))
			{
				string value = item.Attributes["Class"].Value;
				Type type2 = Type.GetType(value);
				if (type2 == null)
				{
					value = "Game.GUI.Controls." + value;
					type2 = Type.GetType(value);
				}
				LoadControl(manager, item, type2, control);
			}
		}
		return control;
	}

	private static void LoadProperties(XmlNodeList node, Control c)
	{
		foreach (XmlElement item in node)
		{
			string value = item.Attributes["Name"].Value;
			string value2 = item.Attributes["Value"].Value;
			PropertyInfo property = c.GetType().GetProperty(value);
			if (property != null)
			{
				try
				{
					property.SetValue(c, Convert.ChangeType(value2, property.PropertyType, null), null);
				}
				catch
				{
				}
			}
		}
	}
}
