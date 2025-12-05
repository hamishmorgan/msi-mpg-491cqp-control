using System.Collections.Generic;
using JoystickLibrary.Helper;

namespace GamingMonitor.Features.Joystick.Info;

internal class JoystickFileInfo
{
	public MacrokeyInfo.MacrokeyType Type;

	public List<int> ButtonSets;

	public bool IsSelected;
}
