using System;
using System.IO;
using System.Xml;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game.GUI.Controls;

public class Skin : Component
{
	private SkinXmlDocument doc = null;

	private string name = null;

	private Version version = null;

	private SkinInfo info;

	private SkinList<SkinControl> controls = null;

	private SkinList<SkinFont> fonts = null;

	private SkinList<SkinCursor> cursors = null;

	private SkinList<SkinImage> images = null;

	private SkinList<SkinAttribute> attributes = null;

	private ArchiveManager content = null;

	public virtual string Name => name;

	public virtual Version Version => version;

	public virtual SkinInfo Info => info;

	public virtual SkinList<SkinControl> Controls => controls;

	public virtual SkinList<SkinFont> Fonts => fonts;

	public virtual SkinList<SkinCursor> Cursors => cursors;

	public virtual SkinList<SkinImage> Images => images;

	public virtual SkinList<SkinAttribute> Attributes => attributes;

	public Skin(Manager manager, string name)
		: base(manager)
	{
		this.name = name;
		content = new ArchiveManager(Manager.Game.Services, GetArchiveLocation(name + Manager.SkinExtension));
		content.RootDirectory = GetFolder();
		doc = new SkinXmlDocument();
		controls = new SkinList<SkinControl>();
		fonts = new SkinList<SkinFont>();
		images = new SkinList<SkinImage>();
		cursors = new SkinList<SkinCursor>();
		attributes = new SkinList<SkinAttribute>();
		LoadSkin(null, content.UseArchive);
		string text = GetAddonsFolder();
		if (text == "")
		{
			content.UseArchive = true;
			text = "Addons" + Path.DirectorySeparatorChar;
		}
		else
		{
			content.UseArchive = false;
		}
		string[] directories = content.GetDirectories(text);
		if (directories == null || directories.Length <= 0)
		{
			return;
		}
		for (int i = 0; i < directories.Length; i++)
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(GetAddonsFolder() + directories[i]);
			if ((directoryInfo.Attributes & FileAttributes.Hidden) != FileAttributes.Hidden || content.UseArchive)
			{
				LoadSkin(directories[i].Replace(Path.DirectorySeparatorChar.ToString(), ""), content.UseArchive);
			}
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && content != null)
		{
			content.Unload();
			content.Dispose();
			content = null;
		}
		base.Dispose(disposing);
	}

	private string GetArchiveLocation(string name)
	{
		string text = Path.GetFullPath(Manager.SkinDirectory) + Path.GetFileNameWithoutExtension(name) + Path.DirectorySeparatorChar;
		if (!Directory.Exists(text) || !File.Exists(text + "Skin.xnb"))
		{
			return Path.GetFullPath(Manager.SkinDirectory) + name;
		}
		return null;
	}

	private string GetFolder()
	{
		string text = Path.GetFullPath(Manager.SkinDirectory) + name + Path.DirectorySeparatorChar;
		if (!Directory.Exists(text) || !File.Exists(text + "Skin.xnb"))
		{
			text = "";
		}
		return text;
	}

	private string GetAddonsFolder()
	{
		string text = Path.GetFullPath(Manager.SkinDirectory) + name + Path.DirectorySeparatorChar + "Addons" + Path.DirectorySeparatorChar;
		if (!Directory.Exists(text))
		{
			text = Path.GetFullPath("." + Path.DirectorySeparatorChar + "Content" + Path.DirectorySeparatorChar + "Skins" + Path.DirectorySeparatorChar) + name + Path.DirectorySeparatorChar + "Addons" + Path.DirectorySeparatorChar;
			if (!Directory.Exists(text))
			{
				text = Path.GetFullPath("." + Path.DirectorySeparatorChar + "Skins" + Path.DirectorySeparatorChar) + name + Path.DirectorySeparatorChar + "Addons" + Path.DirectorySeparatorChar;
			}
		}
		return text;
	}

	private string GetFolder(string type)
	{
		return GetFolder() + type + Path.DirectorySeparatorChar;
	}

	private string GetAsset(string type, string asset, string addon)
	{
		string result = GetFolder(type) + asset;
		if (addon != null && addon != "")
		{
			result = GetAddonsFolder() + addon + Path.DirectorySeparatorChar + type + Path.DirectorySeparatorChar + asset;
		}
		return result;
	}

	public override void Init()
	{
		base.Init();
		for (int i = 0; i < fonts.Count; i++)
		{
			content.UseArchive = fonts[i].Archive;
			string asset = GetAsset("Fonts", fonts[i].Asset, fonts[i].Addon);
			asset = (content.UseArchive ? asset : Path.GetFullPath(asset));
			fonts[i].Resource = content.Load<SpriteFont>(asset);
			fonts[i].Resource.DefaultCharacter = '?';
		}
		for (int i = 0; i < cursors.Count; i++)
		{
			content.UseArchive = cursors[i].Archive;
			string asset = GetAsset("Cursors", cursors[i].Asset, cursors[i].Addon);
			asset = (content.UseArchive ? asset : Path.GetFullPath(asset));
			cursors[i].Resource = content.Load<Cursor>(asset);
		}
		for (int i = 0; i < images.Count; i++)
		{
			content.UseArchive = images[i].Archive;
			string asset = GetAsset("Images", images[i].Asset, images[i].Addon);
			asset = (content.UseArchive ? asset : Path.GetFullPath(asset));
			images[i].Resource = content.Load<Texture2D>(asset);
		}
		for (int i = 0; i < controls.Count; i++)
		{
			for (int j = 0; j < controls[i].Layers.Count; j++)
			{
				if (controls[i].Layers[j].Image.Name != null)
				{
					controls[i].Layers[j].Image = images[controls[i].Layers[j].Image.Name];
				}
				else
				{
					controls[i].Layers[j].Image = images[0];
				}
				if (controls[i].Layers[j].Text.Name != null)
				{
					controls[i].Layers[j].Text.Font = fonts[controls[i].Layers[j].Text.Name];
				}
				else
				{
					controls[i].Layers[j].Text.Font = fonts[0];
				}
			}
		}
	}

	private string ReadAttribute(XmlElement element, string attrib, string defval, bool needed)
	{
		if (element != null && element.HasAttribute(attrib))
		{
			return element.Attributes[attrib].Value;
		}
		if (needed)
		{
			throw new Exception("Missing required attribute \"" + attrib + "\" in the skin file.");
		}
		return defval;
	}

	private void ReadAttribute(ref string retval, bool inherited, XmlElement element, string attrib, string defval, bool needed)
	{
		if (element != null && element.HasAttribute(attrib))
		{
			retval = element.Attributes[attrib].Value;
		}
		else if (!inherited)
		{
			if (needed)
			{
				throw new Exception("Missing required attribute \"" + attrib + "\" in the skin file.");
			}
			retval = defval;
		}
	}

	private int ReadAttributeInt(XmlElement element, string attrib, int defval, bool needed)
	{
		return int.Parse(ReadAttribute(element, attrib, defval.ToString(), needed));
	}

	private void ReadAttributeInt(ref int retval, bool inherited, XmlElement element, string attrib, int defval, bool needed)
	{
		string retval2 = retval.ToString();
		ReadAttribute(ref retval2, inherited, element, attrib, defval.ToString(), needed);
		retval = int.Parse(retval2);
	}

	private bool ReadAttributeBool(XmlElement element, string attrib, bool defval, bool needed)
	{
		return bool.Parse(ReadAttribute(element, attrib, defval.ToString(), needed));
	}

	private void ReadAttributeBool(ref bool retval, bool inherited, XmlElement element, string attrib, bool defval, bool needed)
	{
		string retval2 = retval.ToString();
		ReadAttribute(ref retval2, inherited, element, attrib, defval.ToString(), needed);
		retval = bool.Parse(retval2);
	}

	private byte ReadAttributeByte(XmlElement element, string attrib, byte defval, bool needed)
	{
		return byte.Parse(ReadAttribute(element, attrib, defval.ToString(), needed));
	}

	private void ReadAttributeByte(ref byte retval, bool inherited, XmlElement element, string attrib, byte defval, bool needed)
	{
		string retval2 = retval.ToString();
		ReadAttribute(ref retval2, inherited, element, attrib, defval.ToString(), needed);
		retval = byte.Parse(retval2);
	}

	private string ColorToString(Color c)
	{
		return $"{c.R};{c.G};{c.B};{c.A}";
	}

	private void ReadAttributeColor(ref Color retval, bool inherited, XmlElement element, string attrib, Color defval, bool needed)
	{
		string retval2 = ColorToString(retval);
		ReadAttribute(ref retval2, inherited, element, attrib, ColorToString(defval), needed);
		retval = Utilities.ParseColor(retval2);
	}

	private void LoadSkin(string addon, bool archive)
	{
		try
		{
			bool flag = addon != null && addon != "";
			string text = GetFolder();
			if (flag)
			{
				text = GetAddonsFolder() + addon + Path.DirectorySeparatorChar;
			}
			text += "Skin";
			text = (archive ? text : Path.GetFullPath(text));
			doc = content.Load<SkinXmlDocument>(text);
			XmlElement xmlElement = doc["Skin"];
			if (xmlElement == null)
			{
				return;
			}
			string text2 = ReadAttribute(xmlElement, "Name", null, needed: true);
			if (!flag)
			{
				if (name.ToLower() != text2.ToLower())
				{
					throw new Exception("Skin name defined in the skin file doesn't match requested skin.");
				}
				name = text2;
			}
			else if (addon.ToLower() != text2.ToLower())
			{
				throw new Exception("Skin name defined in the skin file doesn't match addon name.");
			}
			Version version = null;
			try
			{
				version = new Version(ReadAttribute(xmlElement, "Version", "0.0.0.0", needed: false));
			}
			catch (Exception ex)
			{
				throw new Exception("Unable to resolve skin file version. " + ex.Message);
			}
			if (version != Manager._SkinVersion)
			{
				throw new Exception("This version of Neoforce Controls can only read skin files in version of " + Manager._SkinVersion.ToString() + ".");
			}
			if (!flag)
			{
				this.version = version;
			}
			if (!flag)
			{
				XmlElement xmlElement2 = xmlElement["Info"];
				if (xmlElement2 != null)
				{
					if (xmlElement2["Name"] != null)
					{
						info.Name = xmlElement2["Name"].InnerText;
					}
					if (xmlElement2["Description"] != null)
					{
						info.Description = xmlElement2["Description"].InnerText;
					}
					if (xmlElement2["Author"] != null)
					{
						info.Author = xmlElement2["Author"].InnerText;
					}
					if (xmlElement2["Version"] != null)
					{
						info.Version = xmlElement2["Version"].InnerText;
					}
				}
			}
			LoadImages(addon, archive);
			LoadFonts(addon, archive);
			LoadCursors(addon, archive);
			LoadSkinAttributes();
			LoadControls();
		}
		catch (Exception ex)
		{
			throw new Exception("Unable to load skin file. " + ex.Message);
		}
	}

	private void LoadSkinAttributes()
	{
		if (doc["Skin"]["Attributes"] == null)
		{
			return;
		}
		XmlNodeList elementsByTagName = doc["Skin"]["Attributes"].GetElementsByTagName("Attribute");
		if (elementsByTagName == null || elementsByTagName.Count <= 0)
		{
			return;
		}
		foreach (XmlElement item in elementsByTagName)
		{
			SkinAttribute skinAttribute = new SkinAttribute();
			skinAttribute.Name = ReadAttribute(item, "Name", null, needed: true);
			skinAttribute.Value = ReadAttribute(item, "Value", null, needed: true);
			attributes.Add(skinAttribute);
		}
	}

	private void LoadControls()
	{
		if (doc["Skin"]["Controls"] == null)
		{
			return;
		}
		XmlNodeList elementsByTagName = doc["Skin"]["Controls"].GetElementsByTagName("Control");
		if (elementsByTagName == null || elementsByTagName.Count <= 0)
		{
			return;
		}
		foreach (XmlElement item in elementsByTagName)
		{
			SkinControl skinControl = null;
			string text = ReadAttribute(item, "Inherits", null, needed: false);
			bool inherited = false;
			if (text != null)
			{
				skinControl = new SkinControl(controls[text]);
				skinControl.Inherits = text;
				inherited = true;
			}
			else
			{
				skinControl = new SkinControl();
			}
			ReadAttribute(ref skinControl.Name, inherited, item, "Name", null, needed: true);
			ReadAttributeInt(ref skinControl.DefaultSize.Width, inherited, item["DefaultSize"], "Width", 0, needed: false);
			ReadAttributeInt(ref skinControl.DefaultSize.Height, inherited, item["DefaultSize"], "Height", 0, needed: false);
			ReadAttributeInt(ref skinControl.MinimumSize.Width, inherited, item["MinimumSize"], "Width", 0, needed: false);
			ReadAttributeInt(ref skinControl.MinimumSize.Height, inherited, item["MinimumSize"], "Height", 0, needed: false);
			ReadAttributeInt(ref skinControl.OriginMargins.Left, inherited, item["OriginMargins"], "Left", 0, needed: false);
			ReadAttributeInt(ref skinControl.OriginMargins.Top, inherited, item["OriginMargins"], "Top", 0, needed: false);
			ReadAttributeInt(ref skinControl.OriginMargins.Right, inherited, item["OriginMargins"], "Right", 0, needed: false);
			ReadAttributeInt(ref skinControl.OriginMargins.Bottom, inherited, item["OriginMargins"], "Bottom", 0, needed: false);
			ReadAttributeInt(ref skinControl.ClientMargins.Left, inherited, item["ClientMargins"], "Left", 0, needed: false);
			ReadAttributeInt(ref skinControl.ClientMargins.Top, inherited, item["ClientMargins"], "Top", 0, needed: false);
			ReadAttributeInt(ref skinControl.ClientMargins.Right, inherited, item["ClientMargins"], "Right", 0, needed: false);
			ReadAttributeInt(ref skinControl.ClientMargins.Bottom, inherited, item["ClientMargins"], "Bottom", 0, needed: false);
			ReadAttributeInt(ref skinControl.ResizerSize, inherited, item["ResizerSize"], "Value", 0, needed: false);
			if (item["Layers"] != null)
			{
				XmlNodeList elementsByTagName2 = item["Layers"].GetElementsByTagName("Layer");
				if (elementsByTagName2 != null && elementsByTagName2.Count > 0)
				{
					LoadLayers(skinControl, elementsByTagName2);
				}
			}
			if (item["Attributes"] != null)
			{
				XmlNodeList elementsByTagName3 = item["Attributes"].GetElementsByTagName("Attribute");
				if (elementsByTagName3 != null && elementsByTagName3.Count > 0)
				{
					LoadControlAttributes(skinControl, elementsByTagName3);
				}
			}
			controls.Add(skinControl);
		}
	}

	private void LoadFonts(string addon, bool archive)
	{
		if (doc["Skin"]["Fonts"] == null)
		{
			return;
		}
		XmlNodeList elementsByTagName = doc["Skin"]["Fonts"].GetElementsByTagName("Font");
		if (elementsByTagName == null || elementsByTagName.Count <= 0)
		{
			return;
		}
		foreach (XmlElement item in elementsByTagName)
		{
			SkinFont skinFont = new SkinFont();
			skinFont.Name = ReadAttribute(item, "Name", null, needed: true);
			skinFont.Archive = archive;
			skinFont.Asset = ReadAttribute(item, "Asset", null, needed: true);
			skinFont.Addon = addon;
			fonts.Add(skinFont);
		}
	}

	private void LoadCursors(string addon, bool archive)
	{
		if (doc["Skin"]["Cursors"] == null)
		{
			return;
		}
		XmlNodeList elementsByTagName = doc["Skin"]["Cursors"].GetElementsByTagName("Cursor");
		if (elementsByTagName == null || elementsByTagName.Count <= 0)
		{
			return;
		}
		foreach (XmlElement item in elementsByTagName)
		{
			SkinCursor skinCursor = new SkinCursor();
			skinCursor.Name = ReadAttribute(item, "Name", null, needed: true);
			skinCursor.Archive = archive;
			skinCursor.Asset = ReadAttribute(item, "Asset", null, needed: true);
			skinCursor.Addon = addon;
			cursors.Add(skinCursor);
		}
	}

	private void LoadImages(string addon, bool archive)
	{
		if (doc["Skin"]["Images"] == null)
		{
			return;
		}
		XmlNodeList elementsByTagName = doc["Skin"]["Images"].GetElementsByTagName("Image");
		if (elementsByTagName == null || elementsByTagName.Count <= 0)
		{
			return;
		}
		foreach (XmlElement item in elementsByTagName)
		{
			SkinImage skinImage = new SkinImage();
			skinImage.Name = ReadAttribute(item, "Name", null, needed: true);
			skinImage.Archive = archive;
			skinImage.Asset = ReadAttribute(item, "Asset", null, needed: true);
			skinImage.Addon = addon;
			images.Add(skinImage);
		}
	}

	private void LoadLayers(SkinControl sc, XmlNodeList l)
	{
		foreach (XmlElement item in l)
		{
			string index = ReadAttribute(item, "Name", null, needed: true);
			bool flag = ReadAttributeBool(item, "Override", defval: false, needed: false);
			SkinLayer skinLayer = sc.Layers[index];
			bool flag2 = true;
			if (skinLayer == null)
			{
				skinLayer = new SkinLayer();
				flag2 = false;
			}
			if (flag2 && flag)
			{
				skinLayer = new SkinLayer();
				sc.Layers[index] = skinLayer;
			}
			ReadAttribute(ref skinLayer.Name, flag2, item, "Name", null, needed: true);
			ReadAttribute(ref skinLayer.Image.Name, flag2, item, "Image", "Control", needed: false);
			ReadAttributeInt(ref skinLayer.Width, flag2, item, "Width", 0, needed: false);
			ReadAttributeInt(ref skinLayer.Height, flag2, item, "Height", 0, needed: false);
			string retval = skinLayer.Alignment.ToString();
			ReadAttribute(ref retval, flag2, item, "Alignment", "MiddleCenter", needed: false);
			skinLayer.Alignment = (Alignment)Enum.Parse(typeof(Alignment), retval, ignoreCase: true);
			ReadAttributeInt(ref skinLayer.OffsetX, flag2, item, "OffsetX", 0, needed: false);
			ReadAttributeInt(ref skinLayer.OffsetY, flag2, item, "OffsetY", 0, needed: false);
			ReadAttributeInt(ref skinLayer.SizingMargins.Left, flag2, item["SizingMargins"], "Left", 0, needed: false);
			ReadAttributeInt(ref skinLayer.SizingMargins.Top, flag2, item["SizingMargins"], "Top", 0, needed: false);
			ReadAttributeInt(ref skinLayer.SizingMargins.Right, flag2, item["SizingMargins"], "Right", 0, needed: false);
			ReadAttributeInt(ref skinLayer.SizingMargins.Bottom, flag2, item["SizingMargins"], "Bottom", 0, needed: false);
			ReadAttributeInt(ref skinLayer.ContentMargins.Left, flag2, item["ContentMargins"], "Left", 0, needed: false);
			ReadAttributeInt(ref skinLayer.ContentMargins.Top, flag2, item["ContentMargins"], "Top", 0, needed: false);
			ReadAttributeInt(ref skinLayer.ContentMargins.Right, flag2, item["ContentMargins"], "Right", 0, needed: false);
			ReadAttributeInt(ref skinLayer.ContentMargins.Bottom, flag2, item["ContentMargins"], "Bottom", 0, needed: false);
			if (item["States"] != null)
			{
				ReadAttributeInt(ref skinLayer.States.Enabled.Index, flag2, item["States"]["Enabled"], "Index", 0, needed: false);
				int index2 = skinLayer.States.Enabled.Index;
				ReadAttributeInt(ref skinLayer.States.Hovered.Index, flag2, item["States"]["Hovered"], "Index", index2, needed: false);
				ReadAttributeInt(ref skinLayer.States.Pressed.Index, flag2, item["States"]["Pressed"], "Index", index2, needed: false);
				ReadAttributeInt(ref skinLayer.States.Focused.Index, flag2, item["States"]["Focused"], "Index", index2, needed: false);
				ReadAttributeInt(ref skinLayer.States.Disabled.Index, flag2, item["States"]["Disabled"], "Index", index2, needed: false);
				ReadAttributeColor(ref skinLayer.States.Enabled.Color, flag2, item["States"]["Enabled"], "Color", Color.White, needed: false);
				Color color = skinLayer.States.Enabled.Color;
				ReadAttributeColor(ref skinLayer.States.Hovered.Color, flag2, item["States"]["Hovered"], "Color", color, needed: false);
				ReadAttributeColor(ref skinLayer.States.Pressed.Color, flag2, item["States"]["Pressed"], "Color", color, needed: false);
				ReadAttributeColor(ref skinLayer.States.Focused.Color, flag2, item["States"]["Focused"], "Color", color, needed: false);
				ReadAttributeColor(ref skinLayer.States.Disabled.Color, flag2, item["States"]["Disabled"], "Color", color, needed: false);
				ReadAttributeBool(ref skinLayer.States.Enabled.Overlay, flag2, item["States"]["Enabled"], "Overlay", defval: false, needed: false);
				bool overlay = skinLayer.States.Enabled.Overlay;
				ReadAttributeBool(ref skinLayer.States.Hovered.Overlay, flag2, item["States"]["Hovered"], "Overlay", overlay, needed: false);
				ReadAttributeBool(ref skinLayer.States.Pressed.Overlay, flag2, item["States"]["Pressed"], "Overlay", overlay, needed: false);
				ReadAttributeBool(ref skinLayer.States.Focused.Overlay, flag2, item["States"]["Focused"], "Overlay", overlay, needed: false);
				ReadAttributeBool(ref skinLayer.States.Disabled.Overlay, flag2, item["States"]["Disabled"], "Overlay", overlay, needed: false);
			}
			if (item["Overlays"] != null)
			{
				ReadAttributeInt(ref skinLayer.Overlays.Enabled.Index, flag2, item["Overlays"]["Enabled"], "Index", 0, needed: false);
				int index2 = skinLayer.Overlays.Enabled.Index;
				ReadAttributeInt(ref skinLayer.Overlays.Hovered.Index, flag2, item["Overlays"]["Hovered"], "Index", index2, needed: false);
				ReadAttributeInt(ref skinLayer.Overlays.Pressed.Index, flag2, item["Overlays"]["Pressed"], "Index", index2, needed: false);
				ReadAttributeInt(ref skinLayer.Overlays.Focused.Index, flag2, item["Overlays"]["Focused"], "Index", index2, needed: false);
				ReadAttributeInt(ref skinLayer.Overlays.Disabled.Index, flag2, item["Overlays"]["Disabled"], "Index", index2, needed: false);
				ReadAttributeColor(ref skinLayer.Overlays.Enabled.Color, flag2, item["Overlays"]["Enabled"], "Color", Color.White, needed: false);
				Color color = skinLayer.Overlays.Enabled.Color;
				ReadAttributeColor(ref skinLayer.Overlays.Hovered.Color, flag2, item["Overlays"]["Hovered"], "Color", color, needed: false);
				ReadAttributeColor(ref skinLayer.Overlays.Pressed.Color, flag2, item["Overlays"]["Pressed"], "Color", color, needed: false);
				ReadAttributeColor(ref skinLayer.Overlays.Focused.Color, flag2, item["Overlays"]["Focused"], "Color", color, needed: false);
				ReadAttributeColor(ref skinLayer.Overlays.Disabled.Color, flag2, item["Overlays"]["Disabled"], "Color", color, needed: false);
			}
			if (item["Text"] != null)
			{
				ReadAttribute(ref skinLayer.Text.Name, flag2, item["Text"], "Font", null, needed: true);
				ReadAttributeInt(ref skinLayer.Text.OffsetX, flag2, item["Text"], "OffsetX", 0, needed: false);
				ReadAttributeInt(ref skinLayer.Text.OffsetY, flag2, item["Text"], "OffsetY", 0, needed: false);
				retval = skinLayer.Text.Alignment.ToString();
				ReadAttribute(ref retval, flag2, item["Text"], "Alignment", "MiddleCenter", needed: false);
				skinLayer.Text.Alignment = (Alignment)Enum.Parse(typeof(Alignment), retval, ignoreCase: true);
				LoadColors(flag2, item["Text"], ref skinLayer.Text.Colors);
			}
			if (item["Attributes"] != null)
			{
				XmlNodeList elementsByTagName = item["Attributes"].GetElementsByTagName("Attribute");
				if (elementsByTagName != null && elementsByTagName.Count > 0)
				{
					LoadLayerAttributes(skinLayer, elementsByTagName);
				}
			}
			if (!flag2)
			{
				sc.Layers.Add(skinLayer);
			}
		}
	}

	private void LoadColors(bool inherited, XmlElement e, ref SkinStates<Color> colors)
	{
		if (e != null)
		{
			ReadAttributeColor(ref colors.Enabled, inherited, e["Colors"]["Enabled"], "Color", Color.White, needed: false);
			ReadAttributeColor(ref colors.Hovered, inherited, e["Colors"]["Hovered"], "Color", colors.Enabled, needed: false);
			ReadAttributeColor(ref colors.Pressed, inherited, e["Colors"]["Pressed"], "Color", colors.Enabled, needed: false);
			ReadAttributeColor(ref colors.Focused, inherited, e["Colors"]["Focused"], "Color", colors.Enabled, needed: false);
			ReadAttributeColor(ref colors.Disabled, inherited, e["Colors"]["Disabled"], "Color", colors.Enabled, needed: false);
		}
	}

	private void LoadControlAttributes(SkinControl sc, XmlNodeList l)
	{
		foreach (XmlElement item in l)
		{
			string index = ReadAttribute(item, "Name", null, needed: true);
			SkinAttribute skinAttribute = sc.Attributes[index];
			bool flag = true;
			if (skinAttribute == null)
			{
				skinAttribute = new SkinAttribute();
				flag = false;
			}
			skinAttribute.Name = index;
			ReadAttribute(ref skinAttribute.Value, flag, item, "Value", null, needed: true);
			if (!flag)
			{
				sc.Attributes.Add(skinAttribute);
			}
		}
	}

	private void LoadLayerAttributes(SkinLayer sl, XmlNodeList l)
	{
		foreach (XmlElement item in l)
		{
			string index = ReadAttribute(item, "Name", null, needed: true);
			SkinAttribute skinAttribute = sl.Attributes[index];
			bool flag = true;
			if (skinAttribute == null)
			{
				skinAttribute = new SkinAttribute();
				flag = false;
			}
			skinAttribute.Name = index;
			ReadAttribute(ref skinAttribute.Value, flag, item, "Value", null, needed: true);
			if (!flag)
			{
				sl.Attributes.Add(skinAttribute);
			}
		}
	}
}
