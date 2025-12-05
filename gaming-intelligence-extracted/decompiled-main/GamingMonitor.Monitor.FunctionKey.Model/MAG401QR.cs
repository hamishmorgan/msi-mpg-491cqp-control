using System.Collections.Generic;

namespace GamingMonitor.Monitor.FunctionKey.Model;

internal class MAG401QR : BaseFunction
{
	public override List<MicroKeyUnit.FuncActive> GetFunctionList(int UARTversion)
	{
		List<MicroKeyUnit.FuncActive> list = new List<MicroKeyUnit.FuncActive>
		{
			MicroKeyUnit.FuncActive.Foreground,
			MicroKeyUnit.FuncActive.Crosshair,
			MicroKeyUnit.FuncActive.SwitchSplitWindow,
			MicroKeyUnit.FuncActive.SplitAction,
			MicroKeyUnit.FuncActive.InputSource
		};
		list.Add(MicroKeyUnit.FuncActive.NightVision);
		list.Add(MicroKeyUnit.FuncActive.PIP);
		list.Add(MicroKeyUnit.FuncActive.PBP);
		if (UARTversion <= 51)
		{
			list.Add(MicroKeyUnit.FuncActive.OptixScope);
		}
		list.Add(MicroKeyUnit.FuncActive.KVM);
		return list;
	}
}
