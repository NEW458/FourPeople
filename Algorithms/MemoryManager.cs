using System;
using System.Collections.Generic;
using System.Linq;
using MyWpfApp.Models;

namespace MyWpfApp.Algorithms
{
    /// <summary>
    /// 内存管理器，实现动态分区算法
    /// </summary>
    public class MemoryManager
    {
        private List<MemoryBlock> memoryBlocks;
        private int totalMemorySize;
        private int nextProcessId = 1;

        public List<MemoryBlock> MemoryBlocks => memoryBlocks.ToList();
        public int TotalMemorySize => totalMemorySize;
        public int AllocatedMemory => memoryBlocks.Where(b => b.IsAllocated).Sum(b => b.Size);
        public int FreeMemory => memoryBlocks.Where(b => !b.IsAllocated).Sum(b => b.Size);

        public MemoryManager(int totalSize)
        {
            totalMemorySize = totalSize;
            memoryBlocks = new List<MemoryBlock>
            {
                new MemoryBlock(0, totalSize, false)
            };
        }

        /// <summary>
        /// 最佳适应算法分配内存
        /// </summary>
        public bool AllocateMemoryBestFit(int requestSize, out string processId, out string message)
        {
            processId = string.Empty;
            message = string.Empty;

            if (requestSize <= 0)
            {
                message = "请求的内存大小必须大于0";
                return false;
            }

            // 找到所有能满足请求的空闲块
            var availableBlocks = memoryBlocks
                .Where(b => !b.IsAllocated && b.Size >= requestSize)
                .OrderBy(b => b.Size) // 按大小升序排列，实现最佳适应
                .ToList();

            if (!availableBlocks.Any())
            {
                message = $"没有足够的连续空闲内存空间来满足 {requestSize} KB 的请求\n提示：可以尝试使用内存紧凑功能";
                return false;
            }

            // 选择最小的合适块
            var selectedBlock = availableBlocks.First();
            processId = $"P{nextProcessId++}";

            // 如果选中的块大小正好等于请求大小，直接分配
            if (selectedBlock.Size == requestSize)
            {
                selectedBlock.IsAllocated = true;
                selectedBlock.ProcessId = processId;
                selectedBlock.AllocationTime = DateTime.Now;
            }
            else
            {
                // 分割内存块
                var newAllocatedBlock = new MemoryBlock(selectedBlock.StartAddress, requestSize, true, processId);
                var newFreeBlock = new MemoryBlock(
                    selectedBlock.StartAddress + requestSize,
                    selectedBlock.Size - requestSize,
                    false
                );

                // 替换原来的块
                int index = memoryBlocks.IndexOf(selectedBlock);
                memoryBlocks.RemoveAt(index);
                memoryBlocks.Insert(index, newAllocatedBlock);
                memoryBlocks.Insert(index + 1, newFreeBlock);
            }

            message = $"✓ 成功为进程 {processId} 分配了 {requestSize} KB 内存";
            return true;
        }

        /// <summary>
        /// 首次适应算法分配内存
        /// </summary>
        public bool AllocateMemoryFirstFit(int requestSize, out string processId, out string message)
        {
            processId = string.Empty;
            message = string.Empty;

            if (requestSize <= 0)
            {
                message = "请求的内存大小必须大于0";
                return false;
            }

            // 找到第一个能满足请求的空闲块
            var selectedBlock = memoryBlocks.FirstOrDefault(b => !b.IsAllocated && b.Size >= requestSize);

            if (selectedBlock == null)
            {
                message = $"没有足够的连续空闲内存空间来满足 {requestSize} KB 的请求\n提示：可以尝试使用内存紧凑功能";
                return false;
            }

            processId = $"P{nextProcessId++}";

            // 如果选中的块大小正好等于请求大小，直接分配
            if (selectedBlock.Size == requestSize)
            {
                selectedBlock.IsAllocated = true;
                selectedBlock.ProcessId = processId;
                selectedBlock.AllocationTime = DateTime.Now;
            }
            else
            {
                // 分割内存块
                var newAllocatedBlock = new MemoryBlock(selectedBlock.StartAddress, requestSize, true, processId);
                var newFreeBlock = new MemoryBlock(
                    selectedBlock.StartAddress + requestSize,
                    selectedBlock.Size - requestSize,
                    false
                );

                // 替换原来的块
                int index = memoryBlocks.IndexOf(selectedBlock);
                memoryBlocks.RemoveAt(index);
                memoryBlocks.Insert(index, newAllocatedBlock);
                memoryBlocks.Insert(index + 1, newFreeBlock);
            }

            message = $"✓ 成功为进程 {processId} 分配了 {requestSize} KB 内存";
            return true;
        }

        /// <summary>
        /// 释放内存
        /// </summary>
        public bool ReleaseMemory(string processId, out string message)
        {
            message = "";

            var blockToRelease = memoryBlocks.FirstOrDefault(b => b.IsAllocated && b.ProcessId == processId);
            if (blockToRelease == null)
            {
                message = $"未找到进程 {processId} 的内存分配";
                return false;
            }

            int releasedSize = blockToRelease.Size;
            blockToRelease.IsAllocated = false;
            blockToRelease.ProcessId = null;

            // 合并相邻的空闲块
            MergeAdjacentFreeBlocks();

            message = $"✓ 成功释放进程 {processId} 的 {releasedSize} KB 内存";
            return true;
        }

