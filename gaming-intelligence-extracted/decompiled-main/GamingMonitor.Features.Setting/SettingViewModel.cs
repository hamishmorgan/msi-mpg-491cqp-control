using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Threading;
using System.Windows;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using GamingMonitor.Message;
using GamingMonitor.MutilLanguage;
using GamingMonitor.Norton;
using GamingMonitor.TrueColor;
using GamingMonitor.UAC;
using GamingOSDLiteLibrary.Helper;
using GamingOSDLiteLibrary.Mouse;
using MonitorControlLibrary;

namespace GamingMonitor.Features.Setting;

internal class SettingViewModel : INotifyPropertyChanged
{
	private BitmapImage appTrueColorIcon;

	private bool appTrueColorVisible;

	private BitmapImage appNortonIcon;

	private bool appNortonBtnEnable = true;

	private bool appNortonBtnVisible;

	private bool powerSettingAndAppWrap;

	private bool keyboardAndAnotherWrap;

	private bool magnifierAndProjectWrap;

	private bool mouseWrap;

	private List<string> shutdowntimes = new List<string>
	{
		"1 " + LanguageProvider.FindString(LanguageProvider.ResourceType.minutes),
		"5 " + LanguageProvider.FindString(LanguageProvider.ResourceType.minutes),
		"10 " + LanguageProvider.FindString(LanguageProvider.ResourceType.minutes),
		"15 " + LanguageProvider.FindString(LanguageProvider.ResourceType.minutes),
		"30 " + LanguageProvider.FindString(LanguageProvider.ResourceType.minutes)
	};

	private string shutdownTimeText = string.Empty;

	private int shutdownTimeIndex;

	public bool IsSetting;

	private object setObj = new object();

	private int mouseMoveSpeed;

	private int mouseWheelLines;

	private int mouseDoubleClickSpeed;

	private InstallUnit nortonInstallUnit;

	private DeviceCoordinator deviceCoordinator;

	private MouseManager mouseManager;

	private object mouseLock = new object();

	private BitmapImage AppTrueColorIcon
	{
		get
		{
			return appTrueColorIcon;
		}
		set
		{
			appTrueColorIcon = value;
			RaisePropertyChanged("AppTrueColorIcon");
		}
	}

	public bool AppTrueColorVisible
	{
		get
		{
			return appTrueColorVisible;
		}
		set
		{
			appTrueColorVisible = value;
			RaisePropertyChanged("AppTrueColorVisible");
		}
	}

	public BitmapImage AppNortonIcon
	{
		get
		{
			return appNortonIcon;
		}
		set
		{
			appNortonIcon = value;
			RaisePropertyChanged("AppNortonIcon");
		}
	}

	public bool AppNortonBtnEnable
	{
		get
		{
			return appNortonBtnEnable;
		}
		set
		{
			appNortonBtnEnable = value;
			RaisePropertyChanged("AppNortonBtnEnable");
		}
	}

	public bool AppNortonBtnVisible
	{
		get
		{
			return appNortonBtnVisible;
		}
		set
		{
			appNortonBtnVisible = value;
			RaisePropertyChanged("AppNortonBtnVisible");
		}
	}

	public bool PowerSettingAndAppWrap
	{
		get
		{
			return powerSettingAndAppWrap;
		}
		set
		{
			powerSettingAndAppWrap = value;
			RaisePropertyChanged("PowerSettingAndAppWrap");
		}
	}

	public bool KeyboardAndAnotherWrap
	{
		get
		{
			return keyboardAndAnotherWrap;
		}
		set
		{
			keyboardAndAnotherWrap = value;
			RaisePropertyChanged("KeyboardAndAnotherWrap");
		}
	}

	public bool MagnifierAndProjectWrap
	{
		get
		{
			return magnifierAndProjectWrap;
		}
		set
		{
			magnifierAndProjectWrap = value;
			RaisePropertyChanged("MagnifierAndProjectWrap");
		}
	}

	public bool MouseWrap
	{
		get
		{
			return mouseWrap;
		}
		set
		{
			mouseWrap = value;
			RaisePropertyChanged("MouseWrap");
		}
	}

