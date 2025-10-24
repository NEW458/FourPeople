using MyWpfApp.Core;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace MyWpfApp.Views
{
    public partial class ProcessScheduler : UserControl
    {
        private readonly OrderManagerModule manager = DaemonProcess.GetInstance().OrderManager;
        private readonly ObservableCollection<OrderViewModel> orders = new();
        private Ellipse? courierDot;
        private const int GridSize = 15;
        private const int CellSize = 40;
        private bool autoRunning = false;
        // 快递员当前位置变量（初始在中转站(7,7)）
        private int currentCourierX = 7;
        private int currentCourierY = 7;
        // 新增：防止重复触发的锁标志（修复不继续处理下一个订单的核心）
        private bool isProcessing = false;


        public ProcessScheduler()
        {
            InitializeComponent();
            GridOrders.ItemsSource = orders;
            BtnGenerateOrder.Click += (_, _) => GenerateOrder();
            BtnRunScheduler.Click += async (_, _) => await RunOnceAsync();
            BtnClear.Click += (_, _) => ClearAll();
            BtnAutoRun.Click += async (_, _) => await AutoRunAsync();

            DrawBaseGrid();
            // 初始化时绘制快递员初始位置
            DrawCourier();
        }

        #region 基础操作
        private void GenerateOrder()
        {
            var order = manager.GenerateOrder();

            order.x = Math.Clamp(order.x, 0, GridSize - 1);
            order.y = Math.Clamp(order.y, 0, GridSize - 1);
            // 初始状态设为“场景1待处理”（避免状态混乱）
            order.Status = OrderStatus.Scene1;
            order.Scene1Status = Scene1OrderStatus.Created;
            orders.Add(new OrderViewModel(order));
            Log($"生成新订单 {order.OrderID} @({order.x},{order.y})优先级={order.Priority} 尺寸={order.Size}KB");
            DrawOrders();
        }

        private void ClearAll()
        {
            // 清空时先停止处理，避免线程冲突
            autoRunning = false;
            isProcessing = false;
            orders.Clear();
            // 反射清空OrderManager内部订单列表
            var ordersField = typeof(OrderManagerModule).GetField("orders", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            ordersField?.SetValue(manager, new System.Collections.Generic.List<Order>());
            // 重置画布和快递员位置
            MapCanvas.Children.Clear();
            currentCourierX = 7;
            currentCourierY = 7;
            DrawBaseGrid();
            DrawCourier();
            BtnAutoRun.Content = "⚙️ 自动执行";
            Log("已清空全部数据。");
        }
        #endregion

        #region 调度算法选择
        private Order? SelectNextOrder()
        {
            // 只筛选“场景1待处理”且“未完成”的订单
            var list = manager.GetAllOrders()
                .Where(o => o.Status == OrderStatus.Scene1 && o.Scene1Status != Scene1OrderStatus.completed)
                .ToList();
            if (list.Count == 0) return null;

            switch (AlgoSelector.SelectedIndex)
            {
                case 0: // FCFS：按创建时间升序
                    return list.OrderBy(o => o.CreatedTime).First();
                case 1: // Priority：按优先级降序
                    return list.OrderByDescending(o => o.Priority).First();
                case 2: // SJF：按距离快递员当前位置升序
                    return list.OrderBy(o => Distance(o.x, o.y, currentCourierX, currentCourierY)).First();
                case 3: // RR：时间片轮转
                    return SelectNextOrder_RR(list);
                default:
                    return list.First();
            }
        }

        // 时间片轮转（RR）实现
        private int roundRobinIndex = 0;
        private DateTime lastExecutionTime = DateTime.Now;
        private Order? SelectNextOrder_RR(System.Collections.Generic.List<Order> list)
        {
            if (list.Count == 0) return null;

            // 时间片到（2秒）或首次执行，切换到下一个订单
            if (DateTime.Now.Subtract(lastExecutionTime).TotalSeconds >= 2)
            {
                roundRobinIndex = (roundRobinIndex + 1) % list.Count;
                lastExecutionTime = DateTime.Now;
            }

            return list[roundRobinIndex];
        }
        #endregion

        #region 调度与动画
        private async Task RunOnceAsync()
        {
            // 关键：防止并发处理（修复不继续处理下一个的核心）
            if (isProcessing) return;
            isProcessing = true;

            try
            {
                var target = SelectNextOrder();
                if (target == null)
                {
                    Log("⚠️ 当前无待调度的订单。");
                    return;
                }

                // 1. 计算距离和时间（按新逻辑区分）
                double moveDistance = Distance(currentCourierX, currentCourierY, target.x, target.y);
                double processDistance = Distance(target.x, target.y, 7, 7);
                int travelTime = DistanceToTime1(moveDistance); // 移动时间：快递员→订单
                int processTime = DistanceToTime(processDistance); // 处理时间：订单→中转站

                // 2. 更新订单状态为“处理中”
                target.Scene1Status = Scene1OrderStatus.inProgress;
                UpdateGrid();
                DrawOrders();
                Log($"▶️ 开始调度订单 {target.OrderID}：快递员从({currentCourierX},{currentCourierY})出发，移动时间{travelTime / 1000}秒，处理时间{processTime / 1000}秒");

                // 3. 快递员移动到订单位置
                await MoveCourierAsync(currentCourierX, currentCourierY, target.x, target.y, travelTime);
                // 移动后更新快递员位置
                currentCourierX = target.x;
                currentCourierY = target.y;
                Log($"📌 已到达订单 {target.OrderID} 位置@({currentCourierX},{currentCourierY})，开始处理...");

                // 4. 直接执行处理（移除“装载中”步骤）
                await Task.Delay(processTime);

                // 5. 处理完成：更新状态到“场景2”（核心功能调整）
                target.Scene1Status = Scene1OrderStatus.completed;
                target.Status = OrderStatus.Scene2; // 订单进入场景2

                UpdateGrid();
                DrawOrders();
                Log($"✅ 订单 {target.OrderID} 处理完成，已进入场景{target.Status.ToString()}(中转站)！快递员当前位置：({currentCourierX},{currentCourierY})");

                // 6. 延迟1秒后刷新画布（可选，优化视觉效果）
                await Task.Delay(1000);
                DrawOrders();
            }
            finally
            {
                // 无论成功失败，都释放处理锁，允许下一次处理
                isProcessing = false;
            }
        }

        private async Task AutoRunAsync()
        {
            if (autoRunning)
            {
                // 停止自动执行
                autoRunning = false;
                BtnAutoRun.Content = "⚙️ 自动执行";
                Log("⏸ 已停止自动调度。");
                return;
            }

            // 启动自动执行
            autoRunning = true;
            BtnAutoRun.Content = "⏹ 停止自动";
            Log("▶️ 已启动自动调度：每3秒生成1个订单，处理顺序按当前算法");

            // 1. 订单生成任务（后台线程计时，生成时切回主线程）
            var generateTask = Task.Run(async () =>
            {
                while (autoRunning)
                {
                    // 生成订单必须在主线程（涉及UI更新）
                    await Dispatcher.InvokeAsync(GenerateOrder);
                    // 固定间隔2秒，不受处理影响
                    await Task.Delay(3000);
                }
            });

            // 2. 订单处理任务（在主线程执行，避免跨线程访问UI）
            var processTask = ProcessOrdersAsync(); // 单独抽成方法

            // 等待所有任务结束
            await Task.WhenAll(generateTask, processTask);
        }

        // 订单处理（在主线程执行）
        // 新增：互斥锁，确保同一时间只有一个订单在处理
        private readonly object _processLock = new object();
        private bool _isProcessingOrder = false;

        private async Task ProcessOrdersAsync()
        {
            while (autoRunning)
            {
                // 检查是否有可处理的订单（优化判断逻辑，直接用枚举比较）
                var hasOrder = orders.Any(o =>
                    o.Status == OrderStatus.Scene1.ToString() &&  // 直接用枚举比较，避免字符串转换
                    o.Scene1Status != Scene1OrderStatus.completed.ToString()
                );

                if (hasOrder)
                {
                    // 关键：用锁和标记确保同一时间只处理一个订单
                    lock (_processLock)
                    {
                        if (_isProcessingOrder) continue; // 若正在处理，跳过本次循环
                        _isProcessingOrder = true; // 标记为“处理中”
                    }

                    try
                    {
                        // 等待当前订单完全处理完（包括移动动画）
                        await RunOnceAsync();
                    }
                    finally
                    {
                        // 处理完成后释放标记
                        lock (_processLock)
                        {
                            _isProcessingOrder = false;
                        }
                    }
                }
                else
                {
                    // 无订单时延长等待时间（减少循环频率，降低资源占用）
                    await Task.Delay(1000); // 从500ms改为1000ms，减少检查次数
                }
            }
        }

        // 快递员移动动画（改为“先横移再竖移”，无斜向移动）
        private async Task MoveCourierAsync(int startX, int startY, int endX, int endY, int totalTravelTime)
        {
            // 确保快递员实例存在
            if (courierDot == null)
            {
                courierDot = new Ellipse { Width = 12, Height = 12, Fill = Brushes.Blue };
            }

            // 1. 基础参数计算（网格坐标转画布像素坐标，适配Y轴反转）
            int cellHalf = CellSize / 2; // 单元格半宽，用于计算中心点
                                         // 起始位置像素坐标（中心点）
            double currentPxX = startX * CellSize + cellHalf;
            double currentPxY = (GridSize - 1 - startY) * CellSize + cellHalf;
            // 目标位置像素坐标（中心点）
            double targetPxX = endX * CellSize + cellHalf;
            double targetPxY = (GridSize - 1 - endY) * CellSize + cellHalf;

            // 2. 计算移动总步数与每步参数（按“格子数”拆分，确保移动贴合网格）
            // 水平总格子数（需移动的列数）
            int totalHorizontalSteps = Math.Abs(endX - startX);
            // 垂直总格子数（需移动的行数）
            int totalVerticalSteps = Math.Abs(endY - startY);
            // 总移动格子数（水平+垂直）
            int totalGridSteps = totalHorizontalSteps + totalVerticalSteps;
            if (totalGridSteps == 0) return; // 起点=终点，无需移动

            // 每步移动时间（总时间均分至每个格子，确保移动速度均匀）
            int stepDelay = totalTravelTime / totalGridSteps;
            //if (stepDelay < 50) stepDelay = 50; // 限制最小步长延迟，避免移动过快

            // 水平/垂直移动方向（1=正向，-1=反向）
            int horizontalDir = endX > startX ? 1 : (endX < startX ? -1 : 0);
            int verticalDir = endY > startY ? -1 : (endY < startY ? 1 : 0);
            // 注：Y轴反转（网格Y增大→画布Y减小），所以垂直方向需反向：endY>startY时，画布Y要减小（-1）

            // 3. 添加快递员到画布（置顶显示，避免被订单遮挡）
            if (!MapCanvas.Children.Contains(courierDot))
            {
                MapCanvas.Children.Add(courierDot);
                Canvas.SetZIndex(courierDot, 100);
            }

            // 4. 第一步：先完成水平方向移动（从当前列→目标列）
            for (int i = 0; i < totalHorizontalSteps && autoRunning; i++)
            {
                // 水平移动1个单元格的像素距离（CellSize）
                currentPxX += horizontalDir * CellSize;
                // 更新快递员位置（偏移6px：圆点宽高12，确保中心点对齐）
                Canvas.SetLeft(courierDot, currentPxX - 6);
                Canvas.SetTop(courierDot, currentPxY - 6);
                // 等待当前步延迟，控制移动速度
                await Task.Delay(stepDelay);
            }

            // 5. 第二步：再完成垂直方向移动（从当前行→目标行）
            for (int i = 0; i < totalVerticalSteps && autoRunning; i++)
            {
                // 垂直移动1个单元格的像素距离（CellSize）
                currentPxY += verticalDir * CellSize;
                // 更新快递员位置
                Canvas.SetLeft(courierDot, currentPxX - 6);
                Canvas.SetTop(courierDot, currentPxY - 6);
                // 等待当前步延迟
                await Task.Delay(stepDelay);
            }

            // 6. 最终校准：强制对齐目标位置（避免累计误差）
            Canvas.SetLeft(courierDot, targetPxX - 6);
            Canvas.SetTop(courierDot, targetPxY - 6);
        }

        // 曼哈顿距离计算（网格中两点距离）
        private static double Distance(int x1, int y1, int x2, int y2)
        {
            return Math.Abs(x1 - x2) + Math.Abs(y1 - y2);
        }

        // 距离转时间（原逻辑复用，可按需调整）
        private static int DistanceToTime(double d)
        {
            return d <= 6 ? 2000 : d <= 9 ? 3000 : d <= 12 ? 4000 : 5000;
        }
        private static int DistanceToTime1(double d)
        {
            return d <= 6 ? 1000 : d <= 9 ? 1500 : d <= 12 ? 2000 : 2500;
        }
        #endregion

        #region 绘图（优化快递员显示）
        private void DrawBaseGrid()
        {
            MapCanvas.Children.Clear();
            // 绘制15x15网格线（从1到15，共15条线）
            for (int i = 1; i <= GridSize; i++)
            {
                // 竖线（X轴方向）
                MapCanvas.Children.Add(new Line
                {
                    X1 = i * CellSize,
                    X2 = i * CellSize,
                    Y1 = 0,
                    Y2 = GridSize * CellSize,
                    Stroke = Brushes.LightGray,
                    StrokeThickness = 1
                });
                // 横线（Y轴方向）
                MapCanvas.Children.Add(new Line
                {
                    X1 = 0,
                    X2 = GridSize * CellSize,
                    Y1 = i * CellSize,
                    Y2 = i * CellSize,
                    Stroke = Brushes.LightGray,
                    StrokeThickness = 1
                });
            }

            // 绘制中转站（7,7）：深蓝色圆点
            var stationCx = 7 * CellSize + CellSize / 2;
            var stationCy = (GridSize - 1 - 7) * CellSize + CellSize / 2;
            var stationDot = new Ellipse { Width = 12, Height = 12, Fill = Brushes.DarkBlue };
            Canvas.SetLeft(stationDot, stationCx - 6);
            Canvas.SetTop(stationDot, stationCy - 6);
            MapCanvas.Children.Add(stationDot);
        }

        // 绘制订单点（含快递员位置）
        private void DrawOrders()
        {
            DrawBaseGrid();
            // 绘制所有订单
            foreach (var o in manager.GetAllOrders())
            {
                // 按订单状态设置颜色
                var color = o.Scene1Status switch
                {
                    Scene1OrderStatus.Created => Brushes.OrangeRed,    // 待处理：橙红色
                    Scene1OrderStatus.inProgress => Brushes.Gray,      // 处理中：灰色
                    Scene1OrderStatus.completed => Brushes.Green,      // 已完成：绿色
                    _ => Brushes.LightGray                             // 其他：浅灰色
                };

                // 计算订单点像素坐标
                double cx = o.x * CellSize + CellSize / 2;
                double cy = (GridSize - 1 - o.y) * CellSize + CellSize / 2;
                var orderDot = new Ellipse { Width = 10, Height = 10, Fill = color };
                Canvas.SetLeft(orderDot, cx - 5);
                Canvas.SetTop(orderDot, cy - 5);
                MapCanvas.Children.Add(orderDot);
            }

            // 绘制快递员（确保在订单点之上）
            DrawCourier();
        }

        // 单独绘制快递员（避免重复创建，优化性能）
        private void DrawCourier()
        {
            if (courierDot == null)
            {
                courierDot = new Ellipse { Width = 12, Height = 12, Fill = Brushes.Blue };
                Canvas.SetZIndex(courierDot, 100); // 置顶显示
            }

            // 计算快递员当前位置的像素坐标
            double cx = currentCourierX * CellSize + CellSize / 2;
            double cy = (GridSize - 1 - currentCourierY) * CellSize + CellSize / 2;
            Canvas.SetLeft(courierDot, cx - 6);
            Canvas.SetTop(courierDot, cy - 6);

            // 确保快递员在画布中（避免被清除）
            if (!MapCanvas.Children.Contains(courierDot))
            {
                MapCanvas.Children.Add(courierDot);
            }
        }
        #endregion

        #region 辅助方法
        // 更新订单列表UI（确保数据与UI同步）
        private void UpdateGrid()
        {
            orders.Clear();
            foreach (var o in manager.GetAllOrders())
            {
                // 只显示场景1的订单（场景2的订单不显示在当前列表）
                if (o.Status != OrderStatus.Scene1) continue;

                var vm = new OrderViewModel(o);
                orders.Add(vm);
            }
        }

        // 日志记录（带时间戳）
        private void Log(string msg)
        {
            TxtLog.Dispatcher.Invoke(() => // 确保UI线程更新
            {
                TxtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {msg}\n");
                TxtLog.ScrollToEnd(); // 自动滚动到最新日志
            });
        }

        // 订单列表绑定的ViewModel（实现属性通知）
        public class OrderViewModel : INotifyPropertyChanged
        {
            public int OrderID { get; set; }
            public int Priority { get; set; }
            public string CoordText { get; set; }
            public string StatusText { get; set; } // 显示状态文本（更友好）
           

            private string _status;
            public string Status
            {
                get => _status;
                set
                {
                    if (_status != value)
                    {
                        _status = value;
                        OnPropertyChanged(nameof(Status));
                    }
                }
            }
            public string Scene1Status { get; set; }

            public OrderViewModel(Order o)
            {
                OrderID = o.OrderID;
                Priority = o.Priority;
                CoordText = $"({o.x},{o.y})";
                
                                    // 补充 OrderViewModel 构造函数完整逻辑
                Status = o.Status.ToString();
                Scene1Status = o.Scene1Status.ToString();
                // 根据场景1状态设置显示文本（更直观）
                StatusText = o.Scene1Status switch
                {
                    Scene1OrderStatus.Created => "待处理",
                    Scene1OrderStatus.inProgress => "处理中",
                    Scene1OrderStatus.completed => "已完成（进入场景2）",
                    _ => "未知状态"
                };
            }

            // INotifyPropertyChanged 接口实现（确保UI实时更新）
            public event PropertyChangedEventHandler? PropertyChanged;
            protected virtual void OnPropertyChanged(string propertyName)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }
        #endregion
    }
}