using System;
using System.Collections.Generic;
using MyWpfApp.Interfaces;

namespace MyWpfApp.Algorithms
{
    /// <summary>
    /// 简单的内存分配服务 - 货架包裹管理
    /// </summary>
    public class MemoryAllocationService : IMemoryAllocationService
    {
        private readonly MemoryManager memoryManager;
        private readonly Dictionary<string, string> processNames; // 存储进程ID到进程名称的映射

        /// <summary>
        /// 分配算法类型
        /// </summary>
        public enum AllocationAlgorithm
        {
            BestFit,   // 最佳适应
            FirstFit   // 首次适应
        }

        /// <summary>
        /// 当前使用的分配算法（默认：最佳适应）
        /// </summary>
        public AllocationAlgorithm CurrentAlgorithm { get; set; }

        /// <summary>
        /// 包裹状态变化事件
        /// </summary>
        public event EventHandler<PackageEventArgs>? PackageStatusChanged;

        public MemoryAllocationService(MemoryManager memoryManager, AllocationAlgorithm algorithm = AllocationAlgorithm.BestFit)
        {
            this.memoryManager = memoryManager ?? throw new ArgumentNullException(nameof(memoryManager));
            this.CurrentAlgorithm = algorithm;
            this.processNames = new Dictionary<string, string>();
        }

        /// <summary>
        /// 接收包裹并分配到货架
        /// </summary>
        public bool ReceivePackage(string processName, int memorySize, out string allocatedProcessId, out string message)
        {
            allocatedProcessId = string.Empty;
            message = string.Empty;

            // 验证输入
            if (string.IsNullOrWhiteSpace(processName))
            {
                message = "? 包裹标签（进程名称）不能为空";
                return false;
            }

            if (memorySize <= 0)
            {
                message = "? 包裹大小必须大于0";
                return false;
            }

            // 根据算法分配内存
            bool success;
            if (CurrentAlgorithm == AllocationAlgorithm.BestFit)
            {
                success = memoryManager.AllocateMemoryBestFit(memorySize, out allocatedProcessId, out message);
            }
            else
            {
                success = memoryManager.AllocateMemoryFirstFit(memorySize, out allocatedProcessId, out message);
            }

            // 如果分配成功，保存进程名称
            if (success)
            {
                processNames[allocatedProcessId] = processName;
                
                // 触发事件
                OnPackageStatusChanged(allocatedProcessId, processName, memorySize, true, 
                    $"?? 包裹 '{processName}' ({memorySize}KB) 已放置到货架，标签: {allocatedProcessId}");
            }

            return success;
        }

        /// <summary>
        /// 从货架释放包裹
        /// </summary>
        public bool ReleasePackage(string processId, out string message)
        {
            message = string.Empty;

            if (string.IsNullOrWhiteSpace(processId))
            {
                message = "? 进程ID不能为空";
                return false;
            }

            // 获取进程名称（如果存在）
            string processName = processNames.ContainsKey(processId) ? processNames[processId] : "未知";
            
            // 释放内存
            bool success = memoryManager.ReleaseMemory(processId, out message);

            if (success)
            {
                // 移除进程名称记录
                processNames.Remove(processId);
                
                // 触发事件
                OnPackageStatusChanged(processId, processName, 0, false, 
                    $"?? 包裹 '{processName}' (标签: {processId}) 已从货架取走");
            }

            return success;
        }

        /// <summary>
        /// 获取统计信息
        /// </summary>
        public string GetStatistics()
        {
            return memoryManager.GetMemoryStatistics();
        }

        /// <summary>
        /// 获取进程名称
        /// </summary>
        public string GetProcessName(string processId)
        {
            return processNames.ContainsKey(processId) ? processNames[processId] : "未知";
        }

        /// <summary>
        /// 触发包裹状态变化事件
        /// </summary>
        private void OnPackageStatusChanged(string processId, string processName, int memorySize, bool isAllocated, string message)
        {
            PackageStatusChanged?.Invoke(this, new PackageEventArgs(processId, processName, memorySize, isAllocated, message));
        }
    }
}
