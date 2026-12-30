namespace Game;

public class MapRow
{
	private MapCell[] mColumns;

	public MapCell[] Columns => mColumns;

	public MapRow(int capacity)
	{
		mColumns = new MapCell[capacity];
	}
}
