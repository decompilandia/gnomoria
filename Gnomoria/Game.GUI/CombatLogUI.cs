using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Game.GUI.Controls;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Game.GUI;

public class CombatLogUI : TabbedWindowPanel
{
	private ComboBox mFilterBox;

	private LoweredPanel mReportPanel;

	private LoweredPanel mLogPanel;

	private List<MultilineLabel> mCombatMessages;

	private TextButton mSelectedReport;

	private CombatReport mSelectedCombatReport;

	private Button mClearButton;

	private Button mSaveButton;

	private List<uint> mIndexToDay;

	private List<Control> mButtons;

	public Button ClearButton => mClearButton;

	public Button SaveButton => mSaveButton;

	public CombatLogUI(Manager manager)
		: base(manager)
	{
		mIndexToDay = new List<uint>();
	}

	public override void SetupPanel()
	{
		mCombatMessages = new List<MultilineLabel>();
		mButtons = new List<Control>();
		mSelectedCombatReport = null;
		mFilterBox = new ComboBox(Manager);
		mFilterBox.Init();
		mFilterBox.ReadOnly = true;
		mFilterBox.Left = mFilterBox.Margins.Left;
		mFilterBox.Top = mFilterBox.Margins.Top;
		mFilterBox.Height = 24;
		mFilterBox.Width = 250;
		mFilterBox.ListBox.Width = 300;
		NotificationManager notifyMan = GnomanEmpire.Instance.World.NotificationManager;
		mClearButton = new Button(Manager);
		mClearButton.Init();
		mClearButton.Text = "Clear";
		mClearButton.Left = mClearButton.Margins.Left;
		mClearButton.Top = mFilterBox.Top + mFilterBox.Height + mFilterBox.Margins.Bottom + mClearButton.Margins.Top;
		mClearButton.Width = 125 - mClearButton.Margins.Left - mClearButton.Margins.Right;
		mClearButton.Click += delegate
		{
			if (mFilterBox.ItemIndex > 0 && mSelectedReport != null)
			{
				int num4 = -1;
				for (int i = 0; i < mButtons.Count; i++)
				{
					Control control = mButtons[i];
					if (control == mSelectedReport)
					{
						num4 = i;
						break;
					}
					if (control is TreeView)
					{
						TreeView treeView = control as TreeView;
						if (treeView.MainControl == mSelectedReport)
						{
							num4 = i;
							break;
						}
					}
				}
				if (notifyMan.RemoveCombatReport(mSelectedCombatReport, mIndexToDay[mFilterBox.ItemIndex - 1]))
				{
					BuildFilterList();
					mFilterBox.ItemIndex = 0;
				}
				else
				{
					mFilterBox.ItemIndex = mFilterBox.ItemIndex;
					if (num4 != -1)
					{
						num4 = Math.Min(num4, mButtons.Count - 1);
						if (mButtons[num4] is TextButton)
						{
							mButtons[num4].SendMessage(Message.Click, new MouseEventArgs(default(MouseState), MouseButton.None, 0, Point.Zero));
						}
						else
						{
							TreeView treeView = mButtons[num4] as TreeView;
							treeView.MainControl.SendMessage(Message.Click, new MouseEventArgs(default(MouseState), MouseButton.None, 0, Point.Zero));
						}
					}
				}
			}
		};
		Add(mClearButton);
		mSaveButton = new Button(Manager);
		mSaveButton.Init();
		mSaveButton.Text = "Save";
		mSaveButton.Left = mClearButton.Left + mClearButton.Width + mClearButton.Margins.Left + mClearButton.Margins.Right;
		mSaveButton.Top = mClearButton.Top;
		mSaveButton.Width = mClearButton.Width;
		mSaveButton.Click += delegate
		{
			WriteLog();
		};
		Add(SaveButton);
		mReportPanel = new LoweredPanel(Manager);
		mReportPanel.Init();
		mReportPanel.Left = mReportPanel.Margins.Left;
		mReportPanel.Top = mClearButton.Top + mClearButton.Height + mClearButton.Margins.Bottom + mReportPanel.Margins.Top;
		mReportPanel.Width = 250;
		mReportPanel.Height = Height - ClientMargins.Vertical - mReportPanel.Top - mReportPanel.Margins.Bottom;
		mReportPanel.AutoScroll = true;
		mReportPanel.HorizontalScrollBarEnabled = false;
		Add(mReportPanel);
		BuildFilterList();
		Dictionary<uint, List<CombatReport>> combatLog = notifyMan.CombatLog;
		mFilterBox.ItemIndexChanged += delegate
		{
			foreach (Control mButton in mButtons)
			{
				mButton.Dispose();
				mReportPanel.Remove(mButton);
			}
			mButtons.Clear();
			mClearButton.Enabled = false;
			mSaveButton.Enabled = false;
			mSelectedCombatReport = null;
			foreach (MultilineLabel mCombatMessage in mCombatMessages)
			{
				mCombatMessage.Dispose();
				mLogPanel.Remove(mCombatMessage);
			}
			mCombatMessages.Clear();
			if (mFilterBox.ItemIndex == -1 || mFilterBox.ItemIndex > mIndexToDay.Count)
			{
				return;
			}
			Control previousControl = null;
			int num3 = mFilterBox.ItemIndex - 1;
			if (num3 < 0)
			{
				foreach (ActiveCombatReport item in notifyMan.ActiveCombatLog)
				{
					AddCombatReport(item.Report, ref previousControl);
				}
				return;
			}
			uint key = mIndexToDay[num3];
			foreach (CombatReport item2 in combatLog[key])
			{
				AddCombatReport(item2, ref previousControl);
			}
		};
		mFilterBox.ItemIndex = 0;
		Add(mFilterBox);
		mLogPanel = new LoweredPanel(Manager);
		mLogPanel.Init();
		mLogPanel.Left = mReportPanel.Left + mReportPanel.Width + mReportPanel.Margins.Right + mLogPanel.Margins.Left;
		mLogPanel.Top = mLogPanel.Margins.Top;
		mLogPanel.Width = Width - mLogPanel.Left - mLogPanel.Margins.Right;
		mLogPanel.Height = Height - ClientMargins.Vertical - mLogPanel.Top - mLogPanel.Margins.Bottom;
		mLogPanel.AutoScroll = true;
		mLogPanel.HorizontalScrollBarEnabled = false;
		Add(mLogPanel);
		mLogPanel.Resize += delegate
		{
			if (mCombatMessages == null)
			{
				return;
			}
			int num = 0;
			foreach (MultilineLabel mCombatMessage2 in mCombatMessages)
			{
				mCombatMessage2.Width = mLogPanel.ClientWidth - mCombatMessage2.Margins.Horizontal;
				mCombatMessage2.Height = mCombatMessage2.FullHeight;
				num = (mCombatMessage2.Top = num + mCombatMessage2.Margins.Top);
				num += mCombatMessage2.Height + mCombatMessage2.Margins.Bottom;
			}
		};
	}

