using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Management;
using System.Reflection;
using System.Security.Principal;
using System.Threading;
using System.Windows;
using GamingMonitor.Helper;
using GamingMonitor.MutilLanguage;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.UAC;
using GamingOSDLiteLibrary.Helper;
using UACUtilityLibrary;

namespace GamingMonitor;

public class App : Application
{
	public static Mutex mutex;

	public static Mutex standardMutex;

	private static string standardMutexName = "StandardGamingOSDMutex";

	public static bool IsShutdown = false;

	private ProfileEditor editor = ProfileEditor.GetInstance();

	private bool _contentLoaded;

	protected override void OnStartup(StartupEventArgs e)
	{
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		bool createdNew = true;
		bool createdNew2 = true;
		string name = Assembly.GetExecutingAssembly().GetName().Name;
		UACUtility instance = UACUtility.GetInstance();
		try
		{
			mutex = new Mutex(initiallyOwned: true, "Global\\" + name, out createdNew);
		}
		catch (Exception)
		{
			if (e.Args != null && e.Args.Count() == 0)
			{
				UACUtility.GetInstance().ShowPopupForAlreadyRunning();
			}
			IsShutdown = true;
			FreeMutex();
			((Application)this).Shutdown();
			return;
		}
		try
		{
			if (!Utility.IsUserInAdminGroup())
			{
				standardMutex = new Mutex(initiallyOwned: true, "Global\\" + standardMutexName, out createdNew2);
			}
		}
		catch (Exception)
		{
		}
		if (!createdNew)
		{
			IntPtr intPtr = GamingMonitor.Helper.Win32Api.FindWindow(null, "Gaming Intelligence");
			GamingMonitor.Helper.Win32Api.PostMessage(intPtr, 4752, 0, 0);
			if (intPtr == IntPtr.Zero)
			{
				UACUtility.GetInstance().ShowPopupForAlreadyRunning();
			}
			else if (!Utility.IsUserInAdminGroup())
			{
				if (createdNew2)
				{
					RestartAdmin();
					return;
				}
			}
			else if (!AdminHelper.IsAdmin())
			{
				RestartAdmin();
				return;
			}
			IsShutdown = true;
			FreeMutex();
			((Application)this).Shutdown();
			return;
		}
		if (!Utility.IsUserInAdminGroup())
		{
			string text = string.Empty;
			if (e.Args != null && e.Args.Count() > 0)
			{
				text = e.Args[0];
			}
			switch (text)
			{
			default:
			{
				IsShutdown = true;
				using (Process process = new Process())
				{
					text = string.Empty;
					if (e.Args != null && e.Args.Count() > 0 && e.Args[0].Equals("-autostart"))
					{
						text = e.Args[0];
					}
					process.StartInfo.Arguments = text;
					process.StartInfo.FileName = "C:\\Program Files\\GamingIntelligence\\OSDAppPermissionSelector.exe";
					process.Start();
				}
				FreeMutex();
				((Application)this).Shutdown();
				return;
			}
			case "-admin":
			case "-user":
			case "-adminauto":
			case "-userauto":
				break;
			}
		}
		else if (!AdminHelper.IsAdmin())
		{
			RestartAdmin();
			return;
		}
		LanguageProvider.Init();
		SettingProvider.Init();
		if (OSVersionHelper.GetOSVersion() == OSVersionHelper.KnownOS.Windows7 || OSVersionHelper.GetOSVersion() == OSVersionHelper.KnownOS.Windows7SP1)
		{
			MessageBox.Show(LanguageProvider.FindString(LanguageProvider.ResourceType.GamingOSDForWin7), LanguageProvider.FindString(LanguageProvider.ResourceType.Warning));
		}
		if (CheckBiosInfo())
		{
			AppSetting.IsMSIProduct = true;
		}
		AppSetting.SetFirstBootTime(DateTime.Now.ToString("yyyyMMdd", new CultureInfo("en-US")));
		if (e.Args != null)
		{
			if (e.Args.Length == 2)
			{
				if (e.Args[0].Equals("-key"))
				{
					AppSetting.OnStart = true;
					AppSetting.OnStartIndex = Convert.ToInt32(e.Args[1]);
				}
			}
			else if (e.Args.Length == 1)
			{
				if (e.Args[0].Equals("-autostart"))
				{
					AppSetting.OnAutoStart = true;
				}
				else if (e.Args[0] == "-admin")
				{
					instance.ChangeFuncStatus(UACUtility.AppFunction.Complete);
					instance.ChangePrivilegeStatus(UACUtility.AppPrivilegeStatus.UserToAdministrator);
					instance.RestartBackgroundFunc();
				}
				else if (e.Args[0] == "-user")
				{
					instance.ChangeFuncStatus(UACUtility.AppFunction.Incomplete);
					instance.ChangePrivilegeStatus(UACUtility.AppPrivilegeStatus.User);
				}
				else if (e.Args[0] == "-adminauto")
				{
					AppSetting.OnAutoStart = true;
					instance.ChangeFuncStatus(UACUtility.AppFunction.Complete);
					instance.ChangePrivilegeStatus(UACUtility.AppPrivilegeStatus.UserToAdministrator);
					instance.RestartBackgroundFunc();
				}
				else if (e.Args[0] == "-userauto")
				{
					AppSetting.OnAutoStart = true;
					instance.ChangeFuncStatus(UACUtility.AppFunction.Incomplete);
					instance.ChangePrivilegeStatus(UACUtility.AppPrivilegeStatus.User);
				}
			}
		}
		((Application)this).OnStartup(e);
	}