        /// <summary>
        /// 内存紧凑 - 将所有已分配的内存块移动到内存起始位置，消除碎片
        /// </summary>
        public bool CompactMemory(out string message)
        {
            message = "";

            var allocatedBlocks = memoryBlocks.Where(b => b.IsAllocated).OrderBy(b => b.StartAddress).ToList();
            
            if (allocatedBlocks.Count == 0)
            {
                message = "没有已分配的内存块，无需紧凑";
                return false;
            }

            // 检查是否需要紧凑
            var freeBlocks = memoryBlocks.Where(b => !b.IsAllocated).ToList();
            if (freeBlocks.Count <= 1)
            {
                message = "内存已经是紧凑状态，无需操作";
                return false;
            }

            // 清空内存块列表
            memoryBlocks.Clear();

            // 将已分配的块按顺序放到内存起始位置
            int currentAddress = 0;
            foreach (var block in allocatedBlocks)
            {
                var newBlock = new MemoryBlock(currentAddress, block.Size, true, block.ProcessId)
                {
                    AllocationTime = block.AllocationTime
                };
                memoryBlocks.Add(newBlock);
                currentAddress += block.Size;
            }

            // 添加一个大的空闲块
            int freeSize = totalMemorySize - currentAddress;
            if (freeSize > 0)
            {
                memoryBlocks.Add(new MemoryBlock(currentAddress, freeSize, false));
            }

            int fragmentsEliminated = freeBlocks.Count - 1;
            message = $"✓ 内存紧凑完成！\n" +
                     $"• 移动了 {allocatedBlocks.Count} 个内存块\n" +
                     $"• 消除了 {fragmentsEliminated} 个碎片\n" +
                     $"• 合并后空闲内存: {freeSize} KB";
            return true;
        }

        /// <summary>
        /// 获取内存碎片数量
        /// </summary>
        public int GetFragmentCount()
        {
            return memoryBlocks.Count(b => !b.IsAllocated);
        }

        /// <summary>
        /// 获取最大连续空闲块大小
        /// </summary>
        public int GetMaxContinuousFreeSize()
        {
            var freeBlocks = memoryBlocks.Where(b => !b.IsAllocated).ToList();
            return freeBlocks.Any() ? freeBlocks.Max(b => b.Size) : 0;
        }

        /// <summary>
        /// 合并相邻的空闲内存块
        /// </summary>
        private void MergeAdjacentFreeBlocks()
        {
            // 按起始地址排序
            memoryBlocks = memoryBlocks.OrderBy(b => b.StartAddress).ToList();

            for (int i = 0; i < memoryBlocks.Count - 1; i++)
            {
                var currentBlock = memoryBlocks[i];
                var nextBlock = memoryBlocks[i + 1];

                // 如果当前块和下一个块都是空闲的，且地址连续
                if (!currentBlock.IsAllocated && !nextBlock.IsAllocated &&
                    currentBlock.StartAddress + currentBlock.Size == nextBlock.StartAddress)
                {
                    // 合并块
                    currentBlock.Size += nextBlock.Size;
                    memoryBlocks.RemoveAt(i + 1);
                    i--; // 重新检查当前位置
                }
            }
        }

        /// <summary>
        /// 获取内存使用统计信息
        /// </summary>
        public string GetMemoryStatistics()
        {
            var allocatedBlocks = memoryBlocks.Where(b => b.IsAllocated).ToList();
            var freeBlocks = memoryBlocks.Where(b => !b.IsAllocated).ToList();

            var stats = $"═══════════════════════════════════════════════════════\n";
            stats += $"                    内存统计信息\n";
            stats += $"═══════════════════════════════════════════════════════\n\n";
            
            stats += $"📊 总体信息:\n";
            stats += $"  • 总内存大小: {totalMemorySize} KB\n";
            stats += $"  • 已分配内存: {AllocatedMemory} KB ({(double)AllocatedMemory / totalMemorySize * 100:F1}%)\n";
            stats += $"  • 空闲内存: {FreeMemory} KB ({(double)FreeMemory / totalMemorySize * 100:F1}%)\n";
            stats += $"  • 已分配块数: {allocatedBlocks.Count}\n";
            stats += $"  • 空闲块数: {freeBlocks.Count}\n";
            stats += $"  • 最大连续空闲: {GetMaxContinuousFreeSize()} KB\n\n";

            stats += $"📦 内存块详情:\n";
            stats += $"───────────────────────────────────────────────────────\n";
            
            foreach (var block in memoryBlocks.OrderBy(b => b.StartAddress))
            {
                string status = block.IsAllocated ? "已分配" : "空闲";
                string processInfo = block.IsAllocated ? $" | 进程: {block.ProcessId}" : "";
                stats += $"  [{block.StartAddress,4} - {block.EndAddress,4}] {status,-6} | 大小: {block.Size,4} KB{processInfo}\n";
            }

            stats += $"═══════════════════════════════════════════════════════\n";

            return stats;
        }

        /// <summary>
        /// 重置内存管理器
        /// </summary>
        public void Reset()
        {
            memoryBlocks.Clear();
            memoryBlocks.Add(new MemoryBlock(0, totalMemorySize, false));
            nextProcessId = 1;
        }

        /// <summary>
        /// 获取所有已分配的进程ID
        /// </summary>
        public List<string> GetAllocatedProcessIds()
        {
            return memoryBlocks
                .Where(b => b.IsAllocated && !string.IsNullOrEmpty(b.ProcessId))
                .Select(b => b.ProcessId!)
                .Distinct()
                .OrderBy(id => id)
                .ToList();
        }
    }
}