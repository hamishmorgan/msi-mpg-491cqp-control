using GamingMonitor.TabPage.Profile.Interface;

namespace GamingMonitor.TabPage.Profile.ModeType.Model;

internal class BaseTypeV3 : IModeTypeConverter
{
	private const byte GameMode = 48;

	private const byte ProfessionMode = 49;

	private const int ModeIndex = 1;

	private const int ValueIndex = 70;

	public int ConvertModeTypeToModeUIOrder(PageFactory.ModeType mode, int UARTversion)
	{
		return mode switch
		{
			PageFactory.ModeType.FPS => 1, 
			PageFactory.ModeType.Racing => 2, 
			PageFactory.ModeType.RTS => 3, 
			PageFactory.ModeType.RPG => 4, 
			PageFactory.ModeType.Reader => 5, 
			PageFactory.ModeType.Cinema => 6, 
			PageFactory.ModeType.Designer => 7, 
			PageFactory.ModeType.HDR => 8, 
			PageFactory.ModeType.AdobeRGB => 9, 
			PageFactory.ModeType.DisplayP3 => 10, 
			PageFactory.ModeType.ECO => 11, 
			PageFactory.ModeType.Calibration1 => 12, 
			PageFactory.ModeType.Calibration2 => 13, 
			PageFactory.ModeType.Calibration3 => 14, 
			PageFactory.ModeType.PremiumColor => 15, 
			PageFactory.ModeType.BlackWhite => 16, 
			_ => 0, 
		};
	}

	public byte[] ConvertModeTypeToByte(PageFactory.ModeType mode, int UARTversion)
	{
		return mode switch
		{
			PageFactory.ModeType.ECO => new byte[3] { 0, 49, 48 }, 
			PageFactory.ModeType.PremiumColor => new byte[3] { 0, 48, 50 }, 
			PageFactory.ModeType.FPS => new byte[3] { 0, 48, 51 }, 
			PageFactory.ModeType.Racing => new byte[3] { 0, 48, 52 }, 
			PageFactory.ModeType.RTS => new byte[3] { 0, 48, 53 }, 
			PageFactory.ModeType.RPG => new byte[3] { 0, 48, 54 }, 
			PageFactory.ModeType.BlackWhite => new byte[3] { 0, 48, 55 }, 
			PageFactory.ModeType.HDR => new byte[3] { 0, 48, 56 }, 
			PageFactory.ModeType.AdobeRGB => new byte[3] { 0, 48, 57 }, 
			PageFactory.ModeType.DisplayP3 => new byte[3] { 0, 48, 58 }, 
			_ => new byte[3] { 0, 48, 49 }, 
		};
	}

	public PageFactory.ModeType ConvertTagValueToModeType(int value, int UARTversion)
	{
		return value switch
		{
			1 => PageFactory.ModeType.FPS, 
			2 => PageFactory.ModeType.Racing, 
			3 => PageFactory.ModeType.RTS, 
			4 => PageFactory.ModeType.RPG, 
			5 => PageFactory.ModeType.Reader, 
			6 => PageFactory.ModeType.Cinema, 
			7 => PageFactory.ModeType.Designer, 
			8 => PageFactory.ModeType.HDR, 
			9 => PageFactory.ModeType.AdobeRGB, 
			10 => PageFactory.ModeType.DisplayP3, 
			11 => PageFactory.ModeType.ECO, 
			12 => PageFactory.ModeType.Calibration1, 
			13 => PageFactory.ModeType.Calibration2, 
			14 => PageFactory.ModeType.Calibration3, 
			15 => PageFactory.ModeType.PremiumColor, 
			16 => PageFactory.ModeType.BlackWhite, 
			_ => PageFactory.ModeType.User, 
		};
	}

	public int ConvertModeTypeToModeIndex(PageFactory.ModeType mode, int UARTversion)
	{
		return mode switch
		{
			PageFactory.ModeType.User => 1, 
			PageFactory.ModeType.PremiumColor => 2, 
			PageFactory.ModeType.FPS => 3, 
			PageFactory.ModeType.Racing => 4, 
			PageFactory.ModeType.RTS => 5, 
			PageFactory.ModeType.RPG => 6, 
			PageFactory.ModeType.BlackWhite => 7, 
			PageFactory.ModeType.HDR => 8, 
			PageFactory.ModeType.AdobeRGB => 9, 
			PageFactory.ModeType.DisplayP3 => 10, 
			_ => 0, 
		};
	}

