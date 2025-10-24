using MyWpfApp.Core;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MyWpfApp.Core
{
    public sealed class DaemonProcess
    {
        private static readonly Lazy<DaemonProcess> instance = new(() => new DaemonProcess());
        public static DaemonProcess Instance => instance.Value;
        public static bool IsInitialized { get; private set; } = false;
        private readonly LogManagerModule logger;
        private readonly MessageBroker broker = new();
        private readonly OrderManagerModule orderManager = new();

        // 系统状态变量
        private int totalOrdersGenerated = 0;
        private int activeOrders = 0;
        private bool isRunning = false;

        private CancellationTokenSource? cts;

        private DaemonProcess()
        {
            logger = new LogManagerModule(broker);

            // 订阅 OrderManagerModule 的实时变化事件，保证每次变化都会被记录
            orderManager.OrderAdded += (s, e) =>
            {
                var o = e.Order;
                logger.Log($"[OrderAdded] 订单新增: {o.OrderID}-{o.Name} 状态:{o.Status} 优先级:{o.Priority} 大小:{o.Size} 重量:{o.Weight} 坐标:({o.x},{o.y})->({o.destinationx},{o.destinationy})",
                           LogType.Order);
            };

            orderManager.OrderUpdated += (s, e) =>
            {
                logger.Log($"[OrderUpdated] {e.Details}", LogType.Order);
            };

            orderManager.ResourcesAllocated += (s, e) =>
            {
                logger.Log($"[ResourcesAllocated] 订单 {e.OrderId} 分配资源 - 车辆:[{(e.CarIds == null ? "" : string.Join(",", e.CarIds))}] 工人:[{(e.WorkerIds == null ? "" : string.Join(",", e.WorkerIds))}] 详情:{e.Details}",
                           LogType.Resource);
            };

            orderManager.ResourcesReleased += (s, e) =>
            {
                logger.Log($"[ResourcesReleased] {e.Details}", LogType.Resource);
                // activeOrders 在释放资源时可能减少
                activeOrders = Math.Max(0, activeOrders - 1);
            };

            orderManager.CarStatusChanged += (s, e) =>
            {
                logger.Log($"[CarStatus] 车辆 {e.CarId} 状态变更: {e.OldStatus} → {e.NewStatus}", LogType.Resource);
            };

            orderManager.WorkerStatusChanged += (s, e) =>
            {
                logger.Log($"[WorkerStatus] 工人 {e.WorkerId} 状态变更: {(e.OldStatus ? "空闲" : "忙碌")} → {(e.NewStatus ? "空闲" : "忙碌")}", LogType.Resource);
            };

            orderManager.GoodWorkerStatusChanged += (s, e) =>
            {
                logger.Log($"[GoodWorkerStatus] 优质工人 {e.WorkerId} 状态变更: {(e.OldStatus ? "空闲" : "忙碌")} → {(e.NewStatus ? "空闲" : "忙碌")}", LogType.Resource);
            };
        }

        public MessageBroker Broker => broker;
        public OrderManagerModule OrderManager => orderManager;
        public bool IsRunning => isRunning;

        //获取类的实例
        public static DaemonProcess GetInstance()
        {
            return Instance;
        }

        private void InitializeSystem()
        {
            logger.Log("系统初始化开始...", LogType.Info);

            // 初始化车辆
            for (int i = 1; i <= 5; i++)
            {
                orderManager.AddCar(new Car { CarID = i, Status = CarStatus.Useful, BatteryLevel = 100, WorkStatus = 0 });
            }

            // 初始化工人
            for (int i = 2; i <= 6; i++)
            {
                orderManager.AddWorker(new Worker { WorkerID = i, WorkerStatus = true });
            }

            // 初始化优质工人
            for (int i = 1; i <= 2; i++)
            {
                orderManager.AddGoodWorker(new GoodWorker { GoodWorkerID = i, GoodWorkerStatus = true });
            }

            logger.Log("系统初始化完成 - 车辆:5 工人:5 优质工人:2", LogType.Info);
        }

        public void Start()
        {
            if (isRunning) return;
            if (!IsInitialized)
            {
                InitializeSystem();
                IsInitialized = true;
            }

            cts = new CancellationTokenSource();
            isRunning = true;
            Task.Run(() => Run(cts.Token));
            logger.Log("守护进程启动成功", LogType.Info);
        }

        public void Stop()
        {
            if (!isRunning) return;

            cts?.Cancel();
            cts = null;
            isRunning = false;
            logger.Log("守护进程已停止", LogType.Info);
        }

        private async Task Run(CancellationToken token)
        {
            int cycleCount = 0;

            while (!token.IsCancellationRequested)
            {
                try
                {
                    cycleCount++;

                    // 1. 系统状态监控
                    UpdateSystemStatus();

                    // 2. 订单生成（每5个周期生成一个订单）
                    if (cycleCount % 5 == 0)
                    {
                        GenerateNewOrder();
                    }

                    // 3. 资源状态监控
                    MonitorResourceStatus();

                    // 4. 订单状态更新（快照比对）
                    UpdateOrderStatus();

                    await Task.Delay(2000, token);
                }
                catch (Exception ex)
                {
                    logger.Log($"[异常] {ex.Message}", LogType.Error);
                }
            }
        }

        private void UpdateSystemStatus()
        {
            // 从 orderManager 的列表直接计算数量，保证信息实时准确
            var totalOrders = orderManager.GetAllOrders().Count;
            var activeOrdersCount = orderManager.GetAllOrders().Count(o =>
                o.AssignedCarId != -1 || o.AssignedWorkerId != -1 || o.AssignedGoodWorkerId != -1);

            var availableCars = orderManager.GetAvailableCars().Count;
            var availableWorkers = orderManager.GetAvailableWorkers().Count;
            var availableGoodWorkers = orderManager.GetAvailableGoodWorkers().Count;

            string status = $"[{DateTime.Now:HH:mm:ss}] 系统运行中 - 总订单:{totalOrders} 活跃订单:{activeOrdersCount} 可用车辆:{availableCars} 空闲工人:{availableWorkers} 优质工人:{availableGoodWorkers}";
            logger.Log(status, LogType.Status);
        }

        private void GenerateNewOrder()
        {
            var newOrder = orderManager.GenerateOrder();
            totalOrdersGenerated++;
            activeOrders++;

            logger.Log($"生成新订单: {newOrder.OrderID}-{newOrder.Name} - 优先级:{newOrder.Priority} 大小:{newOrder.Size} 重量:{newOrder.Weight} " +
                      $"位置:({newOrder.x},{newOrder.y})→({newOrder.destinationx},{newOrder.destinationy})",
                      LogType.Order);
        }

        private void MonitorResourceStatus()
        {
            var availableCars = orderManager.GetAvailableCars();
            var availableWorkers = orderManager.GetAvailableWorkers();
            var availableGoodWorkers = orderManager.GetAvailableGoodWorkers();

            // 直接从列表获取活跃订单数
            var activeOrdersCount = orderManager.GetAllOrders().Count(o =>
                o.AssignedCarId != -1 || o.AssignedWorkerId != -1 || o.AssignedGoodWorkerId != -1);

            // 每20秒周期记录一次详细资源状态
            if (DateTime.Now.Second % 20 == 0)
            {
                logger.Log($"资源统计 - 可用车辆:{availableCars.Count} 空闲工人:{availableWorkers.Count} 优质工人:{availableGoodWorkers.Count} 活跃订单:{activeOrdersCount}",
                          LogType.Resource);
            }
        }

        private readonly Dictionary<int, OrderSnapshot> lastOrderSnapshots = new();

        private void UpdateOrderStatus()
        {
            var allOrders = orderManager.GetAllOrders();
            foreach (var order in allOrders)
            {
                // 如果是第一次记录该订单，就加入快照
                if (!lastOrderSnapshots.ContainsKey(order.OrderID))
                {
                    lastOrderSnapshots[order.OrderID] = new OrderSnapshot(order);
                    continue;
                }

                var previous = lastOrderSnapshots[order.OrderID];
                var current = new OrderSnapshot(order);

                // 检查关键字段变化
                var changes = new List<string>();

                if (previous.Status != current.Status)
                    changes.Add($"状态: {previous.Status} → {current.Status}");
                if (Math.Abs(previous.Priority - current.Priority) > 0.0001)
                    changes.Add($"优先级: {previous.Priority} → {current.Priority}");
                if (previous.AssignedCarId != current.AssignedCarId)
                    changes.Add($"车辆: {previous.AssignedCarId} → {current.AssignedCarId}");
                if (previous.AssignedWorkerId != current.AssignedWorkerId)
                    changes.Add($"工人: {previous.AssignedWorkerId} → {current.AssignedWorkerId}");
                if (previous.AssignedGoodWorkerId != current.AssignedGoodWorkerId)
                    changes.Add($"优质工人：{previous.AssignedGoodWorkerId} → {current.AssignedGoodWorkerId}");

                // 如果有变化则记录日志
                if (changes.Count > 0)
                {
                    logger.Log(
                        $"订单 {order.OrderID} 信息变更: {string.Join("，", changes)}",
                        LogType.Order
                    );
                    lastOrderSnapshots[order.OrderID] = current;
                }
            }
        }


        // ============ 为其他模块预留的接口 ============

        public void LogOrderEvent(string eventType, int orderId, string details)
        {
            logger.Log($"[订单{orderId}] {eventType} - {details}", LogType.Order);
        }

        public void LogResourceAllocation(int orderId, List<int> carIds, List<int> workerIds)
        {
            logger.Log($"订单 {orderId} 分配资源 - 车辆:[{string.Join(",", carIds)}] 工人:[{string.Join(",", workerIds)}]",
                      LogType.Resource);
        }

        public void LogResourceRelease(int orderId)
        {
            logger.Log($"订单 {orderId} 释放占用资源", LogType.Resource);
            activeOrders = Math.Max(0, activeOrders - 1);
        }

        public void LogCarStatus(int carId, string oldStatus, string newStatus)
        {
            logger.Log($"车辆 {carId} 状态变更: {oldStatus} → {newStatus}", LogType.Resource);
        }

        public void LogWorkerStatus(int workerId, string oldStatus, string newStatus)
        {
            logger.Log($"工人 {workerId} 状态变更: {oldStatus} → {newStatus}", LogType.Resource);
        }

        public void LogSchedulingEvent(string algorithmName, string details)
        {
            logger.Log($"[调度算法-{algorithmName}] {details}", LogType.Algorithm);
        }

        public void LogMemoryEvent(string algorithmName, string operation, string details)
        {
            logger.Log($"[内存管理-{algorithmName}] {operation} - {details}", LogType.Algorithm);
        }

        public void LogDeadlockEvent(string algorithmName, string decision, string details)
        {
            logger.Log($"[死锁避免-{algorithmName}] {decision} - {details}", LogType.Algorithm);
        }

        public void LogDiskSchedulingEvent(string algorithm, double avgSeekLength, List<int> sequence)
        {
            logger.Log($"[磁盘调度-{algorithm}] 平均寻道长度:{avgSeekLength:F1} 调度顺序:[{string.Join("→", sequence)}]",
                      LogType.Algorithm);
        }

        public void LogSynchronizationEvent(string scenario, string processName, string action, string state)
        {
            logger.Log($"[进程同步-{scenario}] {processName} {action} - 当前状态:{state}", LogType.Algorithm);
        }

        public void LoadConfiguration(string configPath)
        {
            logger.Log($"加载配置文件: {configPath}", LogType.Info);
        }

        public SystemSnapshot GetSystemSnapshot()
        {
            var total = orderManager.GetAllOrders().Count;
            var active = orderManager.GetAllOrders().Count(o =>
                o.AssignedCarId != -1 || o.AssignedWorkerId != -1 || o.AssignedGoodWorkerId != -1);

            return new SystemSnapshot
            {
                TotalOrders = total,
                ActiveOrders = active,
                Timestamp = DateTime.Now,
                AvailableCars = orderManager.GetAvailableCars().Count,
                AvailableWorkers = orderManager.GetAvailableWorkers().Count,
                AvailableGoodWorkers = orderManager.GetAvailableGoodWorkers().Count
            };
        }

        public OrderStatistics GetOrderStatistics()
        {
            var orders = orderManager.GetOrdersByScene(OrderStatus.Scene1)
                .Concat(orderManager.GetOrdersByScene(OrderStatus.Scene2))
                .Concat(orderManager.GetOrdersByScene(OrderStatus.Scene3))
                .Concat(orderManager.GetOrdersByScene(OrderStatus.Scene4))
                .Concat(orderManager.GetOrdersByScene(OrderStatus.Scene5))
                .ToList();

            return new OrderStatistics
            {
                TotalCount = orders.Count,
                Scene1Count = orderManager.GetOrdersByScene(OrderStatus.Scene1).Count,
                Scene2Count = orderManager.GetOrdersByScene(OrderStatus.Scene2).Count,
                Scene3Count = orderManager.GetOrdersByScene(OrderStatus.Scene3).Count,
                Scene4Count = orderManager.GetOrdersByScene(OrderStatus.Scene4).Count,
                Scene5Count = orderManager.GetOrdersByScene(OrderStatus.Scene5).Count,
                AveragePriority = orders.Count > 0 ? orders.Average(o => o.Priority) : 0,
                AverageSize = orders.Count > 0 ? orders.Average(o => o.Size) : 0
            };
        }
    }

    public class SystemSnapshot
    {
        public int TotalOrders { get; set; }
        public int ActiveOrders { get; set; }
        public int AvailableCars { get; set; }
        public int AvailableWorkers { get; set; }
        public int AvailableGoodWorkers { get; set; }
        public DateTime Timestamp { get; set; }
    }

    public class OrderStatistics
    {
        public int TotalCount { get; set; }
        public int Scene1Count { get; set; }
        public int Scene2Count { get; set; }
        public int Scene3Count { get; set; }
        public int Scene4Count { get; set; }
        public int Scene5Count { get; set; }
        public double AveragePriority { get; set; }
        public double AverageSize { get; set; }
    }

    public class OrderSnapshot
    {
        public int OrderID { get; }
        public OrderStatus Status { get; }
        public double Priority { get; }
        public int AssignedCarId { get; }
        public int AssignedWorkerId { get; }
        public int AssignedGoodWorkerId { get; }

        public OrderSnapshot(Order order)
        {
            OrderID = order.OrderID;
            Status = order.Status;
            Priority = order.Priority;
            AssignedCarId = order.AssignedCarId;
            AssignedWorkerId = order.AssignedWorkerId;
            AssignedGoodWorkerId = order.AssignedGoodWorkerId;
        }
    }
}