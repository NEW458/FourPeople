using System;
using System.Collections.Generic;
using System.Linq;

namespace MyWpfApp.Models
{
    // ===================================
    // 订单状态枚举：Scene1~Scene5 对应不同场景
    // ===================================
    public enum OrderStatus
    {
        Scene1, Scene2, Scene3, Scene4, Scene5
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
        public string Name { get; set; }                     // 订单名称或任务描述
        public int Priority { get; set; }                    // 优先级，数值越大优先处理
        public int x { get; set; }                           // x坐标（可用于地图显示）
        public int y { get; set; }                           // y坐标（可用于地图显示）
        public int destinationx { get; set; }                //目标坐标
        public int destinationy { get; set; }
        public int AssignedCarId { get; set; } = -1;     // 当前分配的车辆ID，-1表示未分配
        public int AssignedWorkerId { get; set; } = -1;  // 当前分配的工人ID，-1表示未分配
        public int AssignedGoodWorkerId { get; set; } = -1;  // 当前分配的工人ID，-1表示未分配
        public int Size { get; set; }                        // 占用资源量或货物大小
        public int Weight { get; set; }                       //重量
        public OrderStatus Status { get; set; }              // 当前订单状态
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
    // ===================================
    // 订单管理模块：管理订单、车辆和工人
    // ===================================
    public class OrderManagerModule
    {
        private readonly List<Order> orders = new();   // 存储所有订单
        private readonly List<Car> cars = new();       // 存储所有车辆
        private readonly List<Worker> workers = new(); // 存储所有工人
        private readonly List<GoodWorker> goodworkers = new(); // 存储所有工人
        private readonly Random rand = new();          // 随机数生成器
        private int orderCounter = 0;                  // 订单ID计数器

        // ======================
        // 订单相关接口
        // ======================

        /// <summary>
        /// 添加订单到系统
        /// </summary>
        public void AddOrder(Order order) => orders.Add(order);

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
            if (order != null) order.Status = status;
        }

        /// <summary>
        /// 给指定订单分配资源（车辆或工人ID）
        /// </summary>
        public void AllocateResources(int orderID, int Carid, int Workerid, int GoodWorkerid)
        {
            var order = orders.FirstOrDefault(o => o.OrderID == orderID);
            if (order == null) return;
            order.AssignedCarId = Carid;
            order.AssignedWorkerId = Workerid;
            order.AssignedGoodWorkerId = GoodWorkerid;
            order.AllocatedResources.AddRange(new[] { Carid, Workerid, GoodWorkerid });

        }

        /// <summary>
        /// 释放订单占用的资源
        /// </summary>
        public void ReleaseResources(int orderID)
        {
            var order = orders.FirstOrDefault(o => o.OrderID == orderID);
            if (order == null) return;

            if (order.AssignedCarId != -1)
                UpdateCarStatus(order.AssignedCarId, CarStatus.Useful);

            if (order.AssignedWorkerId != -1)
                UpdateWorkerStatus(order.AssignedWorkerId, true);

            if (order.AssignedGoodWorkerId != -1)
                UpdateGoodWorkerStatus(order.AssignedGoodWorkerId, true);

            order.AllocatedResources.Clear();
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
                Size = rand.Next(1, 10),
                Status = OrderStatus.Scene1,
                x = rand.Next(1, 10),
                y = rand.Next(1, 10),
                destinationx = rand.Next(1, 10),
                destinationy = rand.Next(1, 10),
                Weight = rand.Next(1, 10)
            };
            orders.Add(newOrder);
            return newOrder;
        }

        // ======================
        // 车辆相关接口
        // ======================

        /// <summary>
        /// 添加车辆到系统
        /// </summary>
        public void AddCar(Car car) => cars.Add(car);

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
            if (car != null) car.Status = status;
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
        public void AddWorker(Worker worker) => workers.Add(worker);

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
            if (worker != null) worker.WorkerStatus = isAvailable;
        }

        /// <summary>
        /// 根据ID获取工人
        /// </summary>
        public Worker? GetWorkerByID(int workerID) => workers.FirstOrDefault(w => w.WorkerID == workerID);

        public List<Car> GetAllCars() => cars.ToList();
        public List<Worker> GetAllWorkers() => workers.ToList();
        public List<GoodWorker> GetAllGoodWorkers() => goodworkers.ToList();


        /// <summary>
        /// 添加Good工人到系统
        /// </summary>
        public void AddGoodWorker(GoodWorker worker) => goodworkers.Add(worker);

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
            if (worker != null) worker.GoodWorkerStatus = isAvailable;
        }

        /// <summary>
        /// 根据ID获取Good工人
        /// </summary>
        public GoodWorker? GetGoodWorkerByID(int workerID) => goodworkers.FirstOrDefault(w => w.GoodWorkerID == workerID);

        /// <summary>
        /// 获取系统中所有订单（供守护进程检测变化）
        /// </summary>
        public List<Order> GetAllOrders() => orders.ToList();

    }


}