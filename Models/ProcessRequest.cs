using System;

namespace MyWpfApp.Models
{
    /// <summary>
    /// 进程请求模型，表示守护进程提交的内存分配请求
    /// </summary>
    public class ProcessRequest
    {
        /// <summary>
        /// 请求的唯一标识符
        /// </summary>
        public string RequestId { get; set; } = string.Empty;

        /// <summary>
        /// 进程名称
        /// </summary>
        public string ProcessName { get; set; } = string.Empty;

        /// <summary>
        /// 请求的内存大小（KB）
        /// </summary>
        public int RequestedMemorySize { get; set; }

        /// <summary>
        /// 进程优先级（可选）
        /// </summary>
        public int Priority { get; set; }

        /// <summary>
        /// 预期运行时间（秒），用于自动释放（可选）
        /// </summary>
        public int? EstimatedRunTime { get; set; }

        /// <summary>
        /// 请求到达时间
        /// </summary>
        public DateTime ArrivalTime { get; set; }

        /// <summary>
        /// 请求状态
        /// </summary>
        public ProcessRequestStatus Status { get; set; }

        /// <summary>
        /// 分配的进程ID（分配成功后填充）
        /// </summary>
        public string? AllocatedProcessId { get; set; }

        /// <summary>
        /// 实际分配时间（分配成功后填充）
        /// </summary>
        public DateTime? AllocationTime { get; set; }

        /// <summary>
        /// 错误消息（分配失败时填充）
        /// </summary>
        public string? ErrorMessage { get; set; }

        public ProcessRequest()
        {
            RequestId = Guid.NewGuid().ToString("N").Substring(0, 8);
            ArrivalTime = DateTime.Now;
            Status = ProcessRequestStatus.Pending;
        }

        public ProcessRequest(string processName, int requestedMemorySize, int priority = 0)
            : this()
        {
            ProcessName = processName;
            RequestedMemorySize = requestedMemorySize;
            Priority = priority;
        }

        public override string ToString()
        {
            return $"[{RequestId}] {ProcessName} - {RequestedMemorySize}KB (优先级: {Priority})";
        }
    }

    /// <summary>
    /// 进程请求状态枚举
    /// </summary>
    public enum ProcessRequestStatus
    {
        /// <summary>
        /// 等待处理
        /// </summary>
        Pending,

        /// <summary>
        /// 分配成功
        /// </summary>
        Allocated,

        /// <summary>
        /// 分配失败
        /// </summary>
        Failed,

        /// <summary>
        /// 已完成并释放
        /// </summary>
        Released
    }
}
