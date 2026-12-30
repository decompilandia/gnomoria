using System.Collections.Generic;
using Game.GUI.Controls;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class ViewTileUI : Window
{
	private MapCell mCell;

	private List<Control> mAllControls;

	private int mWall;

	private int mFloor;

	private GameEntity mEmbeddedWall;

	private GameEntity mEmbeddedFloor;

	private Axle mAxle;

	private List<GameEntity> mObjects;

	private List<Character> mCharacters;

	private Ramp mRamp;

	private Liquid mLiquid;

	private Designation mDesignation;

	private Job mProposedJob;

	public ViewTileUI(Manager manager, MapCell cell)
		: base(manager)
	{
		mCell = cell;
		mAllControls = new List<Control>();
		mWall = -1;
		mFloor = -1;
		mEmbeddedWall = null;
		mEmbeddedFloor = null;
		mAxle = null;
		mObjects = new List<GameEntity>();
		mCharacters = new List<Character>();
		mRamp = null;
		mLiquid = null;
		mDesignation = null;
		mProposedJob = null;
		Init();
		MinimumHeight = 100;
		Width = 400;
		Height = 200;
		ResizeEdge = Anchors.Vertical;
		VerticalScrollBarShow = true;
		HorizontalScrollBarEnabled = false;
		Shadow = false;
		GnomanEmpire.Instance.GuiManager.Add(this);
		BuildWindow();
#if ANDROID
		MobileLayout.PrepareWindow(this);
#endif
	}

	protected internal override void Update(GameTime gameTime)
	{
		base.Update(gameTime);
		if (!DidObjectsChange())
		{
			return;
		}
		foreach (Control mAllControl in mAllControls)
		{
			mAllControl.Dispose();
			Remove(mAllControl);
		}
		mAllControls.Clear();
		BuildWindow();
#if ANDROID
		MobileLayout.PrepareWindow(this);
#endif
	}

	private bool DidObjectsChange()
	{
		if (mWall != mCell.Wall || mFloor != mCell.Floor || mEmbeddedWall != mCell.EmbeddedWall || mEmbeddedFloor != mCell.EmbeddedFloor || mAxle != mCell.Axle || mRamp != mCell.Ramp || mLiquid != mCell.Liquid || mDesignation != mCell.Designation || mProposedJob != mCell.ProposedJob || mObjects.Count != mCell.Objects.Count || mCharacters.Count != mCell.Characters.Count)
		{
			return true;
		}
		int num = mObjects.Count;
		for (int i = 0; i < num; i++)
		{
			if (mObjects[i] != mCell.Objects[i])
			{
				return true;
			}
		}
		num = mCharacters.Count;
		for (int i = 0; i < num; i++)
		{
			if (mCharacters[i] != mCell.Characters[i])
			{
				return true;
			}
		}
		return false;
	}

	private void CopyCell()
	{
		mWall = mCell.Wall;
		mFloor = mCell.Floor;
		mEmbeddedWall = mCell.EmbeddedWall;
		mEmbeddedFloor = mCell.EmbeddedFloor;
		mAxle = mCell.Axle;
		mObjects.Clear();
		foreach (GameEntity @object in mCell.Objects)
		{
			mObjects.Add(@object);
		}
		mCharacters.Clear();
		foreach (Character character in mCell.Characters)
		{
			mCharacters.Add(character);
		}
		mRamp = mCell.Ramp;
		mLiquid = mCell.Liquid;
		mDesignation = mCell.Designation;
		mProposedJob = mCell.ProposedJob;
	}

	private void BuildWindow()
	{
		CopyCell();
		string text = "MATERIALID_NONE";
		bool flag = false;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		if (mCell.HasNaturalWall())
		{
			text = gameDefs.MaterialFromIndex(mCell.Wall);
			flag = true;
		}
		else if (mCell.HasEmbeddedWall() && !(mCell.EmbeddedWall is ConstructedTerrain))
		{
		}
		if (!flag)
		{
			if (mCell.HasNaturalFloor())
			{
				text = gameDefs.MaterialFromIndex(mCell.Floor);
			}
			else if (mCell.HasEmbeddedFloor())
			{
				if (mCell.EmbeddedFloor is ConstructedTerrain)
				{
					ConstructedTerrain constructedTerrain = mCell.EmbeddedFloor as ConstructedTerrain;
					text = constructedTerrain.MaterialID;
				}
				else if (mCell.EmbeddedFloor is Scaffolding)
				{
					Scaffolding scaffolding = mCell.EmbeddedFloor as Scaffolding;
					text = scaffolding.MaterialID;
				}
			}
		}
		string text2 = "";
		if (text != "MATERIALID_NONE")
		{
			text2 = ((!flag) ? " floor" : " wall");
		}
		else
		{
			text = gameDefs.MaterialFromIndex(mCell.Floor);
		}
		MaterialProperty materialProperty = gameDefs.MaterialDef(text);
		bool flag2 = false;
		if (!mCell.IsVisible && !flag2)
		{
			Text = "Hidden";
			if (mCell.ProposedJob != null)
			{
				Button button = CreateJobButton(mCell.ProposedJob);
				button.Top = button.Margins.Top;
				Add(button);
				mAllControls.Add(button);
			}
			return;
		}
		Text = materialProperty.Name + text2;
		Manager manager = GnomanEmpire.Instance.GuiManager.Manager;
		int num = 0;
		if (mCell.Liquid != null)
		{
			Button button2 = CreateEntityButton($"{(int)(mCell.Liquid.Amount * 100f)}% {mCell.Liquid.Name()}", mCell.Liquid);
			num = (button2.Top = num + button2.Margins.Top);
			num += button2.Height + button2.Margins.Bottom;
			Add(button2);
			mAllControls.Add(button2);
		}
		if (mCell.HasDesignation())
		{
			Button button2 = CreateDesignationButton(mCell.Designation.Name, mCell.Designation);
			num = (button2.Top = num + button2.Margins.Top);
			num += button2.Height + button2.Margins.Bottom;
			Add(button2);
			mAllControls.Add(button2);
		}
		if (mCell.ProposedJob != null)
		{
			Button button = CreateJobButton(mCell.ProposedJob);
			num = (button.Top = num + button.Margins.Top);
			num += button.Height + button.Margins.Bottom;
			Add(button);
			mAllControls.Add(button);
		}
		if (mCell.HasAxle())
		{
			Button button2 = CreateEntityButton(mCell.Axle.Name(), mCell.Axle);
			num = (button2.Top = num + button2.Margins.Top);
			num += button2.Height + button2.Margins.Bottom;
			Add(button2);
			mAllControls.Add(button2);
		}
		if (mCell.HasEmbeddedFloor() && mCell.EmbeddedFloor is Construction)
		{
			Button button2 = CreateEntityButton(mCell.EmbeddedFloor.Name(), mCell.EmbeddedFloor);
			num = (button2.Top = num + button2.Margins.Top);
			num += button2.Height + button2.Margins.Bottom;
			Add(button2);
			mAllControls.Add(button2);
		}
		if (mCell.HasEmbeddedWall())
		{
			if (!(mCell.EmbeddedWall is GoblinTunnel))
			{
				Button button2 = CreateEntityButton(mCell.EmbeddedWall.Name(), mCell.EmbeddedWall);
				num = (button2.Top = num + button2.Margins.Top);
				num += button2.Height + button2.Margins.Bottom;
				Add(button2);
				mAllControls.Add(button2);
			}
			else
			{
				Button button2 = CreateEntityButton(mCell.EmbeddedFloor.Name(), mCell.EmbeddedFloor);
				num = (button2.Top = num + button2.Margins.Top);
				num += button2.Height + button2.Margins.Bottom;
				Add(button2);
				mAllControls.Add(button2);
			}
		}
		foreach (Character character in mCell.Characters)
		{
			Button button2 = CreateEntityButton(character.NameAndTitle(), character);
			num = (button2.Top = num + button2.Margins.Top);
			num += button2.Height + button2.Margins.Bottom;
			Add(button2);
			mAllControls.Add(button2);
		}
		foreach (GameEntity @object in mCell.Objects)
		{
			Button button2 = CreateEntityButton(@object.Name(), @object);
			num = (button2.Top = num + button2.Margins.Top);
			num += button2.Height + button2.Margins.Bottom;
			Add(button2);
			mAllControls.Add(button2);
		}
	}

	private Label CreateText(string name)
	{
		Label label = new Label(GnomanEmpire.Instance.GuiManager.Manager);
		label.Text = name;
		label.Margins = new Margins(4, 0, 4, 0);
		Label label2 = label;
		label2.Init();
		label2.Width = ClientWidth - label2.Left - label2.Margins.Right;
		return label2;
	}

	private Button CreateTextButton(string name)
	{
		Button button = new Button(GnomanEmpire.Instance.GuiManager.Manager);
		button.Text = name;
		Button button2 = button;
		button2.Init();
		button2.Margins = new Margins(4, 1, 4, 1);
		button2.Left = button2.Margins.Left;
		button2.Width = ClientWidth - button2.Left - button2.Margins.Right;
		return button2;
	}

	private Button CreateEntityButton(string name, GameEntity ent)
	{
		Button button = CreateTextButton(name);
		button.Tag = ent;
		button.Click += delegate
		{
			((GameEntity)button.Tag).ShowDetailsUI();
		};
		return button;
	}

	private Button CreateDesignationButton(string name, Designation designation)
	{
		Button button = CreateTextButton(name);
		button.Tag = designation;
		button.Click += delegate
		{
			((Designation)button.Tag).ShowUI();
		};
		return button;
	}

	private Button CreateJobButton(Job job)
	{
		Button button = CreateTextButton($"Task: {job.JobName()}");
		button.Tag = job;
		button.Click += delegate
		{
			((Job)button.Tag).ShowUI();
		};
		return button;
	}
}
