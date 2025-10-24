using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
// ======================== 对接守护进程模块 ========================
using MyWpfApp.Core;  // 添加命名空间引用

namespace MyWpfApp.Views
{
    public partial class BankerAlgorithmView : UserControl
    {
        private OrderManagerModule orderManager = DaemonProcess.GetInstance().OrderManager;  // 守护进程实例

        // ======================== 资源池 ========================
        private int totalCars;
        private int totalWorkers;
        private int totalAdvanced;

        private int remainingCars;
        private int remainingWorkers;
        private int remainingAdvanced;

        // 已转换订单记录表（可放在类成员区域）
        private HashSet<int> convertedScene3OrderIDs = new HashSet<int>();

        // 新增：记录每个批次对应的订单ID列表（类成员）
        private Dictionary<int, List<int>> batchToOrderMap = new Dictionary<int, List<int>>();

        // ======================== 银行家算法矩阵 ========================
        private List<ProcessInfo> processList = new();
        private List<int[]> MaxMatrix = new();
        private List<int[]> AllocationMatrix = new();
        private List<int[]> NeedMatrix = new();
        private int[] Available = new int[3];

        private readonly List<RequestInfo> requestList = new();
        private readonly Dictionary<int, Ellipse> batchCircles = new();

        // ======================== 构造函数（部分） ========================
        public BankerAlgorithmView()
        {
            InitializeComponent();
            InitUI();
        }

        public void InitBanker()
        {
            totalCars = orderManager.GetAvailableCars().Count;
            totalWorkers = orderManager.GetAvailableWorkers().Count;
            totalAdvanced = orderManager.GetAvailableGoodWorkers().Count;
            remainingCars = totalCars;
            remainingWorkers = totalWorkers;
            remainingAdvanced = totalAdvanced;

            // 初始化银行家算法可用资源数组
            Available = new int[] { totalCars, totalWorkers, totalAdvanced };



            UpdateRemainingResources();
            //AppendLog($"可用资源 ({Available[0]}, {Available[1]}, {Available[2]})");
        }

        // ======================== 界面初始化 =========
        private void InitUI()
        {
            InitBanker();

            GridRequestQueue.ItemsSource = requestList;
            BtnSendRequest.Click += BtnSendRequest_Click;

            StartPeriodicLog();

            //AppendLog("✅ 已初始化守护进程资源池。");

        }

        // ======================== 按钮事件 ========================
        private void BtnSendRequest_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int batchID = int.Parse(TxtBatchID.Text);
                int carCount = int.Parse(TxtCarCount.Text);
                int workerCount = int.Parse(TxtWorkerCount.Text);
                int advCount = int.Parse(TxtAdvancedWorkerCount.Text);
                //判断batchToOrderMap中是否有该批次的订单记录
                if (batchToOrderMap.ContainsKey(batchID))
                {
                    AppendLog($"批次{batchID}已存在，请勿重复提交。");
                    return;
                }

                batchToOrderMap[batchID] = new List<int>();  //给空记录


                //测试
                //CreateRandomScene3Orders();

