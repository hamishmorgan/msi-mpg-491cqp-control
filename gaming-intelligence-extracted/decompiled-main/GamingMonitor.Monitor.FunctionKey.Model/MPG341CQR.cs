using System.Collections.Generic;

namespace GamingMonitor.Monitor.FunctionKey.Model;

public class MPG341CQR : BaseFunction
{
	public override List<MicroKeyUnit.FuncActive> GetFunctionList(int UARTversion)
	{
		List<MicroKeyUnit.FuncActive> list = new List<MicroKeyUnit.FuncActive>();
		list.AddRange(FunctionList);
		list.Add(MicroKeyUnit.FuncActive.NightVision);
		list.Add(MicroKeyUnit.FuncActive.PIP);
		list.Add(MicroKeyUnit.FuncActive.PBP);
		return list;
	}
}
