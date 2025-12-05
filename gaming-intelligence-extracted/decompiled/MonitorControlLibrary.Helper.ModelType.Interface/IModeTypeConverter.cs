namespace MonitorControlLibrary.Helper.ModelType.Interface;

internal interface IModeTypeConverter
{
	int ConvertByteToModeValue(byte[] cmdByte, int UARTversion);
}
