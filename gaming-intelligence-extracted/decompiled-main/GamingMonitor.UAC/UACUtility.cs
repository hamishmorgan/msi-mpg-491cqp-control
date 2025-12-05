using System.Diagnostics;
using System.Threading;
using GamingMonitor.Message;

namespace GamingMonitor.UAC;

public class UACUtility
{
	public enum AppFunction
	{
		Complete,
		Incomplete
	}

	public enum AppPrivilegeStatus
	{
		Administrator,
		User,
		UserToAdministrator
	}

	private AppPrivilegeStatus CurrentAppStatus;

	private object AppLock = new object();

	private AppFunction CurrentFunStatus;

	private object AppFuncLock = new object();

	private static UACUtility instance;

	public static UACUtility GetInstance()
	{
		if (instance == null)
		{
			instance = new UACUtility();
		}
		return instance;
	}

	public void ChangePrivilegeStatus(AppPrivilegeStatus curApp)
	{
		lock (AppLock)
		{
			CurrentAppStatus = curApp;
		}
	}

	public AppPrivilegeStatus GetCurrentAppStatus()
	{
		return CurrentAppStatus;
	}

	public void ChangeFuncStatus(AppFunction curFunc)
	{
		lock (AppFuncLock)
		{
			CurrentFunStatus = curFunc;
		}
	}

	public AppFunction GetCurrentFuncStatus()
	{
		return CurrentFunStatus;
	}

	public void RestartBackgroundFunc()
	{
		if (CurrentFunStatus == AppFunction.Complete)
		{
			Process.Start(MsgSender.SWinDetectorName);
			Process.Start(MsgSender.WinDetectorName);
		}
	}

	public void ShowPopupForAlreadyRunning()
	{
		Thread thread = new Thread((ThreadStart)delegate
		{
			try
			{
				using (Process.Start("C:\\Program Files\\GamingIntelligence\\OSDAppPopup.exe"))
				{
				}
			}
			catch
			{
			}
		});
		thread.IsBackground = false;
		thread.Start();
	}
}
