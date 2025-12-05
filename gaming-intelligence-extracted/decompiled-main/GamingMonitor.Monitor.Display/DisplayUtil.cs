using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;

namespace GamingMonitor.Monitor.Display;

public class DisplayUtil
{
	public enum QUERY_DEVICE_CONFIG_FLAGS : uint
	{
		QDC_ALL_PATHS = 1u,
		QDC_ONLY_ACTIVE_PATHS = 2u,
		QDC_DATABASE_CURRENT = 4u
	}

	public enum DISPLAYCONFIG_VIDEO_OUTPUT_TECHNOLOGY : uint
	{
		DISPLAYCONFIG_OUTPUT_TECHNOLOGY_OTHER = uint.MaxValue,
		DISPLAYCONFIG_OUTPUT_TECHNOLOGY_HD15 = 0u,
		DISPLAYCONFIG_OUTPUT_TECHNOLOGY_SVIDEO = 1u,
		DISPLAYCONFIG_OUTPUT_TECHNOLOGY_COMPOSITE_VIDEO = 2u,
		DISPLAYCONFIG_OUTPUT_TECHNOLOGY_COMPONENT_VIDEO = 3u,
		DISPLAYCONFIG_OUTPUT_TECHNOLOGY_DVI = 4u,
		DISPLAYCONFIG_OUTPUT_TECHNOLOGY_HDMI = 5u,
		DISPLAYCONFIG_OUTPUT_TECHNOLOGY_LVDS = 6u,
		DISPLAYCONFIG_OUTPUT_TECHNOLOGY_D_JPN = 8u,
		DISPLAYCONFIG_OUTPUT_TECHNOLOGY_SDI = 9u,
		DISPLAYCONFIG_OUTPUT_TECHNOLOGY_DISPLAYPORT_EXTERNAL = 10u,
		DISPLAYCONFIG_OUTPUT_TECHNOLOGY_DISPLAYPORT_EMBEDDED = 11u,
		DISPLAYCONFIG_OUTPUT_TECHNOLOGY_UDI_EXTERNAL = 12u,
		DISPLAYCONFIG_OUTPUT_TECHNOLOGY_UDI_EMBEDDED = 13u,
		DISPLAYCONFIG_OUTPUT_TECHNOLOGY_SDTVDONGLE = 14u,
		DISPLAYCONFIG_OUTPUT_TECHNOLOGY_MIRACAST = 15u,
		DISPLAYCONFIG_OUTPUT_TECHNOLOGY_INTERNAL = 2147483648u,
		DISPLAYCONFIG_OUTPUT_TECHNOLOGY_FORCE_UINT32 = uint.MaxValue
	}

	public enum DISPLAYCONFIG_SCANLINE_ORDERING : uint
	{
		DISPLAYCONFIG_SCANLINE_ORDERING_UNSPECIFIED = 0u,
		DISPLAYCONFIG_SCANLINE_ORDERING_PROGRESSIVE = 1u,
		DISPLAYCONFIG_SCANLINE_ORDERING_INTERLACED = 2u,
		DISPLAYCONFIG_SCANLINE_ORDERING_INTERLACED_UPPERFIELDFIRST = 2u,
		DISPLAYCONFIG_SCANLINE_ORDERING_INTERLACED_LOWERFIELDFIRST = 3u,
		DISPLAYCONFIG_SCANLINE_ORDERING_FORCE_UINT32 = uint.MaxValue
	}

	public enum DISPLAYCONFIG_ROTATION : uint
	{
		DISPLAYCONFIG_ROTATION_IDENTITY = 1u,
		DISPLAYCONFIG_ROTATION_ROTATE90 = 2u,
		DISPLAYCONFIG_ROTATION_ROTATE180 = 3u,
		DISPLAYCONFIG_ROTATION_ROTATE270 = 4u,
		DISPLAYCONFIG_ROTATION_FORCE_UINT32 = uint.MaxValue
	}