	private void BuildFilterList()
	{
		mFilterBox.Items.Clear();
		mIndexToDay.Clear();
		mFilterBox.Items.Add("Active");
		NotificationManager notificationManager = GnomanEmpire.Instance.World.NotificationManager;
		Dictionary<uint, List<CombatReport>> combatLog = notificationManager.CombatLog;
		List<uint> list = new List<uint>();
		foreach (KeyValuePair<uint, List<CombatReport>> item in combatLog)
		{
			list.Insert(0, item.Key);
		}
		foreach (uint item2 in list)
		{
			mFilterBox.Items.Add(Region.DayString(item2));
			mIndexToDay.Add(item2);
		}
	}

	private void AddCombatReport(CombatReport report, ref Control previousControl)
	{
		if (report.Messages.Count == 0)
		{
			return;
		}
		Control button;
		if (report.Combatants.Count <= 2)
		{
			button = CreateTextButton(report);
		}
		else
		{
			button = CreateTreeViewButton(report);
		}
		if (previousControl == null)
		{
			button.Top = button.Margins.Top;
		}
		else
		{
			button.Top = previousControl.Top + previousControl.Height + previousControl.Margins.Bottom + button.Margins.Top;
			Control aboveControl = previousControl;
			aboveControl.Resize += delegate
			{
				button.Top = aboveControl.Top + aboveControl.Height + aboveControl.Margins.Bottom + button.Margins.Top;
				mReportPanel.Refresh();
			};
			aboveControl.Move += delegate
			{
				button.Top = aboveControl.Top + aboveControl.Height + aboveControl.Margins.Bottom + button.Margins.Top;
				mReportPanel.Refresh();
			};
		}
		previousControl = button;
		mReportPanel.Add(button);
		mButtons.Add(button);
	}

