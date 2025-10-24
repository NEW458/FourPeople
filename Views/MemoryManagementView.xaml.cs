using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using MyWpfApp.Algorithms;
using MyWpfApp.Core;
using MyWpfApp.Services;

namespace MyWpfApp.Views
{
    /// <summary>
    /// MemoryManagementView.xaml 的交互逻辑
    /// </summary>
    public partial class MemoryManagementView : UserControl
    {
        private MemoryManager? memoryManager;
        private MemoryAllocationService? allocationService;
        private double canvasWidth = 800;
        private const double SHELF_HEIGHT = 100;
        private const double SHELF_DEPTH = 15;

        // 新增：订单管理模块和集成服务
        private OrderManagerModule? orderManager;
        private OrderMemoryIntegrationService? integrationService;

        // 新增：定时监听器
        private DispatcherTimer? autoAllocationTimer;
        private bool isAutoAllocationEnabled = true; // 是否启用自动分配

        // Tab键调试功能
        private int tabPressCount = 0;
        private DateTime lastTabPressTime = DateTime.MinValue;
        private const int TAB_PRESS_THRESHOLD = 3;
        private const int TAB_TIMEOUT_MS = 2000;

        public MemoryManagementView()
        {
            InitializeComponent();
            InitializeMemoryManager();
            InitializeOrderManager(); // 新增：初始化订单管理
            StartAutoAllocationTimer(); // 启动自动分配定时器

            this.SizeChanged += MemoryManagementView_SizeChanged;
            this.KeyDown += MemoryManagementView_KeyDown;
            this.Unloaded += MemoryManagementView_Unloaded; // 添加卸载事件处理
            this.Focusable = true;
            this.Focus();
        }

        private void MemoryManagementView_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            UpdateDisplay();
        }