	public enum DISPLAYCONFIG_SCALING : uint
	{
		DISPLAYCONFIG_SCALING_IDENTITY = 1u,
		DISPLAYCONFIG_SCALING_CENTERED = 2u,
		DISPLAYCONFIG_SCALING_STRETCHED = 3u,
		DISPLAYCONFIG_SCALING_ASPECTRATIOCENTEREDMAX = 4u,
		DISPLAYCONFIG_SCALING_CUSTOM = 5u,
		DISPLAYCONFIG_SCALING_PREFERRED = 128u,
		DISPLAYCONFIG_SCALING_FORCE_UINT32 = uint.MaxValue
	}

	public enum DISPLAYCONFIG_PIXELFORMAT : uint
	{
		DISPLAYCONFIG_PIXELFORMAT_8BPP = 1u,
		DISPLAYCONFIG_PIXELFORMAT_16BPP = 2u,
		DISPLAYCONFIG_PIXELFORMAT_24BPP = 3u,
		DISPLAYCONFIG_PIXELFORMAT_32BPP = 4u,
		DISPLAYCONFIG_PIXELFORMAT_NONGDI = 5u,
		DISPLAYCONFIG_PIXELFORMAT_FORCE_UINT32 = uint.MaxValue
	}

	public enum DISPLAYCONFIG_MODE_INFO_TYPE : uint
	{
		DISPLAYCONFIG_MODE_INFO_TYPE_SOURCE = 1u,
		DISPLAYCONFIG_MODE_INFO_TYPE_TARGET = 2u,
		DISPLAYCONFIG_MODE_INFO_TYPE_FORCE_UINT32 = uint.MaxValue
	}

	public enum DISPLAYCONFIG_DEVICE_INFO_TYPE : uint
	{
		DISPLAYCONFIG_DEVICE_INFO_GET_SOURCE_NAME = 1u,
		DISPLAYCONFIG_DEVICE_INFO_GET_TARGET_NAME = 2u,
		DISPLAYCONFIG_DEVICE_INFO_GET_TARGET_PREFERRED_MODE = 3u,
		DISPLAYCONFIG_DEVICE_INFO_GET_ADAPTER_NAME = 4u,
		DISPLAYCONFIG_DEVICE_INFO_SET_TARGET_PERSISTENCE = 5u,
		DISPLAYCONFIG_DEVICE_INFO_GET_TARGET_BASE_TYPE = 6u,
		DISPLAYCONFIG_DEVICE_INFO_FORCE_UINT32 = uint.MaxValue
	}

	public struct LUID
	{
		public uint LowPart;

		public int HighPart;
	}

	public struct DISPLAYCONFIG_PATH_SOURCE_INFO
	{
		public LUID adapterId;

		public uint id;

		public uint modeInfoIdx;

		public uint statusFlags;
	}

	public struct DISPLAYCONFIG_PATH_TARGET_INFO
	{
		public LUID adapterId;

		public uint id;

		public uint modeInfoIdx;

		private DISPLAYCONFIG_VIDEO_OUTPUT_TECHNOLOGY outputTechnology;

		private DISPLAYCONFIG_ROTATION rotation;

		private DISPLAYCONFIG_SCALING scaling;

		private DISPLAYCONFIG_RATIONAL refreshRate;

		private DISPLAYCONFIG_SCANLINE_ORDERING scanLineOrdering;

		public bool targetAvailable;

		public uint statusFlags;
	}

	public struct DISPLAYCONFIG_RATIONAL
	{
		public uint Numerator;

		public uint Denominator;
	}

	public struct DISPLAYCONFIG_PATH_INFO
	{
		public DISPLAYCONFIG_PATH_SOURCE_INFO sourceInfo;

		public DISPLAYCONFIG_PATH_TARGET_INFO targetInfo;

		public uint flags;
	}

	public struct DISPLAYCONFIG_2DREGION
	{
		public uint cx;

