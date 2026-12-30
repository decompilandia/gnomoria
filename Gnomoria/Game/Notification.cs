using System.IO;
using Microsoft.Xna.Framework;

namespace Game;

public class Notification
{
	public Vector3 Position;

	public string Message;

	public bool HasPosition => Position != -Vector3.One;

	public Notification(string msg)
	{
		Message = msg;
		Position = -Vector3.One;
	}

	public Notification(string msg, Vector3 pos)
		: this(msg)
	{
		Position = pos;
	}

	public Notification(BinaryReader reader)
	{
		Position.X = reader.ReadSingle();
		Position.Y = reader.ReadSingle();
		Position.Z = reader.ReadSingle();
		Message = reader.ReadString();
	}

	public void Serialize(BinaryWriter writer)
	{
		writer.Write(Position.X);
		writer.Write(Position.Y);
		writer.Write(Position.Z);
		writer.Write(Message);
	}
}
