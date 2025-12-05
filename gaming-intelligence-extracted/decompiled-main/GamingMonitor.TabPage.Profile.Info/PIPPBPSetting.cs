using System.Collections.Generic;
using System.ComponentModel;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Profile.Info;

public class PIPPBPSetting : INotifyPropertyChanged
{
	private BaseCmd pipSwitch = new BaseCmd
	{
		CmdType = CommandType.PIPSwitch,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd pbpSwitch = new BaseCmd
	{
		CmdType = CommandType.PBPSwitch,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd pipRatio = new BaseCmd
	{
		CmdType = CommandType.PIPRatio,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd pbpSource1 = new BaseCmd
	{
		CmdType = CommandType.PBPSource1,
		CmdValue = 0
	};

	private BaseCmd pbpSource2 = new BaseCmd
	{
		CmdType = CommandType.PBPSource2,
		CmdValue = 0
	};

	private BaseCmd pbpMode = new BaseCmd
	{
		CmdType = CommandType.PBPMode,
		CmdValue = 0
	};

	private int pipPX;

	private int pipPY;

	private BaseCmd pippbpOff = new BaseCmd
	{
		CmdType = CommandType.PIPPBPOff,
		CmdValue = 0
	};

	private BaseCmd pbpSource = new BaseCmd
	{
		CmdType = CommandType.PBPSource,
		CmdValue = 0
	};

	private BaseCmd pipSource = new BaseCmd
	{
		CmdType = CommandType.PIPSource,
		CmdValue = 0
	};

	private BaseCmd pipSize = new BaseCmd
	{
		CmdType = CommandType.PIPSize,
		CmdValue = 2
	};

	private BaseCmd pipLoc = new BaseCmd
	{
		CmdType = CommandType.PIPLoc,
		CmdValue = 0
	};

	private BaseCmd pipAudioSource = new BaseCmd
	{
		CmdType = CommandType.PIPAudioSource,
		CmdValue = 0
	};

	private BaseCmd pbpAudioSource = new BaseCmd
	{
		CmdType = CommandType.PBPAudioSource,
		CmdValue = 0
	};

	private BaseCmd displaySwitch = new BaseCmd
	{
		CmdType = CommandType.PIPDisplaySwitch,
		CmdValue = 1
	};

	private BaseCmd audioSwitch = new BaseCmd
	{
		CmdType = CommandType.PIPAudioSwitch,
		CmdValue = 1
	};

	private bool pbpEnabled;

	private bool pipEnabled = true;

	private int pippbpSwitch;

	private bool pippbpEnabled = true;

	private BaseCmd p1Source = new BaseCmd
	{
		CmdType = CommandType.P1Source,
		CmdValue = 0
	};

	private BaseCmd p2Source = new BaseCmd
	{
		CmdType = CommandType.P2Source,
		CmdValue = 0
	};

	private BaseCmd p3Source = new BaseCmd
	{
		CmdType = CommandType.P3Source,
		CmdValue = 0
	};

	private BaseCmd p4Source = new BaseCmd
	{
		CmdType = CommandType.P4Source,
		CmdValue = 0
	};

	private BaseCmd pbpcustomizeAdjustment = new BaseCmd
	{
		CmdType = CommandType.PBPCustomizeAdjustment,
		CmdValue = 0
	};

	public BaseCmd PIPSwitch
	{
		get
		{
			return pipSwitch;
		}
		set
		{
			pipSwitch = value;
			OnPropertyChanged("PIPSwitch");
		}
	}

	public BaseCmd PBPSwitch
	{
		get
		{
			return pbpSwitch;
		}
		set
		{
			pbpSwitch = value;
			OnPropertyChanged("PBPSwitch");
		}
	}

	public BaseCmd PIPRatio
	{
		get
		{
			return pipRatio;
		}
		set
		{
			pipRatio = value;
			OnPropertyChanged("PIPRatio");
		}
	}

	public BaseCmd PBPSource1
	{
		get
		{
			return pbpSource1;
		}
		set
		{
			pbpSource1 = value;
			OnPropertyChanged("PBPSource1");
		}
	}

	public BaseCmd PBPSource2
	{
		get
		{
			return pbpSource2;
		}
		set
		{
			pbpSource2 = value;
			OnPropertyChanged("PBPSource2");
		}
	}

	public BaseCmd PBPMode
	{
		get
		{
			return pbpMode;
		}
		set
		{
			pbpMode = value;
			OnPropertyChanged("PBPMode");
		}
	}

	public int PIPPX
	{
		get
		{
			return pipPX;
		}
		set
		{
			pipPX = value;
			OnPropertyChanged("PIPPX");
		}
	}

	public int PIPPY
	{
		get
		{
			return pipPY;
		}
		set
		{
			pipPY = value;
			OnPropertyChanged("PIPPY");
		}
	}

	public BaseCmd PIPPBPOff
	{
		get
		{
			return pippbpOff;
		}
		set
		{
			pippbpOff = value;
			OnPropertyChanged("PIPPBPOff");
		}
	}

	public BaseCmd PBPSource
	{
		get
		{
			return pbpSource;
		}
		set
		{
			pbpSource = value;
			OnPropertyChanged("PBPSource");
		}
	}

	public BaseCmd PIPSource
	{
		get
		{
			return pipSource;
		}
		set
		{
			pipSource = value;
			OnPropertyChanged("PIPSource");
		}
	}

	public BaseCmd PIPSize
	{
		get
		{
			return pipSize;
		}
		set
		{
			pipSize = value;
			OnPropertyChanged("PIPSize");
		}
	}

	public BaseCmd PIPLoc
	{
		get
		{
			return pipLoc;
		}
		set
		{
			pipLoc = value;
			OnPropertyChanged("PIPLoc");
		}
	}

	public BaseCmd PIPAudioSource
	{
		get
		{
			return pipAudioSource;
		}
		set
		{
			pipAudioSource = value;
			OnPropertyChanged("PIPAudioSource");
		}
	}

	public BaseCmd PBPAudioSource
	{
		get
		{
			return pbpAudioSource;
		}
		set
		{
			pbpAudioSource = value;
			OnPropertyChanged("PBPAudioSource");
		}
	}

	public BaseCmd DisplaySwitch
	{
		get
		{
			return displaySwitch;
		}
		set
		{
			displaySwitch = value;
			OnPropertyChanged("DisplaySwitch");
		}
	}

	public BaseCmd AudioSwitch
	{
		get
		{
			return audioSwitch;
		}
		set
		{
			audioSwitch = value;
			OnPropertyChanged("AudioSwitch");
		}
	}

	public bool PBPEnabled
	{
		get
		{
			return pbpEnabled;
		}
		set
		{
			pbpEnabled = value;
			OnPropertyChanged("PBPEnabled");
		}
	}

	public bool PIPEnabled
	{
		get
		{
			return pipEnabled;
		}
		set
		{
			pipEnabled = value;
			OnPropertyChanged("PIPEnabled");
		}
	}

	public int PIPPBPSwitch
	{
		get
		{
			return pippbpSwitch;
		}
		set
		{
			pippbpSwitch = value;
			OnPropertyChanged("PIPPBPSwitch");
		}
	}

	public bool PIPPBPEnabled
	{
		get
		{
			return pippbpEnabled;
		}
		set
		{
			pippbpEnabled = value;
			OnPropertyChanged("PIPPBPEnabled");
		}
	}

	public BaseCmd P1Source
	{
		get
		{
			return p1Source;
		}
		set
		{
			p1Source = value;
			OnPropertyChanged("P1Source");
		}
	}

	public BaseCmd P2Source
	{
		get
		{
			return p2Source;
		}
		set
		{
			p2Source = value;
			OnPropertyChanged("P2Source");
		}
	}

	public BaseCmd P3Source
	{
		get
		{
			return p3Source;
		}
		set
		{
			p3Source = value;
			OnPropertyChanged("P3Source");
		}
	}

	public BaseCmd P4Source
	{
		get
		{
			return p4Source;
		}
		set
		{
			p4Source = value;
			OnPropertyChanged("P4Source");
		}
	}

	public BaseCmd PBPCustomizeAdjustment
	{
		get
		{
			return pbpcustomizeAdjustment;
		}
		set
		{
			pbpcustomizeAdjustment = value;
			OnPropertyChanged("PBPCustomizeAdjustment");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public static List<BaseCmd> GetCalibrationCmds(MonitorFactory.ModelType model)
	{
		List<BaseCmd> list = new List<BaseCmd>();
		list.Add(new BaseCmd
		{
			CmdType = CommandType.PIPPBPOff,
			DelayTime = 200
		});
		switch (model)
		{
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
			list.Add(new BaseCmd
			{
				CmdType = CommandType.PIPSize,
				DelayTime = 200
			});
			list.Add(new BaseCmd
			{
				CmdType = CommandType.PIPLoc,
				DelayTime = 200
			});
			list.Add(new BaseCmd
			{
				CmdType = CommandType.PIPSource,
				DelayTime = 200
			});
			list.Add(new BaseCmd
			{
				CmdType = CommandType.PBPMode,
				DelayTime = 200
			});
			list.Add(new BaseCmd
			{
				CmdType = CommandType.PBPSource1,
				DelayTime = 200
			});
			list.Add(new BaseCmd
			{
				CmdType = CommandType.PBPSource2,
				DelayTime = 200
			});
			break;
		}
		return list;
	}

	public List<BaseCmd> SetCmds()
	{
		return new List<BaseCmd> { PIPPBPOff, PBPSource, PIPSource, PIPSize, PIPLoc };
	}

	public List<BaseCmd> GetCmds(MonitorFactory.ModelType model)
	{
		List<BaseCmd> list = new List<BaseCmd>();
		list.Add(PIPPBPOff);
		switch (model)
		{
		case MonitorFactory.ModelType.MPG341CQR:
			list.Add(P1Source);
			list.Add(P2Source);
			list.Add(P3Source);
			list.Add(P4Source);
			break;
		case MonitorFactory.ModelType.AG321CQR:
			list.Add(PIPSize);
			list.Add(PIPLoc);
			list.Add(P2Source);
			break;
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.PAG304CR2:
			list.Add(PIPSize);
			list.Add(PIPLoc);
			list.Add(P2Source);
			list.Add(PBPMode);
			break;
		case MonitorFactory.ModelType.MPG273CQRX_QD:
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
			list.Add(PIPSize);
			list.Add(PIPLoc);
			list.Add(PIPSource);
			list.Add(PBPMode);
			list.Add(PBPSource1);
			list.Add(PBPSource2);
			break;
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MAG272URDFE16:
		case MonitorFactory.ModelType.MPG242RX60N:
			list.Add(PIPSize);
			list.Add(PIPLoc);
			list.Add(PIPSource);
			list.Add(PBPSource1);
			list.Add(PBPSource2);
			break;
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
			list.Add(PIPSize);
			list.Add(PIPLoc);
			list.Add(PIPSource);
			list.Add(PBPSource1);
			list.Add(PBPSource2);
			break;
		case MonitorFactory.ModelType.MPG341QR:
			list.Add(PIPSize);
			list.Add(PIPLoc);
			list.Add(PIPSource);
			list.Add(PBPSource);
			list.Add(PBPMode);
			break;
		default:
			list.Add(PIPSource);
			list.Add(PBPSource);
			break;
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
