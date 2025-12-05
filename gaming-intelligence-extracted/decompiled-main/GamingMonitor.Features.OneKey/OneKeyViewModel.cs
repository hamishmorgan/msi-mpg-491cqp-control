using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using GamingMonitor.Helper;
using GamingMonitor.MutilLanguage;
using GamingMonitor.TabPage.Control;
using GamingMonitor.TabPage.Profile;
using MonitorControlLibrary;

namespace GamingMonitor.Features.OneKey;

internal class OneKeyViewModel : INotifyPropertyChanged
{
	private bool crosshairSizeVisible = true;

	private bool optixscopeSizeVisible = true;

	private MicroKeyUnit microKeyUnit;

	private DeviceCoordinator devCoordinator;

	private MonitorCtrlUnit monitorCtrlUnit;

	private bool funcWarp;

	private ProfileInfo profile;

	private ObservableCollection<BaseRadioBtn> crosshairList = new ObservableCollection<BaseRadioBtn>
	{
		new BaseRadioBtn
		{
			Tag = "1",
			Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_1_red.png")))
		},
		new BaseRadioBtn
		{
			Tag = "2",
			Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_2_red.png")))
		},
		new BaseRadioBtn
		{
			Tag = "3",
			Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_3_red.png")))
		},
		new BaseRadioBtn
		{
			Tag = "4",
			Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_4_red.png")))
		},
		new BaseRadioBtn
		{
			Tag = "5",
			Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_5_red.png")))
		},
		new BaseRadioBtn
		{
			Tag = "6",
			Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_6_red.png")))
		},
		new BaseRadioBtn
		{
			Tag = "7",
			Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_1_white.png")))
		},
		new BaseRadioBtn
		{
			Tag = "8",
			Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_2_white.png")))
		},
		new BaseRadioBtn
		{
			Tag = "9",
			Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_3_white.png")))
		},
		new BaseRadioBtn
		{
			Tag = "10",
			Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_4_white.png")))
		},
		new BaseRadioBtn
		{
			Tag = "11",
			Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_5_white.png")))
		},
		new BaseRadioBtn
		{
			Tag = "12",
			Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_6_white.png")))
		}
	};

	private List<string> scopeSizeList = new List<string>
	{
		LanguageProvider.FindString(LanguageProvider.ResourceType.SmallSize),
		LanguageProvider.FindString(LanguageProvider.ResourceType.MediumSize),
		LanguageProvider.FindString(LanguageProvider.ResourceType.LargeSize)
	};

	private List<string> scopeRatioList = new List<string> { "X1.5", "X2", "X4" };

	private bool optixScopePanelVisible;

	private bool ChangeFuncValue;

	private int crosshairIndex;

	private int crosshairColor = 2;

	private ObservableCollection<BaseRadioBtn> smartcrosshairSizeList = new ObservableCollection<BaseRadioBtn>
	{
		new BaseRadioBtn
		{
			Tag = "0",
			Content = "x0.5"
		},
		new BaseRadioBtn
		{
			Tag = "1",
			Content = "x1.0"
		},
		new BaseRadioBtn
		{
			Tag = "2",
			Content = "x1.5"
		}
	};

	private ObservableCollection<BaseRadioBtn> smartcrosshairList = new ObservableCollection<BaseRadioBtn>
	{
		new BaseRadioBtn
		{
			Tag = "0",
			Content = LanguageProvider.FindString(LanguageProvider.ResourceType.White)
		},
		new BaseRadioBtn
		{
			Tag = "1",
			Content = LanguageProvider.FindString(LanguageProvider.ResourceType.Red)
		},
		new BaseRadioBtn
		{
			Tag = "2",
			Content = LanguageProvider.FindString(LanguageProvider.ResourceType.AutoColor)
		}
	};

	private bool smartCrosshairVisible;

	private List<OneKeyFuncInfo> oneKeyList = new List<OneKeyFuncInfo>();

	private List<string> oneKeyValueList;

	private OneKeyFuncInfo selectedOneKeyFunc = new OneKeyFuncInfo();

	private bool itemListVisible;

	private bool imageVisible;

	private bool screenAssistanceVisible;

	private string selectedFuncValueIndex = string.Empty;

	private ImageBrush oneKeyFuncIcon;

	private string oneKeyFuncIntro = string.Empty;

	public bool CrosshairSizeVisible
	{
		get
		{
			return crosshairSizeVisible;
		}
		set
		{
			crosshairSizeVisible = value;
			OnPropertyChanged("CrosshairSizeVisible");
		}
	}

	public bool OptixScopeSizeVisible
	{
		get
		{
			return optixscopeSizeVisible;
		}
		set
		{
			optixscopeSizeVisible = value;
			OnPropertyChanged("OptixScopeSizeVisible");
		}
	}

	public bool FuncWarp
	{
		get
		{
			return funcWarp;
		}
		set
		{
			funcWarp = value;
			OnPropertyChanged("FuncWarp");
		}
	}

	public ProfileInfo Profile
	{
		get
		{
			return profile;
		}
		set
		{
			profile = value;
			OnPropertyChanged("Profile");
		}
	}

