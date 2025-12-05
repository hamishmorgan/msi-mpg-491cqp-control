namespace GamingMonitor.Monitor.Display;

internal enum DisplayChangeResult
{
	BadDualView = -6,
	BadParam,
	BadFlags,
	NotUpdated,
	BadMode,
	Failed,
	Successful,
	Restart
}
