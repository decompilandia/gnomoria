using System.Collections.Generic;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class ProfessionMenuSettings
{
	public class MenuItem
	{
		[ContentSerializer(Optional = true)]
		public string Text = null;

		[ContentSerializer(FlattenContent = true, CollectionItemName = "SkillID")]
		public List<string> SkillIDs = null;

		public static MenuItem ParseXML(XmlNode xmlNode)
		{
			MenuItem menuItem = new MenuItem();
			menuItem.SkillIDs = new List<string>();
			foreach (XmlNode childNode in xmlNode.ChildNodes)
			{
				switch (childNode.Name)
				{
				case "Text":
					menuItem.Text = childNode.InnerText;
					break;
				case "SkillID":
					menuItem.SkillIDs.Add(childNode.InnerText);
					break;
				}
			}
			return menuItem;
		}
	}

	[ContentSerializer(FlattenContent = true, CollectionItemName = "MenuItem")]
	public List<MenuItem> MenuItems;

	public void AddProfessionMenuSettings(ProfessionMenuSettings newProfessionMenuSettings)
	{
		foreach (MenuItem menuItem in newProfessionMenuSettings.MenuItems)
		{
			bool flag = true;
			foreach (MenuItem menuItem2 in MenuItems)
			{
				if (!(menuItem2.Text == menuItem.Text))
				{
					continue;
				}
				foreach (string skillID in menuItem.SkillIDs)
				{
					if (!menuItem2.SkillIDs.Contains(skillID))
					{
						menuItem2.SkillIDs.Add(skillID);
					}
				}
				flag = false;
				break;
			}
			if (flag)
			{
				MenuItems.Add(menuItem);
			}
		}
	}

	public static ProfessionMenuSettings ParseXML(string path)
	{
		ProfessionMenuSettings professionMenuSettings = new ProfessionMenuSettings();
		professionMenuSettings.MenuItems = new List<MenuItem>();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			string name = childNode.Name;
			if (name != null && name == "MenuItem")
			{
				professionMenuSettings.MenuItems.Add(MenuItem.ParseXML(childNode));
			}
		}
		return professionMenuSettings;
	}
}
