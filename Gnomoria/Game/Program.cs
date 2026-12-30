using System;

namespace Game;

internal static class Program
{
	[STAThread]
	private static void Main(string[] args)
	{
		using GnomanEmpire gnomanEmpire = GnomanEmpire.Instance;
		gnomanEmpire.Run();
	}
}
