using GamingMonitor.TabPage.Profile.Interface;

namespace GamingMonitor.TabPage.Profile.ModeType.Model;

internal class MAG321QR_QD : IModeTypeConverter
{
	private const byte GameMode = 48;

	private const byte ProfessionMode = 49;

	private const int ModeIndex = 1;

	private const int ValueIndex = 2;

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
			_ => 0, 
		};
	}

	public byte[] ConvertModeTypeToByte(PageFactory.ModeType mode, int UARTversion)
	{
		if (UARTversion >= 56)
		{
			return mode switch
			{
				PageFactory.ModeType.FPS => new byte[3] { 0, 48, 49 }, 
				PageFactory.ModeType.Racing => new byte[3] { 0, 48, 50 }, 
				PageFactory.ModeType.RTS => new byte[3] { 0, 48, 51 }, 
				PageFactory.ModeType.RPG => new byte[3] { 0, 48, 52 }, 
				PageFactory.ModeType.PremiumColor => new byte[3] { 0, 48, 53 }, 
				PageFactory.ModeType.Reader => new byte[3] { 0, 49, 49 }, 
				PageFactory.ModeType.Cinema => new byte[3] { 0, 49, 50 }, 
				PageFactory.ModeType.Designer => new byte[3] { 0, 49, 51 }, 
				PageFactory.ModeType.HDR => new byte[3] { 0, 49, 52 }, 
				PageFactory.ModeType.AdobeRGB => new byte[3] { 0, 49, 53 }, 
				PageFactory.ModeType.DisplayP3 => new byte[3] { 0, 49, 54 }, 
				PageFactory.ModeType.ECO => new byte[3] { 0, 49, 55 }, 
				PageFactory.ModeType.Calibration1 => new byte[3] { 0, 49, 56 }, 
				PageFactory.ModeType.Calibration2 => new byte[3] { 0, 49, 57 }, 
				PageFactory.ModeType.Calibration3 => new byte[3] { 0, 49, 58 }, 
				_ => new byte[3] { 0, 48, 48 }, 
			};
		}
		return mode switch
		{
			PageFactory.ModeType.FPS => new byte[3] { 0, 48, 49 }, 
			PageFactory.ModeType.Racing => new byte[3] { 0, 48, 50 }, 
			PageFactory.ModeType.RTS => new byte[3] { 0, 48, 51 }, 
			PageFactory.ModeType.RPG => new byte[3] { 0, 48, 52 }, 
			PageFactory.ModeType.Reader => new byte[3] { 0, 49, 49 }, 
			PageFactory.ModeType.Cinema => new byte[3] { 0, 49, 50 }, 
			PageFactory.ModeType.Designer => new byte[3] { 0, 49, 51 }, 
			PageFactory.ModeType.HDR => new byte[3] { 0, 49, 52 }, 
			PageFactory.ModeType.AdobeRGB => new byte[3] { 0, 49, 53 }, 
			PageFactory.ModeType.DisplayP3 => new byte[3] { 0, 49, 54 }, 
			PageFactory.ModeType.ECO => new byte[3] { 0, 49, 55 }, 
			PageFactory.ModeType.Calibration1 => new byte[3] { 0, 49, 56 }, 
			PageFactory.ModeType.Calibration2 => new byte[3] { 0, 49, 57 }, 
			PageFactory.ModeType.Calibration3 => new byte[3] { 0, 49, 58 }, 
			_ => new byte[3] { 0, 48, 48 }, 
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
			_ => PageFactory.ModeType.User, 
		};
	}

	public int ConvertModeTypeToModeIndex(PageFactory.ModeType mode, int UARTversion)
	{
		if (UARTversion >= 56)
		{
			return mode switch
			{
				PageFactory.ModeType.User => 1, 
				PageFactory.ModeType.FPS => 2, 
				PageFactory.ModeType.Racing => 3, 
				PageFactory.ModeType.RTS => 4, 
				PageFactory.ModeType.RPG => 5, 
				PageFactory.ModeType.Reader => 6, 
				PageFactory.ModeType.Cinema => 7, 
				PageFactory.ModeType.Designer => 8, 
				PageFactory.ModeType.HDR => 9, 
				PageFactory.ModeType.AdobeRGB => 10, 
				PageFactory.ModeType.DisplayP3 => 11, 
				PageFactory.ModeType.ECO => 12, 
				PageFactory.ModeType.Calibration1 => 13, 
				PageFactory.ModeType.Calibration2 => 14, 
				PageFactory.ModeType.Calibration3 => 15, 
				_ => 0, 
			};
		}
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
			_ => 0, 
		};
	}

	public PageFactory.ModeType ConvertHotkeyIndexToModeType(int value, int UARTversion)
	{
		if (UARTversion >= 56)
		{
			return value switch
			{
				1 => PageFactory.ModeType.User, 
				2 => PageFactory.ModeType.FPS, 
				3 => PageFactory.ModeType.Racing, 
				4 => PageFactory.ModeType.RTS, 
				5 => PageFactory.ModeType.RPG, 
				6 => PageFactory.ModeType.Reader, 
				7 => PageFactory.ModeType.Cinema, 
				8 => PageFactory.ModeType.Designer, 
				9 => PageFactory.ModeType.HDR, 
				10 => PageFactory.ModeType.AdobeRGB, 
				11 => PageFactory.ModeType.DisplayP3, 
				12 => PageFactory.ModeType.ECO, 
				13 => PageFactory.ModeType.Calibration1, 
				14 => PageFactory.ModeType.Calibration2, 
				15 => PageFactory.ModeType.Calibration3, 
				_ => PageFactory.ModeType.PremiumColor, 
			};
		}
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
			_ => PageFactory.ModeType.User, 
		};
	}

	public void ResetProfileModeIndex(PageFactory.ModeType mode, ProfileInfo profile, int UARTversion)
	{
		if (UARTversion >= 56)
		{
			switch (mode)
			{
			case PageFactory.ModeType.User:
				profile.Gaming.Mode.CmdValue = 0;
				break;
			case PageFactory.ModeType.FPS:
				profile.Gaming.Mode.CmdValue = 1;
				break;
			case PageFactory.ModeType.Racing:
				profile.Gaming.Mode.CmdValue = 2;
				break;
			case PageFactory.ModeType.RTS:
				profile.Gaming.Mode.CmdValue = 3;
				break;
			case PageFactory.ModeType.RPG:
				profile.Gaming.Mode.CmdValue = 4;
				break;
			case PageFactory.ModeType.PremiumColor:
				profile.Gaming.Mode.CmdValue = 5;
				break;
			case PageFactory.ModeType.Reader:
				profile.Perfessional.Mode.CmdValue = 1;
				break;
			case PageFactory.ModeType.Cinema:
				profile.Perfessional.Mode.CmdValue = 2;
				break;
			case PageFactory.ModeType.Designer:
				profile.Perfessional.Mode.CmdValue = 3;
				break;
			case PageFactory.ModeType.HDR:
				profile.Perfessional.Mode.CmdValue = 4;
				break;
			case PageFactory.ModeType.AdobeRGB:
				profile.Perfessional.Mode.CmdValue = 5;
				break;
			case PageFactory.ModeType.DisplayP3:
				profile.Perfessional.Mode.CmdValue = 6;
				break;
			case PageFactory.ModeType.ECO:
				profile.Perfessional.Mode.CmdValue = 7;
				break;
			case PageFactory.ModeType.Calibration1:
				profile.Perfessional.Mode.CmdValue = 8;
				break;
			case PageFactory.ModeType.Calibration2:
				profile.Perfessional.Mode.CmdValue = 9;
				break;
			case PageFactory.ModeType.Calibration3:
				profile.Perfessional.Mode.CmdValue = 10;
				break;
			}
		}
		else
		{
			switch (mode)
			{
			case PageFactory.ModeType.User:
				profile.Gaming.Mode.CmdValue = 0;
				break;
			case PageFactory.ModeType.FPS:
				profile.Gaming.Mode.CmdValue = 1;
				break;
			case PageFactory.ModeType.Racing:
				profile.Gaming.Mode.CmdValue = 2;
				break;
			case PageFactory.ModeType.RTS:
				profile.Gaming.Mode.CmdValue = 3;
				break;
			case PageFactory.ModeType.RPG:
				profile.Gaming.Mode.CmdValue = 4;
				break;
			case PageFactory.ModeType.Reader:
				profile.Perfessional.Mode.CmdValue = 1;
				break;
			case PageFactory.ModeType.Cinema:
				profile.Perfessional.Mode.CmdValue = 2;
				break;
			case PageFactory.ModeType.Designer:
				profile.Perfessional.Mode.CmdValue = 3;
				break;
			case PageFactory.ModeType.HDR:
				profile.Perfessional.Mode.CmdValue = 4;
				break;
			case PageFactory.ModeType.AdobeRGB:
				profile.Perfessional.Mode.CmdValue = 5;
				break;
			case PageFactory.ModeType.DisplayP3:
				profile.Perfessional.Mode.CmdValue = 6;
				break;
			case PageFactory.ModeType.ECO:
				profile.Perfessional.Mode.CmdValue = 7;
				break;
			case PageFactory.ModeType.Calibration1:
				profile.Perfessional.Mode.CmdValue = 8;
				break;
			case PageFactory.ModeType.Calibration2:
				profile.Perfessional.Mode.CmdValue = 9;
				break;
			case PageFactory.ModeType.Calibration3:
				profile.Perfessional.Mode.CmdValue = 10;
				break;
			}
		}
	}

	public PageFactory.ModeType ConvertByteToModeType(byte[] cmdByte, int UARTversion)
	{
		if (cmdByte[1] == 48)
		{
			if (UARTversion >= 56)
			{
				if (cmdByte[2] == 48)
				{
					return PageFactory.ModeType.User;
				}
				if (cmdByte[2] == 49)
				{
					return PageFactory.ModeType.FPS;
				}
				if (cmdByte[2] == 50)
				{
					return PageFactory.ModeType.Racing;
				}
				if (cmdByte[2] == 51)
				{
					return PageFactory.ModeType.RTS;
				}
				if (cmdByte[2] == 52)
				{
					return PageFactory.ModeType.RPG;
				}
				if (cmdByte[2] == 53)
				{
					return PageFactory.ModeType.PremiumColor;
				}
			}
			else
			{
				if (cmdByte[2] == 48)
				{
					return PageFactory.ModeType.User;
				}
				if (cmdByte[2] == 49)
				{
					return PageFactory.ModeType.FPS;
				}
				if (cmdByte[2] == 50)
				{
					return PageFactory.ModeType.Racing;
				}
				if (cmdByte[2] == 51)
				{
					return PageFactory.ModeType.RTS;
				}
				if (cmdByte[2] == 52)
				{
					return PageFactory.ModeType.RPG;
				}
			}
		}
		else if (cmdByte[1] == 49)
		{
			if (cmdByte[2] == 48)
			{
				return PageFactory.ModeType.User;
			}
			if (cmdByte[2] == 49)
			{
				return PageFactory.ModeType.Reader;
			}
			if (cmdByte[2] == 50)
			{
				return PageFactory.ModeType.Cinema;
			}
			if (cmdByte[2] == 51)
			{
				return PageFactory.ModeType.Designer;
			}
			if (cmdByte[2] == 52)
			{
				return PageFactory.ModeType.HDR;
			}
			if (cmdByte[2] == 53)
			{
				return PageFactory.ModeType.AdobeRGB;
			}
			if (cmdByte[2] == 54)
			{
				return PageFactory.ModeType.DisplayP3;
			}
			if (cmdByte[2] == 55)
			{
				return PageFactory.ModeType.ECO;
			}
			if (cmdByte[2] == 56)
			{
				return PageFactory.ModeType.Calibration1;
			}
			if (cmdByte[2] == 57)
			{
				return PageFactory.ModeType.Calibration2;
			}
			if (cmdByte[2] == 58)
			{
				return PageFactory.ModeType.Calibration3;
			}
		}
		return PageFactory.ModeType.User;
	}

	public int ConvertByteToModeValue(byte[] cmdByte, int UARTversion)
	{
		if (UARTversion >= 56)
		{
			if (cmdByte[1] == 48)
			{
				if (cmdByte[2] == 48)
				{
					return 0;
				}
				if (cmdByte[2] == 49)
				{
					return 1;
				}
				if (cmdByte[2] == 50)
				{
					return 2;
				}
				if (cmdByte[2] == 51)
				{
					return 3;
				}
				if (cmdByte[2] == 52)
				{
					return 4;
				}
				if (cmdByte[2] == 53)
				{
					return 5;
				}
			}
			else if (cmdByte[1] == 49)
			{
				if (cmdByte[2] == 48)
				{
					return 0;
				}
				if (cmdByte[2] == 49)
				{
					return 6;
				}
				if (cmdByte[2] == 50)
				{
					return 7;
				}
				if (cmdByte[2] == 51)
				{
					return 8;
				}
				if (cmdByte[2] == 52)
				{
					return 9;
				}
				if (cmdByte[2] == 53)
				{
					return 10;
				}
				if (cmdByte[2] == 54)
				{
					return 11;
				}
				if (cmdByte[2] == 55)
				{
					return 12;
				}
				if (cmdByte[2] == 56)
				{
					return 13;
				}
				if (cmdByte[2] == 57)
				{
					return 14;
				}
				if (cmdByte[2] == 58)
				{
					return 15;
				}
			}
		}
		else if (cmdByte[1] == 48)
		{
			if (cmdByte[2] == 48)
			{
				return 0;
			}
			if (cmdByte[2] == 49)
			{
				return 1;
			}
			if (cmdByte[2] == 50)
			{
				return 2;
			}
			if (cmdByte[2] == 51)
			{
				return 3;
			}
			if (cmdByte[2] == 52)
			{
				return 4;
			}
		}
		else if (cmdByte[1] == 49)
		{
			if (cmdByte[2] == 48)
			{
				return 0;
			}
			if (cmdByte[2] == 49)
			{
				return 5;
			}
			if (cmdByte[2] == 50)
			{
				return 6;
			}
			if (cmdByte[2] == 51)
			{
				return 7;
			}
			if (cmdByte[2] == 52)
			{
				return 8;
			}
			if (cmdByte[2] == 53)
			{
				return 9;
			}
			if (cmdByte[2] == 54)
			{
				return 10;
			}
			if (cmdByte[2] == 55)
			{
				return 11;
			}
			if (cmdByte[2] == 56)
			{
				return 12;
			}
			if (cmdByte[2] == 57)
			{
				return 13;
			}
			if (cmdByte[2] == 58)
			{
				return 14;
			}
		}
		return 0;
	}

	public int ConvertModeTypeToHotkeyIndex(PageFactory.ModeType mode, int UARTversion)
	{
		if (UARTversion >= 56)
		{
			return mode switch
			{
				PageFactory.ModeType.User => 1, 
				PageFactory.ModeType.FPS => 2, 
				PageFactory.ModeType.Racing => 3, 
				PageFactory.ModeType.RTS => 4, 
				PageFactory.ModeType.RPG => 5, 
				PageFactory.ModeType.Reader => 6, 
				PageFactory.ModeType.Cinema => 7, 
				PageFactory.ModeType.Designer => 8, 
				PageFactory.ModeType.HDR => 9, 
				PageFactory.ModeType.AdobeRGB => 10, 
				PageFactory.ModeType.DisplayP3 => 11, 
				PageFactory.ModeType.ECO => 12, 
				PageFactory.ModeType.Calibration1 => 13, 
				PageFactory.ModeType.Calibration2 => 14, 
				PageFactory.ModeType.Calibration3 => 15, 
				_ => 0, 
			};
		}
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
			_ => 0, 
		};
	}

	public PageFactory.ModeType ConvertCmdValueToModeType(int value, int UARTversion)
	{
		if (UARTversion >= 56)
		{
			return value switch
			{
				1 => PageFactory.ModeType.FPS, 
				2 => PageFactory.ModeType.Racing, 
				3 => PageFactory.ModeType.RTS, 
				4 => PageFactory.ModeType.RPG, 
				5 => PageFactory.ModeType.PremiumColor, 
				6 => PageFactory.ModeType.Reader, 
				7 => PageFactory.ModeType.Cinema, 
				8 => PageFactory.ModeType.Designer, 
				9 => PageFactory.ModeType.HDR, 
				10 => PageFactory.ModeType.AdobeRGB, 
				11 => PageFactory.ModeType.DisplayP3, 
				12 => PageFactory.ModeType.ECO, 
				13 => PageFactory.ModeType.Calibration1, 
				14 => PageFactory.ModeType.Calibration2, 
				15 => PageFactory.ModeType.Calibration3, 
				_ => PageFactory.ModeType.User, 
			};
		}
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
			_ => PageFactory.ModeType.User, 
		};
	}

	public string GetModeVersion(int UARTversion)
	{
		if (UARTversion >= 66)
		{
			return DeviceCoordinator.UARTVersionType.PremiumColor_NewScreenSizeItem_66.ToString();
		}
		if (UARTversion >= 56)
		{
			return DeviceCoordinator.UARTVersionType.PremiumColor_56.ToString();
		}
		return DeviceCoordinator.UARTVersionType.InitialMonitorMode.ToString();
	}
}
