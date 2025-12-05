using System.Threading;

namespace MonitorControlLibrary;

internal class MonitorMutex
{
	public static Mutex mutex;

	private const string mutexName = "MSIMonitorMacroKeyDetectorRunningFlag";

	public static void Acquire()
	{
		while (true)
		{
			try
			{
				mutex = new Mutex(initiallyOwned: true, "Global\\MSIMonitorMacroKeyDetectorRunningFlag", out var createdNew);
				if (createdNew)
				{
					break;
				}
				mutex.Dispose();
			}
			catch
			{
			}
			Thread.Sleep(10);
		}
	}

	public static void Release()
	{
		if (mutex != null)
		{
			try
			{
				mutex.ReleaseMutex();
				mutex.Dispose();
			}
			catch
			{
			}
		}
	}
}
