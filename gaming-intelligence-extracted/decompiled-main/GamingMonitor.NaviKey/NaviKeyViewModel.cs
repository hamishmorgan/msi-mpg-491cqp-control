using System;
using System.Collections.Generic;
using System.ComponentModel;
using GamingMonitor.MutilLanguage;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.NaviKey;

internal class NaviKeyViewModel : INotifyPropertyChanged
{
	private DeviceCoordinator devCoordinator = DeviceCoordinator.GetInstance();

	private ProfileConverter pConvert;

	private MonitorCtrlUnit monitorCtrlUnit;

	private List<string> navikeyList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
		LanguageProvider.FindString(LanguageProvider.ResourceType.Brightness),
		LanguageProvider.FindString(LanguageProvider.ResourceType.GamingModeSwitch),
		LanguageProvider.FindString(LanguageProvider.ResourceType.ScreenAssistance),
		LanguageProvider.FindString(LanguageProvider.ResourceType.AlarmClock),
		LanguageProvider.FindString(LanguageProvider.ResourceType.InputSourceSwitch),
		LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate)
	};

	private GlobalSetting systemSetting = new GlobalSetting();

	public int naviup;

	public int navidown;

	public int navileft;

	public int naviright;

	private int defaultNaviup = 2;

	private int defaultNavidown = 3;

	private int defaultNavileft = 4;

	private int defaultNaviright = 5;

	public List<string> NavikeyList
	{
		get
		{
			return navikeyList;
		}
		set
		{
			navikeyList = value;
			OnPropertyChanged("NavikeyList");
		}
	}

	public GlobalSetting SystemSetting
	{
		get
		{
			return systemSetting;
		}
		set
		{
			systemSetting = value;
			OnPropertyChanged("SystemSetting");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public void Init()
	{
		pConvert = ProfileConverter.GetInstance();
		pConvert.OnConvertDone += pConvert_OnConvertDone;
		monitorCtrlUnit = MonitorCtrlUnit.GetInstance();
		InitNaviKeyList();
		InitDefaultNavikeyValue();
	}

	private void pConvert_OnConvertDone(object sender, EventArgs e)
	{
		LoadGlobalSetting();
	}

	public void InitSettingData()
	{
		InitNaviKeyList();
		InitDefaultNavikeyValue();
	}

	public void LoadGlobalSetting()
	{
		try
		{
			SystemSetting = pConvert.GetSourceProfile().Global;
			naviup = pConvert.GetSourceProfile().Global.FiveWayHotkeyUp.CmdValue;
			navidown = pConvert.GetSourceProfile().Global.FiveWayHotkeyDown.CmdValue;
			navileft = pConvert.GetSourceProfile().Global.FiveWayHotkeyLeft.CmdValue;
			naviright = pConvert.GetSourceProfile().Global.FiveWayHotkeyRight.CmdValue;
		}
		catch
		{
		}
	}

	private void InitDefaultNavikeyValue()
	{
		switch ((MonitorFactory.ModelType)devCoordinator.GetCurrentModel())
		{
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG341QR:
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MAG274QRX:
		case MonitorFactory.ModelType.MAG281URF:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
		case MonitorFactory.ModelType.MAG275CQRXF:
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
		case MonitorFactory.ModelType.MAG325CQRXF:
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG274UPF:
		case MonitorFactory.ModelType.MAG322UPF:
		case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG274URF_QD:
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
		case MonitorFactory.ModelType.MPG275CQRXF:
		case MonitorFactory.ModelType.MPG325CQRXF:
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
		case MonitorFactory.ModelType.MPG345CQR_QD:
		case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
		case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
		case MonitorFactory.ModelType.MPG322URX_QD_OLED:
		case MonitorFactory.ModelType.MPG272URX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
			defaultNaviup = 2;
			defaultNavidown = 3;
			defaultNavileft = 11;
			defaultNaviright = 5;
			break;
		case MonitorFactory.ModelType.MPG274URDFWE16M:
			defaultNaviup = 2;
			defaultNavidown = 3;
			defaultNavileft = 12;
			defaultNaviright = 5;
			break;
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
		case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
		case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
			defaultNaviup = 2;
			defaultNavidown = 3;
			defaultNavileft = 10;
			defaultNaviright = 5;
			break;
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.MAG321QR:
		case MonitorFactory.ModelType.MAG274CP:
		case MonitorFactory.ModelType.MAG281URV:
		case MonitorFactory.ModelType.MPG273CQR_QD:
		case MonitorFactory.ModelType.MAG321QR_QD:
		case MonitorFactory.ModelType.MAG325CQRF_QD:
		case MonitorFactory.ModelType.MAG275CQRF_QD:
			defaultNaviup = 2;
			defaultNavidown = 3;
			defaultNavileft = 9;
			defaultNaviright = 5;
			break;
		case MonitorFactory.ModelType.MAG401QR:
			if (devCoordinator.GetUARTVersion() >= 52)
			{
				defaultNaviup = 2;
				defaultNavidown = 3;
				defaultNavileft = 10;
				defaultNaviright = 5;
			}
			else
			{
				defaultNaviup = 2;
				defaultNavidown = 3;
				defaultNavileft = 11;
				defaultNaviright = 5;
			}
			break;
		case MonitorFactory.ModelType.MPG271QR_QD_OLED_X50:
			defaultNaviup = 2;
			defaultNavidown = 4;
			defaultNavileft = 6;
			defaultNaviright = 3;
			break;
		default:
			defaultNaviup = 2;
			defaultNavidown = 3;
			defaultNavileft = 4;
			defaultNaviright = 5;
			break;
		}
	}

	public void RestoreDefaultNaviKey()
	{
		naviup = defaultNaviup;
		navidown = defaultNavidown;
		navileft = defaultNavileft;
		naviright = defaultNaviright;
		pConvert.GetSourceProfile().Global.FiveWayHotkeyUp.CmdValue = defaultNaviup;
		pConvert.GetSourceProfile().Global.FiveWayHotkeyDown.CmdValue = defaultNavidown;
		pConvert.GetSourceProfile().Global.FiveWayHotkeyLeft.CmdValue = defaultNavileft;
		pConvert.GetSourceProfile().Global.FiveWayHotkeyRight.CmdValue = defaultNaviright;
		List<BaseCmd> list = new List<BaseCmd>();
		list.Add(pConvert.GetSourceProfile().Global.FiveWayHotkeyUp);
		list.Add(pConvert.GetSourceProfile().Global.FiveWayHotkeyDown);
		list.Add(pConvert.GetSourceProfile().Global.FiveWayHotkeyLeft);
		list.Add(pConvert.GetSourceProfile().Global.FiveWayHotkeyRight);
		CMDs cMDs = new CMDs();
		cMDs.SetCMDs(list);
		monitorCtrlUnit.SendCMD(cMDs, monitorCtrlUnit.GetMonitorIndex());
	}

	private void InitNaviKeyList()
	{
		switch ((MonitorFactory.ModelType)devCoordinator.GetCurrentModel())
		{
		case MonitorFactory.ModelType.MPG271QR_QD_OLED_X50:
			NavikeyList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Brightness),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Mode),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InputSource),
				LanguageProvider.FindString(LanguageProvider.ResourceType.AICrosshair),
				LanguageProvider.FindString(LanguageProvider.ResourceType.AIVision),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Timer),
				LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate),
				LanguageProvider.FindString(LanguageProvider.ResourceType.PIPPBP),
				LanguageProvider.FindString(LanguageProvider.ResourceType.OptixScope),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InfoOnScreen)
			};
			break;
		case MonitorFactory.ModelType.MPG27C:
			NavikeyList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Brightness),
				LanguageProvider.FindString(LanguageProvider.ResourceType.GamingModeSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.ScreenAssistance),
				LanguageProvider.FindString(LanguageProvider.ResourceType.AlarmClock),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InputSourceSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate)
			};
			break;
		case MonitorFactory.ModelType.MPG27CQ:
		case MonitorFactory.ModelType.MAG271CQR:
		case MonitorFactory.ModelType.MPG27CQ2:
		case MonitorFactory.ModelType.MAG321CQR:
		case MonitorFactory.ModelType.MAG321CURV:
		case MonitorFactory.ModelType.MAG322CQRV:
		case MonitorFactory.ModelType.MAG271CQP:
			NavikeyList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Brightness),
				LanguageProvider.FindString(LanguageProvider.ResourceType.GamingModeSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.ScreenAssistance),
				LanguageProvider.FindString(LanguageProvider.ResourceType.AlarmClock),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InputSourceSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.PIPPBPMode),
				LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate)
			};
			break;
		case MonitorFactory.ModelType.MAG241C:
		case MonitorFactory.ModelType.MAG271C:
		case MonitorFactory.ModelType.MAG241CR:
		case MonitorFactory.ModelType.MAG271CR:
		case MonitorFactory.ModelType.MAG271R:
		case MonitorFactory.ModelType.MAG271V:
			NavikeyList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Brightness),
				LanguageProvider.FindString(LanguageProvider.ResourceType.GamingModeSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.ScreenAssistance),
				LanguageProvider.FindString(LanguageProvider.ResourceType.AlarmClock),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InputSourceSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate)
			};
			break;
		case MonitorFactory.ModelType.MAG251RX:
		case MonitorFactory.ModelType.MAG271QR:
		case MonitorFactory.ModelType.MAG272CRX:
		case MonitorFactory.ModelType.MAG272CQR:
		case MonitorFactory.ModelType.MAG272R:
		case MonitorFactory.ModelType.MAG272QR:
		case MonitorFactory.ModelType.MAG322CQR:
		case MonitorFactory.ModelType.MAG322CR:
		case MonitorFactory.ModelType.MAG272C:
		case MonitorFactory.ModelType.MAG272:
		case MonitorFactory.ModelType.MAG270CR:
		case MonitorFactory.ModelType.MAG272QP:
		case MonitorFactory.ModelType.MAG272CR:
		case MonitorFactory.ModelType.MAG322C:
		case MonitorFactory.ModelType.MAG301CR:
		case MonitorFactory.ModelType.MAG273:
		case MonitorFactory.ModelType.MAG273R:
		case MonitorFactory.ModelType.MAG240CR:
		case MonitorFactory.ModelType.MAG274:
		case MonitorFactory.ModelType.MAG274R:
		case MonitorFactory.ModelType.MAG271VCR:
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.MAG272CQP:
		case MonitorFactory.ModelType.MAG322CQP:
			NavikeyList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Brightness),
				LanguageProvider.FindString(LanguageProvider.ResourceType.GamingModeSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.ScreenAssistance),
				LanguageProvider.FindString(LanguageProvider.ResourceType.AlarmClock),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InputSourceSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InformationOnScreen)
			};
			break;
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MPG341CQRV:
			NavikeyList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Brightness),
				LanguageProvider.FindString(LanguageProvider.ResourceType.GamingModeSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.ScreenAssistance),
				LanguageProvider.FindString(LanguageProvider.ResourceType.AlarmClock),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InputSourceSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.PIPPBPMode),
				LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InformationOnScreen),
				LanguageProvider.FindString(LanguageProvider.ResourceType.AudioVolume)
			};
			break;
		case MonitorFactory.ModelType.MPG343CQR:
			NavikeyList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Brightness),
				LanguageProvider.FindString(LanguageProvider.ResourceType.GamingModeSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.ScreenAssistance),
				LanguageProvider.FindString(LanguageProvider.ResourceType.AlarmClock),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InputSourceSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.PIPPBPMode),
				LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InfoOnScreen),
				LanguageProvider.FindString(LanguageProvider.ResourceType.NightVision),
				LanguageProvider.FindString(LanguageProvider.ResourceType.OptixScope)
			};
			break;
		case MonitorFactory.ModelType.AG321CQR:
			NavikeyList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Brightness),
				LanguageProvider.FindString(LanguageProvider.ResourceType.GamingModeSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.ScreenAssistance),
				LanguageProvider.FindString(LanguageProvider.ResourceType.AlarmClock),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InputSourceSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.PIPPBPMode),
				LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InformationOnScreen),
				LanguageProvider.FindString(LanguageProvider.ResourceType.NightVision)
			};
			break;
		case MonitorFactory.ModelType.AG321CR:
			NavikeyList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Brightness),
				LanguageProvider.FindString(LanguageProvider.ResourceType.GamingModeSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.ScreenAssistance),
				LanguageProvider.FindString(LanguageProvider.ResourceType.AlarmClock),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InputSourceSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InformationOnScreen),
				LanguageProvider.FindString(LanguageProvider.ResourceType.NightVision)
			};
			break;
		case MonitorFactory.ModelType.MAG301CR3:
			NavikeyList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Brightness),
				LanguageProvider.FindString(LanguageProvider.ResourceType.GamingModeSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.ScreenAssistance),
				LanguageProvider.FindString(LanguageProvider.ResourceType.AlarmClock),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InputSourceSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InformationOnScreen)
			};
			break;
		case MonitorFactory.ModelType.MAG274R2:
		case MonitorFactory.ModelType.MAG2742:
			NavikeyList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Brightness),
				LanguageProvider.FindString(LanguageProvider.ResourceType.GamingModeSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.ScreenAssistance),
				LanguageProvider.FindString(LanguageProvider.ResourceType.AlarmClock),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InputSourceSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InfoOnScreen)
			};
			break;
		case MonitorFactory.ModelType.MAG301RF:
		case MonitorFactory.ModelType.MAG245R:
		case MonitorFactory.ModelType.MAG275R:
		case MonitorFactory.ModelType.MAG273R2:
		case MonitorFactory.ModelType.MAG2732:
		case MonitorFactory.ModelType.MAG245R2:
		case MonitorFactory.ModelType.MAG275R2:
			NavikeyList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Brightness),
				LanguageProvider.FindString(LanguageProvider.ResourceType.GamingModeSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.ScreenAssistance),
				LanguageProvider.FindString(LanguageProvider.ResourceType.AlarmClock),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InputSourceSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InfoOnScreen),
				LanguageProvider.FindString(LanguageProvider.ResourceType.NightVision)
			};
			break;
		case MonitorFactory.ModelType.PAG304CR2:
			NavikeyList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Brightness),
				LanguageProvider.FindString(LanguageProvider.ResourceType.GamingModeSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.ScreenAssistance),
				LanguageProvider.FindString(LanguageProvider.ResourceType.AlarmClock),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InputSourceSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.PIPPBPMode),
				LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InformationOnScreen)
			};
			break;
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.MAG321QR:
		case MonitorFactory.ModelType.MAG274CP:
		case MonitorFactory.ModelType.MAG281URV:
		case MonitorFactory.ModelType.MPG273CQR_QD:
		case MonitorFactory.ModelType.MAG321QR_QD:
		case MonitorFactory.ModelType.MAG325CQRF_QD:
		case MonitorFactory.ModelType.MAG275CQRF_QD:
			NavikeyList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Brightness),
				LanguageProvider.FindString(LanguageProvider.ResourceType.GamingModeSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.SmartCrosshair),
				LanguageProvider.FindString(LanguageProvider.ResourceType.AlarmClock),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InputSourceSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InfoOnScreen),
				LanguageProvider.FindString(LanguageProvider.ResourceType.NightVision),
				"KVM"
			};
			break;
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG341QR:
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MAG274QRX:
		case MonitorFactory.ModelType.MAG281URF:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
		case MonitorFactory.ModelType.MAG275CQRXF:
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
		case MonitorFactory.ModelType.MAG325CQRXF:
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG274UPF:
		case MonitorFactory.ModelType.MAG322UPF:
		case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG274URF_QD:
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
		case MonitorFactory.ModelType.MPG275CQRXF:
		case MonitorFactory.ModelType.MPG325CQRXF:
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
		case MonitorFactory.ModelType.MPG345CQR_QD:
		case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
		case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
		case MonitorFactory.ModelType.MPG322URX_QD_OLED:
		case MonitorFactory.ModelType.MPG272URX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
			NavikeyList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Brightness),
				LanguageProvider.FindString(LanguageProvider.ResourceType.GamingModeSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.SmartCrosshair),
				LanguageProvider.FindString(LanguageProvider.ResourceType.AlarmClock),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InputSourceSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.PIPPBPMode),
				LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InfoOnScreen),
				LanguageProvider.FindString(LanguageProvider.ResourceType.NightVision),
				LanguageProvider.FindString(LanguageProvider.ResourceType.OptixScope),
				"KVM"
			};
			break;
		case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
		case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
			NavikeyList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Brightness),
				LanguageProvider.FindString(LanguageProvider.ResourceType.GamingModeSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.SmartCrosshair),
				LanguageProvider.FindString(LanguageProvider.ResourceType.AlarmClock),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InputSourceSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.PIPPBPMode),
				LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InfoOnScreen),
				LanguageProvider.FindString(LanguageProvider.ResourceType.NightVision),
				"KVM"
			};
			break;
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
			NavikeyList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Brightness),
				LanguageProvider.FindString(LanguageProvider.ResourceType.GamingModeSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.ScreenAssistance),
				LanguageProvider.FindString(LanguageProvider.ResourceType.AlarmClock),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InputSourceSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.PIPPBPMode),
				LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InfoOnScreen),
				LanguageProvider.FindString(LanguageProvider.ResourceType.NightVision),
				"KVM"
			};
			break;
		case MonitorFactory.ModelType.MAG401QR:
			if (devCoordinator.GetUARTVersion() >= 52)
			{
				NavikeyList = new List<string>
				{
					LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
					LanguageProvider.FindString(LanguageProvider.ResourceType.Brightness),
					LanguageProvider.FindString(LanguageProvider.ResourceType.GamingModeSwitch),
					LanguageProvider.FindString(LanguageProvider.ResourceType.ScreenAssistance),
					LanguageProvider.FindString(LanguageProvider.ResourceType.AlarmClock),
					LanguageProvider.FindString(LanguageProvider.ResourceType.InputSourceSwitch),
					LanguageProvider.FindString(LanguageProvider.ResourceType.PIPPBPMode),
					LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate),
					LanguageProvider.FindString(LanguageProvider.ResourceType.InfoOnScreen),
					LanguageProvider.FindString(LanguageProvider.ResourceType.NightVision),
					"KVM"
				};
			}
			else
			{
				NavikeyList = new List<string>
				{
					LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
					LanguageProvider.FindString(LanguageProvider.ResourceType.Brightness),
					LanguageProvider.FindString(LanguageProvider.ResourceType.GamingModeSwitch),
					LanguageProvider.FindString(LanguageProvider.ResourceType.ScreenAssistance),
					LanguageProvider.FindString(LanguageProvider.ResourceType.AlarmClock),
					LanguageProvider.FindString(LanguageProvider.ResourceType.InputSourceSwitch),
					LanguageProvider.FindString(LanguageProvider.ResourceType.PIPPBPMode),
					LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate),
					LanguageProvider.FindString(LanguageProvider.ResourceType.InfoOnScreen),
					LanguageProvider.FindString(LanguageProvider.ResourceType.NightVision),
					LanguageProvider.FindString(LanguageProvider.ResourceType.OptixScope),
					"KVM"
				};
			}
			break;
		case MonitorFactory.ModelType.MPG274URDFWE16M:
			NavikeyList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Brightness),
				LanguageProvider.FindString(LanguageProvider.ResourceType.GamingModeSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.SmartCrosshair),
				LanguageProvider.FindString(LanguageProvider.ResourceType.AlarmClock),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InputSourceSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.PIPPBPMode),
				LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InfoOnScreen),
				LanguageProvider.FindString(LanguageProvider.ResourceType.NightVision),
				LanguageProvider.FindString(LanguageProvider.ResourceType.OptixScope),
				"KVM",
				LanguageProvider.FindString(LanguageProvider.ResourceType.AI_DualMode)
			};
			break;
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
			NavikeyList = new List<string>
			{
				LanguageProvider.FindString(LanguageProvider.ResourceType.OFF),
				LanguageProvider.FindString(LanguageProvider.ResourceType.Brightness),
				LanguageProvider.FindString(LanguageProvider.ResourceType.GamingModeSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.SmartCrosshair),
				LanguageProvider.FindString(LanguageProvider.ResourceType.AlarmClock),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InputSourceSwitch),
				LanguageProvider.FindString(LanguageProvider.ResourceType.PIPPBPMode),
				LanguageProvider.FindString(LanguageProvider.ResourceType.RefreshRate),
				LanguageProvider.FindString(LanguageProvider.ResourceType.InfoOnScreen),
				LanguageProvider.FindString(LanguageProvider.ResourceType.NightVision),
				LanguageProvider.FindString(LanguageProvider.ResourceType.OptixScope),
				LanguageProvider.FindString(LanguageProvider.ResourceType.AI_DualMode)
			};
			break;
		case (MonitorFactory.ModelType)7:
		case (MonitorFactory.ModelType)8:
		case (MonitorFactory.ModelType)15:
		case (MonitorFactory.ModelType)25:
		case (MonitorFactory.ModelType)35:
		case (MonitorFactory.ModelType)39:
		case (MonitorFactory.ModelType)40:
		case (MonitorFactory.ModelType)46:
		case (MonitorFactory.ModelType)47:
		case (MonitorFactory.ModelType)51:
		case (MonitorFactory.ModelType)57:
		case (MonitorFactory.ModelType)59:
		case (MonitorFactory.ModelType)73:
		case (MonitorFactory.ModelType)74:
		case (MonitorFactory.ModelType)84:
		case (MonitorFactory.ModelType)85:
		case (MonitorFactory.ModelType)86:
		case (MonitorFactory.ModelType)87:
		case (MonitorFactory.ModelType)88:
		case (MonitorFactory.ModelType)89:
		case (MonitorFactory.ModelType)90:
		case (MonitorFactory.ModelType)92:
		case (MonitorFactory.ModelType)93:
		case (MonitorFactory.ModelType)102:
		case (MonitorFactory.ModelType)103:
		case (MonitorFactory.ModelType)108:
		case (MonitorFactory.ModelType)112:
		case (MonitorFactory.ModelType)113:
		case (MonitorFactory.ModelType)116:
		case (MonitorFactory.ModelType)121:
		case (MonitorFactory.ModelType)122:
		case MonitorFactory.ModelType.MPG346CQRFX24:
		case (MonitorFactory.ModelType)133:
		case MonitorFactory.ModelType.MPG242RX60N:
			break;
		}
	}

	public void SendCMD(CommandType type, int value)
	{
		BaseCmd cMDs = new BaseCmd
		{
			CmdType = type,
			CmdValue = value
		};
		CMDs cMDs2 = new CMDs();
		cMDs2.SetCMDs(cMDs);
		monitorCtrlUnit.SendCMD(cMDs2, monitorCtrlUnit.GetMonitorIndex());
	}

	public bool IsSupportLongCMD()
	{
		if (LongCMDFactory.IsSupportModel((MonitorFactory.ModelType)devCoordinator.GetCurrentModel()))
		{
			return true;
		}
		return false;
	}

	private void OnPropertyChanged(string propName)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(propName));
		}
	}
}
