using System.Collections.Generic;
using System.Xml;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class JobSettings
{
	[ContentSerializer(CollectionItemName = "SpriteID")]
	public SpriteDesc[] DefaultSprite;

	public string DefaultJobSkillID;

	public string HeightIndicatorSpriteID;

	public Vector4 HeightIndicatorColor;

	[ContentSerializer(FlattenContent = true, CollectionItemName = "Job")]
	public List<JobSetting> Jobs;

	public static JobSettings ParseXML(string path)
	{
		JobSettings jobSettings = new JobSettings();
		jobSettings.Jobs = new List<JobSetting>();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(path);
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			switch (childNode.Name)
			{
			case "DefaultSprite":
				jobSettings.DefaultSprite = ParseXMLHelper.SpriteDescArray(childNode);
				break;
			case "DefaultJobSkillID":
				jobSettings.DefaultJobSkillID = childNode.InnerText;
				break;
			case "HeightIndicatorSpriteID":
				jobSettings.HeightIndicatorSpriteID = childNode.InnerText;
				break;
			case "HeightIndicatorColor":
			{
				if (ParseXMLHelper.Vector4(childNode, out var vector))
				{
					jobSettings.HeightIndicatorColor = vector;
				}
				break;
			}
			case "Job":
				jobSettings.Jobs.Add(JobSetting.ParseXML(childNode));
				break;
			}
		}
		return jobSettings;
	}
}
