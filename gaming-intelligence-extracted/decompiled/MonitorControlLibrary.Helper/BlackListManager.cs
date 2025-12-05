using System.Collections.Generic;

namespace MonitorControlLibrary.Helper;

public class BlackListManager
{
	private static List<string> blackList = new List<string>
	{
		"steam.exe", "steamwebhelper.exe", "steamcmd.exe", "steamerrorreporter.exe", "steamerrorreporter64.exe", "steamservice.exe", "GameOverlayUI.exe", "garenamessenger.exe", "bbtalk.exe", "garenatalkloader.exe",
		"garenatalkoverlay.exe", "uplay.exe", "ubisoftgamelauncher.exe", "uplaywebcore.exe", "Battle.net.exe", "Agent.exe", "Battle.net Helper.exe", "CrashMailer_64.exe", "sonarhost.exe", "BethesdaNetLauncher.exe",
		"WargamingGameUpdater.exe", "GlyphCrashHandler.exe", "OriginWebHelperService.exe", "sndaloginguard.exe", "gamepanel.exe", "GamingIntelligence.exe"
	};

	public static bool CheckAppNameInList(string name)
	{
		foreach (string black in blackList)
		{
			if (name.IndexOf(black.ToLowerInvariant()) > 0)
			{
				return true;
			}
		}
		return false;
	}
}
