using MonitorControlLibrary;

namespace GamingMonitor.TabPage.Profile;

internal class ModeTypeConverter
{
	private const byte GameMode = 48;

	private const byte ProfessionMode = 49;

	private const int ModeIndex = 1;

	private const int ValueIndex = 2;

	public static PageFactory.ModeType ConvertValueToModeType(int value, MonitorFactory.ModelType model)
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
			_ => PageFactory.ModeType.User, 
		};
	}

	public static int ConvertModeTypeToValue(PageFactory.ModeType mode, MonitorFactory.ModelType model)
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
			_ => 0, 
		};
	}

	public static byte[] ConvertModeTypeToByte(PageFactory.ModeType mode, MonitorFactory.ModelType model)
	{
		return mode switch
		{
			PageFactory.ModeType.FPS => new byte[3] { 0, 0, 1 }, 
			PageFactory.ModeType.Racing => new byte[3] { 0, 0, 2 }, 
			PageFactory.ModeType.RTS => new byte[3] { 0, 0, 3 }, 
			PageFactory.ModeType.RPG => new byte[3] { 0, 0, 4 }, 
			PageFactory.ModeType.Reader => new byte[3] { 0, 1, 1 }, 
			PageFactory.ModeType.Cinema => new byte[3] { 0, 1, 2 }, 
			PageFactory.ModeType.Designer => new byte[3] { 0, 1, 3 }, 
			PageFactory.ModeType.HDR => new byte[3] { 0, 1, 4 }, 
			_ => new byte[3], 
		};
	}

	public static int ConvertModeTypeToModeIndex(PageFactory.ModeType mode, MonitorFactory.ModelType model)
	{
		return mode switch
		{
			PageFactory.ModeType.FPS => 1, 
			PageFactory.ModeType.Racing => 2, 
			PageFactory.ModeType.RTS => 3, 
			PageFactory.ModeType.RPG => 4, 
			PageFactory.ModeType.Reader => 1, 
			PageFactory.ModeType.Cinema => 2, 
			PageFactory.ModeType.Designer => 3, 
			PageFactory.ModeType.HDR => 4, 
			_ => 0, 
		};
	}

	public static PageFactory.ModeType ConvertByteToModeType(byte[] cmdByte, MonitorFactory.ModelType model)
	{
		if (cmdByte[1] == 48)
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
		}
		return PageFactory.ModeType.User;
	}

	public static int ConvertByteToModeValue(byte[] cmdByte, MonitorFactory.ModelType model)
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
		}
		return 0;
	}
}
