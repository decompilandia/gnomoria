using System;
using System.Collections.Generic;
using System.IO;
using Game.Common;
using Game.GUI.Controls;
using Microsoft.Xna.Framework;
using Steamworks;

namespace Game.GUI;

public class SteamWorkshopMenu : Panel
{
	private Panel mControlPanel;

	private ComboBox mModBox;

	private TextBox mNameBox;

	private TextBox mDescriptionBox;

	private ComboBox mVisibilityBox;

	private Button mCreateButton;

	private List<string> mWorkshopFolders;

	private SteamWorkshopItem mWorkshopItem = null;

	protected CallResult<CreateItemResult_t> mCreateItemResult;

	private CallResult<SteamUGCRequestUGCDetailsResult_t> mUGCDetailsCallResult;

	public SteamWorkshopMenu(Manager manager)
		: base(manager)
	{
		Init();
		Width = Manager.ScreenWidth;
		Height = Manager.ScreenHeight;
		Color = Color.Transparent;
		mControlPanel = new RaisedPanel(Manager);
		mControlPanel.Width = 400;
		mControlPanel.Height = 0;
		Add(mControlPanel);
		mWorkshopFolders = new List<string>();
		Label label = CreateLabel("Mod Folder");
		label.Width = 150;
		mControlPanel.Add(label);
		mModBox = new ComboBox(Manager);
		mModBox.Init();
		mModBox.Left = label.Left + label.Width + label.Margins.Right + mModBox.Margins.Left;
		mModBox.Width = mControlPanel.ClientWidth - mModBox.Left - mModBox.Margins.Right;
		mModBox.Top = label.Top;
		PopulateFolderList(mModBox);
		mControlPanel.Add(mModBox);
		Label label2 = CreateLabel("Name");
		label2.Width = 150;
		mControlPanel.Add(label2);
		mNameBox = new TextBox(Manager);
		mNameBox.Init();
		mNameBox.Left = label2.Left + label2.Width + label2.Margins.Right + mNameBox.Margins.Left;
		mNameBox.Width = mControlPanel.ClientWidth - mNameBox.Left - mNameBox.Margins.Right;
		mNameBox.Top = label2.Top;
		mControlPanel.Add(mNameBox);
		Label label3 = CreateLabel("Description");
		label3.Width = 150;
		mControlPanel.Add(label3);
		mDescriptionBox = new TextBox(Manager);
		mDescriptionBox.Init();
		mDescriptionBox.Left = label3.Left + label3.Width + label3.Margins.Right + mDescriptionBox.Margins.Left;
		mDescriptionBox.Width = mControlPanel.ClientWidth - mDescriptionBox.Left - mDescriptionBox.Margins.Right;
		mDescriptionBox.Top = label3.Top;
		mControlPanel.Add(mDescriptionBox);
		Label label4 = CreateLabel("Visibility");
		label4.Width = 150;
		mControlPanel.Add(label4);
		mVisibilityBox = new ComboBox(Manager);
		mVisibilityBox.Init();
		mVisibilityBox.Left = label4.Left + label4.Width + label4.Margins.Right + mVisibilityBox.Margins.Left;
		mVisibilityBox.Width = mControlPanel.ClientWidth - mVisibilityBox.Left - mVisibilityBox.Margins.Right;
		mVisibilityBox.Top = label4.Top;
		mVisibilityBox.Items.Add("Public");
		mVisibilityBox.Items.Add("Private");
		mVisibilityBox.Items.Add("Friends Only");
		mControlPanel.Add(mVisibilityBox);
		mControlPanel.Height += label4.Margins.Bottom * 2;
		Button button = CreateButton("Back");
		button.Width = 60;
		button.Left = button.Margins.Left;
		button.Click += OnBack;
		mControlPanel.Add(button);
		mCreateButton = new Button(Manager);
		mCreateButton.Init();
		mCreateButton.Margins = new Margins(3, 3, 3, 3);
		mCreateButton.Top = button.Top;
		mCreateButton.Width = 100;
		mCreateButton.Left = mControlPanel.ClientWidth - mCreateButton.Width - mCreateButton.Margins.Right;
		mCreateButton.Text = "Create";
		Button button2 = mCreateButton;
		Game.GUI.Controls.EventHandler value = delegate
		{
			if (mModBox.ItemIndex >= 0 && mModBox.ItemIndex < mWorkshopFolders.Count)
			{
				if (mWorkshopItem == null)
				{
					mModBox.Enabled = false;
					mNameBox.Enabled = false;
					mDescriptionBox.Enabled = false;
					mVisibilityBox.Enabled = false;
					mCreateButton.Enabled = false;
					mCreateItemResult = CallResult<CreateItemResult_t>.Create(OnItemCreated);
					mCreateItemResult.Set(SteamUGC.CreateItem(SteamManager.GnomoriaAppID, EWorkshopFileType.k_EWorkshopFileTypeFirst));
				}
				else
				{
					UpdateWorkshopItem();
				}
			}
		};
		button2.Click += value;
		mControlPanel.Add(mCreateButton);
		mModBox.ItemIndexChanged += delegate
		{
			if (mModBox.ItemIndex >= 0 && mModBox.ItemIndex < mWorkshopFolders.Count)
			{
				if (!IsNewMod(mWorkshopFolders[mModBox.ItemIndex], out var workshopitemid))
				{
					mModBox.Enabled = false;
					mNameBox.Enabled = false;
					mDescriptionBox.Enabled = false;
					mVisibilityBox.Enabled = false;
					mCreateButton.Enabled = false;
					mUGCDetailsCallResult = CallResult<SteamUGCRequestUGCDetailsResult_t>.Create(OnRequestUGCDetails);
					mUGCDetailsCallResult.Set(SteamUGC.RequestUGCDetails(new PublishedFileId_t(workshopitemid), 60u));
				}
				else
				{
					mCreateButton.Text = "Create";
					mNameBox.Text = "Mod Name";
					mDescriptionBox.Text = "Mod Description";
					mVisibilityBox.ItemIndex = 1;
					mWorkshopItem = null;
				}
			}
		};
		mModBox.ItemIndex = 0;
		mControlPanel.Height += mControlPanel.ClientMargins.Bottom + button.Margins.Bottom;
		GnomanEmpire.Instance.GuiManager.Add(this);
		CenterPanel();
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		if (disposing)
		{
			GnomanEmpire.Instance.Graphics.DeviceReset -= Graphics_DeviceReset;
			mControlPanel = null;
		}
	}

