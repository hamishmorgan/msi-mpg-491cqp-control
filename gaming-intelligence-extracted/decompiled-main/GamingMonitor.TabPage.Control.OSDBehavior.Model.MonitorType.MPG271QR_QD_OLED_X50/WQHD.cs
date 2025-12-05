using System.Collections.Generic;
using GamingMonitor.Interface;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Control.OSDBehavior.Model.MonitorType.MPG271QR_QD_OLED_X50;

public class WQHD : IBehavior
{
	private List<BehaviorInfo> RefreshRate_behavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.RefreshRateHz, CommandType.ImageAntiBlur, _isKeyCmd: false)
	};

	private List<BehaviorInfo> ImageAntiBlur_behavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.ImageAntiBlur, CommandType.AdaptiveSync, _isKeyCmd: false)
	};

	private List<BehaviorInfo> FreeSyncbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.AdaptiveSync, CommandType.ImageAntiBlur, _isKeyCmd: false),
		new BehaviorInfo(CommandType.AdaptiveSync, CommandType.PIPSwitch, _isKeyCmd: false),
		new BehaviorInfo(CommandType.AdaptiveSync, CommandType.PBPSwitch, _isKeyCmd: false),
		new BehaviorInfo(CommandType.AdaptiveSync, CommandType.OptixScope, _isKeyCmd: false),
		new BehaviorInfo(CommandType.AdaptiveSync, CommandType.ScreenSize, _isKeyCmd: false)
	};

	private List<BehaviorInfo> OptixScopebehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.OptixScope, CommandType.AdaptiveSync, _isKeyCmd: false),
		new BehaviorInfo(CommandType.AdaptiveSync, CommandType.PIPSwitch, _isKeyCmd: false),
		new BehaviorInfo(CommandType.AdaptiveSync, CommandType.PBPSwitch, _isKeyCmd: false)
	};

	private List<BehaviorInfo> PIPbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.AdaptiveSync, _isKeyCmd: false),
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.ScreenSize, _isKeyCmd: false),
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.OptixScope, _isKeyCmd: false),
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.HDMICEC, _isKeyCmd: false),
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.HDMI2_1, _isKeyCmd: false),
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.DSC, _isKeyCmd: false)
	};

	private List<BehaviorInfo> PBPbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.AdaptiveSync, _isKeyCmd: false),
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.ScreenSize, _isKeyCmd: false),
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.OptixScope, _isKeyCmd: false),
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.HDMICEC, _isKeyCmd: false),
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.HDMI2_1, _isKeyCmd: false),
		new BehaviorInfo(CommandType.PIPPBPOff, CommandType.DSC, _isKeyCmd: false)
	};

	private List<BehaviorInfo> PanelResolution_1behavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.PanelResolutionType, CommandType.ScreenSize, _isKeyCmd: false)
	};

	private List<BehaviorInfo> DSCbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.DSC, CommandType.ScreenSize, _isKeyCmd: false),
		new BehaviorInfo(CommandType.DSC, CommandType.PIPSwitch, _isKeyCmd: false),
		new BehaviorInfo(CommandType.DSC, CommandType.PBPSwitch, _isKeyCmd: false)
	};

	private List<BehaviorInfo> AI_LightSensorbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.AILightSensor, CommandType.Contrast, _isKeyCmd: false),
		new BehaviorInfo(CommandType.AILightSensor, CommandType.ColorTemperature, _isKeyCmd: false),
		new BehaviorInfo(CommandType.AILightSensor, CommandType.EyeCare, _isKeyCmd: false),
		new BehaviorInfo(CommandType.AILightSensor, CommandType.CurMode, _isKeyCmd: false)
	};

	private List<BehaviorInfo> AI_Brightnessbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.AIBrightness, CommandType.AICareSensorAdaptiveDim, _isKeyCmd: false),
		new BehaviorInfo(CommandType.AIBrightness, CommandType.Brightness, _isKeyCmd: false)
	};

	private List<BehaviorInfo> AICareSensorAdaptiveDimbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.AICareSensorAdaptiveDim, CommandType.AIBrightness, _isKeyCmd: false)
	};

	private List<BehaviorInfo> Modebehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.CurMode, CommandType.Saturation, _isKeyCmd: false),
		new BehaviorInfo(CommandType.CurMode, CommandType.SixAxisColorR, _isKeyCmd: false),
		new BehaviorInfo(CommandType.CurMode, CommandType.AILightSensor, _isKeyCmd: false),
		new BehaviorInfo(CommandType.CurMode, CommandType.AIBrightness, _isKeyCmd: false),
		new BehaviorInfo(CommandType.CurMode, CommandType.ColorTemperature, _isKeyCmd: false),
		new BehaviorInfo(CommandType.CurMode, CommandType.Contrast, _isKeyCmd: false)
	};

	private List<BehaviorInfo> HDRbehavior = new List<BehaviorInfo>
	{
		new BehaviorInfo(CommandType.HDR, CommandType.AI_Vision, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.EyeCare, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.Brightness, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.Contrast, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.ColorTemperature, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.OptixScope, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.PIPSwitch, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.PBPSwitch, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.AILightSensor, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.AIBrightness, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.AICareSensorAdaptiveDim, _isKeyCmd: false),
		new BehaviorInfo(CommandType.HDR, CommandType.CurMode, _isKeyCmd: false)
	};

	public List<BehaviorInfo> GetBehavior(CommandType cmd)
	{
		return cmd switch
		{
			CommandType.ImageAntiBlur => ImageAntiBlur_behavior, 
			CommandType.AdaptiveSync => FreeSyncbehavior, 
			CommandType.OptixScope => OptixScopebehavior, 
			CommandType.PIPSwitch => PIPbehavior, 
			CommandType.PBPSwitch => PBPbehavior, 
			CommandType.DSC => DSCbehavior, 
			CommandType.CurMode => Modebehavior, 
			CommandType.AILightSensor => AI_LightSensorbehavior, 
			CommandType.AIBrightness => AI_Brightnessbehavior, 
			CommandType.AICareSensorAdaptiveDim => AICareSensorAdaptiveDimbehavior, 
			CommandType.HDR => HDRbehavior, 
			_ => null, 
		};
	}
}
