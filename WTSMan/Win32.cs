using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace WTSMan
{
    public enum WtsConnectState
    {
        Active = 0,
        Connected = 1,
        ConnectQuery = 2,
        Shadow = 3,
        Disconnected = 4,
        Idle = 5,
        Listen = 6,
        Reset = 7,
        Down = 8,
        Init = 9
    }

    public class WtsSessionSummary
    {
        public int SessionId { get; set; }
        public string StationName { get; set; }
        public string UserName { get; set; }
        public string DomainName { get; set; }
        public WtsConnectState State { get; set; }

        public string DisplayUser
        {
            get
            {
                if (string.IsNullOrEmpty(UserName))
                {
                    return "(none)";
                }
                if (!string.IsNullOrEmpty(DomainName))
                {
                    return DomainName + "\\" + UserName;
                }
                return UserName;
            }
        }
    }

    public class MemorySummary
    {
        public uint MemoryLoadPercent { get; set; }
        public ulong TotalBytes { get; set; }
        public ulong AvailableBytes { get; set; }
        public ulong UsedBytes
        {
            get { return TotalBytes >= AvailableBytes ? TotalBytes - AvailableBytes : 0; }
        }
    }

    class Win32
    {
        private static readonly IntPtr WTS_CURRENT_SERVER_HANDLE = IntPtr.Zero;
        private const int WTS_CURRENT_SESSION = -1;

        private const uint EXIT_NORMAL = 0x00000000;
        private const uint EXIT_FORCE = 0x00000004;

        private enum WTS_INFO_CLASS
        {
            WTSUserName = 5,
            WTSWinStationName = 6,
            WTSDomainName = 7,
            WTSClientName = 10,
            WTSClientAddress = 14
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct WTS_SESSION_INFO
        {
            public int SessionId;
            public IntPtr pWinStationName;
            public WtsConnectState State;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct WTS_CLIENT_ADDRESS
        {
            public uint AddressFamily;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 20)]
            public byte[] Address;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        private struct MEMORYSTATUSEX
        {
            public uint dwLength;
            public uint dwMemoryLoad;
            public ulong ullTotalPhys;
            public ulong ullAvailPhys;
            public ulong ullTotalPageFile;
            public ulong ullAvailPageFile;
            public ulong ullTotalVirtual;
            public ulong ullAvailVirtual;
            public ulong ullAvailExtendedVirtual;
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool ExitWindowsEx(uint uFlags, uint dwReason);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool LockWorkStation();

        [DllImport("wtsapi32.dll", SetLastError = true)]
        private static extern bool WTSDisconnectSession(IntPtr hServer, int sessionId, bool bWait);

        [DllImport("wtsapi32.dll", SetLastError = true)]
        private static extern bool WTSLogoffSession(IntPtr hServer, int sessionId, bool bWait);

        [DllImport("wtsapi32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        private static extern bool WTSEnumerateSessions(
            IntPtr hServer,
            int reserved,
            int version,
            out IntPtr ppSessionInfo,
            out int pCount);

        [DllImport("wtsapi32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        private static extern bool WTSQuerySessionInformation(
            IntPtr hServer,
            int sessionId,
            WTS_INFO_CLASS wtsInfoClass,
            out IntPtr ppBuffer,
            out uint pBytesReturned);

        [DllImport("wtsapi32.dll")]
        private static extern void WTSFreeMemory(IntPtr pMemory);

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        private static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX lpBuffer);

        [DllImport("kernel32.dll")]
        private static extern ulong GetTickCount64();

        public static bool LogOff(bool force)
        {
            if (force)
            {
                return ExitWindowsEx(EXIT_FORCE, 0);
            }
            return ExitWindowsEx(EXIT_NORMAL, 0);
        }

        public static bool LockSession()
        {
            return LockWorkStation();
        }

        public static bool DisconnectCurrentSession()
        {
            return WTSDisconnectSession(WTS_CURRENT_SERVER_HANDLE, WTS_CURRENT_SESSION, false);
        }

        public static bool DisconnectSession(int sessionId)
        {
            return WTSDisconnectSession(WTS_CURRENT_SERVER_HANDLE, sessionId, false);
        }

        public static bool LogoffSession(int sessionId)
        {
            return WTSLogoffSession(WTS_CURRENT_SERVER_HANDLE, sessionId, false);
        }

        public static string GetCurrentClientName()
        {
            return QuerySessionString(WTS_CURRENT_SESSION, WTS_INFO_CLASS.WTSClientName);
        }

        public static string GetCurrentClientIp()
        {
            IntPtr buffer = IntPtr.Zero;
            uint bytesReturned = 0;
            try
            {
                if (!WTSQuerySessionInformation(
                    WTS_CURRENT_SERVER_HANDLE,
                    WTS_CURRENT_SESSION,
                    WTS_INFO_CLASS.WTSClientAddress,
                    out buffer,
                    out bytesReturned))
                {
                    return string.Empty;
                }

                if (buffer == IntPtr.Zero || bytesReturned < Marshal.SizeOf(typeof(WTS_CLIENT_ADDRESS)))
                {
                    return string.Empty;
                }

                WTS_CLIENT_ADDRESS addr = (WTS_CLIENT_ADDRESS)Marshal.PtrToStructure(buffer, typeof(WTS_CLIENT_ADDRESS));
                // AF_INET == 2
                if (addr.AddressFamily == 2 && addr.Address != null && addr.Address.Length >= 6)
                {
                    return string.Format("{0}.{1}.{2}.{3}",
                        addr.Address[2], addr.Address[3], addr.Address[4], addr.Address[5]);
                }
                return string.Empty;
            }
            catch
            {
                return string.Empty;
            }
            finally
            {
                if (buffer != IntPtr.Zero)
                {
                    WTSFreeMemory(buffer);
                }
            }
        }

        public static List<WtsSessionSummary> GetSessions()
        {
            List<WtsSessionSummary> list = new List<WtsSessionSummary>();
            IntPtr ppSessionInfo = IntPtr.Zero;
            int count = 0;

            try
            {
                if (!WTSEnumerateSessions(WTS_CURRENT_SERVER_HANDLE, 0, 1, out ppSessionInfo, out count))
                {
                    return list;
                }

                int structSize = Marshal.SizeOf(typeof(WTS_SESSION_INFO));
                for (int i = 0; i < count; i++)
                {
                    IntPtr current = new IntPtr(ppSessionInfo.ToInt64() + (i * structSize));
                    WTS_SESSION_INFO info = (WTS_SESSION_INFO)Marshal.PtrToStructure(current, typeof(WTS_SESSION_INFO));

                    string station = info.pWinStationName != IntPtr.Zero
                        ? Marshal.PtrToStringAuto(info.pWinStationName)
                        : string.Empty;

                    WtsSessionSummary summary = new WtsSessionSummary();
                    summary.SessionId = info.SessionId;
                    summary.StationName = string.IsNullOrEmpty(station) ? "-" : station;
                    summary.State = info.State;
                    summary.UserName = QuerySessionString(info.SessionId, WTS_INFO_CLASS.WTSUserName);
                    summary.DomainName = QuerySessionString(info.SessionId, WTS_INFO_CLASS.WTSDomainName);
                    list.Add(summary);
                }
            }
            catch
            {
                // Return partial/empty list if WTS service is unavailable
            }
            finally
            {
                if (ppSessionInfo != IntPtr.Zero)
                {
                    WTSFreeMemory(ppSessionInfo);
                }
            }

            return list;
        }

        public static MemorySummary GetMemorySummary()
        {
            MEMORYSTATUSEX mem = new MEMORYSTATUSEX();
            mem.dwLength = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX));
            if (!GlobalMemoryStatusEx(ref mem))
            {
                return null;
            }

            MemorySummary summary = new MemorySummary();
            summary.MemoryLoadPercent = mem.dwMemoryLoad;
            summary.TotalBytes = mem.ullTotalPhys;
            summary.AvailableBytes = mem.ullAvailPhys;
            return summary;
        }

        public static TimeSpan GetSystemUptime()
        {
            try
            {
                ulong ms = GetTickCount64();
                return TimeSpan.FromMilliseconds(ms);
            }
            catch (EntryPointNotFoundException)
            {
                uint ms32 = (uint)Environment.TickCount;
                return TimeSpan.FromMilliseconds(ms32);
            }
        }

        private static string QuerySessionString(int sessionId, WTS_INFO_CLASS infoClass)
        {
            IntPtr buffer = IntPtr.Zero;
            uint bytesReturned = 0;
            try
            {
                if (!WTSQuerySessionInformation(
                    WTS_CURRENT_SERVER_HANDLE,
                    sessionId,
                    infoClass,
                    out buffer,
                    out bytesReturned))
                {
                    return string.Empty;
                }

                if (buffer == IntPtr.Zero || bytesReturned == 0)
                {
                    return string.Empty;
                }

                string value = Marshal.PtrToStringAuto(buffer);
                return value ?? string.Empty;
            }
            catch
            {
                return string.Empty;
            }
            finally
            {
                if (buffer != IntPtr.Zero)
                {
                    WTSFreeMemory(buffer);
                }
            }
        }
    }
}
