# 操作系统算法模拟器

## 项目概述

这是一个基于 WPF (.NET 8.0) 开发的操作系统算法模拟器，旨在可视化演示各种操作系统核心算法的工作原理。项目采用现代化的 UI 设计，提供直观的用户交互体验。

**🆕 最新更新 v2.1**: 
- ✨ 实现页面状态持久化，切换页面不丢失数据！
- 🎬 完整的动画系统（跃入 + 践出动画）
- 🔗 订单管理系统与内存分配模块完美集成

## 技术栈

- **框架**: .NET 8.0 Windows
- **UI技术**: WPF (Windows Presentation Foundation)
- **开发语言**: C#
- **架构模式**: MVVM (Model-View-ViewModel) 的简化版本
- **设计模式**: 单例模式（View 实例缓存）

## 项目结构

```
MyWpfApp/
├── Models/                     # 数据模型层
│   ├── MemoryBlock.cs         # 内存块数据模型
│   └── ProcessRequest.cs      # 进程请求模型
├── Algorithms/                 # 算法实现层
│   ├── MemoryManager.cs       # 内存管理算法
│   └── MemoryAllocationService.cs  # 内存分配服务
├── Services/                   # 业务服务层
│   └── OrderMemoryIntegrationService.cs  # 订单-内存集成服务
├── Interfaces/                 # 接口定义层
│   └── IMemoryAllocationService.cs  # 内存分配接口
├── Views/                      # 视图层
│   ├── MemoryManagementView.xaml      # 内存管理界面
│   └── MemoryManagementView.xaml.cs   # 内存管理界面逻辑
├── Examples/                   # 示例代码层
│   ├── SimpleExample.cs       # 简单示例
│   └── OrderMemoryIntegrationExample.cs  # 订单集成示例
├── docs/                       # 文档目录
│   ├── Overview.md            # 项目概述
│   ├── OrderMemoryIntegration.md  # 订单集成文档
│   ├── QuickStart_OrderMemory.md  # 快速入门
│   ├── Integration_Summary.md     # 集成总结
│   ├── LogFormat.md             # 日志格式说明
│   ├── Animation_Feature.md     # 跃入动画文档
│   ├── Release_Animation_Feature.md  # 跃出动画文档
│   ├── Complete_Animation_System.md  # 完整动画系统
│   ├── Page_State_Persistence_Fix.md  # 状态保持修复报告
│   ├── Page_State_Persistence_Test_Guide.md  # 测试指南
│   └── Daemon_Process_Module.md  # 🆕 守护进程模块说明
├── Order.cs                    # 订单管理核心模块
├── App.xaml                   # 应用程序配置
├── App.xaml.cs               # 应用程序启动逻辑
├── MainWindow.xaml           # 主窗口界面
├── MainWindow.xaml.cs        # 主窗口逻辑（View 缓存 + 守护进程）
└── MyWpfApp.csproj          # 项目配置文件
```

## 🎯 核心功能

### ✅ 内存管理模块
1. **动态内存分配**
   - 最佳适应算法 (Best Fit)
   - 首次适应算法 (First Fit)

2. **内存回收**
   - 自动合并相邻空闲块
   - 防止内存碎片化
   - 内存紧凑功能

3. **可视化展示**
   - 🎨 货架式3D内存可视化
   - 🎬 动态跃入/跃出动画
   - 📊 实时内存利用率统计
   - 📋 详细内存块信息

4. **用户交互**
   - 自定义内存大小
   - 动态分配/释放操作
   - 错误提示和操作引导

### 🆕 订单-内存集成系统
1. **订单管理**
   - 自动生成随机订单
   - 订单优先级管理
   - 订单状态流转 (Scene1-Scene5)

2. **自动资源分配**
   - 自动为订单分配内存资源
   - 优先级优先处理
   - 批量处理支持

3. **资源映射追踪**
   - 订单ID ↔ 内存进程ID 双向映射
   - 实时状态监控
   - 详细统计信息

4. **完整生命周期管理**
   ```
   订单生成 → 内存分配 → 业务处理 → 内存释放 → 完成
   (Scene1)   (Scene2)    (Scene3-4)   (Scene5)
   ```