	public List<string> ScopeSizeList
	{
		get
		{
			return scopeSizeList;
		}
		set
		{
			scopeSizeList = value;
			OnPropertyChanged("ScopeSizeList");
		}
	}

	public List<string> ScopeRatioList
	{
		get
		{
			return scopeRatioList;
		}
		set
		{
			scopeRatioList = value;
			OnPropertyChanged("ScopeRatioList");
		}
	}

	public bool OptixScopePanelVisible
	{
		get
		{
			return optixScopePanelVisible;
		}
		set
		{
			optixScopePanelVisible = value;
			OnPropertyChanged("OptixScopePanelVisible");
		}
	}

	public int CrosshairIndex
	{
		get
		{
			return crosshairIndex;
		}
		set
		{
			crosshairIndex = value;
			OnPropertyChanged("CrosshairIndex");
		}
	}

	public int CrosshairColor
	{
		get
		{
			return crosshairColor;
		}
		set
		{
			crosshairColor = value;
			OnPropertyChanged("CrosshairColor");
		}
	}

	public ObservableCollection<BaseRadioBtn> SmartCrosshairSizeList
	{
		get
		{
			return smartcrosshairSizeList;
		}
		set
		{
			smartcrosshairSizeList = value;
			OnPropertyChanged("SmartCrosshairSizeList");
		}
	}

	public ObservableCollection<BaseRadioBtn> SmartCrosshairList
	{
		get
		{
			return smartcrosshairList;
		}
		set
		{
			smartcrosshairList = value;
			OnPropertyChanged("SmartCrosshairList");
		}
	}

	public bool SmartCrosshairVisible
	{
		get
		{
			return smartCrosshairVisible;
		}
		set
		{
			smartCrosshairVisible = value;
			OnPropertyChanged("SmartCrosshairVisible");
		}
	}

	public ObservableCollection<BaseRadioBtn> CrosshairList
	{
		get
		{
			return crosshairList;
		}
		set
		{
			crosshairList = value;
			OnPropertyChanged("CrosshairList");
		}
	}

	public List<OneKeyFuncInfo> OneKeyList
	{
		get
		{
			return oneKeyList;
		}
		set
		{
			oneKeyList = value;
			OnPropertyChanged("OneKeyList");
		}
	}

	public List<string> OneKeyValueList
	{
		get
		{
			return oneKeyValueList;
		}
		set
		{
			oneKeyValueList = value;
			OnPropertyChanged("OneKeyValueList");
		}
	}

	public OneKeyFuncInfo SelectedOneKeyFunc
	{
		get
		{
			return selectedOneKeyFunc;
		}
		set
		{
			selectedOneKeyFunc = value;
			OnPropertyChanged("SelectedOneKeyFunc");
		}
	}

	public bool ItemListVisible
	{
		get
		{
			return itemListVisible;
		}
		set
		{
			itemListVisible = value;
			OnPropertyChanged("ItemListVisible");
		}
	}

	public bool ImageVisible
	{
		get
		{
			return imageVisible;
		}
		set
		{
			imageVisible = value;
			OnPropertyChanged("ImageVisible");
		}
	}

	public bool ScreenAssistanceVisible
	{
		get
		{
			return screenAssistanceVisible;
		}
		set
		{
			screenAssistanceVisible = value;
			OnPropertyChanged("ScreenAssistanceVisible");
		}
	}

	public string SelectedFuncValueIndex
	{
		get
		{
			return selectedFuncValueIndex;
		}
		set
		{
			selectedFuncValueIndex = value;
			OnPropertyChanged("SelectedFuncValueIndex");
		}
	}

	public ImageBrush OneKeyFuncIcon
	{
		get
		{
			return oneKeyFuncIcon;
		}
		set
		{
			oneKeyFuncIcon = value;
			OnPropertyChanged("OneKeyFuncIcon");
		}
	}

	public string OneKeyFuncIntro
	{
		get
		{
			return oneKeyFuncIntro;
		}
		set
		{
			oneKeyFuncIntro = value;
			OnPropertyChanged("OneKeyFuncIntro");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public OneKeyViewModel()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected O, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected O, but got Unknown
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected O, but got Unknown
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected O, but got Unknown
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Expected O, but got Unknown
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Expected O, but got Unknown
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Expected O, but got Unknown
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Expected O, but got Unknown
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Expected O, but got Unknown
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Expected O, but got Unknown
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Expected O, but got Unknown
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Expected O, but got Unknown
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Expected O, but got Unknown
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Expected O, but got Unknown
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Expected O, but got Unknown
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Expected O, but got Unknown
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Expected O, but got Unknown
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Expected O, but got Unknown
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Expected O, but got Unknown
		Init();
	}

	private void Init()
	{
		microKeyUnit = MicroKeyUnit.GetInstance();
		devCoordinator = DeviceCoordinator.GetInstance();
		monitorCtrlUnit = MonitorCtrlUnit.GetInstance();
	}

	public void InitOnekeyList()
	{
		microKeyUnit.LoadMicrokeySetting();
		try
		{
			OneKeyList = microKeyUnit.GetFunctionKetList(devCoordinator.GetUARTVersion());
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.Message);
		}
		MicroKeyUnit.FuncActive func = microKeyUnit.GetModelMicroKeyFun();
		try
		{
			if (func == MicroKeyUnit.FuncActive.SmartProfile && !RegistryUnit.GetFaceGDPRChecked())
			{
				SelectedOneKeyFunc = OneKeyList.First();
			}
			else
			{
				SelectedOneKeyFunc = OneKeyList.Find((OneKeyFuncInfo n) => n.FuncID == (int)func);
			}
		}
		catch
		{
			SelectedOneKeyFunc = OneKeyList.First();
		}
		if (SelectedOneKeyFunc == null)
		{
			SelectedOneKeyFunc = OneKeyList.First();
		}
		SelectedFuncValueIndex = microKeyUnit.GetMicroKeySubValue();
		UpdateUI_ChangeScreenAssistanceIcon();
		if (SelectedOneKeyFunc != null && SelectedOneKeyFunc.FuncID == 6)
		{
			UpdateScreenAssistance();
		}
		UpdateOptixScopeItem();
	}

