using MonitorControlLibrary.Helper.ModelType.Interface;

namespace MonitorControlLibrary.Helper.ModelType.Model;

internal class BaseTypeV3 : IModeTypeConverter
{
	private const int ValueIndex = 70;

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
}
