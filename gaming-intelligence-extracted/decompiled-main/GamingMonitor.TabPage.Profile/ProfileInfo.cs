using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using GamingMonitor.TabPage.Control.AIMenu.GrayOutItem;
using GamingMonitor.TabPage.Profile.Info;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Profile;

public class ProfileInfo : INotifyPropertyChanged
{
	private BaseCmd panelResolutionType = new BaseCmd
	{
		CmdType = CommandType.PanelResolutionType,
		DelayTime = 1000
	};

	private int modelIndex;

	private int modeVersion;

	private string tag;

	private ObservableCollection<LinkAppInfo> linkAppList = new ObservableCollection<LinkAppInfo>
	{
		new LinkAppInfo("AddBtn")
	};

	private LinkAppInfo linkApp = new LinkAppInfo(string.Empty);

	private string version;

	public BaseCmd freesyncStatus = new BaseCmd
	{
		CmdType = CommandType.FreeSyncStatus
	};

	private BaseCmd refreshrateHz = new BaseCmd
	{
		CmdType = CommandType.RefreshRateHz,
		DelayTime = 1000
	};

	private BaseCmd hdrStatus = new BaseCmd
	{
		CmdType = CommandType.HDR,
		DelayTime = 1000
	};

	private PageFactory.ModeType type;

	private string fileName;

	private BaseCmd curMode = new BaseCmd
	{
		CmdType = CommandType.CurMode,
		CmdValue = 0,
		DelayTime = 200
	};

	private GamingSetting gaming = new GamingSetting();

	private PerfessionalSetting perfessional = new PerfessionalSetting();

	private ImageSetting image = new ImageSetting();

	private PIPPBPSetting pippbp = new PIPPBPSetting();

	private GlobalSetting global = new GlobalSetting();

	private MSIOLEDCare msiOLEDCare = new MSIOLEDCare();

	public BaseCmd PanelResolutionType
	{
		get
		{
			return panelResolutionType;
		}
		set
		{
			refreshrateHz = value;
			OnPropertyChanged("PanelResolutionType");
		}
	}

	public int ModelIndex
	{
		get
		{
			return modelIndex;
		}
		set
		{
			modelIndex = value;
			OnPropertyChanged("ModelIndex");
		}
	}

	public int ModeVersion
	{
		get
		{
			return modeVersion;
		}
		set
		{
			modeVersion = value;
			OnPropertyChanged("ModeVersion");
		}
	}

	public string Tag
	{
		get
		{
			return tag;
		}
		set
		{
			tag = value;
			OnPropertyChanged("Tag");
		}
	}

	public ObservableCollection<LinkAppInfo> LinkAppList
	{
		get
		{
			return linkAppList;
		}
		set
		{
			linkAppList = value;
			OnPropertyChanged("LinkAppList");
		}
	}

	public LinkAppInfo LinkApp
	{
		get
		{
			return linkApp;
		}
		set
		{
			linkApp = value;
			OnPropertyChanged("LinkApp");
		}
	}

	public string Version
	{
		get
		{
			return version;
		}
		set
		{
			version = value;
			OnPropertyChanged("Version");
		}
	}

	public BaseCmd FreeSyncStatus
	{
		get
		{
			return freesyncStatus;
		}
		set
		{
			freesyncStatus = value;
			OnPropertyChanged("FreeSyncStatus");
		}
	}

	public BaseCmd RefreshRateHz
	{
		get
		{
			return refreshrateHz;
		}
		set
		{
			refreshrateHz = value;
			OnPropertyChanged("RefreshRateHz");
		}
	}

	public BaseCmd HDRStatus
	{
		get
		{
			return hdrStatus;
		}
		set
		{
			hdrStatus = value;
			OnPropertyChanged("HDRStatus");
		}
	}

	public PageFactory.ModeType Type
	{
		get
		{
			return type;
		}
		set
		{
			type = value;
			OnPropertyChanged("Type");
		}
	}

	public string FileName
	{
		get
		{
			return fileName;
		}
		set
		{
			fileName = value;
			OnPropertyChanged("FileName");
		}
	}

	public BaseCmd CurMode
	{
		get
		{
			return curMode;
		}
		set
		{
			curMode = value;
			OnPropertyChanged("CurMode");
		}
	}

	public GamingSetting Gaming
	{
		get
		{
			return gaming;
		}
		set
		{
			gaming = value;
			OnPropertyChanged("Gaming");
		}
	}

	public PerfessionalSetting Perfessional
	{
		get
		{
			return perfessional;
		}
		set
		{
			perfessional = value;
			OnPropertyChanged("Professional");
		}
	}

	public ImageSetting Image
	{
		get
		{
			return image;
		}
		set
		{
			image = value;
			OnPropertyChanged("Image");
		}
	}

	public PIPPBPSetting PIPPBP
	{
		get
		{
			return pippbp;
		}
		set
		{
			pippbp = value;
			OnPropertyChanged("PIPPBP");
		}
	}

	public GlobalSetting Global
	{
		get
		{
			return global;
		}
		set
		{
			global = value;
			OnPropertyChanged("Global");
		}
	}

	public MSIOLEDCare MSIOLEDCare
	{
		get
		{
			return msiOLEDCare;
		}
		set
		{
			msiOLEDCare = value;
			OnPropertyChanged("MSIOLEDCare");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public ProfileInfo(PageFactory.ModeType _type)
	{
		type = _type;
	}

	public List<BaseCmd> BuildGetCommand(MonitorFactory.ModelType model, int version)
	{
		List<BaseCmd> list = new List<BaseCmd>();
		list.Add(CurMode);
		switch (model)
		{
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MPG341CQRV:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.PAG304CR2:
			list.Add(HDRStatus);
			list.Add(FreeSyncStatus);
			list.Add(RefreshRateHz);
			break;
		case MonitorFactory.ModelType.MAG270CR:
		case MonitorFactory.ModelType.MAG240CR:
		case MonitorFactory.ModelType.MAG271VCR:
		case MonitorFactory.ModelType.AG321CR:
			list.Add(FreeSyncStatus);
			list.Add(RefreshRateHz);
			break;
		default:
			if (version >= 17)
			{
				switch (model)
				{
				case MonitorFactory.ModelType.MAG321CURV:
				case MonitorFactory.ModelType.MPG273CQR:
				case MonitorFactory.ModelType.MPG273CQRX_QD:
				case MonitorFactory.ModelType.MPG323CQR:
				case MonitorFactory.ModelType.MAG273CQR:
				case MonitorFactory.ModelType.MAG324CP:
				case MonitorFactory.ModelType.MPG341QR:
				case MonitorFactory.ModelType.MAG301CR3:
				case MonitorFactory.ModelType.MPG321QRF_QD:
				case MonitorFactory.ModelType.MPG321UR_QD:
				case MonitorFactory.ModelType.MAG321QR:
				case MonitorFactory.ModelType.MAG274QRX:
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
				case MonitorFactory.ModelType.MPG275CQRXF:
				case MonitorFactory.ModelType.MPG325CQRXF:
				case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
				case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
				case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
				case MonitorFactory.ModelType.MPG345CQR_QD:
				case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
				case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
				case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
					list.Add(HDRStatus);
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
				case MonitorFactory.ModelType.MAG272QP:
				case MonitorFactory.ModelType.MAG272CR:
				case MonitorFactory.ModelType.MAG322C:
				case MonitorFactory.ModelType.MAG301CR:
				case MonitorFactory.ModelType.MAG273:
				case MonitorFactory.ModelType.MAG273R:
				case MonitorFactory.ModelType.MAG274:
				case MonitorFactory.ModelType.MAG274R:
				case MonitorFactory.ModelType.MAG274QRF:
				case MonitorFactory.ModelType.MAG274QRF_QD:
				case MonitorFactory.ModelType.MAG272CQP:
				case MonitorFactory.ModelType.MAG322CQP:
				case MonitorFactory.ModelType.MAG301RF:
				case MonitorFactory.ModelType.MAG273R2:
				case MonitorFactory.ModelType.MAG274R2:
				case MonitorFactory.ModelType.MAG2742:
				case MonitorFactory.ModelType.MAG2732:
					list.Add(HDRStatus);
					list.Add(FreeSyncStatus);
					break;
				case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
				case MonitorFactory.ModelType.MPG321URX_QD_OLED:
				case MonitorFactory.ModelType.MPG322URX_QD_OLED:
				case MonitorFactory.ModelType.MPG272URX_QD_OLED:
				case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
				case MonitorFactory.ModelType.MAG322URDFE16:
				case MonitorFactory.ModelType.MAG272URDFE16:
				case MonitorFactory.ModelType.MPG346CQRFX24:
				case MonitorFactory.ModelType.MPG274URDFWE16M:
				case MonitorFactory.ModelType.MPG242RX60N:
					list.Add(HDRStatus);
					list.Add(PanelResolutionType);
					break;
				default:
					list.Add(FreeSyncStatus);
					break;
				}
				list.Add(RefreshRateHz);
			}
			break;
		}
		list.AddRange(Gaming.GetCmds(model, version));
		list.AddRange(Perfessional.GetCmds(model));
		list.AddRange(Image.GetCmds(model, version));
		switch (model)
		{
		case MonitorFactory.ModelType.MPG27CQ:
		case MonitorFactory.ModelType.MAG271CQR:
		case MonitorFactory.ModelType.MPG27CQ2:
		case MonitorFactory.ModelType.MAG321CQR:
		case MonitorFactory.ModelType.MAG321CURV:
		case MonitorFactory.ModelType.MAG322CQRV:
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MPG341CQRV:
		case MonitorFactory.ModelType.MAG271CQP:
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.PAG304CR2:
		case MonitorFactory.ModelType.MPG341QR:
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MAG274QRX:
		case MonitorFactory.ModelType.MAG281URF:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
		case MonitorFactory.ModelType.MAG401QR:
		case MonitorFactory.ModelType.MAG275CQRXF:
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
		case MonitorFactory.ModelType.MAG325CQRXF:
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
			list.AddRange(PIPPBP.GetCmds(model));
			break;
		}
		switch (model)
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
			list.AddRange(MSIOLEDCare.GetCmds(model, version));
			break;
		}
		return list;
	}

	public List<BaseCmd> BuildAllCMD(MonitorFactory.ModelType model, int version)
	{
		List<BaseCmd> list = new List<BaseCmd>();
		switch (model)
		{
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MPG341CQRV:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.PAG304CR2:
			list.Add(HDRStatus);
			list.Add(FreeSyncStatus);
			list.Add(RefreshRateHz);
			break;
		case MonitorFactory.ModelType.MAG270CR:
		case MonitorFactory.ModelType.MAG240CR:
		case MonitorFactory.ModelType.MAG271VCR:
		case MonitorFactory.ModelType.AG321CR:
			list.Add(FreeSyncStatus);
			list.Add(RefreshRateHz);
			break;
		default:
			if (version >= 17)
			{
				switch (model)
				{
				case MonitorFactory.ModelType.MAG321CURV:
				case MonitorFactory.ModelType.MPG273CQR:
				case MonitorFactory.ModelType.MPG273CQRX_QD:
				case MonitorFactory.ModelType.MPG323CQR:
				case MonitorFactory.ModelType.MAG273CQR:
				case MonitorFactory.ModelType.MAG324CP:
				case MonitorFactory.ModelType.MPG341QR:
				case MonitorFactory.ModelType.MAG301CR3:
				case MonitorFactory.ModelType.MPG321QRF_QD:
				case MonitorFactory.ModelType.MPG321UR_QD:
				case MonitorFactory.ModelType.MAG321QR:
				case MonitorFactory.ModelType.MAG274QRX:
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
				case MonitorFactory.ModelType.MPG275CQRXF:
				case MonitorFactory.ModelType.MPG325CQRXF:
				case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
				case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
				case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
				case MonitorFactory.ModelType.MPG345CQR_QD:
				case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
				case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
				case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
					list.Add(HDRStatus);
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
				case MonitorFactory.ModelType.MAG272QP:
				case MonitorFactory.ModelType.MAG272CR:
				case MonitorFactory.ModelType.MAG322C:
				case MonitorFactory.ModelType.MAG301CR:
				case MonitorFactory.ModelType.MAG273:
				case MonitorFactory.ModelType.MAG273R:
				case MonitorFactory.ModelType.MAG274:
				case MonitorFactory.ModelType.MAG274R:
				case MonitorFactory.ModelType.MAG274QRF:
				case MonitorFactory.ModelType.MAG274QRF_QD:
				case MonitorFactory.ModelType.MAG272CQP:
				case MonitorFactory.ModelType.MAG322CQP:
				case MonitorFactory.ModelType.MAG301RF:
				case MonitorFactory.ModelType.MAG273R2:
				case MonitorFactory.ModelType.MAG274R2:
				case MonitorFactory.ModelType.MAG2742:
				case MonitorFactory.ModelType.MAG2732:
					list.Add(HDRStatus);
					list.Add(FreeSyncStatus);
					break;
				case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
				case MonitorFactory.ModelType.MPG321URX_QD_OLED:
				case MonitorFactory.ModelType.MPG322URX_QD_OLED:
				case MonitorFactory.ModelType.MPG272URX_QD_OLED:
				case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
				case MonitorFactory.ModelType.MAG322URDFE16:
				case MonitorFactory.ModelType.MAG272URDFE16:
				case MonitorFactory.ModelType.MPG346CQRFX24:
				case MonitorFactory.ModelType.MPG274URDFWE16M:
				case MonitorFactory.ModelType.MPG242RX60N:
					list.Add(HDRStatus);
					list.Add(PanelResolutionType);
					break;
				default:
					list.Add(FreeSyncStatus);
					break;
				}
				list.Add(RefreshRateHz);
			}
			break;
		}
		switch (model)
		{
		case MonitorFactory.ModelType.MAG251RX:
			if (version < 49)
			{
				list.Add(Global.ECOFriendly);
			}
			break;
		case MonitorFactory.ModelType.MAG245R:
		case MonitorFactory.ModelType.MAG275R:
		case MonitorFactory.ModelType.MAG273R2:
		case MonitorFactory.ModelType.MAG301CR3:
		case MonitorFactory.ModelType.MAG2732:
			list.Add(Global.ECOMode);
			break;
		}
		list.Add(CurMode);
		list.AddRange(Global.GetCmds(model, version));
		list.AddRange(Gaming.AllCmds(model, version));
		list.AddRange(Perfessional.AllCmds(model));
		list.AddRange(Image.AllCmds(model, version));
		switch (model)
		{
		case MonitorFactory.ModelType.MPG27CQ:
		case MonitorFactory.ModelType.MAG271CQR:
		case MonitorFactory.ModelType.MPG27CQ2:
		case MonitorFactory.ModelType.MAG321CQR:
		case MonitorFactory.ModelType.MAG321CURV:
		case MonitorFactory.ModelType.MAG322CQRV:
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MPG341CQRV:
		case MonitorFactory.ModelType.MAG271CQP:
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.PAG304CR2:
		case MonitorFactory.ModelType.MPG341QR:
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MAG274QRX:
		case MonitorFactory.ModelType.MAG281URF:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
		case MonitorFactory.ModelType.MAG401QR:
		case MonitorFactory.ModelType.MAG275CQRXF:
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
		case MonitorFactory.ModelType.MAG325CQRXF:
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
			list.AddRange(PIPPBP.GetCmds(model));
			break;
		}
		switch (model)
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
			list.AddRange(MSIOLEDCare.GetCmds(model, version));
			break;
		}
		return list;
	}

