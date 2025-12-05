namespace GamingMonitor.TabPage.Profile.Interface;

internal interface IModeTypeConverter
{
	int ConvertModeTypeToModeUIOrder(PageFactory.ModeType mode, int UARTversion);

	byte[] ConvertModeTypeToByte(PageFactory.ModeType mode, int UARTversion);

	void ResetProfileModeIndex(PageFactory.ModeType mode, ProfileInfo profile, int UARTversion);

	PageFactory.ModeType ConvertTagValueToModeType(int value, int UARTversion);

	PageFactory.ModeType ConvertByteToModeType(byte[] cmdByte, int UARTversion);

	PageFactory.ModeType ConvertHotkeyIndexToModeType(int value, int UARTversion);

	int ConvertModeTypeToModeIndex(PageFactory.ModeType mode, int UARTversion);

	int ConvertByteToModeValue(byte[] cmdByte, int UARTversion);

	int ConvertModeTypeToHotkeyIndex(PageFactory.ModeType mode, int UARTversion);

	PageFactory.ModeType ConvertCmdValueToModeType(int value, int UARTversion);

	string GetModeVersion(int UARTversion);
}
