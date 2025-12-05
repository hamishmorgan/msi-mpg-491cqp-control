using System.Collections.Generic;
using System.ComponentModel;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Profile.Info;

public class ImageSetting : INotifyPropertyChanged
{
	private BaseCmd localDimmingCustom = new BaseCmd
	{
		CmdType = CommandType.LocalDimming_Custom,
		CmdValue = 255,
		DelayTime = 200
	};

	private bool screensize_auto = true;

	private bool screensize_43 = true;

	private bool screensize_169 = true;

	private bool screensize_11 = true;

	private bool screensize_219 = true;

	private bool screensize_1610 = true;

	private bool screensize_329 = true;

	private bool screensize_245 = true;

	private bool screensize_27 = true;

	private bool colorTemperatureCustomEnable = true;

	private BaseCmd sixAxisColorR = new BaseCmd
	{
		CmdType = CommandType.SixAxisColorR,
		CmdValue = 50,
		DelayTime = 200
	};

	private BaseCmd sixAxisColorG = new BaseCmd
	{
		CmdType = CommandType.SixAxisColorG,
		CmdValue = 50,
		DelayTime = 200
	};

	private BaseCmd sixAxisColorB = new BaseCmd
	{
		CmdType = CommandType.SixAxisColorB,
		CmdValue = 50,
		DelayTime = 200
	};

	private BaseCmd sixAxisColorC = new BaseCmd
	{
		CmdType = CommandType.SixAxisColorC,
		CmdValue = 50,
		DelayTime = 200
	};

	private BaseCmd sixAxisColorM = new BaseCmd
	{
		CmdType = CommandType.SixAxisColorM,
		CmdValue = 50,
		DelayTime = 200
	};

	private BaseCmd sixAxisColorY = new BaseCmd
	{
		CmdType = CommandType.SixAxisColorY,
		CmdValue = 50,
		DelayTime = 200
	};

	private BaseCmd saturation = new BaseCmd
	{
		CmdType = CommandType.Saturation,
		CmdValue = 50,
		DelayTime = 200
	};

	private BaseCmd saturationRGB = new BaseCmd
	{
		CmdType = CommandType.SaturationRGB,
		CmdValue = 50050050,
		DelayTime = 200
	};

	private BaseCmd saturationCMY = new BaseCmd
	{
		CmdType = CommandType.SaturationCMY,
		CmdValue = 50050050,
		DelayTime = 200
	};

	private int saturationR = 50;

	private int saturationG = 50;

	private int saturationB = 50;

	private int saturationC = 50;

	private int saturationM = 50;

	private int saturationY = 50;

	private BaseCmd hue = new BaseCmd
	{
		CmdType = CommandType.Hue,
		CmdValue = 50,
		DelayTime = 200
	};

	private BaseCmd hueRGB = new BaseCmd
	{
		CmdType = CommandType.HueRGB,
		CmdValue = 50050050,
		DelayTime = 200
	};

	private BaseCmd hueCMY = new BaseCmd
	{
		CmdType = CommandType.HueCMY,
		CmdValue = 50050050,
		DelayTime = 200
	};

	private int hueR = 50;

	private int hueG = 50;

	private int hueB = 50;

	private int hueC = 50;

	private int hueM = 50;

	private int hueY = 50;

	private BaseCmd gamma = new BaseCmd
	{
		CmdType = CommandType.Gamma,
		CmdValue = 2,
		DelayTime = 200
	};

	private BaseCmd haloDimming = new BaseCmd
	{
		CmdType = CommandType.HaloDimming,
		CmdValue = 50,
		DelayTime = 200
	};