	public List<BaseCmd> BuildSpecialGameTimerCMD()
	{
		return new List<BaseCmd>
		{
			CreateLongCMD(CommandType.SetSpecialGameTime, Gaming.GameMinTime1),
			CreateLongCMD(CommandType.SetSpecialGameTime, Gaming.GameSecTime1),
			CreateLongCMD(CommandType.SetSpecialGameTime, Gaming.GameMinTime2),
			CreateLongCMD(CommandType.SetSpecialGameTime, Gaming.GameSecTime2),
			CreateLongCMD(CommandType.SetSpecialGameTime, Gaming.GameMinTime3),
			CreateLongCMD(CommandType.SetSpecialGameTime, Gaming.GameSecTime3),
			CreateLongCMD(CommandType.SetSpecialGameTime, Gaming.GameMinTime4),
			CreateLongCMD(CommandType.SetSpecialGameTime, Gaming.GameSecTime4),
			CreateLongCMD(CommandType.SetSpecialGameTime, Gaming.GameTimerSelectedIndex),
			CreateLongCMD(CommandType.SetSpecialGameTime, 0),
			CreateLongCMD(CommandType.SetSpecialGameTime, 0),
			CreateLongCMD(CommandType.SetSpecialGameTime, 0),
			CreateLongCMD(CommandType.SetSpecialGameTime, 0),
			CreateLongCMD(CommandType.SetSpecialGameTime, 0),
			CreateLongCMD(CommandType.SetSpecialGameTime, 0),
			CreateLongCMD(CommandType.SetSpecialGameTime, 0),
			CreateLongCMD(CommandType.SetSpecialGameTime, 0),
			CreateLongCMD(CommandType.SetSpecialGameTime, 0),
			CreateLongCMD(CommandType.SetSpecialGameTime, 0),
			CreateLongCMD(CommandType.SetSpecialGameTime, 13)
		};
	}

