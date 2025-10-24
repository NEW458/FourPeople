using System;
using System.Collections.Generic;
using System.Linq;

namespace MyWpfApp.Core
{
    // ===================================
    // 订单状态枚举：Scene1~Scene5 对应不同场景
    // ===================================
    public enum OrderStatus
    {
        Scene1, Scene2, Scene3, Scene4, Scene5
    }

    // ===================================
    // 场景一下的订单状态枚举：Scene1~Scene5 对应不同场景
    // ===================================
    public enum Scene1OrderStatus
    {
        Created,
        inProgress,
        completed
    }

    // ===================================
    // 车辆状态枚举
    // ===================================
    public enum CarStatus
    {
        Useful,       // 可用
        Working,      // 正在配送
        AtCharging,   // 正在充电
        Waiting       // 等待充电
    }

    // ===================================
    // 订单类
    // ===================================
    public class Order
    {
        public int OrderID { get; set; }                     // 唯一订单ID
        public string Name { get; set; } = string.Empty;     // 订单名称或任务描述
        public int Priority { get; set; }                    // 优先级，数值越大优先处理
        public int x { get; set; }                           // x坐标（可用于地图显示）
        public int y { get; set; }                           // y坐标（可用于地图显示）
        public int destinationx { get; set; }                //目标坐标
        public int destinationy { get; set; }
        public int AssignedCarId { get; set; } = -1;     // 当前分配的车辆ID，-1表示未分配
        public int AssignedWorkerId { get; set; } = -1;  // 当前分配的工人ID，-1表示未分配
        public int AssignedGoodWorkerId { get; set; } = -1;  // 当前分配的优质工人ID，-1表示未分配
        public int Size { get; set; }                        // 占用资源量或货物大小
        public int Weight { get; set; }                       //重量
        public OrderStatus Status { get; set; }              // 当前订单所处的场景状态

        public Scene1OrderStatus Scene1Status { get; set; }  // 场景1订单状态
        public List<int> AllocatedResources { get; set; } = new(); // 已分配资源ID列表（车辆、工人）
        public DateTime CreatedTime { get; set; } = DateTime.Now;  // 创建时间

        public override string ToString() => $"{OrderID}-{Name} ({Status})";
    }

    // ===================================
    // 车辆类
    // ===================================
    public class Car
    {
        public int CarID { get; set; } // 车辆ID，从1开始
        public CarStatus Status { get; set; } // 当前车辆状态
        public int WorkStatus { get; set; }   // 可用于路线进度或派送状态
        public int BatteryLevel { get; set; } // 电池电量百分比（0-100）
    }

    // ===================================
    // 工人类
    // ===================================
    public class Worker
    {
        public int WorkerID { get; set; }     // 工人ID，从2开始
        public bool WorkerStatus { get; set; } // true=空闲, false=忙碌
    }

    public class GoodWorker
    {
        public int GoodWorkerID { get; set; }
        public bool GoodWorkerStatus { get; set; }
    }

    // ========== 事件参数定义（用于 OrderManagerModule 事件） ==========
    public class OrderEventArgs : EventArgs
    {
        public Order? Order { get; set; }
        public string Details { get; set; } = string.Empty;
    }

    public class ResourceAllocationEventArgs : EventArgs
    {
        public int OrderId { get; set; }
        public List<int>? CarIds { get; set; }
        public List<int>? WorkerIds { get; set; }
        public List<int>? GoodWorkerIds { get; set; }
        public string Details { get; set; } = string.Empty;
    }

    public class CarStatusChangedEventArgs : EventArgs
    {
        public int CarId { get; set; }
        public CarStatus OldStatus { get; set; }
        public CarStatus NewStatus { get; set; }
    }

    public class WorkerStatusChangedEventArgs : EventArgs
    {
        public int WorkerId { get; set; }
        public bool OldStatus { get; set; }
        public bool NewStatus { get; set; }
    }

