using System;
using System.Collections.Generic;
using System.Linq;
using MyWpfApp.Core;
using MyWpfApp.Algorithms;
using MyWpfApp.Interfaces;

namespace MyWpfApp.Services
{
    /// <summary>
    /// 订单-内存集成服务
    /// 负责将订单系统与内存分配系统连接起来
    /// 
    /// 核心职责：
    /// 1. 收货（分配内存）：只接受 Scene2 状态的订单，分配内存但不改变订单状态
    /// 2. 发货（释放内存）：释放 Scene2 订单的内存，并将状态改为 Scene3
    /// 
    /// 注意：本服务只负责内存分配，不涉及车辆和工人的分配
    /// </summary>
    public class OrderMemoryIntegrationService
    {
        private readonly OrderManagerModule orderManager;
        private readonly IMemoryAllocationService memoryAllocationService;

        // 存储订单ID到内存进程ID的映射
        private readonly Dictionary<int, string> orderToMemoryMap = new();

        // 存储内存进程ID到订单ID的反向映射
        private readonly Dictionary<string, int> memoryToOrderMap = new();

        public OrderMemoryIntegrationService(
            OrderManagerModule orderManager,
            IMemoryAllocationService memoryAllocationService)
        {
            this.orderManager = orderManager ?? throw new ArgumentNullException(nameof(orderManager));
            this.memoryAllocationService = memoryAllocationService ?? throw new ArgumentNullException(nameof(memoryAllocationService));
        }

        /// <summary>
        /// 为订单分配内存资源（收货）
        /// 只接受 Scene2 状态的订单，不改变订单状态
        /// </summary>
        public bool AllocateMemoryForOrder(Order order, out string message)
        {
            if (order == null)
            {
                message = "[X] 订单对象为空";
                return false;
            }

            // 检查订单状态：必须是 Scene2
            if (order.Status != OrderStatus.Scene2)
            {
                message = $"[!] 订单 {order.OrderID} 状态不是 Scene2（当前: {order.Status}）\n" +
                         $"[i] 内存管理模块只接受 Scene2 状态的订单";
                return false;
            }

            // 检查订单是否已经分配了内存
            if (orderToMemoryMap.ContainsKey(order.OrderID))
            {
                message = $"[!] 订单 {order.OrderID} 已经分配了内存资源";
                return false;
            }

            // 使用订单的Size作为内存大小需求
            string packageName = $"{order.Name} [订单#{order.OrderID}]";
            bool success = memoryAllocationService.ReceivePackage(
                packageName,
                order.Size,
                out string processId,
                out string allocationMessage
            );

            if (success)
            {
                // 建立映射关系
                orderToMemoryMap[order.OrderID] = processId;
                memoryToOrderMap[processId] = order.OrderID;

                // 将内存进程ID添加到订单的已分配资源列表
                // 注意：由于新的 AllocateResources 需要车辆ID、工人ID、优质工人ID
                // 内存管理模块不涉及这些资源，所以我们手动添加到 AllocatedResources 列表
                int memoryResourceId = int.Parse(processId.Replace("P", ""));
                if (!order.AllocatedResources.Contains(memoryResourceId))
                {
                    order.AllocatedResources.Add(memoryResourceId);
                }

                // 不改变订单状态，保持 Scene2
                message = $"[+] {allocationMessage}\n" +
                         $"[*] 订单 {order.OrderID} 成功分配内存: {processId}\n" +
                         $"[i] 订单状态保持为 Scene2";
                return true;
            }
            else
            {
                message = $"[X] 订单 {order.OrderID} 内存分配失败: {allocationMessage}";
                return false;
            }
        }

