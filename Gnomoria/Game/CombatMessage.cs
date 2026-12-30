using System.IO;
using Microsoft.Xna.Framework;

namespace Game;

public class CombatMessage
{
	public static Color HitColor = Color.White;

	public static Color MissColor = Color.DarkGray;

	public static Color DefendedColor = Color.Yellow;

	public static Color StatusColor = new Color(255, 64, 255, 255);

	public static Color DeathColor = new Color(255, 64, 0, 255);

	public CombatMessageType Type;

	public string Message;

	public CombatMessage(CombatMessageType type, string msg)
	{
		Type = type;
		Message = msg;
	}

	public CombatMessage(BinaryReader reader)
	{
		Type = (CombatMessageType)reader.ReadInt32();
		Message = reader.ReadString();
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write((int)Type);
		writer.Write(Message);
	}

	public Color MessageColor()
	{
		return Type switch
		{
			CombatMessageType.Hit => HitColor, 
			CombatMessageType.Miss => MissColor, 
			CombatMessageType.Defended => DefendedColor, 
			CombatMessageType.Status => StatusColor, 
			CombatMessageType.Death => DeathColor, 
			_ => HitColor, 
		};
	}

	public string MessageTypeText()
	{
		return Type switch
		{
			CombatMessageType.Hit => "HIT", 
			CombatMessageType.Miss => "MISS", 
			CombatMessageType.Defended => "DEFEND", 
			CombatMessageType.Status => "STATUS", 
			CombatMessageType.Death => "DEATH", 
			_ => "", 
		};
	}
}