    // ===================================
    // 订单管理模块：管理订单、车辆和工人（保留在同一文件）
    // - 新增事件：保证每次变更都会触发，便于日志记录
    // ===================================
    public class OrderManagerModule
    {
        private readonly List<Order> orders = new();   // 存储所有订单
        private readonly List<Car> cars = new();       // 存储所有车辆
        private readonly List<Worker> workers = new(); // 存储所有工人
        private readonly List<GoodWorker> goodworkers = new(); // 存储所有优质工人
        private readonly Random rand = new();          // 随机数生成器
        private int orderCounter = 0;                  // 订单ID计数器

        // ========== 事件: 保证每次变更都能被订阅并记录 ==========
        public event EventHandler<OrderEventArgs>? OrderAdded;
        public event EventHandler<OrderEventArgs>? OrderUpdated;
        public event EventHandler<ResourceAllocationEventArgs>? ResourcesAllocated;
        public event EventHandler<OrderEventArgs>? ResourcesReleased;
        public event EventHandler<CarStatusChangedEventArgs>? CarStatusChanged;
        public event EventHandler<WorkerStatusChangedEventArgs>? WorkerStatusChanged;
        public event EventHandler<WorkerStatusChangedEventArgs>? GoodWorkerStatusChanged;

        // ======================
        // 订单相关接口
        // ======================

        /// <summary>
        /// 添加订单到系统
        /// </summary>
        public void AddOrder(Order order)
        {
            orders.Add(order);
            OrderAdded?.Invoke(this, new OrderEventArgs
            {
                Order = order,
                Details = $"添加订单 {order.OrderID} 名称:{order.Name} 优先级:{order.Priority} 大小:{order.Size} 重量:{order.Weight}"
            });
        }

        /// <summary>
        /// 根据场景获取订单列表
        /// </summary>
        public List<Order> GetOrdersByScene(OrderStatus scene) =>
            orders.Where(o => o.Status == scene).ToList();

        /// <summary>
        /// 查询指定订单的状态
        /// </summary>
        public OrderStatus GetOrderStatus(int orderID) =>
            orders.First(o => o.OrderID == orderID).Status;

        /// <summary>
        /// 更新指定订单状态
        /// </summary>
        public void UpdateOrderStatus(int orderID, OrderStatus status)
        {
            var order = orders.FirstOrDefault(o => o.OrderID == orderID);
            if (order == null) return;

            var oldStatus = order.Status;
            if (oldStatus == status) return;

            order.Status = status;

            OrderUpdated?.Invoke(this, new OrderEventArgs
            {
                Order = order,
                Details = $"订单 {orderID} 状态: {oldStatus} → {status}"
            });
        }

        /// <summary>
        /// 给指定订单分配资源（车辆或工人ID）
        /// </summary>
        public void AllocateResources(int orderID, int Carid, int Workerid, int GoodWorkerid)
        {
            var order = orders.FirstOrDefault(o => o.OrderID == orderID);
            if (order == null) return;

            var prevAllocated = new List<int>(order.AllocatedResources);

            var carList = new List<int>();
            var workerList = new List<int>();
            var goodWorkerList = new List<int>();

            if (Carid != -1)
            {
                order.AssignedCarId = Carid;
                carList.Add(Carid);
            }
            if (Workerid != -1)
            {
                order.AssignedWorkerId = Workerid;
                workerList.Add(Workerid);
            }
            if (GoodWorkerid != -1)
            {
                order.AssignedGoodWorkerId = GoodWorkerid;
                goodWorkerList.Add(GoodWorkerid);
            }

            // 更新已分配资源列表：避免重复添加相同 -1 或重复项
            foreach (var id in carList.Concat(workerList).Concat(goodWorkerList))
            {
                if (id != -1 && !order.AllocatedResources.Contains(id))
                    order.AllocatedResources.Add(id);
            }

            ResourcesAllocated?.Invoke(this, new ResourceAllocationEventArgs
            {
                OrderId = orderID,
                CarIds = carList.Count > 0 ? carList : null,
                WorkerIds = workerList.Count > 0 ? workerList : null,
                GoodWorkerIds = goodWorkerList.Count > 0 ? goodWorkerList : null,
                Details = $"为订单 {orderID} 分配资源: 车辆:[{(carList.Count > 0 ? string.Join(",", carList) : "无")}] 工人:[{(workerList.Count > 0 ? string.Join(",", workerList) : "无")}] 优质工人:[{(goodWorkerList.Count > 0 ? string.Join(",", goodWorkerList) : "无")}]"
            });
        }

