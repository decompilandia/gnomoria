using System.IO;
using Game.GUI;
using GameLibrary;

namespace Game;

public class PersonalQuarters : Room
{
	private Character mOwner;

	public Character Owner => mOwner;

	public bool Owned => mOwner != null;

	public PersonalQuarters(int level)
		: base(RoomType.PersonalQuarters, level)
	{
		mOwner = null;
	}

	public PersonalQuarters(BinaryReader reader, RoomManager roomManager)
		: base(reader)
	{
		SetOwner(GnomanEmpire.Instance.EntityManager.Entity(reader.ReadUInt32()) as Character, roomManager);
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		if (mOwner == null)
		{
			writer.Write(uint.MaxValue);
		}
		else
		{
			writer.Write(mOwner.ID);
		}
	}

	protected override bool ShouldDraw()
	{
		return mMouseHovered || GnomanEmpire.Instance.Region.TileSelectionManager.NextJob == JobType.CreatePersonalQuarters || GnomanEmpire.Instance.Settings.ShowPersonalQuarters;
	}

	public override void Remove()
	{
		if (mOwner != null)
		{
			mOwner.RemovePersonalQuarters(this);
		}
		base.Remove();
	}

	public override bool AddFurniture(Construction furniture)
	{
		if (base.AddFurniture(furniture))
		{
			furniture.SetOwner(mOwner);
			return true;
		}
		return false;
	}

	public override bool RemoveFurniture(Construction furniture)
	{
		if (base.RemoveFurniture(furniture))
		{
			furniture.SetOwner(null);
			return true;
		}
		return false;
	}

	protected override string GenerateName()
	{
		if (mOwner != null)
		{
			return $"{mOwner.Name()}'s quarters";
		}
		return "personal quarters";
	}

	public override void ShowUI()
	{
#if ANDROID
		if (Game.GUI.Mobile.MobileUI.Instance != null)
		{
			Game.GUI.Mobile.MobileUI.Instance.OpenDesignation(this);
			return;
		}
#endif
		GnomanEmpire.Instance.GuiManager.HUD.ShowWindow(new ViewPersonalQuartersUI(GnomanEmpire.Instance.GuiManager.Manager, this));
	}

	public void SetOwner(Character owner, RoomManager roomManager = null)
	{
		if (mOwner != null)
		{
			mOwner.RemovePersonalQuarters(this);
		}
		mOwner = owner;
		if (mOwner != null)
		{
			owner.AddPersonalQuarters(this);
		}
		foreach (Construction item in mFurniture)
		{
			item.SetOwner(mOwner);
		}
		if (roomManager == null)
		{
			roomManager = GnomanEmpire.Instance.Fortress.RoomManager;
		}
		if (mOwner == null)
		{
			roomManager.UnclaimPersonalQuarters(this);
		}
		else
		{
			roomManager.ClaimPersonalQuarters(this);
		}
	}
}
