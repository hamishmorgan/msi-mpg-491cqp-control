using System;
using System.Globalization;
using System.Windows.Data;
using GamingMonitor.MutilLanguage;
using GamingMonitor.TabPage;
using GamingMonitor.TabPage.Profile;
using MonitorControlLibrary;

namespace GamingMonitor.Helper;

internal class ProfileTabTipConvert : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			ProfileInfo profileInfo = (ProfileInfo)value;
			if (profileInfo != null)
			{
				string text = string.Empty;
				switch (profileInfo.Type)
				{
				case PageFactory.ModeType.User:
					text = LanguageProvider.FindString(LanguageProvider.ResourceType.User);
					break;
				case PageFactory.ModeType.FPS:
					text = LanguageProvider.FindString(LanguageProvider.ResourceType.FPS);
					break;
				case PageFactory.ModeType.Racing:
					text = LanguageProvider.FindString(LanguageProvider.ResourceType.Racing);
					break;
				case PageFactory.ModeType.RTS:
					text = LanguageProvider.FindString(LanguageProvider.ResourceType.RTS);
					break;
				case PageFactory.ModeType.RPG:
					text = LanguageProvider.FindString(LanguageProvider.ResourceType.RPG);
					break;
				case PageFactory.ModeType.Reader:
				case PageFactory.ModeType.Cinema:
				case PageFactory.ModeType.Designer:
				case PageFactory.ModeType.HDR:
					text = ChangeModeNameByModel((MonitorFactory.ModelType)profileInfo.ModelIndex, profileInfo.Type);
					break;
				case PageFactory.ModeType.ECO:
					text = "Eco";
					break;
				case PageFactory.ModeType.AdobeRGB:
					text = LanguageProvider.FindString(LanguageProvider.ResourceType.AdobeRGB);
					break;
				case PageFactory.ModeType.DisplayP3:
					text = LanguageProvider.FindString(LanguageProvider.ResourceType.DisplayP3);
					break;
				case PageFactory.ModeType.Calibration1:
					text = LanguageProvider.FindString(LanguageProvider.ResourceType.Calibration1);
					break;
				case PageFactory.ModeType.Calibration2:
					text = LanguageProvider.FindString(LanguageProvider.ResourceType.Calibration2);
					break;
				case PageFactory.ModeType.Calibration3:
					text = LanguageProvider.FindString(LanguageProvider.ResourceType.Calibration3);
					break;
				case PageFactory.ModeType.PremiumColor:
					text = "Premium Color";
					break;
				}
				return profileInfo.FileName + " (" + text + ")";
			}
		}
		catch (Exception)
		{
		}
		return string.Empty;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}

	private string ChangeModeNameByModel(MonitorFactory.ModelType model, PageFactory.ModeType mode)
	{
		switch (model)
		{
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.AG321CR:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.PAG304CR2:
		case MonitorFactory.ModelType.MAG301RF:
		case MonitorFactory.ModelType.MAG245R:
		case MonitorFactory.ModelType.MAG275R:
		case MonitorFactory.ModelType.MPG341QR:
		case MonitorFactory.ModelType.MAG273R2:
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
			switch (mode)
			{
			case PageFactory.ModeType.Reader:
				return LanguageProvider.FindString(LanguageProvider.ResourceType.Antiblue);
			case PageFactory.ModeType.Cinema:
				return LanguageProvider.FindString(LanguageProvider.ResourceType.Movie);
			case PageFactory.ModeType.Designer:
				return LanguageProvider.FindString(LanguageProvider.ResourceType.Office);
			}
			break;
		default:
			switch (mode)
			{
			case PageFactory.ModeType.Reader:
				return LanguageProvider.FindString(LanguageProvider.ResourceType.Reader);
			case PageFactory.ModeType.Cinema:
				return LanguageProvider.FindString(LanguageProvider.ResourceType.Cinema);
			case PageFactory.ModeType.Designer:
				return LanguageProvider.FindString(LanguageProvider.ResourceType.Designer);
			}
			break;
		}
		switch (model)
		{
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MPG343CQR:
		case MonitorFactory.ModelType.MAG274QRF:
		case MonitorFactory.ModelType.MAG274QRF_QD:
		case MonitorFactory.ModelType.AG321CR:
		case MonitorFactory.ModelType.AG321CQR:
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.PAG304CR2:
		case MonitorFactory.ModelType.MAG301RF:
		case MonitorFactory.ModelType.MAG245R:
		case MonitorFactory.ModelType.MAG275R:
		case MonitorFactory.ModelType.MPG341QR:
		case MonitorFactory.ModelType.MAG273R2:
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
			if (mode == PageFactory.ModeType.HDR)
			{
				return "sRGB";
			}
			break;
		default:
			if (mode == PageFactory.ModeType.HDR)
			{
				return "HDR";
			}
			break;
		}
		return string.Empty;
	}
}
