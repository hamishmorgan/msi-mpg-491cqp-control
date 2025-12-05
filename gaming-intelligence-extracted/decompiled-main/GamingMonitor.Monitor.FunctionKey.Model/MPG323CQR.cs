using System.Collections.Generic;

namespace GamingMonitor.Monitor.FunctionKey.Model;

internal class MPG323CQR : BaseFunction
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
			MicroKeyUnit.FuncActive.SoundTune,
			MicroKeyUnit.FuncActive.AmbientRGBLight,
			MicroKeyUnit.FuncActive.AutoBrightnessControl,
			MicroKeyUnit.FuncActive.KVM
		};
	}
}