	private BaseCmd brightnessUniformity = new BaseCmd
	{
		CmdType = CommandType.BrightnessUniformity,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd localDimming = new BaseCmd
	{
		CmdType = CommandType.LocalDimming,
		CmdValue = 1,
		DelayTime = 200
	};

	private BaseCmd brightness = new BaseCmd
	{
		CmdType = CommandType.Brightness,
		CmdValue = 80,
		DelayTime = 200
	};

	private BaseCmd contrast = new BaseCmd
	{
		CmdType = CommandType.Contrast,
		CmdValue = 80,
		DelayTime = 200
	};

	private BaseCmd sharpness = new BaseCmd
	{
		CmdType = CommandType.Sharpness,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd colorTemperauter = new BaseCmd
	{
		CmdType = CommandType.ColorTemperature,
		CmdValue = 1,
		DelayTime = 200
	};

	private BaseCmd colorAll = new BaseCmd
	{
		CmdType = CommandType.Color,
		CmdValue = 50050050,
		DelayTime = 200
	};

	private BaseCmd colorR = new BaseCmd
	{
		CmdType = CommandType.ColorR,
		CmdValue = 50,
		DelayTime = 200
	};

	private BaseCmd colorG = new BaseCmd
	{
		CmdType = CommandType.ColorG,
		CmdValue = 50,
		DelayTime = 200
	};

	private BaseCmd colorB = new BaseCmd
	{
		CmdType = CommandType.ColorB,
		CmdValue = 50,
		DelayTime = 200
	};

	private BaseCmd screenSize = new BaseCmd
	{
		CmdType = CommandType.ScreenSize,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd aspectRatio = new BaseCmd
	{
		CmdType = CommandType.AspectRatio,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd displayHDR = new BaseCmd
	{
		CmdType = CommandType.DisplayHDR,
		CmdValue = 0,
		DelayTime = 200
	};

	public BaseCmd LocalDimmingCustom
	{
		get
		{
			return localDimmingCustom;
		}
		set
		{
			localDimmingCustom = value;
			OnPropertyChanged("LocalDimmingCustom");
		}
	}

	public bool Screensize_Auto
	{
		get
		{
			return screensize_auto;
		}
		set
		{
			screensize_auto = value;
			OnPropertyChanged("Screensize_Auto");
		}
	}

	public bool Screensize_43
	{
		get
		{
			return screensize_43;
		}
		set
		{
			screensize_43 = value;
			OnPropertyChanged("Screensize_43");
		}
	}

	public bool Screensize_169
	{
		get
		{
			return screensize_169;
		}
		set
		{
			screensize_169 = value;
			OnPropertyChanged("Screensize_169");
		}
	}

	public bool Screensize_11
	{
		get
		{
			return screensize_11;
		}
		set
		{
			screensize_11 = value;
			OnPropertyChanged("Screensize_11");
		}
	}

	public bool Screensize_219
	{
		get
		{
			return screensize_219;
		}
		set
		{
			screensize_219 = value;
			OnPropertyChanged("Screensize_219");
		}
	}

	public bool Screensize_1610
	{
		get
		{
			return screensize_1610;
		}
		set
		{
			screensize_1610 = value;
			OnPropertyChanged("Screensize_1610");
		}
	}

	public bool Screensize_329
	{
		get
		{
			return screensize_329;
		}
		set
		{
			screensize_329 = value;
			OnPropertyChanged("Screensize_329");
		}
	}

	public bool Screensize_245
	{
		get
		{
			return screensize_245;
		}
		set
		{
			screensize_245 = value;
			OnPropertyChanged("Screensize_245");
		}
	}

	public bool Screensize_27
	{
		get
		{
			return screensize_27;
		}
		set
		{
			screensize_27 = value;
			OnPropertyChanged("Screensize_27");
		}
	}

	public bool ColorTemperatureCustomEnable
	{
		get
		{
			return colorTemperatureCustomEnable;
		}
		set
		{
			colorTemperatureCustomEnable = value;
			OnPropertyChanged("ColorTemperatureCustomEnable");
		}
	}

	public BaseCmd SixAxisColorR
	{
		get
		{
			return sixAxisColorR;
		}
		set
		{
			sixAxisColorR = value;
			OnPropertyChanged("SixAxisColorR");
		}
	}

	public BaseCmd SixAxisColorG
	{
		get
		{
			return sixAxisColorG;
		}
		set
		{
			sixAxisColorG = value;
			OnPropertyChanged("SixAxisColorG");
		}
	}

	public BaseCmd SixAxisColorB
	{
		get
		{
			return sixAxisColorB;
		}
		set
		{
			sixAxisColorB = value;
			OnPropertyChanged("SixAxisColorB");
		}
	}

	public BaseCmd SixAxisColorC
	{
		get
		{
			return sixAxisColorC;
		}
		set
		{
			sixAxisColorC = value;
			OnPropertyChanged("SixAxisColorC");
		}
	}

	public BaseCmd SixAxisColorM
	{
		get
		{
			return sixAxisColorM;
		}
		set
		{
			sixAxisColorM = value;
			OnPropertyChanged("SixAxisColorM");
		}
	}

	public BaseCmd SixAxisColorY
	{
		get
		{
			return sixAxisColorY;
		}
		set
		{
			sixAxisColorY = value;
			OnPropertyChanged("SixAxisColorY");
		}
	}

	public BaseCmd Saturation
	{
		get
		{
			return saturation;
		}
		set
		{
			saturation = value;
			OnPropertyChanged("Saturation");
		}
	}

	public BaseCmd SaturationRGB
	{
		get
		{
			return saturationRGB;
		}
		set
		{
			saturationRGB = value;
			OnPropertyChanged("SaturationRGB");
		}
	}

	public BaseCmd SaturationCMY
	{
		get
		{
			return saturationCMY;
		}
		set
		{
			saturationCMY = value;
			OnPropertyChanged("SaturationCMY");
		}
	}

	public int SaturationR
	{
		get
		{
			return saturationR;
		}
		set
		{
			saturationR = value;
			OnPropertyChanged("SaturationR");
		}
	}

	public int SaturationG
	{
		get
		{
			return saturationG;
		}
		set
		{
			saturationG = value;
			OnPropertyChanged("SaturationG");
		}
	}

	public int SaturationB
	{
		get
		{
			return saturationB;
		}
		set
		{
			saturationB = value;
			OnPropertyChanged("SaturationB");
		}
	}

	public int SaturationC
	{
		get
		{
			return saturationC;
		}
		set
		{
			saturationC = value;
			OnPropertyChanged("SaturationC");
		}
	}

	public int SaturationM
	{
		get
		{
			return saturationM;
		}
		set
		{
			saturationM = value;
			OnPropertyChanged("SaturationM");
		}
	}

	public int SaturationY
	{
		get
		{
			return saturationY;
		}
		set
		{
			saturationY = value;
			OnPropertyChanged("SaturationY");
		}
	}

	public BaseCmd Hue
	{
		get
		{
			return hue;
		}
		set
		{
			hue = value;
			OnPropertyChanged("Hue");
		}
	}

	public BaseCmd HueRGB
	{
		get
		{
			return hueRGB;
		}
		set
		{
			hueRGB = value;
			OnPropertyChanged("HueRGB");
		}
	}

	public BaseCmd HueCMY
	{
		get
		{
			return hueCMY;
		}
		set
		{
			hueCMY = value;
			OnPropertyChanged("HueCMY");
		}
	}

	public int HueR
	{
		get
		{
			return hueR;
		}
		set
		{
			hueR = value;
			OnPropertyChanged("HueR");
		}
	}

	public int HueG
	{
		get
		{
			return hueG;
		}
		set
		{
			hueG = value;
			OnPropertyChanged("HueG");
		}
	}

	public int HueB
	{
		get
		{
			return hueB;
		}
		set
		{
			hueB = value;
			OnPropertyChanged("HueB");
		}
	}

	public int HueC
	{
		get
		{
			return hueC;
		}
		set
		{
			hueC = value;
			OnPropertyChanged("HueC");
		}
	}

	public int HueM
	{
		get
		{
			return hueM;
		}
		set
		{
			hueM = value;
			OnPropertyChanged("HueM");
		}
	}

	public int HueY
	{
		get
		{
			return hueY;
		}
		set
		{
			hueY = value;
			OnPropertyChanged("HueY");
		}
	}

	public BaseCmd Gamma
	{
		get
		{
			return gamma;
		}
		set
		{
			gamma = value;
			OnPropertyChanged("Gamma");
		}
	}

	public BaseCmd HaloDimming
	{
		get
		{
			return haloDimming;
		}
		set
		{
			haloDimming = value;
			OnPropertyChanged("HaloDimming");
		}
	}

	public BaseCmd BrightnessUniformity
	{
		get
		{
			return brightnessUniformity;
		}
		set
		{
			brightnessUniformity = value;
			OnPropertyChanged("BrightnessUniformity");
		}
	}

	public BaseCmd LocalDimming
	{
		get
		{
			return localDimming;
		}
		set
		{
			localDimming = value;
			OnPropertyChanged("LocalDimming");
		}
	}

	public BaseCmd Brightness
	{
		get
		{
			return brightness;
		}
		set
		{
			brightness = value;
			OnPropertyChanged("Brightness");
		}
	}

	public BaseCmd Contrast
	{
		get
		{
			return contrast;
		}
		set
		{
			contrast = value;
			OnPropertyChanged("Contrast");
		}
	}

	public BaseCmd Sharpness
	{
		get
		{
			return sharpness;
		}
		set
		{
			sharpness = value;
			OnPropertyChanged("Sharpness");
		}
	}

	public BaseCmd ColorTemperauter
	{
		get
		{
			return colorTemperauter;
		}
		set
		{
			colorTemperauter = value;
			OnPropertyChanged("ColorTemperauter");
		}
	}

	public BaseCmd ColorAll
	{
		get
		{
			return colorAll;
		}
		set
		{
			colorAll = value;
			OnPropertyChanged("ColorAll");
		}
	}

	public BaseCmd ColorR
	{
		get
		{
			return colorR;
		}
		set
		{
			colorR = value;
			OnPropertyChanged("ColorR");
		}
	}

	public BaseCmd ColorG
	{
		get
		{
			return colorG;
		}
		set
		{
			colorG = value;
			OnPropertyChanged("ColorG");
		}
	}

	public BaseCmd ColorB
	{
		get
		{
			return colorB;
		}
		set
		{
			colorB = value;
			OnPropertyChanged("ColorB");
		}
	}

	public BaseCmd ScreenSize
	{
		get
		{
			return screenSize;
		}
		set
		{
			screenSize = value;
			OnPropertyChanged("ScreenSize");
		}
	}

	public BaseCmd AspectRatio
	{
		get
		{
			return aspectRatio;
		}
		set
		{
			aspectRatio = value;
			OnPropertyChanged("AspectRatio");
		}
	}

	public BaseCmd DisplayHDR
	{
		get
		{
			return displayHDR;
		}
		set
		{
			displayHDR = value;
			OnPropertyChanged("DisplayHDR");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public List<BaseCmd> SetCmds()
	{
		return new List<BaseCmd> { Sharpness };
	}

	public List<BaseCmd> GetCmds(MonitorFactory.ModelType mode, int version)
	{
		List<BaseCmd> list = new List<BaseCmd>();
		list.Add(Brightness);
		list.Add(Contrast);
		list.Add(Sharpness);
		list.Add(ColorTemperauter);
		list.Add(ColorAll);
		switch (mode)
		{
		case MonitorFactory.ModelType.MPG27C:
			if (version >= 16)
			{
				list.Add(AspectRatio);
			}
			break;
		case MonitorFactory.ModelType.MPG27CQ:
		case MonitorFactory.ModelType.MAG271CQR:
		case MonitorFactory.ModelType.MPG27CQ2:
		case MonitorFactory.ModelType.MAG321CQR:
		case MonitorFactory.ModelType.MAG321CURV:
		case MonitorFactory.ModelType.MAG322CQRV:
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MPG341CQRV:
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
		case MonitorFactory.ModelType.MAG271CQP:
		case MonitorFactory.ModelType.MAG272QP:
		case MonitorFactory.ModelType.MAG272CR:
		case MonitorFactory.ModelType.MAG322C:
		case MonitorFactory.ModelType.MAG301CR:
		case MonitorFactory.ModelType.MAG273:
		case MonitorFactory.ModelType.MAG273R:
		case MonitorFactory.ModelType.MAG240CR:
		case MonitorFactory.ModelType.MAG274:
		case MonitorFactory.ModelType.MAG274R:
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MAG271VCR:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.AG321CR:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.PAG304CR2:
		case MonitorFactory.ModelType.MAG272CQP:
		case MonitorFactory.ModelType.MAG322CQP:
		case MonitorFactory.ModelType.MAG301RF:
		case MonitorFactory.ModelType.MAG245R:
		case MonitorFactory.ModelType.MAG275R:
		case MonitorFactory.ModelType.MPG341QR:
		case MonitorFactory.ModelType.MAG273R2:
		case MonitorFactory.ModelType.MAG301CR3:
		case MonitorFactory.ModelType.MAG274R2:
		case MonitorFactory.ModelType.MAG2742:
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MAG2732:
		case MonitorFactory.ModelType.MAG321QR:
		case MonitorFactory.ModelType.MAG274QRX:
		case MonitorFactory.ModelType.MAG245R2:
		case MonitorFactory.ModelType.MAG275R2:
		case MonitorFactory.ModelType.MAG274CP:
		case MonitorFactory.ModelType.MAG281URF:
		case MonitorFactory.ModelType.MAG281URV:
		case MonitorFactory.ModelType.MPG273CQR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
		case MonitorFactory.ModelType.MAG401QR:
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
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
		case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG274URF_QD:
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
		case MonitorFactory.ModelType.MPG275CQRXF:
		case MonitorFactory.ModelType.MPG325CQRXF:
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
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
			list.Add(ScreenSize);
			break;
		case MonitorFactory.ModelType.MAG241C:
		case MonitorFactory.ModelType.MAG271C:
		case MonitorFactory.ModelType.MAG241CR:
		case MonitorFactory.ModelType.MAG271CR:
		case MonitorFactory.ModelType.MAG271R:
		case MonitorFactory.ModelType.MAG271V:
			list.Add(AspectRatio);
			break;
		}
		switch (mode)
		{
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
			if (version >= 54)
			{
				list.Add(LocalDimming);
			}
			break;
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG322UPF:
			list.Add(LocalDimming);
			break;
		}
		if (mode == MonitorFactory.ModelType.MPG274URDFWE16M)
		{
			list.Add(LocalDimming);
			list.Add(HaloDimming);
			list.Add(BrightnessUniformity);
			if (version >= 21)
			{
				list.Add(LocalDimmingCustom);
			}
		}
		switch (mode)
		{
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
		case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
		case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
		case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
		case MonitorFactory.ModelType.MPG322URX_QD_OLED:
		case MonitorFactory.ModelType.MPG272URX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
		case MonitorFactory.ModelType.MPG274URDFWE16M:
			list.Add(DisplayHDR);
			break;
		}
		if (mode == MonitorFactory.ModelType.MPG242RX60N)
		{
			list.Add(Saturation);
			list.Add(SaturationRGB);
			list.Add(SaturationCMY);
			list.Add(Hue);
			list.Add(HueRGB);
			list.Add(HueCMY);
			list.Add(Gamma);
		}
		return list;
	}

	public List<BaseCmd> AllCmds(MonitorFactory.ModelType mode, int version)
	{
		List<BaseCmd> list = new List<BaseCmd>();
		list.Add(Brightness);
		list.Add(Contrast);
		list.Add(Sharpness);
		list.Add(ColorTemperauter);
		list.Add(ColorAll);
		switch (mode)
		{
		case MonitorFactory.ModelType.MPG27C:
		case MonitorFactory.ModelType.MAG241C:
		case MonitorFactory.ModelType.MAG271C:
		case MonitorFactory.ModelType.MAG241CR:
		case MonitorFactory.ModelType.MAG271CR:
		case MonitorFactory.ModelType.MAG271R:
		case MonitorFactory.ModelType.MAG271V:
			list.Add(AspectRatio);
			break;
		case MonitorFactory.ModelType.MPG27CQ:
		case MonitorFactory.ModelType.MAG271CQR:
		case MonitorFactory.ModelType.MPG27CQ2:
		case MonitorFactory.ModelType.MAG321CQR:
		case MonitorFactory.ModelType.MAG321CURV:
		case MonitorFactory.ModelType.MAG322CQRV:
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MPG341CQRV:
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
		case MonitorFactory.ModelType.MAG271CQP:
		case MonitorFactory.ModelType.MAG272QP:
		case MonitorFactory.ModelType.MAG272CR:
		case MonitorFactory.ModelType.MAG322C:
		case MonitorFactory.ModelType.MAG301CR:
		case MonitorFactory.ModelType.MAG273:
		case MonitorFactory.ModelType.MAG273R:
		case MonitorFactory.ModelType.MAG240CR:
		case MonitorFactory.ModelType.MAG274:
		case MonitorFactory.ModelType.MAG274R:
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MAG271VCR:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.AG321CR:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.PAG304CR2:
		case MonitorFactory.ModelType.MAG272CQP:
		case MonitorFactory.ModelType.MAG322CQP:
		case MonitorFactory.ModelType.MAG301RF:
		case MonitorFactory.ModelType.MAG245R:
		case MonitorFactory.ModelType.MAG275R:
		case MonitorFactory.ModelType.MPG341QR:
		case MonitorFactory.ModelType.MAG273R2:
		case MonitorFactory.ModelType.MAG301CR3:
		case MonitorFactory.ModelType.MAG274R2:
		case MonitorFactory.ModelType.MAG2742:
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MAG2732:
		case MonitorFactory.ModelType.MAG321QR:
		case MonitorFactory.ModelType.MAG274QRX:
		case MonitorFactory.ModelType.MAG245R2:
		case MonitorFactory.ModelType.MAG275R2:
		case MonitorFactory.ModelType.MAG274CP:
		case MonitorFactory.ModelType.MAG281URF:
		case MonitorFactory.ModelType.MAG281URV:
		case MonitorFactory.ModelType.MPG273CQR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
		case MonitorFactory.ModelType.MAG401QR:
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
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
		case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG274URF_QD:
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
		case MonitorFactory.ModelType.MPG275CQRXF:
		case MonitorFactory.ModelType.MPG325CQRXF:
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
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
			list.Add(ScreenSize);
			break;
		}
		switch (mode)
		{
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
			if (version >= 54)
			{
				list.Add(LocalDimming);
			}
			break;
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG322UPF:
			list.Add(LocalDimming);
			break;
		}
		if (mode == MonitorFactory.ModelType.MPG274URDFWE16M)
		{
			list.Add(LocalDimming);
			list.Add(HaloDimming);
			list.Add(BrightnessUniformity);
			if (version >= 21)
			{
				list.Add(LocalDimmingCustom);
			}
		}
		switch (mode)
		{
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
		case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
		case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
		case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
		case MonitorFactory.ModelType.MPG322URX_QD_OLED:
		case MonitorFactory.ModelType.MPG272URX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
			list.Add(DisplayHDR);
			break;
		}
		if (mode == MonitorFactory.ModelType.MPG242RX60N)
		{
			list.Add(Saturation);
			list.Add(SaturationRGB);
			list.Add(SaturationCMY);
			list.Add(Hue);
			list.Add(HueRGB);
			list.Add(HueCMY);
			list.Add(Gamma);
		}
		return list;
	}

	private void OnPropertyChanged(string propName)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(propName));
		}
	}
}
