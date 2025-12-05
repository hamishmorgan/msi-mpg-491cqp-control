using System.Collections.Generic;
using System.ComponentModel;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Profile.Info;

public class PerfessionalSetting : INotifyPropertyChanged
{
	private BaseCmd mode = new BaseCmd
	{
		CmdType = CommandType.Perfessional,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd contrastEnhance = new BaseCmd
	{
		CmdType = CommandType.ContrastEnhance,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd hdcr = new BaseCmd
	{
		CmdType = CommandType.HDCR,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd eyeCare = new BaseCmd
	{
		CmdType = CommandType.EyeCare,
		CmdValue = 0,
		DelayTime = 200
	};

	private BaseCmd imageAntiBlur = new BaseCmd
	{
		CmdType = CommandType.ImageAntiBlur,
		CmdValue = 0,
		DelayTime = 200
	};

	public BaseCmd Mode
	{
		get
		{
			return mode;
		}
		set
		{
			mode = value;
			OnPropertyChanged("Mode");
		}
	}

	public BaseCmd ContrastEnhance
	{
		get
		{
			return contrastEnhance;
		}
		set
		{
			contrastEnhance = value;
			OnPropertyChanged("ContrastEnhance");
		}
	}

	public BaseCmd HDCR
	{
		get
		{
			return hdcr;
		}
		set
		{
			hdcr = value;
			OnPropertyChanged("HDCR");
		}
	}

	public BaseCmd EyeCare
	{
		get
		{
			return eyeCare;
		}
		set
		{
			eyeCare = value;
			OnPropertyChanged("EyeCare");
		}
	}

	public BaseCmd ImageAntiBlur
	{
		get
		{
			return imageAntiBlur;
		}
		set
		{
			imageAntiBlur = value;
			OnPropertyChanged("ImageAntiBlur");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public List<BaseCmd> SetCmds()
	{
		return new List<BaseCmd> { ContrastEnhance, HDCR, EyeCare, ImageAntiBlur };
	}

	public List<BaseCmd> GetCmds(MonitorFactory.ModelType model)
	{
		List<BaseCmd> list = new List<BaseCmd>();
		list.Add(Mode);
		list.Add(ContrastEnhance);
		if ((uint)(model - 126) > 1u)
		{
			list.Add(HDCR);
		}
		list.Add(EyeCare);
		if (model != MonitorFactory.ModelType.MAG321CURV && (uint)(model - 126) > 1u)
		{
			list.Add(ImageAntiBlur);
		}
		return list;
	}

	public List<BaseCmd> AllCmds(MonitorFactory.ModelType model)
	{
		List<BaseCmd> list = new List<BaseCmd>();
		list.Add(Mode);
		list.Add(ContrastEnhance);
		if ((uint)(model - 126) > 1u)
		{
			list.Add(HDCR);
		}
		list.Add(EyeCare);
		if (model != MonitorFactory.ModelType.MAG321CURV && (uint)(model - 126) > 1u)
		{
			list.Add(ImageAntiBlur);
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
