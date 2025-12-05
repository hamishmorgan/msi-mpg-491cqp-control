using System.Diagnostics;
using System.IO;

namespace GamingMonitor;

public class MSIReminderLauncher
{
	private static string path = "C:\\Program Files\\GamingIntelligence\\Register\\MNTOnlineRegister.exe";

	public static void Launch(string args)
	{
		if (!File.Exists(path))
		{
			return;
		}
		try
		{
			using Process process = new Process();
			process.StartInfo.FileName = path;
			process.StartInfo.Arguments = args;
			process.Start();
		}
		catch
		{
		}
	}
}