	public List<string> ShutdownTimes => shutdowntimes;

	public string ShutdownTimeText
	{
		get
		{
			return shutdownTimeText;
		}
		set
		{
			shutdownTimeText = value;
			RaisePropertyChanged("ShutdownTimeText");
		}
	}

	public int ShutdownTimeIndex
	{
		get
		{
			return shutdownTimeIndex;
		}
		set
		{
			shutdownTimeIndex = value;
			RaisePropertyChanged("ShutdownTimeIndex");
		}
	}

	public int MouseMoveSpeed
	{
		get
		{
			return mouseMoveSpeed;
		}
		set
		{
			mouseMoveSpeed = value;
			RaisePropertyChanged("MouseMoveSpeed");
		}
	}

	public int MouseWheelLines
	{
		get
		{
			return mouseWheelLines;
		}
		set
		{
			mouseWheelLines = value;
			RaisePropertyChanged("MouseWheelLines");
		}
	}

	public int MouseDoubleClickSpeed
	{
		get
		{
			return mouseDoubleClickSpeed;
		}
		set
		{
			mouseDoubleClickSpeed = value;
			RaisePropertyChanged("MouseDoubleClickSpeed");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public void OnSetting()
	{
		lock (setObj)
		{
			IsSetting = true;
		}
	}

	public void SettingDone()
	{
		lock (setObj)
		{
			IsSetting = false;
		}
	}

	public SettingViewModel()
	{
		Init();
	}

	private void Init()
	{
		mouseManager = new MouseManager();
		mouseManager.OnUpdateMouseInfo += mouseManager_OnUpdateMouseInfo;
		UpdateMouseInfo();
		deviceCoordinator = DeviceCoordinator.GetInstance();
		nortonInstallUnit = InstallUnit.GetInstance();
		nortonInstallUnit.OnInstallDone += NortonInstallUnit_OnInstallDone;
		nortonInstallUnit.OnInstallStart += NortonInstallUnit_OnInstallStart;
		checkNortonIsInstall();
		checkTrueColorSupport();
	}

	public void WindowsDisplaySetting()
	{
		Win32Api.ShowWindowsDisplayPanel();
	}

	public void OnScreenKeyboard()
	{
		GamingMonitor.Message.MsgSender.SendToolMsg(2, 0);
	}

	public void Magnifier(Win32Api.MagnifierMode mode)
	{
		Win32Api.OpenMagnifier(mode);
	}

	public void CallConnectApp()
	{
		Win32Api.ShowConnectApp();
	}

	public void ShowProjectCharmBar()
	{
		Win32Api.ShowProjectCharmBar();
	}

	public void DisplayProject(int mode)
	{
		try
		{
			GamingMonitor.Message.MsgSender.SendToolMsg(1, mode);
		}
		catch
		{
		}
	}

	public void StartShutdown()
	{
		int num = 0;
		Win32Api.ShutDownWithTime(ShutdownTimeIndex switch
		{
			0 => 60, 
			4 => 1800, 
			_ => ShutdownTimeIndex * 5 * 60, 
		});
	}

	public void CancelShutdown()
	{
		Win32Api.StopShutdown();
	}

	public void UpdateShutdownTimeText()
	{
		string twoLetterISOLanguageName = Thread.CurrentThread.CurrentCulture.TwoLetterISOLanguageName;
		if (twoLetterISOLanguageName == null)
		{
			return;
		}
		int length = twoLetterISOLanguageName.Length;
		if (length != 2)
		{
			return;
		}
		switch (twoLetterISOLanguageName[0])
		{
		case 'z':
			if (!(twoLetterISOLanguageName == "zh"))
			{
				return;
			}
			goto IL_0157;
		case 'k':
			if (!(twoLetterISOLanguageName == "ko"))
			{
				return;
			}
			goto IL_0157;
		case 't':
			if (!(twoLetterISOLanguageName == "tr"))
			{
				if (!(twoLetterISOLanguageName == "th"))
				{
					return;
				}
				break;
			}
			goto IL_0157;
		case 'h':
			if (!(twoLetterISOLanguageName == "hi"))
			{
				return;
			}
			goto IL_0157;
		case 'j':
			if (!(twoLetterISOLanguageName == "ja"))
			{
				return;
			}
			goto IL_0157;
		case 'd':
			if (!(twoLetterISOLanguageName == "de"))
			{
				return;
			}
			break;
		case 'e':
			if (!(twoLetterISOLanguageName == "en") && !(twoLetterISOLanguageName == "es"))
			{
				return;
			}
			break;
		case 'i':
			if (!(twoLetterISOLanguageName == "id") && !(twoLetterISOLanguageName == "it"))
			{
				return;
			}
			break;
		case 'f':
			if (!(twoLetterISOLanguageName == "fr"))
			{
				return;
			}
			break;
		case 'p':
			if (!(twoLetterISOLanguageName == "pt"))
			{
				return;
			}
			break;
		case 'r':
			if (!(twoLetterISOLanguageName == "ru"))
			{
				return;
			}
			break;
		default:
			return;
			IL_0157:
			ShutdownTimeText = ShutdownTimes[ShutdownTimeIndex].ToString() + " " + LanguageProvider.FindString(LanguageProvider.ResourceType.ShutdownWarningText);
			return;
		}
		ShutdownTimeText = LanguageProvider.FindString(LanguageProvider.ResourceType.ShutdownWarningText) + " " + ShutdownTimes[ShutdownTimeIndex].ToString();
	}

	public void ShowPowerAndSleep()
	{
		Win32Api.ShowWindowsPowerAndSleepPanel();
	}

	public void StartWatchMouseInfo()
	{
		mouseManager.Start();
	}

	public void StopWatchMouseInfo()
	{
		mouseManager.Stop();
	}

	public void SetMouseMoveSpeed(int speed)
	{
		mouseManager.SetMoveSpeed((uint)speed);
	}

	public void SetMouseWheelLines(int line)
	{
		mouseManager.SetWheelScrollingNumber((uint)line);
	}

	public void SetMouseDoubleClickSpeed(int speed)
	{
		mouseManager.SetDoubleClickTime((uint)speed);
	}

	private void mouseManager_OnUpdateMouseInfo(object sender, EventArgs e)
	{
		if (!IsSetting)
		{
			UpdateMouseInfo();
		}
	}

	private void UpdateMouseInfo()
	{
		lock (mouseLock)
		{
			MouseDoubleClickSpeed = mouseManager.GetDoubleClickTime();
			MouseMoveSpeed = mouseManager.GetMoveSpeed();
			MouseWheelLines = mouseManager.GetWheelScrollingNumber();
		}
	}

	private void NortonInstallUnit_OnInstallStart()
	{
		AppNortonBtnVisible = true;
		AppNortonBtnEnable = false;
	}

	private void NortonInstallUnit_OnInstallDone(bool installResult)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		bool checkInstall = false;
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)delegate
		{
			nortonInstallUnit.ClearThreadRef();
			if (GamingMonitor.Norton.RegistryUnit.IsNortonInstal())
			{
				checkInstall = true;
				AppNortonBtnVisible = false;
				AppNortonBtnEnable = true;
			}
			else
			{
				AppNortonBtnEnable = true;
				AppNortonBtnVisible = true;
			}
		});
		if (!checkInstall && nortonInstallUnit.CheckNortonSetupRunning())
		{
			MessageBox.Show(LanguageProvider.FindString(LanguageProvider.ResourceType.AnotherInstallationRunning));
		}
	}

	public void CloseNortonInstallThread()
	{
		nortonInstallUnit.StopThread();
	}

	public void StartNortonInstall()
	{
		if (GamingMonitor.Norton.RegistryUnit.IsNortonInstal())
		{
			AppNortonBtnVisible = false;
		}
		else
		{
			nortonInstallUnit.InstallNorton();
		}
	}

	private void checkNortonIsInstall()
	{
		try
		{
			if (UACUtility.GetInstance().GetCurrentFuncStatus() == UACUtility.AppFunction.Complete && nortonInstallUnit.GetInstallStatus() == InstallUnit.InstallStatus.NonRunning)
			{
				BitmapImage pathIcon = GetPathIcon(nortonInstallUnit.SetupFilePath);
				if (pathIcon == null)
				{
					AppNortonIcon = GetDefaultWindowIconImage("pack://application:,,,/Features/SplitWindow/Resources\\Image\\DefaultIcon.png");
				}
				else
				{
					AppNortonIcon = pathIcon;
				}
				if (GamingMonitor.Norton.RegistryUnit.IsNortonInstal())
				{
					AppNortonBtnVisible = false;
					AppNortonBtnEnable = true;
				}
				else
				{
					AppNortonBtnVisible = true;
					AppNortonBtnEnable = true;
				}
			}
		}
		catch
		{
		}
	}

	public void checkTrueColorSupport()
	{
		if (Utility.CheckSupport((MonitorFactory.ModelType)deviceCoordinator.GetCurrentModel(), deviceCoordinator.GetUARTVersion()))
		{
			if (!Utility.CheckAppInstall())
			{
				new Thread((ThreadStart)delegate
				{
					if (UACUtility.GetInstance().GetCurrentFuncStatus() != UACUtility.AppFunction.Incomplete)
					{
						if (Utility.InstallApp())
						{
							Utility.SetAppInstalledRegistryKey();
						}
						if (Utility.CheckAppInstall())
						{
							BitmapImage pathIcon2 = GetPathIcon(Utility.GetAppPath());
							if (pathIcon2 == null)
							{
								AppTrueColorIcon = GetDefaultWindowIconImage("pack://application:,,,/Features/SplitWindow/Resources\\Image\\DefaultIcon.png");
							}
							else
							{
								AppTrueColorIcon = pathIcon2;
							}
							AppTrueColorVisible = true;
						}
						else
						{
							AppTrueColorVisible = false;
						}
					}
				}).Start();
			}
			else
			{
				BitmapImage pathIcon = GetPathIcon(Utility.GetAppPath());
				if (pathIcon == null)
				{
					AppTrueColorIcon = GetDefaultWindowIconImage("pack://application:,,,/Features/SplitWindow/Resources\\Image\\DefaultIcon.png");
				}
				else
				{
					AppTrueColorIcon = pathIcon;
				}
				AppTrueColorVisible = true;
			}
		}
		else
		{
			AppTrueColorVisible = false;
		}
	}

	private BitmapImage GetPathIcon(string FileName)
	{
		Icon val = Icon.ExtractAssociatedIcon(FileName);
		BitmapImage result = null;
		try
		{
			result = BitmapToBitmapImage(val.ToBitmap());
		}
		catch
		{
		}
		return result;
	}

	private BitmapImage BitmapToBitmapImage(Bitmap bitmap)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		BitmapImage val = new BitmapImage();
		try
		{
			using MemoryStream memoryStream = new MemoryStream();
			((Image)bitmap).Save((Stream)memoryStream, ImageFormat.Png);
			memoryStream.Position = 0L;
			val.BeginInit();
			val.StreamSource = memoryStream;
			val.CacheOption = (BitmapCacheOption)1;
			val.EndInit();
		}
		catch (Exception)
		{
		}
		return val;
	}

	private BitmapImage GetDefaultWindowIconImage(string imgPath)
	{
		if (imgPath != null)
		{
			try
			{
				BitmapImage imageFromUri = getImageFromUri(new Uri(imgPath));
				((Freezable)imageFromUri).Freeze();
				return imageFromUri;
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
			}
		}
		return null;
	}

	private static BitmapImage getImageFromUri(Uri uri)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		BitmapImage val = new BitmapImage();
		val.BeginInit();
		val.UriSource = uri;
		val.CacheOption = (BitmapCacheOption)1;
		val.EndInit();
		return val;
	}

	private void RaisePropertyChanged(string propertyName)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}