	private void RestartAdmin()
	{
		IsShutdown = true;
		FreeMutex();
		AdminHelper.RestartElevated();
		((Application)this).Shutdown();
	}

	public static bool IsAdmin()
	{
		return new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator);
	}

	private bool CheckBiosInfo()
	{
		string biosInfo = GetBiosInfo();
		if (biosInfo == null)
		{
			return false;
		}
		string text = biosInfo.ToUpperInvariant();
		if (!text.StartsWith("MICRO-STAR", ignoreCase: true, null) && !text.StartsWith("MICRO STAR", ignoreCase: true, null))
		{
			return text.StartsWith("MSI", ignoreCase: true, null);
		}
		return true;
	}

	private void FreeMutex()
	{
		try
		{
			if (mutex != null)
			{
				mutex.Close();
				mutex.Dispose();
			}
		}
		catch
		{
		}
		try
		{
			if (standardMutex != null)
			{
				standardMutex.Close();
				standardMutex.Dispose();
			}
		}
		catch
		{
		}
	}

	private string GetBiosInfo()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		EnumerationOptions val = new EnumerationOptions();
		val.ReturnImmediately = true;
		val.Rewindable = false;
		ManagementObjectEnumerator enumerator = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM CIM_ComputerSystem", val).Get().GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				ManagementObject val2 = (ManagementObject)enumerator.Current;
				try
				{
					return ((ManagementBaseObject)val2).GetPropertyValue("Manufacturer").ToString();
				}
				catch
				{
				}
			}
		}
		finally
		{
			((IDisposable)enumerator)?.Dispose();
		}
		return null;
	}

	protected override void OnExit(ExitEventArgs e)
	{
		if (!IsShutdown)
		{
			editor.Save();
		}
		((Application)this).OnExit(e);
	}

	protected override void OnSessionEnding(SessionEndingCancelEventArgs e)
	{
		((CancelEventArgs)(object)e).Cancel = true;
		editor.Save();
		((CancelEventArgs)(object)e).Cancel = false;
		((Application)this).OnSessionEnding(e);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			((Application)this).StartupUri = new Uri("MainWindow.xaml", UriKind.Relative);
			Uri uri = new Uri("/GamingIntelligence;component/app.xaml", UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[STAThread]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public static void Main()
	{
		App app = new App();
		app.InitializeComponent();
		((Application)app).Run();
	}
}
