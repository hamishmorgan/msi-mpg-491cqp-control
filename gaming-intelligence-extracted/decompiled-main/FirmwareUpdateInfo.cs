public class FirmwareUpdateInfo
{
	private string functionName = string.Empty;

	private int functionType = -1;

	public string FunctionName => functionName;

	public int FunctionType => functionType;

	public FirmwareUpdateInfo(string _functionName, int _functionType)
	{
		functionName = _functionName;
		functionType = _functionType;
	}
}
