using System.Collections.Generic;

namespace GamingMonitor.Monitor.FunctionKey.Model;

public class MPG271QR_QD_OLED : BaseFunction
{
	public override List<MicroKeyUnit.FuncActive> GetFunctionList(int UARTversion)
	{
		return new List<MicroKeyUnit.FuncActive>
		{
			MicroKeyUnit.FuncActive.Foreground,
			MicroKeyUnit.FuncActive.AICrosshair,
			MicroKeyUnit.FuncActive.SwitchSplitWindow,
			MicroKeyUnit.FuncActive.SplitAction,
			MicroKeyUnit.FuncActive.InputSource,
			MicroKeyUnit.FuncActive.PIP,
			MicroKeyUnit.FuncActive.PBP,
			MicroKeyUnit.FuncActive.OptixScope
		};
	}
}
