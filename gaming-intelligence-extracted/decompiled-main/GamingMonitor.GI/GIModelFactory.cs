using System;
using System.Collections.Generic;
using System.Windows;
using MonitorControlLibrary;

namespace GamingMonitor.GI;

internal class GIModelFactory
{
	private const string FunctionName = "_GI";

	private const string FileExtention = ".xaml";

	private static Dictionary<MonitorFactory.ModelType, GISupportFunction> GIModelFunctionList = new Dictionary<MonitorFactory.ModelType, GISupportFunction>
	{
		{
			MonitorFactory.ModelType.MAG324CP,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>> { 
				{
					0,
					new List<CommandType>
					{
						CommandType.SmartCrosshairColor,
						CommandType.KVM
					}
				} }
			}
		},
		{
			MonitorFactory.ModelType.MAG321QR,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>> { 
				{
					0,
					new List<CommandType>
					{
						CommandType.SmartCrosshairColor,
						CommandType.KVM
					}
				} }
			}
		},
		{
			MonitorFactory.ModelType.MAG274CP,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>> { 
				{
					0,
					new List<CommandType>
					{
						CommandType.SmartCrosshairColor,
						CommandType.KVM
					}
				} }
			}
		},
		{
			MonitorFactory.ModelType.MAG281URV,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>> { 
				{
					0,
					new List<CommandType>
					{
						CommandType.SmartCrosshairColor,
						CommandType.KVM
					}
				} }
			}
		},
		{
			MonitorFactory.ModelType.MAG281URF,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>> { 
				{
					0,
					new List<CommandType>
					{
						CommandType.SmartCrosshairColor,
						CommandType.KVM,
						CommandType.OptixScope,
						CommandType.PIPPBPOff,
						CommandType.HDMI2_1
					}
				} }
			}
		},
		{
			MonitorFactory.ModelType.MAG274QRX,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>> { 
				{
					0,
					new List<CommandType>
					{
						CommandType.SmartCrosshairColor,
						CommandType.KVM,
						CommandType.OptixScope,
						CommandType.PIPPBPOff
					}
				} }
			}
		},
		{
			MonitorFactory.ModelType.MPG273CQR,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>> { 
				{
					0,
					new List<CommandType>
					{
						CommandType.SmartCrosshairColor,
						CommandType.AutoBrightnessControl,
						CommandType.KVM,
						CommandType.AmbientRGBLight,
						CommandType.SoundTune,
						CommandType.ECOMode
					}
				} }
			}
		},
		{
			MonitorFactory.ModelType.MPG323CQR,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>> { 
				{
					0,
					new List<CommandType>
					{
						CommandType.SmartCrosshairColor,
						CommandType.AutoBrightnessControl,
						CommandType.KVM,
						CommandType.AmbientRGBLight,
						CommandType.SoundTune,
						CommandType.ECOMode
					}
				} }
			}
		},
		{
			MonitorFactory.ModelType.MPG341QR,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>> { 
				{
					0,
					new List<CommandType>
					{
						CommandType.SmartCrosshairColor,
						CommandType.AutoBrightnessControl,
						CommandType.KVM,
						CommandType.AmbientRGBLight,
						CommandType.SoundTune,
						CommandType.ECOMode,
						CommandType.PIPPBPOff,
						CommandType.OptixScope
					}
				} }
			}
		},
		{
			MonitorFactory.ModelType.MPG321QRF_QD,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>>
				{
					{
						0,
						new List<CommandType>
						{
							CommandType.SmartCrosshairColor,
							CommandType.AutoBrightnessControl,
							CommandType.KVM,
							CommandType.AmbientRGBLight,
							CommandType.SoundTune,
							CommandType.ECOMode,
							CommandType.DPOverClocking,
							CommandType.PIPPBPOff,
							CommandType.OptixScope,
							CommandType.PBPSource1,
							CommandType.PBPSource2
						}
					},
					{
						54,
						new List<CommandType>
						{
							CommandType.SmartCrosshairColor,
							CommandType.AutoBrightnessControl,
							CommandType.KVM,
							CommandType.AmbientRGBLight,
							CommandType.SoundTune,
							CommandType.ECOMode,
							CommandType.DPOverClocking,
							CommandType.PIPPBPOff,
							CommandType.OptixScope,
							CommandType.PBPSource1,
							CommandType.PBPSource2
						}
					}
				}
			}
		},
		{
			MonitorFactory.ModelType.MPG321UR_QD,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>>
				{
					{
						0,
						new List<CommandType>
						{
							CommandType.AutoBrightnessControl,
							CommandType.AmbientRGBLight,
							CommandType.SoundTune,
							CommandType.KVM,
							CommandType.SmartCrosshairColor,
							CommandType.OptixScope,
							CommandType.PIPPBPOff,
							CommandType.PBPSource1,
							CommandType.PBPSource2,
							CommandType.Joystick,
							CommandType.HDMI2_1
						}
					},
					{
						54,
						new List<CommandType>
						{
							CommandType.AutoBrightnessControl,
							CommandType.AmbientRGBLight,
							CommandType.SoundTune,
							CommandType.KVM,
							CommandType.SmartCrosshairColor,
							CommandType.OptixScope,
							CommandType.PIPPBPOff,
							CommandType.PBPSource1,
							CommandType.PBPSource2,
							CommandType.Joystick,
							CommandType.HDMI2_1
						}
					}
				}
			}
		},
		{
			MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>>
				{
					{
						0,
						new List<CommandType>
						{
							CommandType.AutoBrightnessControl,
							CommandType.AmbientRGBLight,
							CommandType.SoundTune,
							CommandType.KVM,
							CommandType.SmartCrosshairColor,
							CommandType.OptixScope,
							CommandType.PIPPBPOff,
							CommandType.PBPSource1,
							CommandType.PBPSource2,
							CommandType.Joystick,
							CommandType.HDMI2_1
						}
					},
					{
						54,
						new List<CommandType>
						{
							CommandType.AutoBrightnessControl,
							CommandType.AmbientRGBLight,
							CommandType.SoundTune,
							CommandType.KVM,
							CommandType.SmartCrosshairColor,
							CommandType.OptixScope,
							CommandType.PIPPBPOff,
							CommandType.PBPSource1,
							CommandType.PBPSource2,
							CommandType.Joystick,
							CommandType.HDMI2_1
						}
					}
				}
			}
		},
		{
			MonitorFactory.ModelType.MPG273CQRX_QD,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>> { 
				{
					0,
					new List<CommandType>
					{
						CommandType.SmartCrosshairColor,
						CommandType.AutoBrightnessControl,
						CommandType.KVM,
						CommandType.AmbientRGBLight,
						CommandType.SoundTune,
						CommandType.ECOMode,
						CommandType.PIPPBPOff,
						CommandType.OptixScope,
						CommandType.PBPSource1,
						CommandType.PBPSource2
					}
				} }
			}
		},
		{
			MonitorFactory.ModelType.MPG273CQR_QD,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>> { 
				{
					0,
					new List<CommandType>
					{
						CommandType.SmartCrosshairColor,
						CommandType.AutoBrightnessControl,
						CommandType.KVM,
						CommandType.AmbientRGBLight,
						CommandType.SoundTune,
						CommandType.ECOMode
					}
				} }
			}
		},
		{
			MonitorFactory.ModelType.MAG273CQR,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>> { 
				{
					0,
					new List<CommandType>
					{
						CommandType.KVM,
						CommandType.ECOMode,
						CommandType.PIPPBPOff,
						CommandType.PBPSource1,
						CommandType.PBPSource2,
						CommandType.DPOverClocking
					}
				} }
			}
		},
		{
			MonitorFactory.ModelType.MAG401QR,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>>
				{
					{
						0,
						new List<CommandType>
						{
							CommandType.KVM,
							CommandType.ECOMode,
							CommandType.PIPPBPOff,
							CommandType.PBPSource1,
							CommandType.PBPSource2,
							CommandType.DPOverClocking,
							CommandType.OptixScope
						}
					},
					{
						52,
						new List<CommandType>
						{
							CommandType.KVM,
							CommandType.ECOMode,
							CommandType.PIPPBPOff,
							CommandType.PBPSource1,
							CommandType.PBPSource2,
							CommandType.DPOverClocking
						}
					}
				}
			}
		},
		{
			MonitorFactory.ModelType.MAG321QR_QD,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>> { 
				{
					0,
					new List<CommandType>
					{
						CommandType.SmartCrosshairColor,
						CommandType.KVM,
						CommandType.DPOverClocking,
						CommandType.ECOMode
					}
				} }
			}
		},
		{
			MonitorFactory.ModelType.MEG342C_QD_OLED,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>>
				{
					{
						0,
						new List<CommandType>
						{
							CommandType.AutoBrightnessControl,
							CommandType.AmbientRGBLight,
							CommandType.SoundTune,
							CommandType.KVM,
							CommandType.SmartCrosshairColor,
							CommandType.OptixScope,
							CommandType.PIPPBPOff,
							CommandType.PBPSource1,
							CommandType.PBPSource2,
							CommandType.HDMI2_1,
							CommandType.TypeCPDCharge,
							CommandType.DisplayHDR
						}
					},
					{
						59,
						new List<CommandType>
						{
							CommandType.AutoBrightnessControl,
							CommandType.AmbientRGBLight,
							CommandType.SoundTune,
							CommandType.KVM,
							CommandType.SmartCrosshairColor,
							CommandType.OptixScope,
							CommandType.PIPPBPOff,
							CommandType.PBPSource1,
							CommandType.PBPSource2,
							CommandType.HDMI2_1,
							CommandType.TypeCPDCharge,
							CommandType.DisplayHDR,
							CommandType.ProtectNotice
						}
					}
				}
			}
		},
		{
			MonitorFactory.ModelType.MAG325CQRF_QD,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>> { 
				{
					0,
					new List<CommandType>
					{
						CommandType.SmartCrosshairColor,
						CommandType.KVM,
						CommandType.DPOverClocking,
						CommandType.ECOMode,
						CommandType.TypeCPDCharge
					}
				} }
			}
		},
		{
			MonitorFactory.ModelType.MAG275CQRF_QD,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>> { 
				{
					0,
					new List<CommandType>
					{
						CommandType.SmartCrosshairColor,
						CommandType.KVM,
						CommandType.DPOverClocking,
						CommandType.ECOMode,
						CommandType.TypeCPDCharge
					}
				} }
			}
		},
		{
			MonitorFactory.ModelType.MAG274UPF,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>> { 
				{
					0,
					new List<CommandType>
					{
						CommandType.KVM,
						CommandType.SmartCrosshairColor,
						CommandType.OptixScope,
						CommandType.PIPPBPOff,
						CommandType.PBPSource1,
						CommandType.PBPSource2,
						CommandType.HDMI2_1,
						CommandType.ECOMode,
						CommandType.TypeCPDCharge
					}
				} }
			}
		},
		{
			MonitorFactory.ModelType.MAG325CQRXF,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>> { 
				{
					0,
					new List<CommandType>
					{
						CommandType.KVM,
						CommandType.SmartCrosshairColor,
						CommandType.OptixScope,
						CommandType.PIPPBPOff,
						CommandType.PBPSource1,
						CommandType.PBPSource2,
						CommandType.ECOMode,
						CommandType.TypeCPDCharge
					}
				} }
			}
		},
		{
			MonitorFactory.ModelType.MAG275CQRXF,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>> { 
				{
					0,
					new List<CommandType>
					{
						CommandType.KVM,
						CommandType.SmartCrosshairColor,
						CommandType.OptixScope,
						CommandType.PIPPBPOff,
						CommandType.PBPSource1,
						CommandType.PBPSource2,
						CommandType.ECOMode,
						CommandType.TypeCPDCharge
					}
				} }
			}
		},
		{
			MonitorFactory.ModelType.MAG323UPF,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>> { 
				{
					0,
					new List<CommandType>
					{
						CommandType.KVM,
						CommandType.SmartCrosshairColor,
						CommandType.OptixScope,
						CommandType.PIPPBPOff,
						CommandType.PBPSource1,
						CommandType.PBPSource2,
						CommandType.HDMI2_1,
						CommandType.ECOMode,
						CommandType.TypeCPDCharge
					}
				} }
			}
		},
		{
			MonitorFactory.ModelType.MAG274QRF_QD_E2,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>> { 
				{
					0,
					new List<CommandType>
					{
						CommandType.KVM,
						CommandType.PIPPBPOff,
						CommandType.PBPSource1,
						CommandType.PBPSource2,
						CommandType.ECOMode,
						CommandType.TypeCPDCharge
					}
				} }
			}
		},
		{
			MonitorFactory.ModelType.MAG341CQP_QD_OLED,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>> { 
				{
					0,
					new List<CommandType>
					{
						CommandType.KVM,
						CommandType.SmartCrosshairColor,
						CommandType.OptixScope,
						CommandType.PIPPBPOff,
						CommandType.PBPSource1,
						CommandType.PBPSource2,
						CommandType.HDMI2_1,
						CommandType.TypeCPDCharge,
						CommandType.DisplayHDR
					}
				} }
			}
		},
		{
			MonitorFactory.ModelType.MPG491CQP_QD_OLED,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>> { 
				{
					0,
					new List<CommandType>
					{
						CommandType.KVM,
						CommandType.SmartCrosshairColor,
						CommandType.OptixScope,
						CommandType.PIPPBPOff,
						CommandType.PBPSource1,
						CommandType.PBPSource2,
						CommandType.HDMI2_1,
						CommandType.TypeCPDCharge,
						CommandType.DisplayHDR,
						CommandType.ProtectNotice
					}
				} }
			}
		},
		{
			MonitorFactory.ModelType.MAG322UPF,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>> { 
				{
					0,
					new List<CommandType>
					{
						CommandType.KVM,
						CommandType.SmartCrosshairColor,
						CommandType.OptixScope,
						CommandType.PIPPBPOff,
						CommandType.PBPSource1,
						CommandType.PBPSource2,
						CommandType.HDMI2_1,
						CommandType.ECOMode,
						CommandType.TypeCPDCharge
					}
				} }
			}
		},
		{
			MonitorFactory.ModelType.MPG274URF_QD,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>> { 
				{
					0,
					new List<CommandType>
					{
						CommandType.KVM,
						CommandType.PIPPBPOff,
						CommandType.PBPSource1,
						CommandType.PBPSource2,
						CommandType.ECOMode,
						CommandType.TypeCPDCharge,
						CommandType.OptixScope,
						CommandType.SmartCrosshairColor
					}
				} }
			}
		},
		{
			MonitorFactory.ModelType.MPG271QRX_QD_OLED,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>>
				{
					{
						0,
						new List<CommandType>
						{
							CommandType.KVM,
							CommandType.SmartCrosshairColor,
							CommandType.OptixScope,
							CommandType.PIPPBPOff,
							CommandType.PBPSource1,
							CommandType.PBPSource2,
							CommandType.TypeCPDCharge,
							CommandType.DisplayHDR,
							CommandType.ProtectNotice
						}
					},
					{
						21,
						new List<CommandType>
						{
							CommandType.KVM,
							CommandType.SmartCrosshairColor,
							CommandType.OptixScope,
							CommandType.PIPPBPOff,
							CommandType.PBPSource1,
							CommandType.PBPSource2,
							CommandType.TypeCPDCharge,
							CommandType.DisplayHDR,
							CommandType.ProtectNotice,
							CommandType.HDMI2_1
						}
					}
				}
			}
		},
		{
			MonitorFactory.ModelType.MPG321URX_QD_OLED,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>> { 
				{
					0,
					new List<CommandType>
					{
						CommandType.KVM,
						CommandType.SmartCrosshairColor,
						CommandType.OptixScope,
						CommandType.PIPPBPOff,
						CommandType.PBPSource1,
						CommandType.PBPSource2,
						CommandType.TypeCPDCharge,
						CommandType.DisplayHDR,
						CommandType.ProtectNotice
					}
				} }
			}
		},
		{
			MonitorFactory.ModelType.MAG274QRF_QD_E2_MH,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>> { 
				{
					0,
					new List<CommandType>
					{
						CommandType.KVM,
						CommandType.PIPPBPOff,
						CommandType.PBPSource1,
						CommandType.PBPSource2,
						CommandType.ECOMode,
						CommandType.TypeCPDCharge
					}
				} }
			}
		},
		{
			MonitorFactory.ModelType.MPG341CQPX_QD_OLED,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>> { 
				{
					0,
					new List<CommandType>
					{
						CommandType.KVM,
						CommandType.SmartCrosshairColor,
						CommandType.OptixScope,
						CommandType.PIPPBPOff,
						CommandType.PBPSource1,
						CommandType.PBPSource2,
						CommandType.TypeCPDCharge,
						CommandType.DisplayHDR,
						CommandType.ProtectNotice
					}
				} }
			}
		},
		{
			MonitorFactory.ModelType.MPG275CQRXF,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>> { 
				{
					0,
					new List<CommandType>
					{
						CommandType.KVM,
						CommandType.PIPPBPOff,
						CommandType.PBPSource1,
						CommandType.PBPSource2,
						CommandType.ECOMode,
						CommandType.TypeCPDCharge,
						CommandType.OptixScope,
						CommandType.SmartCrosshairColor
					}
				} }
			}
		},
		{
			MonitorFactory.ModelType.MAG275CQRF_QD_E2,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>> { 
				{
					0,
					new List<CommandType>
					{
						CommandType.KVM,
						CommandType.PIPPBPOff,
						CommandType.PBPSource1,
						CommandType.PBPSource2,
						CommandType.ECOMode,
						CommandType.TypeCPDCharge,
						CommandType.SmartCrosshairColor
					}
				} }
			}
		},
		{
			MonitorFactory.ModelType.MPG345CQR_QD,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>> { 
				{
					0,
					new List<CommandType>
					{
						CommandType.KVM,
						CommandType.PIPPBPOff,
						CommandType.PBPSource1,
						CommandType.PBPSource2,
						CommandType.ECOMode,
						CommandType.TypeCPDCharge,
						CommandType.OptixScope,
						CommandType.SmartCrosshairColor
					}
				} }
			}
		},
		{
			MonitorFactory.ModelType.MAG325CQRF_QD_E2,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>> { 
				{
					0,
					new List<CommandType>
					{
						CommandType.KVM,
						CommandType.PIPPBPOff,
						CommandType.PBPSource1,
						CommandType.PBPSource2,
						CommandType.ECOMode,
						CommandType.TypeCPDCharge,
						CommandType.SmartCrosshairColor
					}
				} }
			}
		},
		{
			MonitorFactory.ModelType.MPG325CQRXF,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>> { 
				{
					0,
					new List<CommandType>
					{
						CommandType.KVM,
						CommandType.PIPPBPOff,
						CommandType.PBPSource1,
						CommandType.PBPSource2,
						CommandType.ECOMode,
						CommandType.TypeCPDCharge,
						CommandType.OptixScope,
						CommandType.SmartCrosshairColor
					}
				} }
			}
		},
		{
			MonitorFactory.ModelType.MPG321CURX_QD_OLED,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>> { 
				{
					0,
					new List<CommandType>
					{
						CommandType.KVM,
						CommandType.SmartCrosshairColor,
						CommandType.OptixScope,
						CommandType.PIPPBPOff,
						CommandType.PBPSource1,
						CommandType.PBPSource2,
						CommandType.TypeCPDCharge,
						CommandType.DisplayHDR,
						CommandType.ProtectNotice
					}
				} }
			}
		},
		{
			MonitorFactory.ModelType.MPG491CQPX_QD_OLED,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>> { 
				{
					0,
					new List<CommandType>
					{
						CommandType.KVM,
						CommandType.SmartCrosshairColor,
						CommandType.OptixScope,
						CommandType.PIPPBPOff,
						CommandType.PBPSource1,
						CommandType.PBPSource2,
						CommandType.HDMI2_1,
						CommandType.TypeCPDCharge,
						CommandType.DisplayHDR,
						CommandType.ProtectNotice
					}
				} }
			}
		},
		{
			MonitorFactory.ModelType.MPG321URXW_QD_OLED,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>> { 
				{
					0,
					new List<CommandType>
					{
						CommandType.KVM,
						CommandType.SmartCrosshairColor,
						CommandType.OptixScope,
						CommandType.PIPPBPOff,
						CommandType.PBPSource1,
						CommandType.PBPSource2,
						CommandType.TypeCPDCharge,
						CommandType.DisplayHDR,
						CommandType.ProtectNotice
					}
				} }
			}
		},
		{
			MonitorFactory.ModelType.MPG322URX_QD_OLED,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>> { 
				{
					0,
					new List<CommandType>
					{
						CommandType.KVM,
						CommandType.SmartCrosshairColor,
						CommandType.OptixScope,
						CommandType.PIPPBPOff,
						CommandType.PBPSource1,
						CommandType.PBPSource2,
						CommandType.TypeCPDCharge,
						CommandType.DisplayHDR,
						CommandType.ProtectNotice
					}
				} }
			}
		},
		{
			MonitorFactory.ModelType.MPG272URX_QD_OLED,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>> { 
				{
					0,
					new List<CommandType>
					{
						CommandType.KVM,
						CommandType.SmartCrosshairColor,
						CommandType.OptixScope,
						CommandType.PIPPBPOff,
						CommandType.PBPSource1,
						CommandType.PBPSource2,
						CommandType.TypeCPDCharge,
						CommandType.DisplayHDR,
						CommandType.ProtectNotice
					}
				} }
			}
		},
		{
			MonitorFactory.ModelType.MAG272URDFE16,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>> { 
				{
					0,
					new List<CommandType>
					{
						CommandType.SmartCrosshairColor,
						CommandType.OptixScope,
						CommandType.PIPPBPOff,
						CommandType.PBPSource1,
						CommandType.PBPSource2
					}
				} }
			}
		},
		{
			MonitorFactory.ModelType.MAG322URDFE16,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>> { 
				{
					0,
					new List<CommandType>
					{
						CommandType.SmartCrosshairColor,
						CommandType.OptixScope,
						CommandType.PIPPBPOff,
						CommandType.PBPSource1,
						CommandType.PBPSource2
					}
				} }
			}
		},
		{
			MonitorFactory.ModelType.MPG274URDFWE16M,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>> { 
				{
					0,
					new List<CommandType>
					{
						CommandType.KVM,
						CommandType.SmartCrosshairColor,
						CommandType.OptixScope,
						CommandType.PIPPBPOff,
						CommandType.PBPSource1,
						CommandType.PBPSource2,
						CommandType.TypeCPDCharge,
						CommandType.DisplayHDR
					}
				} }
			}
		},
		{
			MonitorFactory.ModelType.MPG346CQRFX24,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>> { 
				{
					0,
					new List<CommandType>
					{
						CommandType.KVM,
						CommandType.SmartCrosshairColor,
						CommandType.OptixScope,
						CommandType.PIPPBPOff,
						CommandType.PBPSource1,
						CommandType.PBPSource2,
						CommandType.TypeCPDCharge,
						CommandType.HDMI2_1
					}
				} }
			}
		},
		{
			MonitorFactory.ModelType.MPG242RX60N,
			new GISupportFunction
			{
				FunctionDictionary = new Dictionary<int, List<CommandType>> { 
				{
					0,
					new List<CommandType>
					{
						CommandType.KVM,
						CommandType.SmartCrosshairColor,
						CommandType.OptixScope,
						CommandType.PIPPBPOff,
						CommandType.PBPSource1,
						CommandType.PBPSource2,
						CommandType.TypeCPDCharge
					}
				} }
			}
		}
	};

	public static bool CheckGISupported(MonitorFactory.ModelType model)
	{
		if (GIModelFunctionList.ContainsKey(model))
		{
			return true;
		}
		return false;
	}

	public static List<CommandType> GetFunctionList(MonitorFactory.ModelType model, int UARTVersion)
	{
		if (!GIModelFunctionList.ContainsKey(model))
		{
			return null;
		}
		List<CommandType> result = null;
		foreach (KeyValuePair<int, List<CommandType>> item in GIModelFunctionList[model].FunctionDictionary)
		{
			if (item.Key <= UARTVersion)
			{
				result = item.Value;
			}
		}
		return result;
	}

	public static bool CheckSupportJoystick(MonitorFactory.ModelType model, int UARTVersion)
	{
		List<CommandType> functionList = GetFunctionList(model, UARTVersion);
		if (functionList != null && functionList.Contains(CommandType.Joystick))
		{
			return true;
		}
		return false;
	}

	public static bool CheckFunctionSupport(MonitorFactory.ModelType model, int UARTVersion, CommandType CMD)
	{
		List<CommandType> functionList = GetFunctionList(model, UARTVersion);
		if (functionList != null && functionList.Contains(CMD))
		{
			return true;
		}
		return false;
	}

	public static ResourceDictionary GetDictionary(string path, string fileName, MonitorFactory.ModelType model)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ResourceDictionary val = new ResourceDictionary();
		if (CheckGISupported(model))
		{
			val.Source = new Uri(path + fileName + "_GI.xaml", UriKind.Relative);
		}
		else
		{
			val.Source = new Uri(path + fileName + ".xaml", UriKind.Relative);
		}
		return val;
	}
}