        /// <summary>
        /// 释放订单占用的内存资源（发货）
        /// 释放 Scene2 订单的内存，并将状态改为 Scene3
        /// </summary>
        public bool ReleaseMemoryForOrder(int orderID, out string message)
        {
            // 检查映射关系
            if (!orderToMemoryMap.TryGetValue(orderID, out string? processId))
            {
                message = $"[!] 订单 {orderID} 没有分配内存资源";
                return false;
            }

            // 获取订单对象检查状态
            var order = orderManager.GetOrdersByScene(OrderStatus.Scene2)
                .FirstOrDefault(o => o.OrderID == orderID);

            if (order == null)
            {
                message = $"[!] 订单 {orderID} 不在 Scene2 状态，无法释放";
                return false;
            }

            // 释放内存
            bool success = memoryAllocationService.ReleasePackage(processId, out string releaseMessage);

            if (success)
            {
                // 移除映射关系
                orderToMemoryMap.Remove(orderID);
                memoryToOrderMap.Remove(processId);

                // 从订单的已分配资源列表中移除内存资源ID
                int memoryResourceId = int.Parse(processId.Replace("P", ""));
                order.AllocatedResources.Remove(memoryResourceId);

                // 注意：不调用 orderManager.ReleaseResources(orderID)
                // 因为该方法会释放车辆和工人资源，而内存模块不应该影响这些资源

                // 更新订单状态：Scene2 → Scene3
                orderManager.UpdateOrderStatus(orderID, OrderStatus.Scene3);

                message = $"[+] {releaseMessage}\n" +
                         $"[*] 订单 {orderID} 已释放内存资源\n" +
                         $"[>] 订单状态已更新: Scene2 → Scene3";
                return true;
            }
            else
            {
                message = $"[X] 订单 {orderID} 内存释放失败: {releaseMessage}";
                return false;
            }
        }

        /// <summary>
        /// 批量为订单分配内存（收货）
        /// 只处理 Scene2 状态的订单
        /// </summary>
        public (int successCount, int failCount, List<string> messages, string summary) AllocateMemoryForOrders(List<Order> orders)
        {
            int successCount = 0;
            int failCount = 0;
            var messages = new List<string>();

            foreach (var order in orders)
            {
                if (AllocateMemoryForOrder(order, out string msg))
                {
                    successCount++;
                    messages.Add($"[+] 订单 {order.OrderID}: 收货成功");
                }
                else
                {
                    failCount++;
                    messages.Add($"[X] 订单 {order.OrderID}: {msg}");
                }
            }

            string summary = "========== ?? 收货处理结果 ==========\n" +
                           $"[+] 成功收货: {successCount} 个订单\n" +
                           $"[X] 收货失败: {failCount} 个订单\n" +
                           "------------------------------\n" +
                           "[*] 详细信息:\n" +
                           string.Join("\n", messages) +
                           "\n" +
                           "[i] 注意: 订单状态保持为 Scene2\n" +
                           "==============================";

            return (successCount, failCount, messages, summary);
        }

        /// <summary>
        /// 自动处理Scene2的订单（收货：自动分配内存）
        /// 只为 Scene2 状态且未分配内存的订单分配内存，不改变订单状态
        /// </summary>
        public (int successCount, int failCount, string summary) ProcessScene2OrdersAllocation()
        {
            var scene2Orders = orderManager.GetOrdersByScene(OrderStatus.Scene2)
                .Where(o => !orderToMemoryMap.ContainsKey(o.OrderID)) // 只处理未分配内存的
                .OrderByDescending(o => o.Priority) // 按优先级排序
                .ToList();

            if (scene2Orders.Count == 0)
            {
                return (0, 0, "[i] 当前没有待分配内存的 Scene2 订单");
            }

            var result = AllocateMemoryForOrders(scene2Orders);
            return (result.successCount, result.failCount, result.summary);
        }

