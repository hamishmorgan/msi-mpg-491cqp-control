using GamingMonitor.TabPage.Profile.Interface;
using GamingMonitor.TabPage.Profile.ModeType.Model;
using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Profile.ModeType;

internal class ConvertFactory
{
	private BaseType baseType;

	private static ConvertFactory instance;

	private IModeTypeConverter iConverter;

	public static ConvertFactory GetInstance()
	{
		if (instance == null)
		{
			instance = new ConvertFactory();
		}
		return instance;
	}

	public void Init(MonitorFactory.ModelType model)
	{
		iConverter = GetConvertType(model);
	}

	private IModeTypeConverter GetConvertType(MonitorFactory.ModelType model)
	{
		switch (model)
		{
		case MonitorFactory.ModelType.MPG275CQRXF:
		case MonitorFactory.ModelType.MPG325CQRXF:
		case MonitorFactory.ModelType.MPG345CQR_QD:
			return new MPG275CQRXF();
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
		case MonitorFactory.ModelType.MPG274URDFWE16M:
			return new BaseTypeV2();
		case MonitorFactory.ModelType.MAG273CQR:
		case MonitorFactory.ModelType.MAG401QR:
		case MonitorFactory.ModelType.MAG275CQRXF:
		case MonitorFactory.ModelType.MAG325CQRXF:
		case MonitorFactory.ModelType.MAG323UPF:
		case MonitorFactory.ModelType.MAG274UPF:
		case MonitorFactory.ModelType.MAG322UPF:
			return new MAG273CQR();
		case MonitorFactory.ModelType.MAG272URDFE16:
		case MonitorFactory.ModelType.MPG242RX60N:
			return new MAG272URDFE16();
		case MonitorFactory.ModelType.MAG322URDFE16:
		case MonitorFactory.ModelType.MPG346CQRFX24:
			return new MAG322URDFE16();
		case MonitorFactory.ModelType.MPG273CQR:
		case MonitorFactory.ModelType.MPG323CQR:
		case MonitorFactory.ModelType.MPG341QR:
			return new MPG323CQR();
		case MonitorFactory.ModelType.MPG321QRF_QD:
		case MonitorFactory.ModelType.MPG321UR_QD:
		case MonitorFactory.ModelType.MPG321UR_QD_Xbox_Edition:
		case MonitorFactory.ModelType.MAG274QRF_QD_E2:
			return new MPG321QRF();
		case MonitorFactory.ModelType.MEG342C_QD_OLED:
			return new MEG342C_QD_OLDE();
		case MonitorFactory.ModelType.MAG324CP:
		case MonitorFactory.ModelType.MAG321QR:
		case MonitorFactory.ModelType.MAG245R2:
		case MonitorFactory.ModelType.MAG275R2:
		case MonitorFactory.ModelType.MAG274CP:
		case MonitorFactory.ModelType.MAG281URV:
			return new MAG324CP();
		case MonitorFactory.ModelType.MAG274QRF_QD:
			return new MAG274QRF_QD();
		case MonitorFactory.ModelType.MAG274R2:
		case MonitorFactory.ModelType.MAG2742:
			return new MAG2742();
		case MonitorFactory.ModelType.MAG274QRF:
			return new MAG274QRF();
		case MonitorFactory.ModelType.MAG281URF:
			return new MAG281URF();
		case MonitorFactory.ModelType.MPG273CQR_QD:
			return new MPG273CQRX_QD();
		case MonitorFactory.ModelType.MPG273CQRX_QD:
		case MonitorFactory.ModelType.MAG321QR_QD:
		case MonitorFactory.ModelType.MAG325CQRF_QD:
		case MonitorFactory.ModelType.MAG275CQRF_QD:
			return new MAG321QR_QD();
		case MonitorFactory.ModelType.MAG274QRX:
			return new MAG274QRX();
		case MonitorFactory.ModelType.MPG343CQR:
			return new MPG343CQR();
		case MonitorFactory.ModelType.MAG341CQP_QD_OLED:
			return new MAG341CQP_QD_OLED();
		case MonitorFactory.ModelType.MPG491CQP_QD_OLED:
			return new MPG491CQP_QD_OLED();
		default:
			if (baseType == null)
			{
				baseType = new BaseType();
			}
			return baseType;
		}
	}

	public int ConvertModeTypeToModeIndex(PageFactory.ModeType mode, int UARTversion)
	{
		return iConverter.ConvertModeTypeToModeIndex(mode, UARTversion);
	}

	public int ConvertModeTypeToModeUIOrder(PageFactory.ModeType mode, int UARTVersion)
	{
		return iConverter.ConvertModeTypeToModeUIOrder(mode, UARTVersion);
	}

	public byte[] ConvertModeToByte(PageFactory.ModeType mode, int UARTVersion)
	{
		return iConverter.ConvertModeTypeToByte(mode, UARTVersion);
	}

	public void ResetProfileModeIndex(PageFactory.ModeType mode, ProfileInfo profile, int UARTVersion)
	{
		iConverter.ResetProfileModeIndex(mode, profile, UARTVersion);
	}

	public PageFactory.ModeType ConvertCMDByteToMode(byte[] cmd, int UARTVersion)
	{
		return iConverter.ConvertByteToModeType(cmd, UARTVersion);
	}

	public int ConvertCMDByteToValue(byte[] cmd, int UARTVersion)
	{
		return iConverter.ConvertByteToModeValue(cmd, UARTVersion);
	}

	public PageFactory.ModeType ConvertTagValueToModeType(int index, int UARTVersion)
	{
		return iConverter.ConvertTagValueToModeType(index, UARTVersion);
	}

	public PageFactory.ModeType ConvertHotkeyValueToModeType(int index, int UARTVersion)
	{
		return iConverter.ConvertHotkeyIndexToModeType(index, UARTVersion);
	}

	public int ConvertModeTypeToHotkeyIndex(PageFactory.ModeType mode, int UARTVersion)
	{
		return iConverter.ConvertModeTypeToHotkeyIndex(mode, UARTVersion);
	}

	public PageFactory.ModeType ConvertCmdValueToModeType(int value, int UARTVersion)
	{
		return iConverter.ConvertCmdValueToModeType(value, UARTVersion);
	}

	public string GetModeVersion(int UARTversion)
	{
		return iConverter.GetModeVersion(UARTversion);
	}

	public PageFactory.ModeType ConvertUARTToMode(byte value)
	{
		return MPG271QR_QD_OLED_X50.ConvertUARTToMode(value);
	}

	public int ConvertModeTypeToIndex(PageFactory.ModeType type)
	{
		return MPG271QR_QD_OLED_X50.ConvertTypeToIndex(type);
	}
}
