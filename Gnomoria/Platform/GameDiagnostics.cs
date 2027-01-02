using System;

namespace Game;

// Canal de diagnostico para a versao Android (sem logcat): a Activity registra
// callbacks para mostrar estagio/erro na tela. Desktop nao registra nada.
public static class GameDiagnostics
{
	public static Action<string> Stage;

	public static Action<Exception> Error;

	public static void ReportStage(string message)
	{
		try
		{
			Stage?.Invoke(message);
		}
		catch
		{
		}
	}

	public static void ReportError(Exception exception)
	{
		FreezeWatchdog.ReportException(exception);
		try
		{
			Error?.Invoke(exception);
		}
		catch
		{
		}
	}
}