                HandleNewRequest(batchID, new int[] { carCount, workerCount, advCount });
            }
            catch (Exception ex)
            {
                AppendLog($"输入错误：{ex.Message}");
            }
        }

        // ======================== 主逻辑：处理新请求 ========================
        private void HandleNewRequest(int batchID, int[] request)
        {
            var process = processList.FirstOrDefault(p => p.ID == batchID);
            if (process == null)
            {
                process = new ProcessInfo(batchID, request);
                processList.Add(process);
                requestList.Add(new RequestInfo
                {
                    BatchID = batchID,
                    TotalResources = $"({process.Max[0]},{process.Max[1]},{process.Max[2]})",
                    AllocatedResources = "(0,0,0)"
                });
                GridRequestQueue.Items.Refresh();
            }

            //判断request和（1，0，1）的大小，取最小的作为第一个请求
            int[] firstRequest = new int[] { Math.Min(request[0], 1), Math.Min(request[1], 0), Math.Min(request[2], 1) };

            // 尝试资源分配
            bool canAllocate = TryAllocate(process, firstRequest, out string msg);
            AppendLog(msg);

            if (canAllocate)
            {
                requestList.First(r => r.BatchID == batchID).AllocatedResources =
                    $"({process.Allocation[0]},{process.Allocation[1]},{process.Allocation[2]})";
                GridRequestQueue.Items.Refresh();


                // 生成圆形并执行动画
                if (!batchCircles.ContainsKey(batchID))
                    CreateBatchCircle(batchID);

                // 启动模拟运输动画
                SimulateBatchMovement(batchID, step: 1);
            }
            else
            {
                //将该processInfo的Rejected设置为true
                process.Rejected = true;

            }
        }

        // ======================== 银行家算法分配 ========================
        private bool TryAllocate(ProcessInfo process, int[] request, out string message)
        {

            // 检查请求是否合法
            for (int i = 0; i < 3; i++)
            {
                if (request[i] > process.Need[i])
                {
                    message = $"批次{process.ID} 请求资源超出需求";
                    return false;
                }
                if (request[i] > Available[i])
                {
                    message = $"批次{process.ID} 请求资源超过可用";
                    return false;
                }
            }

            // 试分配
            int[] oldAvail = (int[])Available.Clone();
            int[] oldAlloc = (int[])process.Allocation.Clone();
            int[] oldNeed = (int[])process.Need.Clone();

            for (int i = 0; i < 3; i++)
            {
                Available[i] -= request[i];
                process.Allocation[i] += request[i];
                process.Need[i] -= request[i];
            }

            UpdateMatrices();

            bool safe = RunBankerAlgorithm(out string seq);
            if (!safe)
            {
                // 回滚
                Available = oldAvail;
                process.Allocation = oldAlloc;
                process.Need = oldNeed;
                message = $"批次{process.ID} 分配后系统不安全，拒绝分配。";
                return false;
            }

            // =========================================
            // ✅ 成功分配后，同步到守护进程 OrderManager
            // =========================================
            var availableCars = orderManager.GetAvailableCars();
            var availableWorkers = orderManager.GetAvailableWorkers();
            var availableGoodWorkers = orderManager.GetAvailableGoodWorkers();

            // 判断守护进程中资源是否足够
            if (availableCars.Count >= request[0] &&
                availableWorkers.Count >= request[1] &&
                availableGoodWorkers.Count >= request[2])
            {
                // 更新守护进程中资源状态
                for (int i = 0; i < request[0]; i++)
                    orderManager.UpdateCarStatus(availableCars[i].CarID, CarStatus.Working);

                for (int i = 0; i < request[1]; i++)
                    orderManager.UpdateWorkerStatus(availableWorkers[i].WorkerID, false);

                for (int i = 0; i < request[2]; i++)
                    orderManager.UpdateGoodWorkerStatus(availableGoodWorkers[i].GoodWorkerID, false);

            }


            message = $"批次{process.ID} 请求({request[0]},{request[1]},{request[2]}) 成功。安全序列：{seq}";
            UpdateRemainingResources();
            return true;
        }

        //计算Max,Allocation,Need矩阵
        private void UpdateMatrices()
        {
            MaxMatrix = processList.Select(p => p.Max).ToList();
            AllocationMatrix = processList.Select(p => p.Allocation).ToList();
            NeedMatrix = processList.Select(p => p.Need).ToList();
        }

        //利用银行家算法判断系统是否安全
        private bool RunBankerAlgorithm(out string seq)
        {
            int n = processList.Count, m = 3;
            int[] Work = (int[])Available.Clone();
            bool[] Finish = new bool[n];
            List<int> safeSeq = new();

            while (true)
            {
                bool allocated = false;
                for (int i = 0; i < n; i++)
                {
                    if (!Finish[i] &&
                        NeedMatrix[i][0] <= Work[0] &&
                        NeedMatrix[i][1] <= Work[1] &&
                        NeedMatrix[i][2] <= Work[2])
                    {
                        for (int j = 0; j < m; j++)
                            Work[j] += AllocationMatrix[i][j];
                        Finish[i] = true;
                        allocated = true;
                        safeSeq.Add(processList[i].ID);
                    }
                }
                if (!allocated) break;
            }

            seq = string.Join("→", safeSeq);
            return Finish.All(x => x);
        }

        // ======================== 动画圆形创建 ========================
        private void CreateBatchCircle(int batchID)
        {
            Ellipse circle = new()
            {
                Width = 20,
                Height = 20,
                Fill = Brushes.Blue
            };

            Canvas.SetLeft(circle, 150);
            Canvas.SetTop(circle, 80);  // 调整Y坐标适应新布局
            CanvasRoute.Children.Add(circle);

            // ✅ 新增：在圆形上方显示批次ID
            TextBlock label = new()
            {
                Text = $"批次{batchID}",
                Foreground = Brushes.Black,
                FontSize = 12,
                FontWeight = FontWeights.Bold
            };
            Canvas.SetLeft(label, 150);
            Canvas.SetTop(label, 60); // 比圆形稍高一点

            CanvasRoute.Children.Add(label);

            // ✅ 存储两个对象以便后续移动时一起更新
            batchCircles[batchID] = circle;
            circle.Tag = label;
        }

        // ======================== 动画圆形移动 =========
        private void SimulateBatchMovement(int batchID, int step)
        {
            var circle = batchCircles[batchID];
            double x = Canvas.GetLeft(circle);
            double targetX = 0;

            switch (step)
            {
                case 1:
                    AppendLog($"批次{batchID} 从运货点出发前往货架...");
                    targetX = 70;
                    break;
                case 2:
                    AppendLog($"批次{batchID} 从货架返回运货点...");
                    targetX = 150;
                    break;
                case 3:
                    UpdateBatchesAtDeliveryPointLabel(batchID);
                    AppendLog($"批次{batchID} 启动前往派送站...");
                    targetX = 580;
                    break;
                case 4:
                    UpdateOrdersByBatchID(batchID);
                    AppendLog($"批次{batchID} 到达派送站。");
                    circle.Fill = Brushes.Green;
                    targetX = 150; // 返回运货点
                    break;
                case 5:
                    AppendLog($"批次{batchID} 返回运货点，释放所有资源。");
                    CanvasRoute.Children.Remove(circle);
                    // ✅ 同时删除文字标签
                    if (circle.Tag is TextBlock lbl)
                        CanvasRoute.Children.Remove(lbl);

                    batchCircles.Remove(batchID);
                    ReleaseAllResources(batchID);
                    return;
            }

            var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(20) };
            timer.Tick += (s, e) =>
            {
                double left = Canvas.GetLeft(circle);
                if (Math.Abs(left - targetX) < 1)
                {
                    timer.Stop();

                    // 动画阶段控制
                    if (step == 1)
                    {
                        // 返回运货点
                        SimulateBatchMovement(batchID, step: 2);
                    }
                    else if (step == 2)
                    {

                        // 再次申请剩余资源
                        var process = processList.First(p => p.ID == batchID);
                        var needReq = process.Need.ToArray();
                        //记录处于的step
                        process.step = 2;
                        UpdateBatchesAtDeliveryPointLabel();
                        bool success = TryAllocate(process, needReq, out string msg);
                        if (success)
                        {
                            requestList.First(r => r.BatchID == batchID).AllocatedResources =
                                $"({process.Allocation[0]},{process.Allocation[1]},{process.Allocation[2]})";
                            GridRequestQueue.Items.Refresh();
                            SimulateBatchMovement(batchID, step: 3);
                        }
                        else
                        {
                            //将该processInfo的Rejected设置为true
                            process.Rejected = true;
                        }
                        AppendLog(msg);

                    }
                    else if (step == 3)
                    {
                        // 变绿并返回
                        SimulateBatchMovement(batchID, step: 4);
                    }
                    else if (step == 4)
                    {
                        // 完成派送
                        SimulateBatchMovement(batchID, step: 5);
                    }
                }
                else
                {
                    double move = (left < targetX ? 2 : -2);
                    Canvas.SetLeft(circle, left + move);
                    if (circle.Tag is TextBlock label)
                    {
                        Canvas.SetLeft(label, Canvas.GetLeft(circle));
                    }
                }
            };
            timer.Start();
        }

        // ======================== 资源释放 ========================
        private void ReleaseAllResources(int batchID)
        {
            var p = processList.FirstOrDefault(p => p.ID == batchID);
            if (p == null) return;

            // ===========================================================
            // ✅ 同步释放到守护进程资源池
            // ===========================================================
            int releasedCars = p.Allocation[0];
            int releasedWorkers = p.Allocation[1];
            int releasedGoodWorkers = p.Allocation[2];

            // 找出当前已被占用的资源并释放（设为可用）
            var workingCars = orderManager.GetAvailableCars()
                .Concat(orderManager.GetAllCars()?.Where(c => c.Status == CarStatus.Working) ?? Enumerable.Empty<Car>())
                .Where(c => c.Status == CarStatus.Working)
                .Take(releasedCars)
                .ToList();

            foreach (var car in workingCars)
            {
                orderManager.UpdateCarStatus(car.CarID, CarStatus.Useful);
                car.BatteryLevel -= 10; // 车辆耗电量
                if (car.BatteryLevel <= 0)
                {
                    car.Status = CarStatus.Waiting;
                    AppendLog($"车辆{car.CarID} 电量耗尽，回到等待区。");
                }
                else
                    Available[0]++;
            }


            var busyWorkers = orderManager.GetAvailableWorkers()
                .Concat(orderManager.GetAllWorkers()?.Where(w => !w.WorkerStatus) ?? Enumerable.Empty<Worker>())
                .Where(w => !w.WorkerStatus)
                .Take(releasedWorkers)
                .ToList();

            foreach (var worker in busyWorkers)
                orderManager.UpdateWorkerStatus(worker.WorkerID, true);

            var busyGoodWorkers = orderManager.GetAvailableGoodWorkers()
                .Concat(orderManager.GetAllGoodWorkers()?.Where(w => !w.GoodWorkerStatus) ?? Enumerable.Empty<GoodWorker>())
                .Where(w => !w.GoodWorkerStatus)
                .Take(releasedGoodWorkers)
                .ToList();

            foreach (var goodWorker in busyGoodWorkers)
                orderManager.UpdateGoodWorkerStatus(goodWorker.GoodWorkerID, true);

            for (int i = 1; i < 3; i++)
                Available[i] += p.Allocation[i];


            // 资源释放后更新矩阵与UI，允许其他批次继续请求
            processList.Remove(p);
            requestList.RemoveAll(r => r.BatchID == batchID);
            GridRequestQueue.Items.Refresh();
            UpdateRemainingResources();
            UpdateMatrices();

            AppendLog($"批次{batchID} 资源已释放。可用资源: ({Available[0]}, {Available[1]}, {Available[2]})");

            // 允许其他批次继续请求
            HandleOldRequest();

        }

        // ======================== 处理之前被拒绝的请求 ===========
        private void HandleOldRequest()
        {
            //遍历requestList，找到第一个Rejected为true的ProcessInfo，尝试分配资源
            var process = requestList.Select(r => processList.FirstOrDefault(p => p.ID == r.BatchID && p.Rejected == true)).FirstOrDefault(p => p != null);
            if (process == null) return;

            int[] needReq = new int[3];
            //尝试分配资源
            if (process.step == 0)
            {
                //设置第一次要请求的资源(1,0,1)
                needReq = new int[] { Math.Min(process.Max[0], 1), Math.Min(process.Max[1], 0), Math.Min(process.Max[2], 1) };
            }
            else
            {
                needReq = process.Need.ToArray();
            }
            bool success = TryAllocate(process, needReq, out string msg);
            if (success)
            {
                requestList.First(r => r.BatchID == process.ID).AllocatedResources =
                    $"({process.Allocation[0]},{process.Allocation[1]},{process.Allocation[2]})";
                GridRequestQueue.Items.Refresh();
                AppendLog(msg);
                //将该processInfo的Rejected设置为false
                process.Rejected = false;

                // 生成圆形并执行动画
                if (!batchCircles.ContainsKey(process.ID))
                    CreateBatchCircle(process.ID);

                // 启动模拟运输动画
                SimulateBatchMovement(process.ID, step: process.step + 1);

            }
        }

        // ======================== 计时更新工具 ==========
        private void StartPeriodicLog()
        {
            var timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(3);  // ✅ 每 3 秒触发一次
            timer.Tick += (s, e) =>
            {
                ConvertScene3OrdersToRequests();
                HandleOldRequest();
            };
            timer.Start();
        }

        // ======================== 更新运货点下方显示的批次ID ========================
        private void UpdateBatchesAtDeliveryPointLabel(int batchID= -1)
        {
            var batchesAtPoint = batchCircles
                .Where(kv => Math.Abs(Canvas.GetLeft(kv.Value) - 150) < 2)
                .Select(kv => kv.Key)
                .ToList();

            //删去batchID的批次
            if (batchID != -1)
            {
                batchesAtPoint.Remove(batchID);
            }

            if (batchesAtPoint.Count == 0)
            {
                TxtAtDeliveryPoint.Text = "运货点：无批次停留";
            }
            else
            {
                TxtAtDeliveryPoint.Text = $"运货点：批次 {string.Join(", ", batchesAtPoint)}";
            }
        }

        //订单号自增
        static int Index = 0;

        //测试函数：随机生成3个场景三订单
        private void CreateRandomScene3Orders()
        {
            Random rand = new Random();

            for (int i = 0; i < 3; i++)
            {
                Order order =orderManager.GenerateOrder();
                orderManager.UpdateOrderStatus(order.OrderID, OrderStatus.Scene3);
            }

            AppendLog("✅ 已随机生成 3 个场景三订单。");
        }

        // 将场景三订单转换为请求
        private void ConvertScene3OrdersToRequests()
        {
            // 获取场景三订单
            var scene3Orders = orderManager.GetOrdersByScene(OrderStatus.Scene3);

            if (scene3Orders.Count == 0)
            {
                //AppendLog("⚠️ 没有场景三订单可转换。");
                return;
            }

            // 过滤掉已经转换过的订单
            var newOrders = scene3Orders
                .Where(o => !convertedScene3OrderIDs.Contains(o.OrderID))
                .ToList();

            if (newOrders.Count == 0)
            {
                //AppendLog("ℹ️ 所有场景三订单都已转换过，本次无新订单。");
                return;
            }

            // 为这些新订单分配批次号
            int batchBaseID = 1000 + Index++; // 批次起始编号，可调整

            int carTrueNeed = 0, workerTrueNeed = 0, goodWorkerTrueNeed = 0;
            int num = 0;
            List<Order> selectedOrders = new();

            foreach (var order in newOrders)
            {
                int a = Math.Max(1, order.Size / 30);
                int b = Math.Max(1, order.Weight / 30);
                // 示例算法：根据订单参数估算资源需求
                if(carTrueNeed+a<=totalCars && workerTrueNeed+b<=totalWorkers)
                {
                    carTrueNeed += a;
                    workerTrueNeed += b;
                    goodWorkerTrueNeed = Math.Max(1, (order.Priority >= 3) ? 1 : 0);
                }
                else
                {
                    break;
                }

                selectedOrders.Add(order);
                num++;

                // ✅ 标记该订单已转换
                convertedScene3OrderIDs.Add(order.OrderID);
            }

            if (selectedOrders.Count == 0)
            {
                AppendLog("⚠️ 无法生成新的批次：资源不足或所有订单已处理。");
                return;
            }

            // ✅ 记录当前批次对应的订单ID
            batchToOrderMap[batchBaseID] = selectedOrders.Select(o => o.OrderID).ToList();

            int carNeed = Math.Max(1, carTrueNeed);
            int workerNeed = Math.Max(1, workerTrueNeed);
            int goodWorkerNeed = Math.Max(1, goodWorkerTrueNeed);

            // 调用银行家算法请求函数
            int[] request = { carNeed, workerNeed, goodWorkerNeed };
            AppendLog($"📦 批次[{batchBaseID}]：包含订单[{string.Join(", ", batchToOrderMap[batchBaseID])}]");
            HandleNewRequest(batchBaseID, request);

            UpdateMatrices();
        }

        // 批量更新指定批次对应的所有订单状态
        private void UpdateOrdersByBatchID(int batchID)
        {
            // 先判断 batchToOrderMap 中是否存在该批次
            if (!batchToOrderMap.ContainsKey(batchID))
            {
                AppendLog($"⚠️ 批次[{batchID}] 未找到对应的订单记录，无法更新状态。");
                return;
            }

            // 获取该批次关联的订单ID列表
            var orderIDs = batchToOrderMap[batchID];

            // 遍历更新订单状态
            foreach (var orderId in orderIDs)
            {
                orderManager.UpdateOrderStatus(orderId, OrderStatus.Scene4);
                convertedScene3OrderIDs.Remove(orderId);
                AppendLog($"订单[{orderId}] 已运送至派送站");
            }

            // 更新完后就移除批次记录
            batchToOrderMap.Remove(batchID);

            AppendLog($"批次[{batchID}] 中 {orderIDs.Count} 个订单已运送至派送站");
        }

        // ======================== 工具 ========================

        //实时更新
        private void UpdateRemainingResources()
        {
            TxtRemainingCars.Text = Available[0].ToString();
            TxtRemainingWorkers.Text = Available[1].ToString();
            TxtRemainingAdvanced.Text = Available[2].ToString();
        }

        // 日志输出
        private void AppendLog(string message)
        {
            string newEntry = $"[{DateTime.Now:HH:mm:ss}] {message}\n";

            // 将新日志插入最上方
            TxtLog.Text = newEntry + TxtLog.Text;

            // 确保光标仍在顶部（显示最新日志）
            TxtLog.ScrollToHome();
        }

    }

    // ======================== 辅助类 ========================
    public class ProcessInfo
    {
        public int ID { get; set; }
        public int[] Max { get; set; }
        public int[] Allocation { get; set; }
        public int[] Need { get; set; }
        //记录是否因为资源不足而拒绝分配
        public bool Rejected { get; set; } = false;
        public int step { get; set; } = 0;

        public ProcessInfo(int id, int[] max)
        {
            ID = id;
            Max = max;
            Allocation = new int[3];
            Need = (int[])max.Clone();
        }
    }

    public class RequestInfo
    {
        public int BatchID { get; set; }
        public string TotalResources { get; set; } = "";
        public string AllocatedResources { get; set; } = "";
    }
}
