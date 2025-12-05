using System.Collections.Generic;
using System.ComponentModel;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Profile.Info;

public class MSIOLEDCare : INotifyPropertyChanged
{
	private BaseCmd autoDIMControl = new BaseCmd
	{
		CmdType = CommandType.AutoDIMControl,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd autoDIMControlStartingSpeed = new BaseCmd
	{
		CmdType = CommandType.AutoDIMControlStartingSpeed,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd autoDIMControlReducingSpeed = new BaseCmd
	{
		CmdType = CommandType.AutoDIMControlReducingSpeed,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd autoDIMControlReducingLevel = new BaseCmd
	{
		CmdType = CommandType.AutoDIMControlReducingLevel,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd v_splitDetection = new BaseCmd
	{
		CmdType = CommandType.V_SplitDetection,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd v_splitDetectionReducingLevel = new BaseCmd
	{
		CmdType = CommandType.V_SplitDetectionReducingLevel,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd protectNotice = new BaseCmd
	{
		CmdType = CommandType.ProtectNotice,
		CmdValue = 0,
		DelayTime = 200,
		Visible = false
	};

	private BaseCmd multilogoDetection = new BaseCmd
	{
		CmdType = CommandType.MultiLogoDetection,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd multilogoDetectionReducingLevel = new BaseCmd
	{
		CmdType = CommandType.MultiLogoDetectionReducingLevel,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd taskbarDetection = new BaseCmd
	{
		CmdType = CommandType.TaskbarDetection,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd taskbarDetectionReducingLevel = new BaseCmd
	{
		CmdType = CommandType.TaskbarDetectionReducingLevel,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd boundaryDetection = new BaseCmd
	{
		CmdType = CommandType.BoundaryDetection,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd boundaryDetectionReducingLevel = new BaseCmd
	{
		CmdType = CommandType.BoundaryDetectionReducingLevel,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd pixelShift = new BaseCmd
	{
		CmdType = CommandType.PixelShift,
		CmdValue = 1,
		DelayTime = 200
	};

	private BaseCmd staticScreenDetection = new BaseCmd
	{
		CmdType = CommandType.StaticScreenDetection,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd staticScreenDetectionStartin = new BaseCmd
	{
		CmdType = CommandType.StaticScreenDetectionStartin,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd staticScreenDetectionTimerequired = new BaseCmd
	{
		CmdType = CommandType.StaticScreenDetectionTimerequired,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd staticScreenDetectionReducingLevel = new BaseCmd
	{
		CmdType = CommandType.StaticScreenDetectionReducingLevel,
		CmdValue = 3,
		DelayTime = 200
	};

	public BaseCmd AutoDIMControl
	{
		get
		{
			return autoDIMControl;
		}
		set
		{
			autoDIMControl = value;
			OnPropertyChanged("AutoDIMControl");
		}
	}

	public BaseCmd AutoDIMControlStartingSpeed
	{
		get
		{
			return autoDIMControlStartingSpeed;
		}
		set
		{
			autoDIMControlStartingSpeed = value;
			OnPropertyChanged("AutoDIMControlStartingSpeed");
		}
	}

	public BaseCmd AutoDIMControlReducingSpeed
	{
		get
		{
			return autoDIMControlReducingSpeed;
		}
		set
		{
			autoDIMControlReducingSpeed = value;
			OnPropertyChanged("AutoDIMControlReducingSpeed");
		}
	}

	public BaseCmd AutoDIMControlReducingLevel
	{
		get
		{
			return autoDIMControlReducingLevel;
		}
		set
		{
			autoDIMControlReducingLevel = value;
			OnPropertyChanged("AutoDIMControlReducingLevel");
		}
	}

	public BaseCmd V_SplitDetection
	{
		get
		{
			return v_splitDetection;
		}
		set
		{
			v_splitDetection = value;
			OnPropertyChanged("V_SplitDetection");
		}
	}

	public BaseCmd V_SplitDetectionReducingLevel
	{
		get
		{
			return v_splitDetectionReducingLevel;
		}
		set
		{
			v_splitDetectionReducingLevel = value;
			OnPropertyChanged("V_SplitDetectionReducingLevel");
		}
	}

	public BaseCmd ProtectNotice
	{
		get
		{
			return protectNotice;
		}
		set
		{
			protectNotice = value;
			OnPropertyChanged("ProtectNotice");
		}
	}

	public BaseCmd MultiLogoDetection
	{
		get
		{
			return multilogoDetection;
		}
		set
		{
			multilogoDetection = value;
			OnPropertyChanged("MultiLogoDetection");
		}
	}

	public BaseCmd MultiLogoDetectionReducingLevel
	{
		get
		{
			return multilogoDetectionReducingLevel;
		}
		set
		{
			multilogoDetectionReducingLevel = value;
			OnPropertyChanged("MultiLogoDetectionReducingLevel");
		}
	}

	public BaseCmd TaskbarDetection
	{
		get
		{
			return taskbarDetection;
		}
		set
		{
			taskbarDetection = value;
			OnPropertyChanged("TaskbarDetection");
		}
	}

	public BaseCmd TaskbarDetectionReducingLevel
	{
		get
		{
			return taskbarDetectionReducingLevel;
		}
		set
		{
			taskbarDetectionReducingLevel = value;
			OnPropertyChanged("TaskbarDetectionReducingLevel");
		}
	}

	public BaseCmd BoundaryDetection
	{
		get
		{
			return boundaryDetection;
		}
		set
		{
			boundaryDetection = value;
			OnPropertyChanged("BoundaryDetection");
		}
	}

	public BaseCmd BoundaryDetectionReducingLevel
	{
		get
		{
			return boundaryDetectionReducingLevel;
		}
		set
		{
			boundaryDetectionReducingLevel = value;
			OnPropertyChanged("BoundaryDetectionReducingLevel");
		}
	}

	public BaseCmd PixelShift
	{
		get
		{
			return pixelShift;
		}
		set
		{
			pixelShift = value;
			OnPropertyChanged("PixelShift");
		}
	}

	public BaseCmd StaticScreenDetection
	{
		get
		{
			return staticScreenDetection;
		}
		set
		{
			staticScreenDetection = value;
			OnPropertyChanged("StaticScreenDetection");
		}
	}

	public BaseCmd StaticScreenDetectionStartin
	{
		get
		{
			return staticScreenDetectionStartin;
		}
		set
		{
			staticScreenDetectionStartin = value;
			OnPropertyChanged("StaticScreenDetectionStartin");
		}
	}

	public BaseCmd StaticScreenDetectionTimerequired
	{
		get
		{
			return staticScreenDetectionTimerequired;
		}
		set
		{
			staticScreenDetectionTimerequired = value;
			OnPropertyChanged("StaticScreenDetectionTimerequired");
		}
	}

	public BaseCmd StaticScreenDetectionReducingLevel
	{
		get
		{
			return staticScreenDetectionReducingLevel;
		}
		set
		{
			staticScreenDetectionReducingLevel = value;
			OnPropertyChanged("StaticScreenDetectionReducingLevel");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public List<BaseCmd> SetCmds()
	{
		return new List<BaseCmd> { PixelShift, StaticScreenDetection, StaticScreenDetectionStartin, StaticScreenDetectionTimerequired, StaticScreenDetectionReducingLevel };
	}

	public List<BaseCmd> GetCmds(MonitorFactory.ModelType mode, int UARTVersion)
	{
		List<BaseCmd> list = new List<BaseCmd>();
		list.Add(PixelShift);
		list.Add(StaticScreenDetection);
		list.Add(StaticScreenDetectionStartin);
		list.Add(StaticScreenDetectionTimerequired);
		list.Add(StaticScreenDetectionReducingLevel);
		switch (mode)
		{
		case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
			list.Add(MultiLogoDetection);
			list.Add(MultiLogoDetectionReducingLevel);
			list.Add(TaskbarDetection);
			list.Add(TaskbarDetectionReducingLevel);
			list.Add(BoundaryDetection);
			list.Add(BoundaryDetectionReducingLevel);
			break;
		case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
		case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
		case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
		case MonitorFactory.ModelType.MPG322URX_QD_OLED:
		case MonitorFactory.ModelType.MPG272URX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
			list.Add(MultiLogoDetection);
			list.Add(MultiLogoDetectionReducingLevel);
			list.Add(TaskbarDetection);
			list.Add(TaskbarDetectionReducingLevel);
			list.Add(BoundaryDetection);
			list.Add(BoundaryDetectionReducingLevel);
			list.Add(ProtectNotice);
			break;
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
			if (UARTVersion >= 59)
			{
				list.Add(ProtectNotice);
			}
			break;
		}
		if (mode == MonitorFactory.ModelType.MPG272URX_QD_OLED)
		{
			list.Add(V_SplitDetection);
			list.Add(V_SplitDetectionReducingLevel);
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
