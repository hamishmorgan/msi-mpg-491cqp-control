using System;
using System.IO;
using System.Runtime.InteropServices;

namespace GamingMonitor.Helper;

public class ProcessExtensions
{
	private struct TOKEN_PRIVILEGES
	{
		public uint PrivilegeCount;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
		public LUID_AND_ATTRIBUTES[] Privileges;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 4)]
	private struct LUID_AND_ATTRIBUTES
	{
		public LUID Luid;

		public uint Attributes;
	}

	private struct LUID
	{
		public uint LowPart;

		public int HighPart;
	}

	[Flags]
	private enum ProcessAccessFlags : uint
	{
		All = 0x1F0FFFu,
		Terminate = 1u,
		CreateThread = 2u,
		VirtualMemoryOperation = 8u,
		VirtualMemoryRead = 0x10u,
		VirtualMemoryWrite = 0x20u,
		DuplicateHandle = 0x40u,
		CreateProcess = 0x80u,
		SetQuota = 0x100u,
		SetInformation = 0x200u,
		QueryInformation = 0x400u,
		QueryLimitedInformation = 0x1000u,
		Synchronize = 0x100000u
	}

	private enum SECURITY_IMPERSONATION_LEVEL
	{
		SecurityAnonymous,
		SecurityIdentification,
		SecurityImpersonation,
		SecurityDelegation
	}

	private enum TOKEN_TYPE
	{
		TokenPrimary = 1,
		TokenImpersonation
	}

	private struct PROCESS_INFORMATION
	{
		public IntPtr hProcess;

		public IntPtr hThread;

		public int dwProcessId;

		public int dwThreadId;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct STARTUPINFO
	{
		public int cb;

		public string lpReserved;

		public string lpDesktop;

		public string lpTitle;

		public int dwX;

		public int dwY;

		public int dwXSize;

		public int dwYSize;

		public int dwXCountChars;

		public int dwYCountChars;

		public int dwFillAttribute;

		public int dwFlags;

		public short wShowWindow;

		public short cbReserved2;

		public IntPtr lpReserved2;

		public IntPtr hStdInput;

		public IntPtr hStdOutput;

		public IntPtr hStdError;
	}

	public static void RunAsDesktopUser(string fileName)
	{
		if (string.IsNullOrWhiteSpace(fileName))
		{
			throw new ArgumentException("Value cannot be null or whitespace.", "fileName");
		}
		IntPtr phtok = IntPtr.Zero;
		try
		{
			if (!OpenProcessToken(GetCurrentProcess(), 32, ref phtok))
			{
				return;
			}
			TOKEN_PRIVILEGES newst = new TOKEN_PRIVILEGES
			{
				PrivilegeCount = 1u,
				Privileges = new LUID_AND_ATTRIBUTES[1]
			};
			if (!LookupPrivilegeValue(null, "SeIncreaseQuotaPrivilege", ref newst.Privileges[0].Luid))
			{
				return;
			}
			newst.Privileges[0].Attributes = 2u;
			if (!AdjustTokenPrivileges(phtok, disall: false, ref newst, 0, IntPtr.Zero, IntPtr.Zero))
			{
				return;
			}
		}
		finally
		{
			CloseHandle(phtok);
		}
		IntPtr shellWindow = GetShellWindow();
		if (shellWindow == IntPtr.Zero)
		{
			return;
		}
		IntPtr intPtr = IntPtr.Zero;
		IntPtr phtok2 = IntPtr.Zero;
		IntPtr phNewToken = IntPtr.Zero;
		try
		{
			if (GetWindowThreadProcessId(shellWindow, out var lpdwProcessId) == 0)
			{
				return;
			}
			intPtr = OpenProcess(ProcessAccessFlags.QueryInformation, bInheritHandle: false, lpdwProcessId);
			if (!(intPtr == IntPtr.Zero) && OpenProcessToken(intPtr, 2, ref phtok2))
			{
				uint dwDesiredAccess = 395u;
				if (DuplicateTokenEx(phtok2, dwDesiredAccess, IntPtr.Zero, SECURITY_IMPERSONATION_LEVEL.SecurityImpersonation, TOKEN_TYPE.TokenPrimary, out phNewToken))
				{
					STARTUPINFO lpStartupInfo = default(STARTUPINFO);
					PROCESS_INFORMATION lpProcessInformation = default(PROCESS_INFORMATION);
					CreateProcessWithTokenW(phNewToken, 0, fileName, "", 0, IntPtr.Zero, Path.GetDirectoryName(fileName), ref lpStartupInfo, out lpProcessInformation);
				}
			}
		}
		finally
		{
			CloseHandle(phtok2);
			CloseHandle(phNewToken);
			CloseHandle(intPtr);
		}
	}

	[DllImport("kernel32.dll", ExactSpelling = true)]
	private static extern IntPtr GetCurrentProcess();

	[DllImport("advapi32.dll", ExactSpelling = true, SetLastError = true)]
	private static extern bool OpenProcessToken(IntPtr h, int acc, ref IntPtr phtok);

	[DllImport("advapi32.dll", SetLastError = true)]
	private static extern bool LookupPrivilegeValue(string host, string name, ref LUID pluid);

	[DllImport("advapi32.dll", ExactSpelling = true, SetLastError = true)]
	private static extern bool AdjustTokenPrivileges(IntPtr htok, bool disall, ref TOKEN_PRIVILEGES newst, int len, IntPtr prev, IntPtr relen);

	[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool CloseHandle(IntPtr hObject);

	[DllImport("user32.dll")]
	private static extern IntPtr GetShellWindow();

	[DllImport("user32.dll", SetLastError = true)]
	private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern IntPtr OpenProcess(ProcessAccessFlags processAccess, bool bInheritHandle, uint processId);

	[DllImport("advapi32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern bool DuplicateTokenEx(IntPtr hExistingToken, uint dwDesiredAccess, IntPtr lpTokenAttributes, SECURITY_IMPERSONATION_LEVEL impersonationLevel, TOKEN_TYPE tokenType, out IntPtr phNewToken);

	[DllImport("advapi32", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern bool CreateProcessWithTokenW(IntPtr hToken, int dwLogonFlags, string lpApplicationName, string lpCommandLine, int dwCreationFlags, IntPtr lpEnvironment, string lpCurrentDirectory, [In] ref STARTUPINFO lpStartupInfo, out PROCESS_INFORMATION lpProcessInformation);
}
