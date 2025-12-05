using System.Collections.Generic;
using System.Windows.Controls;
using GamingMonitor.MutilLanguage;
using GamingMonitor.TabPage.Control;
using GamingMonitor.TabPage.Profile;
using GamingMonitor.TabPage.Profile.ModeType;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage;

public class PageFactory
{
	public enum PageType
	{
		Standard,
		Custom
	}

	public enum ModeType
	{
		User,
		FPS,
		Racing,
		RTS,
		RPG,
		Reader,
		Cinema,
		Designer,
		HDR,
		AdobeRGB,
		DisplayP3,
		ECO,
		Calibration1,
		Calibration2,
		Calibration3,
		PremiumColor,
		BlackWhite
	}

	private static string Version = ProfileEditor.Version;

	public static List<ModeInfo> GetModeList(MonitorFactory.ModelType model, int UARTVersion)
	{
		switch (model)
		{
		case MonitorFactory.ModelType.MPG271QR_QD_OLED_X50:
			return new List<ModeInfo>
			{
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Eco), ModeType.ECO),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.User), ModeType.User),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.PremiumColor), ModeType.PremiumColor),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.FPS), ModeType.FPS),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Racing), ModeType.Racing),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RTS), ModeType.RTS),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RPG), ModeType.RPG),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RPG), ModeType.BlackWhite),
				new ModeInfo("sRGB", ModeType.HDR),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.AdobeRGB), ModeType.AdobeRGB),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.DisplayP3), ModeType.DisplayP3)
			};
		case MonitorFactory.ModelType.MPG274URDFWE16M:
			return new List<ModeInfo>
			{
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.PremiumColor), ModeType.PremiumColor),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.User), ModeType.User),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.FPS), ModeType.FPS),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Racing), ModeType.Racing),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RTS), ModeType.RTS),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RPG), ModeType.RPG),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Antiblue), ModeType.Reader),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Movie), ModeType.Cinema),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Office), ModeType.Designer),
				new ModeInfo("sRGB", ModeType.HDR),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.AdobeRGB), ModeType.AdobeRGB),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.DisplayP3), ModeType.DisplayP3),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Eco), ModeType.ECO)
			};
		case MonitorFactory.ModelType.MAG322URDFE16:
			return new List<ModeInfo>
			{
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.User), ModeType.User),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.FPS), ModeType.FPS),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Racing), ModeType.Racing),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RTS), ModeType.RTS),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RPG), ModeType.RPG),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Antiblue), ModeType.Reader),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Movie), ModeType.Cinema),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Office), ModeType.Designer),
				new ModeInfo("sRGB", ModeType.HDR),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.DisplayP3), ModeType.DisplayP3)
			};
		case MonitorFactory.ModelType.MAG272URDFE16:
			if (UARTVersion >= 21)
			{
				return new List<ModeInfo>
				{
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.User), ModeType.User),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.FPS), ModeType.FPS),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Racing), ModeType.Racing),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RTS), ModeType.RTS),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RPG), ModeType.RPG),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Antiblue), ModeType.Reader),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Movie), ModeType.Cinema),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Office), ModeType.Designer),
					new ModeInfo("sRGB", ModeType.HDR)
				};
			}
			return new List<ModeInfo>
			{
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.User), ModeType.User),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.FPS), ModeType.FPS),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Racing), ModeType.Racing),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RTS), ModeType.RTS),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RPG), ModeType.RPG),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Antiblue), ModeType.Reader),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Movie), ModeType.Cinema),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Office), ModeType.Designer),
				new ModeInfo("sRGB", ModeType.HDR),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Eco), ModeType.ECO)
			};
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.MPG341QR:
		case MonitorFactory.ModelType.MAG321QR:
		case MonitorFactory.ModelType.MAG245R2:
		case MonitorFactory.ModelType.MAG275R2:
		case MonitorFactory.ModelType.MAG274CP:
		case MonitorFactory.ModelType.MAG281URV:
		case MonitorFactory.ModelType.MAG401QR:
		case MonitorFactory.ModelType.MAG275CQRXF:
		case MonitorFactory.ModelType.MAG325CQRXF:
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG274UPF:
		case MonitorFactory.ModelType.MAG322UPF:
		case MonitorFactory.ModelType.MPG275CQRXF:
		case MonitorFactory.ModelType.MPG325CQRXF:
		case MonitorFactory.ModelType.MPG345CQR_QD:
			return new List<ModeInfo>
			{
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.User), ModeType.User),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.FPS), ModeType.FPS),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Racing), ModeType.Racing),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RTS), ModeType.RTS),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RPG), ModeType.RPG),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Antiblue), ModeType.Reader),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Movie), ModeType.Cinema),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Office), ModeType.Designer),
				new ModeInfo("sRGB", ModeType.HDR),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Eco), ModeType.ECO)
			};
		case MonitorFactory.ModelType.MPG343CQR:
			if (UARTVersion >= 51)
			{
				return new List<ModeInfo>
				{
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.User), ModeType.User),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.FPS), ModeType.FPS),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Racing), ModeType.Racing),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RTS), ModeType.RTS),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RPG), ModeType.RPG),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Antiblue), ModeType.Reader),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Movie), ModeType.Cinema),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Office), ModeType.Designer),
					new ModeInfo("sRGB", ModeType.HDR),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Eco), ModeType.ECO)
				};
			}
			return new List<ModeInfo>
			{
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.User), ModeType.User),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.FPS), ModeType.FPS),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Racing), ModeType.Racing),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RTS), ModeType.RTS),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RPG), ModeType.RPG),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Antiblue), ModeType.Reader),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Movie), ModeType.Cinema),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Office), ModeType.Designer),
				new ModeInfo("sRGB", ModeType.HDR)
			};
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
			if (UARTVersion >= 56)
			{
				return new List<ModeInfo>
				{
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.PremiumColor), ModeType.PremiumColor),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.User), ModeType.User),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.FPS), ModeType.FPS),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Racing), ModeType.Racing),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RTS), ModeType.RTS),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RPG), ModeType.RPG),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Antiblue), ModeType.Reader),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Movie), ModeType.Cinema),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Office), ModeType.Designer),
					new ModeInfo("sRGB", ModeType.HDR),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.AdobeRGB), ModeType.AdobeRGB),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.DisplayP3), ModeType.DisplayP3),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Eco), ModeType.ECO),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Calibration1), ModeType.Calibration1),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Calibration2), ModeType.Calibration2),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Calibration3), ModeType.Calibration3)
				};
			}
			return new List<ModeInfo>
			{
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.User), ModeType.User),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.FPS), ModeType.FPS),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Racing), ModeType.Racing),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RTS), ModeType.RTS),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RPG), ModeType.RPG),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Antiblue), ModeType.Reader),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Movie), ModeType.Cinema),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Office), ModeType.Designer),
				new ModeInfo("sRGB", ModeType.HDR),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.AdobeRGB), ModeType.AdobeRGB),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.DisplayP3), ModeType.DisplayP3),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Eco), ModeType.ECO)
			};
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG273CQR_QD:
		case MonitorFactory.ModelType.MAG321QR_QD:
			if (UARTVersion >= 56)
			{
				return new List<ModeInfo>
				{
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.PremiumColor), ModeType.PremiumColor),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.User), ModeType.User),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.FPS), ModeType.FPS),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Racing), ModeType.Racing),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RTS), ModeType.RTS),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RPG), ModeType.RPG),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Antiblue), ModeType.Reader),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Movie), ModeType.Cinema),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Office), ModeType.Designer),
					new ModeInfo("sRGB", ModeType.HDR),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.AdobeRGB), ModeType.AdobeRGB),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.DisplayP3), ModeType.DisplayP3),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Eco), ModeType.ECO),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Calibration1), ModeType.Calibration1),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Calibration2), ModeType.Calibration2),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Calibration3), ModeType.Calibration3)
				};
			}
			return new List<ModeInfo>
			{
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.User), ModeType.User),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.FPS), ModeType.FPS),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Racing), ModeType.Racing),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RTS), ModeType.RTS),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RPG), ModeType.RPG),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Antiblue), ModeType.Reader),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Movie), ModeType.Cinema),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Office), ModeType.Designer),
				new ModeInfo("sRGB", ModeType.HDR),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.AdobeRGB), ModeType.AdobeRGB),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.DisplayP3), ModeType.DisplayP3),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Eco), ModeType.ECO),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Calibration1), ModeType.Calibration1),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Calibration2), ModeType.Calibration2),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Calibration3), ModeType.Calibration3)
			};
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
		case MonitorFactory.ModelType.MAG325CQRF_QD:
		case MonitorFactory.ModelType.MAG275CQRF_QD:
		case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
		case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
		case MonitorFactory.ModelType.MPG274URF_QD:
		case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URX_QD_OLED:
		case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
		case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
		case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
		case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
		case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
		case MonitorFactory.ModelType.MPG322URX_QD_OLED:
		case MonitorFactory.ModelType.MPG272URX_QD_OLED:
		case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
			return new List<ModeInfo>
			{
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.PremiumColor), ModeType.PremiumColor),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.User), ModeType.User),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.FPS), ModeType.FPS),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Racing), ModeType.Racing),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RTS), ModeType.RTS),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RPG), ModeType.RPG),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Antiblue), ModeType.Reader),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Movie), ModeType.Cinema),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Office), ModeType.Designer),
				new ModeInfo("sRGB", ModeType.HDR),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.AdobeRGB), ModeType.AdobeRGB),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.DisplayP3), ModeType.DisplayP3),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Eco), ModeType.ECO)
			};
		case MonitorFactory.ModelType.MAG274R2:
		case MonitorFactory.ModelType.MAG2742:
			if (UARTVersion >= 48)
			{
				return new List<ModeInfo>
				{
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.User), ModeType.User),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.FPS), ModeType.FPS),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Racing), ModeType.Racing),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RTS), ModeType.RTS),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RPG), ModeType.RPG),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Antiblue), ModeType.Reader),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Movie), ModeType.Cinema),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Office), ModeType.Designer),
					new ModeInfo("sRGB", ModeType.HDR),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Eco), ModeType.ECO)
				};
			}
			return new List<ModeInfo>
			{
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.User), ModeType.User),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.FPS), ModeType.FPS),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Racing), ModeType.Racing),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RTS), ModeType.RTS),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RPG), ModeType.RPG),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Antiblue), ModeType.Reader),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Movie), ModeType.Cinema),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Office), ModeType.Designer)
			};
		case MonitorFactory.ModelType.MAG274QRF:
			if (UARTVersion >= 48)
			{
				return new List<ModeInfo>
				{
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.User), ModeType.User),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.FPS), ModeType.FPS),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Racing), ModeType.Racing),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RTS), ModeType.RTS),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RPG), ModeType.RPG),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Antiblue), ModeType.Reader),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Movie), ModeType.Cinema),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Office), ModeType.Designer),
					new ModeInfo("sRGB", ModeType.HDR),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.DisplayP3), ModeType.DisplayP3)
				};
			}
			return new List<ModeInfo>
			{
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.User), ModeType.User),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.FPS), ModeType.FPS),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Racing), ModeType.Racing),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RTS), ModeType.RTS),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RPG), ModeType.RPG),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Antiblue), ModeType.Reader),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Movie), ModeType.Cinema),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Office), ModeType.Designer)
			};
		case MonitorFactory.ModelType.MAG281URF:
			return new List<ModeInfo>
			{
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.User), ModeType.User),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.FPS), ModeType.FPS),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Racing), ModeType.Racing),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RTS), ModeType.RTS),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RPG), ModeType.RPG),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Antiblue), ModeType.Reader),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Movie), ModeType.Cinema),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Office), ModeType.Designer),
				new ModeInfo("sRGB", ModeType.HDR),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.DisplayP3), ModeType.DisplayP3),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Eco), ModeType.ECO)
			};
		case MonitorFactory.ModelType.MAG274QRX:
			return new List<ModeInfo>
			{
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.User), ModeType.User),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.FPS), ModeType.FPS),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Racing), ModeType.Racing),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RTS), ModeType.RTS),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RPG), ModeType.RPG),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Antiblue), ModeType.Reader),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Movie), ModeType.Cinema),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Office), ModeType.Designer),
				new ModeInfo("sRGB", ModeType.HDR),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.AdobeRGB), ModeType.AdobeRGB),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.DisplayP3), ModeType.DisplayP3),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Eco), ModeType.ECO)
			};
		case MonitorFactory.ModelType.MAG274QRF_QD:
			if (UARTVersion >= 56)
			{
				return new List<ModeInfo>
				{
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.PremiumColor), ModeType.PremiumColor),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.User), ModeType.User),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.FPS), ModeType.FPS),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Racing), ModeType.Racing),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RTS), ModeType.RTS),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RPG), ModeType.RPG),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Antiblue), ModeType.Reader),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Movie), ModeType.Cinema),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Office), ModeType.Designer),
					new ModeInfo("sRGB", ModeType.HDR),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.AdobeRGB), ModeType.AdobeRGB),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.DisplayP3), ModeType.DisplayP3)
				};
			}
			if (UARTVersion < 56 && UARTVersion >= 48)
			{
				return new List<ModeInfo>
				{
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.User), ModeType.User),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.FPS), ModeType.FPS),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Racing), ModeType.Racing),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RTS), ModeType.RTS),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RPG), ModeType.RPG),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Antiblue), ModeType.Reader),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Movie), ModeType.Cinema),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Office), ModeType.Designer),
					new ModeInfo("sRGB", ModeType.HDR),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.AdobeRGB), ModeType.AdobeRGB),
					new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.DisplayP3), ModeType.DisplayP3)
				};
			}
			return new List<ModeInfo>
			{
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.User), ModeType.User),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.FPS), ModeType.FPS),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Racing), ModeType.Racing),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RTS), ModeType.RTS),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RPG), ModeType.RPG),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Antiblue), ModeType.Reader),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Movie), ModeType.Cinema),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Office), ModeType.Designer)
			};
		case MonitorFactory.ModelType.AG321CR:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.PAG304CR2:
		case MonitorFactory.ModelType.MAG301RF:
		case MonitorFactory.ModelType.MAG245R:
		case MonitorFactory.ModelType.MAG275R:
		case MonitorFactory.ModelType.MAG273R2:
		case MonitorFactory.ModelType.MAG2732:
		case MonitorFactory.ModelType.MPG242RX60N:
			return new List<ModeInfo>
			{
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.User), ModeType.User),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.FPS), ModeType.FPS),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Racing), ModeType.Racing),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RTS), ModeType.RTS),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RPG), ModeType.RPG),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Antiblue), ModeType.Reader),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Movie), ModeType.Cinema),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Office), ModeType.Designer),
				new ModeInfo("sRGB", ModeType.HDR)
			};
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MPG341CQRV:
		case MonitorFactory.ModelType.MAG251RX:
		case MonitorFactory.ModelType.MAG271QR:
		case MonitorFactory.ModelType.MAG272CRX:
		case MonitorFactory.ModelType.MAG272CQR:
		case MonitorFactory.ModelType.MAG272R:
		case MonitorFactory.ModelType.MAG272QR:
		case MonitorFactory.ModelType.MAG322CQR:
		case MonitorFactory.ModelType.MAG322CR:
		case MonitorFactory.ModelType.MAG272C:
		case MonitorFactory.ModelType.MAG272:
		case MonitorFactory.ModelType.MAG272QP:
		case MonitorFactory.ModelType.MAG272CR:
		case MonitorFactory.ModelType.MAG322C:
		case MonitorFactory.ModelType.MAG301CR:
		case MonitorFactory.ModelType.MAG273:
		case MonitorFactory.ModelType.MAG273R:
		case MonitorFactory.ModelType.MAG272CQP:
			return new List<ModeInfo>
			{
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.User), ModeType.User),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.FPS), ModeType.FPS),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Racing), ModeType.Racing),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RTS), ModeType.RTS),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RPG), ModeType.RPG),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Antiblue), ModeType.Reader),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Movie), ModeType.Cinema),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Office), ModeType.Designer),
				new ModeInfo("HDR", ModeType.HDR)
			};
		case MonitorFactory.ModelType.MPG27C:
		case MonitorFactory.ModelType.MPG27CQ:
		case MonitorFactory.ModelType.MAG241C:
		case MonitorFactory.ModelType.MAG271C:
		case MonitorFactory.ModelType.MAG241CR:
		case MonitorFactory.ModelType.MAG271CR:
		case MonitorFactory.ModelType.MAG271CQR:
		case MonitorFactory.ModelType.MPG27CQ2:
		case MonitorFactory.ModelType.MAG321CQR:
		case MonitorFactory.ModelType.MAG321CURV:
		case MonitorFactory.ModelType.MAG271R:
		case MonitorFactory.ModelType.MAG322CQRV:
		case MonitorFactory.ModelType.MAG271V:
		case MonitorFactory.ModelType.MAG270CR:
		case MonitorFactory.ModelType.MAG271CQP:
		case MonitorFactory.ModelType.MAG240CR:
		case MonitorFactory.ModelType.MAG274:
		case MonitorFactory.ModelType.MAG274R:
		case MonitorFactory.ModelType.MAG271VCR:
		case MonitorFactory.ModelType.MAG322CQP:
		case MonitorFactory.ModelType.MAG301CR3:
			return new List<ModeInfo>
			{
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.User), ModeType.User),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.FPS), ModeType.FPS),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Racing), ModeType.Racing),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RTS), ModeType.RTS),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RPG), ModeType.RPG),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Antiblue), ModeType.Reader),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Movie), ModeType.Cinema),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Office), ModeType.Designer)
			};
		default:
			return new List<ModeInfo>
			{
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.User), ModeType.User),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.FPS), ModeType.FPS),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Racing), ModeType.Racing),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RTS), ModeType.RTS),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.RPG), ModeType.RPG),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Antiblue), ModeType.Reader),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Movie), ModeType.Cinema),
				new ModeInfo(LanguageProvider.FindString(LanguageProvider.ResourceType.Office), ModeType.Designer)
			};
		}
	}

	public static UserControl newInstance(PageType page, MonitorFactory.ModelType mode)
	{
		switch (mode)
		{
		case MonitorFactory.ModelType.MPG27CQ:
		case MonitorFactory.ModelType.MAG271CQR:
		case MonitorFactory.ModelType.MPG27CQ2:
		case MonitorFactory.ModelType.MAG321CQR:
		case MonitorFactory.ModelType.MAG321CURV:
		case MonitorFactory.ModelType.MAG322CQRV:
		case MonitorFactory.ModelType.MPG341CQR:
		case MonitorFactory.ModelType.MPG341CQRV:
		case MonitorFactory.ModelType.MAG271CQP:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.PAG304CR2:
		case MonitorFactory.ModelType.MAG274QRX:
		case MonitorFactory.ModelType.MAG281URF:
			return newPageMPG27CQ(page);
		case MonitorFactory.ModelType.MPG27C:
		case MonitorFactory.ModelType.MAG241C:
		case MonitorFactory.ModelType.MAG271C:
		case MonitorFactory.ModelType.MAG241CR:
		case MonitorFactory.ModelType.MAG271CR:
		case MonitorFactory.ModelType.MAG271R:
		case MonitorFactory.ModelType.MAG271V:
		case MonitorFactory.ModelType.MAG251RX:
		case MonitorFactory.ModelType.MAG271QR:
		case MonitorFactory.ModelType.MAG272CRX:
		case MonitorFactory.ModelType.MAG272CQR:
		case MonitorFactory.ModelType.MAG272R:
		case MonitorFactory.ModelType.MAG272QR:
		case MonitorFactory.ModelType.MAG322CQR:
		case MonitorFactory.ModelType.MAG322CR:
		case MonitorFactory.ModelType.MAG272C:
		case MonitorFactory.ModelType.MAG272:
		case MonitorFactory.ModelType.MAG270CR:
		case MonitorFactory.ModelType.MAG272QP:
		case MonitorFactory.ModelType.MAG272CR:
		case MonitorFactory.ModelType.MAG322C:
		case MonitorFactory.ModelType.MAG301CR:
		case MonitorFactory.ModelType.MAG273:
		case MonitorFactory.ModelType.MAG273R:
		case MonitorFactory.ModelType.MAG240CR:
		case MonitorFactory.ModelType.MAG274:
		case MonitorFactory.ModelType.MAG274R:
		case MonitorFactory.ModelType.MAG271VCR:
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.AG321CR:
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.MAG272CQP:
		case MonitorFactory.ModelType.MAG322CQP:
		case MonitorFactory.ModelType.MAG301RF:
		case MonitorFactory.ModelType.MAG245R:
		case MonitorFactory.ModelType.MAG275R:
		case MonitorFactory.ModelType.MAG273R2:
		case MonitorFactory.ModelType.MAG301CR3:
		case MonitorFactory.ModelType.MAG274R2:
		case MonitorFactory.ModelType.MAG2742:
		case MonitorFactory.ModelType.MAG2732:
		case MonitorFactory.ModelType.MAG321QR:
		case MonitorFactory.ModelType.MAG245R2:
		case MonitorFactory.ModelType.MAG275R2:
		case MonitorFactory.ModelType.MAG274CP:
		case MonitorFactory.ModelType.MAG281URV:
			return newPage(page);
		default:
			return newPageGI(page);
		case MonitorFactory.ModelType.MPG271QR_QD_OLED_X50:
			return (UserControl)(object)new StandardPageControl_LongCMD();
		}
	}

	public static UserControl newPage(PageType page)
	{
		if (page == PageType.Standard)
		{
			return (UserControl)(object)new StandardPageControl_GI();
		}
		return null;
	}

	public static UserControl newPageMPG27CQ(PageType page)
	{
		if (page == PageType.Standard)
		{
			return (UserControl)(object)new StandardPageControl_GI();
		}
		return null;
	}

	public static UserControl newPageGI(PageType page)
	{
		if (page == PageType.Standard)
		{
			return (UserControl)(object)new StandardPageControl_GI();
		}
		return null;
	}

	public static ProfileInfo GetModeTemplate(ModeType type, string name, MonitorFactory.ModelType model, int UARTVersion)
	{
		ProfileInfo profileInfo = new ProfileInfo(type);
		ConvertFactory.GetInstance().Init(model);
		if (LongCMDFactory.IsSupportModel(model))
		{
			profileInfo.CurMode.CmdValue = ConvertFactory.GetInstance().ConvertModeTypeToIndex(type);
			profileInfo.Image.Brightness.CmdValue = 15;
			profileInfo.Image.Contrast.CmdValue = 70;
			switch (type)
			{
			case ModeType.ECO:
				profileInfo.Image.Brightness.CmdValue = 70;
				profileInfo.Image.Sharpness.CmdValue = 0;
				profileInfo.Perfessional.ContrastEnhance.CmdValue = 0;
				profileInfo.Image.ColorTemperauter.CmdValue = 1;
				profileInfo.Image.ColorR.CmdValue = 100;
				profileInfo.Image.ColorG.CmdValue = 100;
				profileInfo.Image.ColorB.CmdValue = 100;
				profileInfo.Perfessional.EyeCare.CmdValue = 0;
				profileInfo.Image.Saturation.CmdValue = 50;
				profileInfo.Image.SixAxisColorR.CmdValue = 50;
				profileInfo.Image.SixAxisColorG.CmdValue = 50;
				profileInfo.Image.SixAxisColorB.CmdValue = 50;
				profileInfo.Image.SixAxisColorC.CmdValue = 50;
				profileInfo.Image.SixAxisColorM.CmdValue = 50;
				profileInfo.Image.SixAxisColorY.CmdValue = 50;
				profileInfo.Image.Gamma.CmdValue = 3;
				break;
			case ModeType.User:
				profileInfo.Image.Sharpness.CmdValue = 0;
				profileInfo.Perfessional.ContrastEnhance.CmdValue = 0;
				profileInfo.Image.ColorTemperauter.CmdValue = 1;
				profileInfo.Image.ColorR.CmdValue = 100;
				profileInfo.Image.ColorG.CmdValue = 100;
				profileInfo.Image.ColorB.CmdValue = 100;
				profileInfo.Perfessional.EyeCare.CmdValue = 0;
				profileInfo.Image.Saturation.CmdValue = 50;
				profileInfo.Image.SixAxisColorR.CmdValue = 50;
				profileInfo.Image.SixAxisColorG.CmdValue = 50;
				profileInfo.Image.SixAxisColorB.CmdValue = 50;
				profileInfo.Image.SixAxisColorC.CmdValue = 50;
				profileInfo.Image.SixAxisColorM.CmdValue = 50;
				profileInfo.Image.SixAxisColorY.CmdValue = 50;
				profileInfo.Image.Gamma.CmdValue = 3;
				break;
			case ModeType.PremiumColor:
				profileInfo.Image.Sharpness.CmdValue = 0;
				profileInfo.Perfessional.ContrastEnhance.CmdValue = 0;
				profileInfo.Image.ColorTemperauter.CmdValue = 1;
				profileInfo.Image.ColorR.CmdValue = 100;
				profileInfo.Image.ColorG.CmdValue = 100;
				profileInfo.Image.ColorB.CmdValue = 100;
				profileInfo.Perfessional.EyeCare.CmdValue = 0;
				profileInfo.Image.Saturation.CmdValue = 65;
				profileInfo.Image.SixAxisColorR.CmdValue = 65;
				profileInfo.Image.SixAxisColorG.CmdValue = 65;
				profileInfo.Image.SixAxisColorB.CmdValue = 65;
				profileInfo.Image.SixAxisColorC.CmdValue = 65;
				profileInfo.Image.SixAxisColorM.CmdValue = 65;
				profileInfo.Image.SixAxisColorY.CmdValue = 65;
				profileInfo.Image.Gamma.CmdValue = 3;
				break;
			case ModeType.FPS:
				profileInfo.Image.Sharpness.CmdValue = 2;
				profileInfo.Perfessional.ContrastEnhance.CmdValue = 2;
				profileInfo.Image.ColorTemperauter.CmdValue = 1;
				profileInfo.Image.ColorR.CmdValue = 100;
				profileInfo.Image.ColorG.CmdValue = 100;
				profileInfo.Image.ColorB.CmdValue = 100;
				profileInfo.Perfessional.EyeCare.CmdValue = 0;
				profileInfo.Image.Saturation.Enabled = false;
				profileInfo.Image.Saturation.CmdValue = 50;
				profileInfo.Image.SixAxisColorR.CmdValue = 30;
				profileInfo.Image.SixAxisColorG.CmdValue = 90;
				profileInfo.Image.SixAxisColorB.CmdValue = 30;
				profileInfo.Image.SixAxisColorC.CmdValue = 30;
				profileInfo.Image.SixAxisColorM.CmdValue = 30;
				profileInfo.Image.SixAxisColorY.CmdValue = 30;
				profileInfo.Image.Gamma.CmdValue = 3;
				break;
			case ModeType.Racing:
				profileInfo.Image.Sharpness.CmdValue = 0;
				profileInfo.Perfessional.ContrastEnhance.CmdValue = 4;
				profileInfo.Image.ColorTemperauter.CmdValue = 1;
				profileInfo.Image.ColorR.CmdValue = 100;
				profileInfo.Image.ColorG.CmdValue = 100;
				profileInfo.Image.ColorB.CmdValue = 100;
				profileInfo.Perfessional.EyeCare.CmdValue = 0;
				profileInfo.Image.Saturation.CmdValue = 70;
				profileInfo.Image.SixAxisColorR.CmdValue = 70;
				profileInfo.Image.SixAxisColorG.CmdValue = 70;
				profileInfo.Image.SixAxisColorB.CmdValue = 70;
				profileInfo.Image.SixAxisColorC.CmdValue = 70;
				profileInfo.Image.SixAxisColorM.CmdValue = 70;
				profileInfo.Image.SixAxisColorY.CmdValue = 70;
				profileInfo.Image.Gamma.CmdValue = 3;
				break;
			case ModeType.RTS:
				profileInfo.Image.Sharpness.CmdValue = 3;
				profileInfo.Perfessional.ContrastEnhance.CmdValue = 1;
				profileInfo.Image.ColorTemperauter.CmdValue = 1;
				profileInfo.Image.ColorR.CmdValue = 100;
				profileInfo.Image.ColorG.CmdValue = 100;
				profileInfo.Image.ColorB.CmdValue = 100;
				profileInfo.Perfessional.EyeCare.CmdValue = 0;
				profileInfo.Image.Saturation.CmdValue = 55;
				profileInfo.Image.SixAxisColorR.CmdValue = 55;
				profileInfo.Image.SixAxisColorG.CmdValue = 55;
				profileInfo.Image.SixAxisColorB.CmdValue = 55;
				profileInfo.Image.SixAxisColorC.CmdValue = 55;
				profileInfo.Image.SixAxisColorM.CmdValue = 55;
				profileInfo.Image.SixAxisColorY.CmdValue = 55;
				profileInfo.Image.Gamma.CmdValue = 3;
				break;
			case ModeType.RPG:
				profileInfo.Image.Sharpness.CmdValue = 2;
				profileInfo.Perfessional.ContrastEnhance.CmdValue = 1;
				profileInfo.Image.ColorTemperauter.CmdValue = 1;
				profileInfo.Image.ColorR.CmdValue = 100;
				profileInfo.Image.ColorG.CmdValue = 100;
				profileInfo.Image.ColorB.CmdValue = 100;
				profileInfo.Perfessional.EyeCare.CmdValue = 0;
				profileInfo.Image.Saturation.CmdValue = 60;
				profileInfo.Image.SixAxisColorR.CmdValue = 60;
				profileInfo.Image.SixAxisColorG.CmdValue = 60;
				profileInfo.Image.SixAxisColorB.CmdValue = 60;
				profileInfo.Image.SixAxisColorC.CmdValue = 60;
				profileInfo.Image.SixAxisColorM.CmdValue = 60;
				profileInfo.Image.SixAxisColorY.CmdValue = 60;
				profileInfo.Image.Gamma.CmdValue = 3;
				break;
			case ModeType.BlackWhite:
				profileInfo.Image.Sharpness.CmdValue = 0;
				profileInfo.Perfessional.ContrastEnhance.CmdValue = 0;
				profileInfo.Image.ColorTemperauter.CmdValue = 1;
				profileInfo.Image.ColorR.CmdValue = 100;
				profileInfo.Image.ColorG.CmdValue = 100;
				profileInfo.Image.ColorB.CmdValue = 100;
				profileInfo.Perfessional.EyeCare.CmdValue = 0;
				profileInfo.Image.Saturation.Enabled = false;
				profileInfo.Image.SixAxisColorR.Enabled = false;
				profileInfo.Image.SixAxisColorG.Enabled = false;
				profileInfo.Image.SixAxisColorB.Enabled = false;
				profileInfo.Image.SixAxisColorC.Enabled = false;
				profileInfo.Image.SixAxisColorM.Enabled = false;
				profileInfo.Image.SixAxisColorY.Enabled = false;
				profileInfo.Image.Saturation.CmdValue = 50;
				profileInfo.Image.SixAxisColorR.CmdValue = 50;
				profileInfo.Image.SixAxisColorG.CmdValue = 50;
				profileInfo.Image.SixAxisColorB.CmdValue = 50;
				profileInfo.Image.SixAxisColorC.CmdValue = 50;
				profileInfo.Image.SixAxisColorM.CmdValue = 50;
				profileInfo.Image.SixAxisColorY.CmdValue = 50;
				profileInfo.Image.Gamma.CmdValue = 3;
				break;
			case ModeType.HDR:
				profileInfo.Image.Sharpness.CmdValue = 0;
				profileInfo.Perfessional.ContrastEnhance.CmdValue = 0;
				profileInfo.Image.ColorTemperauter.CmdValue = 1;
				profileInfo.Image.ColorTemperatureCustomEnable = false;
				profileInfo.Image.ColorR.CmdValue = 100;
				profileInfo.Image.ColorG.CmdValue = 100;
				profileInfo.Image.ColorB.CmdValue = 100;
				profileInfo.Perfessional.EyeCare.Enabled = false;
				profileInfo.Perfessional.EyeCare.CmdValue = 0;
				profileInfo.Image.Saturation.Enabled = false;
				profileInfo.Image.SixAxisColorR.Enabled = false;
				profileInfo.Image.SixAxisColorG.Enabled = false;
				profileInfo.Image.SixAxisColorB.Enabled = false;
				profileInfo.Image.SixAxisColorC.Enabled = false;
				profileInfo.Image.SixAxisColorM.Enabled = false;
				profileInfo.Image.SixAxisColorY.Enabled = false;
				profileInfo.Image.Saturation.CmdValue = 50;
				profileInfo.Image.SixAxisColorR.CmdValue = 50;
				profileInfo.Image.SixAxisColorG.CmdValue = 50;
				profileInfo.Image.SixAxisColorB.CmdValue = 50;
				profileInfo.Image.SixAxisColorC.CmdValue = 50;
				profileInfo.Image.SixAxisColorM.CmdValue = 50;
				profileInfo.Image.SixAxisColorY.CmdValue = 50;
				profileInfo.Image.Gamma.CmdValue = 3;
				break;
			case ModeType.AdobeRGB:
				profileInfo.Image.Sharpness.CmdValue = 0;
				profileInfo.Perfessional.ContrastEnhance.CmdValue = 0;
				profileInfo.Image.ColorTemperauter.CmdValue = 1;
				profileInfo.Image.ColorTemperatureCustomEnable = false;
				profileInfo.Image.ColorR.CmdValue = 100;
				profileInfo.Image.ColorG.CmdValue = 100;
				profileInfo.Image.ColorB.CmdValue = 100;
				profileInfo.Perfessional.EyeCare.Enabled = false;
				profileInfo.Perfessional.EyeCare.CmdValue = 0;
				profileInfo.Image.Saturation.Enabled = false;
				profileInfo.Image.SixAxisColorR.Enabled = false;
				profileInfo.Image.SixAxisColorG.Enabled = false;
				profileInfo.Image.SixAxisColorB.Enabled = false;
				profileInfo.Image.SixAxisColorC.Enabled = false;
				profileInfo.Image.SixAxisColorM.Enabled = false;
				profileInfo.Image.SixAxisColorY.Enabled = false;
				profileInfo.Image.Saturation.CmdValue = 50;
				profileInfo.Image.SixAxisColorR.CmdValue = 50;
				profileInfo.Image.SixAxisColorG.CmdValue = 50;
				profileInfo.Image.SixAxisColorB.CmdValue = 50;
				profileInfo.Image.SixAxisColorC.CmdValue = 50;
				profileInfo.Image.SixAxisColorM.CmdValue = 50;
				profileInfo.Image.SixAxisColorY.CmdValue = 50;
				profileInfo.Image.Gamma.CmdValue = 3;
				break;
			case ModeType.DisplayP3:
				profileInfo.Image.Sharpness.CmdValue = 0;
				profileInfo.Perfessional.ContrastEnhance.CmdValue = 0;
				profileInfo.Image.ColorTemperauter.CmdValue = 1;
				profileInfo.Image.ColorTemperatureCustomEnable = false;
				profileInfo.Image.ColorR.CmdValue = 100;
				profileInfo.Image.ColorG.CmdValue = 100;
				profileInfo.Image.ColorB.CmdValue = 100;
				profileInfo.Perfessional.EyeCare.Enabled = false;
				profileInfo.Perfessional.EyeCare.CmdValue = 0;
				profileInfo.Image.Saturation.Enabled = false;
				profileInfo.Image.SixAxisColorR.Enabled = false;
				profileInfo.Image.SixAxisColorG.Enabled = false;
				profileInfo.Image.SixAxisColorB.Enabled = false;
				profileInfo.Image.SixAxisColorC.Enabled = false;
				profileInfo.Image.SixAxisColorM.Enabled = false;
				profileInfo.Image.SixAxisColorY.Enabled = false;
				profileInfo.Image.Saturation.CmdValue = 50;
				profileInfo.Image.SixAxisColorR.CmdValue = 50;
				profileInfo.Image.SixAxisColorG.CmdValue = 50;
				profileInfo.Image.SixAxisColorB.CmdValue = 50;
				profileInfo.Image.SixAxisColorC.CmdValue = 50;
				profileInfo.Image.SixAxisColorM.CmdValue = 50;
				profileInfo.Image.SixAxisColorY.CmdValue = 50;
				profileInfo.Image.Gamma.CmdValue = 3;
				break;
			}
		}
		else
		{
			profileInfo.CurMode.CmdValue = ConvertFactory.GetInstance().ConvertModeTypeToModeIndex(type, UARTVersion);
			profileInfo.CurMode.CmdByte = ConvertFactory.GetInstance().ConvertModeToByte(type, UARTVersion);
			switch (type)
			{
			case ModeType.User:
				profileInfo.Gaming.Mode.CmdValue = 0;
				profileInfo.Perfessional.Mode.CmdValue = 0;
				profileInfo.PIPPBP.PIPSize.CmdValue = 2;
				switch (model)
				{
				case MonitorFactory.ModelType.MAG321CQR:
					profileInfo.Image.Brightness.CmdValue = 80;
					profileInfo.Image.Contrast.CmdValue = 50;
					profileInfo.Gaming.BlackEqualizer.CmdValue = 10;
					break;
				case MonitorFactory.ModelType.MPG27CQ:
				case MonitorFactory.ModelType.MAG271CQR:
				case MonitorFactory.ModelType.MPG27CQ2:
				case MonitorFactory.ModelType.MAG321CURV:
				case MonitorFactory.ModelType.MAG322CQRV:
				case MonitorFactory.ModelType.MAG271CQP:
					profileInfo.Image.Brightness.CmdValue = 80;
					profileInfo.Image.Contrast.CmdValue = 50;
					break;
				case MonitorFactory.ModelType.MPG341CQR:
				case MonitorFactory.ModelType.MPG341CQRV:
				case MonitorFactory.ModelType.MAG251RX:
				case MonitorFactory.ModelType.MAG271QR:
				case MonitorFactory.ModelType.MAG272CRX:
				case MonitorFactory.ModelType.MAG272CQR:
				case MonitorFactory.ModelType.MAG272R:
				case MonitorFactory.ModelType.MAG272QR:
				case MonitorFactory.ModelType.MAG322CQR:
				case MonitorFactory.ModelType.MAG322CR:
				case MonitorFactory.ModelType.MAG272C:
				case MonitorFactory.ModelType.MAG272:
				case MonitorFactory.ModelType.MAG270CR:
				case MonitorFactory.ModelType.MAG272QP:
				case MonitorFactory.ModelType.MAG272CR:
				case MonitorFactory.ModelType.MAG322C:
				case MonitorFactory.ModelType.MAG301CR:
				case MonitorFactory.ModelType.MAG273:
				case MonitorFactory.ModelType.MAG273R:
				case MonitorFactory.ModelType.MAG240CR:
				case MonitorFactory.ModelType.MAG274:
				case MonitorFactory.ModelType.MAG274R:
				case MonitorFactory.ModelType.MPG273CQR:
				case MonitorFactory.ModelType.MPG323CQR:
				case MonitorFactory.ModelType.MAG271VCR:
				case MonitorFactory.ModelType.MAG273CQR:
				case MonitorFactory.ModelType.AG321CR:
				case MonitorFactory.ModelType.AG321CQR:
				case MonitorFactory.ModelType.MAG324CP:
				case MonitorFactory.ModelType.PAG304CR2:
				case MonitorFactory.ModelType.MAG272CQP:
				case MonitorFactory.ModelType.MAG301RF:
				case MonitorFactory.ModelType.MAG245R:
				case MonitorFactory.ModelType.MAG275R:
				case MonitorFactory.ModelType.MPG341QR:
				case MonitorFactory.ModelType.MAG273R2:
				case MonitorFactory.ModelType.MAG301CR3:
				case MonitorFactory.ModelType.MAG2732:
				case MonitorFactory.ModelType.MAG321QR:
				case MonitorFactory.ModelType.MAG274QRX:
				case MonitorFactory.ModelType.MAG245R2:
				case MonitorFactory.ModelType.MAG275R2:
				case MonitorFactory.ModelType.MAG274CP:
				case MonitorFactory.ModelType.MAG281URF:
				case MonitorFactory.ModelType.MAG281URV:
				case MonitorFactory.ModelType.MPG273CQR_QD:
				case MonitorFactory.ModelType.MAG401QR:
				case MonitorFactory.ModelType.MAG321QR_QD:
				case MonitorFactory.ModelType.MEG342C_QD_OLED:
				case MonitorFactory.ModelType.MAG325CQRF_QD:
				case MonitorFactory.ModelType.MAG275CQRF_QD:
				case MonitorFactory.ModelType.MAG323UPF:
				case MonitorFactory.ModelType.MAG274UPF:
				case MonitorFactory.ModelType.MAG322UPF:
				case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
				case MonitorFactory.ModelType.MAG274QRF_QD_E2:
				case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
				case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
				case MonitorFactory.ModelType.MPG321URX_QD_OLED:
				case MonitorFactory.ModelType.MPG275CQRXF:
				case MonitorFactory.ModelType.MPG325CQRXF:
				case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
				case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
				case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
				case MonitorFactory.ModelType.MPG345CQR_QD:
				case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
				case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
				case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
				case MonitorFactory.ModelType.MPG322URX_QD_OLED:
				case MonitorFactory.ModelType.MPG272URX_QD_OLED:
				case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
				case MonitorFactory.ModelType.MAG322URDFE16:
				case MonitorFactory.ModelType.MPG346CQRFX24:
				case MonitorFactory.ModelType.MPG242RX60N:
					profileInfo.Image.Brightness.CmdValue = 70;
					profileInfo.Image.Contrast.CmdValue = 70;
					break;
				case MonitorFactory.ModelType.MAG274QRF:
					profileInfo.Image.Brightness.CmdValue = 60;
					profileInfo.Image.Contrast.CmdValue = 70;
					break;
				case MonitorFactory.ModelType.MAG274QRF_QD:
				case MonitorFactory.ModelType.MAG274R2:
				case MonitorFactory.ModelType.MAG2742:
					profileInfo.Image.Brightness.CmdValue = 50;
					profileInfo.Image.Contrast.CmdValue = 70;
					break;
				case MonitorFactory.ModelType.MAG325CQRXF:
					profileInfo.Image.Brightness.CmdValue = 40;
					profileInfo.Image.Contrast.CmdValue = 70;
					break;
				case MonitorFactory.ModelType.MPG274URF_QD:
					profileInfo.Image.Brightness.CmdValue = 35;
					profileInfo.Image.Contrast.CmdValue = 70;
					break;
				case MonitorFactory.ModelType.MAG322CQP:
					profileInfo.Image.Brightness.CmdValue = 65;
					profileInfo.Image.Contrast.CmdValue = 70;
					break;
				case MonitorFactory.ModelType.MPG273CQRX_QD:
				case MonitorFactory.ModelType.MPG343CQR:
				case MonitorFactory.ModelType.MPG321QRF_QD:
				case MonitorFactory.ModelType.MAG275CQRXF:
					profileInfo.Image.Brightness.CmdValue = 15;
					profileInfo.Image.Contrast.CmdValue = 70;
					break;
				case MonitorFactory.ModelType.MPG321UR_QD:
				case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
					profileInfo.Image.Brightness.CmdValue = 5;
					profileInfo.Image.Contrast.CmdValue = 70;
					break;
				case MonitorFactory.ModelType.MAG272URDFE16:
					if (UARTVersion >= 21)
					{
						profileInfo.Image.Brightness.CmdValue = 70;
					}
					else
					{
						profileInfo.Image.Brightness.CmdValue = 25;
					}
					profileInfo.Image.Contrast.CmdValue = 70;
					break;
				case MonitorFactory.ModelType.MPG274URDFWE16M:
					profileInfo.Image.Brightness.CmdValue = 10;
					profileInfo.Image.Contrast.CmdValue = 70;
					break;
				}
				switch (model)
				{
				case MonitorFactory.ModelType.MAG321CURV:
				case MonitorFactory.ModelType.MAG322CQRV:
				case MonitorFactory.ModelType.MPG341CQR:
				case MonitorFactory.ModelType.MPG341CQRV:
				case MonitorFactory.ModelType.MAG251RX:
				case MonitorFactory.ModelType.MAG271QR:
				case MonitorFactory.ModelType.MAG272CRX:
				case MonitorFactory.ModelType.MAG272CQR:
				case MonitorFactory.ModelType.MAG272R:
				case MonitorFactory.ModelType.MAG272QR:
				case MonitorFactory.ModelType.MAG322CQR:
				case MonitorFactory.ModelType.MAG322CR:
				case MonitorFactory.ModelType.MAG272C:
				case MonitorFactory.ModelType.MAG272:
				case MonitorFactory.ModelType.MAG270CR:
				case MonitorFactory.ModelType.MAG272QP:
				case MonitorFactory.ModelType.MAG272CR:
				case MonitorFactory.ModelType.MAG322C:
				case MonitorFactory.ModelType.MAG301CR:
				case MonitorFactory.ModelType.MAG273:
				case MonitorFactory.ModelType.MAG273R:
				case MonitorFactory.ModelType.MAG240CR:
				case MonitorFactory.ModelType.MAG274:
				case MonitorFactory.ModelType.MAG274R:
				case MonitorFactory.ModelType.MPG273CQR:
				case MonitorFactory.ModelType.MPG273CQRX_QD:
				case MonitorFactory.ModelType.MPG323CQR:
				case MonitorFactory.ModelType.MAG271VCR:
				case MonitorFactory.ModelType.MAG273CQR:
				case MonitorFactory.ModelType.MPG343CQR:
				case MonitorFactory.ModelType.MAG274QRF:
				case MonitorFactory.ModelType.MAG274QRF_QD:
				case MonitorFactory.ModelType.AG321CR:
				case MonitorFactory.ModelType.AG321CQR:
				case MonitorFactory.ModelType.MAG324CP:
				case MonitorFactory.ModelType.PAG304CR2:
				case MonitorFactory.ModelType.MAG272CQP:
				case MonitorFactory.ModelType.MAG322CQP:
				case MonitorFactory.ModelType.MAG301RF:
				case MonitorFactory.ModelType.MAG245R:
				case MonitorFactory.ModelType.MAG275R:
				case MonitorFactory.ModelType.MPG341QR:
				case MonitorFactory.ModelType.MAG273R2:
				case MonitorFactory.ModelType.MAG301CR3:
				case MonitorFactory.ModelType.MAG274R2:
				case MonitorFactory.ModelType.MAG2742:
				case MonitorFactory.ModelType.MPG321QRF_QD:
				case MonitorFactory.ModelType.MPG321UR_QD:
				case MonitorFactory.ModelType.MAG2732:
				case MonitorFactory.ModelType.MAG321QR:
				case MonitorFactory.ModelType.MAG274QRX:
				case MonitorFactory.ModelType.MAG245R2:
				case MonitorFactory.ModelType.MAG275R2:
				case MonitorFactory.ModelType.MAG274CP:
				case MonitorFactory.ModelType.MAG281URF:
				case MonitorFactory.ModelType.MAG281URV:
				case MonitorFactory.ModelType.MPG273CQR_QD:
				case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
				case MonitorFactory.ModelType.MAG401QR:
				case MonitorFactory.ModelType.MAG321QR_QD:
				case MonitorFactory.ModelType.MAG275CQRXF:
				case MonitorFactory.ModelType.MEG342C_QD_OLED:
				case MonitorFactory.ModelType.MAG325CQRXF:
				case MonitorFactory.ModelType.MAG325CQRF_QD:
				case MonitorFactory.ModelType.MAG275CQRF_QD:
				case MonitorFactory.ModelType.MAG323UPF:
				case MonitorFactory.ModelType.MAG274UPF:
				case MonitorFactory.ModelType.MAG322UPF:
				case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
				case MonitorFactory.ModelType.MAG274QRF_QD_E2:
				case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
				case MonitorFactory.ModelType.MPG274URF_QD:
				case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
				case MonitorFactory.ModelType.MPG321URX_QD_OLED:
				case MonitorFactory.ModelType.MPG275CQRXF:
				case MonitorFactory.ModelType.MPG325CQRXF:
				case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
				case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
				case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
				case MonitorFactory.ModelType.MPG345CQR_QD:
				case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
				case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
				case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
				case MonitorFactory.ModelType.MPG322URX_QD_OLED:
				case MonitorFactory.ModelType.MPG272URX_QD_OLED:
				case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
				case MonitorFactory.ModelType.MAG322URDFE16:
				case MonitorFactory.ModelType.MAG272URDFE16:
				case MonitorFactory.ModelType.MPG346CQRFX24:
				case MonitorFactory.ModelType.MPG274URDFWE16M:
				case MonitorFactory.ModelType.MPG242RX60N:
					profileInfo.Gaming.Nightvision.CmdValue = 0;
					profileInfo.Gaming.ResponseTime.CmdValue = 1;
					break;
				}
				break;
			case ModeType.FPS:
				profileInfo.Gaming.Mode.CmdValue = 1;
				profileInfo.Gaming.BlackEqualizer.CmdValue = 9;
				profileInfo.Perfessional.ImageAntiBlur.CmdValue = 0;
				profileInfo.Perfessional.ContrastEnhance.CmdValue = 2;
				profileInfo.Image.Sharpness.CmdValue = 2;
				profileInfo.Image.ColorTemperauter.CmdValue = 1;
				profileInfo.PIPPBP.PIPSize.CmdValue = 2;
				switch (model)
				{
				case MonitorFactory.ModelType.MAG325CQRF_QD:
				case MonitorFactory.ModelType.MAG275CQRF_QD:
					profileInfo.Image.Brightness.CmdValue = 65;
					profileInfo.Image.Contrast.CmdValue = 70;
					break;
				case MonitorFactory.ModelType.MAG325CQRXF:
					profileInfo.Image.Brightness.CmdValue = 40;
					profileInfo.Image.Contrast.CmdValue = 70;
					break;
				case MonitorFactory.ModelType.MPG274URF_QD:
					profileInfo.Image.Brightness.CmdValue = 30;
					profileInfo.Image.Contrast.CmdValue = 70;
					break;
				case MonitorFactory.ModelType.MPG321UR_QD:
				case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
					profileInfo.Image.Brightness.CmdValue = 5;
					profileInfo.Image.Contrast.CmdValue = 70;
					break;
				case MonitorFactory.ModelType.MPG273CQRX_QD:
				case MonitorFactory.ModelType.MPG343CQR:
				case MonitorFactory.ModelType.MPG321QRF_QD:
				case MonitorFactory.ModelType.MAG275CQRXF:
					profileInfo.Image.Brightness.CmdValue = 15;
					profileInfo.Image.Contrast.CmdValue = 70;
					break;
				case MonitorFactory.ModelType.MAG272URDFE16:
					if (UARTVersion >= 21)
					{
						profileInfo.Image.Brightness.CmdValue = 90;
					}
					else
					{
						profileInfo.Image.Brightness.CmdValue = 25;
					}
					profileInfo.Image.Contrast.CmdValue = 70;
					break;
				case MonitorFactory.ModelType.MPG274URDFWE16M:
					profileInfo.Image.Brightness.CmdValue = 10;
					profileInfo.Image.Contrast.CmdValue = 70;
					break;
				default:
					profileInfo.Image.Brightness.CmdValue = 90;
					profileInfo.Image.Contrast.CmdValue = 70;
					break;
				}
				switch (model)
				{
				case MonitorFactory.ModelType.MAG321CURV:
				case MonitorFactory.ModelType.MAG322CQRV:
				case MonitorFactory.ModelType.MPG341CQR:
				case MonitorFactory.ModelType.MPG341CQRV:
				case MonitorFactory.ModelType.MAG251RX:
				case MonitorFactory.ModelType.MAG271QR:
				case MonitorFactory.ModelType.MAG272CRX:
				case MonitorFactory.ModelType.MAG272CQR:
				case MonitorFactory.ModelType.MAG272R:
				case MonitorFactory.ModelType.MAG272QR:
				case MonitorFactory.ModelType.MAG322CQR:
				case MonitorFactory.ModelType.MAG322CR:
				case MonitorFactory.ModelType.MAG272C:
				case MonitorFactory.ModelType.MAG272:
				case MonitorFactory.ModelType.MAG270CR:
				case MonitorFactory.ModelType.MAG272QP:
				case MonitorFactory.ModelType.MAG272CR:
				case MonitorFactory.ModelType.MAG322C:
				case MonitorFactory.ModelType.MAG301CR:
				case MonitorFactory.ModelType.MAG273:
				case MonitorFactory.ModelType.MAG273R:
				case MonitorFactory.ModelType.MAG240CR:
				case MonitorFactory.ModelType.MAG274:
				case MonitorFactory.ModelType.MAG274R:
				case MonitorFactory.ModelType.MPG273CQR:
				case MonitorFactory.ModelType.MPG273CQRX_QD:
				case MonitorFactory.ModelType.MPG323CQR:
				case MonitorFactory.ModelType.MAG271VCR:
				case MonitorFactory.ModelType.MAG273CQR:
				case MonitorFactory.ModelType.MPG343CQR:
				case MonitorFactory.ModelType.MAG274QRF:
				case MonitorFactory.ModelType.MAG274QRF_QD:
				case MonitorFactory.ModelType.AG321CR:
				case MonitorFactory.ModelType.AG321CQR:
				case MonitorFactory.ModelType.MAG324CP:
				case MonitorFactory.ModelType.PAG304CR2:
				case MonitorFactory.ModelType.MAG272CQP:
				case MonitorFactory.ModelType.MAG322CQP:
				case MonitorFactory.ModelType.MAG301RF:
				case MonitorFactory.ModelType.MAG245R:
				case MonitorFactory.ModelType.MAG275R:
				case MonitorFactory.ModelType.MPG341QR:
				case MonitorFactory.ModelType.MAG273R2:
				case MonitorFactory.ModelType.MAG301CR3:
				case MonitorFactory.ModelType.MAG274R2:
				case MonitorFactory.ModelType.MAG2742:
				case MonitorFactory.ModelType.MPG321QRF_QD:
				case MonitorFactory.ModelType.MPG321UR_QD:
				case MonitorFactory.ModelType.MAG2732:
				case MonitorFactory.ModelType.MAG321QR:
				case MonitorFactory.ModelType.MAG274QRX:
				case MonitorFactory.ModelType.MAG245R2:
				case MonitorFactory.ModelType.MAG275R2:
				case MonitorFactory.ModelType.MAG274CP:
				case MonitorFactory.ModelType.MAG281URF:
				case MonitorFactory.ModelType.MAG281URV:
				case MonitorFactory.ModelType.MPG273CQR_QD:
				case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
				case MonitorFactory.ModelType.MAG401QR:
				case MonitorFactory.ModelType.MAG321QR_QD:
				case MonitorFactory.ModelType.MAG275CQRXF:
				case MonitorFactory.ModelType.MEG342C_QD_OLED:
				case MonitorFactory.ModelType.MAG325CQRXF:
				case MonitorFactory.ModelType.MAG325CQRF_QD:
				case MonitorFactory.ModelType.MAG275CQRF_QD:
				case MonitorFactory.ModelType.MAG323UPF:
				case MonitorFactory.ModelType.MAG274UPF:
				case MonitorFactory.ModelType.MAG322UPF:
				case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
				case MonitorFactory.ModelType.MAG274QRF_QD_E2:
				case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
				case MonitorFactory.ModelType.MPG274URF_QD:
				case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
				case MonitorFactory.ModelType.MPG321URX_QD_OLED:
				case MonitorFactory.ModelType.MPG275CQRXF:
				case MonitorFactory.ModelType.MPG325CQRXF:
				case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
				case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
				case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
				case MonitorFactory.ModelType.MPG345CQR_QD:
				case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
				case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
				case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
				case MonitorFactory.ModelType.MPG322URX_QD_OLED:
				case MonitorFactory.ModelType.MPG272URX_QD_OLED:
				case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
				case MonitorFactory.ModelType.MAG322URDFE16:
				case MonitorFactory.ModelType.MAG272URDFE16:
				case MonitorFactory.ModelType.MPG346CQRFX24:
				case MonitorFactory.ModelType.MPG274URDFWE16M:
				case MonitorFactory.ModelType.MPG242RX60N:
					profileInfo.Gaming.Nightvision.CmdValue = 4;
					profileInfo.Gaming.ResponseTime.CmdValue = 1;
					break;
				default:
					profileInfo.Gaming.ResponseTime.CmdValue = 0;
					break;
				}
				break;
			case ModeType.Racing:
				profileInfo.Gaming.Mode.CmdValue = 2;
				profileInfo.Gaming.BlackEqualizer.CmdValue = 10;
				profileInfo.Perfessional.ImageAntiBlur.CmdValue = 0;
				profileInfo.Perfessional.ContrastEnhance.CmdValue = 4;
				profileInfo.Image.Sharpness.CmdValue = 0;
				profileInfo.Image.ColorTemperauter.CmdValue = 1;
				profileInfo.PIPPBP.PIPSize.CmdValue = 2;
				switch (model)
				{
				case MonitorFactory.ModelType.MAG325CQRF_QD:
				case MonitorFactory.ModelType.MAG275CQRF_QD:
					profileInfo.Image.Brightness.CmdValue = 65;
					profileInfo.Image.Contrast.CmdValue = 80;
					break;
				case MonitorFactory.ModelType.MAG325CQRXF:
					profileInfo.Image.Brightness.CmdValue = 35;
					profileInfo.Image.Contrast.CmdValue = 80;
					break;
				case MonitorFactory.ModelType.MPG274URF_QD:
					profileInfo.Image.Brightness.CmdValue = 30;
					profileInfo.Image.Contrast.CmdValue = 80;
					break;
				case MonitorFactory.ModelType.MPG321UR_QD:
				case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
					profileInfo.Image.Brightness.CmdValue = 5;
					profileInfo.Image.Contrast.CmdValue = 80;
					break;
				case MonitorFactory.ModelType.MPG273CQRX_QD:
				case MonitorFactory.ModelType.MPG343CQR:
				case MonitorFactory.ModelType.MPG321QRF_QD:
				case MonitorFactory.ModelType.MAG275CQRXF:
					profileInfo.Image.Brightness.CmdValue = 15;
					profileInfo.Image.Contrast.CmdValue = 80;
					break;
				case MonitorFactory.ModelType.MAG272URDFE16:
					if (UARTVersion >= 21)
					{
						profileInfo.Image.Brightness.CmdValue = 85;
					}
					else
					{
						profileInfo.Image.Brightness.CmdValue = 20;
					}
					profileInfo.Image.Contrast.CmdValue = 80;
					break;
				case MonitorFactory.ModelType.MPG274URDFWE16M:
					profileInfo.Image.Brightness.CmdValue = 10;
					profileInfo.Image.Contrast.CmdValue = 80;
					break;
				default:
					profileInfo.Image.Brightness.CmdValue = 85;
					profileInfo.Image.Contrast.CmdValue = 80;
					break;
				}
				switch (model)
				{
				case MonitorFactory.ModelType.MAG321CURV:
				case MonitorFactory.ModelType.MAG322CQRV:
					profileInfo.Gaming.Nightvision.CmdValue = 4;
					profileInfo.Gaming.ResponseTime.CmdValue = 1;
					break;
				case MonitorFactory.ModelType.MPG341CQR:
				case MonitorFactory.ModelType.MPG341CQRV:
				case MonitorFactory.ModelType.MAG251RX:
				case MonitorFactory.ModelType.MAG271QR:
				case MonitorFactory.ModelType.MAG272CRX:
				case MonitorFactory.ModelType.MAG272CQR:
				case MonitorFactory.ModelType.MAG272R:
				case MonitorFactory.ModelType.MAG272QR:
				case MonitorFactory.ModelType.MAG322CQR:
				case MonitorFactory.ModelType.MAG322CR:
				case MonitorFactory.ModelType.MAG272C:
				case MonitorFactory.ModelType.MAG272:
				case MonitorFactory.ModelType.MAG270CR:
				case MonitorFactory.ModelType.MAG272QP:
				case MonitorFactory.ModelType.MAG272CR:
				case MonitorFactory.ModelType.MAG322C:
				case MonitorFactory.ModelType.MAG301CR:
				case MonitorFactory.ModelType.MAG273:
				case MonitorFactory.ModelType.MAG273R:
				case MonitorFactory.ModelType.MAG240CR:
				case MonitorFactory.ModelType.MAG274:
				case MonitorFactory.ModelType.MAG274R:
				case MonitorFactory.ModelType.MPG273CQR:
				case MonitorFactory.ModelType.MPG273CQRX_QD:
				case MonitorFactory.ModelType.MPG323CQR:
				case MonitorFactory.ModelType.MAG271VCR:
				case MonitorFactory.ModelType.MAG273CQR:
				case MonitorFactory.ModelType.MPG343CQR:
				case MonitorFactory.ModelType.MAG274QRF:
				case MonitorFactory.ModelType.MAG274QRF_QD:
				case MonitorFactory.ModelType.AG321CR:
				case MonitorFactory.ModelType.AG321CQR:
				case MonitorFactory.ModelType.MAG324CP:
				case MonitorFactory.ModelType.PAG304CR2:
				case MonitorFactory.ModelType.MAG272CQP:
				case MonitorFactory.ModelType.MAG322CQP:
				case MonitorFactory.ModelType.MAG301RF:
				case MonitorFactory.ModelType.MAG245R:
				case MonitorFactory.ModelType.MAG275R:
				case MonitorFactory.ModelType.MPG341QR:
				case MonitorFactory.ModelType.MAG273R2:
				case MonitorFactory.ModelType.MAG301CR3:
				case MonitorFactory.ModelType.MAG274R2:
				case MonitorFactory.ModelType.MAG2742:
				case MonitorFactory.ModelType.MPG321QRF_QD:
				case MonitorFactory.ModelType.MPG321UR_QD:
				case MonitorFactory.ModelType.MAG2732:
				case MonitorFactory.ModelType.MAG321QR:
				case MonitorFactory.ModelType.MAG274QRX:
				case MonitorFactory.ModelType.MAG245R2:
				case MonitorFactory.ModelType.MAG275R2:
				case MonitorFactory.ModelType.MAG274CP:
				case MonitorFactory.ModelType.MAG281URF:
				case MonitorFactory.ModelType.MAG281URV:
				case MonitorFactory.ModelType.MPG273CQR_QD:
				case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
				case MonitorFactory.ModelType.MAG401QR:
				case MonitorFactory.ModelType.MAG321QR_QD:
				case MonitorFactory.ModelType.MAG275CQRXF:
				case MonitorFactory.ModelType.MEG342C_QD_OLED:
				case MonitorFactory.ModelType.MAG325CQRXF:
				case MonitorFactory.ModelType.MAG325CQRF_QD:
				case MonitorFactory.ModelType.MAG275CQRF_QD:
				case MonitorFactory.ModelType.MAG323UPF:
				case MonitorFactory.ModelType.MAG274UPF:
				case MonitorFactory.ModelType.MAG322UPF:
				case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
				case MonitorFactory.ModelType.MAG274QRF_QD_E2:
				case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
				case MonitorFactory.ModelType.MPG274URF_QD:
				case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
				case MonitorFactory.ModelType.MPG321URX_QD_OLED:
				case MonitorFactory.ModelType.MPG275CQRXF:
				case MonitorFactory.ModelType.MPG325CQRXF:
				case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
				case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
				case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
				case MonitorFactory.ModelType.MPG345CQR_QD:
				case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
				case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
				case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
				case MonitorFactory.ModelType.MPG322URX_QD_OLED:
				case MonitorFactory.ModelType.MPG272URX_QD_OLED:
				case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
				case MonitorFactory.ModelType.MAG322URDFE16:
				case MonitorFactory.ModelType.MAG272URDFE16:
				case MonitorFactory.ModelType.MPG346CQRFX24:
				case MonitorFactory.ModelType.MPG274URDFWE16M:
				case MonitorFactory.ModelType.MPG242RX60N:
					profileInfo.Gaming.Nightvision.CmdValue = 1;
					profileInfo.Gaming.ResponseTime.CmdValue = 1;
					break;
				default:
					profileInfo.Gaming.ResponseTime.CmdValue = 0;
					break;
				}
				break;
			case ModeType.RTS:
				profileInfo.Gaming.Mode.CmdValue = 3;
				profileInfo.Gaming.BlackEqualizer.CmdValue = 9;
				profileInfo.Perfessional.ImageAntiBlur.CmdValue = 0;
				profileInfo.Perfessional.ContrastEnhance.CmdValue = 1;
				profileInfo.Image.Sharpness.CmdValue = 4;
				profileInfo.Image.ColorTemperauter.CmdValue = 1;
				profileInfo.PIPPBP.PIPSize.CmdValue = 2;
				switch (model)
				{
				case MonitorFactory.ModelType.MAG325CQRXF:
					profileInfo.Image.Brightness.CmdValue = 35;
					profileInfo.Image.Contrast.CmdValue = 80;
					break;
				case MonitorFactory.ModelType.MPG274URF_QD:
					profileInfo.Image.Brightness.CmdValue = 30;
					profileInfo.Image.Contrast.CmdValue = 80;
					break;
				case MonitorFactory.ModelType.MAG325CQRF_QD:
				case MonitorFactory.ModelType.MAG275CQRF_QD:
					profileInfo.Image.Brightness.CmdValue = 65;
					profileInfo.Image.Contrast.CmdValue = 80;
					break;
				case MonitorFactory.ModelType.MPG321UR_QD:
				case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
					profileInfo.Image.Brightness.CmdValue = 5;
					profileInfo.Image.Contrast.CmdValue = 80;
					break;
				case MonitorFactory.ModelType.MPG273CQRX_QD:
				case MonitorFactory.ModelType.MPG343CQR:
				case MonitorFactory.ModelType.MPG321QRF_QD:
				case MonitorFactory.ModelType.MAG275CQRXF:
					profileInfo.Image.Brightness.CmdValue = 15;
					profileInfo.Image.Contrast.CmdValue = 80;
					break;
				case MonitorFactory.ModelType.MAG272URDFE16:
					if (UARTVersion >= 21)
					{
						profileInfo.Image.Brightness.CmdValue = 80;
					}
					else
					{
						profileInfo.Image.Brightness.CmdValue = 20;
					}
					profileInfo.Image.Contrast.CmdValue = 80;
					break;
				case MonitorFactory.ModelType.MPG274URDFWE16M:
					profileInfo.Image.Brightness.CmdValue = 10;
					profileInfo.Image.Contrast.CmdValue = 80;
					break;
				default:
					profileInfo.Image.Brightness.CmdValue = 80;
					profileInfo.Image.Contrast.CmdValue = 80;
					break;
				}
				switch (model)
				{
				case MonitorFactory.ModelType.MAG321CURV:
				case MonitorFactory.ModelType.MAG322CQRV:
				case MonitorFactory.ModelType.MPG341CQR:
				case MonitorFactory.ModelType.MPG341CQRV:
				case MonitorFactory.ModelType.MAG251RX:
				case MonitorFactory.ModelType.MAG271QR:
				case MonitorFactory.ModelType.MAG272CRX:
				case MonitorFactory.ModelType.MAG272CQR:
				case MonitorFactory.ModelType.MAG272R:
				case MonitorFactory.ModelType.MAG272QR:
				case MonitorFactory.ModelType.MAG322CQR:
				case MonitorFactory.ModelType.MAG322CR:
				case MonitorFactory.ModelType.MAG272C:
				case MonitorFactory.ModelType.MAG272:
				case MonitorFactory.ModelType.MAG270CR:
				case MonitorFactory.ModelType.MAG272QP:
				case MonitorFactory.ModelType.MAG272CR:
				case MonitorFactory.ModelType.MAG322C:
				case MonitorFactory.ModelType.MAG301CR:
				case MonitorFactory.ModelType.MAG273:
				case MonitorFactory.ModelType.MAG273R:
				case MonitorFactory.ModelType.MAG240CR:
				case MonitorFactory.ModelType.MAG274:
				case MonitorFactory.ModelType.MAG274R:
				case MonitorFactory.ModelType.MPG273CQR:
				case MonitorFactory.ModelType.MPG273CQRX_QD:
				case MonitorFactory.ModelType.MPG323CQR:
				case MonitorFactory.ModelType.MAG271VCR:
				case MonitorFactory.ModelType.MAG273CQR:
				case MonitorFactory.ModelType.MPG343CQR:
				case MonitorFactory.ModelType.MAG274QRF:
				case MonitorFactory.ModelType.MAG274QRF_QD:
				case MonitorFactory.ModelType.AG321CR:
				case MonitorFactory.ModelType.AG321CQR:
				case MonitorFactory.ModelType.MAG324CP:
				case MonitorFactory.ModelType.PAG304CR2:
				case MonitorFactory.ModelType.MAG272CQP:
				case MonitorFactory.ModelType.MAG322CQP:
				case MonitorFactory.ModelType.MAG301RF:
				case MonitorFactory.ModelType.MAG245R:
				case MonitorFactory.ModelType.MAG275R:
				case MonitorFactory.ModelType.MPG341QR:
				case MonitorFactory.ModelType.MAG273R2:
				case MonitorFactory.ModelType.MAG301CR3:
				case MonitorFactory.ModelType.MAG274R2:
				case MonitorFactory.ModelType.MAG2742:
				case MonitorFactory.ModelType.MPG321QRF_QD:
				case MonitorFactory.ModelType.MPG321UR_QD:
				case MonitorFactory.ModelType.MAG2732:
				case MonitorFactory.ModelType.MAG321QR:
				case MonitorFactory.ModelType.MAG274QRX:
				case MonitorFactory.ModelType.MAG245R2:
				case MonitorFactory.ModelType.MAG275R2:
				case MonitorFactory.ModelType.MAG274CP:
				case MonitorFactory.ModelType.MAG281URF:
				case MonitorFactory.ModelType.MAG281URV:
				case MonitorFactory.ModelType.MPG273CQR_QD:
				case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
				case MonitorFactory.ModelType.MAG401QR:
				case MonitorFactory.ModelType.MAG321QR_QD:
				case MonitorFactory.ModelType.MAG275CQRXF:
				case MonitorFactory.ModelType.MEG342C_QD_OLED:
				case MonitorFactory.ModelType.MAG325CQRXF:
				case MonitorFactory.ModelType.MAG325CQRF_QD:
				case MonitorFactory.ModelType.MAG275CQRF_QD:
				case MonitorFactory.ModelType.MAG323UPF:
				case MonitorFactory.ModelType.MAG274UPF:
				case MonitorFactory.ModelType.MAG322UPF:
				case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
				case MonitorFactory.ModelType.MAG274QRF_QD_E2:
				case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
				case MonitorFactory.ModelType.MPG274URF_QD:
				case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
				case MonitorFactory.ModelType.MPG321URX_QD_OLED:
				case MonitorFactory.ModelType.MPG275CQRXF:
				case MonitorFactory.ModelType.MPG325CQRXF:
				case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
				case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
				case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
				case MonitorFactory.ModelType.MPG345CQR_QD:
				case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
				case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
				case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
				case MonitorFactory.ModelType.MPG322URX_QD_OLED:
				case MonitorFactory.ModelType.MPG272URX_QD_OLED:
				case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
				case MonitorFactory.ModelType.MAG322URDFE16:
				case MonitorFactory.ModelType.MAG272URDFE16:
				case MonitorFactory.ModelType.MPG346CQRFX24:
				case MonitorFactory.ModelType.MPG274URDFWE16M:
				case MonitorFactory.ModelType.MPG242RX60N:
					profileInfo.Gaming.Nightvision.CmdValue = 0;
					profileInfo.Gaming.ResponseTime.CmdValue = 1;
					break;
				default:
					profileInfo.Gaming.ResponseTime.CmdValue = 0;
					break;
				}
				break;
			case ModeType.RPG:
				profileInfo.Gaming.Mode.CmdValue = 4;
				profileInfo.Gaming.BlackEqualizer.CmdValue = 9;
				profileInfo.Gaming.AdaptiveSync.CmdValue = 1;
				profileInfo.Perfessional.ImageAntiBlur.CmdValue = 0;
				profileInfo.Perfessional.ContrastEnhance.CmdValue = 1;
				profileInfo.Image.Sharpness.CmdValue = 2;
				profileInfo.Image.ColorTemperauter.CmdValue = 1;
				profileInfo.PIPPBP.PIPSize.CmdValue = 2;
				switch (model)
				{
				case MonitorFactory.ModelType.MPG321UR_QD:
				case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
					profileInfo.Image.Brightness.CmdValue = 15;
					profileInfo.Image.Contrast.CmdValue = 60;
					break;
				case MonitorFactory.ModelType.MPG343CQR:
					profileInfo.Image.Brightness.CmdValue = 20;
					profileInfo.Image.Contrast.CmdValue = 60;
					break;
				case MonitorFactory.ModelType.MPG273CQRX_QD:
				case MonitorFactory.ModelType.MAG275CQRXF:
					profileInfo.Image.Brightness.CmdValue = 25;
					profileInfo.Image.Contrast.CmdValue = 60;
					break;
				case MonitorFactory.ModelType.MAG272URDFE16:
					if (UARTVersion >= 21)
					{
						profileInfo.Image.Brightness.CmdValue = 80;
					}
					else
					{
						profileInfo.Image.Brightness.CmdValue = 30;
					}
					profileInfo.Image.Contrast.CmdValue = 60;
					break;
				case MonitorFactory.ModelType.MPG321QRF_QD:
					profileInfo.Image.Brightness.CmdValue = 30;
					profileInfo.Image.Contrast.CmdValue = 60;
					break;
				case MonitorFactory.ModelType.MAG325CQRXF:
					profileInfo.Image.Brightness.CmdValue = 60;
					profileInfo.Image.Contrast.CmdValue = 60;
					break;
				case MonitorFactory.ModelType.MPG274URF_QD:
					profileInfo.Image.Brightness.CmdValue = 40;
					profileInfo.Image.Contrast.CmdValue = 60;
					break;
				case MonitorFactory.ModelType.MPG274URDFWE16M:
					profileInfo.Image.Brightness.CmdValue = 10;
					profileInfo.Image.Contrast.CmdValue = 60;
					break;
				default:
					profileInfo.Image.Brightness.CmdValue = 80;
					profileInfo.Image.Contrast.CmdValue = 60;
					break;
				}
				switch (model)
				{
				case MonitorFactory.ModelType.MAG321CURV:
				case MonitorFactory.ModelType.MAG322CQRV:
				case MonitorFactory.ModelType.MPG341CQR:
				case MonitorFactory.ModelType.MPG341CQRV:
				case MonitorFactory.ModelType.MAG251RX:
				case MonitorFactory.ModelType.MAG271QR:
				case MonitorFactory.ModelType.MAG272CRX:
				case MonitorFactory.ModelType.MAG272CQR:
				case MonitorFactory.ModelType.MAG272R:
				case MonitorFactory.ModelType.MAG272QR:
				case MonitorFactory.ModelType.MAG322CQR:
				case MonitorFactory.ModelType.MAG322CR:
				case MonitorFactory.ModelType.MAG272C:
				case MonitorFactory.ModelType.MAG272:
				case MonitorFactory.ModelType.MAG270CR:
				case MonitorFactory.ModelType.MAG272QP:
				case MonitorFactory.ModelType.MAG272CR:
				case MonitorFactory.ModelType.MAG322C:
				case MonitorFactory.ModelType.MAG301CR:
				case MonitorFactory.ModelType.MAG273:
				case MonitorFactory.ModelType.MAG273R:
				case MonitorFactory.ModelType.MAG240CR:
				case MonitorFactory.ModelType.MAG274:
				case MonitorFactory.ModelType.MAG274R:
				case MonitorFactory.ModelType.MPG273CQR:
				case MonitorFactory.ModelType.MPG273CQRX_QD:
				case MonitorFactory.ModelType.MPG323CQR:
				case MonitorFactory.ModelType.MAG271VCR:
				case MonitorFactory.ModelType.MAG273CQR:
				case MonitorFactory.ModelType.MPG343CQR:
				case MonitorFactory.ModelType.MAG274QRF:
				case MonitorFactory.ModelType.MAG274QRF_QD:
				case MonitorFactory.ModelType.AG321CR:
				case MonitorFactory.ModelType.AG321CQR:
				case MonitorFactory.ModelType.MAG324CP:
				case MonitorFactory.ModelType.PAG304CR2:
				case MonitorFactory.ModelType.MAG272CQP:
				case MonitorFactory.ModelType.MAG322CQP:
				case MonitorFactory.ModelType.MAG301RF:
				case MonitorFactory.ModelType.MAG245R:
				case MonitorFactory.ModelType.MAG275R:
				case MonitorFactory.ModelType.MPG341QR:
				case MonitorFactory.ModelType.MAG273R2:
				case MonitorFactory.ModelType.MAG301CR3:
				case MonitorFactory.ModelType.MAG274R2:
				case MonitorFactory.ModelType.MAG2742:
				case MonitorFactory.ModelType.MPG321QRF_QD:
				case MonitorFactory.ModelType.MPG321UR_QD:
				case MonitorFactory.ModelType.MAG2732:
				case MonitorFactory.ModelType.MAG321QR:
				case MonitorFactory.ModelType.MAG274QRX:
				case MonitorFactory.ModelType.MAG245R2:
				case MonitorFactory.ModelType.MAG275R2:
				case MonitorFactory.ModelType.MAG274CP:
				case MonitorFactory.ModelType.MAG281URF:
				case MonitorFactory.ModelType.MAG281URV:
				case MonitorFactory.ModelType.MPG273CQR_QD:
				case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
				case MonitorFactory.ModelType.MAG401QR:
				case MonitorFactory.ModelType.MAG321QR_QD:
				case MonitorFactory.ModelType.MAG275CQRXF:
				case MonitorFactory.ModelType.MEG342C_QD_OLED:
				case MonitorFactory.ModelType.MAG325CQRXF:
				case MonitorFactory.ModelType.MAG325CQRF_QD:
				case MonitorFactory.ModelType.MAG275CQRF_QD:
				case MonitorFactory.ModelType.MAG323UPF:
				case MonitorFactory.ModelType.MAG274UPF:
				case MonitorFactory.ModelType.MAG322UPF:
				case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
				case MonitorFactory.ModelType.MAG274QRF_QD_E2:
				case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
				case MonitorFactory.ModelType.MPG274URF_QD:
				case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
				case MonitorFactory.ModelType.MPG321URX_QD_OLED:
				case MonitorFactory.ModelType.MPG275CQRXF:
				case MonitorFactory.ModelType.MPG325CQRXF:
				case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
				case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
				case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
				case MonitorFactory.ModelType.MPG345CQR_QD:
				case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
				case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
				case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
				case MonitorFactory.ModelType.MPG322URX_QD_OLED:
				case MonitorFactory.ModelType.MPG272URX_QD_OLED:
				case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
				case MonitorFactory.ModelType.MAG322URDFE16:
				case MonitorFactory.ModelType.MAG272URDFE16:
				case MonitorFactory.ModelType.MPG346CQRFX24:
				case MonitorFactory.ModelType.MPG274URDFWE16M:
				case MonitorFactory.ModelType.MPG242RX60N:
					profileInfo.Gaming.Nightvision.CmdValue = 0;
					profileInfo.Gaming.ResponseTime.CmdValue = 1;
					break;
				default:
					profileInfo.Gaming.ResponseTime.CmdValue = 0;
					break;
				}
				break;
			case ModeType.Designer:
				profileInfo.Perfessional.Mode.CmdValue = 3;
				profileInfo.Gaming.BlackEqualizer.CmdValue = 7;
				profileInfo.Perfessional.ImageAntiBlur.CmdValue = 0;
				profileInfo.Perfessional.ContrastEnhance.CmdValue = 0;
				profileInfo.Image.Sharpness.CmdValue = 0;
				profileInfo.Image.ColorTemperauter.CmdValue = 1;
				profileInfo.PIPPBP.PIPSize.CmdValue = 2;
				switch (model)
				{
				case MonitorFactory.ModelType.MPG321UR_QD:
				case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
					profileInfo.Image.Brightness.CmdValue = 5;
					profileInfo.Image.Contrast.CmdValue = 100;
					break;
				case MonitorFactory.ModelType.MPG273CQRX_QD:
				case MonitorFactory.ModelType.MPG343CQR:
				case MonitorFactory.ModelType.MPG321QRF_QD:
				case MonitorFactory.ModelType.MAG275CQRXF:
					profileInfo.Image.Brightness.CmdValue = 15;
					profileInfo.Image.Contrast.CmdValue = 100;
					break;
				case MonitorFactory.ModelType.MAG325CQRXF:
					profileInfo.Image.Brightness.CmdValue = 35;
					profileInfo.Image.Contrast.CmdValue = 100;
					break;
				case MonitorFactory.ModelType.MPG274URF_QD:
					profileInfo.Image.Brightness.CmdValue = 30;
					profileInfo.Image.Contrast.CmdValue = 100;
					break;
				case MonitorFactory.ModelType.MAG272URDFE16:
					if (UARTVersion >= 21)
					{
						profileInfo.Image.Brightness.CmdValue = 55;
					}
					else
					{
						profileInfo.Image.Brightness.CmdValue = 20;
					}
					profileInfo.Image.Contrast.CmdValue = 100;
					break;
				case MonitorFactory.ModelType.MPG274URDFWE16M:
					profileInfo.Image.Brightness.CmdValue = 10;
					profileInfo.Image.Contrast.CmdValue = 100;
					break;
				default:
					profileInfo.Image.Brightness.CmdValue = 55;
					profileInfo.Image.Contrast.CmdValue = 100;
					break;
				}
				switch (model)
				{
				case MonitorFactory.ModelType.MAG321CURV:
				case MonitorFactory.ModelType.MAG322CQRV:
				case MonitorFactory.ModelType.MPG341CQR:
				case MonitorFactory.ModelType.MPG341CQRV:
				case MonitorFactory.ModelType.MAG251RX:
				case MonitorFactory.ModelType.MAG271QR:
				case MonitorFactory.ModelType.MAG272CRX:
				case MonitorFactory.ModelType.MAG272CQR:
				case MonitorFactory.ModelType.MAG272R:
				case MonitorFactory.ModelType.MAG272QR:
				case MonitorFactory.ModelType.MAG322CQR:
				case MonitorFactory.ModelType.MAG322CR:
				case MonitorFactory.ModelType.MAG272C:
				case MonitorFactory.ModelType.MAG272:
				case MonitorFactory.ModelType.MAG270CR:
				case MonitorFactory.ModelType.MAG272QP:
				case MonitorFactory.ModelType.MAG272CR:
				case MonitorFactory.ModelType.MAG322C:
				case MonitorFactory.ModelType.MAG301CR:
				case MonitorFactory.ModelType.MAG273:
				case MonitorFactory.ModelType.MAG273R:
				case MonitorFactory.ModelType.MAG240CR:
				case MonitorFactory.ModelType.MAG274:
				case MonitorFactory.ModelType.MAG274R:
				case MonitorFactory.ModelType.MPG273CQR:
				case MonitorFactory.ModelType.MPG273CQRX_QD:
				case MonitorFactory.ModelType.MPG323CQR:
				case MonitorFactory.ModelType.MAG271VCR:
				case MonitorFactory.ModelType.MAG273CQR:
				case MonitorFactory.ModelType.MPG343CQR:
				case MonitorFactory.ModelType.MAG274QRF:
				case MonitorFactory.ModelType.MAG274QRF_QD:
				case MonitorFactory.ModelType.AG321CR:
				case MonitorFactory.ModelType.AG321CQR:
				case MonitorFactory.ModelType.MAG324CP:
				case MonitorFactory.ModelType.PAG304CR2:
				case MonitorFactory.ModelType.MAG272CQP:
				case MonitorFactory.ModelType.MAG322CQP:
				case MonitorFactory.ModelType.MAG301RF:
				case MonitorFactory.ModelType.MAG245R:
				case MonitorFactory.ModelType.MAG275R:
				case MonitorFactory.ModelType.MPG341QR:
				case MonitorFactory.ModelType.MAG273R2:
				case MonitorFactory.ModelType.MAG301CR3:
				case MonitorFactory.ModelType.MAG274R2:
				case MonitorFactory.ModelType.MAG2742:
				case MonitorFactory.ModelType.MPG321QRF_QD:
				case MonitorFactory.ModelType.MPG321UR_QD:
				case MonitorFactory.ModelType.MAG2732:
				case MonitorFactory.ModelType.MAG321QR:
				case MonitorFactory.ModelType.MAG274QRX:
				case MonitorFactory.ModelType.MAG245R2:
				case MonitorFactory.ModelType.MAG275R2:
				case MonitorFactory.ModelType.MAG274CP:
				case MonitorFactory.ModelType.MAG281URF:
				case MonitorFactory.ModelType.MAG281URV:
				case MonitorFactory.ModelType.MPG273CQR_QD:
				case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
				case MonitorFactory.ModelType.MAG401QR:
				case MonitorFactory.ModelType.MAG321QR_QD:
				case MonitorFactory.ModelType.MAG275CQRXF:
				case MonitorFactory.ModelType.MEG342C_QD_OLED:
				case MonitorFactory.ModelType.MAG325CQRXF:
				case MonitorFactory.ModelType.MAG325CQRF_QD:
				case MonitorFactory.ModelType.MAG275CQRF_QD:
				case MonitorFactory.ModelType.MAG323UPF:
				case MonitorFactory.ModelType.MAG274UPF:
				case MonitorFactory.ModelType.MAG322UPF:
				case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
				case MonitorFactory.ModelType.MAG274QRF_QD_E2:
				case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
				case MonitorFactory.ModelType.MPG274URF_QD:
				case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
				case MonitorFactory.ModelType.MPG321URX_QD_OLED:
				case MonitorFactory.ModelType.MPG275CQRXF:
				case MonitorFactory.ModelType.MPG325CQRXF:
				case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
				case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
				case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
				case MonitorFactory.ModelType.MPG345CQR_QD:
				case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
				case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
				case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
				case MonitorFactory.ModelType.MPG322URX_QD_OLED:
				case MonitorFactory.ModelType.MPG272URX_QD_OLED:
				case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
				case MonitorFactory.ModelType.MAG322URDFE16:
				case MonitorFactory.ModelType.MAG272URDFE16:
				case MonitorFactory.ModelType.MPG346CQRFX24:
				case MonitorFactory.ModelType.MPG274URDFWE16M:
				case MonitorFactory.ModelType.MPG242RX60N:
					profileInfo.Gaming.Nightvision.CmdValue = 0;
					profileInfo.Gaming.ResponseTime.CmdValue = 1;
					break;
				default:
					profileInfo.Gaming.ResponseTime.CmdValue = 0;
					break;
				}
				break;
			case ModeType.Reader:
				profileInfo.Perfessional.Mode.CmdValue = 1;
				profileInfo.Gaming.BlackEqualizer.CmdValue = 10;
				profileInfo.Perfessional.ImageAntiBlur.CmdValue = 0;
				profileInfo.Perfessional.ContrastEnhance.CmdValue = 0;
				profileInfo.Image.ColorTemperauter.CmdValue = 1;
				profileInfo.Image.Sharpness.CmdValue = 3;
				profileInfo.Perfessional.EyeCare.CmdValue = 1;
				profileInfo.PIPPBP.PIPSize.CmdValue = 2;
				switch (model)
				{
				case MonitorFactory.ModelType.MPG273CQRX_QD:
				case MonitorFactory.ModelType.MPG321UR_QD:
				case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
					profileInfo.Image.Brightness.CmdValue = 15;
					profileInfo.Image.Contrast.CmdValue = 60;
					break;
				case MonitorFactory.ModelType.MPG343CQR:
					profileInfo.Image.Brightness.CmdValue = 20;
					profileInfo.Image.Contrast.CmdValue = 60;
					break;
				case MonitorFactory.ModelType.MAG275CQRXF:
					profileInfo.Image.Brightness.CmdValue = 25;
					profileInfo.Image.Contrast.CmdValue = 60;
					break;
				case MonitorFactory.ModelType.MPG321QRF_QD:
					profileInfo.Image.Brightness.CmdValue = 35;
					profileInfo.Image.Contrast.CmdValue = 60;
					break;
				case MonitorFactory.ModelType.MPG274URF_QD:
					profileInfo.Image.Brightness.CmdValue = 40;
					profileInfo.Image.Contrast.CmdValue = 60;
					break;
				case MonitorFactory.ModelType.MAG272URDFE16:
					if (UARTVersion >= 21)
					{
						profileInfo.Image.Brightness.CmdValue = 60;
					}
					else
					{
						profileInfo.Image.Brightness.CmdValue = 30;
					}
					profileInfo.Image.Contrast.CmdValue = 60;
					break;
				case MonitorFactory.ModelType.MPG274URDFWE16M:
					profileInfo.Image.Brightness.CmdValue = 10;
					profileInfo.Image.Contrast.CmdValue = 60;
					break;
				default:
					profileInfo.Image.Brightness.CmdValue = 60;
					profileInfo.Image.Contrast.CmdValue = 60;
					break;
				}
				switch (model)
				{
				case MonitorFactory.ModelType.MAG321CURV:
				case MonitorFactory.ModelType.MAG322CQRV:
				case MonitorFactory.ModelType.MPG341CQR:
				case MonitorFactory.ModelType.MPG341CQRV:
				case MonitorFactory.ModelType.MAG251RX:
				case MonitorFactory.ModelType.MAG271QR:
				case MonitorFactory.ModelType.MAG272CRX:
				case MonitorFactory.ModelType.MAG272CQR:
				case MonitorFactory.ModelType.MAG272R:
				case MonitorFactory.ModelType.MAG272QR:
				case MonitorFactory.ModelType.MAG322CQR:
				case MonitorFactory.ModelType.MAG322CR:
				case MonitorFactory.ModelType.MAG272C:
				case MonitorFactory.ModelType.MAG272:
				case MonitorFactory.ModelType.MAG270CR:
				case MonitorFactory.ModelType.MAG272QP:
				case MonitorFactory.ModelType.MAG272CR:
				case MonitorFactory.ModelType.MAG322C:
				case MonitorFactory.ModelType.MAG301CR:
				case MonitorFactory.ModelType.MAG273:
				case MonitorFactory.ModelType.MAG273R:
				case MonitorFactory.ModelType.MAG240CR:
				case MonitorFactory.ModelType.MAG274:
				case MonitorFactory.ModelType.MAG274R:
				case MonitorFactory.ModelType.MPG273CQR:
				case MonitorFactory.ModelType.MPG273CQRX_QD:
				case MonitorFactory.ModelType.MPG323CQR:
				case MonitorFactory.ModelType.MAG271VCR:
				case MonitorFactory.ModelType.MAG273CQR:
				case MonitorFactory.ModelType.MPG343CQR:
				case MonitorFactory.ModelType.MAG274QRF:
				case MonitorFactory.ModelType.MAG274QRF_QD:
				case MonitorFactory.ModelType.AG321CR:
				case MonitorFactory.ModelType.AG321CQR:
				case MonitorFactory.ModelType.MAG324CP:
				case MonitorFactory.ModelType.PAG304CR2:
				case MonitorFactory.ModelType.MAG272CQP:
				case MonitorFactory.ModelType.MAG322CQP:
				case MonitorFactory.ModelType.MAG301RF:
				case MonitorFactory.ModelType.MAG245R:
				case MonitorFactory.ModelType.MAG275R:
				case MonitorFactory.ModelType.MPG341QR:
				case MonitorFactory.ModelType.MAG273R2:
				case MonitorFactory.ModelType.MAG301CR3:
				case MonitorFactory.ModelType.MAG274R2:
				case MonitorFactory.ModelType.MAG2742:
				case MonitorFactory.ModelType.MPG321QRF_QD:
				case MonitorFactory.ModelType.MPG321UR_QD:
				case MonitorFactory.ModelType.MAG2732:
				case MonitorFactory.ModelType.MAG321QR:
				case MonitorFactory.ModelType.MAG274QRX:
				case MonitorFactory.ModelType.MAG245R2:
				case MonitorFactory.ModelType.MAG275R2:
				case MonitorFactory.ModelType.MAG274CP:
				case MonitorFactory.ModelType.MAG281URF:
				case MonitorFactory.ModelType.MAG281URV:
				case MonitorFactory.ModelType.MPG273CQR_QD:
				case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
				case MonitorFactory.ModelType.MAG401QR:
				case MonitorFactory.ModelType.MAG321QR_QD:
				case MonitorFactory.ModelType.MAG275CQRXF:
				case MonitorFactory.ModelType.MEG342C_QD_OLED:
				case MonitorFactory.ModelType.MAG325CQRXF:
				case MonitorFactory.ModelType.MAG325CQRF_QD:
				case MonitorFactory.ModelType.MAG275CQRF_QD:
				case MonitorFactory.ModelType.MAG323UPF:
				case MonitorFactory.ModelType.MAG274UPF:
				case MonitorFactory.ModelType.MAG322UPF:
				case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
				case MonitorFactory.ModelType.MAG274QRF_QD_E2:
				case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
				case MonitorFactory.ModelType.MPG274URF_QD:
				case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
				case MonitorFactory.ModelType.MPG321URX_QD_OLED:
				case MonitorFactory.ModelType.MPG275CQRXF:
				case MonitorFactory.ModelType.MPG325CQRXF:
				case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
				case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
				case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
				case MonitorFactory.ModelType.MPG345CQR_QD:
				case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
				case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
				case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
				case MonitorFactory.ModelType.MPG322URX_QD_OLED:
				case MonitorFactory.ModelType.MPG272URX_QD_OLED:
				case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
				case MonitorFactory.ModelType.MAG322URDFE16:
				case MonitorFactory.ModelType.MAG272URDFE16:
				case MonitorFactory.ModelType.MPG346CQRFX24:
				case MonitorFactory.ModelType.MPG274URDFWE16M:
				case MonitorFactory.ModelType.MPG242RX60N:
					profileInfo.Gaming.Nightvision.CmdValue = 0;
					profileInfo.Gaming.ResponseTime.CmdValue = 1;
					break;
				default:
					profileInfo.Gaming.ResponseTime.CmdValue = 0;
					break;
				}
				break;
			case ModeType.Cinema:
				profileInfo.Perfessional.Mode.CmdValue = 2;
				profileInfo.Gaming.BlackEqualizer.CmdValue = 10;
				profileInfo.Perfessional.ImageAntiBlur.CmdValue = 0;
				profileInfo.Perfessional.ContrastEnhance.CmdValue = 1;
				profileInfo.Image.ColorTemperauter.CmdValue = 1;
				profileInfo.PIPPBP.PIPSize.CmdValue = 2;
				switch (model)
				{
				case MonitorFactory.ModelType.MAG325CQRXF:
					profileInfo.Image.Brightness.CmdValue = 40;
					profileInfo.Image.Contrast.CmdValue = 70;
					profileInfo.Perfessional.HDCR.CmdValue = 0;
					break;
				case MonitorFactory.ModelType.MPG274URF_QD:
					profileInfo.Image.Brightness.CmdValue = 35;
					profileInfo.Image.Contrast.CmdValue = 70;
					profileInfo.Perfessional.HDCR.CmdValue = 0;
					break;
				case MonitorFactory.ModelType.MAG325CQRF_QD:
				case MonitorFactory.ModelType.MAG275CQRF_QD:
					profileInfo.Image.Brightness.CmdValue = 70;
					profileInfo.Image.Contrast.CmdValue = 70;
					profileInfo.Perfessional.HDCR.CmdValue = 0;
					break;
				case MonitorFactory.ModelType.MPG321UR_QD:
				case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
					profileInfo.Image.Brightness.CmdValue = 5;
					profileInfo.Image.Contrast.CmdValue = 70;
					profileInfo.Perfessional.HDCR.CmdValue = 0;
					break;
				case MonitorFactory.ModelType.MPG273CQRX_QD:
				case MonitorFactory.ModelType.MPG343CQR:
				case MonitorFactory.ModelType.MPG321QRF_QD:
				case MonitorFactory.ModelType.MAG275CQRXF:
					profileInfo.Image.Brightness.CmdValue = 15;
					profileInfo.Image.Contrast.CmdValue = 70;
					profileInfo.Perfessional.HDCR.CmdValue = 0;
					break;
				case MonitorFactory.ModelType.MAG272URDFE16:
					if (UARTVersion >= 21)
					{
						profileInfo.Image.Brightness.CmdValue = 70;
						profileInfo.Perfessional.HDCR.CmdValue = 1;
					}
					else
					{
						profileInfo.Image.Brightness.CmdValue = 25;
						profileInfo.Perfessional.HDCR.CmdValue = 0;
					}
					profileInfo.Image.Contrast.CmdValue = 70;
					break;
				case MonitorFactory.ModelType.MPG274URDFWE16M:
					profileInfo.Image.Brightness.CmdValue = 10;
					profileInfo.Image.Contrast.CmdValue = 70;
					profileInfo.Perfessional.HDCR.CmdValue = 0;
					break;
				default:
					profileInfo.Image.Brightness.CmdValue = 70;
					profileInfo.Image.Contrast.CmdValue = 70;
					profileInfo.Perfessional.HDCR.CmdValue = 1;
					break;
				}
				switch (model)
				{
				case MonitorFactory.ModelType.MAG321CURV:
				case MonitorFactory.ModelType.MAG322CQRV:
				case MonitorFactory.ModelType.MPG341CQR:
				case MonitorFactory.ModelType.MPG341CQRV:
				case MonitorFactory.ModelType.MAG251RX:
				case MonitorFactory.ModelType.MAG271QR:
				case MonitorFactory.ModelType.MAG272CRX:
				case MonitorFactory.ModelType.MAG272CQR:
				case MonitorFactory.ModelType.MAG272R:
				case MonitorFactory.ModelType.MAG272QR:
				case MonitorFactory.ModelType.MAG322CQR:
				case MonitorFactory.ModelType.MAG322CR:
				case MonitorFactory.ModelType.MAG272C:
				case MonitorFactory.ModelType.MAG272:
				case MonitorFactory.ModelType.MAG270CR:
				case MonitorFactory.ModelType.MAG272QP:
				case MonitorFactory.ModelType.MAG272CR:
				case MonitorFactory.ModelType.MAG322C:
				case MonitorFactory.ModelType.MAG301CR:
				case MonitorFactory.ModelType.MAG273:
				case MonitorFactory.ModelType.MAG273R:
				case MonitorFactory.ModelType.MAG240CR:
				case MonitorFactory.ModelType.MAG274:
				case MonitorFactory.ModelType.MAG274R:
				case MonitorFactory.ModelType.MPG273CQR:
				case MonitorFactory.ModelType.MPG273CQRX_QD:
				case MonitorFactory.ModelType.MPG323CQR:
				case MonitorFactory.ModelType.MAG271VCR:
				case MonitorFactory.ModelType.MAG273CQR:
				case MonitorFactory.ModelType.MPG343CQR:
				case MonitorFactory.ModelType.MAG274QRF:
				case MonitorFactory.ModelType.MAG274QRF_QD:
				case MonitorFactory.ModelType.AG321CR:
				case MonitorFactory.ModelType.AG321CQR:
				case MonitorFactory.ModelType.MAG324CP:
				case MonitorFactory.ModelType.PAG304CR2:
				case MonitorFactory.ModelType.MAG272CQP:
				case MonitorFactory.ModelType.MAG322CQP:
				case MonitorFactory.ModelType.MAG301RF:
				case MonitorFactory.ModelType.MAG245R:
				case MonitorFactory.ModelType.MAG275R:
				case MonitorFactory.ModelType.MPG341QR:
				case MonitorFactory.ModelType.MAG273R2:
				case MonitorFactory.ModelType.MAG301CR3:
				case MonitorFactory.ModelType.MAG274R2:
				case MonitorFactory.ModelType.MAG2742:
				case MonitorFactory.ModelType.MPG321QRF_QD:
				case MonitorFactory.ModelType.MPG321UR_QD:
				case MonitorFactory.ModelType.MAG2732:
				case MonitorFactory.ModelType.MAG321QR:
				case MonitorFactory.ModelType.MAG274QRX:
				case MonitorFactory.ModelType.MAG245R2:
				case MonitorFactory.ModelType.MAG275R2:
				case MonitorFactory.ModelType.MAG274CP:
				case MonitorFactory.ModelType.MAG281URF:
				case MonitorFactory.ModelType.MAG281URV:
				case MonitorFactory.ModelType.MPG273CQR_QD:
				case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
				case MonitorFactory.ModelType.MAG401QR:
				case MonitorFactory.ModelType.MAG321QR_QD:
				case MonitorFactory.ModelType.MAG275CQRXF:
				case MonitorFactory.ModelType.MEG342C_QD_OLED:
				case MonitorFactory.ModelType.MAG325CQRXF:
				case MonitorFactory.ModelType.MAG325CQRF_QD:
				case MonitorFactory.ModelType.MAG275CQRF_QD:
				case MonitorFactory.ModelType.MAG323UPF:
				case MonitorFactory.ModelType.MAG274UPF:
				case MonitorFactory.ModelType.MAG322UPF:
				case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
				case MonitorFactory.ModelType.MAG274QRF_QD_E2:
				case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
				case MonitorFactory.ModelType.MPG274URF_QD:
				case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
				case MonitorFactory.ModelType.MPG321URX_QD_OLED:
				case MonitorFactory.ModelType.MPG275CQRXF:
				case MonitorFactory.ModelType.MPG325CQRXF:
				case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
				case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
				case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
				case MonitorFactory.ModelType.MPG345CQR_QD:
				case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
				case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
				case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
				case MonitorFactory.ModelType.MPG322URX_QD_OLED:
				case MonitorFactory.ModelType.MPG272URX_QD_OLED:
				case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
				case MonitorFactory.ModelType.MAG322URDFE16:
				case MonitorFactory.ModelType.MAG272URDFE16:
				case MonitorFactory.ModelType.MPG346CQRFX24:
				case MonitorFactory.ModelType.MPG274URDFWE16M:
				case MonitorFactory.ModelType.MPG242RX60N:
					profileInfo.Gaming.Nightvision.CmdValue = 4;
					profileInfo.Gaming.ResponseTime.CmdValue = 1;
					break;
				default:
					profileInfo.Gaming.ResponseTime.CmdValue = 0;
					break;
				}
				break;
			case ModeType.HDR:
				switch (model)
				{
				case MonitorFactory.ModelType.MAG274QRF:
				case MonitorFactory.ModelType.MAG274QRF_QD:
				case MonitorFactory.ModelType.MAG274R2:
				case MonitorFactory.ModelType.MAG2742:
					if (UARTVersion >= 48)
					{
						profileInfo.Perfessional.Mode.CmdValue = 4;
						profileInfo.Perfessional.ImageAntiBlur.CmdValue = 0;
						profileInfo.Perfessional.ContrastEnhance.CmdValue = 0;
						profileInfo.Image.Brightness.CmdValue = 70;
						profileInfo.Image.Contrast.CmdValue = 70;
						profileInfo.Image.Sharpness.CmdValue = 0;
						profileInfo.Perfessional.HDCR.CmdValue = 0;
						profileInfo.Image.ColorTemperauter.CmdValue = 1;
						profileInfo.Gaming.Nightvision.CmdValue = 0;
						profileInfo.Gaming.ResponseTime.CmdValue = 1;
					}
					else
					{
						profileInfo.Perfessional.Mode.CmdValue = 4;
						profileInfo.Perfessional.ImageAntiBlur.CmdValue = 0;
						profileInfo.Perfessional.ContrastEnhance.CmdValue = 2;
						profileInfo.Image.Brightness.CmdValue = 80;
						profileInfo.Image.Contrast.CmdValue = 85;
						profileInfo.Image.Sharpness.CmdValue = 3;
						profileInfo.Perfessional.HDCR.CmdValue = 0;
						profileInfo.Image.ColorTemperauter.CmdValue = 1;
						profileInfo.PIPPBP.PIPSize.CmdValue = 2;
						profileInfo.Gaming.ResponseTime.CmdValue = 0;
					}
					break;
				case MonitorFactory.ModelType.MPG273CQR:
				case MonitorFactory.ModelType.MPG323CQR:
				case MonitorFactory.ModelType.MAG273CQR:
				case MonitorFactory.ModelType.AG321CR:
				case MonitorFactory.ModelType.AG321CQR:
				case MonitorFactory.ModelType.MAG324CP:
				case MonitorFactory.ModelType.PAG304CR2:
				case MonitorFactory.ModelType.MAG301RF:
				case MonitorFactory.ModelType.MAG245R:
				case MonitorFactory.ModelType.MAG275R:
				case MonitorFactory.ModelType.MPG341QR:
				case MonitorFactory.ModelType.MAG273R2:
				case MonitorFactory.ModelType.MAG301CR3:
				case MonitorFactory.ModelType.MAG2732:
				case MonitorFactory.ModelType.MAG321QR:
				case MonitorFactory.ModelType.MAG274QRX:
				case MonitorFactory.ModelType.MAG245R2:
				case MonitorFactory.ModelType.MAG275R2:
				case MonitorFactory.ModelType.MAG274CP:
				case MonitorFactory.ModelType.MAG281URF:
				case MonitorFactory.ModelType.MAG281URV:
				case MonitorFactory.ModelType.MPG273CQR_QD:
				case MonitorFactory.ModelType.MAG401QR:
				case MonitorFactory.ModelType.MAG321QR_QD:
				case MonitorFactory.ModelType.MEG342C_QD_OLED:
				case MonitorFactory.ModelType.MAG325CQRF_QD:
				case MonitorFactory.ModelType.MAG275CQRF_QD:
				case MonitorFactory.ModelType.MAG323UPF:
				case MonitorFactory.ModelType.MAG274UPF:
				case MonitorFactory.ModelType.MAG322UPF:
				case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
				case MonitorFactory.ModelType.MAG274QRF_QD_E2:
				case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
				case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
				case MonitorFactory.ModelType.MPG321URX_QD_OLED:
				case MonitorFactory.ModelType.MPG275CQRXF:
				case MonitorFactory.ModelType.MPG325CQRXF:
				case MonitorFactory.ModelType.MPG341CQPX_QD_OLED:
				case MonitorFactory.ModelType.MAG274QRF_QD_E2_MH:
				case MonitorFactory.ModelType.MAG275CQRF_QD_E2:
				case MonitorFactory.ModelType.MPG345CQR_QD:
				case MonitorFactory.ModelType.MAG325CQRF_QD_E2:
				case MonitorFactory.ModelType.MPG491CQPX_QD_OLED:
				case MonitorFactory.ModelType.MPG321CURX_QD_OLED:
				case MonitorFactory.ModelType.MPG322URX_QD_OLED:
				case MonitorFactory.ModelType.MPG272URX_QD_OLED:
				case MonitorFactory.ModelType.MPG321URXW_QD_OLED:
				case MonitorFactory.ModelType.MAG322URDFE16:
				case MonitorFactory.ModelType.MPG346CQRFX24:
				case MonitorFactory.ModelType.MPG242RX60N:
					profileInfo.Perfessional.Mode.CmdValue = 4;
					profileInfo.Perfessional.ImageAntiBlur.CmdValue = 0;
					profileInfo.Perfessional.ContrastEnhance.CmdValue = 0;
					profileInfo.Image.Brightness.CmdValue = 70;
					profileInfo.Image.Contrast.CmdValue = 70;
					profileInfo.Image.Sharpness.CmdValue = 0;
					profileInfo.Perfessional.HDCR.CmdValue = 0;
					profileInfo.Image.ColorTemperauter.CmdValue = 1;
					profileInfo.Gaming.Nightvision.CmdValue = 0;
					profileInfo.Gaming.ResponseTime.CmdValue = 1;
					break;
				case MonitorFactory.ModelType.MAG272URDFE16:
					profileInfo.Perfessional.Mode.CmdValue = 4;
					profileInfo.Perfessional.ImageAntiBlur.CmdValue = 0;
					profileInfo.Perfessional.ContrastEnhance.CmdValue = 0;
					if (UARTVersion >= 21)
					{
						profileInfo.Image.Brightness.CmdValue = 70;
					}
					else
					{
						profileInfo.Image.Brightness.CmdValue = 25;
					}
					profileInfo.Image.Contrast.CmdValue = 70;
					profileInfo.Image.Sharpness.CmdValue = 0;
					profileInfo.Perfessional.HDCR.CmdValue = 0;
					profileInfo.Image.ColorTemperauter.CmdValue = 1;
					profileInfo.Gaming.Nightvision.CmdValue = 0;
					profileInfo.Gaming.ResponseTime.CmdValue = 1;
					break;
				case MonitorFactory.ModelType.MPG274URDFWE16M:
					profileInfo.Perfessional.Mode.CmdValue = 4;
					profileInfo.Perfessional.ImageAntiBlur.CmdValue = 0;
					profileInfo.Perfessional.ContrastEnhance.CmdValue = 0;
					profileInfo.Image.Brightness.CmdValue = 10;
					profileInfo.Image.Contrast.CmdValue = 70;
					profileInfo.Image.Sharpness.CmdValue = 0;
					profileInfo.Perfessional.HDCR.CmdValue = 0;
					profileInfo.Image.ColorTemperauter.CmdValue = 1;
					profileInfo.Gaming.Nightvision.CmdValue = 0;
					profileInfo.Gaming.ResponseTime.CmdValue = 1;
					break;
				case MonitorFactory.ModelType.MPG274URF_QD:
					profileInfo.Perfessional.Mode.CmdValue = 4;
					profileInfo.Perfessional.ImageAntiBlur.CmdValue = 0;
					profileInfo.Perfessional.ContrastEnhance.CmdValue = 0;
					profileInfo.Image.Brightness.CmdValue = 35;
					profileInfo.Image.Contrast.CmdValue = 70;
					profileInfo.Image.Sharpness.CmdValue = 0;
					profileInfo.Perfessional.HDCR.CmdValue = 0;
					profileInfo.Image.ColorTemperauter.CmdValue = 1;
					profileInfo.Gaming.Nightvision.CmdValue = 0;
					profileInfo.Gaming.ResponseTime.CmdValue = 1;
					break;
				case MonitorFactory.ModelType.MAG325CQRXF:
					profileInfo.Perfessional.Mode.CmdValue = 4;
					profileInfo.Perfessional.ImageAntiBlur.CmdValue = 0;
					profileInfo.Perfessional.ContrastEnhance.CmdValue = 0;
					profileInfo.Image.Brightness.CmdValue = 35;
					profileInfo.Image.Contrast.CmdValue = 70;
					profileInfo.Image.Sharpness.CmdValue = 0;
					profileInfo.Perfessional.HDCR.CmdValue = 0;
					profileInfo.Image.ColorTemperauter.CmdValue = 1;
					profileInfo.Gaming.Nightvision.CmdValue = 0;
					profileInfo.Gaming.ResponseTime.CmdValue = 1;
					break;
				case MonitorFactory.ModelType.MAG275CQRXF:
					profileInfo.Perfessional.Mode.CmdValue = 4;
					profileInfo.Perfessional.ImageAntiBlur.CmdValue = 0;
					profileInfo.Perfessional.ContrastEnhance.CmdValue = 0;
					profileInfo.Image.Brightness.CmdValue = 15;
					profileInfo.Image.Contrast.CmdValue = 70;
					profileInfo.Image.Sharpness.CmdValue = 0;
					profileInfo.Perfessional.HDCR.CmdValue = 0;
					profileInfo.Image.ColorTemperauter.CmdValue = 1;
					profileInfo.Gaming.Nightvision.CmdValue = 0;
					profileInfo.Gaming.ResponseTime.CmdValue = 1;
					break;
				case MonitorFactory.ModelType.MPG321UR_QD:
				case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
					profileInfo.Perfessional.Mode.CmdValue = 4;
					profileInfo.Perfessional.ImageAntiBlur.CmdValue = 0;
					profileInfo.Perfessional.ContrastEnhance.CmdValue = 0;
					profileInfo.Image.Brightness.CmdValue = 5;
					profileInfo.Image.Contrast.CmdValue = 70;
					profileInfo.Image.Sharpness.CmdValue = 0;
					profileInfo.Perfessional.HDCR.CmdValue = 0;
					profileInfo.Image.ColorTemperauter.CmdValue = 1;
					profileInfo.Gaming.Nightvision.CmdValue = 0;
					profileInfo.Gaming.ResponseTime.CmdValue = 1;
					break;
				case MonitorFactory.ModelType.MPG273CQRX_QD:
				case MonitorFactory.ModelType.MPG343CQR:
				case MonitorFactory.ModelType.MPG321QRF_QD:
					profileInfo.Perfessional.Mode.CmdValue = 4;
					profileInfo.Perfessional.ImageAntiBlur.CmdValue = 0;
					profileInfo.Perfessional.ContrastEnhance.CmdValue = 0;
					profileInfo.Image.Brightness.CmdValue = 15;
					profileInfo.Image.Contrast.CmdValue = 70;
					profileInfo.Image.Sharpness.CmdValue = 0;
					profileInfo.Perfessional.HDCR.CmdValue = 0;
					profileInfo.Image.ColorTemperauter.CmdValue = 1;
					profileInfo.Gaming.Nightvision.CmdValue = 0;
					profileInfo.Gaming.ResponseTime.CmdValue = 1;
					break;
				default:
					profileInfo.Perfessional.Mode.CmdValue = 4;
					profileInfo.Perfessional.ImageAntiBlur.CmdValue = 0;
					profileInfo.Perfessional.ContrastEnhance.CmdValue = 2;
					profileInfo.Image.Brightness.CmdValue = 80;
					profileInfo.Image.Contrast.CmdValue = 85;
					profileInfo.Image.Sharpness.CmdValue = 3;
					profileInfo.Perfessional.HDCR.CmdValue = 0;
					profileInfo.Image.ColorTemperauter.CmdValue = 1;
					profileInfo.PIPPBP.PIPSize.CmdValue = 2;
					switch (model)
					{
					case MonitorFactory.ModelType.MAG321CURV:
					case MonitorFactory.ModelType.MPG341CQR:
					case MonitorFactory.ModelType.MPG341CQRV:
					case MonitorFactory.ModelType.MAG251RX:
					case MonitorFactory.ModelType.MAG271QR:
					case MonitorFactory.ModelType.MAG272CRX:
					case MonitorFactory.ModelType.MAG272CQR:
					case MonitorFactory.ModelType.MAG272R:
					case MonitorFactory.ModelType.MAG272QR:
					case MonitorFactory.ModelType.MAG322CQR:
					case MonitorFactory.ModelType.MAG322CR:
					case MonitorFactory.ModelType.MAG272C:
					case MonitorFactory.ModelType.MAG272:
					case MonitorFactory.ModelType.MAG272QP:
					case MonitorFactory.ModelType.MAG272CR:
					case MonitorFactory.ModelType.MAG322C:
					case MonitorFactory.ModelType.MAG301CR:
					case MonitorFactory.ModelType.MAG273:
					case MonitorFactory.ModelType.MAG273R:
					case MonitorFactory.ModelType.MAG272CQP:
					case MonitorFactory.ModelType.MAG322CQP:
					case MonitorFactory.ModelType.MAG273R2:
					case MonitorFactory.ModelType.MAG2732:
						profileInfo.Gaming.Nightvision.CmdValue = 0;
						profileInfo.Gaming.ResponseTime.CmdValue = 1;
						break;
					default:
						profileInfo.Gaming.ResponseTime.CmdValue = 0;
						break;
					}
					break;
				}
				break;
			case ModeType.ECO:
				profileInfo.Gaming.Mode.CmdValue = 0;
				profileInfo.Perfessional.Mode.CmdValue = 5;
				profileInfo.Gaming.Nightvision.CmdValue = 0;
				profileInfo.Gaming.ResponseTime.CmdValue = 1;
				switch (model)
				{
				case MonitorFactory.ModelType.MPG321UR_QD:
				case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
					profileInfo.Image.Brightness.CmdValue = 0;
					profileInfo.Image.Contrast.CmdValue = 70;
					break;
				case MonitorFactory.ModelType.MPG321QRF_QD:
					profileInfo.Image.Brightness.CmdValue = 5;
					profileInfo.Image.Contrast.CmdValue = 70;
					break;
				case MonitorFactory.ModelType.MPG273CQRX_QD:
					profileInfo.Image.Brightness.CmdValue = 15;
					profileInfo.Image.Contrast.CmdValue = 70;
					break;
				case MonitorFactory.ModelType.MPG343CQR:
					profileInfo.Image.Brightness.CmdValue = 20;
					profileInfo.Image.Contrast.CmdValue = 70;
					break;
				case MonitorFactory.ModelType.MPG271QRX_QD_OLED:
					profileInfo.Image.Brightness.CmdValue = 100;
					profileInfo.Image.Contrast.CmdValue = 100;
					break;
				case MonitorFactory.ModelType.MPG274URDFWE16M:
					profileInfo.Image.Brightness.CmdValue = 10;
					profileInfo.Image.Contrast.CmdValue = 70;
					break;
				default:
					profileInfo.Image.Brightness.CmdValue = 70;
					profileInfo.Image.Contrast.CmdValue = 70;
					break;
				}
				break;
			case ModeType.AdobeRGB:
				profileInfo.Perfessional.ImageAntiBlur.CmdValue = 0;
				profileInfo.Perfessional.ContrastEnhance.CmdValue = 0;
				profileInfo.Image.Sharpness.CmdValue = 0;
				profileInfo.Perfessional.HDCR.CmdValue = 0;
				profileInfo.Image.ColorTemperauter.CmdValue = 1;
				profileInfo.Gaming.Nightvision.CmdValue = 0;
				profileInfo.Gaming.ResponseTime.CmdValue = 1;
				switch (model)
				{
				case MonitorFactory.ModelType.MPG321UR_QD:
				case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
					profileInfo.Image.Brightness.CmdValue = 5;
					profileInfo.Image.Contrast.CmdValue = 70;
					break;
				case MonitorFactory.ModelType.MPG273CQRX_QD:
				case MonitorFactory.ModelType.MPG321QRF_QD:
					profileInfo.Image.Brightness.CmdValue = 15;
					profileInfo.Image.Contrast.CmdValue = 70;
					break;
				case MonitorFactory.ModelType.MPG274URF_QD:
					profileInfo.Image.Brightness.CmdValue = 35;
					profileInfo.Image.Contrast.CmdValue = 70;
					break;
				case MonitorFactory.ModelType.MPG274URDFWE16M:
					profileInfo.Image.Brightness.CmdValue = 10;
					profileInfo.Image.Contrast.CmdValue = 70;
					break;
				default:
					profileInfo.Image.Brightness.CmdValue = 70;
					profileInfo.Image.Contrast.CmdValue = 70;
					break;
				}
				break;
			case ModeType.DisplayP3:
				profileInfo.Perfessional.ImageAntiBlur.CmdValue = 0;
				profileInfo.Perfessional.ContrastEnhance.CmdValue = 0;
				profileInfo.Image.Sharpness.CmdValue = 0;
				profileInfo.Perfessional.HDCR.CmdValue = 0;
				profileInfo.Image.ColorTemperauter.CmdValue = 1;
				profileInfo.Gaming.Nightvision.CmdValue = 0;
				profileInfo.Gaming.ResponseTime.CmdValue = 1;
				switch (model)
				{
				case MonitorFactory.ModelType.MPG321UR_QD:
				case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
					profileInfo.Image.Brightness.CmdValue = 5;
					profileInfo.Image.Contrast.CmdValue = 70;
					break;
				case MonitorFactory.ModelType.MPG273CQRX_QD:
				case MonitorFactory.ModelType.MPG321QRF_QD:
					profileInfo.Image.Brightness.CmdValue = 15;
					profileInfo.Image.Contrast.CmdValue = 70;
					break;
				case MonitorFactory.ModelType.MPG274URF_QD:
					profileInfo.Image.Brightness.CmdValue = 35;
					profileInfo.Image.Contrast.CmdValue = 70;
					break;
				case MonitorFactory.ModelType.MPG274URDFWE16M:
					profileInfo.Image.Brightness.CmdValue = 10;
					profileInfo.Image.Contrast.CmdValue = 70;
					break;
				default:
					profileInfo.Image.Brightness.CmdValue = 70;
					profileInfo.Image.Contrast.CmdValue = 70;
					break;
				}
				break;
			case ModeType.Calibration1:
			case ModeType.Calibration2:
			case ModeType.Calibration3:
				profileInfo.Gaming.Mode.CmdValue = 0;
				profileInfo.Image.Brightness.CmdValue = 70;
				profileInfo.Image.Contrast.CmdValue = 70;
				profileInfo.Gaming.Nightvision.CmdValue = 0;
				profileInfo.Gaming.ResponseTime.CmdValue = 1;
				break;
			case ModeType.PremiumColor:
				profileInfo.Gaming.Nightvision.CmdValue = 0;
				profileInfo.Gaming.ResponseTime.CmdValue = 1;
				profileInfo.Perfessional.ImageAntiBlur.CmdValue = 0;
				profileInfo.Perfessional.EyeCare.CmdValue = 0;
				profileInfo.Perfessional.HDCR.CmdValue = 0;
				profileInfo.Perfessional.ContrastEnhance.CmdValue = 0;
				profileInfo.Image.Contrast.CmdValue = 70;
				profileInfo.Image.Sharpness.CmdValue = 0;
				switch (model)
				{
				case MonitorFactory.ModelType.MAG274QRF_QD:
					profileInfo.Image.Brightness.CmdValue = 50;
					break;
				case MonitorFactory.ModelType.MPG273CQRX_QD:
				case MonitorFactory.ModelType.MPG321QRF_QD:
					profileInfo.Image.Brightness.CmdValue = 15;
					break;
				case MonitorFactory.ModelType.MPG321UR_QD:
				case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
					profileInfo.Image.Brightness.CmdValue = 5;
					break;
				case MonitorFactory.ModelType.MPG274URF_QD:
					profileInfo.Image.Brightness.CmdValue = 35;
					profileInfo.Image.Contrast.CmdValue = 70;
					break;
				case MonitorFactory.ModelType.MPG274URDFWE16M:
					profileInfo.Image.Brightness.CmdValue = 10;
					profileInfo.Image.Contrast.CmdValue = 70;
					break;
				default:
					profileInfo.Image.Brightness.CmdValue = 70;
					break;
				}
				break;
			}
		}
		if (model == MonitorFactory.ModelType.MAG321CQR)
		{
			profileInfo.Gaming.LatencyFree.CmdValue = 0;
		}
		profileInfo.Version = Version;
		profileInfo.FileName = name;
		profileInfo.ModelIndex = (int)model;
		profileInfo.ModeVersion = UARTVersion;
		return profileInfo;
	}
}
