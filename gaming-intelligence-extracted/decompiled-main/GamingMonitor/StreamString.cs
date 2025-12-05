using System;
using System.IO;
using System.Text;

namespace GamingMonitor;

public class StreamString
{
	private Stream ioStream;

	private UnicodeEncoding streamEncoding;

	public event EventHandler OnDisconnect;

	public StreamString(Stream ioStream)
	{
		try
		{
			this.ioStream = ioStream;
			streamEncoding = new UnicodeEncoding();
		}
		catch
		{
		}
	}

	public string ReadString()
	{
		try
		{
			int num = ioStream.ReadByte() * 256;
			num += ioStream.ReadByte();
			byte[] array = new byte[num];
			ioStream.Read(array, 0, num);
			if (num >= 0 && array != null)
			{
				return streamEncoding.GetString(array);
			}
			return string.Empty;
		}
		catch
		{
			if (this.OnDisconnect != null)
			{
				this.OnDisconnect(null, null);
			}
			return "Connect lost";
		}
	}

	public int WriteString(string outString)
	{
		try
		{
			byte[] bytes = streamEncoding.GetBytes(outString);
			int num = bytes.Length;
			if (num > 65535)
			{
				num = 65535;
			}
			ioStream.WriteByte((byte)(num / 256));
			ioStream.WriteByte((byte)(num & 0xFF));
			ioStream.Write(bytes, 0, num);
			ioStream.Flush();
			return bytes.Length + 2;
		}
		catch
		{
			if (this.OnDisconnect != null)
			{
				this.OnDisconnect(null, null);
			}
			return 0;
		}
	}

	public void close()
	{
		ioStream.Dispose();
	}
}