		public uint cy;
	}

	public struct DISPLAYCONFIG_VIDEO_SIGNAL_INFO
	{
		public ulong pixelRate;

		public DISPLAYCONFIG_RATIONAL hSyncFreq;

		public DISPLAYCONFIG_RATIONAL vSyncFreq;

		public DISPLAYCONFIG_2DREGION activeSize;

		public DISPLAYCONFIG_2DREGION totalSize;

		public uint videoStandard;

		public DISPLAYCONFIG_SCANLINE_ORDERING scanLineOrdering;
	}

	public struct DISPLAYCONFIG_TARGET_MODE
	{
		public DISPLAYCONFIG_VIDEO_SIGNAL_INFO targetVideoSignalInfo;
	}

	public struct POINTL
	{
		private int x;

		private int y;
	}

	public struct DISPLAYCONFIG_SOURCE_MODE
	{
		public uint width;

		public uint height;

		public DISPLAYCONFIG_PIXELFORMAT pixelFormat;

		public POINTL position;
	}

	[StructLayout(LayoutKind.Explicit)]
	public struct DISPLAYCONFIG_MODE_INFO_UNION
	{
		[FieldOffset(0)]
		public DISPLAYCONFIG_TARGET_MODE targetMode;

		[FieldOffset(0)]
		public DISPLAYCONFIG_SOURCE_MODE sourceMode;
	}

	public struct DISPLAYCONFIG_MODE_INFO
	{
		public DISPLAYCONFIG_MODE_INFO_TYPE infoType;

		public uint id;

		public LUID adapterId;

		public DISPLAYCONFIG_MODE_INFO_UNION modeInfo;
	}

	public struct DISPLAYCONFIG_TARGET_DEVICE_NAME_FLAGS
	{
		public uint value;
	}

	public struct DISPLAYCONFIG_DEVICE_INFO_HEADER
	{
		public DISPLAYCONFIG_DEVICE_INFO_TYPE type;

		public uint size;

		public LUID adapterId;