        /// <summary>
        /// 释放订单占用的资源
        /// </summary>
        public void ReleaseResources(int orderID)
        {
            var order = orders.FirstOrDefault(o => o.OrderID == orderID);
            if (order == null) return;

            var released = new List<int>(order.AllocatedResources);

            if (order.AssignedCarId != -1)
                UpdateCarStatus(order.AssignedCarId, CarStatus.Useful);

            if (order.AssignedWorkerId != -1)
                UpdateWorkerStatus(order.AssignedWorkerId, true);

            if (order.AssignedGoodWorkerId != -1)
                UpdateGoodWorkerStatus(order.AssignedGoodWorkerId, true);

            order.AllocatedResources.Clear();
            order.AssignedCarId = -1;
            order.AssignedWorkerId = -1;
            order.AssignedGoodWorkerId = -1;

            ResourcesReleased?.Invoke(this, new OrderEventArgs
            {
                Order = order,
                Details = $"订单 {orderID} 释放资源: [{(released.Count > 0 ? string.Join(",", released) : "无")}]"
            });
        }

        /// <summary>
        /// 生成新订单，自动分配ID、随机优先级、随机坐标和大小
        /// </summary>
        public Order GenerateOrder()
        {
            var newOrder = new Order
            {
                OrderID = ++orderCounter,
                Name = $"订单-{orderCounter}",
                Priority = rand.Next(1, 5),
                Size = rand.Next(1, 100),
                Status = OrderStatus.Scene1,
                // 核心修改：循环生成x，直到不等于7
                x = GenerateCoordExclude7(),
                // 核心修改：循环生成y，直到不等于7
                y = GenerateCoordExclude7(),
                destinationx = rand.Next(1, 10),
                destinationy = rand.Next(1, 10),
                Weight = rand.Next(1, 10)
            };
            orders.Add(newOrder);

            OrderAdded?.Invoke(this, new OrderEventArgs
            {
                Order = newOrder,
                Details = $"生成订单 {newOrder.OrderID} - 优先级:{newOrder.Priority} 大小:{newOrder.Size} 重量:{newOrder.Weight} 坐标:({newOrder.x},{newOrder.y})->({newOrder.destinationx},{newOrder.destinationy})"
            });

            return newOrder;
        }

        // 新增：生成 [0,14] 范围内的随机数，但排除 7
        private int GenerateCoordExclude7()
        {
            int coord;
            // 循环生成，直到结果不等于7
            do
            {
                coord = rand.Next(0, 15); // 原逻辑：生成 0~14 的随机数
            } while (coord == 7);
            return coord;
        }

        // ======================
        // 车辆相关接口
        // ======================

        /// <summary>
        /// 添加车辆到系统
        /// </summary>
        public void AddCar(Car car)
        {
            cars.Add(car);
            CarStatusChanged?.Invoke(this, new CarStatusChangedEventArgs
            {
                CarId = car.CarID,
                OldStatus = car.Status,
                NewStatus = car.Status
            });
        }

        /// <summary>
        /// 获取可用车辆列表
        /// </summary>
        public List<Car> GetAvailableCars() =>
            cars.Where(c => c.Status == CarStatus.Useful).ToList();

