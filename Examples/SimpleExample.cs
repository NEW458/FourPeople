using System;
using MyWpfApp.Algorithms;

namespace MyWpfApp.Examples
{
    /// <summary>
    /// 最简单的接口使用示例
    /// </summary>
    public class SimpleExample
    {
        /// <summary>
        /// 示例：最基本的使用方式
        /// </summary>
        public static void Example1_Basic()
        {
            Console.WriteLine("═══ 示例1：基本使用 ═══\n");

            // 1. 创建内存管理器（1024KB货架）
            var memoryManager = new MemoryManager(1024);
            
            // 2. 创建分配服务
            var service = new MemoryAllocationService(memoryManager);

            // 3. 接收包裹
            bool success = service.ReceivePackage(
                processName: "Chrome浏览器",
                memorySize: 256,
                allocatedProcessId: out string processId,
                message: out string message
            );

            Console.WriteLine($"接收包裹: {(success ? "?" : "?")}");
            Console.WriteLine($"进程ID: {processId}");
            Console.WriteLine($"消息: {message}\n");

            // 4. 释放包裹
            service.ReleasePackage(processId, out string releaseMsg);
            Console.WriteLine($"释放包裹: {releaseMsg}\n");
        }

        /// <summary>
        /// 示例：处理多个包裹
        /// </summary>
        public static void Example2_Multiple()
        {
            Console.WriteLine("═══ 示例2：多个包裹 ═══\n");

            var memoryManager = new MemoryManager(1024);
            var service = new MemoryAllocationService(memoryManager);

            // 接收多个包裹
            string[] apps = { "Chrome", "VSCode", "Spotify" };
            int[] sizes = { 256, 128, 96 };

            for (int i = 0; i < apps.Length; i++)
            {
                service.ReceivePackage(apps[i], sizes[i], out string pid, out _);
                Console.WriteLine($"? {apps[i]} ({sizes[i]}KB) → {pid}");
            }

            // 查看统计
            Console.WriteLine("\n" + service.GetStatistics());
        }

        /// <summary>
        /// 示例：带事件监听
        /// </summary>
        public static void Example3_WithEvents()
        {
            Console.WriteLine("═══ 示例3：事件监听 ═══\n");

            var memoryManager = new MemoryManager(512);
            var service = new MemoryAllocationService(memoryManager);

            // 订阅事件
            service.PackageStatusChanged += (sender, e) =>
            {
                string action = e.IsAllocated ? "入库" : "出库";
                Console.WriteLine($"?? [{DateTime.Now:HH:mm:ss}] {action}: {e.ProcessName}");
            };

            // 操作包裹
            service.ReceivePackage("包裹A", 100, out string p1, out _);
            service.ReceivePackage("包裹B", 200, out string p2, out _);
            service.ReleasePackage(p1, out _);
            
            Console.WriteLine();
        }

        /// <summary>
        /// 示例：切换算法
        /// </summary>
        public static void Example4_SwitchAlgorithm()
        {
            Console.WriteLine("═══ 示例4：切换算法 ═══\n");

            var memoryManager = new MemoryManager(1024);
            var service = new MemoryAllocationService(memoryManager);

            // 使用最佳适应
            service.CurrentAlgorithm = MemoryAllocationService.AllocationAlgorithm.BestFit;
            Console.WriteLine("使用算法: 最佳适应");
            service.ReceivePackage("应用A", 300, out _, out _);
            service.ReceivePackage("应用B", 200, out _, out _);

            // 切换到首次适应
            service.CurrentAlgorithm = MemoryAllocationService.AllocationAlgorithm.FirstFit;
            Console.WriteLine("\n切换算法: 首次适应");
            service.ReceivePackage("应用C", 100, out _, out _);
            
            Console.WriteLine();
        }

        /// <summary>
        /// 示例：错误处理
        /// </summary>
        public static void Example5_ErrorHandling()
        {
            Console.WriteLine("═══ 示例5：错误处理 ═══\n");

            var memoryManager = new MemoryManager(512);
            var service = new MemoryAllocationService(memoryManager);

            // 尝试分配过大的内存
            bool success = service.ReceivePackage(
                "超大应用", 
                1024,  // 大于总内存
                out string pid, 
                out string msg
            );

            if (!success)
            {
                Console.WriteLine($"? 分配失败");
                Console.WriteLine($"原因: {msg}");
            }

            // 尝试释放不存在的进程
            bool released = service.ReleasePackage("P999", out string releaseMsg);
            if (!released)
            {
                Console.WriteLine($"\n? 释放失败");
                Console.WriteLine($"原因: {releaseMsg}");
            }
            
            Console.WriteLine();
        }

        /// <summary>
        /// 运行所有示例
        /// </summary>
        public static void RunAllExamples()
        {
            Console.WriteLine("╔════════════════════════════════════════════╗");
            Console.WriteLine("║     内存分配服务 - 使用示例大全          ║");
            Console.WriteLine("╚════════════════════════════════════════════╝\n");

            Example1_Basic();
            Example2_Multiple();
            Example3_WithEvents();
            Example4_SwitchAlgorithm();
            Example5_ErrorHandling();

            Console.WriteLine("╔════════════════════════════════════════════╗");
            Console.WriteLine("║           所有示例运行完毕！               ║");
            Console.WriteLine("╚════════════════════════════════════════════╝");
        }
    }
}