		public uint id;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct DISPLAYCONFIG_TARGET_DEVICE_NAME
	{
		public DISPLAYCONFIG_DEVICE_INFO_HEADER header;

		public DISPLAYCONFIG_TARGET_DEVICE_NAME_FLAGS flags;

		public DISPLAYCONFIG_VIDEO_OUTPUT_TECHNOLOGY outputTechnology;

		public ushort edidManufactureId;

		public ushort edidProductCodeId;

		public uint connectorInstance;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
		public string monitorFriendlyDeviceName;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		public string monitorDevicePath;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct DISPLAYCONFIG_SOURCE_DEVICE_NAME
	{
		public DISPLAYCONFIG_DEVICE_INFO_HEADER header;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string viewGdiDeviceName;
	}

	public struct DisplayDevice
	{
		[MarshalAs(UnmanagedType.U4)]
		public int cb;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string DeviceName;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		public string DeviceString;

		[MarshalAs(UnmanagedType.U4)]
		public DisplayDeviceStateFlags StateFlags;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		public string DeviceID;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		public string DeviceKey;
	}

	[Flags]
	public enum DisplayDeviceStateFlags
	{
		AttachedToDesktop = 1,
		MultiDriver = 2,
		PrimaryDevice = 4,
		MirroringDriver = 8,
		VgaCompatible = 0x10,
		Removable = 0x20,
		ModesPruned = 0x8000000,
		Remote = 0x4000000,
		Disconnect = 0x2000000
	}

	private enum DM
	{
		Orientation = 1,
		PaperSize = 2,
		PaperLength = 4,
		PaperWidth = 8,
		Scale = 0x10,
		Position = 0x20,
		NUP = 0x40,
		DisplayOrientation = 0x80,
		Copies = 0x100,
		DefaultSource = 0x200,
		PrintQuality = 0x400,
		Color = 0x800,
		Duplex = 0x1000,
		YResolution = 0x2000,
		TTOption = 0x4000,
		Collate = 0x8000,
		FormName = 0x10000,
		LogPixels = 0x20000,
		BitsPerPixel = 0x40000,
		PelsWidth = 0x80000,
		PelsHeight = 0x100000,
		DisplayFlags = 0x200000,
		DisplayFrequency = 0x400000,
		ICMMethod = 0x800000,
		ICMIntent = 0x1000000,
		MediaType = 0x2000000,
		DitherType = 0x4000000,
		PanningWidth = 0x8000000,
		PanningHeight = 0x10000000,
		DisplayFixedOutput = 0x20000000
	}

	[StructLayout(LayoutKind.Explicit)]
	private struct DEVMODE
	{
		public const int CCHDEVICENAME = 32;

		public const int CCHFORMNAME = 32;

		[FieldOffset(0)]
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string dmDeviceName;

		[FieldOffset(32)]
		public short dmSpecVersion;

		[FieldOffset(34)]
		public short dmDriverVersion;

		[FieldOffset(36)]
		public short dmSize;

		[FieldOffset(38)]
		public short dmDriverExtra;

		[FieldOffset(40)]
		public DM dmFields;

		[FieldOffset(44)]
		private short dmOrientation;

		[FieldOffset(46)]
		private short dmPaperSize;

		[FieldOffset(48)]
		private short dmPaperLength;

		[FieldOffset(50)]
		private short dmPaperWidth;

		[FieldOffset(52)]
		private short dmScale;

		[FieldOffset(54)]
		private short dmCopies;

		[FieldOffset(56)]
		private short dmDefaultSource;

		[FieldOffset(58)]
		private short dmPrintQuality;

		[FieldOffset(44)]
		public POINTL dmPosition;

		[FieldOffset(52)]
		public int dmDisplayOrientation;

		[FieldOffset(56)]
		public int dmDisplayFixedOutput;

		[FieldOffset(60)]
		public short dmColor;

		[FieldOffset(62)]
		public short dmDuplex;

		[FieldOffset(64)]
		public short dmYResolution;

		[FieldOffset(66)]
		public short dmTTOption;

		[FieldOffset(68)]
		public short dmCollate;

		[FieldOffset(72)]
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string dmFormName;

		[FieldOffset(102)]
		public short dmLogPixels;

		[FieldOffset(104)]
		public int dmBitsPerPel;

		[FieldOffset(108)]
		public int dmPelsWidth;

		[FieldOffset(112)]
		public int dmPelsHeight;

		[FieldOffset(116)]
		public int dmDisplayFlags;

		[FieldOffset(116)]
		public int dmNup;

		[FieldOffset(120)]
		public int dmDisplayFrequency;
	}

	public const int ERROR_SUCCESS = 0;

	[DllImport("user32.dll")]
	public static extern int GetDisplayConfigBufferSizes(QUERY_DEVICE_CONFIG_FLAGS Flags, out uint NumPathArrayElements, out uint NumModeInfoArrayElements);

	[DllImport("user32.dll")]
	public static extern int QueryDisplayConfig(QUERY_DEVICE_CONFIG_FLAGS Flags, ref uint NumPathArrayElements, [Out] DISPLAYCONFIG_PATH_INFO[] PathInfoArray, ref uint NumModeInfoArrayElements, [Out] DISPLAYCONFIG_MODE_INFO[] ModeInfoArray, IntPtr CurrentTopologyId);

	[DllImport("user32.dll")]
	public static extern int DisplayConfigGetDeviceInfo(ref DISPLAYCONFIG_TARGET_DEVICE_NAME deviceName);

	[DllImport("user32.dll")]
	public static extern int DisplayConfigGetDeviceInfo(ref DISPLAYCONFIG_SOURCE_DEVICE_NAME deviceName);

	[DllImport("user32.dll")]
	private static extern bool EnumDisplayDevices(string lpDevice, uint iDevNum, ref DisplayDevice lpDisplayDevice, uint dwFlags);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern int ChangeDisplaySettingsEx(string lpszDeviceName, ref DEVMODE lpDevMode, IntPtr hwnd, uint dwflags, IntPtr lParam);

	public static bool IsPrimaryDevice(DisplayDevice device)
	{
		if ((device.StateFlags & DisplayDeviceStateFlags.PrimaryDevice) == DisplayDeviceStateFlags.PrimaryDevice)
		{
			return true;
		}
		return false;
	}

	public static bool FindDevice(string deviceName, ref DisplayDevice matchedDevice)
	{
		DisplayDevice lpDisplayDevice = default(DisplayDevice);
		lpDisplayDevice.cb = Marshal.SizeOf(lpDisplayDevice);
		try
		{
			for (uint num = 0u; EnumDisplayDevices(null, num, ref lpDisplayDevice, 0u); num++)
			{
				if (lpDisplayDevice.DeviceName == deviceName)
				{
					matchedDevice = lpDisplayDevice;
					return true;
				}
				lpDisplayDevice.cb = Marshal.SizeOf(lpDisplayDevice);
			}
		}
		catch (Exception)
		{
		}
		return false;
	}

	public static Dictionary<string, string> Query()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (GetDisplayConfigBufferSizes(QUERY_DEVICE_CONFIG_FLAGS.QDC_ONLY_ACTIVE_PATHS, out var NumPathArrayElements, out var NumModeInfoArrayElements) != 0)
		{
			return null;
		}
		DISPLAYCONFIG_PATH_INFO[] array = new DISPLAYCONFIG_PATH_INFO[NumPathArrayElements];
		DISPLAYCONFIG_MODE_INFO[] modeInfoArray = new DISPLAYCONFIG_MODE_INFO[NumModeInfoArrayElements];
		if (QueryDisplayConfig(QUERY_DEVICE_CONFIG_FLAGS.QDC_ONLY_ACTIVE_PATHS, ref NumPathArrayElements, array, ref NumModeInfoArrayElements, modeInfoArray, IntPtr.Zero) != 0 || NumPathArrayElements == 0)
		{
			return null;
		}
		string empty = string.Empty;
		string empty2 = string.Empty;
		for (int i = 0; i < NumPathArrayElements; i++)
		{
			empty = GetGDIDeviceName(array[i].sourceInfo.adapterId, array[i].sourceInfo.id);
			empty2 = GetMonitorFriendlyName(array[i].targetInfo.adapterId, array[i].targetInfo.id);
			if (!dictionary.TryGetValue(empty, out var _))
			{
				dictionary.Add(empty, empty2);
				continue;
			}
			Dictionary<string, string> dictionary2 = dictionary;
			string key = empty;
			dictionary2[key] = dictionary2[key] + "|" + empty2;
		}
		return dictionary;
	}

