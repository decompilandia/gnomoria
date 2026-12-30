namespace Game;

public class Level
{
	private MapRow[] mRows;

	public MapRow[] Rows => mRows;

	public Level(int capacity)
	{
		mRows = new MapRow[capacity];
	}
}
