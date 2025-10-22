using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MyWpfApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // 🆕 添加 View 实例缓存，实现单例模式
        private Views.MemoryManagementView? _memoryManagementViewInstance;
        private Views.BankerAlgorithmView? _bankerAlgorithmViewInstance;
        private StackPanel? _processSchedulingPanelInstance;
        private StackPanel? _diskSchedulingPanelInstance;
        private StackPanel? _philosopherDiningPanelInstance;
        private UserControl? _daemonProcessPanelInstance; // 🆕 守护进程面板实例

        public MainWindow()
        {
            InitializeComponent();
            UpdateStatus("系统已启动，等待用户操作");
        }

        private void UpdateStatus(string message)
        {
            StatusText.Text = $"状态: {message}";
        }

        private void ClearContentArea()
        {
            ContentArea.Children.Clear();
        }

        private void BtnProcessScheduling_Click(object sender, RoutedEventArgs e)
        {
            UpdateStatus("进入进程调度模块");
            ClearContentArea();
            
            // 🆕 使用缓存实例，如果不存在则创建
            if (_processSchedulingPanelInstance == null)
            {
                _processSchedulingPanelInstance = CreateProcessSchedulingPanel();
            }
            ContentArea.Children.Add(_processSchedulingPanelInstance);
        }

        private void BtnMemoryManagement_Click(object sender, RoutedEventArgs e)
        {
            UpdateStatus("进入内存管理模块");
            ClearContentArea();
            
            // 🆕 使用缓存实例，如果不存在则创建
            if (_memoryManagementViewInstance == null)
            {
                _memoryManagementViewInstance = new Views.MemoryManagementView();
            }
            ContentArea.Children.Add(_memoryManagementViewInstance);
        }

        private void BtnBankerAlgorithm_Click(object sender, RoutedEventArgs e)
        {
            UpdateStatus("进入银行家算法模块");
            ClearContentArea();
            
            // 🆕 使用缓存实例，如果不存在则创建
            if (_bankerAlgorithmViewInstance == null)
            {
                _bankerAlgorithmViewInstance = new Views.BankerAlgorithmView();
            }
            ContentArea.Children.Add(_bankerAlgorithmViewInstance);
        }

        private void BtnDiskScheduling_Click(object sender, RoutedEventArgs e)
        {
            UpdateStatus("进入磁盘调度模块");
            ClearContentArea();
            
            // 🆕 使用缓存实例，如果不存在则创建
            if (_diskSchedulingPanelInstance == null)
            {
                _diskSchedulingPanelInstance = CreateDiskSchedulingPanel();
            }
            ContentArea.Children.Add(_diskSchedulingPanelInstance);
        }

        private void BtnPhilosopherDining_Click(object sender, RoutedEventArgs e)
        {
            UpdateStatus("进入哲学家进餐问题模块");
            ClearContentArea();
            
            // 🆕 使用缓存实例，如果不存在则创建
            if (_philosopherDiningPanelInstance == null)
            {
                _philosopherDiningPanelInstance = CreatePhilosopherDiningPanel();
            }
            ContentArea.Children.Add(_philosopherDiningPanelInstance);
        }

        /// <summary>
        /// 🆕 守护进程管理模块
        /// </summary>
        private void BtnDaemonProcess_Click(object sender, RoutedEventArgs e)
        {
            UpdateStatus("进入守护进程管理模块");
            ClearContentArea();
            
            // 使用缓存实例，如果不存在则创建
            if (_daemonProcessPanelInstance == null)
            {
                _daemonProcessPanelInstance = new Views.DaemonProcessPanel();
            }
            ContentArea.Children.Add(_daemonProcessPanelInstance);
        }

        private void BtnSettings_Click(object sender, RoutedEventArgs e)
        {
            UpdateStatus("打开设置");
            MessageBox.Show("设置功能将在后续版本中实现", "设置", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnAbout_Click(object sender, RoutedEventArgs e)
        {
            UpdateStatus("显示关于信息");
            MessageBox.Show("操作系统算法模拟器 v2.1\n\n包含以下功能模块：\n• 进程调度（动态优先级）\n• 内存管理（动态分区算法 + 订单集成）\n• 银行家算法（死锁避免）\n• 磁盘调度算法\n• 哲学家进餐问题\n• 守护进程管理（🆕 新增）\n\n🆕 特性：\n• 保持模块状态，切换页面不丢失数据\n• 订单-内存集成管理\n• 货架式内存可视化\n• 动画效果支持\n• 守护进程监控与管理", 
                           "关于", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        #region 创建各模块界面的方法

        private StackPanel CreateProcessSchedulingPanel()
        {
            var panel = new StackPanel { Margin = new Thickness(20) };
            
            // 标题
            var title = new TextBlock
            {
                Text = "进程调度 - 动态优先级算法",
                FontSize = 24,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(44, 62, 80)),
                Margin = new Thickness(0, 0, 0, 20)
            };
            panel.Children.Add(title);

            // 控制面板
            var controlPanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 20) };
            
            var addProcessBtn = new Button
            {
                Content = "添加进程",
                Padding = new Thickness(15, 8, 15, 8),
                Margin = new Thickness(0, 0, 10, 0),
                Background = new SolidColorBrush(Color.FromRgb(52, 152, 219)),
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                Cursor = Cursors.Hand
            };
            
            var startSchedulingBtn = new Button
            {
                Content = "开始调度",
                Padding = new Thickness(15, 8, 15, 8),
                Margin = new Thickness(0, 0, 10, 0),
                Background = new SolidColorBrush(Color.FromRgb(46, 204, 113)),
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                Cursor = Cursors.Hand
            };
            
            var resetBtn = new Button
            {
                Content = "重置",
                Padding = new Thickness(15, 8, 15, 8),
                Background = new SolidColorBrush(Color.FromRgb(231, 76, 60)),
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                Cursor = Cursors.Hand
            };

            controlPanel.Children.Add(addProcessBtn);
            controlPanel.Children.Add(startSchedulingBtn);
            controlPanel.Children.Add(resetBtn);
            panel.Children.Add(controlPanel);

            // 进程列表
            var processListTitle = new TextBlock
            {
                Text = "进程列表:",
                FontSize = 16,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 0, 0, 10)
            };
            panel.Children.Add(processListTitle);

            var processListView = new ListView
            {
                Height = 200,
                Margin = new Thickness(0, 0, 0, 20)
            };
            panel.Children.Add(processListView);

            // 调度结果
            var resultTitle = new TextBlock
            {
                Text = "调度结果:",
                FontSize = 16,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 0, 0, 10)
            };
            panel.Children.Add(resultTitle);

            var resultTextBox = new TextBox
            {
                Height = 150,
                IsReadOnly = true,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Background = new SolidColorBrush(Color.FromRgb(248, 249, 250))
            };
            panel.Children.Add(resultTextBox);

            return panel;
        }

        private StackPanel CreateMemoryManagementPanel()
        {
            var panel = new StackPanel { Margin = new Thickness(20) };
            
            var title = new TextBlock
            {
                Text = "内存管理 - 动态分区算法",
                FontSize = 24,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(44, 62, 80)),
                Margin = new Thickness(0, 0, 0, 20)
            };
            panel.Children.Add(title);

            // 内存初始化面板
            var initPanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 20) };
            
            initPanel.Children.Add(new TextBlock { Text = "内存大小:", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) });
            var memorySizeTextBox = new TextBox { Width = 100, Margin = new Thickness(0, 0, 10, 0), Text = "1024" };
            initPanel.Children.Add(memorySizeTextBox);
            
            var initMemoryBtn = new Button
            {
                Content = "初始化内存",
                Padding = new Thickness(15, 8, 15, 8),
                Background = new SolidColorBrush(Color.FromRgb(52, 152, 219)),
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                Cursor = Cursors.Hand
            };
            initPanel.Children.Add(initMemoryBtn);
            
            panel.Children.Add(initPanel);

            // 作业操作面板
            var jobPanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 20) };
            
            jobPanel.Children.Add(new TextBlock { Text = "作业大小:", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) });
            var jobSizeTextBox = new TextBox { Width = 100, Margin = new Thickness(0, 0, 10, 0) };
            jobPanel.Children.Add(jobSizeTextBox);
            
            var allocateBtn = new Button
            {
                Content = "分配内存",
                Padding = new Thickness(15, 8, 15, 8),
                Margin = new Thickness(0, 0, 10, 0),
                Background = new SolidColorBrush(Color.FromRgb(46, 204, 113)),
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                Cursor = Cursors.Hand
            };
            
            var releaseBtn = new Button
            {
                Content = "释放内存",
                Padding = new Thickness(15, 8, 15, 8),
                Background = new SolidColorBrush(Color.FromRgb(231, 76, 60)),
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                Cursor = Cursors.Hand
            };
            
            jobPanel.Children.Add(allocateBtn);
            jobPanel.Children.Add(releaseBtn);
            panel.Children.Add(jobPanel);

            // 内存状态显示
            var memoryStatusTitle = new TextBlock
            {
                Text = "内存状态:",
                FontSize = 16,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 0, 0, 10)
            };
            panel.Children.Add(memoryStatusTitle);

            var memoryCanvas = new Canvas
            {
                Height = 100,
                Background = new SolidColorBrush(Color.FromRgb(236, 240, 241)),
                Margin = new Thickness(0, 0, 0, 20)
            };
            panel.Children.Add(memoryCanvas);

            return panel;
        }

        private StackPanel CreateBankerAlgorithmPanel()
        {
            var panel = new StackPanel { Margin = new Thickness(20) };
            
            var title = new TextBlock
            {
                Text = "银行家算法 - 死锁避免",
                FontSize = 24,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(44, 62, 80)),
                Margin = new Thickness(0, 0, 0, 20)
            };
            panel.Children.Add(title);

            // 资源配置面板
            var resourcePanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 20) };
            
            resourcePanel.Children.Add(new TextBlock { Text = "资源种类数:", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) });
            var resourceCountTextBox = new TextBox { Width = 80, Margin = new Thickness(0, 0, 10, 0), Text = "3" };
            resourcePanel.Children.Add(resourceCountTextBox);
            
            resourcePanel.Children.Add(new TextBlock { Text = "进程数:", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(20, 0, 10, 0) });
            var processCountTextBox = new TextBox { Width = 80, Margin = new Thickness(0, 0, 10, 0), Text = "5" };
            resourcePanel.Children.Add(processCountTextBox);
            
            var initBtn = new Button
            {
                Content = "初始化系统",
                Padding = new Thickness(15, 8, 15, 8),
                Background = new SolidColorBrush(Color.FromRgb(52, 152, 219)),
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                Cursor = Cursors.Hand
            };
            resourcePanel.Children.Add(initBtn);
            
            panel.Children.Add(resourcePanel);

            // 资源矩阵显示区域
            var matrixTitle = new TextBlock
            {
                Text = "资源分配矩阵:",
                FontSize = 16,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 0, 0, 10)
            };
            panel.Children.Add(matrixTitle);

            var matrixGrid = new Grid
            {
                Height = 200,
                Background = new SolidColorBrush(Color.FromRgb(248, 249, 250)),
                Margin = new Thickness(0, 0, 0, 20)
            };
            panel.Children.Add(matrixGrid);

            // 安全性检查
            var safetyPanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 20) };
            
            var checkSafetyBtn = new Button
            {
                Content = "安全性检查",
                Padding = new Thickness(15, 8, 15, 8),
                Margin = new Thickness(0, 0, 10, 0),
                Background = new SolidColorBrush(Color.FromRgb(46, 204, 113)),
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                Cursor = Cursors.Hand
            };
            
            var requestResourceBtn = new Button
            {
                Content = "资源请求",
                Padding = new Thickness(15, 8, 15, 8),
                Background = new SolidColorBrush(Color.FromRgb(243, 156, 18)),
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                Cursor = Cursors.Hand
            };
            
            safetyPanel.Children.Add(checkSafetyBtn);
            safetyPanel.Children.Add(requestResourceBtn);
            panel.Children.Add(safetyPanel);

            return panel;
        }

        private StackPanel CreateDiskSchedulingPanel()
        {
            var panel = new StackPanel { Margin = new Thickness(20) };
            
            var title = new TextBlock
            {
                Text = "磁盘调度算法",
                FontSize = 24,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(44, 62, 80)),
                Margin = new Thickness(0, 0, 0, 20)
            };
            panel.Children.Add(title);

            // 算法选择面板
            var algorithmPanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 20) };
            
            algorithmPanel.Children.Add(new TextBlock { Text = "选择算法:", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) });
            
            var algorithmComboBox = new ComboBox { Width = 150, Margin = new Thickness(0, 0, 20, 0) };
            algorithmComboBox.Items.Add("FCFS (先来先服务)");
            algorithmComboBox.Items.Add("SSTF (最短寻道时间优先)");
            algorithmComboBox.Items.Add("SCAN (扫描算法)");
            algorithmComboBox.Items.Add("CSCAN (循环扫描算法)");
            algorithmComboBox.SelectedIndex = 0;
            algorithmPanel.Children.Add(algorithmComboBox);
            
            algorithmPanel.Children.Add(new TextBlock { Text = "当前磁头位置:", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) });
            var currentPositionTextBox = new TextBox { Width = 80, Margin = new Thickness(0, 0, 10, 0), Text = "100" };
            algorithmPanel.Children.Add(currentPositionTextBox);
            
            panel.Children.Add(algorithmPanel);

            // 请求序列输入
            var requestPanel = new StackPanel { Margin = new Thickness(0, 0, 0, 20) };
            
            requestPanel.Children.Add(new TextBlock { Text = "磁道请求序列 (用逗号分隔):", FontWeight = FontWeights.Bold, Margin = new Thickness(0, 0, 0, 10) });
            var requestTextBox = new TextBox { Height = 60, Text = "98, 183, 37, 122, 14, 124, 65, 67" };
            requestPanel.Children.Add(requestTextBox);
            
            panel.Children.Add(requestPanel);

            // 控制按钮
            var controlPanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 20) };
            
            var simulateBtn = new Button
            {
                Content = "开始模拟",
                Padding = new Thickness(15, 8, 15, 8),
                Margin = new Thickness(0, 0, 10, 0),
                Background = new SolidColorBrush(Color.FromRgb(46, 204, 113)),
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                Cursor = Cursors.Hand
            };
            
            var clearBtn = new Button
            {
                Content = "清除结果",
                Padding = new Thickness(15, 8, 15, 8),
                Background = new SolidColorBrush(Color.FromRgb(231, 76, 60)),
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                Cursor = Cursors.Hand
            };
            
            controlPanel.Children.Add(simulateBtn);
            controlPanel.Children.Add(clearBtn);
            panel.Children.Add(controlPanel);

            // 结果显示
            var resultTitle = new TextBlock
            {
                Text = "调度结果:",
                FontSize = 16,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 0, 0, 10)
            };
            panel.Children.Add(resultTitle);

            var resultTextBox = new TextBox
            {
                Height = 150,
                IsReadOnly = true,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Background = new SolidColorBrush(Color.FromRgb(248, 249, 250))
            };
            panel.Children.Add(resultTextBox);

            return panel;
        }

        private StackPanel CreatePhilosopherDiningPanel()
        {
            var panel = new StackPanel { Margin = new Thickness(20) };
            
            var title = new TextBlock
            {
                Text = "哲学家进餐问题",
                FontSize = 24,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(44, 62, 80)),
                Margin = new Thickness(0, 0, 0, 20)
            };
            panel.Children.Add(title);

            // 控制面板
            var controlPanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 20) };
            
            controlPanel.Children.Add(new TextBlock { Text = "哲学家数量:", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) });
            var philosopherCountTextBox = new TextBox { Width = 80, Margin = new Thickness(0, 0, 20, 0), Text = "5" };
            controlPanel.Children.Add(philosopherCountTextBox);
            
            var startBtn = new Button
            {
                Content = "开始模拟",
                Padding = new Thickness(15, 8, 15, 8),
                Margin = new Thickness(0, 0, 10, 0),
                Background = new SolidColorBrush(Color.FromRgb(46, 204, 113)),
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                Cursor = Cursors.Hand
            };
            
            var stopBtn = new Button
            {
                Content = "停止模拟",
                Padding = new Thickness(15, 8, 15, 8),
                Background = new SolidColorBrush(Color.FromRgb(231, 76, 60)),
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                Cursor = Cursors.Hand
            };
            
            controlPanel.Children.Add(startBtn);
            controlPanel.Children.Add(stopBtn);
            panel.Children.Add(controlPanel);

            // 哲学家状态显示
            var statusTitle = new TextBlock
            {
                Text = "哲学家状态:",
                FontSize = 16,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 0, 0, 10)
            };
            panel.Children.Add(statusTitle);

            var philosopherCanvas = new Canvas
            {
                Height = 300,
                Background = new SolidColorBrush(Color.FromRgb(248, 249, 250)),
                Margin = new Thickness(0, 0, 0, 20)
            };
            panel.Children.Add(philosopherCanvas);

            // 日志显示
            var logTitle = new TextBlock
            {
                Text = "操作日志:",
                FontSize = 16,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 0, 0, 10)
            };
            panel.Children.Add(logTitle);

            var logTextBox = new TextBox
            {
                Height = 120,
                IsReadOnly = true,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Background = new SolidColorBrush(Color.FromRgb(248, 249, 250))
            };
            panel.Children.Add(logTextBox);

            return panel;
        }

        /// <summary>
        /// 🆕 创建守护进程管理面板
        /// </summary>
        private StackPanel CreateDaemonProcessPanel()
        {
            var panel = new StackPanel { Margin = new Thickness(20) };
            
            // 标题
            var title = new TextBlock
            {
                Text = "守护进程管理 - Daemon Process Management",
                FontSize = 24,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(44, 62, 80)),
                Margin = new Thickness(0, 0, 0, 20)
            };
            panel.Children.Add(title);

            // 描述信息
            var description = new TextBlock
            {
                Text = "守护进程是在后台运行的特殊进程，通常用于执行系统级任务。本模块用于演示守护进程的创建、监控和管理。",
                FontSize = 14,
                Foreground = new SolidColorBrush(Color.FromRgb(97, 97, 97)),
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 0, 20)
            };
            panel.Children.Add(description);

            // 控制面板
            var controlPanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 20) };
            
            var createDaemonBtn = new Button
            {
                Content = "➕ 创建守护进程",
                Padding = new Thickness(15, 8, 15, 8),
                Margin = new Thickness(0, 0, 10, 0),
                Background = new SolidColorBrush(Color.FromRgb(46, 204, 113)),
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                Cursor = Cursors.Hand
            };
            
            var startDaemonBtn = new Button
            {
                Content = "▶️ 启动守护进程",
                Padding = new Thickness(15, 8, 15, 8),
                Margin = new Thickness(0, 0, 10, 0),
                Background = new SolidColorBrush(Color.FromRgb(52, 152, 219)),
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                Cursor = Cursors.Hand
            };
            
            var stopDaemonBtn = new Button
            {
                Content = "⏸️ 停止守护进程",
                Padding = new Thickness(15, 8, 15, 8),
                Margin = new Thickness(0, 0, 10, 0),
                Background = new SolidColorBrush(Color.FromRgb(243, 156, 18)),
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                Cursor = Cursors.Hand
            };
            
            var killDaemonBtn = new Button
            {
                Content = "❌ 终止守护进程",
                Padding = new Thickness(15, 8, 15, 8),
                Background = new SolidColorBrush(Color.FromRgb(231, 76, 60)),
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                Cursor = Cursors.Hand
            };
            
            controlPanel.Children.Add(createDaemonBtn);
            controlPanel.Children.Add(startDaemonBtn);
            controlPanel.Children.Add(stopDaemonBtn);
            controlPanel.Children.Add(killDaemonBtn);
            panel.Children.Add(controlPanel);

            // 守护进程配置面板
            var configPanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 20) };
            
            configPanel.Children.Add(new TextBlock { Text = "进程名称:", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) });
            var processNameTextBox = new TextBox { Width = 150, Margin = new Thickness(0, 0, 20, 0), Text = "DaemonProcess1" };
            configPanel.Children.Add(processNameTextBox);
            
            configPanel.Children.Add(new TextBlock { Text = "执行间隔(秒):", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) });
            var intervalTextBox = new TextBox { Width = 80, Margin = new Thickness(0, 0, 20, 0), Text = "5" };
            configPanel.Children.Add(intervalTextBox);
            
            configPanel.Children.Add(new TextBlock { Text = "优先级:", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) });
            var priorityComboBox = new ComboBox { Width = 100 };
            priorityComboBox.Items.Add("低");
            priorityComboBox.Items.Add("正常");
            priorityComboBox.Items.Add("高");
            priorityComboBox.SelectedIndex = 1;
            configPanel.Children.Add(priorityComboBox);
            
            panel.Children.Add(configPanel);

            // 守护进程列表
            var listTitle = new TextBlock
            {
                Text = "守护进程列表:",
                FontSize = 16,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 0, 0, 10)
            };
            panel.Children.Add(listTitle);

            var daemonListView = new ListView
            {
                Height = 200,
                Margin = new Thickness(0, 0, 0, 20)
            };
            
            // 添加列头
            var gridView = new GridView();
            gridView.Columns.Add(new GridViewColumn { Header = "进程ID", Width = 100 });
            gridView.Columns.Add(new GridViewColumn { Header = "进程名称", Width = 150 });
            gridView.Columns.Add(new GridViewColumn { Header = "状态", Width = 100 });
            gridView.Columns.Add(new GridViewColumn { Header = "优先级", Width = 100 });
            gridView.Columns.Add(new GridViewColumn { Header = "运行时间", Width = 120 });
            gridView.Columns.Add(new GridViewColumn { Header = "CPU使用率", Width = 100 });
            daemonListView.View = gridView;
            
            panel.Children.Add(daemonListView);

            // 监控信息面板
            var monitorPanel = new Grid { Margin = new Thickness(0, 0, 0, 20) };
            monitorPanel.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            monitorPanel.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            
            // 左侧：系统资源监控
            var resourceMonitor = new StackPanel { Margin = new Thickness(0, 0, 10, 0) };
            resourceMonitor.Children.Add(new TextBlock 
            { 
                Text = "系统资源监控:", 
                FontSize = 14, 
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 0, 0, 10)
            });
            
            var resourceTextBox = new TextBox
            {
                Height = 120,
                IsReadOnly = true,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Background = new SolidColorBrush(Color.FromRgb(248, 249, 250)),
                Text = "CPU 使用率: 0%\n内存使用: 0 MB\n活动守护进程: 0\n总守护进程: 0"
            };
            resourceMonitor.Children.Add(resourceTextBox);
            
            Grid.SetColumn(resourceMonitor, 0);
            monitorPanel.Children.Add(resourceMonitor);
            
            // 右侧：操作日志
            var logMonitor = new StackPanel { Margin = new Thickness(10, 0, 0, 0) };
            logMonitor.Children.Add(new TextBlock 
            { 
                Text = "操作日志:", 
                FontSize = 14, 
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 0, 0, 10)
            });
            
            var logTextBox = new TextBox
            {
                Height = 120,
                IsReadOnly = true,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Background = new SolidColorBrush(Color.FromRgb(248, 249, 250)),
                Text = "[系统] 守护进程管理模块已加载\n[提示] 请创建守护进程开始演示"
            };
            logMonitor.Children.Add(logTextBox);
            
            Grid.SetColumn(logMonitor, 1);
            monitorPanel.Children.Add(logMonitor);
            
            panel.Children.Add(monitorPanel);

            // 守护进程特性说明
            var featuresPanel = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(232, 245, 233)),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(16),
                Margin = new Thickness(0, 0, 0, 0)
            };
            
            var featuresStack = new StackPanel();
            featuresStack.Children.Add(new TextBlock
            {
                Text = "💡 守护进程特性：",
                FontSize = 14,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(46, 125, 50)),
                Margin = new Thickness(0, 0, 0, 8)
            });
            
            featuresStack.Children.Add(new TextBlock
            {
                Text = "• 后台运行：守护进程在后台持续运行，不需要用户交互\n" +
                       "• 自动重启：守护进程异常退出后可以自动重启\n" +
                       "• 系统服务：通常执行系统级任务，如日志记录、资源监控等\n" +
                       "• 父进程独立：守护进程的父进程通常是init/systemd（PID=1）\n" +
                       "• 会话脱离：守护进程脱离控制终端，不受会话影响",
                FontSize = 12,
                Foreground = new SolidColorBrush(Color.FromRgb(56, 142, 60)),
                TextWrapping = TextWrapping.Wrap,
                LineHeight = 20
            });
            
            featuresPanel.Child = featuresStack;
            panel.Children.Add(featuresPanel);

            return panel;
        }

        #endregion
    }
}