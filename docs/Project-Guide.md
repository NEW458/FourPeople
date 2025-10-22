# 操作系统算法模拟器 · 项目详解

本项目是一个基于 WPF（.NET 8）开发的教学演示应用，用于可视化讲解操作系统的核心算法。目前侧重于“内存管理（动态分区）”，并规划了进程调度、银行家算法、磁盘调度与哲学家进餐等模块。

## 技术栈
- 平台与运行时：`Windows` + `.NET 8`
- UI 框架：`WPF`
- 语言：`C#`
- 架构：分层+模块化（简化 MVVM，View 直接驱动算法与模型）

## 目录结构与启动流程
```
MyWpfApp/
├── App.xaml                # 应用配置，设置 StartupUri=MainWindow.xaml
├── App.xaml.cs             # 应用启动与全局异常处理
├── MainWindow.xaml(.cs)    # 主界面：左侧导航 + 右侧内容容器
├── Views/                  # 可视化界面
│   ├── MemoryManagementView.xaml(.cs)   # 内存管理模块视图
├── Algorithms/             # 算法实现
│   ├── MemoryManager.cs                # 动态分区：BestFit/FirstFit/Compact
│   └── MemoryAllocationService.cs      # 面向场景的服务封装（事件通知）
├── Interfaces/             # 接口
│   └── IMemoryAllocationService.cs     # 分配/释放/统计接口定义
├── Models/                 # 数据模型
│   ├── MemoryBlock.cs                   # 内存块模型
│   └── ProcessRequest.cs                # 进程/作业请求模型（预留）
├── Examples/               # 控制台示例（便于理解/调试）
├── Tests/                  # 简易测试（输出验证）
└── MyWpfApp.csproj         # 项目配置（`net8.0-windows` + `UseWPF=true`）
```
- 启动流程：`App.xaml` -> `MainWindow` -> 选择模块 -> 载入对应 `View`

## 关系图（简要）
```mermaid
graph TD
  App[App.xaml] --> MW[MainWindow]
  MW --> MMV[Views/MemoryManagementView]
  MMV --> MAS[Algorithms/MemoryAllocationService]
  MAS --> MM[Algorithms/MemoryManager]
  MM --> MB[Models/MemoryBlock]
```

## 核心模块与类
- `Models/MemoryBlock`
  - 关键属性：`StartAddress`、`Size`、`IsAllocated`、`ProcessId`、`AllocationTime`、`EndAddress`
- `Algorithms/MemoryManager`
  - 分配：`AllocateMemoryBestFit(int)`、`AllocateMemoryFirstFit(int)`
  - 释放：`ReleaseMemory(string)`（自动合并相邻空闲块）
  - 紧凑：`CompactMemory(out message)`（将已分配块搬移至左侧，形成大空闲区）
  - 查询：`GetFragmentCount()`、`GetMaxContinuousFreeSize()`、`GetMemoryStatistics()`、`GetAllocatedProcessIds()`
  - 维护：`Reset()`、内部 `MergeAdjacentFreeBlocks()`
- `Interfaces/IMemoryAllocationService`
  - 能力：`ReceivePackage(processName, size, out processId, out message)`、`ReleasePackage(processId, out message)`、`GetStatistics()`
  - 事件：`PackageStatusChanged`（封装业务消息）
- `Algorithms/MemoryAllocationService`
  - 枚举：`AllocationAlgorithm { BestFit, FirstFit }`
  - 属性：`CurrentAlgorithm`（可动态切换）
  - 封装 MemoryManager 并进行入参校验与事件通知
- `Views/MemoryManagementView`
  - 公共方法：`ReceivePackage(...)`、`ReleasePackage(...)`
  - 职责：初始化内存、触发分配/释放/紧凑、绘制 3D 货架式内存块、呈现统计信息与动态演示

## 内存管理功能详解
- 初始化内存
  - 文本框 `txtMemorySize` 输入总容量（KB），点击“初始化”创建 `MemoryManager`
- 分配内存
  - 选择算法：`最佳适应 BestFit` 或 `首次适应 FirstFit`
  - 输入作业大小 `txtJobSize`（KB），点击“分配内存”，返回进程标签（如 `P1`）与提示文案
- 释放内存
  - 下拉 `cmbProcessId` 选择已分配的进程 ID，点击“释放内存”
  - 自动合并相邻空闲块，减少碎片
- 内存紧凑（消除碎片）
  - 执行 `CompactMemory`，将已分配块搬移至左侧，右侧形成一个大的连续空闲区
- 重置
  - 执行 `Reset`，清空分配记录并恢复初始状态
- 统计信息
  - 总内存、已分配、空闲、利用率、碎片数；详细块列表通过 `GetMemoryStatistics()` 展示
- 视觉呈现
  - 货架式 3D 效果：已分配为红色，空闲为绿色；显示包裹图标、进程标签与地址范围

## 示例代码（控制台）
```csharp
using MyWpfApp.Algorithms;

// 1) 基础用法
var memoryManager = new MemoryManager(1024);
var service = new MemoryAllocationService(memoryManager);

bool ok = service.ReceivePackage("Chrome", 256, out string pid, out string msg);
Console.WriteLine(ok ? $"分配成功: {pid}" : $"分配失败: {msg}");

service.ReleasePackage(pid, out string releaseMsg);
Console.WriteLine(releaseMsg);

// 2) 切换算法
service.CurrentAlgorithm = MemoryAllocationService.AllocationAlgorithm.BestFit;
service.ReceivePackage("A", 300, out _, out _);
service.CurrentAlgorithm = MemoryAllocationService.AllocationAlgorithm.FirstFit;
service.ReceivePackage("B", 100, out _, out _);

Console.WriteLine(service.GetStatistics());
```
更多示例可运行：`Examples.SimpleExample.RunAllExamples()`；验证脚本可运行：`Tests.MemoryAllocationServiceTest.RunAllTests()`。

## 构建与运行
- 依赖：`Windows 10/11`、`.NET 8 Runtime`、`Visual Studio 2022` 或 `VS Code`
- 命令：
```
dotnet build
.dotnet run
```
- VS 中直接 F5 运行，主界面选择“内存管理”进入模块

## 扩展指南
1. 在 `Models/` 新增数据模型
2. 在 `Algorithms/` 实现业务算法与接口封装
3. 在 `Views/` 创建对应交互与可视化
4. 在 `MainWindow.xaml.cs` 注册导航与容器挂载
5. 补充文档与示例代码

## 常见问题（FAQ）
- 分配失败但剩余容量看似足够？
  - 动态分区要求“连续空间”，查看 `GetMaxContinuousFreeSize()` 与碎片数量
  - 尝试“内存紧凑”后再分配
- 利用率偏低？
  - 碎片较多导致，执行紧凑或选择更合适的分配算法
- 画布显示比例与标尺
  - 视图宽度会自适应滚动容器；容量越大，缩放越小

—— 以上为项目的详尽说明与使用指南。