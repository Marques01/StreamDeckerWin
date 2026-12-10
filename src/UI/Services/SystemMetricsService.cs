using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using UI.Services.Interfaces;

namespace UI.Services
{
    /// <summary>Lê CPU, RAM, GPU e Disco e mantém o histórico para os sparklines.</summary>
    public sealed class SystemMetricsService : ISystemMetricsServices, IDisposable
    {
        public const int HistorySize = 24;

        private PerformanceCounter? cpuCounter;
        private PerformanceCounter? diskCounter;

        private readonly List<int> cpuHistory = Enumerable.Repeat(35, HistorySize).ToList();
        private readonly List<int> ramHistory = Enumerable.Repeat(34, HistorySize).ToList();

        public int CpuUsage { get; private set; }
        public int RamUsage { get; private set; } = 34;
        public int DiskUsage { get; private set; }

        public IReadOnlyList<int> CpuHistory => cpuHistory;
        public IReadOnlyList<int> RamHistory => ramHistory;

        public SystemMetricsService()
        {
            if (!OperatingSystem.IsWindows())
                return;

            cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
            cpuCounter.NextValue();

            diskCounter = new PerformanceCounter("PhysicalDisk", "% Disk Time", "_Total");
            diskCounter.NextValue();
        }

        /// <summary>Atualiza todas as métricas de uma vez.</summary>
        public void Update()
        {
            UpdateCpu();
            UpdateRam();
            //UpdateGpu();
            UpdateDisk();
        }

        private void UpdateCpu()
        {
            if (cpuCounter is null)
                return;

            CpuUsage = Math.Clamp((int)Math.Round(cpuCounter.NextValue()), 0, 100);
            Push(cpuHistory, CpuUsage);
        }

        private void UpdateRam()
        {
            if (!OperatingSystem.IsWindows())
                return;

            var status = new MemoryStatusEx { Length = (uint)Marshal.SizeOf<MemoryStatusEx>() };

            if (GlobalMemoryStatusEx(ref status))
                RamUsage = Math.Clamp((int)status.MemoryLoad, 0, 100);

            Push(ramHistory, RamUsage);
        }
        private void UpdateDisk()
        {
            if (!OperatingSystem.IsWindows() || diskCounter is null)
                return;

            DiskUsage = Math.Clamp((int)Math.Round(diskCounter.NextValue()), 0, 100);
        }

        private static void Push(List<int> history, int value)
        {
            history.RemoveAt(0);
            history.Add(value);
        }

        public void Dispose()
        {
            cpuCounter?.Dispose();
            diskCounter?.Dispose();
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct MemoryStatusEx
        {
            public uint Length;
            public uint MemoryLoad;
            public ulong TotalPhysicalMemory;
            public ulong AvailablePhysicalMemory;
            public ulong TotalPageFile;
            public ulong AvailablePageFile;
            public ulong TotalVirtualMemory;
            public ulong AvailableVirtualMemory;
            public ulong AvailableExtendedVirtualMemory;
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GlobalMemoryStatusEx(ref MemoryStatusEx memoryStatus);
    }
}


