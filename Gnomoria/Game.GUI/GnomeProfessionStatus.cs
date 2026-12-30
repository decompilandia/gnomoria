using Game.GUI.Controls;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class GnomeProfessionStatus : Panel
{
	private Character mGnome;

	private Button mGnomeButton;

	private ComboBox mProfessionBox;

	private Control mStatus;

	public Character Gnome => mGnome;

	public GnomeProfessionStatus(Manager manager)
		: base(manager)
	{
	}

	public void Setup(Character gnome)
	{
		Init();
		Color = Color.Transparent;
		Passive = false;
		CanFocus = true;
		Height = 24;
		Margins = new Margins(0, 1, 0, 1);
		Anchor = Anchors.Horizontal | Anchors.Top;
		base.Resize += OnResize;
		mGnome = gnome;
		mGnomeButton = CreateGnomeButton();
		Add(mGnomeButton);
		mProfessionBox = CreateProfessionBox();
		mProfessionBox.Left = mGnomeButton.Left + mGnomeButton.Width + mGnomeButton.Margins.Right + mProfessionBox.Margins.Left;
		Add(mProfessionBox);
		mStatus = CreateStatus();
		mStatus.Left = mProfessionBox.Left + mProfessionBox.Width + mProfessionBox.Margins.Right + mStatus.Margins.Left;
		mStatus.Width = ClientWidth - mStatus.Margins.Right - mStatus.Left;
		Add(mStatus);
	}

	private Button CreateGnomeButton()
	{
		Button button = new Button(GnomanEmpire.Instance.GuiManager.Manager);
		button.Init();
		button.Text = mGnome.Name();
		button.Height = 24;
		button.Width = 230;
		button.Margins = new Margins(2, 1, 2, 1);
		button.Left = button.Margins.Left;
		button.Top = 0;
		button.ToolTip.Text = mGnome.FormattedTopSkills(5);
		button.Click += delegate
		{
			mGnome.ShowDetailsUI();
		};
		return button;
	}

	private ComboBox CreateProfessionBox()
	{
		ComboBox professionBox = new ComboBox(Manager);
		professionBox.Init();
		professionBox.Margins = new Margins(2, 1, 2, 1);
		professionBox.Top = 0;
		professionBox.Width = 230;
		professionBox.Height = 24;
		professionBox.MaxItems = 10;
		bool flag = !GnomanEmpire.Instance.Fortress.Professions.Contains(mGnome.Mind.Profession);
		if (flag)
		{
			professionBox.Items.Add(new ListItem(mGnome.Mind.Profession.Title, mGnome.FormattedProfessionSkills(mGnome.Mind.Profession)));
		}
		foreach (Profession profession in GnomanEmpire.Instance.Fortress.Professions)
		{
			professionBox.Items.Add(new ListItem(profession.Title, mGnome.FormattedProfessionSkills(profession)));
		}
		if (flag)
		{
			professionBox.ItemIndex = 0;
		}
		else
		{
			professionBox.ItemIndex = GnomanEmpire.Instance.Fortress.Professions.IndexOf(mGnome.Mind.Profession);
		}
		professionBox.ItemIndexChanged += delegate
		{
			if (professionBox.ItemIndex != -1)
			{
				bool flag2 = !GnomanEmpire.Instance.Fortress.Professions.Contains(mGnome.Mind.Profession);
				int itemIndex = professionBox.ItemIndex;
				if (flag2 && professionBox.ItemIndex > 0)
				{
					itemIndex = professionBox.ItemIndex - 1;
					mGnome.Mind.Profession = GnomanEmpire.Instance.Fortress.Professions[itemIndex];
					professionBox.Items.RemoveAt(0);
				}
				else if (!flag2)
				{
					mGnome.Mind.Profession = GnomanEmpire.Instance.Fortress.Professions[itemIndex];
				}
			}
		};
		return professionBox;
	}

	public Control CreateStatus()
	{
		if (mGnome.Job != null && !mGnome.Body.IsSleeping)
		{
			Button button = new Button(Manager);
			button.Init();
			button.Text = mGnome.Job.JobActionName();
			button.Top = 0;
			button.Height = 24;
			button.Click += delegate
			{
				if (mGnome.Job != null)
				{
					mGnome.Job.ShowUI();
				}
			};
			return button;
		}
		Label label = new Label(Manager);
		label.Init();
		label.Text = mGnome.StatusText();
		label.Alignment = Alignment.MiddleCenter;
		label.Top = 0;
		label.Height = 24;
		return label;
	}

	public void OnActivate()
	{
		mProfessionBox.Items.Clear();
		bool flag = !GnomanEmpire.Instance.Fortress.Professions.Contains(mGnome.Mind.Profession);
		if (flag)
		{
			mProfessionBox.Items.Add(new ListItem(mGnome.Mind.Profession.Title, mGnome.FormattedProfessionSkills(mGnome.Mind.Profession)));
		}
		foreach (Profession profession in GnomanEmpire.Instance.Fortress.Professions)
		{
			mProfessionBox.Items.Add(new ListItem(profession.Title, mGnome.FormattedProfessionSkills(profession)));
		}
		if (flag)
		{
			mProfessionBox.ItemIndex = 0;
		}
		else
		{
			mProfessionBox.ItemIndex = GnomanEmpire.Instance.Fortress.Professions.IndexOf(mGnome.Mind.Profession);
		}
	}

	private void OnResize(object sender, ResizeEventArgs e)
	{
		int num = (int)((float)Width / 3f);
		mGnomeButton.Width = num;
		mProfessionBox.Width = num;
		mProfessionBox.Left = mGnomeButton.Left + mGnomeButton.Width + mGnomeButton.Margins.Right + mProfessionBox.Margins.Left;
		mStatus.Left = mProfessionBox.Left + mProfessionBox.Width + mProfessionBox.Margins.Right + mStatus.Margins.Left;
		mStatus.Width = ClientWidth - mStatus.Margins.Right - mStatus.Left;
	}

	protected internal override void Update(GameTime gameTime)
	{
		base.Update(gameTime);
		bool flag = false;
		if (mGnome.Job != null && !mGnome.Body.IsSleeping)
		{
			if (mStatus is Label)
			{
				flag = true;
			}
			else if (mStatus.Text != mGnome.Job.JobActionName())
			{
				mStatus.Text = mGnome.Job.JobActionName();
			}
		}
		else
		{
			string text = mGnome.StatusText();
			if (mStatus is Button)
			{
				flag = true;
			}
			else if (mStatus.Text != text)
			{
				mStatus.Text = text;
			}
		}
		if (flag)
		{
			Remove(mStatus);
			mStatus.Dispose();
			mStatus = CreateStatus();
			mStatus.Left = mProfessionBox.Left + mProfessionBox.Width + mProfessionBox.Margins.Right + mStatus.Margins.Left;
			Add(mStatus);
		}
	}

	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		if (disposing)
		{
			mGnome = null;
			mGnomeButton = null;
			mProfessionBox = null;
			mStatus = null;
		}
	}

	protected override void OnMouseWheel(MouseEventArgs e)
	{
		base.OnMouseWheel(e);
		if (Parent != null)
		{
			Parent.SendMessage(Message.MouseWheel, e);
		}
	}
}