	public static List<DeviceOutputTopologyInfo> QueryOutputTopology()
	{
		List<DeviceOutputTopologyInfo> list = new List<DeviceOutputTopologyInfo>();
		if (GetDisplayConfigBufferSizes(QUERY_DEVICE_CONFIG_FLAGS.QDC_ONLY_ACTIVE_PATHS, out var NumPathArrayElements, out var NumModeInfoArrayElements) != 0)
		{
			return null;
		}
		DISPLAYCONFIG_PATH_INFO[] array = new DISPLAYCONFIG_PATH_INFO[NumPathArrayElements];
		DISPLAYCONFIG_MODE_INFO[] modeInfoArray = new DISPLAYCONFIG_MODE_INFO[NumModeInfoArrayElements];
		if (QueryDisplayConfig(QUERY_DEVICE_CONFIG_FLAGS.QDC_ONLY_ACTIVE_PATHS, ref NumPathArrayElements, array, ref NumModeInfoArrayElements, modeInfoArray, IntPtr.Zero) != 0 || NumPathArrayElements == 0)
		{
			return null;
		}
		for (int i = 0; i < NumPathArrayElements; i++)
		{
			DISPLAYCONFIG_VIDEO_OUTPUT_TECHNOLOGY monitorOutputTopologyFriendlyString = GetMonitorOutputTopologyFriendlyString(array[i].targetInfo.adapterId, array[i].targetInfo.id);
			string monitorFriendlyName = GetMonitorFriendlyName(array[i].targetInfo.adapterId, array[i].targetInfo.id);
			string[] array2 = monitorFriendlyName.Split(new char[1] { ' ' });
			if (array2.Count() > 1 && array2[0].ToLowerInvariant().Equals("msi"))
			{
				list.Add(new DeviceOutputTopologyInfo(monitorOutputTopologyFriendlyString, array2[1]));
			}
			else
			{
				list.Add(new DeviceOutputTopologyInfo(monitorOutputTopologyFriendlyString, monitorFriendlyName));
			}
		}
		return list;
	}

