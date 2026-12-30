using System.Collections.Generic;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class GoblinTunnel : GameEntity
{
	private GoblinTunnel mLinkedTunnel;

	private uint mLinkedTunnelID;

	private float mDigProgress;

	public GoblinTunnel LinkedTunnel => mLinkedTunnel;

	public GoblinTunnel(Vector3 position)
		: base(position)
	{
		mLinkedTunnel = null;
		mDigProgress = GnomanEmpire.Instance.RandomInRange(300f, 600f);
	}

	public GoblinTunnel(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
		mLinkedTunnelID = reader.ReadUInt32();
		mDigProgress = reader.ReadSingle();
		entMan.AddToSerializationFinishedCallback(this);
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
		if (mLinkedTunnel == null)
		{
			writer.Write(uint.MaxValue);
		}
		else
		{
			writer.Write(mLinkedTunnel.ID);
		}
		writer.Write(mDigProgress);
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
		if (mLinkedTunnelID != uint.MaxValue)
		{
			mLinkedTunnel = GnomanEmpire.Instance.EntityManager.Entity(mLinkedTunnelID) as GoblinTunnel;
		}
	}

	public override int TypeID()
	{
		return 48;
	}

	public override string Name()
	{
		return "goblin tunnel";
	}

	public override void OnSpawn()
	{
		Cell().SetInWall(this);
	}

	public override void OnDelete()
	{
		Cell().SetInWall(null);
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 position)
	{
		Map map = GnomanEmpire.Instance.Map;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		Color color = GameEntity.Darken(Color.White, Cell().LightLevel);
		Vector2 pos = GnomanEmpire.Instance.Camera.MapIndexToScreenCoords(Position);
		GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
		SpriteDesc[] goblinTunnelSprite = GnomanEmpire.Instance.GameDefs.ConstructionSettings.GoblinTunnelSprite;
		SpriteDesc[] array = goblinTunnelSprite;
		foreach (SpriteDesc spriteDesc in array)
		{
			entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.SpriteID), pos, color);
		}
		base.Draw(spriteBatch, position);
	}

	public void Deconstruct()
	{
		GnomanEmpire.Instance.EntityManager.DeleteEntity(this);
		MapCell cell = Cell();
		Map map = GnomanEmpire.Instance.Map;
		int col = (int)Position.X;
		int row = (int)Position.Y;
		int level = (int)Position.Z;
		int num = 12;
		for (int i = 0; i <= num; i++)
		{
			TileSet.TileSection tileSection = (TileSet.TileSection)i;
			map.GetCell(level, row, col, tileSection)?.OnWallRemoved(cell);
		}
		if (mLinkedTunnel != null)
		{
			mLinkedTunnel.mLinkedTunnel = null;
			mLinkedTunnel.Deconstruct();
			mLinkedTunnel = null;
		}
		foreach (KeyValuePair<uint, Faction> faction in GnomanEmpire.Instance.World.AIDirector.Factions)
		{
			if (faction.Value is GoblinFaction)
			{
				GoblinFaction goblinFaction = faction.Value as GoblinFaction;
				if (goblinFaction.TunnelEntrance == this)
				{
					goblinFaction.SetTunnelEntrance(null);
					break;
				}
			}
		}
	}

	public bool ProgressDig(float dt)
	{
		mDigProgress -= dt;
		return mDigProgress < 0f;
	}

	public void Link(GoblinTunnel tunnel)
	{
		ClearLinks();
		tunnel.ClearLinks();
		mLinkedTunnel = tunnel;
		tunnel.mLinkedTunnel = this;
	}

	private void ClearLinks()
	{
		if (mLinkedTunnel != null)
		{
			mLinkedTunnel.mLinkedTunnel = null;
			mLinkedTunnel = null;
		}
	}
}