	private Button CreateButton(string text)
	{
		Button button = new Button(Manager);
		button.Init();
		button.Top = mControlPanel.Height;
		button.Width = mControlPanel.Width;
		button.Margins = new Margins(3, 3, 3, 3);
		button.Text = text;
		mControlPanel.Height += button.Height + 6;
		return button;
	}

	private Label CreateLabel(string text)
	{
		Label label = new Label(Manager);
		label.Init();
		label.Margins = new Margins(3, 3, 3, 3);
		label.Top = mControlPanel.Height + label.Margins.Top;
		label.Left = label.Margins.Left;
		label.Width = mControlPanel.Width;
		label.Text = text;
		mControlPanel.Height += label.Height + label.Margins.Bottom;
		return label;
	}

	private void CenterPanel()
	{
		mControlPanel.Left = (Width - mControlPanel.Width) / 2;
		mControlPanel.Top = (Height - mControlPanel.Height) / 2;
	}

	private void Graphics_DeviceReset(object sender, System.EventArgs e)
	{
		Width = Manager.ScreenWidth;
		Height = Manager.ScreenHeight;
		CenterPanel();
	}

	private void PopulateFolderList(ComboBox folderBox)
	{
		folderBox.Items.Clear();
		mWorkshopFolders.Clear();
		if (Directory.Exists("Steam Workshop"))
		{
			string[] directories = Directory.GetDirectories("Steam Workshop");
			string[] array = directories;
			foreach (string text in array)
			{
				folderBox.Items.Add(text.Substring(text.LastIndexOf('\\') + 1));
				mWorkshopFolders.Add(text);
			}
		}
	}

	private bool IsNewMod(string folder, out ulong workshopitemid)
	{
		workshopitemid = 0uL;
		string path = folder + "\\workshopitemid.ini";
		if (!File.Exists(path))
		{
			return true;
		}
		using StreamReader streamReader = new StreamReader(path);
		return !ulong.TryParse(streamReader.ReadLine(), out workshopitemid);
	}