	private static bool CompareID(LUID idA, LUID idB)
	{
		if (idA.HighPart == idB.HighPart && idA.LowPart == idB.LowPart)
		{
			return true;
		}
		return false;
	}

	private static string GetGDIDeviceName(LUID adapterId, uint sourceId)
	{
		DISPLAYCONFIG_SOURCE_DEVICE_NAME deviceName = default(DISPLAYCONFIG_SOURCE_DEVICE_NAME);
		DISPLAYCONFIG_DEVICE_INFO_HEADER header = default(DISPLAYCONFIG_DEVICE_INFO_HEADER);
		header.size = (uint)Marshal.SizeOf(typeof(DISPLAYCONFIG_SOURCE_DEVICE_NAME));
		header.adapterId = adapterId;
		header.id = sourceId;
		header.type = DISPLAYCONFIG_DEVICE_INFO_TYPE.DISPLAYCONFIG_DEVICE_INFO_GET_SOURCE_NAME;
		deviceName.header = header;
		if (DisplayConfigGetDeviceInfo(ref deviceName) != 0)
		{
			return string.Empty;
		}
		return deviceName.viewGdiDeviceName;
	}

	private static string GetMonitorFriendlyName(LUID adapterId, uint targetId)
	{
		DISPLAYCONFIG_TARGET_DEVICE_NAME deviceName = new DISPLAYCONFIG_TARGET_DEVICE_NAME
		{
			header = 
			{
				size = (uint)Marshal.SizeOf(typeof(DISPLAYCONFIG_TARGET_DEVICE_NAME)),
				adapterId = adapterId,
				id = targetId,
				type = DISPLAYCONFIG_DEVICE_INFO_TYPE.DISPLAYCONFIG_DEVICE_INFO_GET_TARGET_NAME
			}
		};
		int num = DisplayConfigGetDeviceInfo(ref deviceName);
		if (num != 0)
		{
			throw new Win32Exception(num);
		}
		if (!string.IsNullOrEmpty(deviceName.monitorFriendlyDeviceName))
		{
			return deviceName.monitorFriendlyDeviceName;
		}
		return GetOutputTopologyFriendlyString(deviceName.outputTechnology);
	}

	private static DISPLAYCONFIG_VIDEO_OUTPUT_TECHNOLOGY GetMonitorOutputTopologyFriendlyString(LUID adapterId, uint targetId)
	{
		DISPLAYCONFIG_TARGET_DEVICE_NAME deviceName = new DISPLAYCONFIG_TARGET_DEVICE_NAME
		{
			header = 
			{
				size = (uint)Marshal.SizeOf(typeof(DISPLAYCONFIG_TARGET_DEVICE_NAME)),
				adapterId = adapterId,
				id = targetId,
				type = DISPLAYCONFIG_DEVICE_INFO_TYPE.DISPLAYCONFIG_DEVICE_INFO_GET_TARGET_NAME
			}
		};
		int num = DisplayConfigGetDeviceInfo(ref deviceName);
		if (num != 0)
		{
			throw new Win32Exception(num);
		}
		return deviceName.outputTechnology;
	}

