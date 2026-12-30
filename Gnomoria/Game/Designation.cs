using System;
using System.Collections.Generic;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public abstract class Designation
{
	protected string mName;

	protected Color mColor;

	protected Color mAltColor;

	protected bool mMouseHovered;

	protected List<Rectangle> mAreas;

	protected int mLevel;

	protected bool mAllowConstructions;

	public string Name
	{
		get
		{
			return (mName == "") ? GenerateName() : mName;
		}
		set
		{
			mName = value;
		}
	}

	public bool MouseHover
	{
		get
		{
			return mMouseHovered;
		}
		set
		{
			mMouseHovered = value;
		}
	}

	public List<Rectangle> Areas => mAreas;

	public int Level => mLevel;

	public bool AllowConstructions
	{
		get
		{
			return mAllowConstructions;
		}
		set
		{
			mAllowConstructions = value;
		}
	}

	public Designation(int level)
	{
		mName = "";
		mColor = new Color(0.75f, 0.75f, 0f, 0.25f);
		mAltColor = new Color(0f, 0f, 0.75f, 0.25f);
		mMouseHovered = false;
		mAreas = new List<Rectangle>();
		mLevel = level;
		mAllowConstructions = false;
	}

	public Designation(BinaryReader reader)
	{
		mName = reader.ReadString();
		mColor = new Color(reader.ReadByte(), reader.ReadByte(), reader.ReadByte(), reader.ReadByte());
		mAltColor = new Color(reader.ReadByte(), reader.ReadByte(), reader.ReadByte(), reader.ReadByte());
		mMouseHovered = false;
		int num = reader.ReadInt32();
		mAreas = new List<Rectangle>(num);
		for (int i = 0; i < num; i++)
		{
			mAreas.Add(new Rectangle(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32()));
		}
		mLevel = reader.ReadInt32();
		mAllowConstructions = reader.ReadBoolean();
		Map map = GnomanEmpire.Instance.Map;
		foreach (Rectangle mArea in mAreas)
		{
			for (int j = mArea.Top; j <= mArea.Bottom; j++)
			{
				for (int k = mArea.Left; k <= mArea.Right; k++)
				{
					MapCell cell = map.GetCell(mLevel, j, k);
					cell.Designation = this;
				}
			}
		}
	}

	public virtual void OnSerializationComplete()
	{
	}

	public virtual void Serialize(BinaryWriter writer)
	{
		writer.Write(mName);
		writer.Write(mColor.R);
		writer.Write(mColor.G);
		writer.Write(mColor.B);
		writer.Write(mColor.A);
		writer.Write(mAltColor.R);
		writer.Write(mAltColor.G);
		writer.Write(mAltColor.B);
		writer.Write(mAltColor.A);
		writer.Write(mAreas.Count);
		foreach (Rectangle mArea in mAreas)
		{
			writer.Write(mArea.X);
			writer.Write(mArea.Y);
			writer.Write(mArea.Width);
			writer.Write(mArea.Height);
		}
		writer.Write(mLevel);
		writer.Write(mAllowConstructions);
	}

	protected abstract string GenerateName();

	protected abstract bool CanDesignateCell(MapCell cell, Vector3 pos);

	protected abstract void FinishedDividingAreas();

	public void MouseIsHovering()
	{
		mMouseHovered = true;
	}

	public void DivideIntoAllowedAreas(Rectangle area)
	{
		SubdivideIntoAllowedAreas(area);
		FinishedDividingAreas();
	}

	private void SubdivideIntoAllowedAreas(Rectangle area)
	{
		if (area.Width < 0 || area.Height < 0)
		{
			return;
		}
		Map map = GnomanEmpire.Instance.Map;
		for (int i = area.Top; i <= area.Bottom; i++)
		{
			for (int j = area.Left; j <= area.Right; j++)
			{
				Vector3 pos = new Vector3(j, i, mLevel);
				MapCell cell = map.GetCell(pos);
				if (cell == null || !CanDesignateCell(cell, pos))
				{
					if (i > area.Top)
					{
						mAreas.Add(new Rectangle(area.Left, area.Top, area.Right - area.Left, i - area.Top - 1));
					}
					if (j > area.Left)
					{
						mAreas.Add(new Rectangle(area.Left, i, j - area.Left - 1, 0));
					}
					SubdivideIntoAllowedAreas(new Rectangle(j + 1, i, area.Right - j - 1, 0));
					SubdivideIntoAllowedAreas(new Rectangle(area.Left, i + 1, area.Right - area.Left, area.Bottom - i - 1));
					return;
				}
				cell.Designation = this;
				AddingCell(cell);
			}
		}
		mAreas.Add(area);
	}

	private void RebuildAreas(Rectangle removeArea)
	{
		Rectangle area = EntireArea();
		List<Rectangle> areas = new List<Rectangle>();
		SubdivideArea(area, removeArea, ref areas);
		mAreas = areas;
		FinishedDividingAreas();
		if (mAreas.Count == 0)
		{
			RemoveFromManager();
		}
	}

	private void SubdivideArea(Rectangle area, Rectangle disallowedArea, ref List<Rectangle> areas)
	{
		if (area.Width < 0 || area.Height < 0)
		{
			return;
		}
		Map map = GnomanEmpire.Instance.Map;
		for (int i = area.Top; i <= area.Bottom; i++)
		{
			for (int j = area.Left; j <= area.Right; j++)
			{
				Vector3 pos = new Vector3(j, i, mLevel);
				MapCell cell = map.GetCell(pos);
				if (!Contains(j, i) || (j >= disallowedArea.Left && j <= disallowedArea.Right && i >= disallowedArea.Top && i <= disallowedArea.Bottom))
				{
					if (i > area.Top)
					{
						areas.Add(new Rectangle(area.Left, area.Top, area.Right - area.Left, i - area.Top - 1));
					}
					if (j > area.Left)
					{
						areas.Add(new Rectangle(area.Left, i, j - area.Left - 1, 0));
					}
					SubdivideArea(new Rectangle(j + 1, i, area.Right - j - 1, 0), disallowedArea, ref areas);
					SubdivideArea(new Rectangle(area.Left, i + 1, area.Right - area.Left, area.Bottom - i - 1), disallowedArea, ref areas);
					return;
				}
			}
		}
		areas.Add(area);
	}

	private Rectangle EntireArea()
	{
		if (mAreas.Count == 0)
		{
			return new Rectangle(0, 0, 0, 0);
		}
		int left = mAreas[0].Left;
		int right = mAreas[0].Right;
		int top = mAreas[0].Top;
		int bottom = mAreas[0].Bottom;
		for (int i = 1; i < mAreas.Count; i++)
		{
			if (mAreas[i].Left < left)
			{
				left = mAreas[i].Left;
			}
			if (mAreas[i].Right > right)
			{
				right = mAreas[i].Right;
			}
			if (mAreas[i].Top < top)
			{
				top = mAreas[i].Top;
			}
			if (mAreas[i].Bottom > bottom)
			{
				bottom = mAreas[i].Bottom;
			}
		}
		return new Rectangle(left, top, right - left, bottom - top);
	}

	public virtual bool Contains(int x, int y)
	{
		foreach (Rectangle mArea in mAreas)
		{
			if (x >= mArea.Left && x <= mArea.Right && y >= mArea.Top && y <= mArea.Bottom)
			{
				return true;
			}
		}
		return false;
	}

	public virtual void RemoveArea(Rectangle removeArea)
	{
		Map map = GnomanEmpire.Instance.Map;
		for (int i = removeArea.Top; i <= removeArea.Bottom; i++)
		{
			for (int j = removeArea.Left; j <= removeArea.Right; j++)
			{
				if (Contains(j, i))
				{
					Vector3 pos = new Vector3(j, i, mLevel);
					MapCell cell = map.GetCell(pos);
					if (cell.Designation == this)
					{
						cell.Designation = null;
					}
					RemovingCell(cell);
				}
			}
		}
		RebuildAreas(removeArea);
	}

	public virtual void Remove()
	{
		Map map = GnomanEmpire.Instance.Map;
		foreach (Rectangle mArea in mAreas)
		{
			for (int i = mArea.Top; i <= mArea.Bottom; i++)
			{
				for (int j = mArea.Left; j <= mArea.Right; j++)
				{
					Vector3 pos = new Vector3(j, i, mLevel);
					MapCell cell = map.GetCell(pos);
					if (cell.Designation == this)
					{
						cell.Designation = null;
					}
					RemovingCell(cell);
				}
			}
		}
	}

	public abstract void RemoveFromManager();

	protected abstract void AddingCell(MapCell cell);

	protected abstract void RemovingCell(MapCell cell);

	protected abstract bool ShouldDraw();

	public virtual void Draw(SpriteBatch spriteBatch, Vector3 pos, float visibility)
	{
		Draw(spriteBatch, pos, mMouseHovered ? mAltColor : mColor, visibility);
	}

	public virtual void Draw(SpriteBatch spriteBatch, Vector3 pos, Color color, float visibility)
	{
		if (ShouldDraw())
		{
			GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
			Color color2 = GameEntity.Darken(color, visibility);
			GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
			SpriteDesc[] designationFloor = GnomanEmpire.Instance.GameDefs.DesignationSettings.DesignationFloor;
			Vector2 pos2 = GnomanEmpire.Instance.Camera.MapIndexToScreenCoords(pos);
			SpriteDesc[] array = designationFloor;
			foreach (SpriteDesc spriteDesc in array)
			{
				entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteDesc.SpriteID), pos2, color2);
			}
		}
	}

	public virtual void ShowUI()
	{
	}

	public virtual Vector3 RandomPosition()
	{
		Random rand = GnomanEmpire.Instance.Rand;
		float num = 0f;
		foreach (Rectangle mArea in mAreas)
		{
			num += (float)((mArea.Width + 1) * (mArea.Height + 1));
		}
		float num2 = (float)rand.NextDouble() * num;
		float num3 = 0f;
		foreach (Rectangle mArea2 in mAreas)
		{
			num3 += (float)((mArea2.Width + 1) * (mArea2.Height + 1));
			if (num2 < num3)
			{
				return new Vector3(mArea2.X + rand.Next(mArea2.Width + 1), mArea2.Y + rand.Next(mArea2.Height + 1), mLevel);
			}
		}
		return new Vector3(mAreas[0].Left, mAreas[0].Right, mLevel);
	}

	public virtual Vector3 CenterPosition()
	{
		if (mAreas.Count == 0)
		{
			return Vector3.Zero;
		}
		Rectangle rectangle = new Rectangle(mAreas[0].Left, mAreas[0].Top, mAreas[0].Width, mAreas[0].Height);
		foreach (Rectangle mArea in mAreas)
		{
			if (mArea.Left < rectangle.Left)
			{
				rectangle.X = mArea.Left;
			}
			if (mArea.Right > rectangle.Right)
			{
				rectangle.Width = mArea.Right - rectangle.Left;
			}
			if (mArea.Top < rectangle.Top)
			{
				rectangle.Y = mArea.Top;
			}
			if (mArea.Bottom > rectangle.Bottom)
			{
				rectangle.Height = mArea.Bottom - rectangle.Top;
			}
		}
		return new Vector3(rectangle.Center.X, rectangle.Center.Y, mLevel);
	}
}