        /// <summary>
        /// 自动处理Scene2订单（发货：自动释放内存）
        /// 释放已分配内存的 Scene2 订单，并更新状态为 Scene3
        /// </summary>
        public (int successCount, int failCount, string summary) ProcessScene2OrdersRelease()
        {
            // 只处理已分配内存的 Scene2 订单
            var scene2OrdersWithMemory = orderManager.GetOrdersByScene(OrderStatus.Scene2)
                .Where(o => orderToMemoryMap.ContainsKey(o.OrderID))
                .ToList();

            if (scene2OrdersWithMemory.Count == 0)
            {
                return (0, 0, "[i] 当前没有已分配内存的 Scene2 订单需要释放");
            }

            int successCount = 0;
            int failCount = 0;
            var messages = new List<string>();

            foreach (var order in scene2OrdersWithMemory)
            {
                if (ReleaseMemoryForOrder(order.OrderID, out string msg))
                {
                    successCount++;
                    messages.Add($"[+] 订单 {order.OrderID}: 释放成功 → Scene3");
                }
                else
                {
                    failCount++;
                    messages.Add($"[X] 订单 {order.OrderID}: {msg}");
                }
            }

            string summary = "========== ?? 发货处理结果 ==========\n" +
                           $"[+] 成功发货: {successCount} 个订单\n" +
                           $"[X] 发货失败: {failCount} 个订单\n" +
                           "------------------------------\n" +
                           "[*] 详细信息:\n" +
                           string.Join("\n", messages) +
                           "\n" +
                           "[>] 订单状态已更新: Scene2 → Scene3\n" +
                           "==============================";

            return (successCount, failCount, summary);
        }

        /// <summary>
        /// 获取订单的内存分配状态
        /// </summary>
        public string GetOrderMemoryStatus(int orderID)
        {
            if (orderToMemoryMap.TryGetValue(orderID, out string? processId))
            {
                return $"[+] 订单 {orderID} 已分配内存: {processId}";
            }
            else
            {
                return $"[!] 订单 {orderID} 未分配内存";
            }
        }

        /// <summary>
        /// 获取内存进程对应的订单
        /// </summary>
        public int? GetOrderIdByProcessId(string processId)
        {
            if (memoryToOrderMap.TryGetValue(processId, out int orderId))
            {
                return orderId;
            }
            return null;
        }

        /// <summary>
        /// 获取所有已分配内存的订单（Scene2状态）
        /// </summary>
        public List<(Order order, string processId)> GetOrdersWithMemory()
        {
            var result = new List<(Order, string)>();

            foreach (var kvp in orderToMemoryMap)
            {
                var order = orderManager.GetOrdersByScene(OrderStatus.Scene2)
                    .FirstOrDefault(o => o.OrderID == kvp.Key);

                if (order != null)
                {
                    result.Add((order, kvp.Value));
                }
            }

            return result;
        }

        /// <summary>
        /// 获取所有未分配内存的订单（Scene2状态）
        /// </summary>
        public List<Order> GetUnallocatedScene2Orders()
        {
            var scene2Orders = orderManager.GetOrdersByScene(OrderStatus.Scene2);
            return scene2Orders
                .Where(o => !orderToMemoryMap.ContainsKey(o.OrderID))
                .OrderByDescending(o => o.Priority) // 按优先级排序
                .ToList();
        }

        /// <summary>
        /// 检查订单是否已分配内存
        /// </summary>
        public bool IsOrderAllocated(int orderID)
        {
            return orderToMemoryMap.ContainsKey(orderID);
        }

        /// <summary>
        /// 获取统计信息
        /// </summary>
        public string GetIntegrationStatistics()
        {
            var scene2Orders = orderManager.GetOrdersByScene(OrderStatus.Scene2);
            var scene2WithMemory = scene2Orders.Where(o => orderToMemoryMap.ContainsKey(o.OrderID)).ToList();
            var scene2WithoutMemory = scene2Orders.Where(o => !orderToMemoryMap.ContainsKey(o.OrderID)).ToList();
            var scene3Orders = orderManager.GetOrdersByScene(OrderStatus.Scene3);

            return "========== 订单-内存集成统计 ==========\n" +
                   $"[*] Scene2 (待收货/未分配内存): {scene2WithoutMemory.Count} 个\n" +
                   $"[+] Scene2 (已收货/已分配内存): {scene2WithMemory.Count} 个\n" +
                   $"[>] Scene3 (已发货/已释放): {scene3Orders.Count} 个\n" +
                   $"[~] 活跃内存映射: {orderToMemoryMap.Count}\n" +
                   "==========================================\n" +
                   $"{memoryAllocationService.GetStatistics()}";
        }
    }
}
