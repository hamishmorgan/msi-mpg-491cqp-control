using System.Globalization;

namespace GamingMonitor.Monitor.Display;

public struct DisplaySettings
{
	public int Index { get; set; }

	public int Width { get; set; }

	public int Height { get; set; }

	public Orientation Orientation { get; set; }

	public int BitCount { get; set; }

	public int Frequency { get; set; }

	public int Flag { get; set; }

	public string DeviceName { get; set; }

	public override string ToString()
	{
		return string.Format(CultureInfo.CurrentCulture, "{0} by {1}, {2}, {3} Bit, {4} Hertz, Name: {5}, Flag: {6}", Width, Height, (int)Orientation, BitCount, Frequency, DeviceName, Flag);
	}
}
