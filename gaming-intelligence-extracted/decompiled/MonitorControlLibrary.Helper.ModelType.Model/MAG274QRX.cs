using MonitorControlLibrary.Helper.ModelType.Interface;

namespace MonitorControlLibrary.Helper.ModelType.Model;

internal class MAG274QRX : IModeTypeConverter
{
	private const byte GameMode = 48;

	private const byte ProfessionMode = 49;

	private const int ModeIndex = 8;

	private const int ValueIndex = 9;

	public int ConvertByteToModeValue(byte[] cmdByte, int UARTversion)
	{
		if (cmdByte[8] == 48)
		{
			if (cmdByte[9] == 48)
			{
				return 0;
			}
			if (cmdByte[9] == 49)
			{
				return 1;
			}
			if (cmdByte[9] == 50)
			{
				return 2;
			}
			if (cmdByte[9] == 51)
			{
				return 3;
			}
			if (cmdByte[9] == 52)
			{
				return 4;
			}
		}
		else if (cmdByte[8] == 49)
		{
			if (cmdByte[9] == 48)
			{
				return 0;
			}
			if (cmdByte[9] == 49)
			{
				return 5;
			}
			if (cmdByte[9] == 50)
			{
				return 6;
			}
			if (cmdByte[9] == 51)
			{
				return 7;
			}
			if (cmdByte[9] == 52)
			{
				return 8;
			}
			if (cmdByte[9] == 53)
			{
				return 9;
			}
			if (cmdByte[9] == 54)
			{
				return 10;
			}
			if (cmdByte[9] == 55)
			{
				return 11;
			}
		}
		return 0;
	}
}
