using System.Collections.Generic;

namespace GamingMonitor.Monitor.FunctionKey.Model;

public class MAG271R : BaseFunction
{
	public override List<MicroKeyUnit.FuncActive> GetFunctionList(int UARTversion)
	{
		return new List<MicroKeyUnit.FuncActive> { MicroKeyUnit.FuncActive.Foreground };
	}
}