	private TextButton CreateTextButton(CombatReport report)
	{
		TextButton button = new TextButton(Manager);
		button.Height = 16;
		button.Margins = new Margins(4, 0, 4, 0);
		button.Left = button.Margins.Left;
		button.Width = mReportPanel.ClientWidth - button.Margins.Horizontal;
		button.Alignment = Alignment.MiddleLeft;
		if (report.Combatants.Count == 1)
		{
			button.Text = $"{report.Combatants[0].Name()}";
		}
		else if (report.Combatants.Count == 2)
		{
			button.Text = $"{report.Combatants[0].Name()} vs {report.Combatants[1].Name()}";
		}
		else
		{
			button.Text = $"Group Fight";
		}
		button.Click += delegate
		{
			foreach (MultilineLabel mCombatMessage in mCombatMessages)
			{
				mCombatMessage.Dispose();
				mLogPanel.Remove(mCombatMessage);
			}
			mCombatMessages.Clear();
			if (mSelectedReport != null)
			{
				mSelectedReport.TextColor = Control.UndefinedColor;
			}
			mSelectedReport = button;
			mSelectedReport.TextColor = Color.Yellow;
			if (mFilterBox.ItemIndex > 0)
			{
				mClearButton.Enabled = true;
			}
			mSaveButton.Enabled = true;
			mSelectedCombatReport = report;
			int num = 0;
			List<CombatMessage> messages = report.Messages;
			foreach (CombatMessage item in messages)
			{
				MultilineLabel multilineLabel = new MultilineLabel(Manager);
				multilineLabel.Left = multilineLabel.Margins.Left;
				num = (multilineLabel.Top = num + multilineLabel.Margins.Top);
				multilineLabel.Width = mLogPanel.ClientWidth - multilineLabel.Margins.Horizontal;
				multilineLabel.Anchor = Anchors.Horizontal | Anchors.Top;
				multilineLabel.Text = item.Message;
				multilineLabel.Alignment = Alignment.TopLeft;
				multilineLabel.TextColor = item.MessageColor();
				multilineLabel.Height = multilineLabel.FullHeight;
				num += multilineLabel.Height + multilineLabel.Margins.Bottom;
				mLogPanel.Add(multilineLabel);
				mCombatMessages.Add(multilineLabel);
			}
			if (mCombatMessages.Count > 0)
			{
				mLogPanel.Refresh();
				mLogPanel.ScrollTo(mCombatMessages.Last());
			}
		};
		return button;
	}

	private TreeView CreateTreeViewButton(CombatReport report)
	{
		TreeView treeView = new TreeView(Manager);
		treeView.MainControl = CreateTextButton(report);
		treeView.Width = mReportPanel.ClientWidth - treeView.Margins.Horizontal;
		foreach (CharacterHistory combatant in report.Combatants)
		{
			Label label = new Label(Manager);
			label.Init();
			label.Height = 16;
			label.Margins = new Margins(4, 0, 4, 0);
			label.Width = mReportPanel.ClientWidth - label.Margins.Horizontal;
			label.Text = combatant.Name();
			treeView.AddChild(label);
		}
		return treeView;
	}

	private void WriteLog()
	{
		uint num = ((mFilterBox.ItemIndex == 0) ? GnomanEmpire.Instance.Region.Day : mIndexToDay[mFilterBox.ItemIndex - 1]);
		string text = GnomanEmpire.SaveFolderPath("CombatLogs\\");
		string text2 = $"{GnomanEmpire.Instance.World.AIDirector.PlayerFaction.Name} - Day {num} - Log ";
		string[] files = Directory.GetFiles(text, text2 + "*");
		int num2 = 1;
		string[] array = files;
		foreach (string text3 in array)
		{
			string text4 = text3.Replace($"{text}{text2}", "");
			text4 = text4.Replace(".txt", "");
			if (int.TryParse(text4, out var result))
			{
				if (result > num2)
				{
					break;
				}
				num2++;
			}
		}
		using StreamWriter streamWriter = new StreamWriter($"{text}{text2}{num2:00}.txt");
		foreach (CombatMessage message in mSelectedCombatReport.Messages)
		{
			streamWriter.WriteLine($"{message.MessageTypeText()}: {message.Message}");
			streamWriter.WriteLine("");
		}
	}
}
