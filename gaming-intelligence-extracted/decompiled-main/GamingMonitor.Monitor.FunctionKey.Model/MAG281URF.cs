using System.Collections.Generic;

namespace GamingMonitor.Monitor.FunctionKey.Model;

internal class MAG281URF : BaseFunction
{
	public override List<MicroKeyUnit.FuncActive> GetFunctionList(int UARTversion)
	{
		return new List<MicroKeyUnit.FuncActive>
		{
			MicroKeyUnit.FuncActive.Foreground,
			MicroKeyUnit.FuncActive.SmartCrosshair,
			MicroKeyUnit.FuncActive.SwitchSplitWindow,
			MicroKeyUnit.FuncActive.SplitAction,
			MicroKeyUnit.FuncActive.InputSource,
			MicroKeyUnit.FuncActive.NightVision,
			MicroKeyUnit.FuncActive.PIP,
			MicroKeyUnit.FuncActive.PBP,
			MicroKeyUnit.FuncActive.OptixScope,
			MicroKeyUnit.FuncActive.KVM
		};
	}
}