	public PageFactory.ModeType ConvertHotkeyIndexToModeType(int value, int UARTversion)
	{
		return value switch
		{
			1 => PageFactory.ModeType.User, 
			2 => PageFactory.ModeType.PremiumColor, 
			3 => PageFactory.ModeType.FPS, 
			4 => PageFactory.ModeType.Racing, 
			5 => PageFactory.ModeType.RTS, 
			6 => PageFactory.ModeType.RPG, 
			7 => PageFactory.ModeType.BlackWhite, 
			8 => PageFactory.ModeType.HDR, 
			9 => PageFactory.ModeType.AdobeRGB, 
			10 => PageFactory.ModeType.DisplayP3, 
			_ => PageFactory.ModeType.ECO, 
		};
	}

	public void ResetProfileModeIndex(PageFactory.ModeType mode, ProfileInfo profile, int UARTversion)
	{
	}

	public PageFactory.ModeType ConvertByteToModeType(byte[] cmdByte, int UARTversion)
	{
		if (cmdByte[70] == 48)
		{
			return PageFactory.ModeType.ECO;
		}
		if (cmdByte[70] == 49)
		{
			return PageFactory.ModeType.User;
		}
		if (cmdByte[70] == 50)
		{
			return PageFactory.ModeType.PremiumColor;
		}
		if (cmdByte[70] == 51)
		{
			return PageFactory.ModeType.FPS;
		}
		if (cmdByte[70] == 52)
		{
			return PageFactory.ModeType.Racing;
		}
		if (cmdByte[70] == 53)
		{
			return PageFactory.ModeType.RTS;
		}
		if (cmdByte[70] == 54)
		{
			return PageFactory.ModeType.RPG;
		}
		if (cmdByte[70] == 55)
		{
			return PageFactory.ModeType.BlackWhite;
		}
		if (cmdByte[70] == 56)
		{
			return PageFactory.ModeType.HDR;
		}
		if (cmdByte[70] == 57)
		{
			return PageFactory.ModeType.AdobeRGB;
		}
		if (cmdByte[70] == 58)
		{
			return PageFactory.ModeType.DisplayP3;
		}
		return PageFactory.ModeType.User;
	}

	public int ConvertByteToModeValue(byte[] cmdByte, int UARTversion)
	{
		if (cmdByte[70] == 48)
		{
			return 0;
		}
		if (cmdByte[70] == 49)
		{
			return 1;
		}
		if (cmdByte[70] == 50)
		{
			return 2;
		}
		if (cmdByte[70] == 51)
		{
			return 3;
		}
		if (cmdByte[70] == 52)
		{
			return 4;
		}
		if (cmdByte[70] == 53)
		{
			return 5;
		}
		if (cmdByte[70] == 54)
		{
			return 6;
		}
		if (cmdByte[70] == 55)
		{
			return 7;
		}
		if (cmdByte[70] == 56)
		{
			return 8;
		}
		if (cmdByte[70] == 57)
		{
			return 9;
		}
		if (cmdByte[70] == 58)
		{
			return 10;
		}
		return 0;
	}

	public int ConvertModeTypeToHotkeyIndex(PageFactory.ModeType mode, int UARTversion)
	{
		return mode switch
		{
			PageFactory.ModeType.User => 1, 
			PageFactory.ModeType.PremiumColor => 2, 
			PageFactory.ModeType.FPS => 3, 
			PageFactory.ModeType.Racing => 4, 
			PageFactory.ModeType.RTS => 5, 
			PageFactory.ModeType.RPG => 6, 
			PageFactory.ModeType.BlackWhite => 7, 
			PageFactory.ModeType.HDR => 8, 
			PageFactory.ModeType.AdobeRGB => 9, 
			PageFactory.ModeType.DisplayP3 => 10, 
			_ => 0, 
		};
	}

	public PageFactory.ModeType ConvertCmdValueToModeType(int value, int UARTversion)
	{
		return value switch
		{
			1 => PageFactory.ModeType.User, 
			2 => PageFactory.ModeType.PremiumColor, 
			3 => PageFactory.ModeType.FPS, 
			4 => PageFactory.ModeType.Racing, 
			5 => PageFactory.ModeType.RTS, 
			6 => PageFactory.ModeType.RPG, 
			7 => PageFactory.ModeType.BlackWhite, 
			8 => PageFactory.ModeType.HDR, 
			9 => PageFactory.ModeType.AdobeRGB, 
			10 => PageFactory.ModeType.DisplayP3, 
			_ => PageFactory.ModeType.ECO, 
		};
	}

	public string GetModeVersion(int UARTversion)
	{
		return "V" + UARTversion;
	}
}
