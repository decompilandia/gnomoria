using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;

namespace Game;

public class Tunneler : Character
{
	public Tunneler(Vector3 position, string raceID, uint factionID)
		: base(position, raceID, factionID)
	{
	}

	public Tunneler(Vector3 position, RaceClassDef raceClassDef, uint factionID)
		: base(position, raceClassDef, factionID)
	{
	}

	public Tunneler(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
	}

	public override void OnSerializationComplete()
	{
		base.OnSerializationComplete();
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
	}

	public override int TypeID()
	{
		return 49;
	}

	public void DigTunnelEntrance(Vector3 position)
	{
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(position);
		if (cell.HasFloor() && !cell.HasWall() && !cell.HasRamp())
		{
			GoblinTunnel goblinTunnel = new GoblinTunnel(position);
			GoblinFaction goblinFaction = GnomanEmpire.Instance.World.AIDirector.Faction(base.FactionID) as GoblinFaction;
			goblinFaction.SetTunnelEntrance(goblinTunnel);
			GnomanEmpire.Instance.EntityManager.SpawnEntity(goblinTunnel);
		}
	}

	public void CompleteTunnel(Vector3 tunnelExit)
	{
		MapCell cell = GnomanEmpire.Instance.Map.GetCell(tunnelExit);
		if (cell.HasFloor() && !cell.HasWall() && !cell.HasRamp())
		{
			GoblinTunnel tunnelEntrance = GetTunnelEntrance();
			if (tunnelEntrance != null)
			{
				GoblinTunnel goblinTunnel = new GoblinTunnel(tunnelExit);
				GnomanEmpire.Instance.EntityManager.SpawnEntity(goblinTunnel);
				tunnelEntrance.Link(goblinTunnel);
			}
		}
	}

	public GoblinTunnel GetTunnelEntrance()
	{
		GoblinFaction goblinFaction = GnomanEmpire.Instance.World.AIDirector.Faction(base.FactionID) as GoblinFaction;
		return goblinFaction.TunnelEntrance;
	}

	public GoblinTunnel GetTunnelExit()
	{
		return GetTunnelEntrance()?.LinkedTunnel;
	}
}