        private void MemoryScrollViewer_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (sender is ScrollViewer scrollViewer)
            {
                canvasWidth = Math.Max(600, scrollViewer.ActualWidth - 50);
                UpdateDisplay();
            }
        }

        private void InitializeMemoryManager()
        {
            memoryManager = new MemoryManager(1024);

            allocationService = new MemoryAllocationService(
                memoryManager,
                MemoryAllocationService.AllocationAlgorithm.BestFit
            );

            allocationService.PackageStatusChanged += OnPackageStatusChanged;

            UpdateDisplay();
        }

        /// <summary>
        /// 新增:初始化订单管理模块
        /// </summary>
        private void InitializeOrderManager()
        {
            // 🔧 修复：使用守护进程中已创建的 OrderManager 实例
            orderManager = DaemonProcess.GetInstance().OrderManager;

            // 创建集成服务
            if (allocationService != null)
            {
                integrationService = new OrderMemoryIntegrationService(orderManager, allocationService);
            }

            UpdateOrderDisplay();
        }

        /// <summary>
        /// 🆕 启动自动分配定时器（每3秒检测一次）
        /// </summary>
        private void StartAutoAllocationTimer()
        {
            if (autoAllocationTimer != null)
            {
                autoAllocationTimer.Stop();
                autoAllocationTimer = null;
            }

            autoAllocationTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(3)
            };

            autoAllocationTimer.Tick += AutoAllocationTimer_Tick;
            autoAllocationTimer.Start();

            System.Diagnostics.Debug.WriteLine("[🔄 定时器] 自动分配定时器已启动（间隔: 3秒）");
        }

        /// <summary>
        /// 🆕 定时器回调：自动检测并处理 Scene2 订单
        /// </summary>
        private void AutoAllocationTimer_Tick(object? sender, EventArgs e)
        {
            if (!isAutoAllocationEnabled || integrationService == null || orderManager == null)
            {
                return;
            }

            try
            {
                // 获取所有未分配内存的 Scene2 订单
                var scene2Orders = orderManager.GetOrdersByScene(OrderStatus.Scene2);
                var unallocatedOrders = scene2Orders
                    .Where(o => !integrationService.GetOrdersWithMemory().Any(om => om.order.OrderID == o.OrderID))
                    .ToList();

                if (unallocatedOrders.Count > 0)
                {
                    System.Diagnostics.Debug.WriteLine($"[🔄 定时器] 检测到 {unallocatedOrders.Count} 个待分配的 Scene2 订单");

                    // 自动处理订单分配
                    var result = integrationService.ProcessScene2OrdersAllocation();

                    if (result.successCount > 0)
                    {
                        // 在UI线程中更新显示
                        Dispatcher.Invoke(() =>
                        {
                            UpdateDisplay();
                            UpdateOrderDisplay();

                            // 在日志中显示结果（可选）
                            string logMessage = $"\n[⏰ 自动收货] {DateTime.Now:HH:mm:ss}\n" +
                                              $"成功: {result.successCount} | 失败: {result.failCount}\n" +
                                              new string('-', 40);

                            if (txtOrderList != null)
                            {
                                txtOrderList.Text = logMessage + "\n" + txtOrderList.Text;
                            }
                        });

                        System.Diagnostics.Debug.WriteLine($"[✅ 定时器] 自动分配成功: {result.successCount}个，失败: {result.failCount}个");
                    }
                }
                else
                {
                    // 没有待处理订单时，仅在Debug模式下输出
                    // System.Diagnostics.Debug.WriteLine("[ℹ️ 定时器] 当前没有待分配的 Scene2 订单");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[❌ 定时器] 自动分配异常: {ex.Message}");
            }
        }

        /// <summary>
        /// 🆕 停止自动分配定时器
        /// </summary>
        private void StopAutoAllocationTimer()
        {
            if (autoAllocationTimer != null)
            {
                autoAllocationTimer.Stop();
                autoAllocationTimer = null;
                System.Diagnostics.Debug.WriteLine("[⏸️ 定时器] 自动分配定时器已停止");
            }
        }

        /// <summary>
        /// 🆕 切换自动分配开关
        /// </summary>
        public void ToggleAutoAllocation(bool enabled)
        {
            isAutoAllocationEnabled = enabled;
            System.Diagnostics.Debug.WriteLine($"[🔧 配置] 自动分配已{(enabled ? "启用" : "禁用")}");
        }

        /// <summary>
        /// 🆕 公开接口：手动触发一次自动分配
        /// </summary>
        public (int successCount, int failCount, string summary) TriggerManualAllocation()
        {
            if (integrationService == null)
            {
                return (0, 0, "[!] 集成服务未初始化");
            }

            var result = integrationService.ProcessScene2OrdersAllocation();

            Dispatcher.Invoke(() => {
                UpdateDisplay();
                UpdateOrderDisplay();
            });

            return result;
        }

        /// <summary>
        /// 包裹状态变化事件处理
        /// </summary>
        private void OnPackageStatusChanged(object? sender, Interfaces.PackageEventArgs e)
        {
            // 可以在这里添加日志或通知
            System.Diagnostics.Debug.WriteLine(e.Message);
        }

        /// <summary>
        /// 公开的接口：接收包裹并分配到货架
        /// 外部系统可以调用此方法来分配内存
        /// </summary>
        public bool ReceivePackage(string packageName, int packageSize, out string packageId, out string resultMessage)
        {
            if (allocationService == null)
            {
                packageId = string.Empty;
                resultMessage = "❌ 内存分配服务未初始化";
                return false;
            }

            bool success = allocationService.ReceivePackage(packageName, packageSize, out packageId, out resultMessage);

            if (success)
            {
                Dispatcher.Invoke(() => UpdateDisplay());
            }

            return success;
        }

        /// <summary>
        /// 公开的接口：从货架释放包裹
        /// </summary>
        public bool ReleasePackage(string packageId, out string resultMessage)
        {
            if (allocationService == null)
            {
                resultMessage = "❌ 内存分配服务未初始化";
                return false;
            }

            bool success = allocationService.ReleasePackage(packageId, out resultMessage);

            if (success)
            {
                Dispatcher.Invoke(() => UpdateDisplay());
            }

            return success;
        }

        private void BtnInitMemory_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(txtMemorySize.Text, out int memorySize) && memorySize > 0)
            {
                memoryManager = new MemoryManager(memorySize);

                // 重新创建分配服务
                allocationService = new MemoryAllocationService(
                    memoryManager,
                    MemoryAllocationService.AllocationAlgorithm.BestFit
                );
                allocationService.PackageStatusChanged += OnPackageStatusChanged;

                // 🔧 修复：重新创建集成服务，使用新的 allocationService
                if (orderManager != null)
                {
                    integrationService = new OrderMemoryIntegrationService(orderManager, allocationService);
                }

                ClearAnimationCache(); // 清除动画缓存
                UpdateDisplay();
                MessageBox.Show($"✓ 内存已初始化为 {memorySize} KB\n✓ 集成服务已更新\n✓ 自动分配定时器运行中", "初始化成功",
                               MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("⚠ 请输入有效的内存大小（大于0的整数）", "输入错误",
                               MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnAllocate_Click(object sender, RoutedEventArgs e)
        {
            if (allocationService == null)
            {
                MessageBox.Show("⚠ 请先初始化内存", "错误", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(txtJobSize.Text, out int jobSize) || jobSize <= 0)
            {
                MessageBox.Show("⚠ 请输入有效的作业大小（大于0的整数）", "输入错误",
                               MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 更新算法设置
            allocationService.CurrentAlgorithm = cmbAlgorithm.SelectedIndex == 0
                ? MemoryAllocationService.AllocationAlgorithm.BestFit
                : MemoryAllocationService.AllocationAlgorithm.FirstFit;

            // 使用接口接收包裹
            string processName = $"作业-{DateTime.Now:HHmmss}";
            bool success = allocationService.ReceivePackage(
                processName,
                jobSize,
                out string processId,
                out string message
            );

            if (success)
            {
                UpdateDisplay();
                txtJobSize.Clear();
                MessageBox.Show(message, "分配成功", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show(message, "分配失败", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnRelease_Click(object sender, RoutedEventArgs e)
        {
            if (allocationService == null || memoryManager == null)
            {
                MessageBox.Show("⚠ 请先初始化内存", "错误", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cmbProcessId.SelectedItem == null)
            {
                MessageBox.Show("⚠ 请选择要释放的进程ID", "选择错误",
                               MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string? processId = cmbProcessId.SelectedItem?.ToString();
            if (processId == null) return;

            // 检查是否正在播放释放动画
            if (_releasingProcesses.Contains(processId))
            {
                MessageBox.Show("⚠ 该进程正在释放中，请稍候", "提示",
                               MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // 找到对应的包裹容器并播放跃出动画
            var block = memoryManager.MemoryBlocks.FirstOrDefault(b => b.ProcessId == processId);
            if (block != null)
            {
                // 标记为正在释放
                _releasingProcesses.Add(processId);

                // 查找对应的Canvas容器
                Canvas? packageContainer = null;
                foreach (UIElement child in memoryCanvas.Children)
                {
                    if (child is Canvas canvas)
                    {
                        // 检查这个Canvas是否包含对应进程ID的标签
                        foreach (UIElement element in canvas.Children)
                        {
                            if (element is TextBlock textBlock && textBlock.Text == processId)
                            {
                                packageContainer = canvas;
                                break;
                            }
                        }
                        if (packageContainer != null) break;
                    }
                }

                if (packageContainer != null)
                {
                    // 播放跃出动画，动画完成后执行实际释放
                    AnimatePackageExit(packageContainer, () =>
                    {
                        // 动画完成后在UI线程执行释放操作
                        Dispatcher.Invoke(() =>
                        {
                            bool success = allocationService.ReleasePackage(processId, out string message);

                            // 从缓存中移除
                            _animatedProcesses.Remove(processId);
                            _releasingProcesses.Remove(processId);

                            if (success)
                            {
                                UpdateDisplay();
                                MessageBox.Show(message, "释放成功", MessageBoxButton.OK, MessageBoxImage.Information);
                            }
                            else
                            {
                                MessageBox.Show(message, "释放失败", MessageBoxButton.OK, MessageBoxImage.Error);
                            }
                        });
                    });
                }
                else
                {
                    // 如果没找到容器，直接释放（不播放动画）
                    _releasingProcesses.Remove(processId);
                    bool success = allocationService.ReleasePackage(processId, out string message);

                    if (success)
                    {
                        _animatedProcesses.Remove(processId);
                        UpdateDisplay();
                        MessageBox.Show(message, "释放成功", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show(message, "释放失败", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                // 进程ID不存在
                MessageBox.Show($"⚠ 进程 {processId} 不存在", "错误",
                               MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnCompact_Click(object sender, RoutedEventArgs e)
        {
            if (memoryManager == null)
            {
                MessageBox.Show("⚠ 请先初始化内存", "错误", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            bool success = memoryManager.CompactMemory(out string message);

            if (success)
            {
                UpdateDisplay();
                MessageBox.Show(message, "内存紧凑完成", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show(message, "提示", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            if (memoryManager == null)
            {
                MessageBox.Show("⚠ 请先初始化内存", "错误", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show("⚠ 确定要重置内存管理器吗？这将清除所有分配记录。\n\n⚠️ 注意：自动分配定时器将继续运行",
                                       "确认重置", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                memoryManager.Reset();
                ClearAnimationCache(); // 清除动画缓存
                UpdateDisplay();
                MessageBox.Show("✓ 内存管理器已重置\n✓ 自动分配定时器仍在运行", "重置完成",
                               MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        /// <summary>
        /// 新增：生成随机订单（调试用：直接生成 Scene2 状态）
        /// </summary>
        private void BtnGenerateOrders_Click(object sender, RoutedEventArgs e)
        {
            if (orderManager == null)
            {
                MessageBox.Show("[!] 订单管理器未初始化", "错误", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(txtOrderCount.Text, out int count) || count <= 0 || count > 20)
            {
                MessageBox.Show("[!] 请输入有效的订单数量（1-20）", "输入错误",
                               MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                for (int i = 0; i < count; i++)
                {
                    // 生成订单（默认Scene1）
                    var order = orderManager.GenerateOrder();

                    // 调试模式：直接转为Scene2状态
                    orderManager.UpdateOrderStatus(order.OrderID, OrderStatus.Scene2);

                    txtOrderList.Text += $"[+] 生成订单: {order.Name}, 大小={order.Size}KB, 优先级={order.Priority}, 状态=Scene2\n";
                }

                UpdateOrderDisplay();
                MessageBox.Show($"[+] 成功生成 {count} 个订单（Scene2状态）\n[i] 可以直接进行收货操作", "生成成功",
                               MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"[X] 生成订单失败：{ex.Message}", "错误",
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// 处理Scene2订单 - 收货（分配内存）
        /// </summary>
        private void BtnProcessScene2OrdersAllocation_Click(object sender, RoutedEventArgs e)
        {
            if (integrationService == null)
            {
                MessageBox.Show("[!] 集成服务未初始化", "错误", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = integrationService.ProcessScene2OrdersAllocation();

            txtOrderList.Text += $"\n{new string('=', 60)}\n";
            txtOrderList.Text += result.summary + "\n";
            txtOrderList.Text += $"{new string('=', 60)}\n\n";

            UpdateDisplay();
            UpdateOrderDisplay();

            MessageBox.Show(result.summary, "📦 收货处理结果", MessageBoxButton.OK,
                           result.successCount > 0 ? MessageBoxImage.Information : MessageBoxImage.Warning);
        }

        /// <summary>
        /// 处理Scene2订单 - 发货（释放内存）
        /// </summary>
        private void BtnProcessScene2OrdersRelease_Click(object sender, RoutedEventArgs e)
        {
            if (integrationService == null || orderManager == null)
            {
                MessageBox.Show("[!] 集成服务未初始化", "错误", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 获取需要释放的订单列表
            var ordersToRelease = integrationService.GetOrdersWithMemory();

            if (ordersToRelease.Count == 0)
            {
                MessageBox.Show("[i] 当前没有已分配内存的 Scene2 订单需要释放", "提示",
                               MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // 批量释放，带动画效果
            ProcessOrdersReleaseWithAnimation(ordersToRelease);
        }

        /// <summary>
        /// 批量释放订单并播放动画
        /// </summary>
        private async void ProcessOrdersReleaseWithAnimation(List<(Order order, string processId)> ordersToRelease)
        {
            int successCount = 0;
            int failCount = 0;
            var messages = new List<string>();

            foreach (var (order, processId) in ordersToRelease)
            {
                // 标记为正在释放
                _releasingProcesses.Add(processId);

                // 查找对应的Canvas容器
                Canvas? packageContainer = null;
                await Dispatcher.InvokeAsync(() =>
                {
                    foreach (UIElement child in memoryCanvas.Children)
                    {
                        if (child is Canvas canvas)
                        {
                            foreach (UIElement element in canvas.Children)
                            {
                                if (element is TextBlock textBlock && textBlock.Text == processId)
                                {
                                    packageContainer = canvas;
                                    break;
                                }
                            }
                            if (packageContainer != null) break;
                        }
                    }
                });

                if (packageContainer != null)
                {
                    // 使用 TaskCompletionSource 等待动画完成
                    var tcs = new TaskCompletionSource<bool>();

                    await Dispatcher.InvokeAsync(() =>
                    {
                        AnimatePackageExit(packageContainer, () => tcs.SetResult(true));
                    });

                    // 等待动画完成
                    await tcs.Task;

                    // 等待一小段时间，让视觉效果更流畅
                    await Task.Delay(50);
                }

                // 执行实际释放
                bool success = false;
                string message = "";

                await Dispatcher.InvokeAsync(() =>
                {
                    success = integrationService.ReleaseMemoryForOrder(order.OrderID, out message);

                    if (success)
                    {
                        successCount++;
                        messages.Add($"[+] 订单 {order.OrderID}: 释放成功 → Scene3");
                        _animatedProcesses.Remove(processId);
                    }
                    else
                    {
                        failCount++;
                        messages.Add($"[X] 订单 {order.OrderID}: {message}");
                    }

                    _releasingProcesses.Remove(processId);
                });
            }

            // 更新显示
            await Dispatcher.InvokeAsync(() =>
            {
                string summary = "========== 📤 发货处理结果 ==========\n" +
                               $"[+] 成功发货: {successCount} 个订单\n" +
                               $"[X] 发货失败: {failCount} 个订单\n" +
                               "------------------------------\n" +
                               "[*] 详细信息:\n" +
                               string.Join("\n", messages) +
                               "\n" +
                               "[>] 订单状态已更新: Scene2 → Scene3\n" +
                               "==============================";

                txtOrderList.Text += $"\n{new string('=', 60)}\n";
                txtOrderList.Text += summary + "\n";
                txtOrderList.Text += $"{new string('=', 60)}\n\n";

                UpdateDisplay();
                UpdateOrderDisplay();

                MessageBox.Show(summary, "📤 发货处理结果", MessageBoxButton.OK,
                               successCount > 0 ? MessageBoxImage.Information : MessageBoxImage.Warning);
            });
        }

        /// <summary>
        /// 公开接口：批量接受 Scene2 状态的货物（调试用）
        /// 外部系统可以调用此方法批量处理 Scene2 订单
        /// </summary>
        public (int successCount, int failCount, string summary) ReceiveScene2Orders()
        {
            if (integrationService == null)
            {
                return (0, 0, "[X] 集成服务未初始化");
            }

            var result = integrationService.ProcessScene2OrdersAllocation();

            Dispatcher.Invoke(() => {
                UpdateDisplay();
                UpdateOrderDisplay();
            });

            return result;
        }

        /// <summary>
        /// 公开接口：批量发货 Scene2 订单（调试用）
        /// </summary>
        public (int successCount, int failCount, string summary) ReleaseScene2Orders()
        {
            if (integrationService == null)
            {
                return (0, 0, "[X] 集成服务未初始化");
            }

            var result = integrationService.ProcessScene2OrdersRelease();

            Dispatcher.Invoke(() => {
                UpdateDisplay();
                UpdateOrderDisplay();
            });

            return result;
        }

        /// <summary>
        /// 公开接口：模拟生成 Scene2 订单（调试用）
        /// </summary>
        public List<Order> GenerateScene2Orders(int count)
        {
            if (orderManager == null || count <= 0 || count > 50)
            {
                return new List<Order>();
            }

            var generatedOrders = new List<Order>();

            for (int i = 0; i < count; i++)
            {
                var order = orderManager.GenerateOrder();
                orderManager.UpdateOrderStatus(order.OrderID, OrderStatus.Scene2);
                generatedOrders.Add(order);
            }

            Dispatcher.Invoke(() => UpdateOrderDisplay());

            return generatedOrders;
        }

        /// <summary>
        /// 新增：更新订单显示
        /// </summary>
        private void UpdateOrderDisplay()
        {
            if (orderManager == null) return;

            var scene2Orders = orderManager.GetOrdersByScene(OrderStatus.Scene2);
            var scene3Orders = orderManager.GetOrdersByScene(OrderStatus.Scene3);

            // 分离已分配和未分配内存的 Scene2 订单
            int scene2WithMemory = 0;
            int scene2WithoutMemory = 0;

            if (integrationService != null)
            {
                var ordersWithMemory = integrationService.GetOrdersWithMemory();
                scene2WithMemory = ordersWithMemory.Count;
                scene2WithoutMemory = scene2Orders.Count - scene2WithMemory;
            }

            string orderStatus = "\n========== 订单状态统计 ==========\n";
            orderStatus += $"[*] Scene2 (待收货): {scene2WithoutMemory} 个\n";
            orderStatus += $"[+] Scene2 (已收货): {scene2WithMemory} 个\n";
            orderStatus += $"[>] Scene3 (已发货): {scene3Orders.Count} 个\n";
            orderStatus += "====================================\n";

            // 在详细信息中显示集成统计
            if (integrationService != null)
            {
                txtMemoryDetails.Text = integrationService.GetIntegrationStatistics() + "\n\n" +
                                       orderStatus + "\n" +
                                       memoryManager?.GetMemoryStatistics();
            }
        }

        private void UpdateDisplay()
        {
            if (memoryManager == null) return;

            UpdateStatistics();
            UpdateProcessIdComboBox();
            UpdateMemoryVisualization();
            UpdateOrderDisplay();
        }

        private void UpdateStatistics()
        {
            if (memoryManager == null) return;

            lblTotalMemory.Text = $"{memoryManager.TotalMemorySize} KB";
            lblAllocatedMemory.Text = $"{memoryManager.AllocatedMemory} KB";
            lblFreeMemory.Text = $"{memoryManager.FreeMemory} KB";

            double utilization = memoryManager.TotalMemorySize > 0
                ? (double)memoryManager.AllocatedMemory / memoryManager.TotalMemorySize * 100
                : 0;
            lblUtilization.Text = $"{utilization:F1}%";

            lblFragmentCount.Text = memoryManager.GetFragmentCount().ToString();
        }

        private void UpdateProcessIdComboBox()
        {
            if (memoryManager == null) return;

            cmbProcessId.Items.Clear();
            var processIds = memoryManager.GetAllocatedProcessIds();
            foreach (var processId in processIds)
            {
                cmbProcessId.Items.Add(processId);
            }
        }

        private void UpdateMemoryVisualization()
        {
            if (memoryManager == null) return;

            memoryCanvas.Children.Clear();

            if (memoryManager.TotalMemorySize == 0) return;

            memoryCanvas.Width = canvasWidth;

            double scale = canvasWidth / memoryManager.TotalMemorySize;
            double currentX = 0;

            var shelfBase = new Rectangle
            {
                Width = canvasWidth,
                Height = 8,
                Fill = new LinearGradientBrush(
                    Color.FromRgb(158, 158, 158),
                    Color.FromRgb(117, 117, 117),
                    90)
            };
            Canvas.SetLeft(shelfBase, 0);
            Canvas.SetTop(shelfBase, SHELF_HEIGHT + 20);
            memoryCanvas.Children.Add(shelfBase);

            foreach (var block in memoryManager.MemoryBlocks.OrderBy(b => b.StartAddress))
            {
                double blockWidth = block.Size * scale;

                if (blockWidth < 2) continue;

                DrawShelfPackage(currentX, blockWidth, block);

                currentX += blockWidth;
            }

            AddAddressRuler();
        }

        /// <summary>
        /// 绘制货架式包裹（3D效果 + 动画）
        /// </summary>
        private void DrawShelfPackage(double x, double width, Models.MemoryBlock block)
        {
            bool isAllocated = block.IsAllocated;

            Color mainColor = isAllocated ?
                Color.FromRgb(244, 67, 54) :
                Color.FromRgb(76, 175, 80);

            Color darkColor = isAllocated ?
                Color.FromRgb(198, 40, 40) :
                Color.FromRgb(46, 125, 50);

            Color lightColor = isAllocated ?
                Color.FromRgb(255, 138, 128) :
                Color.FromRgb(165, 214, 167);

            // 创建容器用于动画
            var packageContainer = new Canvas
            {
                Width = width + SHELF_DEPTH,
                Height = SHELF_HEIGHT + 20 + SHELF_DEPTH
            };
            Canvas.SetLeft(packageContainer, x - SHELF_DEPTH);
            Canvas.SetTop(packageContainer, 0);

            // 1. 绘制包裹顶部（3D效果 - 顶面）
            var topFace = new Polygon
            {
                Points = new PointCollection
                {
                    new Point(SHELF_DEPTH, 20),
                    new Point(SHELF_DEPTH + width, 20),
                    new Point(width, 20 - SHELF_DEPTH),
                    new Point(0, 20 - SHELF_DEPTH)
                },
                Fill = new SolidColorBrush(lightColor),
                Stroke = new SolidColorBrush(darkColor),
                StrokeThickness = 1
            };
            packageContainer.Children.Add(topFace);

            // 2. 绘制包裹正面（主体）
            var frontFace = new Rectangle
            {
                Width = width,
                Height = SHELF_HEIGHT,
                Fill = new LinearGradientBrush(mainColor, darkColor, 45),
                Stroke = new SolidColorBrush(darkColor),
                StrokeThickness = 2,
                RadiusX = 3,
                RadiusY = 3
            };

            frontFace.Effect = new System.Windows.Media.Effects.DropShadowEffect
            {
                BlurRadius = 8,
                ShadowDepth = 3,
                Direction = 315,
                Color = Colors.Black,
                Opacity = 0.3
            };

            Canvas.SetLeft(frontFace, SHELF_DEPTH);
            Canvas.SetTop(frontFace, 20);
            packageContainer.Children.Add(frontFace);

            // 3. 绘制包裹侧面（3D效果 - 右侧面）
            if (width > 10)
            {
                var rightFace = new Polygon
                {
                    Points = new PointCollection
                    {
                        new Point(SHELF_DEPTH + width, 20),
                        new Point(SHELF_DEPTH + width, 20 + SHELF_HEIGHT),
                        new Point(width, 20 + SHELF_HEIGHT - SHELF_DEPTH),
                        new Point(width, 20 - SHELF_DEPTH)
                    },
                    Fill = new SolidColorBrush(darkColor),
                    Stroke = new SolidColorBrush(darkColor),
                    StrokeThickness = 1,
                    Opacity = 0.7
                };
                packageContainer.Children.Add(rightFace);
            }

            // 4. 添加包裹装饰（胶带效果）
            if (width > 30)
            {
                var tape1 = new Rectangle
                {
                    Width = width - 10,
                    Height = 3,
                    Fill = new SolidColorBrush(Color.FromArgb(100, 255, 235, 59)),
                    RadiusX = 1,
                    RadiusY = 1
                };
                Canvas.SetLeft(tape1, SHELF_DEPTH + 5);
                Canvas.SetTop(tape1, 30);
                packageContainer.Children.Add(tape1);

                var tape2 = new Rectangle
                {
                    Width = 3,
                    Height = SHELF_HEIGHT - 20,
                    Fill = new SolidColorBrush(Color.FromArgb(100, 255, 235, 59)),
                    RadiusX = 1,
                    RadiusY = 1
                };
                Canvas.SetLeft(tape2, SHELF_DEPTH + width / 2);
                Canvas.SetTop(tape2, 30);
                packageContainer.Children.Add(tape2);
            }

            // 5. 添加包裹标签（进程ID/状态）
            if (width > 40)
            {
                var labelBg = new Rectangle
                {
                    Width = Math.Min(width - 10, 80),
                    Height = 25,
                    Fill = Brushes.White,
                    Stroke = new SolidColorBrush(darkColor),
                    StrokeThickness = 1,
                    RadiusX = 2,
                    RadiusY = 2,
                    Opacity = 0.95
                };
                Canvas.SetLeft(labelBg, SHELF_DEPTH + (width - labelBg.Width) / 2);
                Canvas.SetTop(labelBg, 50);
                packageContainer.Children.Add(labelBg);

                var labelText = new TextBlock
                {
                    Text = isAllocated ? (block.ProcessId ?? "??") : "空闲",
                    FontSize = 11,
                    FontWeight = FontWeights.Bold,
                    Foreground = new SolidColorBrush(darkColor),
                    TextAlignment = TextAlignment.Center
                };

                labelText.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                Canvas.SetLeft(labelText, SHELF_DEPTH + (width - labelText.DesiredSize.Width) / 2);
                Canvas.SetTop(labelText, 55);
                packageContainer.Children.Add(labelText);
            }

            // 6. 添加大小标签
            if (width > 50)
            {
                var sizeLabel = new TextBlock
                {
                    Text = $"{block.Size} KB",
                    FontSize = 10,
                    Foreground = Brushes.White,
                    FontWeight = FontWeights.Bold
                };

                sizeLabel.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                Canvas.SetLeft(sizeLabel, SHELF_DEPTH + (width - sizeLabel.DesiredSize.Width) / 2);
                Canvas.SetTop(sizeLabel, 85);
                packageContainer.Children.Add(sizeLabel);
            }

            // 7. 添加包裹图标emoji
            if (width > 35)
            {
                var packageIcon = new TextBlock
                {
                    Text = isAllocated ? "📮" : "📦",
                    FontSize = width > 60 ? 20 : 14
                };
                packageIcon.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                Canvas.SetLeft(packageIcon, SHELF_DEPTH + (width - packageIcon.DesiredSize.Width) / 2);
                Canvas.SetTop(packageIcon, 25);
                packageContainer.Children.Add(packageIcon);
            }

            // 8. 添加地址范围标签（在货架下方）
            if (width > 60)
            {
                var addressLabel = new TextBlock
                {
                    Text = $"[{block.StartAddress}-{block.EndAddress}]",
                    FontSize = 9,
                    Foreground = new SolidColorBrush(Color.FromRgb(97, 97, 97)),
                    FontWeight = FontWeights.Medium
                };

                addressLabel.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                Canvas.SetLeft(addressLabel, SHELF_DEPTH + (width - addressLabel.DesiredSize.Width) / 2);
                Canvas.SetTop(addressLabel, SHELF_HEIGHT + 32);
                packageContainer.Children.Add(addressLabel);
            }

            // 添加到画布
            memoryCanvas.Children.Add(packageContainer);

            // 🎬 添加动画效果（只对已分配的包裹）
            if (isAllocated && !string.IsNullOrEmpty(block.ProcessId))
            {
                // 检查这个进程是否是新分配的（通过缓存判断）
                if (!_animatedProcesses.Contains(block.ProcessId))
                {
                    _animatedProcesses.Add(block.ProcessId);
                    AnimatePackageEntry(packageContainer);
                }
            }
        }

        // 缓存已经播放过动画的进程ID
        private readonly HashSet<string> _animatedProcesses = new HashSet<string>();

        // 缓存正在释放动画的进程ID，避免重复触发
        private readonly HashSet<string> _releasingProcesses = new HashSet<string>();

        /// <summary>
        /// 包裹跃入动画
        /// </summary>
        private void AnimatePackageEntry(Canvas packageContainer)
        {
            // 创建变换组
            var translateTransform = new TranslateTransform();
            var scaleTransform = new ScaleTransform(1, 1);
            var transformGroup = new TransformGroup();
            transformGroup.Children.Add(scaleTransform);
            transformGroup.Children.Add(translateTransform);

            packageContainer.RenderTransform = transformGroup;
            packageContainer.RenderTransformOrigin = new Point(0.5, 0.5);

            // 创建组合动画
            var storyboard = new System.Windows.Media.Animation.Storyboard();

            // 1. 从上方跃入的动画（Y轴位移）
            var slideAnimation = new System.Windows.Media.Animation.DoubleAnimation
            {
                From = -150,  // 从上方150像素开始
                To = 0,
                Duration = TimeSpan.FromMilliseconds(600),
                EasingFunction = new System.Windows.Media.Animation.BounceEase
                {
                    Bounces = 2,
                    Bounciness = 3
                }
            };
            System.Windows.Media.Animation.Storyboard.SetTarget(slideAnimation, packageContainer);
            System.Windows.Media.Animation.Storyboard.SetTargetProperty(slideAnimation,
                new PropertyPath("(UIElement.RenderTransform).(TransformGroup.Children)[1].(TranslateTransform.Y)"));
            storyboard.Children.Add(slideAnimation);

            // 2. 透明度动画（淡入）
            var opacityAnimation = new System.Windows.Media.Animation.DoubleAnimation
            {
                From = 0,
                To = 1,
                Duration = TimeSpan.FromMilliseconds(400)
            };
            System.Windows.Media.Animation.Storyboard.SetTarget(opacityAnimation, packageContainer);
            System.Windows.Media.Animation.Storyboard.SetTargetProperty(opacityAnimation,
                new PropertyPath(UIElement.OpacityProperty));
            storyboard.Children.Add(opacityAnimation);

            // 3. 缩放动画（从小到大 - X轴）
            var scaleXAnimation = new System.Windows.Media.Animation.DoubleAnimation
            {
                From = 0.5,
                To = 1.0,
                Duration = TimeSpan.FromMilliseconds(500),
                EasingFunction = new System.Windows.Media.Animation.ElasticEase
                {
                    Oscillations = 1,
                    Springiness = 3
                }
            };
            System.Windows.Media.Animation.Storyboard.SetTarget(scaleXAnimation, packageContainer);
            System.Windows.Media.Animation.Storyboard.SetTargetProperty(scaleXAnimation,
                new PropertyPath("(UIElement.RenderTransform).(TransformGroup.Children)[0].(ScaleTransform.ScaleX)"));
            storyboard.Children.Add(scaleXAnimation);

            // 4. 缩放动画（从小到大 - Y轴）
            var scaleYAnimation = new System.Windows.Media.Animation.DoubleAnimation
            {
                From = 0.5,
                To = 1.0,
                Duration = TimeSpan.FromMilliseconds(500),
                EasingFunction = new System.Windows.Media.Animation.ElasticEase
                {
                    Oscillations = 1,
                    Springiness = 3
                }
            };
            System.Windows.Media.Animation.Storyboard.SetTarget(scaleYAnimation, packageContainer);
            System.Windows.Media.Animation.Storyboard.SetTargetProperty(scaleYAnimation,
                new PropertyPath("(UIElement.RenderTransform).(TransformGroup.Children)[0].(ScaleTransform.ScaleY)"));
            storyboard.Children.Add(scaleYAnimation);

            // 播放动画
            storyboard.Begin();
        }

        /// <summary>
        /// 包裹跃出动画（释放时）
        /// </summary>
        private void AnimatePackageExit(Canvas packageContainer, Action onComplete)
        {
            // 创建变换组
            var translateTransform = new TranslateTransform();
            var scaleTransform = new ScaleTransform(1, 1);
            var transformGroup = new TransformGroup();
            transformGroup.Children.Add(scaleTransform);
            transformGroup.Children.Add(translateTransform);

            packageContainer.RenderTransform = transformGroup;
            packageContainer.RenderTransformOrigin = new Point(0.5, 0.5);

            // 创建组合动画
            var storyboard = new System.Windows.Media.Animation.Storyboard();

            // 1. 向上跃出的动画（Y轴位移）
            var slideAnimation = new System.Windows.Media.Animation.DoubleAnimation
            {
                From = 0,
                To = -100,  // 向上跃出100像素
                Duration = TimeSpan.FromMilliseconds(400),
                EasingFunction = new System.Windows.Media.Animation.QuadraticEase
                {
                    EasingMode = System.Windows.Media.Animation.EasingMode.EaseIn
                }
            };
            System.Windows.Media.Animation.Storyboard.SetTarget(slideAnimation, packageContainer);
            System.Windows.Media.Animation.Storyboard.SetTargetProperty(slideAnimation,
                new PropertyPath("(UIElement.RenderTransform).(TransformGroup.Children)[1].(TranslateTransform.Y)"));
            storyboard.Children.Add(slideAnimation);

            // 2. 透明度动画（淡出）
            var opacityAnimation = new System.Windows.Media.Animation.DoubleAnimation
            {
                From = 1,
                To = 0,
                Duration = TimeSpan.FromMilliseconds(400)
            };
            System.Windows.Media.Animation.Storyboard.SetTarget(opacityAnimation, packageContainer);
            System.Windows.Media.Animation.Storyboard.SetTargetProperty(opacityAnimation,
                new PropertyPath(UIElement.OpacityProperty));
            storyboard.Children.Add(opacityAnimation);

            // 3. 缩放动画（从大到小 - X轴）
            var scaleXAnimation = new System.Windows.Media.Animation.DoubleAnimation
            {
                From = 1.0,
                To = 0.5,
                Duration = TimeSpan.FromMilliseconds(400),
                EasingFunction = new System.Windows.Media.Animation.QuadraticEase
                {
                    EasingMode = System.Windows.Media.Animation.EasingMode.EaseIn
                }
            };
            System.Windows.Media.Animation.Storyboard.SetTarget(scaleXAnimation, packageContainer);
            System.Windows.Media.Animation.Storyboard.SetTargetProperty(scaleXAnimation,
                new PropertyPath("(UIElement.RenderTransform).(TransformGroup.Children)[0].(ScaleTransform.ScaleX)"));
            storyboard.Children.Add(scaleXAnimation);

            // 4. 缩放动画（从大到小 - Y轴）
            var scaleYAnimation = new System.Windows.Media.Animation.DoubleAnimation
            {
                From = 1.0,
                To = 0.5,
                Duration = TimeSpan.FromMilliseconds(400),
                EasingFunction = new System.Windows.Media.Animation.QuadraticEase
                {
                    EasingMode = System.Windows.Media.Animation.EasingMode.EaseIn
                }
            };
            System.Windows.Media.Animation.Storyboard.SetTarget(scaleYAnimation, packageContainer);
            System.Windows.Media.Animation.Storyboard.SetTargetProperty(scaleYAnimation,
                new PropertyPath("(UIElement.RenderTransform).(TransformGroup.Children)[0].(ScaleTransform.ScaleY)"));
            storyboard.Children.Add(scaleYAnimation);

            // 动画完成后的回调
            storyboard.Completed += (s, e) => onComplete?.Invoke();

            // 播放动画
            storyboard.Begin();
        }

        /// <summary>
        /// 清除动画缓存（在重置内存时调用）
        /// </summary>
        private void ClearAnimationCache()
        {
            _animatedProcesses.Clear();
            _releasingProcesses.Clear();
        }

        private void AddAddressRuler()
        {
            if (memoryManager == null) return;

            double scale = canvasWidth / memoryManager.TotalMemorySize;
            int step = CalculateRulerStep(memoryManager.TotalMemorySize);

            var rulerLine = new Line
            {
                X1 = 0,
                Y1 = 8,
                X2 = canvasWidth,
                Y2 = 8,
                Stroke = new SolidColorBrush(Color.FromRgb(158, 158, 158)),
                StrokeThickness = 2
            };
            memoryCanvas.Children.Add(rulerLine);

            for (int addr = 0; addr <= memoryManager.TotalMemorySize; addr += step)
            {
                double x = addr * scale;

                var tick = new Line
                {
                    X1 = x,
                    Y1 = 2,
                    X2 = x,
                    Y2 = 14,
                    Stroke = new SolidColorBrush(Color.FromRgb(97, 97, 97)),
                    StrokeThickness = 2
                };
                memoryCanvas.Children.Add(tick);

                var addrLabel = new TextBlock
                {
                    Text = addr.ToString(),
                    FontSize = 10,
                    Foreground = new SolidColorBrush(Color.FromRgb(66, 66, 66)),
                    FontWeight = FontWeights.Bold
                };

                addrLabel.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                Canvas.SetLeft(addrLabel, x - addrLabel.DesiredSize.Width / 2);
                Canvas.SetTop(addrLabel, -8);
                memoryCanvas.Children.Add(addrLabel);
            }

            var unitLabel = new TextBlock
            {
                Text = "(地址单位: KB)",
                FontSize = 9,
                Foreground = new SolidColorBrush(Color.FromRgb(117, 117, 117)),
                FontStyle = FontStyles.Italic
            };
            Canvas.SetLeft(unitLabel, canvasWidth - 100);
            Canvas.SetTop(unitLabel, -8);
            memoryCanvas.Children.Add(unitLabel);
        }

        /// <summary>
        /// 计算刻度尺步长
        /// </summary>
        private int CalculateRulerStep(int totalSize)
        {
            if (totalSize <= 100) return 10;
            if (totalSize <= 500) return 50;
            if (totalSize <= 1000) return 100;
            if (totalSize <= 2000) return 200;
            if (totalSize <= 5000) return 500;
            return 1000;
        }

        private void MemoryManagementView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Tab)
            {
                e.Handled = true;

                var now = DateTime.Now;

                if ((now - lastTabPressTime).TotalMilliseconds > TAB_TIMEOUT_MS)
                {
                    tabPressCount = 1;
                }
                else
                {
                    tabPressCount++;
                }

                lastTabPressTime = now;

                if (tabPressCount >= TAB_PRESS_THRESHOLD)
                {
                    tabPressCount = 0;
                    ShowDebugTestDialog();
                }
            }
        }

        private void ShowDebugTestDialog()
        {
            MessageBox.Show(
                "🔧 调试功能已简化\n\n" +
                "当前可用功能：\n" +
                "1. 生成Scene2订单（调试用）\n" +
                "2. 批量收货操作\n" +
                "3. 批量发货操作\n\n" +
                "使用UI按钮进行操作",
                "调试模式",
                MessageBoxButton.OK,
                MessageBoxImage.Information
            );
        }

        /// <summary>
        /// 清理资源
        /// </summary>
        public void Cleanup()
        {
            StopAutoAllocationTimer();

            if (allocationService != null)
            {
                allocationService.PackageStatusChanged -= OnPackageStatusChanged;
            }
        }

        /// <summary>
        /// 控件卸载时清理资源
        /// </summary>
        private void MemoryManagementView_Unloaded(object sender, RoutedEventArgs e)
        {
            Cleanup();
        }
    }
}