using System;
using System.Collections.Generic;
using System.IO;
using Game.GUI.Controls;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class ModWindow : Panel
{
	private class ModInfo
	{
		public string Folder = "";

		public ulong WorkshopItemID = 0uL;

		public string Name = "";

		public string Description = "";

		public bool IsAddon = false;

		public ModInfo(string folder = "", string name = "", string description = "", ulong workshopItemID = 0uL)
		{
			Folder = folder;
			WorkshopItemID = workshopItemID;
			Name = name;
			Description = description;
		}
	}

	private Panel mControlPanel;

	private CreateWorldOptions mWorldOptions;

	private List<ModInfo> mAllMods;

	private List<int> mSelectedMods;

	private List<int> mAvailableMods;

	private ListBox mAvailableBox;

	private ListBox mSelectedBox;

	public ModWindow(Manager manager, CreateWorldOptions worldOptions)
		: base(manager)
	{
		Init();
		Width = Manager.ScreenWidth;
		Height = Manager.ScreenHeight;
		Color = Color.Transparent;
		mControlPanel = new RaisedPanel(Manager);
		mControlPanel.Width = 600;
		mControlPanel.Height = 400;
		Add(mControlPanel);
		mWorldOptions = worldOptions;
		Label label = new Label(Manager);
		label.Init();
		label.Width = 150;
		label.Margins = new Margins(3, 3, 3, 3);
		label.Top = label.Margins.Top;
		label.Left = label.Margins.Left;
		label.Text = "Base Mod";
		mControlPanel.Add(label);
		ComboBox comboBox = new ComboBox(Manager);
		comboBox.Init();
		comboBox.Left = label.Left + label.Width + label.Margins.Right + comboBox.Margins.Left;
		comboBox.Width = mControlPanel.ClientWidth - comboBox.Margins.Right - comboBox.Left;
		comboBox.Top = label.Top;
		comboBox.MaxItems = 10;
		mControlPanel.Add(comboBox);
		mAllMods = BuildModInfo();
		int num = (int)((float)mControlPanel.ClientWidth / 2f);
		Label label2 = new Label(Manager);
		label2.Init();
		label2.Margins = new Margins(3, 3, 3, 3);
		label2.Width = num - label2.Margins.Horizontal;
		label2.Top = label.Top + label.Height + label.Margins.Bottom + label2.Margins.Top;
		label2.Left = label2.Margins.Left;
		label2.Text = "Available Mods";
		mControlPanel.Add(label2);
		mAvailableBox = new ListBox(Manager);
		mAvailableBox.Init();
		mAvailableBox.Margins = new Margins(3, 3, 3, 3);
		mAvailableBox.Width = label2.Width;
		mAvailableBox.Top = label2.Top + label2.Height + label2.Margins.Bottom;
		mAvailableBox.Left = label2.Left;
		mControlPanel.Add(mAvailableBox);
		Label label3 = new Label(Manager);
		label3.Init();
		label3.Margins = new Margins(3, 3, 3, 3);
		label3.Width = label2.Width;
		label3.Top = label2.Top;
		label3.Left = label2.Left + label2.Width + label2.Margins.Right + label3.Margins.Left;
		label3.Text = "Selected Mods";
		mControlPanel.Add(label3);
		mSelectedBox = new ListBox(Manager);
		mSelectedBox.Init();
		mSelectedBox.Margins = new Margins(3, 3, 3, 3);
		mSelectedBox.Width = label3.Width;
		mSelectedBox.Top = label3.Top + label3.Height + label3.Margins.Bottom;
		mSelectedBox.Left = label3.Left;
		mControlPanel.Add(mSelectedBox);
		Button button = new Button(Manager);
		button.Init();
		button.Margins = new Margins(3, 3, 3, 3);
		button.Top = mControlPanel.ClientHeight - button.Height - button.Margins.Bottom;
		button.Text = "Back";
		button.Width = 60;
		button.Left = button.Margins.Left;
		button.Click += OnBack;
		mControlPanel.Add(button);
		mAvailableBox.Height = mControlPanel.ClientHeight - mAvailableBox.Top - mAvailableBox.Margins.Bottom - button.Height - button.Margins.Vertical;
		mSelectedBox.Height = mAvailableBox.Height;
		GnomanEmpire.Instance.GuiManager.Add(this);
		PopulateModBoxes(comboBox);
		CenterPanel();
		GnomanEmpire.Instance.Graphics.DeviceReset += Graphics_DeviceReset;
	}

	private bool IsBaseMod(ModInfo modInfo)
	{
		ModFolder modFolder = mWorldOptions.ModFolders[0];
		return modFolder.Folder == modInfo.Folder && modFolder.SteamWorkshopItemID == modInfo.WorkshopItemID;
	}

	private int GetIndex(ModFolder modFolder)
	{
		for (int i = 1; i < mAllMods.Count; i++)
		{
			ModInfo modInfo = mAllMods[i];
			if (modFolder.Folder == modInfo.Folder && modFolder.SteamWorkshopItemID == modInfo.WorkshopItemID)
			{
				return i;
			}
		}
		return -1;
	}

	private void PopulateModBoxes(ComboBox modBox)
	{
		mSelectedMods = new List<int>();
		mAvailableMods = new List<int>();
		for (int i = 0; i < mAllMods.Count; i++)
		{
			ModInfo modInfo = mAllMods[i];
			modBox.Items.Add(PopulateListItem(modInfo));
			if (IsBaseMod(modInfo))
			{
				modBox.ItemIndex = i;
			}
			else if (modInfo.IsAddon && modBox.ItemIndex != 0 && i != 0)
			{
				mAvailableMods.Add(i);
				mAvailableBox.Items.Add(PopulateListItem(modInfo));
			}
		}
		for (int i = 1; i < mWorldOptions.ModFolders.Count; i++)
		{
			int index = GetIndex(mWorldOptions.ModFolders[i]);
			if (index > -1)
			{
				int num = mAvailableMods.IndexOf(index);
				if (num > -1)
				{
					mAvailableMods.RemoveAt(num);
					mAvailableBox.Items.RemoveAt(num);
				}
				mSelectedMods.Add(index);
				mSelectedBox.Items.Add(PopulateListItem(mAllMods[index]));
			}
		}
		ModInfo modInfo2 = mAllMods[modBox.ItemIndex];
		mWorldOptions.SetBaseMod(new ModFolder(modInfo2.Folder, modInfo2.WorkshopItemID));
		modBox.ItemIndexChanged += delegate
		{
			if (modBox.ItemIndex >= 0 && modBox.ItemIndex < mAllMods.Count)
			{
				ModInfo modInfo3 = mAllMods[modBox.ItemIndex];
				mWorldOptions.SetBaseMod(new ModFolder(modInfo3.Folder, modInfo3.WorkshopItemID));
				mAvailableMods.Clear();
				mAvailableBox.Items.Clear();
				mSelectedMods.Clear();
				mSelectedBox.Items.Clear();
				if (modBox.ItemIndex != 0)
				{
					for (int j = 1; j < mAllMods.Count; j++)
					{
						ModInfo modInfo4 = mAllMods[j];
						if (!IsBaseMod(modInfo4) && modInfo4.IsAddon)
						{
							mAvailableMods.Add(j);
							mAvailableBox.Items.Add(PopulateListItem(modInfo4));
						}
					}
				}
			}
		};
		mSelectedBox.DoubleClick += delegate
		{
			if (mSelectedBox.ItemIndex >= 0 && mSelectedBox.ItemIndex < mSelectedMods.Count)
			{
				int num3 = mSelectedMods[mSelectedBox.ItemIndex];
				mAvailableMods.Add(num3);
				mAvailableBox.Items.Add(PopulateListItem(mAllMods[num3]));
				mSelectedMods.RemoveAt(mSelectedBox.ItemIndex);
				mSelectedBox.Items.RemoveAt(mSelectedBox.ItemIndex);
			}
		};
		mAvailableBox.DoubleClick += delegate
		{
			if (mAvailableBox.ItemIndex >= 0 && mAvailableBox.ItemIndex < mAvailableMods.Count)
			{
				int num2 = mAvailableMods[mAvailableBox.ItemIndex];
				mSelectedMods.Add(num2);
				mSelectedBox.Items.Add(PopulateListItem(mAllMods[num2]));
				mAvailableMods.RemoveAt(mAvailableBox.ItemIndex);
				mAvailableBox.Items.RemoveAt(mAvailableBox.ItemIndex);
			}
		};
	}

	private ListItem PopulateListItem(ModInfo modInfo)
	{
		if (modInfo.Name != "")
		{
			return new ListItem(modInfo.Name, modInfo.Description);
		}
		if (modInfo.WorkshopItemID != 0)
		{
			return new ListItem(modInfo.WorkshopItemID.ToString(), modInfo.Description);
		}
		return new ListItem(modInfo.Folder, modInfo.Description);
	}

	private List<ModInfo> BuildModInfo()
	{
		List<ModInfo> list = new List<ModInfo>();
		list.Add(new ModInfo("", "None", "", 0uL));
		GnomanEmpire.Instance.SteamManager.GetSubscribedItems();
		foreach (string modFolder in GnomanEmpire.Instance.SteamManager.ModFolders)
		{
			string path = modFolder + "/settings.ini";
			string text = "";
			string description = "";
			if (File.Exists(path))
			{
				ParseSettingsFile(path, out text, out description);
			}
			ModInfo modInfo = new ModInfo(modFolder, text, description, GetWorkshopIDFromFolder(modFolder));
			modInfo.IsAddon = IsAddonMod(modFolder);
			list.Add(modInfo);
		}
		if (!Directory.Exists("Mods"))
		{
			return list;
		}
		string[] directories = Directory.GetDirectories("Mods");
		string[] array = directories;
		foreach (string current in array)
		{
			string path = current + "/settings.ini";
			string text = "";
			string description = "";
			if (File.Exists(path))
			{
				ParseSettingsFile(path, out text, out description);
			}
			ModInfo modInfo = new ModInfo(current.Replace("Mods/", ""), text, description, 0uL);
			modInfo.IsAddon = IsAddonMod(current);
			list.Add(modInfo);
		}
		return list;
	}

	private ulong GetWorkshopIDFromFolder(string folder)
	{
		string s = folder.Substring(folder.LastIndexOf('/') + 1);
		if (ulong.TryParse(s, out var result))
		{
			return result;
		}
		return 0uL;
	}

	private bool IsAddonMod(string path)
	{
		string text = path + "/";
		return !Directory.Exists(text + "Data") && !Directory.Exists(text + "Sprites") && Directory.Exists(text + "Included Mods");
	}

	private void ParseSettingsFile(string path, out string name, out string description)
	{
		name = "";
		description = "";
		using StreamReader streamReader = new StreamReader(path);
		while (streamReader.Peek() != -1)
		{
			string[] array = streamReader.ReadLine().Split(new char[1] { '=' }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length == 0)
			{
				continue;
			}
			switch (array[0].Trim())
			{
			case "Name":
				if (array.Length > 1)
				{
					string[] array2 = array[1].Split(new char[1] { '"' }, StringSplitOptions.RemoveEmptyEntries);
					if (array2.Length > 0)
					{
						name = array2[0].Trim();
					}
				}
				break;
			case "Description":
				if (array.Length > 1)
				{
					string[] array2 = array[1].Split(new char[1] { '"' }, StringSplitOptions.RemoveEmptyEntries);
					if (array2.Length > 0)
					{
						description = array2[0].Trim();
					}
				}
				break;
			}
		}
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		if (disposing)
		{
			GnomanEmpire.Instance.Graphics.DeviceReset -= Graphics_DeviceReset;
		}
	}

	private void CenterPanel()
	{
#if ANDROID
		int width = Math.Min(Manager.TargetWidth - 8, 420);
		int height = Math.Max(120, Manager.TargetHeight - 12);
		mControlPanel.Width = width;
		mControlPanel.Height = height;
		mControlPanel.Left = (Manager.TargetWidth - width) / 2;
		mControlPanel.Top = 6;
		mControlPanel.AutoScroll = true;
		mControlPanel.HorizontalScrollBarEnabled = false;
		MobileLayout.Reflow(mControlPanel);
#else
		mControlPanel.Left = (Width - mControlPanel.Width) / 2;
		mControlPanel.Top = (Height - mControlPanel.Height) / 2;
#endif
	}

	private void Graphics_DeviceReset(object sender, System.EventArgs e)
	{
		Width = Manager.ScreenWidth;
		Height = Manager.ScreenHeight;
		CenterPanel();
	}

	private void OnBack(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		foreach (int mSelectedMod in mSelectedMods)
		{
			ModInfo modInfo = mAllMods[mSelectedMod];
			mWorldOptions.ModFolders.Add(new ModFolder(modInfo.Folder, modInfo.WorkshopItemID));
		}
		GnomanEmpire.Instance.GuiManager.MenuStack.PopWindow();
	}
}
