using System.Collections.Generic;
using GamingMonitor.TabPage.Profile.Info;

namespace GamingMonitor;

public class CMDs
{
	private List<BaseCmd> cmd = new List<BaseCmd>();

	private object lockObj = new object();

	public void SetCMDs(List<BaseCmd> _cmd)
	{
		lock (lockObj)
		{
			cmd = _cmd;
		}
	}

	public void SetCMDs(BaseCmd _cmd)
	{
		lock (lockObj)
		{
			cmd.Clear();
			cmd.Add(_cmd);
		}
	}

	public List<BaseCmd> GetCMDs()
	{
		return cmd;
	}
}
