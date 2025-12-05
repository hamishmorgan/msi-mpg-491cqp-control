using System.Windows.Controls;
using GamingMonitor.Features.Joystick.Control;
using GamingMonitor.Features.OneKey.Control;
using GamingMonitor.Features.ScenarioActions.Control;
using GamingMonitor.Features.Setting.Control;
using GamingMonitor.Features.SplitWindow.Control;

namespace GamingMonitor.Features;

public class CtrlFactory
{
	public enum CtrlType
	{
		SplitWindow,
		Setting,
		SplitWindowAction,
		OneKey,
		Joystick
	}

	public static UserControl newInstance(CtrlType type)
	{
		return (UserControl)(type switch
		{
			CtrlType.SplitWindow => new CtrlSplitWindow(), 
			CtrlType.Setting => new CtrlSetting(), 
			CtrlType.SplitWindowAction => new CtrlScenarioAction(), 
			CtrlType.OneKey => new CtrlOneKey(), 
			CtrlType.Joystick => new CtrlJoystick(), 
			_ => null, 
		});
	}
}
