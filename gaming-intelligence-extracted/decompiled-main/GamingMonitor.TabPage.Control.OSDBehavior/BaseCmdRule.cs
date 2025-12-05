using GamingMonitor.TabPage.Profile.Info;

namespace GamingMonitor.TabPage.Control.OSDBehavior;

public class BaseCmdRule
{
	private BaseCmd cmdStatus;

	private bool valueChanged;

	public BaseCmd CmdStatus => cmdStatus;

	public bool ValueChanged => valueChanged;

	public BaseCmdRule(BaseCmd _cmdStatus, bool _valueChanged)
	{
		cmdStatus = _cmdStatus;
		valueChanged = _valueChanged;
	}
}
