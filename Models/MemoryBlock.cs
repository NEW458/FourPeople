using System;

namespace MyWpfApp.Models
{
    /// <summary>
    /// 内存块类，用于内存管理算法
    /// </summary>
    public class MemoryBlock
    {
        public int StartAddress { get; set; }
        public int Size { get; set; }
        public bool IsAllocated { get; set; }
        public string? ProcessId { get; set; }
        public DateTime AllocationTime { get; set; }

        public int EndAddress => StartAddress + Size - 1;

        public MemoryBlock(int startAddress, int size, bool isAllocated = false, string? processId = null)
        {
            StartAddress = startAddress;
            Size = size;
            IsAllocated = isAllocated;
            ProcessId = processId;
            AllocationTime = DateTime.Now;
        }

        public override string ToString()
        {
            return IsAllocated 
                ? $"[{StartAddress}-{EndAddress}] 已分配给 {ProcessId} (大小: {Size})"
                : $"[{StartAddress}-{EndAddress}] 空闲 (大小: {Size})";
        }
    }
}