namespace GamingMonitor.Features;

internal class TabInfo
{
	private string name;

	private string image;

	private CtrlFactory.CtrlType type;

	public string Name => name;

	public string Image => image;

	public CtrlFactory.CtrlType Type => type;

	public TabInfo(string _name, string _image, CtrlFactory.CtrlType _type)
	{
		name = _name;
		image = _image;
		type = _type;
	}
}
