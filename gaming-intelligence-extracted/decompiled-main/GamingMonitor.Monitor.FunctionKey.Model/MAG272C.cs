using System.Collections.Generic;

namespace GamingMonitor.Monitor.FunctionKey.Model;

internal class MAG272C : BaseFunction
{
	public override List<MicroKeyUnit.FuncActive> GetFunctionList(int UARTversion)
	{
		List<MicroKeyUnit.FuncActive> list = new List<MicroKeyUnit.FuncActive>();
		list.AddRange(FunctionList);
		list.Add(MicroKeyUnit.FuncActive.NightVision);
		return list;
	}
}
