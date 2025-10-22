# 操作系统算法模拟器 — 项目说明

本项目是一个基于 WPF（.NET 8.0）的操作系统核心算法可视化演示应用，当前已实现“动态分区内存管理”模块，并预留了更多操作系统教学相关模块的扩展位点。

## 技术栈
- 平台与运行时: .NET 8.0（Windows）
- UI 框架: WPF（Windows Presentation Foundation）
- 语言: C#
- 架构: 精简版 MVVM（View 直连轻量逻辑，算法与模型分层）

## 目录结构
```
MyWpfApp/
├── Models/                     # 数据模型层
│   └── MemoryBlock.cs         # 内存块数据模型
├── Algorithms/                 # 算法实现层
│   └── MemoryManager.cs       # 内存管理算法（Best Fit / First Fit / Compact 等）
├── Views/                      # 视图层
│   ├── MemoryManagementView.xaml      # 内存管理界面
│   └── MemoryManagementView.xaml.cs   # 内存管理界面逻辑
├── App.xaml                   # 应用程序资源配置
├── App.xaml.cs               # 应用程序启动与全局异常处理
├── MainWindow.xaml           # 主窗口界面（导航容器）
├── MainWindow.xaml.cs        # 主窗口逻辑（装载各功能模块）
├── AssemblyInfo.cs          # 程序集信息
└── MyWpfApp.csproj          # 项目配置
```

## 模块关系（简述）
- `App.xaml` 启动 -> `MainWindow` 作为容器
- `MainWindow` 动态加载 `Views/MemoryManagementView`
- `MemoryManagementView` 调用 `Algorithms/MemoryManager` 执行算法
- `MemoryManager` 操作 `Models/MemoryBlock` 集合，返回状态到 View 可视化

## 已实现功能
- 动态内存分配
  - 最佳适应 Best Fit
  - 首次适应 First Fit
- 内存释放与相邻空闲块合并（减少碎片）
- 内存紧凑（Compact）：将已分配块向低地址侧整理，形成大块连续空闲
- 可视化展示：
  - 3D 货架风格的内存块（绿色=空闲，红色=已分配）
  - 进程/包裹标签与地址范围
  - 标尺与单位（KB）
- 统计信息：总内存、已用、空闲、利用率、碎片个数
- 键盘隐藏功能：连续按 3 次 Tab（2 秒内）可打开调试/演示入口

## 视图与交互（`MemoryManagementView`）
- 按钮操作
  - 初始化内存：输入容量（KB）并创建 `MemoryManager`
  - 分配：选择算法（Best/First），输入作业大小进行分配
  - 释放：从下拉框中选择一个已分配 `ProcessId` 释放
  - 紧凑：执行内存整理，消除碎片
  - 重置：清空所有分配记录
- 统计面板：显示总量、已用、空闲、利用率、碎片数
- 画布可视化：
  - 货架顶部、正面、侧面立体效果
  - 贴纸/胶带装饰、进程/大小标签、地址范围
  - 底部标尺根据内存大小自适应步进（10~1000KB）
- 隐藏“动态演示/测试”入口：
  - 连续按 Tab 键 3 次（2 秒内，默认阈值），弹出对话框
  - 选择“是”启动动态演示，或“否”打开测试窗口

## 动态演示与测试
- 动态演示（按 Esc 可中断）：
  1) 连续寄送多个“包裹”（模拟进程/作业分配）
  2) 随机取走部分包裹（释放）
  3) 继续寄送，制造碎片场景
  4) 展示碎片统计
  5) 执行紧凑，形成大块连续空闲
  6) 逐步取走所有包裹，回到初始状态
- 测试窗口：
  - “运行示例”触发示例代码与内置测试（`Examples.SimpleExample.RunAllExamples()`、`Tests.MemoryAllocationServiceTest.RunAllTests()`，如存在）
  - 输出采用控制台重定向显示在专用窗口中

## 核心类型（节选）
- `Models/MemoryBlock`
  - `StartAddress`, `Size`, `IsAllocated`, `ProcessId`, `AllocationTime`, `EndAddress`
- `Algorithms/MemoryManager`
  - 分配：`AllocateMemoryBestFit`、`AllocateMemoryFirstFit`
  - 释放：`ReleaseMemory`
  - 紧凑：`CompactMemory`
  - 查询：`GetFragmentCount`、`GetMaxContinuousFreeSize`、`GetMemoryStatistics`、`GetAllocatedProcessIds`
  - 维护：`Reset`、内部 `MergeAdjacentFreeBlocks`
- `MemoryAllocationService`（实现 `IMemoryAllocationService`）
  - 枚举 `AllocationAlgorithm`：`BestFit` / `FirstFit`
  - 属性 `CurrentAlgorithm`
  - 方法：`ReceivePackage`（分配）、`ReleasePackage`（释放）、`GetStatistics`
  - 事件：`PackageStatusChanged`（状态变化回调）

## 对外接口（在 View 层暴露，便于联动其他模块）
- `MemoryManagementView.ReceivePackage(string packageName, int packageSize, out string packageId, out string resultMessage)`
- `MemoryManagementView.ReleasePackage(string packageId, out string resultMessage)`

可通过持有 `MemoryManagementView` 的引用从其他界面/模块发起内存分配与释放，界面会自动刷新。

## 构建与运行
- 要求：Windows 10/11、.NET 8.0 Runtime、VS 2022 或 VS Code
- 命令：
  - 构建：`dotnet build`
  - 运行：`dotnet run`

## 扩展与二次开发
- 新模块建议遵循：
  1) 在 `Models/` 定义数据模型
  2) 在 `Algorithms/` 实现算法/业务逻辑
  3) 在 `Views/` 编写 UI 与交互
  4) 在 `MainWindow.xaml.cs` 中增加导航入口与装载逻辑
  5) 更新文档，补充示例与测试
- 现有内存管理模块可作为模板参考：算法与可视化解耦，公共接口可被外部调用或自动化脚本复用

## 规划中的模块
- 进程调度：动态优先级调度、可视化、调度过程记录
- 银行家算法：资源分配矩阵与安全性检查
- 磁盘调度：FCFS / SSTF / SCAN / CSCAN
- 哲学家进餐：进程同步、死锁检测与避免

## 常见问题（FAQ）
- 分配失败但仍有空闲？
  - 可能存在碎片，可先“紧凑”或查看 `GetMaxContinuousFreeSize()`
  - 切换算法（Best Fit / First Fit）对不同分布可能更友好
- 画布显示比例不合理？
  - 画布宽度会随 `ScrollViewer` 宽度自适应，内存越大，单块显示越窄
  - 可调整窗口尺寸或内存容量进行对比
- 如何中止动态演示？
  - 运行中按 `Esc`，弹窗确认后可安全终止

—— 以上即本项目的核心说明与使用指引。