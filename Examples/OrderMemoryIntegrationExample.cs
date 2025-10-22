using System;
using System.Linq;
using DaemonDemo.Core;
using MyWpfApp.Algorithms;
using MyWpfApp.Services;

namespace MyWpfApp.Examples
{
    /// <summary>
    /// 订单-内存集成系统示例
    /// 演示如何将订单管理系统与内存分配系统集成使用
    /// </summary>
    public class OrderMemoryIntegrationExample
    {
        public static void RunExample()
        {
            Console.WriteLine("========================================");
            Console.WriteLine("订单-内存集成系统示例");
            Console.WriteLine("========================================\n");

            // 步骤1: 初始化系统
            Console.WriteLine("[i] 步骤1: 初始化系统组件");
            Console.WriteLine("----------------------------------------");
            
            var memoryManager = new MemoryManager(1024);
            var allocationService = new MemoryAllocationService(memoryManager);
            var orderManager = new OrderManagerModule();
            var integrationService = new OrderMemoryIntegrationService(orderManager, allocationService);
            
            Console.WriteLine("[+] 内存管理器初始化完成 (1024 KB)");
            Console.WriteLine("[+] 订单管理器初始化完成");
            Console.WriteLine("[+] 集成服务初始化完成\n");

            // 步骤2: 生成订单
            Console.WriteLine("[i] 步骤2: 生成测试订单");
            Console.WriteLine("----------------------------------------");
            
            for (int i = 0; i < 5; i++)
            {
                var order = orderManager.GenerateOrder();
                // 将订单转为 Scene2 状态（模拟其他模块的操作）
                orderManager.UpdateOrderStatus(order.OrderID, OrderStatus.Scene2);
                Console.WriteLine($"  [*] {order.Name}: Size={order.Size}KB, Priority={order.Priority}, Status={order.Status}");
            }
            Console.WriteLine();

            // 步骤3: 为Scene2订单收货（分配内存）
            Console.WriteLine("[i] 步骤3: 为 Scene2 订单收货（分配内存）");
            Console.WriteLine("----------------------------------------");
            
            var allocationResult = integrationService.ProcessScene2OrdersAllocation();
            Console.WriteLine(allocationResult.summary);
            Console.WriteLine();

            // 步骤4: 查看当前状态
            Console.WriteLine("[i] 步骤4: 查看系统状态");
            Console.WriteLine("----------------------------------------");
            Console.WriteLine(integrationService.GetIntegrationStatistics());
            Console.WriteLine();

            // 步骤5: 发货（释放内存）
            Console.WriteLine("[i] 步骤5: 为已收货订单发货（释放内存）");
            Console.WriteLine("----------------------------------------");
            
            var releaseResult = integrationService.ProcessScene2OrdersRelease();
            Console.WriteLine(releaseResult.summary);
            Console.WriteLine();

            // 步骤6: 最终状态
            Console.WriteLine("[i] 步骤6: 查看最终状态");
            Console.WriteLine("----------------------------------------");
            Console.WriteLine(integrationService.GetIntegrationStatistics());
            Console.WriteLine();

            Console.WriteLine("========================================");
            Console.WriteLine("[+] 示例执行完成");
            Console.WriteLine("========================================\n");
        }