### 🌟 页面状态持久化（v2.1 新增）
1. **智能缓存机制**
   - View 实例单例模式
   - 页面切换不丢失数据
   - 自动保持操作状态

2. **性能优化**
   - 避免重复创建实例
   - 减少初始化开销
   - 内存使用更高效

3. **用户体验提升**
   - 无缝切换页面
   - 数据完整保留
   - 操作连贯性好

## 🚀 快速开始

### 基础使用

1. **启动应用程序**
   ```bash
   dotnet run
   ```

2. **打开内存管理模块**
   - 点击左侧"内存管理"按钮

3. **体验订单集成功能**
   - 输入订单数量（如：5）
   - 点击"🎲 随机生成订单"
   - 点击"📦 收货(分配内存)"
   - 观察内存可视化和统计信息

4. **测试状态保持功能** 🆕
   - 分配一些内存
   - 切换到其他模块（如：进程调度）
   - 返回内存管理模块
   - ✅ 验证：所有数据保持不变！

### 调试模式

在内存管理界面，连续按 **3次 Tab** 键（2秒内）可进入：
- 🎬 **动态演示模式** - 自动模拟完整订单处理流程
- 🧪 **测试模式** - 运行单元测试和示例代码

## 📚 文档

| 文档 | 说明 |
|------|------|
| [📘 项目概述](docs/Overview.md) | 项目整体架构和设计 |
| [📗 订单集成API文档](docs/OrderMemoryIntegration.md) | 完整的API参考和使用指南 |
| [📙 5分钟快速入门](docs/QuickStart_OrderMemory.md) | 图文并茂的快速上手教程 |
| [📕 集成实现总结](docs/Integration_Summary.md) | 技术实现细节和架构说明 |
| [📝 日志格式说明](docs/LogFormat.md) | 日志符号含义和使用规范 |
| [🎬 动画功能文档](docs/Complete_Animation_System.md) | 完整动画系统说明 |
| [🔧 状态保持修复](docs/Page_State_Persistence_Fix.md) | 🆕 页面状态持久化实现 |
| [🧪 状态保持测试](docs/Page_State_Persistence_Test_Guide.md) | 🆕 测试指南和验证方法 |
| [📜 守护进程模块说明](docs/Daemon_Process_Module.md) | 🆕 守护进程模块的设计与实现 |

## 💻 代码示例

### 基础示例 - 订单内存分配

```csharp
using DaemonDemo.Core;
using MyWpfApp.Algorithms;
using MyWpfApp.Services;

// 初始化系统
var memoryManager = new MemoryManager(1024);
var allocationService = new MemoryAllocationService(memoryManager);
var orderManager = new OrderManagerModule();
var integrationService = new OrderMemoryIntegrationService(orderManager, allocationService);

// 生成订单
var order = orderManager.GenerateOrder();
Console.WriteLine($"订单生成: {order.Name}, 大小={order.Size}KB, 优先级={order.Priority}");

// 分配内存
if (integrationService.AllocateMemoryForOrder(order, out string message))
{
    Console.WriteLine($"✅ {message}");
}
else
{
    Console.WriteLine($"❌ {message}");
}

// 释放内存
if (integrationService.ReleaseMemoryForOrder(order.OrderID, out string releaseMsg))
{
    Console.WriteLine($"✅ {releaseMsg}");
}
```

### 批量处理示例

```csharp
// 生成一批订单
for (int i = 0; i < 5; i++)
{
    orderManager.GenerateOrder();
}

// 批量自动处理
var result = integrationService.ProcessScene1Orders();
Console.WriteLine($"成功: {result.successCount}, 失败: {result.failCount}");
Console.WriteLine(result.summary);

// 查看统计
Console.WriteLine(integrationService.GetIntegrationStatistics());
```

### 运行完整示例

```csharp
using MyWpfApp.Examples;

// 运行所有示例
OrderMemoryIntegrationExample.RunAllExamples();
```

## 🏗️ 架构设计

### 订单-内存集成架构

