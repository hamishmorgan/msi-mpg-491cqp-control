using System.Collections.Generic;

namespace GamingMonitor.Monitor.FunctionKey.Model;

public class BaseFunction
{
	protected List<MicroKeyUnit.FuncActive> FunctionList = new List<MicroKeyUnit.FuncActive>
	{
		MicroKeyUnit.FuncActive.Foreground,
		MicroKeyUnit.FuncActive.Crosshair,
		MicroKeyUnit.FuncActive.SwitchSplitWindow,
		MicroKeyUnit.FuncActive.SplitAction,
		MicroKeyUnit.FuncActive.InputSource
	};

	public virtual List<MicroKeyUnit.FuncActive> GetFunctionList(int UARTversion)
	{
		return FunctionList;
	}
}
