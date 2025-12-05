using System.Collections.Generic;

namespace GamingMonitor.Interface;

public interface IMicroKey
{
	MicroKeyUnit.FunctionType GetMicroKeyType();

	void onMicroKeyPressed(MicroKeyUnit.FuncActive act, int value);

	void onMultiKeyValueFunctionAct(MicroKeyUnit.FuncActive act, List<int> value);

	List<string> GetKeySubValues(MicroKeyUnit.FuncActive act);
}