        /// <summary>
        /// 高级示例 - 展示按优先级处理
        /// </summary>
        public static void RunAdvancedExample()
        {
            Console.WriteLine("========================================");
            Console.WriteLine("高级示例: 按优先级处理");
            Console.WriteLine("========================================\n");

            var memoryManager = new MemoryManager(512); // 较小的内存，模拟资源紧张
            var allocationService = new MemoryAllocationService(memoryManager);
            var orderManager = new OrderManagerModule();
            var integrationService = new OrderMemoryIntegrationService(orderManager, allocationService);

            Console.WriteLine("[i] 初始化完成 (内存: 512 KB - 模拟资源紧张)\n");

            // 生成不同优先级的订单
            Console.WriteLine("[*] 生成订单（包含不同优先级）:");
            Console.WriteLine("----------------------------------------");
            
            for (int i = 0; i < 8; i++)
            {
                var order = orderManager.GenerateOrder();
                // 转为 Scene2
                orderManager.UpdateOrderStatus(order.OrderID, OrderStatus.Scene2);
                Console.WriteLine($"  {order.Name}: Size={order.Size}KB, Priority={order.Priority}");
            }
            Console.WriteLine();

            // 按优先级自动分配内存
            Console.WriteLine("[~] 按优先级自动分配内存:");
            Console.WriteLine("----------------------------------------");
            
            var result = integrationService.ProcessScene2OrdersAllocation();
            Console.WriteLine(result.summary);
            Console.WriteLine();

            // 显示哪些成功/失败
            Console.WriteLine("[i] 处理结果:");
            Console.WriteLine("----------------------------------------");
            Console.WriteLine($"  [+] 成功收货: {result.successCount} 个订单");
            Console.WriteLine($"  [X] 收货失败: {result.failCount} 个（内存不足）");
            Console.WriteLine();

            Console.WriteLine(integrationService.GetIntegrationStatistics());
            
            Console.WriteLine("\n========================================");
            Console.WriteLine("[+] 高级示例完成");
            Console.WriteLine("========================================\n");
        }

        /// <summary>
        /// 完整生命周期示例
        /// </summary>
        public static void RunFullLifecycleExample()
        {
            Console.WriteLine("========================================");
            Console.WriteLine("完整生命周期示例");
            Console.WriteLine("========================================\n");

            var memoryManager = new MemoryManager(1024);
            var allocationService = new MemoryAllocationService(memoryManager);
            var orderManager = new OrderManagerModule();
            var integrationService = new OrderMemoryIntegrationService(orderManager, allocationService);

            // 阶段1: 生成订单
            Console.WriteLine("[i] 阶段1: 生成订单");
            for (int i = 0; i < 6; i++)
            {
                var order = orderManager.GenerateOrder();
                // 模拟其他模块将订单转为 Scene2
                orderManager.UpdateOrderStatus(order.OrderID, OrderStatus.Scene2);
            }
            Console.WriteLine($"  [+] 生成 6 个订单（Scene2 状态）\n");

            // 阶段2: 收货（分配内存）
            Console.WriteLine("[i] 阶段2: 为订单收货（分配内存）");
            var allocationResult = integrationService.ProcessScene2OrdersAllocation();
            Console.WriteLine($"  [+] 成功收货: {allocationResult.successCount} 个\n");

            // 阶段3: 发货一部分订单
            Console.WriteLine("[i] 阶段3: 发货部分订单（释放内存）");
            var releaseResult1 = integrationService.ProcessScene2OrdersRelease();
            Console.WriteLine($"  [+] 成功发货: {releaseResult1.successCount} 个\n");

            // 阶段4: 查看中间状态
            Console.WriteLine("[i] 阶段4: 查看当前状态");
            Console.WriteLine("----------------------------------------");
            Console.WriteLine(integrationService.GetIntegrationStatistics());
            Console.WriteLine();

            Console.WriteLine("\n========================================");
            Console.WriteLine("[+] 完整生命周期示例完成");
            Console.WriteLine("========================================\n");
        }

        /// <summary>
        /// 运行所有示例
        /// </summary>
        public static void RunAllExamples()
        {
            Console.WriteLine("\n\n");
            Console.WriteLine("==========================================");
            Console.WriteLine("  订单-内存集成系统 - 示例合集");
            Console.WriteLine("==========================================");
            Console.WriteLine("\n");

            try
            {
                // 示例1: 基础示例
                RunExample();
                
                Console.WriteLine("\n" + new string('-', 80) + "\n");
                System.Threading.Thread.Sleep(1000);

                // 示例2: 高级示例
                RunAdvancedExample();
                
                Console.WriteLine("\n" + new string('-', 80) + "\n");
                System.Threading.Thread.Sleep(1000);

                // 示例3: 完整生命周期
                RunFullLifecycleExample();

                Console.WriteLine("\n\n");
                Console.WriteLine("==========================================");
                Console.WriteLine("  [+] 所有示例执行完成");
                Console.WriteLine("==========================================");
                Console.WriteLine("\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[X] 示例执行出错: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
            }
        }
    }
}