```
┌─────────────────────────────────────────┐
│  UI Layer (MemoryManagementView)        │
│  - 订单生成                              │
│  - 批量处理                              │
│  - 可视化显示                            │
└──────────────┬──────────────────────────┘
               │
               ▼
┌─────────────────────────────────────────┐
│  Integration Service Layer               │
│  (OrderMemoryIntegrationService)         │
│  - 订单↔内存映射                         │
│  - 自动分配/释放                         │
│  - 状态管理                              │
└──────────┬───────────────┬──────────────┘
           │               │
           ▼               ▼
┌──────────────┐ ┌──────────────────────┐
│ Order System │ │ Memory System        │
│ (Order.cs)   │ │ (MemoryManager +     │
│              │ │  AllocationService)  │
└──────────────┘ └──────────────────────┘
```

### 守护进程管理模块架构

```
┌─────────────────────────────────────────┐
│  Daemon Process Manager                 │
│  - 管理生命周期                          │
│  - 资源分配优化                          │
│  - 状态监控与恢复                        │
└──────────────┬──────────────────────────┘
               │
               ▼
┌─────────────────────────────────────────┐
│  Integration Service Layer               │
│  (OrderMemoryIntegrationService)         │
│  - 订单↔内存映射                         │
│  - 自动分配/释放                         │
│  - 状态管理                              │
└──────────┬───────────────┬──────────────┘
           │               │
           ▼               ▼
┌──────────────┐ ┌──────────────────────┐
│ Order System │ │ Memory System        │
│ (Order.cs)   │ │ (MemoryManager +     │
│              │ │  AllocationService)  │
└──────────────┘ └──────────────────────┘
```

### 数据流向

```
用户操作 → UI Layer → Integration Service → Order/Memory System
    ↓          ↑            ↓                      ↓
状态更新 ← 界面刷新 ← 集成结果 ← 算法执行/数据更新
```

## 🎓 使用场景

1. **操作系统课程教学** - 直观演示内存管理算法
2. **订单处理系统** - 模拟实际业务场景的资源管理
3. **算法研究** - 对比不同分配策略的性能
4. **系统压力测试** - 批量订单处理能力测试

## 📊 特色功能

### 1. 货架式内存可视化 📦

- **3D包裹效果** - 直观展示内存分配状态
- **颜色区分** - 绿色空闲 / 红色已分配
- **实时更新** - 即时反映内存变化
- **标签显示** - 清晰标注进程ID和大小
- **动画效果** - 🆕 跃入/跃出动画

### 2. 智能订单处理 🤖

- **优先级调度** - 高优先级订单优先处理
- **批量操作** - 一键处理多个订单
- **错误处理** - 详细的成功/失败信息
- **状态追踪** - 完整的生命周期管理

### 3. 完善的监控系统 📈

- **实时统计** - 内存利用率、碎片数等
- **订单统计** - 各状态订单数量
- **映射追踪** - 订单与内存的关联关系
- **操作日志** - 详细记录每个操作

### 4. 页面状态持久化 🌟 【v2.1 新增】

- **智能缓存** - View 实例单例模式
- **数据保持** - 切换页面不丢失数据
- **性能优化** - 避免重复创建实例
- **无缝切换** - 流畅的用户体验

#### 状态保持示例

```
用户操作流程：
1. 进入"内存管理" → 初始化1024KB → 分配P1(128KB)、P2(256KB)
2. 切换到"进程调度" → 查看其他功能
3. 返回"内存管理" → ✅ P1、P2依然存在！数据完整保留！

修复前：❌ 返回后数据全部丢失
修复后：✅ 数据完整保留，操作连续
```

#### 技术实现

```csharp
// 单例模式 - View 实例缓存
private Views.MemoryManagementView? _memoryManagementViewInstance;

private void BtnMemoryManagement_Click(object sender, RoutedEventArgs e)
{
    // 首次创建，后续重用
    if (_memoryManagementViewInstance == null)
    {
        _memoryManagementViewInstance = new Views.MemoryManagementView();
    }
    ContentArea.Children.Add(_memoryManagementViewInstance);
}
```

## 待实现功能