	private static string GetOutputTopologyFriendlyString(DISPLAYCONFIG_VIDEO_OUTPUT_TECHNOLOGY outputTopology)
	{
		string empty = string.Empty;
		return outputTopology switch
		{
			DISPLAYCONFIG_VIDEO_OUTPUT_TECHNOLOGY.DISPLAYCONFIG_OUTPUT_TECHNOLOGY_HD15 => "VGA", 
			DISPLAYCONFIG_VIDEO_OUTPUT_TECHNOLOGY.DISPLAYCONFIG_OUTPUT_TECHNOLOGY_COMPONENT_VIDEO => "COMPONENT VIDEO", 
			DISPLAYCONFIG_VIDEO_OUTPUT_TECHNOLOGY.DISPLAYCONFIG_OUTPUT_TECHNOLOGY_COMPOSITE_VIDEO => "COMPOSITE VIDEO", 
			DISPLAYCONFIG_VIDEO_OUTPUT_TECHNOLOGY.DISPLAYCONFIG_OUTPUT_TECHNOLOGY_D_JPN => "Japanese D", 
			DISPLAYCONFIG_VIDEO_OUTPUT_TECHNOLOGY.DISPLAYCONFIG_OUTPUT_TECHNOLOGY_DISPLAYPORT_EMBEDDED => "DISPLAYPORT EMBEDDED", 
			DISPLAYCONFIG_VIDEO_OUTPUT_TECHNOLOGY.DISPLAYCONFIG_OUTPUT_TECHNOLOGY_DISPLAYPORT_EXTERNAL => "DISPLAYPORT EXTERNAL", 
			DISPLAYCONFIG_VIDEO_OUTPUT_TECHNOLOGY.DISPLAYCONFIG_OUTPUT_TECHNOLOGY_DVI => "DVI", 
			DISPLAYCONFIG_VIDEO_OUTPUT_TECHNOLOGY.DISPLAYCONFIG_OUTPUT_TECHNOLOGY_HDMI => "HDMI", 
			DISPLAYCONFIG_VIDEO_OUTPUT_TECHNOLOGY.DISPLAYCONFIG_OUTPUT_TECHNOLOGY_INTERNAL => "Internal", 
			DISPLAYCONFIG_VIDEO_OUTPUT_TECHNOLOGY.DISPLAYCONFIG_OUTPUT_TECHNOLOGY_LVDS => "LVDS", 
			DISPLAYCONFIG_VIDEO_OUTPUT_TECHNOLOGY.DISPLAYCONFIG_OUTPUT_TECHNOLOGY_MIRACAST => "Miracast", 
			DISPLAYCONFIG_VIDEO_OUTPUT_TECHNOLOGY.DISPLAYCONFIG_OUTPUT_TECHNOLOGY_SDI => "SDI", 
			DISPLAYCONFIG_VIDEO_OUTPUT_TECHNOLOGY.DISPLAYCONFIG_OUTPUT_TECHNOLOGY_SDTVDONGLE => "SDTV", 
			DISPLAYCONFIG_VIDEO_OUTPUT_TECHNOLOGY.DISPLAYCONFIG_OUTPUT_TECHNOLOGY_SVIDEO => "S-video", 
			DISPLAYCONFIG_VIDEO_OUTPUT_TECHNOLOGY.DISPLAYCONFIG_OUTPUT_TECHNOLOGY_UDI_EMBEDDED => "UDI embedded", 
			DISPLAYCONFIG_VIDEO_OUTPUT_TECHNOLOGY.DISPLAYCONFIG_OUTPUT_TECHNOLOGY_UDI_EXTERNAL => "UDI external", 
			_ => "Unknown", 
		};
	}
}
