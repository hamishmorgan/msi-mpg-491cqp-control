using System;
using System.Diagnostics;
using System.Threading;

namespace GamingMonitor.Norton;

public class InstallUnit
{
	public enum InstallStatus
	{
		NonRunning,
		Running
	}

	public delegate void dlg_onInstallFinished(bool installResult);

	public delegate void dlg_onInstallStart();

	public string SetupFilePath = AppDomain.CurrentDomain.BaseDirectory + "Norton\\NortonSetup.exe";

	private InstallStatus curStatus;

	private Thread installThread;

	private static InstallUnit instance;

	public event dlg_onInstallFinished OnInstallDone;

	public event dlg_onInstallStart OnInstallStart;

	public static InstallUnit GetInstance()
	{
		if (instance == null)
		{
			instance = new InstallUnit();
		}
		return instance;
	}

	public InstallStatus GetInstallStatus()
	{
		return curStatus;
	}

	public void InstallNorton()
	{
		StartThread();
	}

	private void StartThread()
	{
		if (installThread == null)
		{
			installThread = new Thread(Run);
			installThread.IsBackground = true;
			installThread.Start();
		}
	}

	public void ClearThreadRef()
	{
		if (installThread != null)
		{
			installThread = null;
		}
	}

	public void StopThread()
	{
		if (installThread == null || !installThread.IsAlive)
		{
			return;
		}
		try
		{
			installThread.Abort();
		}
		catch
		{
		}
		finally
		{
			installThread = null;
		}
	}

	public bool CheckNortonSetupRunning()
	{
		Process[] processesByName = Process.GetProcessesByName("NortonSetup");
		if (processesByName != null && processesByName.Length != 0)
		{
			return true;
		}
		return false;
	}

	private bool runInstallProcess()
	{
		try
		{
			using (Process process = new Process())
			{
				process.StartInfo.FileName = AppDomain.CurrentDomain.BaseDirectory + "Norton\\NortonSetup.exe";
				process.StartInfo.UseShellExecute = true;
				process.StartInfo.RedirectStandardOutput = false;
				process.StartInfo.RedirectStandardInput = false;
				process.Start();
				process.WaitForExit();
				if (process.ExitCode < 0)
				{
					return false;
				}
			}
			return true;
		}
		catch (Exception)
		{
		}
		return false;
	}

	private void Run()
	{
		if (this.OnInstallStart != null)
		{
			this.OnInstallStart();
		}
		bool installResult = false;
		try
		{
			curStatus = InstallStatus.Running;
			installResult = runInstallProcess();
			curStatus = InstallStatus.NonRunning;
		}
		catch (ObjectDisposedException)
		{
		}
		catch (Exception)
		{
		}
		curStatus = InstallStatus.NonRunning;
		if (this.OnInstallDone != null)
		{
			this.OnInstallDone(installResult);
		}
	}
}
