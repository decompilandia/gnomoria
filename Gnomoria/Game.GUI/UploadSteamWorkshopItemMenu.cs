using System;
using Game.Common;
using Game.GUI.Controls;
using Microsoft.Xna.Framework;
using Steamworks;

namespace Game.GUI;

public class UploadSteamWorkshopItemMenu : Panel
{
	private Panel mControlPanel;

	private Label mStatusLabel;

	private SteamWorkshopItem mWorkshopItem = null;

	protected CallResult<SubmitItemUpdateResult_t> mSubmitItemUpdateResult;

	public UploadSteamWorkshopItemMenu(Manager manager, SteamWorkshopItem workshopItem)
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
		mWorkshopItem = workshopItem;
		mSubmitItemUpdateResult = CallResult<SubmitItemUpdateResult_t>.Create(OnSubmitItemUpdate);
		mSubmitItemUpdateResult.Set(mWorkshopItem.SubmitItemUpdate(""));
		Label label = CreateLabel("Status:");
		label.Width = 150;
		mControlPanel.Add(label);
		mStatusLabel = new Label(Manager);
		mStatusLabel.Init();
		mStatusLabel.Left = label.Left + label.Width + label.Margins.Right + mStatusLabel.Margins.Left;
		mStatusLabel.Width = mControlPanel.ClientWidth - mStatusLabel.Left - mStatusLabel.Margins.Right;
		mStatusLabel.Top = label.Top;
		mControlPanel.Add(mStatusLabel);
		Button button = CreateButton("Back");
		button.Width = 60;
		button.Left = button.Margins.Left;
		button.Click += OnBack;
		mControlPanel.Add(button);
		mControlPanel.Height += mControlPanel.ClientMargins.Bottom + button.Margins.Bottom;
		GnomanEmpire.Instance.GuiManager.Add(this);
		CenterPanel();
	}

	protected internal override void Update(GameTime gameTime)
	{
		base.Update(gameTime);
		if (mWorkshopItem != null)
		{
			string arg = "";
			ulong processed;
			ulong total;
			switch (mWorkshopItem.ItemUpdateStatus(out processed, out total))
			{
			case EItemUpdateStatus.k_EItemUpdateStatusPreparingContent:
				arg = "Preparing Content";
				break;
			case EItemUpdateStatus.k_EItemUpdateStatusUploadingContent:
				arg = "Uploading Content";
				break;
			case EItemUpdateStatus.k_EItemUpdateStatusUploadingPreviewFile:
				arg = "Uploading Preview File";
				break;
			case EItemUpdateStatus.k_EItemUpdateStatusCommittingChanges:
				arg = "Committing Changes";
				break;
			}
			if (total == 0)
			{
				mStatusLabel.Text = arg;
			}
			else
			{
				mStatusLabel.Text = $"{arg} {(int)((float)(processed / total) * 100f)}%";
			}
		}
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

	private void OnSubmitItemUpdate(SubmitItemUpdateResult_t itemResult, bool IOFailure)
	{
		mWorkshopItem = null;
		if (IOFailure)
		{
			mStatusLabel.Text = "Failed";
		}
		else if (itemResult.m_eResult == EResult.k_EResultOK)
		{
			mStatusLabel.Text = "Completed";
		}
		else
		{
			mStatusLabel.Text = "Failed";
		}
	}

	private void OnBack(object sender, Game.GUI.Controls.EventArgs eventArgs)
	{
		GnomanEmpire.Instance.GuiManager.MenuStack.PopWindow();
	}
}