### 🔄 进程调度模块
- 动态优先级调度算法
- 进程状态可视化
- 调度过程记录

### 🏦 银行家算法模块
- 死锁避免算法
- 资源分配矩阵
- 安全性检查

### 💿 磁盘调度模块
- FCFS (先来先服务)
- SSTF (最短寻道时间优先)
- SCAN (扫描算法)
- CSCAN (循环扫描算法)

### 🍽️ 哲学家进餐问题
- 进程同步演示
- 死锁检测和避免

### ✅ 守护进程管理模块 【v2.1 已完成】
- ✅ 守护进程创建界面
- ✅ 进程状态监控
- ✅ 资源使用统计
- ✅ 操作日志记录
- ⏳ 实际进程模拟（待完善）
- ⏳ 动画效果（待添加）

## 运行要求

- **操作系统**: Windows 10/11
- **运行时**: .NET 8.0 Runtime
- **开发环境**: Visual Studio 2022 或 VS Code

## 编译和运行

```bash
# 编译项目
dotnet build

# 运行应用程序
dotnet run

# 运行示例（可选）
# 在代码中调用：OrderMemoryIntegrationExample.RunAllExamples();
```

## 🎉 项目亮点

1. ✨ **现代化UI** - Material Design 风格界面
2. 🎨 **创新可视化** - 独特的货架式内存展示
3. 🔗 **系统集成** - 订单管理与内存分配无缝对接
4. 📚 **详细文档** - 完整的API文档和使用指南
5. 🧪 **丰富示例** - 多个实用代码示例
6. 🎓 **教育导向** - 适合教学和学习
7. 🚀 **易于扩展** - 模块化设计，便于添加新功能

## 贡献指南

如需添加新的算法模块，请遵循以下步骤：

1. 在 `Models/` 目录下创建数据模型
2. 在 `Algorithms/` 目录下实现算法逻辑
3. 在 `Views/` 目录下创建用户界面
4. 在 `MainWindow.xaml.cs` 中添加导航逻辑
5. 更新相关文档

### 扩展建议

- 添加更多内存分配算法（如 Worst Fit）
- 实现订单持久化存储
- 添加性能分析和对比功能
- 创建配置文件支持自定义参数

## 🆕 最近更新

### v2.1 - 状态持久化与守护进程版本 【最新】
- ✅ 🌟 实现页面状态持久化（单例模式）
- ✅ 修复页面切换数据丢失问题
- ✅ 优化性能，减少重复创建开销
- ✅ 提升用户体验，操作更连贯
- ✅ 👾 新增守护进程管理模块
- ✅ 完善文档和测试指南

### v2.0 - 订单集成版本
- ✅ 新增订单管理系统集成
- ✅ 实现自动内存分配/释放
- ✅ 添加批量处理功能
- ✅ 完善文档和示例
- ✅ 优化UI界面和交互
- ✅ 🎬 完整的动画系统（跃入/跃出）

### v1.0 - 基础版本
- ✅ 内存管理基础功能
- ✅ 最佳适应和首次适应算法
- ✅ 内存可视化界面

---

## 📞 支持与反馈

如有问题或建议，欢迎通过以下方式联系：
- 提交 Issue
- 查看文档 `docs/` 目录
- 运行示例代码学习使用方法

---

## 🎓 学习价值

本项目不仅是一个算法演示工具，还包含了以下学习内容：

1. **操作系统原理**
   - 内存管理算法
   - 资源分配策略
   - 碎片处理机制

2. **软件工程实践**
   - 单例设计模式
   - MVVM 架构模式
   - 服务层设计
   - 接口抽象

3. **WPF 技术**
   - 用户控件开发
   - 动画系统
   - 数据绑定
   - 控件树管理

4. **性能优化**
   - 实例缓存
   - 避免重复创建
   - 内存管理优化

---

*本项目用于操作系统课程的算法演示和教学，帮助学生更好地理解操作系统的核心概念。现已扩展支持订单处理场景，展示实际业务系统中的资源管理应用。v2.1 版本实现了页面状态持久化，提供更流畅的用户体验。*