	private void OnItemCreated(CreateItemResult_t itemResult, bool IOFailure)
	{
		mModBox.Enabled = true;
		mNameBox.Enabled = true;
		mDescriptionBox.Enabled = true;
		mVisibilityBox.Enabled = true;
		mCreateButton.Enabled = true;
		if (IOFailure)
		{
			ShowError("IO Failure");
			return;
		}
		switch (itemResult.m_eResult)
		{
		case EResult.k_EResultInsufficientPrivilege:
			ShowError("This user is currently banned in the community.");
			return;
		case EResult.k_EResultTimeout:
			ShowError("Operation timed out.");
			return;
		case EResult.k_EResultNotLoggedOn:
			ShowError("The user is not currently logged into Steam.");
			return;
		}
		if (itemResult.m_bUserNeedsToAcceptWorkshopLegalAgreement)
		{
			SteamFriends.ActivateGameOverlayToWebPage($"steam://url/CommunityFilePage/{(ulong)itemResult.m_nPublishedFileId}");
		}
		using (StreamWriter streamWriter = new StreamWriter(mWorkshopFolders[mModBox.ItemIndex] + "\\workshopitemid.ini"))
		{
			streamWriter.WriteLine((ulong)itemResult.m_nPublishedFileId);
		}
		mWorkshopItem = new SteamWorkshopItem(itemResult.m_nPublishedFileId);
		UpdateWorkshopItem();
	}

	private void ShowError(string error)
	{
		GnomanEmpire.Instance.GuiManager.MenuStack.PushWindow(new ErrorCreatingWorkshopItemMenu(GnomanEmpire.Instance.GuiManager.Manager, error));
	}

	private void UpdateWorkshopItem()
	{
		if (mWorkshopItem != null)
		{
			mWorkshopItem.SetItemTitle(mNameBox.Text);
			mWorkshopItem.SetItemDescription(mDescriptionBox.Text);
			switch (mVisibilityBox.ItemIndex)
			{
			case 0:
				mWorkshopItem.SetItemVisibility(ERemoteStoragePublishedFileVisibility.k_ERemoteStoragePublishedFileVisibilityPublic);
				break;
			case 1:
				mWorkshopItem.SetItemVisibility(ERemoteStoragePublishedFileVisibility.k_ERemoteStoragePublishedFileVisibilityPrivate);
				break;
			case 2:
				mWorkshopItem.SetItemVisibility(ERemoteStoragePublishedFileVisibility.k_ERemoteStoragePublishedFileVisibilityFriendsOnly);
				break;
			}
			string fullPath = Path.GetFullPath(mWorkshopFolders[mModBox.ItemIndex]);
			mWorkshopItem.SetItemContent(fullPath + "\\Mod Files");
			string text = fullPath + "\\preview.png";
			if (File.Exists(text))
			{
				mWorkshopItem.SetItemPreview(text);
			}
			GnomanEmpire.Instance.GuiManager.MenuStack.PushWindow(new UploadSteamWorkshopItemMenu(GnomanEmpire.Instance.GuiManager.Manager, mWorkshopItem));
		}
	}

	private void OnRequestUGCDetails(SteamUGCRequestUGCDetailsResult_t detailsResult, bool IOFailure)
	{
		mWorkshopItem = null;
		mModBox.Enabled = true;
		mNameBox.Enabled = true;
		mDescriptionBox.Enabled = true;
		mVisibilityBox.Enabled = true;
		mCreateButton.Enabled = true;
		if (!IOFailure && detailsResult.m_details.m_eResult == EResult.k_EResultOK)
		{
			mCreateButton.Text = "Update";
			mNameBox.Text = detailsResult.m_details.m_rgchTitle;
			mDescriptionBox.Text = detailsResult.m_details.m_rgchDescription;
			switch (detailsResult.m_details.m_eVisibility)
			{
			case ERemoteStoragePublishedFileVisibility.k_ERemoteStoragePublishedFileVisibilityPublic:
				mVisibilityBox.ItemIndex = 0;
				break;
			case ERemoteStoragePublishedFileVisibility.k_ERemoteStoragePublishedFileVisibilityPrivate:
				mVisibilityBox.ItemIndex = 1;
				break;
			case ERemoteStoragePublishedFileVisibility.k_ERemoteStoragePublishedFileVisibilityFriendsOnly:
				mVisibilityBox.ItemIndex = 2;
				break;
			}
			mWorkshopItem = new SteamWorkshopItem(detailsResult.m_details.m_nPublishedFileId);
		}
	}

	private void OnBack(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		GnomanEmpire.Instance.GuiManager.MenuStack.PopWindow();
	}
}
