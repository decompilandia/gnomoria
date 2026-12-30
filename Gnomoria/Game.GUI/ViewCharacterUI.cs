using Game.GUI.Controls;
using Microsoft.Xna.Framework;

namespace Game.GUI;

public class ViewCharacterUI : TabbedWindow
{
	private static int mWidth = 550;

	private static int mHeight = 420;

	private static Vector2 mPosition = new Vector2(-1f);

	public static int DefaultWidth
	{
		get
		{
			return mWidth;
		}
		set
		{
			mWidth = value;
		}
	}

	public static int DefaultHeight
	{
		get
		{
			return mHeight;
		}
		set
		{
			mHeight = value;
		}
	}

	public static Vector2 DefaultPosition
	{
		get
		{
			return mPosition;
		}
		set
		{
			mPosition = value;
		}
	}

	public ViewCharacterUI(Manager manager, Character character)
		: base(manager)
	{
		Text = character.NameAndTitle();
		MinimumHeight = 420;
		MinimumWidth = 550;
		Height = 420;
		Width = 550;
		Resizable = true;
		Center();
		if (mWidth < MinimumWidth)
		{
			mWidth = MinimumWidth;
		}
		if (mHeight < MinimumHeight)
		{
			mHeight = MinimumHeight;
		}
		if (mPosition.X < 0f || mPosition.Y < 0f || mPosition.X + (float)mWidth >= (float)Manager.ScreenWidth || mPosition.Y + (float)mHeight >= (float)Manager.ScreenHeight)
		{
			mWidth = Width;
			mHeight = Height;
			mPosition.X = Left;
			mPosition.Y = Top;
		}
		AddPage("Overview", new CharacterOverviewUI(Manager, character));
		if (GnomanEmpire.Instance.World.AIDirector.Faction(character.FactionID).IsHostile(Faction.PlayerFactionID))
		{
			AddPage("Attack", new CharacterAttackUI(Manager, character));
		}
		AddPage("Health", new CharacterHealthUI(Manager, character));
		if (character.Body.BodyDef().ShowEquipment)
		{
			AddPage("Equipment", new CharacterInventoryUI(Manager, character));
		}
		AddPage("Skills", new CharacterSkillsUI(Manager, character.History));
		if (character.FactionID == Faction.PlayerFactionID)
		{
			AddPage("Profession", new CharacterProfessionUI(Manager, character));
		}
		if (character.History.Kills.Count > 0)
		{
			AddPage("Kills", new CharacterKillsUI(Manager, character.History));
		}
		OnActivate();
		Width = mWidth;
		Height = mHeight;
		Left = (int)mPosition.X;
		Top = (int)mPosition.Y;
		base.Resize += delegate
		{
			mWidth = Width;
			mHeight = Height;
			mPosition.X = Left;
			mPosition.Y = Top;
		};
		base.Move += delegate
		{
			mPosition.X = Left;
			mPosition.Y = Top;
		};
	}

	public override void Close()
	{
		base.Close();
		GnomanEmpire.Instance.Settings.ApplyUIChanges();
	}
}
