using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Microsoft.Xna.Framework.Content;

namespace GameLibrary;

public class JobSetting
{
	public JobType Type;

	[ContentSerializer(Optional = true)]
	public string SkillID = "SKILLID_NONE";

	[ContentSerializer(Optional = true)]
	public int RequiredSkillLevel = 1;

	[ContentSerializer(Optional = true)]
	public float SkillIncreaseScale = 0.3f;

	[ContentSerializer(Optional = true, FlattenContent = true, CollectionItemName = "IncreaseAdditionalSkill")]
	public List<ScaledSkill> AdditionalSkillIDs;

	[ContentSerializer(Optional = true)]
	public string RequiredToolItemID = "ITEMID_NONE";

	[ContentSerializer(Optional = true, CollectionItemName = "SpriteID")]
	public SpriteDesc[] Sprites = null;

	[ContentSerializer(Optional = true, FlattenContent = true, CollectionItemName = "StateSprite")]
	public Dictionary<string, SpriteDesc[]> StateSprites;

	[ContentSerializer(Optional = true, FlattenContent = true, CollectionItemName = "ConstructionID")]
	public List<string> ConstructionIDs;

	public void Copy(JobSetting jobSetting)
	{
		Type = jobSetting.Type;
		SkillID = jobSetting.SkillID;
		RequiredSkillLevel = jobSetting.RequiredSkillLevel;
		SkillIncreaseScale = jobSetting.SkillIncreaseScale;
		AdditionalSkillIDs = new List<ScaledSkill>();
		foreach (ScaledSkill additionalSkillID in jobSetting.AdditionalSkillIDs)
		{
			AdditionalSkillIDs.Add(additionalSkillID);
		}
		RequiredToolItemID = jobSetting.RequiredToolItemID;
		Sprites = jobSetting.Sprites;
		StateSprites = jobSetting.StateSprites;
		ConstructionIDs = new List<string>();
		foreach (string constructionID in jobSetting.ConstructionIDs)
		{
			ConstructionIDs.Add(constructionID);
		}
	}

	public static JobSetting ParseXML(XmlNode xmlNode)
	{
		JobSetting jobSetting = new JobSetting();
		jobSetting.AdditionalSkillIDs = new List<ScaledSkill>();
		jobSetting.StateSprites = new Dictionary<string, SpriteDesc[]>();
		jobSetting.ConstructionIDs = new List<string>();
		foreach (XmlNode item in xmlNode)
		{
			switch (item.Name)
			{
			case "Type":
			{
				if (Enum.TryParse<JobType>(item.InnerText, out var result3))
				{
					jobSetting.Type = result3;
				}
				break;
			}
			case "SkillID":
				jobSetting.SkillID = item.InnerText;
				break;
			case "RequiredSkillLevel":
			{
				if (int.TryParse(item.InnerText, out var result2))
				{
					jobSetting.RequiredSkillLevel = result2;
				}
				break;
			}
			case "SkillIncreaseScale":
			{
				if (float.TryParse(item.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
				{
					jobSetting.SkillIncreaseScale = result;
				}
				break;
			}
			case "IncreaseAdditionalSkill":
				jobSetting.AdditionalSkillIDs.Add(ScaledSkill.ParseXML(item));
				break;
			case "RequiredToolItemID":
				jobSetting.RequiredToolItemID = item.InnerText;
				break;
			case "Sprites":
				jobSetting.Sprites = ParseXMLHelper.SpriteDescArray(item);
				break;
			case "StateSprite":
				ParseXMLHelper.StateSprite(item, jobSetting.StateSprites);
				break;
			case "ConstructionID":
				jobSetting.ConstructionIDs.Add(item.InnerText);
				break;
			}
		}
		return jobSetting;
	}
}
