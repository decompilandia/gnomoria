using System;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class GameEntity
{
	private uint mGameObjectID;

	private bool mValid;

	private Vector3 mPosition;

	public virtual uint ID
	{
		get
		{
			return mGameObjectID;
		}
		set
		{
			mGameObjectID = value;
		}
	}

	public virtual Vector3 Position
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

	public bool IsOffMap => Position == -Vector3.One;

	public GameEntity(Vector3 position)
	{
		mGameObjectID = uint.MaxValue;
		mPosition = position;
		mValid = true;
	}

	public GameEntity(BinaryReader reader, GameEntityManager entMan)
	{
		mGameObjectID = reader.ReadUInt32();
		mValid = reader.ReadBoolean();
		mPosition = new Vector3(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());
	}

	public virtual void Serialize(BinaryWriter writer)
	{
		writer.Write(mGameObjectID);
		writer.Write(mValid);
		writer.Write((int)mPosition.X);
		writer.Write((int)mPosition.Y);
		writer.Write((int)mPosition.Z);
	}

	public virtual void OnSerializationComplete()
	{
	}

	public virtual int TypeID()
	{
		return 0;
	}

	public virtual void MoveTo(Vector3 position, bool stopPathing = false)
	{
		Cell().RemoveObject(this);
		mPosition = position;
		Cell().AddObject(this);
	}

	public MapCell Cell()
	{
		return GnomanEmpire.Instance.Map.GetCell(Position);
	}

	public virtual void PrepareForDeletion(bool cleanUp = false)
	{
		mValid = false;
	}

	public bool IsValid()
	{
		return mGameObjectID != uint.MaxValue && mValid;
	}

	public virtual string Name()
	{
		return "GameEntity";
	}

	public virtual void ShowDetailsUI()
	{
	}

	public virtual void Draw(SpriteBatch spriteBatch, Vector3 position)
	{
	}

	public virtual void Draw(SpriteBatch spriteBatch, Vector3 position, SpriteEffects spriteEffect)
	{
	}

	public virtual void OnSpawn()
	{
		Cell().AddObject(this);
	}

	public virtual void Update(float dt)
	{
	}

	public virtual void Move()
	{
	}

	public virtual void OnDelete()
	{
		Cell().RemoveObject(this);
	}

	public virtual void OnWallRemoved(MapCell cell)
	{
	}

	public virtual void OnFloorRemoved(MapCell cell)
	{
	}

	public virtual void OnFloorAdded(MapCell cell)
	{
	}

	public virtual float EffectAmount(ItemEffectType effectType)
	{
		return 0f;
	}

	protected void CastLight(int radius)
	{
		int[][] array = new int[4][]
		{
			new int[8] { 1, 0, 0, -1, -1, 0, 0, 1 },
			new int[8] { 0, 1, -1, 0, 0, -1, 1, 0 },
			new int[8] { 0, 1, 1, 0, 0, -1, -1, 0 },
			new int[8] { 1, 0, 0, 1, -1, 0, 0, -1 }
		};
		VisibleCell(Cell(), Position);
		for (int i = 0; i < 8; i++)
		{
			CastLight(1, 1f, 0f, radius, array[0][i], array[1][i], array[2][i], array[3][i]);
		}
	}

	private void CastLight(int row, float start, float end, int radius, int xx, int xy, int yx, int yy)
	{
		if (start < end)
		{
			return;
		}
		Map map = GnomanEmpire.Instance.Map;
		int num = (int)Position.X;
		int num2 = (int)Position.Y;
		float num3 = radius * radius;
		for (int i = row; i < radius + 1; i++)
		{
			int num4 = -i - 1;
			int num5 = -i;
			bool flag = false;
			float num6 = 0f;
			while (num4 <= 0)
			{
				num4++;
				int num7 = num + num4 * xx + num5 * xy;
				int num8 = num2 + num4 * yx + num5 * yy;
				float num9 = ((float)num4 - 0.5f) / ((float)num5 + 0.5f);
				float num10 = ((float)num4 + 0.5f) / ((float)num5 - 0.5f);
				if (start < num10)
				{
					continue;
				}
				if (end > num9)
				{
					break;
				}
				MapCell cell;
				if ((float)(num4 * num4 + num5 * num5) < num3)
				{
					int num11 = 0;
					Vector3 vector = new Vector3(num7, num8, Position.Z);
					cell = map.GetCell(vector);
					VisibleCell(cell, vector);
					while (cell != null && !cell.BlocksVerticalLOS() && ++num11 < 5)
					{
						vector.Z = Position.Z + (float)num11;
						cell = map.GetCell(vector);
						VisibleCell(cell, vector);
					}
				}
				if (flag)
				{
					cell = map.GetCell((int)Position.Z, num8, num7);
					if (cell == null || cell.BlocksLOS())
					{
						num6 = num10;
						continue;
					}
					flag = false;
					start = num6;
					continue;
				}
				cell = map.GetCell((int)Position.Z, num8, num7);
				if ((cell == null || cell.BlocksLOS()) && i < radius)
				{
					flag = true;
					CastLight(i + 1, start, num9, radius, xx, xy, yx, yy);
					num6 = num10;
				}
			}
			if (flag)
			{
				break;
			}
		}
	}

	protected virtual void VisibleCell(MapCell cell, Vector3 position)
	{
	}

	protected virtual float CalculateVisibility(Vector3 position, int radius)
	{
		float num = Vector3.Distance(Position, position);
		float result = 1f;
		float num2 = (float)radius * 0.5f;
		if (num > num2)
		{
			num -= num2;
			result = Math.Max(0f, 1f - num / num2);
			result *= result;
		}
		return result;
	}

	public static Color Darken(Color color, float visibility)
	{
		return new Color((int)((float)(int)color.R * visibility), (int)((float)(int)color.G * visibility), (int)((float)(int)color.B * visibility), color.A);
	}
}
