using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class TileSet
{
	public enum TileSection
	{
		AboveLeftCorner,
		AboveLeftEdge,
		AboveRightEdge,
		AboveRightCorner,
		LeftAboveEdge,
		LeftBelowEdge,
		Center,
		RightAboveEdge,
		RightBelowEdge,
		BelowLeftCorner,
		BelowLeftEdge,
		BelowRightEdge,
		BelowRightCorner,
		AboveLeftInside,
		AboveRightInside,
		BelowLeftInside,
		BelowRightInside
	}

	public Texture2D mTexture;

	public Vector2 mTileSize;

	public TileSet(Texture2D texture, Vector2 tileSize)
	{
		mTexture = texture;
		mTileSize = tileSize;
	}

	public Rectangle GetRectangle(int tileType, int neighbourType, TileSection borderPos)
	{
		int num = (int)(mTileSize.X * 0.5f);
		int num2 = (int)(mTileSize.Y * 0.5f);
		Rectangle result = new Rectangle(0, num2, num, num2);
		result.Offset((int)((float)neighbourType * mTileSize.X * 2f), (int)((float)tileType * mTileSize.Y * 2f));
		switch (borderPos)
		{
		case TileSection.Center:
			result = new Rectangle(tileType * num, 0, num, num2);
			break;
		case TileSection.AboveLeftEdge:
			result.Offset(num, 0);
			break;
		case TileSection.AboveRightEdge:
			result.Offset(num * 2, 0);
			break;
		case TileSection.AboveRightCorner:
			result.Offset(num * 3, 0);
			break;
		case TileSection.LeftAboveEdge:
			result.Offset(0, num2);
			break;
		case TileSection.AboveLeftInside:
			result.Offset(num, num2);
			break;
		case TileSection.AboveRightInside:
			result.Offset(num * 2, num2);
			break;
		case TileSection.RightAboveEdge:
			result.Offset(num * 3, num2);
			break;
		case TileSection.LeftBelowEdge:
			result.Offset(0, num2 * 2);
			break;
		case TileSection.BelowLeftInside:
			result.Offset(num, num2 * 2);
			break;
		case TileSection.BelowRightInside:
			result.Offset(num * 2, num2 * 2);
			break;
		case TileSection.RightBelowEdge:
			result.Offset(num * 3, num2 * 2);
			break;
		case TileSection.BelowLeftCorner:
			result.Offset(0, num2 * 3);
			break;
		case TileSection.BelowLeftEdge:
			result.Offset(num, num2 * 3);
			break;
		case TileSection.BelowRightEdge:
			result.Offset(num * 2, num2 * 3);
			break;
		case TileSection.BelowRightCorner:
			result.Offset(num * 3, num2 * 3);
			break;
		}
		return result;
	}

	public Vector2 OffSet(TileSection borderPos)
	{
		float num = mTileSize.X * 0.5f;
		float num2 = mTileSize.Y * 0.5f;
		switch (borderPos)
		{
		case TileSection.AboveLeftCorner:
		case TileSection.AboveLeftInside:
			return new Vector2(0f - num, 0f - num2);
		case TileSection.AboveLeftEdge:
		case TileSection.AboveRightEdge:
			return new Vector2(0f, 0f - num2);
		case TileSection.AboveRightCorner:
		case TileSection.AboveRightInside:
			return new Vector2(num, 0f - num2);
		case TileSection.LeftAboveEdge:
		case TileSection.LeftBelowEdge:
			return new Vector2(0f - num, 0f);
		case TileSection.Center:
			return new Vector2(0f, 0f);
		case TileSection.RightAboveEdge:
		case TileSection.RightBelowEdge:
			return new Vector2(num, 0f);
		case TileSection.BelowLeftCorner:
		case TileSection.BelowLeftInside:
			return new Vector2(0f - num, num2);
		case TileSection.BelowLeftEdge:
		case TileSection.BelowRightEdge:
			return new Vector2(0f, num2);
		case TileSection.BelowRightCorner:
		case TileSection.BelowRightInside:
			return new Vector2(num, num2);
		default:
			return new Vector2(0f, 0f);
		}
	}

	public Vector2 Origin(TileSection borderPos)
	{
		float num = mTileSize.X * 0.25f;
		float num2 = mTileSize.Y * 0.25f;
		switch (borderPos)
		{
		case TileSection.AboveLeftEdge:
		case TileSection.AboveRightEdge:
		case TileSection.BelowLeftEdge:
		case TileSection.BelowRightEdge:
			return new Vector2(num * 0.5f, num2);
		case TileSection.LeftAboveEdge:
		case TileSection.LeftBelowEdge:
		case TileSection.RightAboveEdge:
		case TileSection.RightBelowEdge:
			return new Vector2(num, num2 * 0.5f);
		default:
			return new Vector2(num, num2);
		}
	}
}
