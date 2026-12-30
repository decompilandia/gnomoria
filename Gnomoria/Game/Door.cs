using System.Collections.Generic;
using System.IO;
using GameLibrary;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Game;

public class Door : Construction
{
	public Door(Vector3 position, string constructionID, List<Item> components)
		: base(position, constructionID, components)
	{
	}

	public Door(BinaryReader reader, GameEntityManager entMan)
		: base(reader, entMan)
	{
	}

	public override void Serialize(BinaryWriter writer)
	{
		base.Serialize(writer);
	}

	public override int TypeID()
	{
		return 3;
	}

	public override void OnSpawn()
	{
		base.OnSpawn();
		UpdateNeighbouringRoom(remove: false);
	}

	public override void Draw(SpriteBatch spriteBatch, Vector3 position)
	{
		Map map = GnomanEmpire.Instance.Map;
		GameDefs gameDefs = GnomanEmpire.Instance.GameDefs;
		float lightLevel = Cell().LightLevel;
		Color color = GameEntity.Darken(SpriteDef.NoTintColor, lightLevel);
		Vector2 pos = GnomanEmpire.Instance.Camera.MapIndexToScreenCoords(Position);
		string text = DoorState();
		if (!(text == ""))
		{
			GameEntityManager entityManager = GnomanEmpire.Instance.EntityManager;
			SpriteDesc[] array = mConstructionDef.StateSprites[text];
			SpriteDesc[] array2 = array;
			foreach (SpriteDesc spriteDesc in array2)
			{
				string text2 = MaterialAtIndex(spriteDesc.MaterialIndex);
				string spriteID = spriteDesc.GetSpriteID(text2);
				entityManager.DrawObjectIsoTile(spriteBatch, gameDefs.SpriteDef(spriteID), pos, (spriteDesc.MaterialIndex == -1) ? color : gameDefs.MaterialDef(text2).ConvertColor(lightLevel));
			}
		}
	}

	private string DoorState()
	{
		Map map = GnomanEmpire.Instance.Map;
		Camera camera = GnomanEmpire.Instance.Camera;
		MapCell cell = map.GetCell(Position + camera.RotateMapVector3(new Vector2(-1f, 0f)));
		MapCell cell2 = map.GetCell(Position + camera.RotateMapVector3(new Vector2(1f, 0f)));
		MapCell cell3 = map.GetCell(Position + camera.RotateMapVector3(new Vector2(0f, -1f)));
		MapCell cell4 = map.GetCell(Position + camera.RotateMapVector3(new Vector2(0f, 1f)));
		bool flag = cell?.HasSupport() ?? false;
		bool flag2 = cell2?.HasSupport() ?? false;
		bool flag3 = cell3?.HasSupport() ?? false;
		bool flag4 = cell4?.HasSupport() ?? false;
		int num = 0;
		string text;
		if (flag && flag2)
		{
			num = 0;
			text = "Left";
		}
		else if (flag3 && flag4)
		{
			num = 0;
			text = "Right";
		}
		else if (flag || flag2)
		{
			num = (flag ? 1 : 0);
			text = "Left";
		}
		else
		{
			if (!flag3 && !flag4)
			{
				Deconstruct();
				return "";
			}
			num = (flag4 ? 1 : 0);
			text = "Right";
		}
		if (Cell().Characters.Count > 0)
		{
			text = ((num != 0) ? (text + "OpenLeft") : (text + "OpenRight"));
		}
		return text;
	}

	public override void Deconstruct()
	{
		base.Deconstruct();
		UpdateNeighbouringRoom(remove: true);
	}

	private void UpdateNeighbouringRoom(bool remove)
	{
		Vector3[] array = new Vector3[8]
		{
			new Vector3(-1f, -1f, 0f),
			new Vector3(0f, -1f, 0f),
			new Vector3(1f, -1f, 0f),
			new Vector3(-1f, 0f, 0f),
			new Vector3(1f, 0f, 0f),
			new Vector3(-1f, 1f, 0f),
			new Vector3(0f, 1f, 0f),
			new Vector3(1f, 1f, 0f)
		};
		Map map = GnomanEmpire.Instance.Map;
		Vector3[] array2 = array;
		foreach (Vector3 vector in array2)
		{
			MapCell cell = map.GetCell(vector + Position);
			if (cell != null && cell.Designation is Room)
			{
				Room room = cell.Designation as Room;
				if (remove)
				{
					room.RemoveBorderingConstruction(this);
				}
				else
				{
					room.AddBorderingConstruction(this);
				}
			}
		}
	}
}
