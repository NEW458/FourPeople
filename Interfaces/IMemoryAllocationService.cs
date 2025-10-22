using System;
using MyWpfApp.Models;

namespace MyWpfApp.Interfaces
{
    /// <summary>
    /// 简单的内存分配接口 - 接收包裹并分配到货架
    /// </summary>
    public interface IMemoryAllocationService
    {
        /// <summary>
        /// 接收一个包裹（进程）并尝试分配到货架上
        /// </summary>
        /// <param name="processName">进程名称（包裹标签）</param>
        /// <param name="memorySize">需要的内存大小（KB）</param>
        /// <param name="allocatedProcessId">分配成功后的进程ID</param>
        /// <param name="message">操作结果消息</param>
        /// <returns>是否分配成功</returns>
        bool ReceivePackage(string processName, int memorySize, out string allocatedProcessId, out string message);

        /// <summary>
        /// 释放指定的包裹（进程）
        /// </summary>
        /// <param name="processId">进程ID</param>
        /// <param name="message">操作结果消息</param>
        /// <returns>是否释放成功</returns>
        bool ReleasePackage(string processId, out string message);

        /// <summary>
        /// 获取内存统计信息
        /// </summary>
        string GetStatistics();

        /// <summary>
        /// 当包裹状态变化时触发（可选）
        /// </summary>
        event EventHandler<PackageEventArgs>? PackageStatusChanged;
    }

    /// <summary>
    /// 包裹事件参数
    /// </summary>
    public class PackageEventArgs : EventArgs
    {
        public string ProcessId { get; set; }
        public string ProcessName { get; set; }
        public int MemorySize { get; set; }
        public bool IsAllocated { get; set; }
        public string Message { get; set; }

        public PackageEventArgs(string processId, string processName, int memorySize, bool isAllocated, string message)
        {
            ProcessId = processId;
            ProcessName = processName;
            MemorySize = memorySize;
            IsAllocated = isAllocated;
            Message = message;
        }
    }
}
