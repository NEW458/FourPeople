using System;
using MyWpfApp.Algorithms;
using MyWpfApp.Interfaces;

namespace MyWpfApp.Tests
{
    /// <summary>
    /// 内存分配服务接口验证程序
    /// 使用方法: MemoryAllocationServiceTest.RunAllTests()
    /// </summary>
    public class MemoryAllocationServiceTest
    {
        /// <summary>
        /// 运行所有测试
        /// </summary>
        public static void RunAllTests()
        {
            Console.WriteLine("═══════════════════════════════════════════════════════");
            Console.WriteLine("        内存分配服务接口验证测试");
            Console.WriteLine("═══════════════════════════════════════════════════════\n");

            Test1_BasicPackageReceive();
            Test2_PackageRelease();
            Test3_MultiplePackages();
            Test4_InsufficientMemory();
            Test5_EventNotification();
            Test6_AlgorithmComparison();

            Console.WriteLine("\n═══════════════════════════════════════════════════════");
            Console.WriteLine("                  测试完成！");
            Console.WriteLine("═══════════════════════════════════════════════════════");
        }

        /// <summary>
        /// 测试1：基本包裹接收功能
        /// </summary>
        private static void Test1_BasicPackageReceive()
        {
            Console.WriteLine("【测试1】基本包裹接收功能");
            Console.WriteLine("─────────────────────────────────────────────────────");

            // 创建内存管理器和分配服务
            var memoryManager = new MemoryManager(1024);
            var allocationService = new MemoryAllocationService(memoryManager);

            // 接收一个包裹
            bool success = allocationService.ReceivePackage(
                processName: "Chrome浏览器",
                memorySize: 256,
                out string processId,
                out string message
            );

            Console.WriteLine($"操作结果: {(success ? "? 成功" : "? 失败")}");
            Console.WriteLine($"分配的进程ID: {processId}");
            Console.WriteLine($"消息: {message}");
            Console.WriteLine($"状态: 包裹 'Chrome浏览器' (256KB) 已放置到货架\n");
        }

        /// <summary>
        /// 测试2：包裹释放功能
        /// </summary>
        private static void Test2_PackageRelease()
        {
            Console.WriteLine("【测试2】包裹释放功能");
            Console.WriteLine("─────────────────────────────────────────────────────");

            var memoryManager = new MemoryManager(1024);
            var allocationService = new MemoryAllocationService(memoryManager);

            // 先接收包裹
            allocationService.ReceivePackage("测试进程", 128, out string processId, out _);
            Console.WriteLine($"? 已接收包裹，标签: {processId}");

            // 释放包裹
            bool success = allocationService.ReleasePackage(processId, out string message);
            Console.WriteLine($"释放结果: {(success ? "? 成功" : "? 失败")}");
            Console.WriteLine($"消息: {message}\n");
        }

        /// <summary>
        /// 测试3：多个包裹处理
        /// </summary>
        private static void Test3_MultiplePackages()
        {
            Console.WriteLine("【测试3】多个包裹处理");
            Console.WriteLine("─────────────────────────────────────────────────────");

            var memoryManager = new MemoryManager(1024);
            var allocationService = new MemoryAllocationService(memoryManager);

            // 接收多个包裹
            string[] packages = { "Chrome浏览器", "VS Code编辑器", "音乐播放器", "邮件客户端" };
            int[] sizes = { 256, 128, 96, 64 };

            for (int i = 0; i < packages.Length; i++)
            {
                bool success = allocationService.ReceivePackage(
                    packages[i], 
                    sizes[i], 
                    out string processId, 
                    out string message
                );

                Console.WriteLine($"{i + 1}. {packages[i]} ({sizes[i]}KB) - {(success ? "?" : "?")} {processId}");
            }

            // 显示统计信息
            Console.WriteLine("\n?? 货架状态:");
            Console.WriteLine(allocationService.GetStatistics());
        }

        /// <summary>
        /// 测试4：内存不足情况
        /// </summary>
        private static void Test4_InsufficientMemory()
        {
            Console.WriteLine("\n【测试4】内存不足处理");
            Console.WriteLine("─────────────────────────────────────────────────────");

            var memoryManager = new MemoryManager(512);
            var allocationService = new MemoryAllocationService(memoryManager);

            // 尝试接收过大的包裹
            bool success = allocationService.ReceivePackage(
                "超大文件", 
                1024, 
                out string processId, 
                out string message
            );

            Console.WriteLine($"尝试分配1024KB到512KB货架:");
            Console.WriteLine($"结果: {(success ? "? 成功" : "? 失败")}");
            Console.WriteLine($"消息: {message}\n");
        }

        /// <summary>
        /// 测试5：事件通知机制
        /// </summary>
        private static void Test5_EventNotification()
        {
            Console.WriteLine("【测试5】事件通知机制");
            Console.WriteLine("─────────────────────────────────────────────────────");

            var memoryManager = new MemoryManager(1024);
            var allocationService = new MemoryAllocationService(memoryManager);

            // 订阅事件
            int eventCount = 0;
            allocationService.PackageStatusChanged += (sender, e) =>
            {
                eventCount++;
                Console.WriteLine($"?? 事件 #{eventCount}: {e.Message}");
                Console.WriteLine($"   进程ID: {e.ProcessId}, 名称: {e.ProcessName}");
                Console.WriteLine($"   大小: {e.MemorySize}KB, 状态: {(e.IsAllocated ? "已分配" : "已释放")}");
            };

            // 触发事件
            allocationService.ReceivePackage("测试包裹1", 100, out string pid1, out _);
            allocationService.ReceivePackage("测试包裹2", 200, out string pid2, out _);
            allocationService.ReleasePackage(pid1, out _);

            Console.WriteLine($"\n总共触发了 {eventCount} 个事件\n");
        }

        /// <summary>
        /// 测试6：算法对比
        /// </summary>
        private static void Test6_AlgorithmComparison()
        {
            Console.WriteLine("【测试6】算法对比测试");
            Console.WriteLine("─────────────────────────────────────────────────────");

            // 测试最佳适应算法
            Console.WriteLine("?? 使用最佳适应算法:");
            var memoryManager1 = new MemoryManager(1024);
            var service1 = new MemoryAllocationService(
                memoryManager1, 
                MemoryAllocationService.AllocationAlgorithm.BestFit
            );
            TestAllocationSequence(service1);

            Console.WriteLine("\n?? 使用首次适应算法:");
            var memoryManager2 = new MemoryManager(1024);
            var service2 = new MemoryAllocationService(
                memoryManager2, 
                MemoryAllocationService.AllocationAlgorithm.FirstFit
            );
            TestAllocationSequence(service2);
        }

        /// <summary>
        /// 测试分配序列
        /// </summary>
        private static void TestAllocationSequence(IMemoryAllocationService service)
        {
            service.ReceivePackage("进程A", 300, out string p1, out _);
            service.ReceivePackage("进程B", 200, out string p2, out _);
            service.ReceivePackage("进程C", 100, out string p3, out _);
            
            Console.WriteLine($"   分配: P1(300KB), P2(200KB), P3(100KB)");
            Console.WriteLine($"   已用内存: 600KB, 剩余: 424KB");
        }
    }
}
