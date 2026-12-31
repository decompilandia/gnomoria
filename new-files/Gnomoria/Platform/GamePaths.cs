using System;

namespace Game;

// Caminhos de dados. Desktop usa caminhos relativos como antes; Android
// aponta para copias em armazenamento privado do app (ver Gnomoria.Android).
public static class GamePaths
{
	public static string ContentRoot = "Content";

	public static string SaveRoot = null;

	public static string Content(string relativePath)
	{
		return ContentRoot.TrimEnd('/') + "/" + relativePath.TrimStart('/');
	}
}