	public List<BaseCmd> BuildSpecialCMD(MonitorFactory.ModelType model, int version, int cmdValue, byte[] cmdByte)
	{
		List<BaseCmd> list = new List<BaseCmd>();
		CurMode.CmdValue = cmdValue;
		CurMode.CmdByte = cmdByte;
		PageFactory.ModeType modeType = Type;
		if ((uint)(modeType - 12) <= 2u)
		{
			Gaming.CrosshairEnable.CmdValue = 0;
			list.Add(Gaming.CrosshairEnable);
			list.Add(Gaming.FPSCounter);
			if (Gaming.FPSCounter.CmdValue == 1)
			{
				list.Add(Gaming.FPSCounterLoc);
			}
			list.Add(Perfessional.Mode);
			return list;
		}
		switch (Type)
		{
		case PageFactory.ModeType.User:
		case PageFactory.ModeType.FPS:
		case PageFactory.ModeType.Racing:
		case PageFactory.ModeType.RTS:
		case PageFactory.ModeType.RPG:
		case PageFactory.ModeType.PremiumColor:
			list.Add(Gaming.Mode);
			break;
		case PageFactory.ModeType.Reader:
		case PageFactory.ModeType.Cinema:
		case PageFactory.ModeType.Designer:
		case PageFactory.ModeType.HDR:
		case PageFactory.ModeType.AdobeRGB:
		case PageFactory.ModeType.DisplayP3:
		case PageFactory.ModeType.ECO:
		case PageFactory.ModeType.Calibration1:
		case PageFactory.ModeType.Calibration2:
		case PageFactory.ModeType.Calibration3:
			list.Add(Perfessional.Mode);
			break;
		}
		switch (model)
		{
		case MonitorFactory.ModelType.MAG321CURV:
		case MonitorFactory.ModelType.MAG271R:
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MAG271V:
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
		case MonitorFactory.ModelType.MAG272QP:
		case MonitorFactory.ModelType.MAG272CR:
		case MonitorFactory.ModelType.MAG322C:
		case MonitorFactory.ModelType.MAG301CR:
		case MonitorFactory.ModelType.MAG273:
		case MonitorFactory.ModelType.MAG273R:
		case MonitorFactory.ModelType.MAG274:
		case MonitorFactory.ModelType.MAG274R:
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.PAG304CR2:
		case MonitorFactory.ModelType.MAG272CQP:
		case MonitorFactory.ModelType.MAG322CQP:
		case MonitorFactory.ModelType.MAG301RF:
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
			if (HDRStatus.CmdValue == 0)
			{
				list.Add(Gaming.Nightvision);
			}
			break;
		case MonitorFactory.ModelType.MAG270CR:
		case MonitorFactory.ModelType.MAG240CR:
		case MonitorFactory.ModelType.MAG271VCR:
		case MonitorFactory.ModelType.AG321CR:
		case MonitorFactory.ModelType.MAG245R:
		case MonitorFactory.ModelType.MAG275R:
		case MonitorFactory.ModelType.MAG245R2:
		case MonitorFactory.ModelType.MAG275R2:
			list.Add(Gaming.Nightvision);
			break;
		}
		switch (model)
		{
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MPG341QR:
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MPG273CQR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
			if (HDRStatus.CmdValue == 0)
			{
				list.Add(Global.AutoBrightnessControl);
				if (Global.AutoBrightnessControl.CmdValue == 2)
				{
					list.Add(Global.AutoBrightnessCustom);
				}
				list.Add(Global.AmbientRGBLight);
			}
			list.Add(Global.SoundTune);
			break;
		}
		switch (model)
		{
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG322UPF:
			if (HDRStatus.CmdValue == 1)
			{
				list.Add(Image.LocalDimming);
			}
			break;
		}
		switch (model)
		{
		case MonitorFactory.ModelType.MAG321CURV:
		case MonitorFactory.ModelType.MAG271R:
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MAG271V:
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
			list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
			break;
		default:
			list.Add(CreateLongCMD(CommandType.SetSpecial, Gaming.BlackEqualizer.CmdValue));
			break;
		}
		switch (model)
		{
		case MonitorFactory.ModelType.MPG341CQRV:
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MPG341QR:
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MAG274QRX:
		case MonitorFactory.ModelType.MAG281URF:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
		case MonitorFactory.ModelType.MAG401QR:
		case MonitorFactory.ModelType.MAG275CQRXF:
		case MonitorFactory.ModelType.MAG325CQRXF:
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG274UPF:
		case MonitorFactory.ModelType.MAG322UPF:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
		case MonitorFactory.ModelType.MPG274URF_QD:
		case MonitorFactory.ModelType.MPG275CQRXF:
		case MonitorFactory.ModelType.MPG325CQRXF:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
		case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
		case MonitorFactory.ModelType.MPG345CQR_QD:
		case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
		case MonitorFactory.ModelType.MPG346CQRFX24:
		case MonitorFactory.ModelType.MPG274URDFWE16M:
		case MonitorFactory.ModelType.MPG242RX60N:
			if (Perfessional.ImageAntiBlur.CmdValue == 0 && PIPPBP.PIPPBPOff.CmdValue == 0)
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, Gaming.ResponseTime.CmdValue));
			}
			else
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
			}
			break;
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
			list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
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
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MAG271VCR:
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.MAG272CQP:
		case MonitorFactory.ModelType.MAG322CQP:
		case MonitorFactory.ModelType.MAG301RF:
		case MonitorFactory.ModelType.MAG273R2:
		case MonitorFactory.ModelType.MAG301CR3:
		case MonitorFactory.ModelType.MAG2732:
		case MonitorFactory.ModelType.MAG321QR:
		case MonitorFactory.ModelType.MAG274CP:
		case MonitorFactory.ModelType.MPG273CQR_QD:
		case MonitorFactory.ModelType.MAG321QR_QD:
		case MonitorFactory.ModelType.MAG325CQRF_QD:
		case MonitorFactory.ModelType.MAG275CQRF_QD:
			if (Perfessional.ImageAntiBlur.CmdValue == 0 || HDRStatus.CmdValue == 1)
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, Gaming.ResponseTime.CmdValue));
			}
			else
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
			}
			break;
		case MonitorFactory.ModelType.AG321CR:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.MAG245R:
		case MonitorFactory.ModelType.MAG275R:
		case MonitorFactory.ModelType.MAG274R2:
		case MonitorFactory.ModelType.MAG2742:
		case MonitorFactory.ModelType.MAG245R2:
		case MonitorFactory.ModelType.MAG275R2:
			if (Perfessional.ImageAntiBlur.CmdValue == 0)
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, Gaming.ResponseTime.CmdValue));
			}
			else
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
			}
			break;
		default:
			list.Add(CreateLongCMD(CommandType.SetSpecial, Gaming.ResponseTime.CmdValue));
			break;
		}
		switch (model)
		{
		case MonitorFactory.ModelType.MAG321CURV:
			list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
			break;
		case MonitorFactory.ModelType.MAG271R:
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MAG271V:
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
		case MonitorFactory.ModelType.MAG272QP:
		case MonitorFactory.ModelType.MAG272CR:
		case MonitorFactory.ModelType.MAG322C:
		case MonitorFactory.ModelType.MAG301CR:
		case MonitorFactory.ModelType.MAG273:
		case MonitorFactory.ModelType.MAG273R:
		case MonitorFactory.ModelType.MAG274:
		case MonitorFactory.ModelType.MAG274R:
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.PAG304CR2:
		case MonitorFactory.ModelType.MAG272CQP:
		case MonitorFactory.ModelType.MAG322CQP:
		case MonitorFactory.ModelType.MAG301RF:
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
		case MonitorFactory.ModelType.MAG274CP:
		case MonitorFactory.ModelType.MAG281URF:
		case MonitorFactory.ModelType.MPG273CQR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
		case MonitorFactory.ModelType.MAG401QR:
		case MonitorFactory.ModelType.MAG321QR_QD:
		case MonitorFactory.ModelType.MAG275CQRXF:
		case MonitorFactory.ModelType.MAG325CQRXF:
		case MonitorFactory.ModelType.MAG325CQRF_QD:
		case MonitorFactory.ModelType.MAG275CQRF_QD:
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG274UPF:
		case MonitorFactory.ModelType.MAG322UPF:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
		case MonitorFactory.ModelType.MPG346CQRFX24:
		case MonitorFactory.ModelType.MPG274URDFWE16M:
		case MonitorFactory.ModelType.MPG242RX60N:
			if (HDRStatus.CmdValue == 0)
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, Perfessional.ImageAntiBlur.CmdValue));
			}
			else
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
			}
			break;
		case MonitorFactory.ModelType.MPG274URF_QD:
		case MonitorFactory.ModelType.MPG275CQRXF:
		case MonitorFactory.ModelType.MPG325CQRXF:
		case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
		case MonitorFactory.ModelType.MPG345CQR_QD:
		case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
			if (HDRStatus.CmdValue == 0 && PIPPBP.PIPPBPOff.CmdValue == 0)
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, Perfessional.ImageAntiBlur.CmdValue));
			}
			else
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
			}
			break;
		case MonitorFactory.ModelType.MAG281URV:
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
			list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
			break;
		default:
			list.Add(CreateLongCMD(CommandType.SetSpecial, Perfessional.ImageAntiBlur.CmdValue));
			break;
		}
		switch (model)
		{
		case MonitorFactory.ModelType.MAG271R:
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MAG271V:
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
		case MonitorFactory.ModelType.MAG272QP:
		case MonitorFactory.ModelType.MAG272CR:
		case MonitorFactory.ModelType.MAG322C:
		case MonitorFactory.ModelType.MAG301CR:
		case MonitorFactory.ModelType.MAG273:
		case MonitorFactory.ModelType.MAG273R:
		case MonitorFactory.ModelType.MAG274:
		case MonitorFactory.ModelType.MAG274R:
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.PAG304CR2:
		case MonitorFactory.ModelType.MAG272CQP:
		case MonitorFactory.ModelType.MAG322CQP:
		case MonitorFactory.ModelType.MAG301RF:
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
		case MonitorFactory.ModelType.MAG274CP:
		case MonitorFactory.ModelType.MAG281URF:
		case MonitorFactory.ModelType.MAG281URV:
		case MonitorFactory.ModelType.MPG273CQR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
		case MonitorFactory.ModelType.MAG401QR:
		case MonitorFactory.ModelType.MAG321QR_QD:
		case MonitorFactory.ModelType.MAG275CQRXF:
		case MonitorFactory.ModelType.MAG325CQRXF:
		case MonitorFactory.ModelType.MAG325CQRF_QD:
		case MonitorFactory.ModelType.MAG275CQRF_QD:
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG274UPF:
		case MonitorFactory.ModelType.MAG322UPF:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
			if (HDRStatus.CmdValue == 0)
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, Perfessional.HDCR.CmdValue));
			}
			else
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
			}
			break;
		case MonitorFactory.ModelType.MPG274URF_QD:
		case MonitorFactory.ModelType.MPG275CQRXF:
		case MonitorFactory.ModelType.MPG325CQRXF:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
		case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
		case MonitorFactory.ModelType.MPG345CQR_QD:
		case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
		case MonitorFactory.ModelType.MPG346CQRFX24:
		case MonitorFactory.ModelType.MPG274URDFWE16M:
		case MonitorFactory.ModelType.MPG242RX60N:
			if (HDRStatus.CmdValue == 0 && Gaming.AI_Vision.CmdValue == 0)
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, Perfessional.HDCR.CmdValue));
			}
			else
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
			}
			break;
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
			list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
			break;
		default:
			list.Add(CreateLongCMD(CommandType.SetSpecial, Perfessional.HDCR.CmdValue));
			break;
		}
		list.Add(CreateLongCMD(CommandType.SetSpecial, Gaming.FPSCounter.CmdValue));
		list.Add(CreateLongCMD(CommandType.SetSpecial, Gaming.FPSCounterLoc.CmdValue));
		if (Gaming.GameTimerEnabled == 0)
		{
			list.Add(CreateLongCMD(CommandType.SetSpecial, Gaming.GameTimerEnabled));
		}
		else
		{
			list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
		}
		list.Add(CreateLongCMD(CommandType.SetSpecial, Gaming.GameTimerCounterLoc.CmdValue));
		list.Add(CreateLongCMD(CommandType.SetSpecial, 0));
		Gaming.CrosshairEnable.CmdValue = 0;
		list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
		switch (model)
		{
		case MonitorFactory.ModelType.MAG271R:
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MAG271V:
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
		case MonitorFactory.ModelType.MAG272QP:
		case MonitorFactory.ModelType.MAG272CR:
		case MonitorFactory.ModelType.MAG322C:
		case MonitorFactory.ModelType.MAG301CR:
		case MonitorFactory.ModelType.MAG273:
		case MonitorFactory.ModelType.MAG273R:
		case MonitorFactory.ModelType.MAG274:
		case MonitorFactory.ModelType.MAG274R:
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.PAG304CR2:
		case MonitorFactory.ModelType.MAG272CQP:
		case MonitorFactory.ModelType.MAG322CQP:
		case MonitorFactory.ModelType.MAG301RF:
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
		case MonitorFactory.ModelType.MAG274CP:
		case MonitorFactory.ModelType.MAG281URF:
		case MonitorFactory.ModelType.MPG273CQR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
		case MonitorFactory.ModelType.MAG401QR:
		case MonitorFactory.ModelType.MAG321QR_QD:
		case MonitorFactory.ModelType.MAG275CQRXF:
		case MonitorFactory.ModelType.MAG325CQRXF:
		case MonitorFactory.ModelType.MAG325CQRF_QD:
		case MonitorFactory.ModelType.MAG275CQRF_QD:
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG274UPF:
		case MonitorFactory.ModelType.MAG322UPF:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
		case MonitorFactory.ModelType.MPG274URF_QD:
		case MonitorFactory.ModelType.MPG275CQRXF:
		case MonitorFactory.ModelType.MPG325CQRXF:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
		case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
		case MonitorFactory.ModelType.MPG345CQR_QD:
		case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
		case MonitorFactory.ModelType.MPG346CQRFX24:
		case MonitorFactory.ModelType.MPG274URDFWE16M:
		case MonitorFactory.ModelType.MPG242RX60N:
			if (HDRStatus.CmdValue == 0)
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, Perfessional.EyeCare.CmdValue));
				list.Add(CreateLongCMD(CommandType.SetSpecial, Perfessional.ContrastEnhance.CmdValue));
				switch (model)
				{
				case MonitorFactory.ModelType.MPG274URF_QD:
				case MonitorFactory.ModelType.MPG275CQRXF:
				case MonitorFactory.ModelType.MPG325CQRXF:
				case MonitorFactory.ModelType.MPG345CQR_QD:
				case MonitorFactory.ModelType.MAG322URDFE16:
				case MonitorFactory.ModelType.MAG272URDFE16:
				case MonitorFactory.ModelType.MPG346CQRFX24:
				case MonitorFactory.ModelType.MPG274URDFWE16M:
				case MonitorFactory.ModelType.MPG242RX60N:
					if (Perfessional.ImageAntiBlur.CmdValue == 0 && Perfessional.HDCR.CmdValue == 0 && PIPPBP.PIPPBPOff.CmdValue == 0)
					{
						list.Add(CreateLongCMD(CommandType.SetSpecial, Image.Brightness.CmdValue));
					}
					else
					{
						list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
					}
					break;
				default:
					if (Perfessional.ImageAntiBlur.CmdValue == 0 && Perfessional.HDCR.CmdValue == 0)
					{
						list.Add(CreateLongCMD(CommandType.SetSpecial, Image.Brightness.CmdValue));
					}
					else
					{
						list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
					}
					break;
				}
				list.Add(CreateLongCMD(CommandType.SetSpecial, Image.Contrast.CmdValue));
				list.Add(CreateLongCMD(CommandType.SetSpecial, Image.Sharpness.CmdValue));
				list.Add(CreateLongCMD(CommandType.SetSpecial, Image.ColorTemperauter.CmdValue));
				list.Add(CreateLongCMD(CommandType.SetSpecial, Image.ColorR.CmdValue));
				list.Add(CreateLongCMD(CommandType.SetSpecial, Image.ColorG.CmdValue));
				list.Add(CreateLongCMD(CommandType.SetSpecial, Image.ColorB.CmdValue));
			}
			else
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				list.Add(CreateLongCMD(CommandType.SetSpecial, Perfessional.ContrastEnhance.CmdValue));
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				list.Add(CreateLongCMD(CommandType.SetSpecial, Image.Sharpness.CmdValue));
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
			}
			break;
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
			if (HDRStatus.CmdValue == 0)
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, Perfessional.EyeCare.CmdValue));
				list.Add(CreateLongCMD(CommandType.SetSpecial, Perfessional.ContrastEnhance.CmdValue));
				if (Global.AutoBrightnessControl.CmdValue == 0)
				{
					list.Add(CreateLongCMD(CommandType.SetSpecial, Image.Brightness.CmdValue));
				}
				else
				{
					list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				}
				if (Global.AmbientRGBLight.CmdValue == 0)
				{
					list.Add(CreateLongCMD(CommandType.SetSpecial, Image.Contrast.CmdValue));
				}
				else
				{
					list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				}
				list.Add(CreateLongCMD(CommandType.SetSpecial, Image.Sharpness.CmdValue));
				if (Global.AmbientRGBLight.CmdValue == 0)
				{
					list.Add(CreateLongCMD(CommandType.SetSpecial, Image.ColorTemperauter.CmdValue));
				}
				else
				{
					list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				}
				list.Add(CreateLongCMD(CommandType.SetSpecial, Image.ColorR.CmdValue));
				list.Add(CreateLongCMD(CommandType.SetSpecial, Image.ColorG.CmdValue));
				list.Add(CreateLongCMD(CommandType.SetSpecial, Image.ColorB.CmdValue));
			}
			else
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				list.Add(CreateLongCMD(CommandType.SetSpecial, Perfessional.ContrastEnhance.CmdValue));
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				list.Add(CreateLongCMD(CommandType.SetSpecial, Image.Sharpness.CmdValue));
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
			}
			break;
		case MonitorFactory.ModelType.MAG281URV:
			if (HDRStatus.CmdValue == 0)
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, Perfessional.EyeCare.CmdValue));
				list.Add(CreateLongCMD(CommandType.SetSpecial, Perfessional.ContrastEnhance.CmdValue));
				if (Perfessional.HDCR.CmdValue == 0)
				{
					list.Add(CreateLongCMD(CommandType.SetSpecial, Image.Brightness.CmdValue));
				}
				else
				{
					list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				}
				list.Add(CreateLongCMD(CommandType.SetSpecial, Image.Contrast.CmdValue));
				list.Add(CreateLongCMD(CommandType.SetSpecial, Image.Sharpness.CmdValue));
				list.Add(CreateLongCMD(CommandType.SetSpecial, Image.ColorTemperauter.CmdValue));
				list.Add(CreateLongCMD(CommandType.SetSpecial, Image.ColorR.CmdValue));
				list.Add(CreateLongCMD(CommandType.SetSpecial, Image.ColorG.CmdValue));
				list.Add(CreateLongCMD(CommandType.SetSpecial, Image.ColorB.CmdValue));
			}
			else
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				list.Add(CreateLongCMD(CommandType.SetSpecial, Perfessional.ContrastEnhance.CmdValue));
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				list.Add(CreateLongCMD(CommandType.SetSpecial, Image.Sharpness.CmdValue));
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
			}
			break;
		default:
			list.Add(CreateLongCMD(CommandType.SetSpecial, Perfessional.EyeCare.CmdValue));
			list.Add(CreateLongCMD(CommandType.SetSpecial, Perfessional.ContrastEnhance.CmdValue));
			if (Perfessional.ImageAntiBlur.CmdValue == 0 && Perfessional.HDCR.CmdValue == 0)
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, Image.Brightness.CmdValue));
			}
			else
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
			}
			list.Add(CreateLongCMD(CommandType.SetSpecial, Image.Contrast.CmdValue));
			list.Add(CreateLongCMD(CommandType.SetSpecial, Image.Sharpness.CmdValue));
			list.Add(CreateLongCMD(CommandType.SetSpecial, Image.ColorTemperauter.CmdValue));
			list.Add(CreateLongCMD(CommandType.SetSpecial, Image.ColorR.CmdValue));
			list.Add(CreateLongCMD(CommandType.SetSpecial, Image.ColorG.CmdValue));
			list.Add(CreateLongCMD(CommandType.SetSpecial, Image.ColorB.CmdValue));
			break;
		}
		list.Add(CreateLongCMD(CommandType.SetSpecial, 13));
		if (model == MonitorFactory.ModelType.MPG242RX60N)
		{
			list.Add(Image.Saturation);
			list.Add(Image.SaturationRGB);
			list.Add(Image.SaturationCMY);
			list.Add(Image.Hue);
			list.Add(Image.HueRGB);
			list.Add(Image.HueCMY);
			list.Add(Image.Gamma);
		}
		if (model == MonitorFactory.ModelType.MPG274URDFWE16M)
		{
			list.Add(Image.LocalDimming);
			if (Image.LocalDimming.CmdValue > 0)
			{
				list.Add(Image.HaloDimming);
			}
			list.Add(Image.BrightnessUniformity);
		}
		switch (model)
		{
		case MonitorFactory.ModelType.MAG321CQR:
			if (Image.ScreenSize.CmdValue > 1 && PIPPBP.PIPPBPOff.CmdValue == 0)
			{
				list.Add(CreateLongCMD(CommandType.ScreenSizeSpecial, Gaming.LatencyFree.CmdValue));
			}
			else
			{
				list.Add(CreateLongCMD(CommandType.ScreenSizeSpecial, 207));
			}
			list.Add(CreateLongCMD(CommandType.ScreenSizeSpecial, 207));
			goto IL_1ef1;
		case MonitorFactory.ModelType.MPG27CQ:
		case MonitorFactory.ModelType.MAG271CQR:
		case MonitorFactory.ModelType.MPG27CQ2:
		case MonitorFactory.ModelType.MAG321CURV:
		case MonitorFactory.ModelType.MAG322CQRV:
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MPG341CQRV:
		case MonitorFactory.ModelType.MAG271CQP:
			if (Image.ScreenSize.CmdValue == 0 && PIPPBP.PIPPBPOff.CmdValue == 0)
			{
				list.Add(CreateLongCMD(CommandType.ScreenSizeSpecial, Gaming.LatencyFree.CmdValue));
			}
			else
			{
				list.Add(CreateLongCMD(CommandType.ScreenSizeSpecial, 207));
			}
			goto IL_1ef1;
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.PAG304CR2:
			if (Image.ScreenSize.CmdValue == 0 && PIPPBP.PIPPBPOff.CmdValue == 0)
			{
				list.Add(CreateLongCMD(CommandType.ScreenSizeSpecial, Gaming.LatencyFree.CmdValue));
			}
			else
			{
				list.Add(CreateLongCMD(CommandType.ScreenSizeSpecial, 207));
			}
			list.Add(CreateLongCMD(CommandType.ScreenSizeSpecial, 207));
			goto IL_1ef1;
		case MonitorFactory.ModelType.MAG270CR:
		case MonitorFactory.ModelType.MAG240CR:
		case MonitorFactory.ModelType.MAG271VCR:
			list.Add(CreateLongCMD(CommandType.ScreenSizeSpecial, Gaming.LatencyFree.CmdValue));
			goto IL_1ef1;
		case MonitorFactory.ModelType.AG321CR:
		case MonitorFactory.ModelType.AG321CQR:
			list.Add(CreateLongCMD(CommandType.ScreenSizeSpecial, Gaming.LatencyFree.CmdValue));
			list.Add(CreateLongCMD(CommandType.ScreenSizeSpecial, 207));
			goto IL_1ef1;
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.MAG274R2:
		case MonitorFactory.ModelType.MAG2742:
			list.Add(CreateLongCMD(CommandType.ScreenSizeSpecial, 207));
			list.Add(CreateLongCMD(CommandType.ScreenSizeSpecial, 207));
			goto IL_1ef1;
		default:
			list.Add(CreateLongCMD(CommandType.ScreenSizeSpecial, 207));
			goto IL_1ef1;
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.MAG301RF:
		case MonitorFactory.ModelType.MAG245R:
		case MonitorFactory.ModelType.MAG275R:
		case MonitorFactory.ModelType.MPG341QR:
		case MonitorFactory.ModelType.MAG301CR3:
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MPG321UR_QD:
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
			break;
			IL_1ef1:
			list.Add(CreateLongCMD(CommandType.ScreenSizeSpecial, 0));
			list.Add(CreateLongCMD(CommandType.ScreenSizeSpecial, 0));
			list.Add(CreateLongCMD(CommandType.ScreenSizeSpecial, 0));
			list.Add(CreateLongCMD(CommandType.ScreenSizeSpecial, 0));
			list.Add(CreateLongCMD(CommandType.ScreenSizeSpecial, 0));
			list.Add(CreateLongCMD(CommandType.ScreenSizeSpecial, 0));
			list.Add(CreateLongCMD(CommandType.ScreenSizeSpecial, 0));
			list.Add(CreateLongCMD(CommandType.ScreenSizeSpecial, 0));
			list.Add(CreateLongCMD(CommandType.ScreenSizeSpecial, 0));
			list.Add(CreateLongCMD(CommandType.ScreenSizeSpecial, 0));
			list.Add(CreateLongCMD(CommandType.ScreenSizeSpecial, 0));
			list.Add(CreateLongCMD(CommandType.ScreenSizeSpecial, 0));
			list.Add(CreateLongCMD(CommandType.ScreenSizeSpecial, 0));
			list.Add(CreateLongCMD(CommandType.ScreenSizeSpecial, 0));
			list.Add(CreateLongCMD(CommandType.ScreenSizeSpecial, 0));
			list.Add(CreateLongCMD(CommandType.ScreenSizeSpecial, 0));
			list.Add(CreateLongCMD(CommandType.ScreenSizeSpecial, 0));
			list.Add(CreateLongCMD(CommandType.ScreenSizeSpecial, 13));
			break;
		}
		return list;
	}

	public List<BaseCmd> BuildPBPX4SpecialCMD()
	{
		List<BaseCmd> list = new List<BaseCmd>();
		PIPPBP.PBPSource.CmdValue = PIPPBP.P2Source.CmdValue;
		PIPPBP.PIPSource.CmdValue = PIPPBP.P2Source.CmdValue;
		list.Add(CreateLongCMD(CommandType.PIPSpecial, PIPPBP.PIPPBPOff.CmdValue));
		list.Add(CreateLongCMD(CommandType.PIPSpecial, 207));
		list.Add(CreateLongCMD(CommandType.PIPSpecial, PIPPBP.PIPSource.CmdValue));
		if (PIPPBP.PIPPBPOff.CmdValue > 1)
		{
			list.Add(CreateLongCMD(CommandType.PIPSpecial, 207));
			list.Add(CreateLongCMD(CommandType.PIPSpecial, 207));
			list.Add(CreateLongCMD(CommandType.PIPSpecial, PIPPBP.P1Source.CmdValue));
		}
		else
		{
			list.Add(CreateLongCMD(CommandType.PIPSpecial, PIPPBP.PIPSize.CmdValue));
			list.Add(CreateLongCMD(CommandType.PIPSpecial, PIPPBP.PIPLoc.CmdValue));
			list.Add(CreateLongCMD(CommandType.PIPSpecial, Global.InputSource.CmdValue));
		}
		list.Add(CreateLongCMD(CommandType.PIPSpecial, PIPPBP.P2Source.CmdValue));
		list.Add(CreateLongCMD(CommandType.PIPSpecial, PIPPBP.P3Source.CmdValue));
		list.Add(CreateLongCMD(CommandType.PIPSpecial, PIPPBP.P4Source.CmdValue));
		list.Add(CreateLongCMD(CommandType.PIPSpecial, 0));
		list.Add(CreateLongCMD(CommandType.PIPSpecial, 0));
		list.Add(CreateLongCMD(CommandType.PIPSpecial, 0));
		list.Add(CreateLongCMD(CommandType.PIPSpecial, 0));
		list.Add(CreateLongCMD(CommandType.PIPSpecial, 0));
		list.Add(CreateLongCMD(CommandType.PIPSpecial, 0));
		list.Add(CreateLongCMD(CommandType.PIPSpecial, 0));
		list.Add(CreateLongCMD(CommandType.PIPSpecial, 0));
		list.Add(CreateLongCMD(CommandType.PIPSpecial, 0));
		list.Add(CreateLongCMD(CommandType.PIPSpecial, 0));
		list.Add(CreateLongCMDWithDelay(CommandType.PIPSpecial, 13, 5000));
		return list;
	}

	public List<BaseCmd> BuildPIPSpecialCMD(int delay)
	{
		return new List<BaseCmd>
		{
			CreateLongCMD(CommandType.PIPSpecial, PIPPBP.PIPPBPOff.CmdValue),
			CreateLongCMD(CommandType.PIPSpecial, PIPPBP.PBPSource.CmdValue),
			CreateLongCMD(CommandType.PIPSpecial, PIPPBP.PIPSource.CmdValue),
			CreateLongCMD(CommandType.PIPSpecial, PIPPBP.PIPSize.CmdValue),
			CreateLongCMD(CommandType.PIPSpecial, PIPPBP.PIPLoc.CmdValue),
			CreateLongCMD(CommandType.PIPSpecial, 0),
			CreateLongCMD(CommandType.PIPSpecial, 0),
			CreateLongCMD(CommandType.PIPSpecial, 0),
			CreateLongCMD(CommandType.PIPSpecial, 0),
			CreateLongCMD(CommandType.PIPSpecial, 0),
			CreateLongCMD(CommandType.PIPSpecial, 0),
			CreateLongCMD(CommandType.PIPSpecial, 0),
			CreateLongCMD(CommandType.PIPSpecial, 0),
			CreateLongCMD(CommandType.PIPSpecial, 0),
			CreateLongCMD(CommandType.PIPSpecial, 0),
			CreateLongCMD(CommandType.PIPSpecial, 0),
			CreateLongCMD(CommandType.PIPSpecial, 0),
			CreateLongCMD(CommandType.PIPSpecial, 0),
			CreateLongCMD(CommandType.PIPSpecial, 0),
			CreateLongCMDWithDelay(CommandType.PIPSpecial, 13, delay)
		};
	}

	public List<BaseCmd> BuildPIPSpecialCMDWithPBPSource12(int delay)
	{
		return new List<BaseCmd>
		{
			CreateLongCMD(CommandType.PIPSpecial, PIPPBP.PIPPBPOff.CmdValue),
			CreateLongCMD(CommandType.PIPSpecial, PIPPBP.PBPSource.CmdValue),
			CreateLongCMD(CommandType.PIPSpecial, PIPPBP.PIPSource.CmdValue),
			CreateLongCMD(CommandType.PIPSpecial, PIPPBP.PIPSize.CmdValue),
			CreateLongCMD(CommandType.PIPSpecial, PIPPBP.PIPLoc.CmdValue),
			CreateLongCMD(CommandType.PIPSpecial, 0),
			CreateLongCMD(CommandType.PIPSpecial, 0),
			CreateLongCMD(CommandType.PIPSpecial, 0),
			CreateLongCMD(CommandType.PIPSpecial, 0),
			CreateLongCMD(CommandType.PIPSpecial, 0),
			CreateLongCMD(CommandType.PIPSpecial, PIPPBP.PBPSource1.CmdValue),
			CreateLongCMD(CommandType.PIPSpecial, PIPPBP.PBPSource2.CmdValue),
			CreateLongCMD(CommandType.PIPSpecial, 0),
			CreateLongCMD(CommandType.PIPSpecial, 0),
			CreateLongCMD(CommandType.PIPSpecial, 0),
			CreateLongCMD(CommandType.PIPSpecial, 0),
			CreateLongCMD(CommandType.PIPSpecial, 0),
			CreateLongCMD(CommandType.PIPSpecial, 0),
			CreateLongCMD(CommandType.PIPSpecial, 0),
			CreateLongCMDWithDelay(CommandType.PIPSpecial, 13, delay)
		};
	}

	public List<BaseCmd> BuildPIPSpecialCMD_PBPSource12(MonitorFactory.ModelType model, int delay)
	{
		List<BaseCmd> list = new List<BaseCmd>();
		list.Add(CreateLongCMD(CommandType.PIPSpecial, PIPPBP.PIPPBPOff.CmdValue));
		list.Add(CreateLongCMD(CommandType.PIPSpecial, 0));
		if (PIPPBP.PIPPBPOff.CmdValue == 1)
		{
			list.Add(CreateLongCMD(CommandType.PIPSpecial, PIPPBP.PIPSource.CmdValue));
			list.Add(CreateLongCMD(CommandType.PIPSpecial, PIPPBP.PIPSize.CmdValue));
			list.Add(CreateLongCMD(CommandType.PIPSpecial, PIPPBP.PIPLoc.CmdValue));
		}
		else
		{
			list.Add(CreateLongCMD(CommandType.PIPSpecial, 0));
			list.Add(CreateLongCMD(CommandType.PIPSpecial, 0));
			list.Add(CreateLongCMD(CommandType.PIPSpecial, 0));
		}
		if (model == MonitorFactory.ModelType.MPG274URDFWE16M)
		{
			list.Add(CreateLongCMD(CommandType.PIPSpecial, 207));
			list.Add(CreateLongCMD(CommandType.PIPSpecial, 207));
			list.Add(CreateLongCMD(CommandType.PIPSpecial, 207));
			list.Add(CreateLongCMD(CommandType.PIPSpecial, 207));
		}
		else
		{
			list.Add(CreateLongCMD(CommandType.PIPSpecial, 0));
			list.Add(CreateLongCMD(CommandType.PIPSpecial, 0));
			list.Add(CreateLongCMD(CommandType.PIPSpecial, 0));
			list.Add(CreateLongCMD(CommandType.PIPSpecial, 0));
		}
		switch (model)
		{
		case MonitorFactory.ModelType.MAG401QR:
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
		case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
		case MonitorFactory.ModelType.MPG345CQR_QD:
		case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
		case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
		case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
		case MonitorFactory.ModelType.MPG322URX_QD_OLED:
		case MonitorFactory.ModelType.MPG272URX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
		case MonitorFactory.ModelType.MPG346CQRFX24:
		case MonitorFactory.ModelType.MPG274URDFWE16M:
			if (PIPPBP.PIPPBPOff.CmdValue == 2)
			{
				list.Add(CreateLongCMD(CommandType.PIPSpecial, PIPPBP.PBPMode.CmdValue));
			}
			else
			{
				list.Add(CreateLongCMD(CommandType.PIPSpecial, 0));
			}
			break;
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
		case MonitorFactory.ModelType.MPG242RX60N:
			list.Add(CreateLongCMD(CommandType.PIPSpecial, 207));
			break;
		default:
			list.Add(CreateLongCMD(CommandType.PIPSpecial, 0));
			break;
		}
		if (PIPPBP.PIPPBPOff.CmdValue == 2)
		{
			list.Add(CreateLongCMD(CommandType.PIPSpecial, PIPPBP.PBPSource1.CmdValue));
			list.Add(CreateLongCMD(CommandType.PIPSpecial, PIPPBP.PBPSource2.CmdValue));
		}
		else
		{
			list.Add(CreateLongCMD(CommandType.PIPSpecial, 0));
			list.Add(CreateLongCMD(CommandType.PIPSpecial, 0));
		}
		list.Add(CreateLongCMD(CommandType.PIPSpecial, 0));
		list.Add(CreateLongCMD(CommandType.PIPSpecial, 0));
		list.Add(CreateLongCMD(CommandType.PIPSpecial, 0));
		list.Add(CreateLongCMD(CommandType.PIPSpecial, 0));
		list.Add(CreateLongCMD(CommandType.PIPSpecial, 0));
		list.Add(CreateLongCMD(CommandType.PIPSpecial, 0));
		list.Add(CreateLongCMD(CommandType.PIPSpecial, 0));
		list.Add(CreateLongCMDWithDelay(CommandType.PIPSpecial, 13, delay));
		return list;
	}

	public List<BaseCmd> BuildScreenSizeSpecialCMD()
	{
		return new List<BaseCmd>
		{
			CreateLongCMD(CommandType.ScreenSizeSpecial, Gaming.LatencyFree.CmdValue),
			CreateLongCMD(CommandType.ScreenSizeSpecial, Image.ScreenSize.CmdValue),
			CreateLongCMD(CommandType.ScreenSizeSpecial, 0),
			CreateLongCMD(CommandType.ScreenSizeSpecial, 0),
			CreateLongCMD(CommandType.ScreenSizeSpecial, 0),
			CreateLongCMD(CommandType.ScreenSizeSpecial, 0),
			CreateLongCMD(CommandType.ScreenSizeSpecial, 0),
			CreateLongCMD(CommandType.ScreenSizeSpecial, 0),
			CreateLongCMD(CommandType.ScreenSizeSpecial, 0),
			CreateLongCMD(CommandType.ScreenSizeSpecial, 0),
			CreateLongCMD(CommandType.ScreenSizeSpecial, 0),
			CreateLongCMD(CommandType.ScreenSizeSpecial, 0),
			CreateLongCMD(CommandType.ScreenSizeSpecial, 0),
			CreateLongCMD(CommandType.ScreenSizeSpecial, 0),
			CreateLongCMD(CommandType.ScreenSizeSpecial, 0),
			CreateLongCMD(CommandType.ScreenSizeSpecial, 0),
			CreateLongCMD(CommandType.ScreenSizeSpecial, 0),
			CreateLongCMD(CommandType.ScreenSizeSpecial, 0),
			CreateLongCMD(CommandType.ScreenSizeSpecial, 0)
		};
	}

	public List<BaseCmd> BuildScreenAssistancePositionCMD(int x, int y)
	{
		if (x < 0)
		{
			x = 0;
		}
		if (y < 0)
		{
			y = 0;
		}
		int[] posNums = NumberIn(x).ToArray();
		int[] posNums2 = NumberIn(y).ToArray();
		List<BaseCmd> list = new List<BaseCmd>();
		AddPositionCMD(4, posNums, list, CommandType.ScreenAssistancePosition);
		AddPositionCMD(4, posNums2, list, CommandType.ScreenAssistancePosition);
		list.Add(CreateLongCMD(CommandType.ScreenAssistancePosition, 0));
		list.Add(CreateLongCMD(CommandType.ScreenAssistancePosition, 0));
		list.Add(CreateLongCMD(CommandType.ScreenAssistancePosition, 0));
		list.Add(CreateLongCMD(CommandType.ScreenAssistancePosition, 0));
		list.Add(CreateLongCMD(CommandType.ScreenAssistancePosition, 0));
		list.Add(CreateLongCMD(CommandType.ScreenAssistancePosition, 0));
		list.Add(CreateLongCMD(CommandType.ScreenAssistancePosition, 0));
		list.Add(CreateLongCMD(CommandType.ScreenAssistancePosition, 0));
		list.Add(CreateLongCMD(CommandType.ScreenAssistancePosition, 0));
		list.Add(CreateLongCMD(CommandType.ScreenAssistancePosition, 0));
		list.Add(CreateLongCMD(CommandType.ScreenAssistancePosition, 0));
		list.Add(CreateLongCMDWithDelay(CommandType.ScreenAssistancePosition, 13, 0));
		Console.WriteLine("ScreenAssistancePos:" + list[3].CmdValue);
		return list;
	}

	public List<BaseCmd> BuildRefreshRatePositionCMD(int x, int y)
	{
		if (x < 0)
		{
			x = 0;
		}
		if (y < 0)
		{
			y = 0;
		}
		int[] posNums = NumberIn(x).ToArray();
		int[] posNums2 = NumberIn(y).ToArray();
		List<BaseCmd> list = new List<BaseCmd>();
		AddPositionCMD(4, posNums, list, CommandType.RefreshRateCustomPosition);
		AddPositionCMD(4, posNums2, list, CommandType.RefreshRateCustomPosition);
		list.Add(CreateLongCMD(CommandType.RefreshRateCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.RefreshRateCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.RefreshRateCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.RefreshRateCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.RefreshRateCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.RefreshRateCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.RefreshRateCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.RefreshRateCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.RefreshRateCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.RefreshRateCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.RefreshRateCustomPosition, 0));
		list.Add(CreateLongCMDWithDelay(CommandType.RefreshRateCustomPosition, 13, 0));
		return list;
	}

	public List<BaseCmd> BuildAlarmClockPositionCMD(int x, int y)
	{
		if (x < 0)
		{
			x = 0;
		}
		if (y < 0)
		{
			y = 0;
		}
		int[] posNums = NumberIn(x).ToArray();
		int[] posNums2 = NumberIn(y).ToArray();
		List<BaseCmd> list = new List<BaseCmd>();
		AddPositionCMD(4, posNums, list, CommandType.AlarmClockCustomPosition);
		AddPositionCMD(4, posNums2, list, CommandType.AlarmClockCustomPosition);
		list.Add(CreateLongCMD(CommandType.AlarmClockCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.AlarmClockCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.AlarmClockCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.AlarmClockCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.AlarmClockCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.AlarmClockCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.AlarmClockCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.AlarmClockCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.AlarmClockCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.AlarmClockCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.AlarmClockCustomPosition, 0));
		list.Add(CreateLongCMDWithDelay(CommandType.AlarmClockCustomPosition, 13, 0));
		return list;
	}

	public List<BaseCmd> BuildScreenAssistancePositionCMD(int x, int y, int delay)
	{
		if (x < 0)
		{
			x = 0;
		}
		if (y < 0)
		{
			y = 0;
		}
		int[] posNums = NumberIn(x).ToArray();
		int[] posNums2 = NumberIn(y).ToArray();
		List<BaseCmd> list = new List<BaseCmd>();
		AddPositionCMD(4, posNums, list, CommandType.ScreenAssistancePosition);
		AddPositionCMD(4, posNums2, list, CommandType.ScreenAssistancePosition);
		list.Add(CreateLongCMD(CommandType.ScreenAssistancePosition, 0));
		list.Add(CreateLongCMD(CommandType.ScreenAssistancePosition, 0));
		list.Add(CreateLongCMD(CommandType.ScreenAssistancePosition, 0));
		list.Add(CreateLongCMD(CommandType.ScreenAssistancePosition, 0));
		list.Add(CreateLongCMD(CommandType.ScreenAssistancePosition, 0));
		list.Add(CreateLongCMD(CommandType.ScreenAssistancePosition, 0));
		list.Add(CreateLongCMD(CommandType.ScreenAssistancePosition, 0));
		list.Add(CreateLongCMD(CommandType.ScreenAssistancePosition, 0));
		list.Add(CreateLongCMD(CommandType.ScreenAssistancePosition, 0));
		list.Add(CreateLongCMD(CommandType.ScreenAssistancePosition, 0));
		list.Add(CreateLongCMD(CommandType.ScreenAssistancePosition, 0));
		list.Add(CreateLongCMDWithDelay(CommandType.ScreenAssistancePosition, 13, delay));
		Console.WriteLine("ScreenAssistancePos:" + list[3].CmdValue);
		return list;
	}

	public List<BaseCmd> BuildRefreshRatePositionCMD(int x, int y, int delay)
	{
		if (x < 0)
		{
			x = 0;
		}
		if (y < 0)
		{
			y = 0;
		}
		int[] posNums = NumberIn(x).ToArray();
		int[] posNums2 = NumberIn(y).ToArray();
		List<BaseCmd> list = new List<BaseCmd>();
		AddPositionCMD(4, posNums, list, CommandType.RefreshRateCustomPosition);
		AddPositionCMD(4, posNums2, list, CommandType.RefreshRateCustomPosition);
		list.Add(CreateLongCMD(CommandType.RefreshRateCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.RefreshRateCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.RefreshRateCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.RefreshRateCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.RefreshRateCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.RefreshRateCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.RefreshRateCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.RefreshRateCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.RefreshRateCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.RefreshRateCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.RefreshRateCustomPosition, 0));
		list.Add(CreateLongCMDWithDelay(CommandType.RefreshRateCustomPosition, 13, delay));
		return list;
	}

	public List<BaseCmd> BuildAlarmClockPositionCMD(int x, int y, int delay)
	{
		if (x < 0)
		{
			x = 0;
		}
		if (y < 0)
		{
			y = 0;
		}
		int[] posNums = NumberIn(x).ToArray();
		int[] posNums2 = NumberIn(y).ToArray();
		List<BaseCmd> list = new List<BaseCmd>();
		AddPositionCMD(4, posNums, list, CommandType.AlarmClockCustomPosition);
		AddPositionCMD(4, posNums2, list, CommandType.AlarmClockCustomPosition);
		list.Add(CreateLongCMD(CommandType.AlarmClockCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.AlarmClockCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.AlarmClockCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.AlarmClockCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.AlarmClockCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.AlarmClockCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.AlarmClockCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.AlarmClockCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.AlarmClockCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.AlarmClockCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.AlarmClockCustomPosition, 0));
		list.Add(CreateLongCMDWithDelay(CommandType.AlarmClockCustomPosition, 13, delay));
		return list;
	}

	public List<BaseCmd> BuildPIPSpecialCMD_Mstar(MonitorFactory.ModelType type)
	{
		Console.WriteLine("BuildPIPSpecialCMD_Mstar: " + PIPPBP.PIPPBPOff.CmdValue);
		if ((type == MonitorFactory.ModelType.MPG343CQR || type == MonitorFactory.ModelType.PAG304CR2) && PIPPBP.PIPPBPOff.CmdValue > 2)
		{
			PIPPBP.PIPPBPOff.CmdValue = 2;
		}
		if (PIPPBP.PIPPBPOff.CmdValue == 1)
		{
			PIPPBP.P2Source.CmdValue = PIPPBP.PIPSource.CmdValue;
		}
		else if (PIPPBP.PIPPBPOff.CmdValue == 2)
		{
			PIPPBP.P2Source.CmdValue = PIPPBP.PBPSource.CmdValue;
		}
		List<BaseCmd> list = new List<BaseCmd>();
		list.Add(CreateLongCMD(CommandType.PIPSpecial, PIPPBP.PIPPBPOff.CmdValue));
		list.Add(CreateLongCMD(CommandType.PIPSpecial, 207));
		list.Add(CreateLongCMD(CommandType.PIPSpecial, 207));
		list.Add(CreateLongCMD(CommandType.PIPSpecial, PIPPBP.PIPSize.CmdValue));
		list.Add(CreateLongCMD(CommandType.PIPSpecial, PIPPBP.PIPLoc.CmdValue));
		list.Add(CreateLongCMD(CommandType.PIPSpecial, 207));
		list.Add(CreateLongCMD(CommandType.PIPSpecial, PIPPBP.P2Source.CmdValue));
		list.Add(CreateLongCMD(CommandType.PIPSpecial, 0));
		list.Add(CreateLongCMD(CommandType.PIPSpecial, 0));
		if (type == MonitorFactory.ModelType.MPG343CQR || type == MonitorFactory.ModelType.PAG304CR2)
		{
			list.Add(CreateLongCMD(CommandType.PIPSpecial, PIPPBP.PBPMode.CmdValue));
		}
		else
		{
			list.Add(CreateLongCMD(CommandType.PIPSpecial, 0));
		}
		list.Add(CreateLongCMD(CommandType.PIPSpecial, 0));
		list.Add(CreateLongCMD(CommandType.PIPSpecial, 0));
		list.Add(CreateLongCMD(CommandType.PIPSpecial, 0));
		list.Add(CreateLongCMD(CommandType.PIPSpecial, 0));
		list.Add(CreateLongCMD(CommandType.PIPSpecial, 0));
		list.Add(CreateLongCMD(CommandType.PIPSpecial, 0));
		list.Add(CreateLongCMD(CommandType.PIPSpecial, 0));
		list.Add(CreateLongCMD(CommandType.PIPSpecial, 0));
		list.Add(CreateLongCMD(CommandType.PIPSpecial, 0));
		list.Add(CreateLongCMDWithDelay(CommandType.PIPSpecial, 13, 5000));
		return list;
	}

	public List<BaseCmd> BuildPIPCustomPositionCMD(int x, int y, int delayTime)
	{
		if (x < 0)
		{
			x = 0;
		}
		if (y < 0)
		{
			y = 0;
		}
		int[] posNums = NumberIn(x).ToArray();
		int[] posNums2 = NumberIn(y).ToArray();
		List<BaseCmd> list = new List<BaseCmd>();
		AddPositionCMD(4, posNums, list, CommandType.PIPCustomPosition);
		AddPositionCMD(4, posNums2, list, CommandType.PIPCustomPosition);
		list.Add(CreateLongCMD(CommandType.PIPCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.PIPCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.PIPCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.PIPCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.PIPCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.PIPCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.PIPCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.PIPCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.PIPCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.PIPCustomPosition, 0));
		list.Add(CreateLongCMD(CommandType.PIPCustomPosition, 0));
		list.Add(CreateLongCMDWithDelay(CommandType.PIPCustomPosition, 13, delayTime));
		return list;
	}

	private void AddPositionCMD(int length, int[] posNums, List<BaseCmd> Commands, CommandType type)
	{
		for (int i = 0; i < length; i++)
		{
			int num = length - 1 - i;
			if (posNums.Count() > num)
			{
				Commands.Add(CreateLongCMD(type, posNums[num]));
			}
			else
			{
				Commands.Add(CreateLongCMD(type, 0));
			}
		}
	}

	public Stack<int> NumberIn(int value)
	{
		if (value == 0)
		{
			Stack<int> stack = new Stack<int>();
			stack.Push(0);
			return stack;
		}
		Stack<int> stack2 = NumberIn(value / 10);
		stack2.Push(value % 10);
		return stack2;
	}

	private BaseCmd CreateLongCMD(CommandType type, int value)
	{
		return new BaseCmd
		{
			CmdType = type,
			CmdValue = value
		};
	}

	private BaseCmd CreateLongCMDWithDelay(CommandType type, int value, int delay)
	{
		return new BaseCmd
		{
			CmdType = type,
			CmdValue = value,
			DelayTime = delay
		};
	}

	public List<BaseCmd> GetGIFunction()
	{
		return new List<BaseCmd>
		{
			Global.AmbientRGBLight, Global.AutoBrightnessControl, Global.DPOverClocking, Global.KVM, Global.SoundTune, Gaming.OptixScope, PIPPBP.PIPPBPOff, PIPPBP.PBPSource1, PIPPBP.PBPSource2, Global.HDMI2_1,
			PIPPBP.AudioSwitch, Global.TypeCPDCharge, Image.DisplayHDR, MSIOLEDCare.ProtectNotice
		};
	}

	public List<BaseCmd> GetSyncGlobalSettingCMDs(MonitorFactory.ModelType model)
	{
		List<BaseCmd> list = new List<BaseCmd>();
		if (model == MonitorFactory.ModelType.MEG342C_QD_OLED || (uint)(model - 110) <= 1u || (uint)(model - 125) <= 3u)
		{
			list.Add(Global.MysticLight);
			list.Add(Global.RGBBrightness);
			return list;
		}
		return null;
	}

	public static List<BaseCmd> GetCalibrationStatus(MonitorFactory.ModelType model)
	{
		List<BaseCmd> list = new List<BaseCmd>();
		list.Add(new BaseCmd
		{
			CmdType = CommandType.HDR,
			DelayTime = 200
		});
		list.AddRange(GamingSetting.GetCalibrationCmds(model));
		list.Add(new BaseCmd
		{
			CmdType = CommandType.Perfessional,
			DelayTime = 200
		});
		list.Add(new BaseCmd
		{
			CmdType = CommandType.ScreenSize,
			DelayTime = 200
		});
		if (model == MonitorFactory.ModelType.MPG273CQRX_QD || (uint)(model - 70) <= 1u || model == MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition)
		{
			list.AddRange(PIPPBPSetting.GetCalibrationCmds(model));
		}
		return list;
	}

	public List<BaseCmd> BuildSpecialStaticScreenDetectionCMD(int delay)
	{
		return new List<BaseCmd>
		{
			CreateLongCMD(CommandType.SetSpecialStaticScreenDetection, MSIOLEDCare.StaticScreenDetection.CmdValue),
			CreateLongCMD(CommandType.SetSpecialStaticScreenDetection, MSIOLEDCare.StaticScreenDetectionStartin.CmdValue),
			CreateLongCMD(CommandType.SetSpecialStaticScreenDetection, MSIOLEDCare.StaticScreenDetectionTimerequired.CmdValue),
			CreateLongCMD(CommandType.SetSpecialStaticScreenDetection, MSIOLEDCare.StaticScreenDetectionReducingLevel.CmdValue),
			CreateLongCMD(CommandType.SetSpecialStaticScreenDetection, 0),
			CreateLongCMD(CommandType.SetSpecialStaticScreenDetection, 0),
			CreateLongCMD(CommandType.SetSpecialStaticScreenDetection, 0),
			CreateLongCMD(CommandType.SetSpecialStaticScreenDetection, 0),
			CreateLongCMD(CommandType.SetSpecialStaticScreenDetection, 0),
			CreateLongCMD(CommandType.SetSpecialStaticScreenDetection, 0),
			CreateLongCMD(CommandType.SetSpecialStaticScreenDetection, 0),
			CreateLongCMD(CommandType.SetSpecialStaticScreenDetection, 0),
			CreateLongCMD(CommandType.SetSpecialStaticScreenDetection, 0),
			CreateLongCMD(CommandType.SetSpecialStaticScreenDetection, 0),
			CreateLongCMD(CommandType.SetSpecialStaticScreenDetection, 0),
			CreateLongCMD(CommandType.SetSpecialStaticScreenDetection, 0),
			CreateLongCMD(CommandType.SetSpecialStaticScreenDetection, 0),
			CreateLongCMD(CommandType.SetSpecialStaticScreenDetection, 0),
			CreateLongCMD(CommandType.SetSpecialStaticScreenDetection, 0),
			CreateLongCMDWithDelay(CommandType.SetSpecialStaticScreenDetection, 13, delay)
		};
	}

	public List<BaseCmd> BuildAIMenuCMD(MonitorFactory.ModelType model, int version, int cmdValue, byte[] cmdByte, CheckGrayOutConverter grayOutConverter, List<BaseCmd> CheckCMD)
	{
		BaseCmd baseCmd = CheckCMD.Find((BaseCmd c) => c.CmdType == CommandType.HDR);
		int num = 0;
		if (baseCmd != null)
		{
			num = baseCmd.CmdValue;
		}
		_ = CheckCMD.Find((BaseCmd c) => c.CmdType == CommandType.PIPPBPOff)?.CmdValue;
		BaseCmd baseCmd2 = CheckCMD.Find((BaseCmd c) => c.CmdType == CommandType.InputSource);
		int num2 = 0;
		if (baseCmd2 != null)
		{
			num2 = baseCmd2.CmdValue;
		}
		BaseCmd baseCmd3 = CheckCMD.Find((BaseCmd c) => c.CmdType == CommandType.AdaptiveSync);
		int num3 = 0;
		if (baseCmd3 != null)
		{
			num3 = baseCmd3.CmdValue;
		}
		BaseCmd baseCmd4 = CheckCMD.Find((BaseCmd c) => c.CmdType == CommandType.ImageAntiBlur);
		int num4 = 0;
		if (baseCmd4 != null)
		{
			num4 = baseCmd4.CmdValue;
		}
		List<BaseCmd> list = new List<BaseCmd>();
		CurMode.CmdValue = cmdValue;
		CurMode.CmdByte = cmdByte;
		if (model == MonitorFactory.ModelType.MPG242RX60N)
		{
			list.Add(Global.ECOFriendly);
		}
		PageFactory.ModeType modeType = Type;
		if ((uint)(modeType - 12) <= 2u)
		{
			Gaming.CrosshairEnable.CmdValue = 0;
			list.Add(Gaming.CrosshairEnable);
			list.Add(Gaming.FPSCounter);
			if (Gaming.FPSCounter.CmdValue == 1)
			{
				list.Add(Gaming.FPSCounterLoc);
			}
			list.Add(Perfessional.Mode);
			return list;
		}
		switch (Type)
		{
		case PageFactory.ModeType.User:
		case PageFactory.ModeType.FPS:
		case PageFactory.ModeType.Racing:
		case PageFactory.ModeType.RTS:
		case PageFactory.ModeType.RPG:
		case PageFactory.ModeType.PremiumColor:
			list.Add(Gaming.Mode);
			break;
		case PageFactory.ModeType.Reader:
		case PageFactory.ModeType.Cinema:
		case PageFactory.ModeType.Designer:
		case PageFactory.ModeType.HDR:
		case PageFactory.ModeType.AdobeRGB:
		case PageFactory.ModeType.DisplayP3:
		case PageFactory.ModeType.ECO:
		case PageFactory.ModeType.Calibration1:
		case PageFactory.ModeType.Calibration2:
		case PageFactory.ModeType.Calibration3:
			list.Add(Perfessional.Mode);
			break;
		}
		AddAIMenuGrayCMD(list, grayOutConverter.GetGrayOutList(model, version, CommandType.ResponseTime, Gaming.ResponseTime.CmdValue), grayOutConverter.CheckGrayItem(model, version, CommandType.ResponseTime));
		AddAIMenuGrayCMD(list, grayOutConverter.GetGrayOutList(model, version, CommandType.HDCR, Perfessional.HDCR.CmdValue), grayOutConverter.CheckGrayItem(model, version, CommandType.HDCR));
		AddAIMenuGrayCMD(list, grayOutConverter.GetGrayOutList(model, version, CommandType.ImageAntiBlur, Perfessional.ImageAntiBlur.CmdValue), grayOutConverter.CheckGrayItem(model, version, CommandType.ImageAntiBlur));
		AddAIMenuGrayCMD(list, grayOutConverter.GetGrayOutList(model, version, CommandType.Brightness, Image.Brightness.CmdValue), grayOutConverter.CheckGrayItem(model, version, CommandType.Brightness));
		AddAIMenuGrayCMD(list, grayOutConverter.GetGrayOutList(model, version, CommandType.ColorTemperature, Image.ColorTemperauter.CmdValue), grayOutConverter.CheckGrayItem(model, version, CommandType.ColorTemperature));
		switch (model)
		{
		case MonitorFactory.ModelType.MAG321CURV:
		case MonitorFactory.ModelType.MAG271R:
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MAG271V:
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
			list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
			break;
		default:
			list.Add(CreateLongCMD(CommandType.SetSpecial, Gaming.BlackEqualizer.CmdValue));
			break;
		}
		switch (model)
		{
		case MonitorFactory.ModelType.MPG341CQRV:
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MPG341QR:
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MAG274QRX:
		case MonitorFactory.ModelType.MAG281URF:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
		case MonitorFactory.ModelType.MAG401QR:
		case MonitorFactory.ModelType.MAG275CQRXF:
		case MonitorFactory.ModelType.MAG325CQRXF:
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG274UPF:
		case MonitorFactory.ModelType.MAG322UPF:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
		case MonitorFactory.ModelType.MPG274URF_QD:
		case MonitorFactory.ModelType.MPG275CQRXF:
		case MonitorFactory.ModelType.MPG325CQRXF:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
		case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
		case MonitorFactory.ModelType.MPG345CQR_QD:
		case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
		case MonitorFactory.ModelType.MPG346CQRFX24:
		case MonitorFactory.ModelType.MPG274URDFWE16M:
		case MonitorFactory.ModelType.MPG242RX60N:
			if (Perfessional.ImageAntiBlur.CmdValue == 0 && PIPPBP.PIPPBPOff.CmdValue == 0)
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, Gaming.ResponseTime.CmdValue));
			}
			else
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
			}
			break;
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
			list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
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
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MAG271VCR:
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.MAG272CQP:
		case MonitorFactory.ModelType.MAG322CQP:
		case MonitorFactory.ModelType.MAG301RF:
		case MonitorFactory.ModelType.MAG273R2:
		case MonitorFactory.ModelType.MAG301CR3:
		case MonitorFactory.ModelType.MAG2732:
		case MonitorFactory.ModelType.MAG321QR:
		case MonitorFactory.ModelType.MAG274CP:
		case MonitorFactory.ModelType.MPG273CQR_QD:
		case MonitorFactory.ModelType.MAG321QR_QD:
		case MonitorFactory.ModelType.MAG325CQRF_QD:
		case MonitorFactory.ModelType.MAG275CQRF_QD:
			if (Perfessional.ImageAntiBlur.CmdValue == 0 || num == 1)
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, Gaming.ResponseTime.CmdValue));
			}
			else
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
			}
			break;
		case MonitorFactory.ModelType.AG321CR:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.MAG245R:
		case MonitorFactory.ModelType.MAG275R:
		case MonitorFactory.ModelType.MAG274R2:
		case MonitorFactory.ModelType.MAG2742:
		case MonitorFactory.ModelType.MAG245R2:
		case MonitorFactory.ModelType.MAG275R2:
			if (Perfessional.ImageAntiBlur.CmdValue == 0)
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, Gaming.ResponseTime.CmdValue));
			}
			else
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
			}
			break;
		default:
			list.Add(CreateLongCMD(CommandType.SetSpecial, Gaming.ResponseTime.CmdValue));
			break;
		}
		switch (model)
		{
		case MonitorFactory.ModelType.MAG321CURV:
			list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
			break;
		case MonitorFactory.ModelType.MAG271R:
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MAG271V:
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
		case MonitorFactory.ModelType.MAG272QP:
		case MonitorFactory.ModelType.MAG272CR:
		case MonitorFactory.ModelType.MAG322C:
		case MonitorFactory.ModelType.MAG301CR:
		case MonitorFactory.ModelType.MAG273:
		case MonitorFactory.ModelType.MAG273R:
		case MonitorFactory.ModelType.MAG274:
		case MonitorFactory.ModelType.MAG274R:
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.PAG304CR2:
		case MonitorFactory.ModelType.MAG272CQP:
		case MonitorFactory.ModelType.MAG322CQP:
		case MonitorFactory.ModelType.MAG301RF:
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
		case MonitorFactory.ModelType.MAG274CP:
		case MonitorFactory.ModelType.MAG281URF:
		case MonitorFactory.ModelType.MPG273CQR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
		case MonitorFactory.ModelType.MAG401QR:
		case MonitorFactory.ModelType.MAG321QR_QD:
		case MonitorFactory.ModelType.MAG275CQRXF:
		case MonitorFactory.ModelType.MAG325CQRXF:
		case MonitorFactory.ModelType.MAG325CQRF_QD:
		case MonitorFactory.ModelType.MAG275CQRF_QD:
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG274UPF:
		case MonitorFactory.ModelType.MAG322UPF:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
			if (num == 0)
			{
				if (num4 != Perfessional.ImageAntiBlur.CmdValue)
				{
					list.Add(CreateLongCMD(CommandType.SetSpecial, Perfessional.ImageAntiBlur.CmdValue));
				}
				else
				{
					list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				}
			}
			else
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
			}
			break;
		case MonitorFactory.ModelType.MPG274URF_QD:
		case MonitorFactory.ModelType.MPG275CQRXF:
		case MonitorFactory.ModelType.MPG325CQRXF:
		case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
		case MonitorFactory.ModelType.MPG345CQR_QD:
		case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
		case MonitorFactory.ModelType.MPG346CQRFX24:
		case MonitorFactory.ModelType.MPG274URDFWE16M:
		case MonitorFactory.ModelType.MPG242RX60N:
			if (num == 0 && PIPPBP.PIPPBPOff.CmdValue == 0)
			{
				if (num4 != Perfessional.ImageAntiBlur.CmdValue)
				{
					list.Add(CreateLongCMD(CommandType.SetSpecial, Perfessional.ImageAntiBlur.CmdValue));
				}
				else
				{
					list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				}
			}
			else
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
			}
			break;
		case MonitorFactory.ModelType.MAG281URV:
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
			list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
			break;
		default:
			if (num4 != Perfessional.ImageAntiBlur.CmdValue)
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, Perfessional.ImageAntiBlur.CmdValue));
			}
			else
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
			}
			break;
		}
		switch (model)
		{
		case MonitorFactory.ModelType.MAG271R:
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MAG271V:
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
		case MonitorFactory.ModelType.MAG272QP:
		case MonitorFactory.ModelType.MAG272CR:
		case MonitorFactory.ModelType.MAG322C:
		case MonitorFactory.ModelType.MAG301CR:
		case MonitorFactory.ModelType.MAG273:
		case MonitorFactory.ModelType.MAG273R:
		case MonitorFactory.ModelType.MAG274:
		case MonitorFactory.ModelType.MAG274R:
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.PAG304CR2:
		case MonitorFactory.ModelType.MAG272CQP:
		case MonitorFactory.ModelType.MAG322CQP:
		case MonitorFactory.ModelType.MAG301RF:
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
		case MonitorFactory.ModelType.MAG274CP:
		case MonitorFactory.ModelType.MAG281URF:
		case MonitorFactory.ModelType.MAG281URV:
		case MonitorFactory.ModelType.MPG273CQR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
		case MonitorFactory.ModelType.MAG401QR:
		case MonitorFactory.ModelType.MAG321QR_QD:
		case MonitorFactory.ModelType.MAG275CQRXF:
		case MonitorFactory.ModelType.MAG325CQRXF:
		case MonitorFactory.ModelType.MAG325CQRF_QD:
		case MonitorFactory.ModelType.MAG275CQRF_QD:
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG274UPF:
		case MonitorFactory.ModelType.MAG322UPF:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
			if (num == 0)
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, Perfessional.HDCR.CmdValue));
			}
			else
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
			}
			break;
		case MonitorFactory.ModelType.MPG274URF_QD:
		case MonitorFactory.ModelType.MPG275CQRXF:
		case MonitorFactory.ModelType.MPG325CQRXF:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
		case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
		case MonitorFactory.ModelType.MPG345CQR_QD:
		case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
		case MonitorFactory.ModelType.MPG346CQRFX24:
		case MonitorFactory.ModelType.MPG274URDFWE16M:
		case MonitorFactory.ModelType.MPG242RX60N:
			if (num == 0 && Gaming.AI_Vision.CmdValue == 0)
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, Perfessional.HDCR.CmdValue));
			}
			else
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
			}
			break;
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
			list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
			break;
		default:
			list.Add(CreateLongCMD(CommandType.SetSpecial, Perfessional.HDCR.CmdValue));
			break;
		}
		list.Add(CreateLongCMD(CommandType.SetSpecial, Gaming.FPSCounter.CmdValue));
		list.Add(CreateLongCMD(CommandType.SetSpecial, Gaming.FPSCounterLoc.CmdValue));
		if (Gaming.GameTimerEnabled == 0)
		{
			list.Add(CreateLongCMD(CommandType.SetSpecial, Gaming.GameTimerEnabled));
		}
		else
		{
			list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
		}
		list.Add(CreateLongCMD(CommandType.SetSpecial, Gaming.GameTimerCounterLoc.CmdValue));
		if (Gaming.CrosshairEnable.CmdValue == 1)
		{
			list.Add(CreateLongCMD(CommandType.SetSpecial, Gaming.Crosshair.CmdValue));
		}
		else
		{
			list.Add(CreateLongCMD(CommandType.SetSpecial, 0));
		}
		if (num3 != Gaming.AdaptiveSync.CmdValue)
		{
			list.Add(CreateLongCMD(CommandType.SetSpecial, Gaming.AdaptiveSync.CmdValue));
		}
		else
		{
			list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
		}
		switch (model)
		{
		case MonitorFactory.ModelType.MAG271R:
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MAG271V:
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
		case MonitorFactory.ModelType.MAG272QP:
		case MonitorFactory.ModelType.MAG272CR:
		case MonitorFactory.ModelType.MAG322C:
		case MonitorFactory.ModelType.MAG301CR:
		case MonitorFactory.ModelType.MAG273:
		case MonitorFactory.ModelType.MAG273R:
		case MonitorFactory.ModelType.MAG274:
		case MonitorFactory.ModelType.MAG274R:
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.PAG304CR2:
		case MonitorFactory.ModelType.MAG272CQP:
		case MonitorFactory.ModelType.MAG322CQP:
		case MonitorFactory.ModelType.MAG301RF:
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
		case MonitorFactory.ModelType.MAG274CP:
		case MonitorFactory.ModelType.MAG281URF:
		case MonitorFactory.ModelType.MPG273CQR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
		case MonitorFactory.ModelType.MAG401QR:
		case MonitorFactory.ModelType.MAG321QR_QD:
		case MonitorFactory.ModelType.MAG275CQRXF:
		case MonitorFactory.ModelType.MAG325CQRXF:
		case MonitorFactory.ModelType.MAG325CQRF_QD:
		case MonitorFactory.ModelType.MAG275CQRF_QD:
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG274UPF:
		case MonitorFactory.ModelType.MAG322UPF:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
		case MonitorFactory.ModelType.MPG274URF_QD:
		case MonitorFactory.ModelType.MPG275CQRXF:
		case MonitorFactory.ModelType.MPG325CQRXF:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
		case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
		case MonitorFactory.ModelType.MPG345CQR_QD:
		case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
		case MonitorFactory.ModelType.MPG346CQRFX24:
		case MonitorFactory.ModelType.MPG274URDFWE16M:
		case MonitorFactory.ModelType.MPG242RX60N:
			if (num == 0)
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, Perfessional.EyeCare.CmdValue));
				list.Add(CreateLongCMD(CommandType.SetSpecial, Perfessional.ContrastEnhance.CmdValue));
				switch (model)
				{
				case MonitorFactory.ModelType.MPG274URF_QD:
				case MonitorFactory.ModelType.MPG275CQRXF:
				case MonitorFactory.ModelType.MPG325CQRXF:
				case MonitorFactory.ModelType.MPG345CQR_QD:
				case MonitorFactory.ModelType.MAG322URDFE16:
				case MonitorFactory.ModelType.MAG272URDFE16:
				case MonitorFactory.ModelType.MPG346CQRFX24:
				case MonitorFactory.ModelType.MPG274URDFWE16M:
				case MonitorFactory.ModelType.MPG242RX60N:
					if (Perfessional.ImageAntiBlur.CmdValue == 0 && Perfessional.HDCR.CmdValue == 0 && PIPPBP.PIPPBPOff.CmdValue == 0)
					{
						list.Add(CreateLongCMD(CommandType.SetSpecial, Image.Brightness.CmdValue));
					}
					else
					{
						list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
					}
					break;
				default:
					if (Perfessional.ImageAntiBlur.CmdValue == 0 && Perfessional.HDCR.CmdValue == 0)
					{
						list.Add(CreateLongCMD(CommandType.SetSpecial, Image.Brightness.CmdValue));
					}
					else
					{
						list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
					}
					break;
				}
				list.Add(CreateLongCMD(CommandType.SetSpecial, Image.Contrast.CmdValue));
				list.Add(CreateLongCMD(CommandType.SetSpecial, Image.Sharpness.CmdValue));
				list.Add(CreateLongCMD(CommandType.SetSpecial, Image.ColorTemperauter.CmdValue));
				list.Add(CreateLongCMD(CommandType.SetSpecial, Image.ColorR.CmdValue));
				list.Add(CreateLongCMD(CommandType.SetSpecial, Image.ColorG.CmdValue));
				list.Add(CreateLongCMD(CommandType.SetSpecial, Image.ColorB.CmdValue));
			}
			else
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				list.Add(CreateLongCMD(CommandType.SetSpecial, Perfessional.ContrastEnhance.CmdValue));
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				list.Add(CreateLongCMD(CommandType.SetSpecial, Image.Sharpness.CmdValue));
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
			}
			break;
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
			if (num == 0)
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, Perfessional.EyeCare.CmdValue));
				list.Add(CreateLongCMD(CommandType.SetSpecial, Perfessional.ContrastEnhance.CmdValue));
				if (Global.AutoBrightnessControl.CmdValue == 0)
				{
					list.Add(CreateLongCMD(CommandType.SetSpecial, Image.Brightness.CmdValue));
				}
				else
				{
					list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				}
				if (Global.AmbientRGBLight.CmdValue == 0)
				{
					list.Add(CreateLongCMD(CommandType.SetSpecial, Image.Contrast.CmdValue));
				}
				else
				{
					list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				}
				list.Add(CreateLongCMD(CommandType.SetSpecial, Image.Sharpness.CmdValue));
				if (Global.AmbientRGBLight.CmdValue == 0)
				{
					list.Add(CreateLongCMD(CommandType.SetSpecial, Image.ColorTemperauter.CmdValue));
				}
				else
				{
					list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				}
				list.Add(CreateLongCMD(CommandType.SetSpecial, Image.ColorR.CmdValue));
				list.Add(CreateLongCMD(CommandType.SetSpecial, Image.ColorG.CmdValue));
				list.Add(CreateLongCMD(CommandType.SetSpecial, Image.ColorB.CmdValue));
			}
			else
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				list.Add(CreateLongCMD(CommandType.SetSpecial, Perfessional.ContrastEnhance.CmdValue));
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				list.Add(CreateLongCMD(CommandType.SetSpecial, Image.Sharpness.CmdValue));
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
			}
			break;
		case MonitorFactory.ModelType.MAG281URV:
			if (num == 0)
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, Perfessional.EyeCare.CmdValue));
				list.Add(CreateLongCMD(CommandType.SetSpecial, Perfessional.ContrastEnhance.CmdValue));
				if (Perfessional.HDCR.CmdValue == 0)
				{
					list.Add(CreateLongCMD(CommandType.SetSpecial, Image.Brightness.CmdValue));
				}
				else
				{
					list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				}
				list.Add(CreateLongCMD(CommandType.SetSpecial, Image.Contrast.CmdValue));
				list.Add(CreateLongCMD(CommandType.SetSpecial, Image.Sharpness.CmdValue));
				list.Add(CreateLongCMD(CommandType.SetSpecial, Image.ColorTemperauter.CmdValue));
				list.Add(CreateLongCMD(CommandType.SetSpecial, Image.ColorR.CmdValue));
				list.Add(CreateLongCMD(CommandType.SetSpecial, Image.ColorG.CmdValue));
				list.Add(CreateLongCMD(CommandType.SetSpecial, Image.ColorB.CmdValue));
			}
			else
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				list.Add(CreateLongCMD(CommandType.SetSpecial, Perfessional.ContrastEnhance.CmdValue));
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				list.Add(CreateLongCMD(CommandType.SetSpecial, Image.Sharpness.CmdValue));
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
			}
			break;
		default:
			list.Add(CreateLongCMD(CommandType.SetSpecial, Perfessional.EyeCare.CmdValue));
			list.Add(CreateLongCMD(CommandType.SetSpecial, Perfessional.ContrastEnhance.CmdValue));
			if (Perfessional.ImageAntiBlur.CmdValue == 0 && Perfessional.HDCR.CmdValue == 0)
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, Image.Brightness.CmdValue));
			}
			else
			{
				list.Add(CreateLongCMD(CommandType.SetSpecial, 207));
			}
			list.Add(CreateLongCMD(CommandType.SetSpecial, Image.Contrast.CmdValue));
			list.Add(CreateLongCMD(CommandType.SetSpecial, Image.Sharpness.CmdValue));
			list.Add(CreateLongCMD(CommandType.SetSpecial, Image.ColorTemperauter.CmdValue));
			list.Add(CreateLongCMD(CommandType.SetSpecial, Image.ColorR.CmdValue));
			list.Add(CreateLongCMD(CommandType.SetSpecial, Image.ColorG.CmdValue));
			list.Add(CreateLongCMD(CommandType.SetSpecial, Image.ColorB.CmdValue));
			break;
		}
		list.Add(CreateLongCMDWithDelay(CommandType.SetSpecial, 13, 6000));
		if ((uint)(model - 129) <= 1u || model == MonitorFactory.ModelType.MPG274URDFWE16M)
		{
			AddAIMenuGrayCMD(list, grayOutConverter.GetGrayOutList(model, version, CommandType.AIDualMode, Global.AI_DualMode.CmdValue), grayOutConverter.CheckGrayItem(model, version, CommandType.AIDualMode));
			AddAIMenuCMD(list, new BaseCmd
			{
				CmdType = CommandType.AIDualMode,
				CmdValue = Global.AI_DualMode.CmdValue,
				DelayTime = 6000,
				Enabled = Global.AI_DualMode.Enabled
			});
		}
		switch (model)
		{
		case MonitorFactory.ModelType.MAG321CURV:
		case MonitorFactory.ModelType.MAG271R:
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MAG271V:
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
		case MonitorFactory.ModelType.MAG272QP:
		case MonitorFactory.ModelType.MAG272CR:
		case MonitorFactory.ModelType.MAG322C:
		case MonitorFactory.ModelType.MAG301CR:
		case MonitorFactory.ModelType.MAG273:
		case MonitorFactory.ModelType.MAG273R:
		case MonitorFactory.ModelType.MAG274:
		case MonitorFactory.ModelType.MAG274R:
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.PAG304CR2:
		case MonitorFactory.ModelType.MAG272CQP:
		case MonitorFactory.ModelType.MAG322CQP:
		case MonitorFactory.ModelType.MAG301RF:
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
			if (num == 0)
			{
				AddAIMenuGrayCMD(list, grayOutConverter.GetGrayOutList(model, version, CommandType.Nightvision, Gaming.Nightvision.CmdValue), grayOutConverter.CheckGrayItem(model, version, CommandType.Nightvision));
				AddAIMenuCMD(list, Gaming.Nightvision);
			}
			break;
		case MonitorFactory.ModelType.MAG270CR:
		case MonitorFactory.ModelType.MAG240CR:
		case MonitorFactory.ModelType.MAG271VCR:
		case MonitorFactory.ModelType.AG321CR:
		case MonitorFactory.ModelType.MAG245R:
		case MonitorFactory.ModelType.MAG275R:
		case MonitorFactory.ModelType.MAG245R2:
		case MonitorFactory.ModelType.MAG275R2:
			AddAIMenuGrayCMD(list, grayOutConverter.GetGrayOutList(model, version, CommandType.Nightvision, Gaming.Nightvision.CmdValue), grayOutConverter.CheckGrayItem(model, version, CommandType.Nightvision));
			AddAIMenuCMD(list, Gaming.Nightvision);
			break;
		}
		switch (model)
		{
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MPG341QR:
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MPG273CQR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
			if (num == 0)
			{
				AddAIMenuCMD(list, Global.AutoBrightnessControl);
				if (Global.AutoBrightnessControl.CmdValue == 2)
				{
					AddAIMenuCMD(list, Global.AutoBrightnessCustom);
				}
				AddAIMenuCMD(list, Global.AmbientRGBLight);
			}
			AddAIMenuCMD(list, Global.SoundTune);
			break;
		}
		if (model == MonitorFactory.ModelType.MPG242RX60N)
		{
			list.Add(Image.Saturation);
			list.Add(Image.SaturationRGB);
			list.Add(Image.SaturationCMY);
			list.Add(Image.Hue);
			list.Add(Image.HueRGB);
			list.Add(Image.HueCMY);
			list.Add(Image.Gamma);
		}
		if (model == MonitorFactory.ModelType.MPG274URDFWE16M)
		{
			list.Add(Image.LocalDimming);
			if (Image.LocalDimming.CmdValue > 0)
			{
				list.Add(Image.HaloDimming);
			}
			list.Add(Image.BrightnessUniformity);
			if (Image.LocalDimming.CmdValue == 4 && version >= 21)
			{
				list.Add(Image.LocalDimmingCustom);
			}
		}
		switch (model)
		{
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
			AddAIMenuGrayCMD(list, grayOutConverter.GetGrayOutList(model, version, CommandType.AI_Vision, Gaming.AI_Vision.CmdValue), grayOutConverter.CheckGrayItem(model, version, CommandType.AI_Vision));
			AddAIMenuCMD(list, Gaming.AI_Vision);
			break;
		}
		AddAIMenuGrayCMD(list, grayOutConverter.GetGrayOutList(model, version, CommandType.DSC, Gaming.DSC.CmdValue), grayOutConverter.CheckGrayItem(model, version, CommandType.DSC));
		switch (model)
		{
		case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
		case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
		case MonitorFactory.ModelType.MPG322URX_QD_OLED:
		case MonitorFactory.ModelType.MPG272URX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
		case MonitorFactory.ModelType.MPG274URDFWE16M:
		case MonitorFactory.ModelType.MPG242RX60N:
			AddAIMenuCMD(list, Gaming.DSC);
			break;
		case MonitorFactory.ModelType.MPG346CQRFX24:
			if (num2 != 0 && num2 != 1)
			{
				AddAIMenuCMD(list, Gaming.DSC);
			}
			break;
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
			if (version >= 21)
			{
				AddAIMenuCMD(list, Gaming.DSC);
			}
			break;
		}
		switch (model)
		{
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
			AddAIMenuCMD(list, Global.TypeCPDCharge);
			break;
		}
		AddAIMenuGrayCMD(list, grayOutConverter.GetGrayOutList(model, version, CommandType.HDMI2_1, Image.ScreenSize.CmdValue), grayOutConverter.CheckGrayItem(model, version, CommandType.HDMI2_1));
		AddAIMenuGrayCMD(list, grayOutConverter.GetGrayOutList(model, version, CommandType.DPOverClocking, Image.ScreenSize.CmdValue), grayOutConverter.CheckGrayItem(model, version, CommandType.DPOverClocking));
		switch (model)
		{
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
			if (version >= 21)
			{
				AddAIMenuCMD(list, Global.HDMI2_1);
			}
			break;
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MAG281URF:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG274UPF:
		case MonitorFactory.ModelType.MAG322UPF:
		case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
		case MonitorFactory.ModelType.MPG346CQRFX24:
			AddAIMenuCMD(list, Global.HDMI2_1);
			break;
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MAG245R2:
		case MonitorFactory.ModelType.MAG275R2:
		case MonitorFactory.ModelType.MAG401QR:
		case MonitorFactory.ModelType.MAG321QR_QD:
		case MonitorFactory.ModelType.MAG325CQRF_QD:
		case MonitorFactory.ModelType.MAG275CQRF_QD:
			AddAIMenuCMD(list, Global.DPOverClocking);
			break;
		}
		switch (model)
		{
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
			if (version >= 54)
			{
				AddAIMenuCMD(list, Image.LocalDimming);
			}
			break;
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG322UPF:
			AddAIMenuCMD(list, Image.LocalDimming);
			break;
		}
		AddAIMenuGrayCMD(list, grayOutConverter.GetGrayOutList(model, version, CommandType.DisplayHDR, Image.DisplayHDR.CmdValue), grayOutConverter.CheckGrayItem(model, version, CommandType.DisplayHDR));
		switch (model)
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
			AddAIMenuCMD(list, Image.DisplayHDR);
			break;
		}
		if (num == 0 && PIPPBP.PIPPBPOff.Enabled)
		{
			switch (model)
			{
			case MonitorFactory.ModelType.MPG27CQ:
			case MonitorFactory.ModelType.MAG271CQR:
			case MonitorFactory.ModelType.MPG27CQ2:
			case MonitorFactory.ModelType.MAG321CQR:
			case MonitorFactory.ModelType.MAG321CURV:
			case MonitorFactory.ModelType.MAG322CQRV:
			case MonitorFactory.ModelType.MPG341CQR:
			case MonitorFactory.ModelType.MPG341CQRV:
			case MonitorFactory.ModelType.MAG271CQP:
			case MonitorFactory.ModelType.MPG273CQRX_QD:
			case MonitorFactory.ModelType.MAG273CQR:
			case MonitorFactory.ModelType.MPG343CQR:
			case MonitorFactory.ModelType.AG321CQR:
			case MonitorFactory.ModelType.PAG304CR2:
			case MonitorFactory.ModelType.MPG341QR:
			case MonitorFactory.ModelType.MPG321QRF_QD:
			case MonitorFactory.ModelType.MPG321UR_QD:
			case MonitorFactory.ModelType.MAG274QRX:
			case MonitorFactory.ModelType.MAG281URF:
			case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
			case MonitorFactory.ModelType.MAG401QR:
			case MonitorFactory.ModelType.MAG275CQRXF:
			case MonitorFactory.ModelType.MEG342C_QD_OLED:
			case MonitorFactory.ModelType.MAG325CQRXF:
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
				AddAIMenuGrayCMD(list, grayOutConverter.GetGrayOutList(model, version, CommandType.PIPPBPOff, PIPPBP.PIPPBPOff.CmdValue), grayOutConverter.CheckGrayItem(model, version, CommandType.PIPPBPOff));
				if (PIPPBP.PIPPBPOff.CmdValue > 0)
				{
					switch (model)
					{
					case MonitorFactory.ModelType.MPG341CQR:
						list.AddRange(BuildPBPX4SpecialCMD());
						break;
					case MonitorFactory.ModelType.MAG321CURV:
						if (Image.ScreenSize.CmdValue < 2)
						{
							Image.ScreenSize.CmdValue = 3;
							list.Add(Image.ScreenSize);
						}
						list.AddRange(BuildPIPSpecialCMD(5000));
						break;
					case MonitorFactory.ModelType.MAG322CQRV:
						if (Image.ScreenSize.CmdValue == 3)
						{
							Image.ScreenSize.CmdValue = 0;
							list.Add(Image.ScreenSize);
						}
						list.AddRange(BuildPIPSpecialCMD(5000));
						break;
					case MonitorFactory.ModelType.MPG341CQRV:
						if (Image.ScreenSize.CmdValue == 4)
						{
							Image.ScreenSize.CmdValue = 0;
							list.Add(Image.ScreenSize);
						}
						list.AddRange(BuildPIPSpecialCMD(5000));
						break;
					case MonitorFactory.ModelType.MPG343CQR:
					case MonitorFactory.ModelType.AG321CQR:
					case MonitorFactory.ModelType.PAG304CR2:
						list.AddRange(BuildPIPSpecialCMD_Mstar(model));
						break;
					case MonitorFactory.ModelType.MPG341QR:
						if (PIPPBP.PIPPBPOff.CmdValue > 1)
						{
							list.Add(PIPPBP.PBPMode);
						}
						else if (PIPPBP.PIPPBPOff.CmdValue == 1)
						{
							list.AddRange(BuildPIPCustomPositionCMD(PIPPBP.PIPPX, PIPPBP.PIPPY, 0));
						}
						list.AddRange(BuildPIPSpecialCMD(5000));
						break;
					case MonitorFactory.ModelType.MPG273CQRX_QD:
					case MonitorFactory.ModelType.MPG321QRF_QD:
					case MonitorFactory.ModelType.MPG321UR_QD:
					case MonitorFactory.ModelType.MAG274QRX:
					case MonitorFactory.ModelType.MAG281URF:
					case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
					case MonitorFactory.ModelType.MAG274QRF_QD_E2:
					case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
						list.AddRange(BuildPIPSpecialCMDWithPBPSource12(1000));
						if (PIPPBP.PIPPBPOff.CmdValue > 1)
						{
							list.Add(new BaseCmd
							{
								CmdType = CommandType.PBPMode,
								CmdValue = PIPPBP.PBPMode.CmdValue,
								DelayTime = 5000
							});
						}
						else if (PIPPBP.PIPPBPOff.CmdValue == 1)
						{
							list.AddRange(BuildPIPCustomPositionCMD(PIPPBP.PIPPX, PIPPBP.PIPPY, 5000));
						}
						break;
					case MonitorFactory.ModelType.MAG273CQR:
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
						list.AddRange(BuildPIPSpecialCMD_PBPSource12(model, 5000));
						if (PIPPBP.PIPPBPOff.CmdValue == 1 && PIPPBP.PIPLoc.CmdValue == 4)
						{
							list.AddRange(BuildPIPCustomPositionCMD(PIPPBP.PIPPX, PIPPBP.PIPPY, 5000));
						}
						break;
					case MonitorFactory.ModelType.MAG401QR:
						if (version >= 52)
						{
							list.AddRange(BuildPIPSpecialCMD_PBPSource12(model, 1000));
							break;
						}
						list.AddRange(BuildPIPSpecialCMD_PBPSource12(model, 1000));
						if (PIPPBP.PIPPBPOff.CmdValue == 1 && PIPPBP.PIPLoc.CmdValue == 4)
						{
							list.AddRange(BuildPIPCustomPositionCMD(PIPPBP.PIPPX, PIPPBP.PIPPY, 5000));
						}
						break;
					default:
						if (Image.ScreenSize.CmdValue < 2)
						{
							Image.ScreenSize.CmdValue = 3;
							list.Add(Image.ScreenSize);
						}
						list.AddRange(BuildPIPSpecialCMD(5000));
						break;
					}
				}
				else if (PIPPBP.PIPPBPOff.CmdValue == 0)
				{
					AddAIMenuCMD(list, new BaseCmd
					{
						CmdType = CommandType.PIPPBPOff,
						CmdValue = PIPPBP.PIPPBPOff.CmdValue,
						DelayTime = 5000
					});
				}
				break;
			}
		}
		if (num == 0 && Gaming.OptixScope.Enabled)
		{
			switch (model)
			{
			case MonitorFactory.ModelType.MPG273CQRX_QD:
			case MonitorFactory.ModelType.MPG343CQR:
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
			case MonitorFactory.ModelType.MPG346CQRFX24:
			case MonitorFactory.ModelType.MPG274URDFWE16M:
			case MonitorFactory.ModelType.MPG242RX60N:
				if (Gaming.OptixScope.CmdValue == 1)
				{
					list.Add(Gaming.OptixScopeSize);
					list.Add(Gaming.OptixScopeRatio);
					list.Add(new BaseCmd
					{
						CmdType = CommandType.OptixScope,
						CmdValue = Gaming.OptixScope.CmdValue,
						DelayTime = 5000
					});
				}
				else
				{
					AddAIMenuCMD(list, new BaseCmd
					{
						CmdType = CommandType.OptixScope,
						CmdValue = Gaming.OptixScope.CmdValue,
						DelayTime = 5000
					});
				}
				break;
			case MonitorFactory.ModelType.MAG401QR:
				if (version <= 51)
				{
					if (Gaming.OptixScope.CmdValue == 1)
					{
						list.Add(Gaming.OptixScopeSize);
						list.Add(Gaming.OptixScopeRatio);
						list.Add(new BaseCmd
						{
							CmdType = CommandType.OptixScope,
							CmdValue = Gaming.OptixScope.CmdValue,
							DelayTime = 5000
						});
					}
					else
					{
						AddAIMenuCMD(list, new BaseCmd
						{
							CmdType = CommandType.OptixScope,
							CmdValue = Gaming.OptixScope.CmdValue,
							DelayTime = 5000
						});
					}
				}
				break;
			}
		}
		if (Gaming.GameTimerEnabled == 1)
		{
			Gaming.GameTimer.CmdValue = Gaming.GameTimerSelectedIndex;
			list.AddRange(BuildSpecialGameTimerCMD());
		}
		if (Image.ScreenSize.Enabled)
		{
			AddAIMenuGrayCMD(list, grayOutConverter.GetGrayOutList(model, version, CommandType.ScreenSize, Image.ScreenSize.CmdValue), grayOutConverter.CheckGrayItem(model, version, CommandType.ScreenSize));
			AddAIMenuCMD(list, new BaseCmd
			{
				CmdType = CommandType.ScreenSize,
				CmdValue = Image.ScreenSize.CmdValue,
				DelayTime = 5000
			});
		}
		if (Gaming.CrosshairEnable.CmdValue == 1)
		{
			switch (model)
			{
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
				list.Add(Gaming.SmartCrosshairColor);
				break;
			}
			list.AddRange(BuildScreenAssistancePositionCMD(Gaming.ScreenAssistancePX, Gaming.ScreenAssistancePY));
		}
		if (Gaming.FPSCounterLoc.CmdValue == 4)
		{
			list.AddRange(BuildRefreshRatePositionCMD(Gaming.RefreshRatePX, Gaming.RefreshRatePY));
		}
		if (Gaming.GameTimerCounterLoc.CmdValue == 4)
		{
			list.AddRange(BuildAlarmClockPositionCMD(Gaming.AlarmClockPX, Gaming.AlarmClockPY));
		}
		foreach (BaseCmd cmd in CheckCMD)
		{
			BaseCmd baseCmd5 = list.Find((BaseCmd c) => c.CmdType == cmd.CmdType);
			if (baseCmd5 != null && baseCmd5.CmdValue == cmd.CmdValue)
			{
				list.Remove(baseCmd5);
			}
		}
		return list;
	}

	private void AddAIMenuCMD(List<BaseCmd> cmdList, BaseCmd cmd)
	{
		if (cmdList.Find((BaseCmd c) => c.CmdType == cmd.CmdType) == null)
		{
			cmdList.Add(cmd);
		}
	}

	private void AddAIMenuGrayCMD(List<BaseCmd> cmdList, List<BaseCmd> grayOutCmds, bool hasGrayOutItem)
	{
		if (!hasGrayOutItem || grayOutCmds == null || grayOutCmds.Count <= 0)
		{
			return;
		}
		foreach (BaseCmd gCmd in grayOutCmds)
		{
			BaseCmd baseCmd = cmdList.Find((BaseCmd c) => c.CmdType == gCmd.CmdType);
			gCmd.DelayTime = 2000;
			if (baseCmd != null)
			{
				if (!baseCmd.Enabled)
				{
					cmdList.Remove(baseCmd);
					cmdList.Add(gCmd);
				}
			}
			else
			{
				cmdList.Add(gCmd);
			}
		}
	}

	public List<BaseCmd> GetAIMenuStatus(MonitorFactory.ModelType model, int UARTVersion)
	{
		List<BaseCmd> list = new List<BaseCmd>();
		switch (model)
		{
		case MonitorFactory.ModelType.MPG321QRF_QD:
			list.Add(HDRStatus);
			list.Add(Gaming.AdaptiveSync);
			list.Add(RefreshRateHz);
			list.Add(PIPPBP.PIPPBPOff);
			list.Add(Gaming.OptixScope);
			list.Add(Global.DPOverClocking);
			if (UARTVersion >= 54)
			{
				list.Add(Image.LocalDimming);
			}
			break;
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
			list.Add(HDRStatus);
			list.Add(Gaming.AdaptiveSync);
			list.Add(RefreshRateHz);
			list.Add(PIPPBP.PIPPBPOff);
			list.Add(Gaming.OptixScope);
			if (UARTVersion >= 54)
			{
				list.Add(Image.LocalDimming);
			}
			break;
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
			list.Add(HDRStatus);
			list.Add(Gaming.AdaptiveSync);
			list.Add(PIPPBP.PIPPBPOff);
			list.Add(Gaming.OptixScope);
			break;
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
			list.Add(HDRStatus);
			list.Add(Gaming.AdaptiveSync);
			list.Add(PIPPBP.PIPPBPOff);
			list.Add(Gaming.OptixScope);
			if (UARTVersion >= 21)
			{
				list.Add(Gaming.DSC);
				list.Add(Global.HDMI2_1);
			}
			break;
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
			list.Add(HDRStatus);
			list.Add(Gaming.AdaptiveSync);
			list.Add(PIPPBP.PIPPBPOff);
			list.Add(Gaming.OptixScope);
			if (UARTVersion >= 21)
			{
				list.Add(Gaming.DSC);
			}
			break;
		case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
			list.Add(HDRStatus);
			list.Add(Gaming.AdaptiveSync);
			list.Add(PIPPBP.PIPPBPOff);
			list.Add(Gaming.OptixScope);
			list.Add(Gaming.DSC);
			list.Add(Global.HDMI2_1);
			break;
		case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
		case MonitorFactory.ModelType.MPG322URX_QD_OLED:
		case MonitorFactory.ModelType.MPG272URX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
			list.Add(HDRStatus);
			list.Add(Gaming.AdaptiveSync);
			list.Add(PIPPBP.PIPPBPOff);
			list.Add(Gaming.OptixScope);
			list.Add(Gaming.DSC);
			break;
		case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
			list.Add(HDRStatus);
			list.Add(Gaming.AdaptiveSync);
			list.Add(PIPPBP.PIPPBPOff);
			list.Add(Gaming.OptixScope);
			break;
		case MonitorFactory.ModelType.MAG401QR:
			list.Add(HDRStatus);
			list.Add(RefreshRateHz);
			list.Add(Gaming.AdaptiveSync);
			list.Add(PIPPBP.PIPPBPOff);
			if (UARTVersion <= 51)
			{
				list.Add(Gaming.OptixScope);
			}
			list.Add(Global.DPOverClocking);
			break;
		case MonitorFactory.ModelType.MAG273CQR:
			list.Add(HDRStatus);
			list.Add(RefreshRateHz);
			list.Add(Gaming.AdaptiveSync);
			list.Add(PIPPBP.PIPPBPOff);
			break;
		case MonitorFactory.ModelType.MPG273CQRX_QD:
			list.Add(HDRStatus);
			list.Add(RefreshRateHz);
			list.Add(Gaming.AdaptiveSync);
			list.Add(PIPPBP.PIPPBPOff);
			list.Add(Gaming.OptixScope);
			break;
		case MonitorFactory.ModelType.MAG325CQRF_QD:
		case MonitorFactory.ModelType.MAG275CQRF_QD:
			list.Add(HDRStatus);
			list.Add(RefreshRateHz);
			list.Add(Gaming.AdaptiveSync);
			break;
		case MonitorFactory.ModelType.MAG321QR_QD:
			list.Add(HDRStatus);
			list.Add(RefreshRateHz);
			list.Add(Gaming.AdaptiveSync);
			break;
		case MonitorFactory.ModelType.MPG273CQR_QD:
			list.Add(HDRStatus);
			list.Add(RefreshRateHz);
			list.Add(Gaming.AdaptiveSync);
			break;
		case MonitorFactory.ModelType.MPG341QR:
			list.Add(HDRStatus);
			list.Add(RefreshRateHz);
			list.Add(Gaming.AdaptiveSync);
			list.Add(PIPPBP.PIPPBPOff);
			list.Add(Gaming.OptixScope);
			break;
		case MonitorFactory.ModelType.MAG274QRX:
		case MonitorFactory.ModelType.MAG281URF:
		case MonitorFactory.ModelType.MAG275CQRXF:
		case MonitorFactory.ModelType.MAG325CQRXF:
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG274UPF:
		case MonitorFactory.ModelType.MAG322UPF:
			list.Add(HDRStatus);
			list.Add(RefreshRateHz);
			list.Add(Gaming.AdaptiveSync);
			list.Add(PIPPBP.PIPPBPOff);
			list.Add(Gaming.OptixScope);
			break;
		case MonitorFactory.ModelType.MPG274URF_QD:
		case MonitorFactory.ModelType.MPG275CQRXF:
		case MonitorFactory.ModelType.MPG325CQRXF:
		case MonitorFactory.ModelType.MPG345CQR_QD:
			list.Add(HDRStatus);
			list.Add(RefreshRateHz);
			list.Add(Gaming.AdaptiveSync);
			list.Add(PIPPBP.PIPPBPOff);
			list.Add(Gaming.OptixScope);
			break;
		case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
		case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
			list.Add(HDRStatus);
			list.Add(RefreshRateHz);
			list.Add(Gaming.AdaptiveSync);
			list.Add(PIPPBP.PIPPBPOff);
			break;
		case MonitorFactory.ModelType.MPG343CQR:
			list.Add(HDRStatus);
			list.Add(RefreshRateHz);
			list.Add(Gaming.AdaptiveSync);
			list.Add(PIPPBP.PIPPBPOff);
			list.Add(Gaming.OptixScope);
			list.Add(Gaming.LatencyFree);
			break;
		case MonitorFactory.ModelType.PAG304CR2:
			list.Add(HDRStatus);
			list.Add(RefreshRateHz);
			list.Add(Gaming.AdaptiveSync);
			list.Add(PIPPBP.PIPPBPOff);
			list.Add(Gaming.LatencyFree);
			break;
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.AG321CQR:
			list.Add(HDRStatus);
			list.Add(RefreshRateHz);
			list.Add(Gaming.AdaptiveSync);
			list.Add(PIPPBP.PIPPBPOff);
			list.Add(Gaming.LatencyFree);
			break;
		case MonitorFactory.ModelType.MPG341CQRV:
			list.Add(HDRStatus);
			list.Add(RefreshRateHz);
			list.Add(Gaming.AdaptiveSync);
			list.Add(PIPPBP.PIPPBPOff);
			list.Add(Gaming.LatencyFree);
			break;
		case MonitorFactory.ModelType.MAG321CURV:
			list.Add(HDRStatus);
			list.Add(PIPPBP.PIPPBPOff);
			break;
		case MonitorFactory.ModelType.MAG322CQRV:
			list.Add(RefreshRateHz);
			list.Add(Gaming.AdaptiveSync);
			list.Add(PIPPBP.PIPPBPOff);
			list.Add(Gaming.LatencyFree);
			break;
		case MonitorFactory.ModelType.MAG271QR:
		case MonitorFactory.ModelType.MAG272CRX:
		case MonitorFactory.ModelType.MAG272CQR:
		case MonitorFactory.ModelType.MAG272R:
		case MonitorFactory.ModelType.MAG272QR:
		case MonitorFactory.ModelType.MAG322CQR:
		case MonitorFactory.ModelType.MAG322CR:
		case MonitorFactory.ModelType.MAG272C:
		case MonitorFactory.ModelType.MAG272:
		case MonitorFactory.ModelType.MAG272QP:
		case MonitorFactory.ModelType.MAG272CR:
		case MonitorFactory.ModelType.MAG322C:
		case MonitorFactory.ModelType.MAG301CR:
		case MonitorFactory.ModelType.MAG273:
		case MonitorFactory.ModelType.MAG273R:
		case MonitorFactory.ModelType.MAG274:
		case MonitorFactory.ModelType.MAG274R:
		case MonitorFactory.ModelType.MAG272CQP:
		case MonitorFactory.ModelType.MAG322CQP:
			list.Add(HDRStatus);
			list.Add(RefreshRateHz);
			list.Add(Gaming.AdaptiveSync);
			break;
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.MAG274R2:
		case MonitorFactory.ModelType.MAG2742:
			list.Add(HDRStatus);
			list.Add(RefreshRateHz);
			list.Add(Gaming.AdaptiveSync);
			break;
		case MonitorFactory.ModelType.MAG301RF:
		case MonitorFactory.ModelType.MAG273R2:
		case MonitorFactory.ModelType.MAG2732:
			list.Add(HDRStatus);
			list.Add(RefreshRateHz);
			list.Add(Gaming.AdaptiveSync);
			break;
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.MAG321QR:
		case MonitorFactory.ModelType.MAG274CP:
			list.Add(HDRStatus);
			list.Add(RefreshRateHz);
			list.Add(Gaming.AdaptiveSync);
			break;
		case MonitorFactory.ModelType.MAG281URV:
			list.Add(HDRStatus);
			list.Add(RefreshRateHz);
			list.Add(Gaming.AdaptiveSync);
			break;
		case MonitorFactory.ModelType.MAG301CR3:
			list.Add(HDRStatus);
			list.Add(RefreshRateHz);
			list.Add(Gaming.AdaptiveSync);
			break;
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG323CQR:
			list.Add(HDRStatus);
			list.Add(RefreshRateHz);
			list.Add(Gaming.AdaptiveSync);
			break;
		case MonitorFactory.ModelType.MAG245R:
		case MonitorFactory.ModelType.MAG275R:
			list.Add(RefreshRateHz);
			list.Add(Gaming.AdaptiveSync);
			break;
		case MonitorFactory.ModelType.MAG245R2:
		case MonitorFactory.ModelType.MAG275R2:
			list.Add(RefreshRateHz);
			list.Add(Gaming.AdaptiveSync);
			break;
		case MonitorFactory.ModelType.MAG251RX:
			list.Add(HDRStatus);
			list.Add(RefreshRateHz);
			list.Add(Gaming.AdaptiveSync);
			break;
		case MonitorFactory.ModelType.MAG270CR:
		case MonitorFactory.ModelType.MAG240CR:
		case MonitorFactory.ModelType.MAG271VCR:
		case MonitorFactory.ModelType.AG321CR:
			list.Add(RefreshRateHz);
			list.Add(Gaming.AdaptiveSync);
			list.Add(Gaming.LatencyFree);
			break;
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
			list.Add(HDRStatus);
			list.Add(RefreshRateHz);
			list.Add(Gaming.AdaptiveSync);
			list.Add(PIPPBP.PIPPBPOff);
			break;
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
			list.Add(HDRStatus);
			list.Add(RefreshRateHz);
			list.Add(Gaming.AdaptiveSync);
			list.Add(PIPPBP.PIPPBPOff);
			break;
		case MonitorFactory.ModelType.MPG242RX60N:
			list.Add(HDRStatus);
			list.Add(RefreshRateHz);
			list.Add(Gaming.AdaptiveSync);
			list.Add(PIPPBP.PIPPBPOff);
			list.Add(Gaming.OptixScope);
			list.Add(Gaming.DSC);
			break;
		case MonitorFactory.ModelType.MPG346CQRFX24:
			list.Add(HDRStatus);
			list.Add(RefreshRateHz);
			list.Add(Gaming.AdaptiveSync);
			list.Add(PIPPBP.PIPPBPOff);
			list.Add(Gaming.OptixScope);
			list.Add(Gaming.DSC);
			list.Add(Global.HDMI2_1);
			break;
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
			list.Add(HDRStatus);
			list.Add(RefreshRateHz);
			list.Add(Gaming.AdaptiveSync);
			list.Add(PIPPBP.PIPPBPOff);
			list.Add(Gaming.OptixScope);
			list.Add(Gaming.DSC);
			list.Add(Global.AI_DualMode);
			break;
		case MonitorFactory.ModelType.MPG274URDFWE16M:
			list.Add(HDRStatus);
			list.Add(RefreshRateHz);
			list.Add(Gaming.AdaptiveSync);
			list.Add(PIPPBP.PIPPBPOff);
			list.Add(Gaming.OptixScope);
			list.Add(Gaming.DSC);
			list.Add(Global.AI_DualMode);
			list.Add(Image.LocalDimming);
			break;
		default:
			if (UARTVersion >= 17)
			{
				list.Add(Gaming.AdaptiveSync);
			}
			else
			{
				list.Add(Gaming.AdaptiveSync);
			}
			break;
		}
		switch (model)
		{
		case MonitorFactory.ModelType.MPG27C:
			if (UARTVersion >= 16)
			{
				list.Add(Image.AspectRatio);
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
			list.Add(Image.ScreenSize);
			break;
		case MonitorFactory.ModelType.MAG241C:
		case MonitorFactory.ModelType.MAG271C:
		case MonitorFactory.ModelType.MAG241CR:
		case MonitorFactory.ModelType.MAG271CR:
		case MonitorFactory.ModelType.MAG271R:
		case MonitorFactory.ModelType.MAG271V:
			list.Add(Image.AspectRatio);
			break;
		}
		if (model != MonitorFactory.ModelType.MAG321CURV && (uint)(model - 126) > 1u)
		{
			list.Add(Perfessional.ImageAntiBlur);
		}
		switch (model)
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
			list.Add(Image.DisplayHDR);
			break;
		}
		if (model == MonitorFactory.ModelType.MPG274URDFWE16M)
		{
			list.Add(Global.InputSource);
		}
		return list;
	}

	public List<BaseCmd> GetAIMenuStatusTest(MonitorFactory.ModelType model, int version)
	{
		List<BaseCmd> list = new List<BaseCmd>();
		switch (model)
		{
		case MonitorFactory.ModelType.MAG321CURV:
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
		case MonitorFactory.ModelType.MAG272QP:
		case MonitorFactory.ModelType.MAG272CR:
		case MonitorFactory.ModelType.MAG322C:
		case MonitorFactory.ModelType.MAG301CR:
		case MonitorFactory.ModelType.MAG273:
		case MonitorFactory.ModelType.MAG273R:
		case MonitorFactory.ModelType.MAG274:
		case MonitorFactory.ModelType.MAG274R:
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.PAG304CR2:
		case MonitorFactory.ModelType.MAG272CQP:
		case MonitorFactory.ModelType.MAG322CQP:
		case MonitorFactory.ModelType.MAG301RF:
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
			list.Add(HDRStatus);
			break;
		}
		switch (model)
		{
		case MonitorFactory.ModelType.MPG27CQ:
		case MonitorFactory.ModelType.MAG271CQR:
		case MonitorFactory.ModelType.MPG27CQ2:
		case MonitorFactory.ModelType.MAG321CQR:
		case MonitorFactory.ModelType.MAG321CURV:
		case MonitorFactory.ModelType.MAG322CQRV:
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MPG341CQRV:
		case MonitorFactory.ModelType.MAG271CQP:
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.PAG304CR2:
		case MonitorFactory.ModelType.MPG341QR:
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MAG274QRX:
		case MonitorFactory.ModelType.MAG281URF:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
		case MonitorFactory.ModelType.MAG401QR:
		case MonitorFactory.ModelType.MAG275CQRXF:
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
		case MonitorFactory.ModelType.MAG325CQRXF:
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
			list.Add(PIPPBP.PIPPBPOff);
			break;
		}
		switch (model)
		{
		case MonitorFactory.ModelType.MPG27C:
		case MonitorFactory.ModelType.MAG241C:
		case MonitorFactory.ModelType.MAG271C:
		case MonitorFactory.ModelType.MAG241CR:
		case MonitorFactory.ModelType.MAG271CR:
		case MonitorFactory.ModelType.MAG271R:
		case MonitorFactory.ModelType.MAG271V:
			list.Add(Image.AspectRatio);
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
			list.Add(Image.ScreenSize);
			break;
		}
		if (model == MonitorFactory.ModelType.MPG274URDFWE16M)
		{
			list.Add(Global.InputSource);
		}
		return list;
	}

	public List<BaseCmd> GetGlobalSyncItem(MonitorFactory.ModelType model)
	{
		return new List<BaseCmd>();
	}

	private void OnPropertyChanged(string propName)
	{
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyChangedEventArgs(propName));
		}
	}
}
