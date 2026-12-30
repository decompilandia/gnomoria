using System;
using Microsoft.Xna.Framework;

namespace Game;

public class MapPos : IComparable<MapPos>
{
	public Vector3 mPosition;

	public float mRank;

	public MapPos(Vector3 position, int width, int height)
	{
		mPosition = position;
		Vector2 vector = GnomanEmpire.Instance.Camera.RotateMapCoords(new Vector2(mPosition.X, mPosition.Y));
		mRank = vector.X + vector.Y * (float)width - mPosition.Z * (float)width * (float)height;
	}

	public override bool Equals(object obj)
	{
		return obj is MapPos && ((MapPos)obj).mPosition.Equals(mPosition);
	}

	public bool Equals(MapPos breadcrumb)
	{
		return breadcrumb.mPosition.Equals(mPosition);
	}

	public bool Equals(Vector3 pos)
	{
		return pos.Equals(mPosition);
	}

	public override int GetHashCode()
	{
		return mPosition.GetHashCode();
	}

	public int CompareTo(MapPos other)
	{
		return mRank.CompareTo(other.mRank);
	}
}
