using Game.GUI.Controls;
using Microsoft.Xna.Framework.Graphics;

namespace Game.GUI;

public class FactionOverviewUI : TabbedWindowPanel
{
	private Faction mFaction;

	private Button mHostAmbassador;

	private Button mSendMerchant;

	private Button mSendTribute;

	private Button mSendThreat;

	public FactionOverviewUI(Manager manager, Faction faction)
		: base(manager)
	{
		mFaction = faction;
	}

	public override void SetupPanel()
	{
		SpriteFont resource = Skin.Layers[0].Text.Font.Resource;
		Fortress fortress = GnomanEmpire.Instance.Fortress;
		Map map = GnomanEmpire.Instance.Map;
		Label label = new Label(Manager);
		label.Init();
		label.Margins = new Margins(4, 2, 4, 0);
		label.Text = mFaction.Name;
		label.Width = 300;
		label.Height = 20;
		label.Left = label.Margins.Left;
		label.Top = label.Margins.Top;
		Add(label);
		Label label2 = new Label(Manager);
		label2.Init();
		label2.Margins = new Margins(4, 2, 4, 0);
		label2.Text = mFaction.SubType();
		label2.ToolTip.Text = mFaction.FactionDef.Description;
		label2.Height = 20;
		label2.Width = (int)resource.MeasureString(label2.Text).X + 12;
		label2.Left = label2.Margins.Left;
		label2.Top = label.Top + label.Height + label.Margins.Bottom + label2.Margins.Top;
		Add(label2);
		Label label3 = new Label(Manager);
		label3.Init();
		label3.Margins = new Margins(4, 2, 4, 0);
		label3.Text = $"Status: {mFaction.FactionRelationString(Faction.PlayerFactionID)}";
		label3.Height = 20;
		label3.Width = (int)resource.MeasureString(label3.Text).X + 12;
		label3.Left = label3.Margins.Left;
		label3.Top = label2.Top + label2.Height + label2.Margins.Bottom + label3.Margins.Top + 20;
		Add(label3);
		Label label4 = new Label(Manager);
		label4.Init();
		label4.Margins = new Margins(4, 2, 4, 0);
		float num = (mFaction.Distance - (float)(int)mFaction.Distance) * 24f;
		label4.Text = $"Distance: {(int)mFaction.Distance} days {(int)num} hours";
		label4.Height = 20;
		label4.Width = (int)resource.MeasureString(label4.Text).X + 12;
		label4.Left = label4.Margins.Left;
		label4.Top = label3.Top + label3.Height + label3.Margins.Bottom + label4.Margins.Top;
		Add(label4);
		if (!mFaction.IsHostile(Faction.PlayerFactionID))
		{
			mHostAmbassador = new Button(Manager);
			mHostAmbassador.Init();
			if (mFaction.Ambassador == null)
			{
				if (mFaction.IsAmbassadorEnRoute())
				{
					mHostAmbassador.Text = "Ambassador En Route";
				}
				else
				{
					mHostAmbassador.Text = "Host Ambassador";
					mHostAmbassador.ToolTip.Text = "Ambassadors require their own Personal Quarters\nbut will open trade between Kingdoms.";
				}
			}
			else
			{
				mHostAmbassador.Text = "Ambassador";
			}
			mHostAmbassador.Width = 200;
			mHostAmbassador.Left = mHostAmbassador.Margins.Left;
			mHostAmbassador.Top = label4.Top + label4.Height + label4.Margins.Bottom;
			mHostAmbassador.Click += delegate
			{
				if (mFaction.Ambassador == null)
				{
					mFaction.HostAmbassador();
					mHostAmbassador.Enabled = false;
					mHostAmbassador.Text = "Ambassador En Route";
					mHostAmbassador.ToolTip = null;
				}
				else
				{
					mFaction.Ambassador.ShowDetailsUI();
				}
			};
			Add(mHostAmbassador);
			if (mFaction.Ambassador == null || (!mFaction.Ambassador.AreRequirementsMet && mFaction.PlayerEnvoy == null))
			{
				return;
			}
			mSendMerchant = new Button(Manager);
			mSendMerchant.Init();
			if (mFaction.PlayerEnvoy != null)
			{
				if (mFaction.PlayerEnvoy.IsOffMap)
				{
					mSendMerchant.Text = "View Trade";
				}
				else
				{
					mSendMerchant.Text = "Cancel Trade";
				}
			}
			else
			{
				mSendMerchant.Text = "Send Merchant";
			}
			mSendMerchant.Width = 200;
			mSendMerchant.Left = mSendMerchant.Margins.Left;
			mSendMerchant.Top = mHostAmbassador.Top + mHostAmbassador.Height + mHostAmbassador.Margins.Bottom;
			mSendMerchant.Click += delegate
			{
				GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new SendMerchantUI(GnomanEmpire.Instance.GuiManager.Manager, mFaction));
			};
			Add(mSendMerchant);
		}
		else
		{
			int num2 = label4.Top + label4.Height + label4.Margins.Bottom;
			CreateTributeButton(ref num2);
			CreateInsultButton(ref num2);
		}
	}

	private void CreateTributeButton(ref int top)
	{
		if (mSendTribute != null)
		{
			Remove(mSendTribute);
		}
		string text;
		if (mFaction.PlayerEnvoy != null)
		{
			if (mFaction.PlayerEnvoy.Job is SendInsultJob)
			{
				return;
			}
			text = ((!mFaction.PlayerEnvoy.IsOffMap) ? "Cancel Tribute" : "View Tribute");
		}
		else
		{
			text = "Send Tribute";
		}
		mSendTribute = new Button(Manager);
		mSendTribute.Init();
		mSendTribute.Text = text;
		mSendTribute.Width = 200;
		mSendTribute.Left = mSendTribute.Margins.Left;
		mSendTribute.Top = top;
		mSendTribute.Click += delegate
		{
			GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new SendTributeUI(GnomanEmpire.Instance.GuiManager.Manager, mFaction));
		};
		Add(mSendTribute);
		top += mSendTribute.Height + mSendTribute.Margins.Bottom;
	}

	private void CreateInsultButton(ref int top)
	{
		if (mSendThreat != null)
		{
			Remove(mSendThreat);
		}
		string text;
		if (mFaction.PlayerEnvoy != null)
		{
			if (mFaction.PlayerEnvoy.Job is SendTributeJob)
			{
				return;
			}
			text = ((!mFaction.PlayerEnvoy.IsOffMap) ? "Cancel Insult" : "View Insult");
		}
		else
		{
			text = "Send Insult";
		}
		mSendThreat = new Button(Manager);
		mSendThreat.Init();
		mSendThreat.Text = text;
		mSendThreat.Width = 200;
		mSendThreat.Left = mSendThreat.Margins.Left;
		mSendThreat.Top = top;
		mSendThreat.Click += delegate
		{
			GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new SendThreatUI(GnomanEmpire.Instance.GuiManager.Manager, mFaction));
		};
		Add(mSendThreat);
		top += mSendThreat.Height + mSendThreat.Margins.Bottom;
	}

	public override void OnActivate()
	{
		base.OnActivate();
		if (mHostAmbassador != null)
		{
			mHostAmbassador.Enabled = !mFaction.IsAmbassadorEnRoute();
		}
		if (mSendMerchant != null)
		{
			if (mFaction.PlayerEnvoy != null)
			{
				if (mFaction.PlayerEnvoy.IsOffMap)
				{
					mSendMerchant.Text = "View Trade";
				}
				else
				{
					mSendMerchant.Text = "Cancel Trade";
				}
			}
			else
			{
				mSendMerchant.Text = "Send Merchant";
			}
		}
		else if (mFaction.IsHostile(Faction.PlayerFactionID))
		{
			int num = 0;
			if (mSendTribute != null)
			{
				num = mSendTribute.Top;
			}
			else if (mSendThreat != null)
			{
				num = mSendThreat.Top;
			}
			CreateTributeButton(ref num);
			CreateInsultButton(ref num);
		}
	}
}
