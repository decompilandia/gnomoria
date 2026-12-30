using System.Collections.Generic;
using Game.GUI.Controls;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class HelpTopicsUI : TabbedWindowPanel
{
	private LoweredPanel mTopicPanel;

	private LoweredPanel mHelpPanel;

	private TextButton mSelectedTopic;

	private List<Control> mHelpBodyItems;

	public HelpTopicsUI(Manager manager)
		: base(manager)
	{
		mHelpBodyItems = new List<Control>();
	}

	public override void SetupPanel()
	{
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		mTopicPanel = new LoweredPanel(Manager);
		mTopicPanel.Init();
		mTopicPanel.Left = mTopicPanel.Margins.Left;
		mTopicPanel.Top = mTopicPanel.Margins.Top;
		mTopicPanel.Width = 250;
		mTopicPanel.Height = Height - ClientMargins.Vertical - mTopicPanel.Top - mTopicPanel.Margins.Bottom;
		mTopicPanel.AutoScroll = true;
		mTopicPanel.HorizontalScrollBarEnabled = false;
		mTopicPanel.Passive = true;
		mTopicPanel.CanFocus = false;
		Add(mTopicPanel);
		mHelpPanel = new LoweredPanel(Manager);
		mHelpPanel.Init();
		mHelpPanel.Left = mTopicPanel.Left + mTopicPanel.Width + mTopicPanel.Margins.Right + mHelpPanel.Margins.Left;
		mHelpPanel.Top = mHelpPanel.Margins.Top;
		mHelpPanel.Width = Width - mHelpPanel.Left - mHelpPanel.Margins.Right;
		mHelpPanel.Height = Height - ClientMargins.Vertical - mHelpPanel.Top - mHelpPanel.Margins.Bottom;
		mHelpPanel.AutoScroll = true;
		mHelpPanel.HorizontalScrollBarEnabled = false;
		mHelpPanel.VerticalScrollBarShow = true;
		Add(mHelpPanel);
		BuildTopics();
	}

	private void BuildTopics()
	{
		Control previousControl = null;
		HelpTopic[] helpTopics = GnomanEmpire.Instance.EntityManager.HelpTopics;
		HelpTopic[] array = helpTopics;
		foreach (HelpTopic topic in array)
		{
			mTopicPanel.Add(CreateTopic(topic, ref previousControl));
		}
	}

	private TextButton CreateTextButton(string text)
	{
		TextButton textButton = new TextButton(Manager);
		textButton.Height = 16;
		textButton.Margins = new Margins(4, 0, 4, 0);
		textButton.Left = textButton.Margins.Left;
		textButton.Width = mTopicPanel.ClientWidth - textButton.Margins.Horizontal;
		textButton.Alignment = Alignment.MiddleLeft;
		textButton.Text = text;
		return textButton;
	}

	private Control CreateTopic(HelpTopic topic, ref Control previousControl)
	{
		if (topic.Topics.Length != 0)
		{
			return CreateTreeViewButton(topic, ref previousControl);
		}
		return CreateTopicButton(topic);
	}

	private TreeView CreateTreeViewButton(HelpTopic topic, ref Control previousControl)
	{
		TreeView treeView = new TreeView(Manager);
		TextButton mainControl = CreateTopicButton(topic);
		if (previousControl == null)
		{
			treeView.Top = treeView.Margins.Top;
		}
		else
		{
			treeView.Top = previousControl.Top + previousControl.Height + previousControl.Margins.Bottom + treeView.Margins.Top;
			Control aboveControl = previousControl;
			aboveControl.Resize += delegate
			{
				treeView.Top = aboveControl.Top + aboveControl.Height + aboveControl.Margins.Bottom + treeView.Margins.Top;
				mTopicPanel.Refresh();
			};
			aboveControl.Move += delegate
			{
				treeView.Top = aboveControl.Top + aboveControl.Height + aboveControl.Margins.Bottom + treeView.Margins.Top;
				mTopicPanel.Refresh();
			};
		}
		previousControl = treeView;
		treeView.MainControl = mainControl;
		treeView.Width = mTopicPanel.ClientWidth - treeView.Margins.Horizontal;
		Control previousControl2 = null;
		HelpTopic[] topics = topic.Topics;
		foreach (HelpTopic topic2 in topics)
		{
			treeView.AddChild(CreateTopic(topic2, ref previousControl2));
		}
		return treeView;
	}

	private TextButton CreateTopicButton(HelpTopic topic)
	{
		TextButton topicButton = CreateTextButton(topic.Title);
		topicButton.Click += delegate
		{
			foreach (Control mHelpBodyItem in mHelpBodyItems)
			{
				mHelpBodyItem.Dispose();
				mHelpPanel.Remove(mHelpBodyItem);
			}
			mHelpBodyItems.Clear();
			if (mSelectedTopic != null)
			{
				mSelectedTopic.TextColor = Control.UndefinedColor;
			}
			mSelectedTopic = topicButton;
			mSelectedTopic.TextColor = Color.Yellow;
			int y = 0;
			HelpBodyItem[] bodyItems = topic.BodyItems;
			foreach (HelpBodyItem helpBodyItem in bodyItems)
			{
				switch (helpBodyItem.Type)
				{
				case HelpBodyItemType.Text:
					CreateHelpBodyTextItem(helpBodyItem.Body, ref y);
					break;
				case HelpBodyItemType.Image:
					CreateHelpBodyImageitem(helpBodyItem.Body, ref y);
					break;
				}
			}
			if (mHelpBodyItems.Count > 0)
			{
				mHelpPanel.Refresh();
			}
		};
		return topicButton;
	}

	private MultilineLabel CreateHelpBodyTextItem(string body, ref int y)
	{
		MultilineLabel multilineLabel = new MultilineLabel(Manager);
		multilineLabel.Left = multilineLabel.Margins.Left;
		y += multilineLabel.Margins.Top;
		multilineLabel.Height = 0;
		multilineLabel.Top = y;
		multilineLabel.Width = mHelpPanel.ClientWidth - multilineLabel.Margins.Horizontal;
		multilineLabel.Anchor = Anchors.Horizontal | Anchors.Top;
		multilineLabel.Text = body;
		multilineLabel.Alignment = Alignment.TopLeft;
		multilineLabel.Height = multilineLabel.FullHeight;
		y += multilineLabel.Height + multilineLabel.Margins.Bottom;
		mHelpPanel.Add(multilineLabel);
		mHelpBodyItems.Add(multilineLabel);
		return multilineLabel;
	}

	private ImageBox CreateHelpBodyImageitem(string body, ref int y)
	{
		SkinImage skinImage = Manager.Skin.Images[body];
		if (skinImage == null)
		{
			return null;
		}
		ImageBox imageBox = new ImageBox(Manager);
		imageBox.Init();
		imageBox.Image = skinImage.Resource;
		imageBox.SizeMode = SizeMode.Centered;
		imageBox.Height = imageBox.Image.Height;
		imageBox.Left = imageBox.Margins.Left;
		y += imageBox.Margins.Top;
		imageBox.Top = y;
		y += imageBox.Height + imageBox.Margins.Bottom;
		imageBox.Width = mHelpPanel.ClientWidth - imageBox.Margins.Horizontal;
		imageBox.Anchor = Anchors.Horizontal | Anchors.Top;
		mHelpPanel.Add(imageBox);
		mHelpBodyItems.Add(imageBox);
		return imageBox;
	}
}