	private void UpdateOptixScopeItem()
	{
		if (devCoordinator.GetCurrentModel() == 135)
		{
			OptixScopeSizeVisible = false;
		}
		else
		{
			OptixScopeSizeVisible = true;
		}
		ScopeSizeList = OptixScopeItemConverter.OptixScopeSizeList((MonitorFactory.ModelType)devCoordinator.GetCurrentModel(), devCoordinator.GetUARTVersion());
		ScopeRatioList = OptixScopeItemConverter.OptixScopeRatioList((MonitorFactory.ModelType)devCoordinator.GetCurrentModel(), devCoordinator.GetUARTVersion());
	}

	private void UpdateScreenAssistance()
	{
		try
		{
			int num = Convert.ToInt32(SelectedFuncValueIndex);
			CrosshairIndex = num;
			CrosshairColor = Convert.ToInt32(microKeyUnit.GetMicroKeySecondValue());
		}
		catch
		{
		}
	}

	private void UpdateUI_ChangeScreenAssistanceIcon()
	{
		//IL_0b02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0c: Expected O, but got Unknown
		//IL_0b07: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b11: Expected O, but got Unknown
		//IL_0b32: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3c: Expected O, but got Unknown
		//IL_0b37: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b41: Expected O, but got Unknown
		//IL_0b62: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6c: Expected O, but got Unknown
		//IL_0b67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b71: Expected O, but got Unknown
		//IL_0b92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b9c: Expected O, but got Unknown
		//IL_0b97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba1: Expected O, but got Unknown
		//IL_0bc2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bcc: Expected O, but got Unknown
		//IL_0bc7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd1: Expected O, but got Unknown
		//IL_0bf2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bfc: Expected O, but got Unknown
		//IL_0bf7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c01: Expected O, but got Unknown
		//IL_0e52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5c: Expected O, but got Unknown
		//IL_0e57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e61: Expected O, but got Unknown
		//IL_0e82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e8c: Expected O, but got Unknown
		//IL_0e87: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e91: Expected O, but got Unknown
		//IL_0eb2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ebc: Expected O, but got Unknown
		//IL_0eb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec1: Expected O, but got Unknown
		//IL_0ee2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eec: Expected O, but got Unknown
		//IL_0ee7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef1: Expected O, but got Unknown
		//IL_0f12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f1c: Expected O, but got Unknown
		//IL_0f17: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f21: Expected O, but got Unknown
		//IL_0f42: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f4c: Expected O, but got Unknown
		//IL_0f47: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f51: Expected O, but got Unknown
		//IL_0f72: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f7c: Expected O, but got Unknown
		//IL_0f77: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f81: Expected O, but got Unknown
		//IL_0fa2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fac: Expected O, but got Unknown
		//IL_0fa7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb1: Expected O, but got Unknown
		//IL_0fd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fdc: Expected O, but got Unknown
		//IL_0fd7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe1: Expected O, but got Unknown
		//IL_1002: Unknown result type (might be due to invalid IL or missing references)
		//IL_100c: Expected O, but got Unknown
		//IL_1007: Unknown result type (might be due to invalid IL or missing references)
		//IL_1011: Expected O, but got Unknown
		//IL_1032: Unknown result type (might be due to invalid IL or missing references)
		//IL_103c: Expected O, but got Unknown
		//IL_1037: Unknown result type (might be due to invalid IL or missing references)
		//IL_1041: Expected O, but got Unknown
		//IL_1062: Unknown result type (might be due to invalid IL or missing references)
		//IL_106c: Expected O, but got Unknown
		//IL_1067: Unknown result type (might be due to invalid IL or missing references)
		//IL_1071: Expected O, but got Unknown
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Expected O, but got Unknown
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Expected O, but got Unknown
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Expected O, but got Unknown
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Expected O, but got Unknown
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Expected O, but got Unknown
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Expected O, but got Unknown
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Expected O, but got Unknown
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Expected O, but got Unknown
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Expected O, but got Unknown
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Expected O, but got Unknown
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Expected O, but got Unknown
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Expected O, but got Unknown
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Expected O, but got Unknown
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Expected O, but got Unknown
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Expected O, but got Unknown
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Expected O, but got Unknown
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Expected O, but got Unknown
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Expected O, but got Unknown
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Expected O, but got Unknown
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Expected O, but got Unknown
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Expected O, but got Unknown
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Expected O, but got Unknown
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Expected O, but got Unknown
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Expected O, but got Unknown
		//IL_08b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bc: Expected O, but got Unknown
		//IL_08b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c1: Expected O, but got Unknown
		//IL_08e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ec: Expected O, but got Unknown
		//IL_08e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f1: Expected O, but got Unknown
		//IL_0912: Unknown result type (might be due to invalid IL or missing references)
		//IL_091c: Expected O, but got Unknown
		//IL_0917: Unknown result type (might be due to invalid IL or missing references)
		//IL_0921: Expected O, but got Unknown
		//IL_0942: Unknown result type (might be due to invalid IL or missing references)
		//IL_094c: Expected O, but got Unknown
		//IL_0947: Unknown result type (might be due to invalid IL or missing references)
		//IL_0951: Expected O, but got Unknown
		//IL_0972: Unknown result type (might be due to invalid IL or missing references)
		//IL_097c: Expected O, but got Unknown
		//IL_0977: Unknown result type (might be due to invalid IL or missing references)
		//IL_0981: Expected O, but got Unknown
		//IL_09a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ac: Expected O, but got Unknown
		//IL_09a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b1: Expected O, but got Unknown
		//IL_09d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09dc: Expected O, but got Unknown
		//IL_09d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e1: Expected O, but got Unknown
		//IL_0a02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0c: Expected O, but got Unknown
		//IL_0a07: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a11: Expected O, but got Unknown
		//IL_0a32: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3c: Expected O, but got Unknown
		//IL_0a37: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a41: Expected O, but got Unknown
		//IL_0a62: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6c: Expected O, but got Unknown
		//IL_0a67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a71: Expected O, but got Unknown
		//IL_0a92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9c: Expected O, but got Unknown
		//IL_0a97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa1: Expected O, but got Unknown
		//IL_0ac2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0acc: Expected O, but got Unknown
		//IL_0ac7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad1: Expected O, but got Unknown
		//IL_0662: Unknown result type (might be due to invalid IL or missing references)
		//IL_066c: Expected O, but got Unknown
		//IL_0667: Unknown result type (might be due to invalid IL or missing references)
		//IL_0671: Expected O, but got Unknown
		//IL_0692: Unknown result type (might be due to invalid IL or missing references)
		//IL_069c: Expected O, but got Unknown
		//IL_0697: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a1: Expected O, but got Unknown
		//IL_06c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cc: Expected O, but got Unknown
		//IL_06c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d1: Expected O, but got Unknown
		//IL_06f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fc: Expected O, but got Unknown
		//IL_06f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0701: Expected O, but got Unknown
		//IL_0722: Unknown result type (might be due to invalid IL or missing references)
		//IL_072c: Expected O, but got Unknown
		//IL_0727: Unknown result type (might be due to invalid IL or missing references)
		//IL_0731: Expected O, but got Unknown
		//IL_0752: Unknown result type (might be due to invalid IL or missing references)
		//IL_075c: Expected O, but got Unknown
		//IL_0757: Unknown result type (might be due to invalid IL or missing references)
		//IL_0761: Expected O, but got Unknown
		//IL_0782: Unknown result type (might be due to invalid IL or missing references)
		//IL_078c: Expected O, but got Unknown
		//IL_0787: Unknown result type (might be due to invalid IL or missing references)
		//IL_0791: Expected O, but got Unknown
		//IL_07b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bc: Expected O, but got Unknown
		//IL_07b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c1: Expected O, but got Unknown
		//IL_07e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ec: Expected O, but got Unknown
		//IL_07e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f1: Expected O, but got Unknown
		//IL_0812: Unknown result type (might be due to invalid IL or missing references)
		//IL_081c: Expected O, but got Unknown
		//IL_0817: Unknown result type (might be due to invalid IL or missing references)
		//IL_0821: Expected O, but got Unknown
		//IL_0842: Unknown result type (might be due to invalid IL or missing references)
		//IL_084c: Expected O, but got Unknown
		//IL_0847: Unknown result type (might be due to invalid IL or missing references)
		//IL_0851: Expected O, but got Unknown
		//IL_0872: Unknown result type (might be due to invalid IL or missing references)
		//IL_087c: Expected O, but got Unknown
		//IL_0877: Unknown result type (might be due to invalid IL or missing references)
		//IL_0881: Expected O, but got Unknown
		//IL_0412: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Expected O, but got Unknown
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_0421: Expected O, but got Unknown
		//IL_0442: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Expected O, but got Unknown
		//IL_0447: Unknown result type (might be due to invalid IL or missing references)
		//IL_0451: Expected O, but got Unknown
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_047c: Expected O, but got Unknown
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_0481: Expected O, but got Unknown
		//IL_04a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Expected O, but got Unknown
		//IL_04a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b1: Expected O, but got Unknown
		//IL_04d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Expected O, but got Unknown
		//IL_04d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e1: Expected O, but got Unknown
		//IL_0502: Unknown result type (might be due to invalid IL or missing references)
		//IL_050c: Expected O, but got Unknown
		//IL_0507: Unknown result type (might be due to invalid IL or missing references)
		//IL_0511: Expected O, but got Unknown
		//IL_0532: Unknown result type (might be due to invalid IL or missing references)
		//IL_053c: Expected O, but got Unknown
		//IL_0537: Unknown result type (might be due to invalid IL or missing references)
		//IL_0541: Expected O, but got Unknown
		//IL_0562: Unknown result type (might be due to invalid IL or missing references)
		//IL_056c: Expected O, but got Unknown
		//IL_0567: Unknown result type (might be due to invalid IL or missing references)
		//IL_0571: Expected O, but got Unknown
		//IL_0592: Unknown result type (might be due to invalid IL or missing references)
		//IL_059c: Expected O, but got Unknown
		//IL_0597: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a1: Expected O, but got Unknown
		//IL_05c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cc: Expected O, but got Unknown
		//IL_05c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d1: Expected O, but got Unknown
		//IL_05f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fc: Expected O, but got Unknown
		//IL_05f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0601: Expected O, but got Unknown
		//IL_0622: Unknown result type (might be due to invalid IL or missing references)
		//IL_062c: Expected O, but got Unknown
		//IL_0627: Unknown result type (might be due to invalid IL or missing references)
		//IL_0631: Expected O, but got Unknown
		//IL_0c98: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca2: Expected O, but got Unknown
		//IL_0c9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca7: Expected O, but got Unknown
		//IL_0cce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd8: Expected O, but got Unknown
		//IL_0cd3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cdd: Expected O, but got Unknown
		//IL_0d04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0e: Expected O, but got Unknown
		//IL_0d09: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d13: Expected O, but got Unknown
		//IL_0d3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d44: Expected O, but got Unknown
		//IL_0d3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d49: Expected O, but got Unknown
		//IL_0d70: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7a: Expected O, but got Unknown
		//IL_0d75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7f: Expected O, but got Unknown
		//IL_0da6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db0: Expected O, but got Unknown
		//IL_0dab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db5: Expected O, but got Unknown
		//IL_0ddc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de6: Expected O, but got Unknown
		//IL_0de1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0deb: Expected O, but got Unknown
		//IL_0e12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e1c: Expected O, but got Unknown
		//IL_0e17: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e21: Expected O, but got Unknown
		switch ((MonitorFactory.ModelType)devCoordinator.GetCurrentModel())
		{
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.PAG304CR2:
		case MonitorFactory.ModelType.MAG401QR:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
			CrosshairList = new ObservableCollection<BaseRadioBtn>
			{
				new BaseRadioBtn
				{
					Tag = "1",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_1_red.png")))
				},
				new BaseRadioBtn
				{
					Tag = "2",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_2_red.png")))
				},
				new BaseRadioBtn
				{
					Tag = "3",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_3_red.png")))
				},
				new BaseRadioBtn
				{
					Tag = "4",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_4_red.png")))
				},
				new BaseRadioBtn
				{
					Tag = "5",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_6_red.png")))
				},
				new BaseRadioBtn
				{
					Tag = "6",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_5_red.png")))
				},
				new BaseRadioBtn
				{
					Tag = "7",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_1_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "8",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_2_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "9",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_3_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "10",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_4_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "11",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_6_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "12",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_5_white.png")))
				}
			};
			break;
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
			if (devCoordinator.GetUARTVersion() >= 48)
			{
				CrosshairList = new ObservableCollection<BaseRadioBtn>
				{
					new BaseRadioBtn
					{
						Tag = "1",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_1_red.png")))
					},
					new BaseRadioBtn
					{
						Tag = "2",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_2_red.png")))
					},
					new BaseRadioBtn
					{
						Tag = "3",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_3_red.png")))
					},
					new BaseRadioBtn
					{
						Tag = "4",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_4_red.png")))
					},
					new BaseRadioBtn
					{
						Tag = "5",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_6_red.png")))
					},
					new BaseRadioBtn
					{
						Tag = "6",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_5_red.png")))
					},
					new BaseRadioBtn
					{
						Tag = "7",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_1_white.png")))
					},
					new BaseRadioBtn
					{
						Tag = "8",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_2_white.png")))
					},
					new BaseRadioBtn
					{
						Tag = "9",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_3_white.png")))
					},
					new BaseRadioBtn
					{
						Tag = "10",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_4_white.png")))
					},
					new BaseRadioBtn
					{
						Tag = "11",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_6_white.png")))
					},
					new BaseRadioBtn
					{
						Tag = "12",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_5_white.png")))
					}
				};
			}
			else
			{
				CrosshairList = new ObservableCollection<BaseRadioBtn>
				{
					new BaseRadioBtn
					{
						Tag = "1",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_1_red.png")))
					},
					new BaseRadioBtn
					{
						Tag = "2",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_2_red.png")))
					},
					new BaseRadioBtn
					{
						Tag = "3",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_3_red.png")))
					},
					new BaseRadioBtn
					{
						Tag = "4",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_4_red.png")))
					},
					new BaseRadioBtn
					{
						Tag = "5",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_5_red.png")))
					},
					new BaseRadioBtn
					{
						Tag = "6",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_6_red.png")))
					},
					new BaseRadioBtn
					{
						Tag = "7",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_1_white.png")))
					},
					new BaseRadioBtn
					{
						Tag = "8",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_2_white.png")))
					},
					new BaseRadioBtn
					{
						Tag = "9",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_3_white.png")))
					},
					new BaseRadioBtn
					{
						Tag = "10",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_4_white.png")))
					},
					new BaseRadioBtn
					{
						Tag = "11",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_5_white.png")))
					},
					new BaseRadioBtn
					{
						Tag = "12",
						Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_6_white.png")))
					}
				};
			}
			break;
		case MonitorFactory.ModelType.MAG301RF:
			CrosshairList = new ObservableCollection<BaseRadioBtn>
			{
				new BaseRadioBtn
				{
					Tag = "1",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_1_red.png")))
				},
				new BaseRadioBtn
				{
					Tag = "2",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_2_red.png")))
				},
				new BaseRadioBtn
				{
					Tag = "3",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_3_red.png")))
				},
				new BaseRadioBtn
				{
					Tag = "4",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_4_red.png")))
				},
				new BaseRadioBtn
				{
					Tag = "5",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_5_red.png")))
				},
				new BaseRadioBtn
				{
					Tag = "6",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_6_red.png")))
				},
				new BaseRadioBtn
				{
					Tag = "7",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_1_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "8",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_2_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "9",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_3_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "10",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_4_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "11",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_5_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "12",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_v2_icon_6_white.png")))
				}
			};
			break;
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.MPG341QR:
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MAG321QR:
		case MonitorFactory.ModelType.MAG274QRX:
		case MonitorFactory.ModelType.MAG274CP:
		case MonitorFactory.ModelType.MAG281URF:
		case MonitorFactory.ModelType.MAG281URV:
		case MonitorFactory.ModelType.MPG273CQR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
		case MonitorFactory.ModelType.MAG321QR_QD:
		case MonitorFactory.ModelType.MAG275CQRXF:
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
		case MonitorFactory.ModelType.MAG325CQRXF:
		case MonitorFactory.ModelType.MAG325CQRF_QD:
		case MonitorFactory.ModelType.MAG275CQRF_QD:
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
		case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
		case MonitorFactory.ModelType.MPG345CQR_QD:
		case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
		case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
		case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
		case MonitorFactory.ModelType.MPG322URX_QD_OLED:
		case MonitorFactory.ModelType.MPG272URX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
		case MonitorFactory.ModelType.MPG346CQRFX24:
		case MonitorFactory.ModelType.MPG274URDFWE16M:
		case MonitorFactory.ModelType.MPG242RX60N:
			CrosshairList = new ObservableCollection<BaseRadioBtn>
			{
				new BaseRadioBtn
				{
					Tag = "1",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/GI/crosshair_v2_icon_1_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "2",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/GI/crosshair_v2_icon_2_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "3",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/GI/crosshair_v2_icon_3_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "4",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/GI/crosshair_v2_icon_4_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "5",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/GI/crosshair_v2_icon_6_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "6",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/GI/crosshair_v2_icon_5_white.png")))
				}
			};
			break;
		case MonitorFactory.ModelType.MPG271QR_QD_OLED_X50:
		{
			string keyValue = string.Empty;
			string empty = string.Empty;
			RegistryUnit.TryGetKeyValue(RegistryUnit.ThemeSettingKeyPath, "Type", out keyValue);
			switch (keyValue)
			{
			default:
				empty = "pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/GI/";
				break;
			case "MAG":
			case "MEG":
			case "MPG":
				empty = "pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/MPG/";
				break;
			}
			CrosshairList = new ObservableCollection<BaseRadioBtn>
			{
				new BaseRadioBtn
				{
					Tag = "1",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri(empty + "crosshair_btn_icon1.png")))
				},
				new BaseRadioBtn
				{
					Tag = "2",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri(empty + "crosshair_btn_icon2.png")))
				},
				new BaseRadioBtn
				{
					Tag = "3",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri(empty + "crosshair_btn_icon3.png")))
				},
				new BaseRadioBtn
				{
					Tag = "4",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri(empty + "crosshair_btn_icon4.png")))
				},
				new BaseRadioBtn
				{
					Tag = "5",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri(empty + "crosshair_btn_icon6.png")))
				},
				new BaseRadioBtn
				{
					Tag = "6",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri(empty + "crosshair_btn_icon5.png")))
				},
				new BaseRadioBtn
				{
					Tag = "7",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri(empty + "crosshair_btn_icon7.png")))
				},
				new BaseRadioBtn
				{
					Tag = "8",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri(empty + "crosshair_btn_icon8.png")))
				}
			};
			break;
		}
		default:
			CrosshairList = new ObservableCollection<BaseRadioBtn>
			{
				new BaseRadioBtn
				{
					Tag = "1",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_1_red.png")))
				},
				new BaseRadioBtn
				{
					Tag = "2",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_2_red.png")))
				},
				new BaseRadioBtn
				{
					Tag = "3",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_3_red.png")))
				},
				new BaseRadioBtn
				{
					Tag = "4",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_4_red.png")))
				},
				new BaseRadioBtn
				{
					Tag = "5",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_5_red.png")))
				},
				new BaseRadioBtn
				{
					Tag = "6",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_6_red.png")))
				},
				new BaseRadioBtn
				{
					Tag = "7",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_1_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "8",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_2_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "9",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_3_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "10",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_4_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "11",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_5_white.png")))
				},
				new BaseRadioBtn
				{
					Tag = "12",
					Background = new ImageBrush((ImageSource)new BitmapImage(new Uri("pack://application:,,,/GamingIntelligence;component/TabPage/Resources/Images/crosshair_icon_6_white.png")))
				}
			};
			break;
		}
		if (devCoordinator.GetCurrentModel() == 135)
		{
			SmartCrosshairList = new ObservableCollection<BaseRadioBtn>
			{
				new BaseRadioBtn
				{
					Tag = "0",
					Content = "Adaptive"
				},
				new BaseRadioBtn
				{
					Tag = "1",
					Content = LanguageProvider.FindString(LanguageProvider.ResourceType.Customize)
				}
			};
		}
		else
		{
			SmartCrosshairList = new ObservableCollection<BaseRadioBtn>
			{
				new BaseRadioBtn
				{
					Tag = "0",
					Content = LanguageProvider.FindString(LanguageProvider.ResourceType.White)
				},
				new BaseRadioBtn
				{
					Tag = "1",
					Content = LanguageProvider.FindString(LanguageProvider.ResourceType.Red)
				},
				new BaseRadioBtn
				{
					Tag = "2",
					Content = LanguageProvider.FindString(LanguageProvider.ResourceType.AutoColor)
				}
			};
		}
		if (devCoordinator.GetCurrentModel() == 135)
		{
			CrosshairSizeVisible = true;
		}
		else
		{
			CrosshairSizeVisible = false;
		}
	}

	public void UpdateOneKeyList(OneKeyFuncInfo func)
	{
		microKeyUnit.ChangeOneKeyFunction((MonitorFactory.ModelType)devCoordinator.GetCurrentModel(), (MicroKeyUnit.FuncActive)func.FuncID);
		List<string> keySubValueList = microKeyUnit.GetKeySubValueList((MonitorFactory.ModelType)devCoordinator.GetCurrentModel());
		if (keySubValueList != null)
		{
			OneKeyValueList = keySubValueList;
		}
		MicroKeyUnit.FuncActive funcID = (MicroKeyUnit.FuncActive)func.FuncID;
		SelectedFuncValueIndex = microKeyUnit.GetMicroKeySubValue();
		switch (funcID)
		{
		case MicroKeyUnit.FuncActive.Foreground:
		case MicroKeyUnit.FuncActive.SwitchSplitWindow:
		case MicroKeyUnit.FuncActive.ProfileSwitch:
		case MicroKeyUnit.FuncActive.PIP:
		case MicroKeyUnit.FuncActive.PBP:
		case MicroKeyUnit.FuncActive.AmbientLight:
		case MicroKeyUnit.FuncActive.SmartProfile:
		case MicroKeyUnit.FuncActive.SoundTune:
		case MicroKeyUnit.FuncActive.AmbientRGBLight:
			ImageVisible = true;
			ItemListVisible = false;
			ScreenAssistanceVisible = false;
			SmartCrosshairVisible = false;
			OptixScopePanelVisible = false;
			break;
		case MicroKeyUnit.FuncActive.SplitAction:
		case MicroKeyUnit.FuncActive.Profile:
		case MicroKeyUnit.FuncActive.NightVision:
		case MicroKeyUnit.FuncActive.InputSource:
		case MicroKeyUnit.FuncActive.AutoBrightnessControl:
		case MicroKeyUnit.FuncActive.KVM:
			ImageVisible = false;
			ItemListVisible = true;
			ScreenAssistanceVisible = false;
			SmartCrosshairVisible = false;
			OptixScopePanelVisible = false;
			break;
		case MicroKeyUnit.FuncActive.Crosshair:
			ImageVisible = false;
			ItemListVisible = false;
			ScreenAssistanceVisible = true;
			SmartCrosshairVisible = false;
			OptixScopePanelVisible = false;
			UpdateScreenAssistance();
			break;
		case MicroKeyUnit.FuncActive.SmartCrosshair:
			ImageVisible = false;
			ItemListVisible = false;
			ScreenAssistanceVisible = false;
			SmartCrosshairVisible = true;
			OptixScopePanelVisible = false;
			UpdateScreenAssistance();
			break;
		case MicroKeyUnit.FuncActive.AICrosshair:
			ImageVisible = false;
			ItemListVisible = false;
			ScreenAssistanceVisible = false;
			SmartCrosshairVisible = true;
			OptixScopePanelVisible = false;
			UpdateScreenAssistance();
			break;
		case MicroKeyUnit.FuncActive.OptixScope:
			ImageVisible = false;
			ItemListVisible = false;
			ScreenAssistanceVisible = false;
			SmartCrosshairVisible = false;
			OptixScopePanelVisible = true;
			break;
		}
		ChangeFunctionIntro(funcID);
	}

	private void ChangeFunctionIntro(MicroKeyUnit.FuncActive func)
	{
		switch (func)
		{
		case MicroKeyUnit.FuncActive.SplitAction:
			OneKeyFuncIntro = LanguageProvider.FindString(LanguageProvider.ResourceType.MacroSplitAction);
			break;
		case MicroKeyUnit.FuncActive.InputSource:
			OneKeyFuncIntro = LanguageProvider.FindString(LanguageProvider.ResourceType.MacroInputSource);
			break;
		case MicroKeyUnit.FuncActive.NightVision:
			OneKeyFuncIntro = LanguageProvider.FindString(LanguageProvider.ResourceType.MacroNightVision);
			break;
		case MicroKeyUnit.FuncActive.KVM:
			OneKeyFuncIntro = LanguageProvider.FindString(LanguageProvider.ResourceType.MacroKVM);
			break;
		default:
			OneKeyFuncIntro = string.Empty;
			break;
		}
	}

	public void UpdateOneKeyFuncValue(string value)
	{
		if (ChangeFuncValue)
		{
			try
			{
				microKeyUnit.ChangeOneKeyFunValue((MonitorFactory.ModelType)devCoordinator.GetCurrentModel(), value);
			}
			catch
			{
			}
			ChangeFuncValue = false;
		}
	}

	public void UpdateOneKeyFuncSubValue(string value)
	{
		if (ChangeFuncValue)
		{
			try
			{
				microKeyUnit.ChangeOneKeyFunSubValue((MonitorFactory.ModelType)devCoordinator.GetCurrentModel(), value);
			}
			catch
			{
			}
			ChangeFuncValue = false;
		}
	}

	public void UpdateOneKeyFuncThirdValue(string value)
	{
		if (ChangeFuncValue)
		{
			try
			{
				microKeyUnit.ChangeOneKeyFunThirdValue((MonitorFactory.ModelType)devCoordinator.GetCurrentModel(), value);
			}
			catch
			{
			}
			ChangeFuncValue = false;
		}
	}

	public void OnChangeFuncValue()
	{
		ChangeFuncValue = true;
	}

	public void EditFunction()
	{
		MicroKeyUnit.FuncActive funcID = (MicroKeyUnit.FuncActive)SelectedOneKeyFunc.FuncID;
		microKeyUnit.SwitchToFunctionPage(funcID);
	}

	public MicroKeyUnit.FuncActive GetFuncType()
	{
		return (MicroKeyUnit.FuncActive)SelectedOneKeyFunc.FuncID;
	}

	public void CheckOneKeyVisableOfList()
	{
		foreach (OneKeyFuncInfo oneKey in OneKeyList)
		{
			if (oneKey.FuncID == 12)
			{
				if (RegistryUnit.GetFaceGDPRChecked())
				{
					oneKey.Enabled = true;
				}
				else
				{
					oneKey.Enabled = false;
				}
			}
		}
	}

	public void InitProfile()
	{
		Profile = monitorCtrlUnit.GetCurProfile();
	}

	public string GetFunctionItem()
	{
		return microKeyUnit.GetMicroKeySubValue();
	}

	public bool GetFunctionValue(out int returnValue)
	{
		returnValue = 0;
		string microKeySubValue = microKeyUnit.GetMicroKeySubValue();
		if (string.IsNullOrEmpty(microKeySubValue))
		{
			return false;
		}
		try
		{
			returnValue = Convert.ToInt32(microKeySubValue);
			return true;
		}
		catch
		{
			return false;
		}
	}

	public bool GetFunctionSecondValue(out int returnValue)
	{
		returnValue = 0;
		string microKeySecondValue = microKeyUnit.GetMicroKeySecondValue();
		if (string.IsNullOrEmpty(microKeySecondValue))
		{
			return false;
		}
		try
		{
			returnValue = Convert.ToInt32(microKeySecondValue);
			return true;
		}
		catch
		{
			return false;
		}
	}

	public bool GetFunctionThirdValue(out int returnValue)
	{
		returnValue = 0;
		string microKeyThirdValue = microKeyUnit.GetMicroKeyThirdValue();
		if (string.IsNullOrEmpty(microKeyThirdValue))
		{
			return false;
		}
		try
		{
			returnValue = Convert.ToInt32(microKeyThirdValue);
			return true;
		}
		catch
		{
			return false;
		}
	}

	private void OnPropertyChanged(string propName)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(propName));
		}
	}
}