        /// <summary>
        /// 更新车辆状态
        /// </summary>
        public void UpdateCarStatus(int carID, CarStatus status)
        {
            var car = cars.FirstOrDefault(c => c.CarID == carID);
            if (car != null)
            {
                var old = car.Status;
                if (old == status) return;
                car.Status = status;

                CarStatusChanged?.Invoke(this, new CarStatusChangedEventArgs
                {
                    CarId = carID,
                    OldStatus = old,
                    NewStatus = status
                });
            }
        }

        /// <summary>
        /// 根据ID获取车辆
        /// </summary>
        public Car? GetCarByID(int carID) => cars.FirstOrDefault(c => c.CarID == carID);

        // ======================
        // 工人相关接口
        // ======================

        /// <summary>
        /// 添加工人到系统
        /// </summary>
        public void AddWorker(Worker worker)
        {
            workers.Add(worker);
            WorkerStatusChanged?.Invoke(this, new WorkerStatusChangedEventArgs
            {
                WorkerId = worker.WorkerID,
                OldStatus = worker.WorkerStatus,
                NewStatus = worker.WorkerStatus
            });
        }

        /// <summary>
        /// 获取空闲工人列表
        /// </summary>
        public List<Worker> GetAvailableWorkers() =>
            workers.Where(w => w.WorkerStatus).ToList();

        /// <summary>
        /// 更新工人状态（true=空闲, false=忙碌）
        /// </summary>
        public void UpdateWorkerStatus(int workerID, bool isAvailable)
        {
            var worker = workers.FirstOrDefault(w => w.WorkerID == workerID);
            if (worker != null)
            {
                var old = worker.WorkerStatus;
                if (old == isAvailable) return;
                worker.WorkerStatus = isAvailable;

                WorkerStatusChanged?.Invoke(this, new WorkerStatusChangedEventArgs
                {
                    WorkerId = workerID,
                    OldStatus = old,
                    NewStatus = isAvailable
                });
            }
        }

        /// <summary>
        /// 根据ID获取工人
        /// </summary>
        public Worker? GetWorkerByID(int workerID) => workers.FirstOrDefault(w => w.WorkerID == workerID);

        /// <summary>
        /// 添加Good工人到系统
        /// </summary>
        public void AddGoodWorker(GoodWorker worker)
        {
            goodworkers.Add(worker);
            GoodWorkerStatusChanged?.Invoke(this, new WorkerStatusChangedEventArgs
            {
                WorkerId = worker.GoodWorkerID,
                OldStatus = worker.GoodWorkerStatus,
                NewStatus = worker.GoodWorkerStatus
            });
        }

        /// <summary>
        /// 获取空闲Good工人列表
        /// </summary>
        public List<GoodWorker> GetAvailableGoodWorkers() =>
            goodworkers.Where(w => w.GoodWorkerStatus).ToList();

        /// <summary>
        /// 更新Good工人状态（true=空闲, false=忙碌）
        /// </summary>
        public void UpdateGoodWorkerStatus(int workerID, bool isAvailable)
        {
            var worker = goodworkers.FirstOrDefault(w => w.GoodWorkerID == workerID);
            if (worker != null)
            {
                var old = worker.GoodWorkerStatus;
                if (old == isAvailable) return;
                worker.GoodWorkerStatus = isAvailable;

                GoodWorkerStatusChanged?.Invoke(this, new WorkerStatusChangedEventArgs
                {
                    WorkerId = workerID,
                    OldStatus = old,
                    NewStatus = isAvailable
                });
            }
        }

        /// <summary>
        /// 根据ID获取Good工人
        /// </summary>
        public GoodWorker? GetGoodWorkerByID(int workerID) => goodworkers.FirstOrDefault(w => w.GoodWorkerID == workerID);

        /// <summary>
        /// 获取系统中所有订单（供守护进程检测变化）
        /// </summary>
        public List<Order> GetAllOrders() => orders.ToList();


        public List<Car> GetAllCars() => cars.ToList();
        public List<Worker> GetAllWorkers() => workers.ToList();
        public List<GoodWorker> GetAllGoodWorkers() => goodworkers.ToList();
    }
}