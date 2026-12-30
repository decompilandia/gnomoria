using System;
using System.Collections.Generic;
using System.Linq;
using Game.Common;
using Game.GUI.Controls;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class LoadGameMenu : Panel
{
	private Panel mControlsPanel;

	private bool mFallenKingdom;

	public LoadGameMenu(Manager manager, bool fallenKingdom = false)
		: base(manager)
	{
		Init();
		Width = Manager.ScreenWidth;
		Height = Manager.ScreenHeight;
		Color = Color.Transparent;
		GnomanEmpire.Instance.GuiManager.Add(this);
		mFallenKingdom = fallenKingdom;
		CreateControls();
		CenterPanel();
		GnomanEmpire.Instance.Graphics.DeviceReset += Graphics_DeviceReset;
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		if (disposing)
		{
			GnomanEmpire.Instance.Graphics.DeviceReset -= Graphics_DeviceReset;
		}
	}

	private void CreateControls()
	{
		mControlsPanel = new RaisedPanel(Manager);
		mControlsPanel.Init();
#if ANDROID
		mControlsPanel.Width = Math.Min(Manager.TargetWidth - 8, 420);
		mControlsPanel.AutoScroll = true;
		mControlsPanel.HorizontalScrollBarEnabled = false;
#endif
		Add(mControlsPanel);
		ListBox gameSaveList = new ListBox(Manager);
		gameSaveList.Init();
		gameSaveList.Top = gameSaveList.Margins.Top;
		gameSaveList.Left = gameSaveList.Margins.Left;
		gameSaveList.Width = 300;
		gameSaveList.Height = 200;
#if ANDROID
		gameSaveList.Left = 4;
		gameSaveList.Top = 4;
		gameSaveList.Width = Math.Max(120, mControlsPanel.ClientWidth - 20);
		gameSaveList.Height = Math.Min(170, Math.Max(90, Manager.TargetHeight / 3));
#endif
		gameSaveList.HideSelection = false;
		List<string> fileNameList = new List<string>();
		Dictionary<string, GameSaveHeader> saveFiles = GnomanEmpire.Instance.SaveFileHeaders(mFallenKingdom);
		IOrderedEnumerable<KeyValuePair<string, GameSaveHeader>> orderedEnumerable = saveFiles.OrderByDescending((KeyValuePair<string, GameSaveHeader> kv) => kv.Value.LastPlayed);
		foreach (KeyValuePair<string, GameSaveHeader> item in orderedEnumerable)
		{
			fileNameList.Add(item.Key);
			gameSaveList.Items.Add(item.Value.FactionName);
		}
		mControlsPanel.Add(gameSaveList);
		LoweredPanel loweredPanel = new LoweredPanel(Manager);
		loweredPanel.Init();
		loweredPanel.Top = loweredPanel.Margins.Top;
		loweredPanel.Left = gameSaveList.Left + gameSaveList.Width + gameSaveList.Margins.Right + loweredPanel.Margins.Left;
		loweredPanel.Width = 300;
		loweredPanel.Height = 200;
#if ANDROID
		loweredPanel.Left = 4;
		loweredPanel.Top = gameSaveList.Top + gameSaveList.Height + 8;
		loweredPanel.Width = Math.Max(120, mControlsPanel.ClientWidth - 20);
		loweredPanel.Height = 110;
#endif
		mControlsPanel.Add(loweredPanel);
		Label factionName = new Label(Manager);
		factionName.Init();
		factionName.Top = factionName.Margins.Top;
		factionName.Left = factionName.Margins.Left;
		factionName.Height = 16;
		factionName.Width = loweredPanel.ClientWidth - factionName.Margins.Horizontal;
		factionName.Text = "";
		loweredPanel.Add(factionName);
		Label dayLabel = new Label(Manager);
		dayLabel.Init();
		dayLabel.Left = dayLabel.Margins.Left;
		dayLabel.Height = 16;
		dayLabel.Width = loweredPanel.Width - dayLabel.Margins.Horizontal;
		dayLabel.Top = factionName.Top + factionName.Height;
		dayLabel.Text = "";
		loweredPanel.Add(dayLabel);
		Label lastPlayedLabel = new Label(Manager);
		lastPlayedLabel.Init();
		lastPlayedLabel.Left = lastPlayedLabel.Margins.Left;
		lastPlayedLabel.Width = loweredPanel.Width - lastPlayedLabel.Margins.Horizontal;
		lastPlayedLabel.Top = dayLabel.Top + dayLabel.Height + dayLabel.Margins.Bottom + lastPlayedLabel.Margins.Top;
		lastPlayedLabel.Text = "";
		loweredPanel.Add(lastPlayedLabel);
		Label modLabel = new Label(Manager);
		modLabel.Init();
		modLabel.Left = modLabel.Margins.Left;
		modLabel.Width = loweredPanel.Width - modLabel.Margins.Horizontal;
		modLabel.Top = lastPlayedLabel.Top + lastPlayedLabel.Height;
		modLabel.Text = "";
		loweredPanel.Add(modLabel);
		gameSaveList.ItemIndexChanged += delegate
		{
			if (gameSaveList.ItemIndex == -1 || gameSaveList.ItemIndex >= fileNameList.Count)
			{
				factionName.Text = "";
				dayLabel.Text = "";
				lastPlayedLabel.Text = "";
				modLabel.Text = "";
			}
			else
			{
				GameSaveHeader gameSaveHeader = saveFiles[fileNameList[gameSaveList.ItemIndex]];
				factionName.Text = gameSaveHeader.FactionName;
				dayLabel.Text = Region.DayString(gameSaveHeader.Day);
				lastPlayedLabel.Text = string.Format("Last played: {0}", gameSaveHeader.LastPlayed.ToString("g"));
				ModFolder modFolder = gameSaveHeader.ModFolders[0];
				if (modFolder.Folder != "")
				{
					string text = "";
					string arg = modFolder.Folder;
					string description;
					string folderPath;
					if (modFolder.SteamWorkshopItemID == 0)
					{
						GameDefs.ParseSettingsFile(GameDefs.GenerateFilePath("settings.ini", "Mods/" + modFolder.Folder, addExtension: false, 0uL), out text, out description);
					}
					else if (GnomanEmpire.Instance.SteamManager.GetFolderPath(modFolder.SteamWorkshopItemID, out folderPath))
					{
						GameDefs.ParseSettingsFile(folderPath + "//settings.ini", out text, out description);
					}
					else
					{
						arg = modFolder.SteamWorkshopItemID.ToString();
					}
					if (text != "")
					{
						modLabel.Text = $"Mod: {text}";
					}
					else
					{
						modLabel.Text = $"Mod: {arg}";
					}
				}
				else
				{
					modLabel.Text = "";
				}
			}
		};
		if (fileNameList.Count > 0)
		{
			gameSaveList.ItemIndex = 0;
		}
		Button button = new Button(Manager);
		button.Init();
		button.Width = 100;
		button.Top = gameSaveList.Top + gameSaveList.Height + gameSaveList.Margins.Bottom + button.Margins.Top;
		button.Text = "Back";
		button.Click += OnBack;
		mControlsPanel.Add(button);
		Button button2 = new Button(Manager);
		button2.Init();
		button2.Width = 100;
		button2.Top = button.Top;
		button2.Left = loweredPanel.Left + loweredPanel.Width - button2.Width;
		button2.Text = "Load";
		button2.Click += delegate
		{
			if (gameSaveList.ItemIndex != -1)
			{
				GnomanEmpire.Instance.StartLoadingGame(fileNameList[gameSaveList.ItemIndex], mFallenKingdom);
			}
		};
		mControlsPanel.Add(button2);
		Button button3 = new Button(Manager);
		button3.Init();
		button3.Width = 100;
		button3.Top = button.Top;
		button3.Left = button2.Left - button2.Margins.Left - button3.Width - button3.Margins.Right;
		button3.Text = "Delete";
		button3.Click += delegate
		{
			if (gameSaveList.ItemIndex != -1)
			{
				DeleteConfirmationDialog dialog = new DeleteConfirmationDialog(Manager, factionName.Text);
				dialog.ShowModal();
				dialog.Closing += delegate
				{
					if (dialog.Delete)
					{
						GnomanEmpire.Instance.DeleteSave(fileNameList[gameSaveList.ItemIndex], mFallenKingdom);
						fileNameList.RemoveAt(gameSaveList.ItemIndex);
						gameSaveList.Items.RemoveAt(gameSaveList.ItemIndex);
						gameSaveList.ItemIndex = Math.Min(gameSaveList.ItemIndex, gameSaveList.Items.Count - 1);
					}
				};
			}
		};
		mControlsPanel.Add(button3);
		mControlsPanel.Width = loweredPanel.Left + loweredPanel.Width + mControlsPanel.ClientMargins.Horizontal + gameSaveList.Margins.Right;
		mControlsPanel.Height = button2.Top + button2.Height + button2.Margins.Bottom + mControlsPanel.ClientMargins.Vertical;
#if ANDROID
		int mobileWidth = Math.Min(Manager.TargetWidth - 8, 420);
		mControlsPanel.Width = mobileWidth;
		int mobileContentWidth = Math.Max(120, mControlsPanel.ClientWidth - 20);
		int rowY = loweredPanel.Top + loweredPanel.Height + 10;
		button.Text = "Back";
		button.Left = 4;
		button.Top = rowY;
		button.Width = mobileContentWidth;
		button.Height = 38;
		rowY += button.Height + 8;
		button2.Left = 4;
		button2.Top = rowY;
		button2.Width = mobileContentWidth;
		button2.Height = 38;
		rowY += button2.Height + 8;
		button3.Left = 4;
		button3.Top = rowY;
		button3.Width = mobileContentWidth;
		button3.Height = 38;
		rowY += button3.Height + 10;
		mControlsPanel.Height = Math.Min(rowY, Manager.TargetHeight - 12);
		mControlsPanel.RefreshScrolling();
#endif
	}

	private void CenterPanel()
	{
#if ANDROID
		mControlsPanel.Width = Math.Min(Manager.TargetWidth - 8, 420);
		int availableHeight = Math.Max(160, Manager.TargetHeight - 12);
		mControlsPanel.Height = Math.Min(Math.Max(mControlsPanel.Height, 240), availableHeight);
		mControlsPanel.Left = (Width - mControlsPanel.Width) / 2;
		mControlsPanel.Top = (Height - mControlsPanel.Height) / 2;
		mControlsPanel.AutoScroll = true;
		mControlsPanel.HorizontalScrollBarEnabled = false;
		MobileLayout.Reflow(mControlsPanel);
#else
		mControlsPanel.Left = (Width - mControlsPanel.Width) / 2;
		mControlsPanel.Top = (Height - mControlsPanel.Height) / 2;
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
		GnomanEmpire.Instance.GuiManager.MenuStack.PopWindow();
	}
}
