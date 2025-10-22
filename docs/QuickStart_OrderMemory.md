# 订单-内存集成系统快速入门

## ?? 5分钟快速上手

### 第一步：打开内存管理模块

启动应用程序后，点击左侧导航栏的"内存管理"按钮。

### 第二步：初始化系统

在"内存配置"区域：
- 保持默认的 1024 KB 或自定义大小
- 点击"初始化内存"按钮

### 第三步：生成测试订单

在"订单-内存集成管理"区域：
1. 在"订单数量"输入框输入 `5`
2. 点击"?? 随机生成订单"按钮
3. 查看订单列表区域，确认订单已生成

### 第四步：自动分配内存

点击"?? 处理待分配订单 (Scene1)"按钮
- 系统会自动为所有待处理订单分配内存
- 货架可视化区域会显示内存分配情况
- 订单列表会显示处理结果

### 第五步：查看结果

观察以下区域的变化：
- **?? 货架式内存可视化**：红色包裹表示已分配的内存
- **?? 内存统计**：查看内存利用率和碎片数
- **?? 内存块详情**：查看详细的统计信息

### 第六步：释放内存（可选）

1. 点击"?? 处理待释放订单 (Scene5)"
2. 系统会自动释放完成订单的内存
3. 观察内存可视化区域的变化

---

## ?? 运行完整示例

### 方法1：使用调试功能（推荐）

1. 在内存管理界面，连续按 3 次 **Tab** 键（2秒内）
2. 在弹出的对话框中选择"是"启动动态演示
3. 系统会自动演示完整的订单处理流程

### 方法2：查看示例代码

打开 `Examples/OrderMemoryIntegrationExample.cs` 文件，查看以下示例：

```csharp
// 运行所有示例
OrderMemoryIntegrationExample.RunAllExamples();
```

---

## ?? 代码示例

### 最简示例（10行代码）

```csharp
using DaemonDemo.Core;
using MyWpfApp.Algorithms;
using MyWpfApp.Services;

// 1. 初始化
var memoryManager = new MemoryManager(1024);
var allocationService = new MemoryAllocationService(memoryManager);
var orderManager = new OrderManagerModule();
var integrationService = new OrderMemoryIntegrationService(orderManager, allocationService);

// 2. 生成订单
var order = orderManager.GenerateOrder();

// 3. 分配内存
integrationService.AllocateMemoryForOrder(order, out string message);
Console.WriteLine(message);
```

### 完整示例

```csharp
// 初始化系统
var memoryManager = new MemoryManager(1024);
var allocationService = new MemoryAllocationService(memoryManager);
var orderManager = new OrderManagerModule();
var integrationService = new OrderMemoryIntegrationService(orderManager, allocationService);

// 批量生成订单
for (int i = 0; i < 5; i++)
{
    orderManager.GenerateOrder();
}

// 自动处理待分配订单
var result = integrationService.ProcessScene1Orders();
Console.WriteLine($"成功: {result.successCount}, 失败: {result.failCount}");

// 查看统计
Console.WriteLine(integrationService.GetIntegrationStatistics());

// 模拟订单完成并释放内存
var activeOrders = orderManager.GetOrdersByScene(OrderStatus.Scene2).Take(2);
foreach (var order in activeOrders)
{
    orderManager.UpdateOrderStatus(order.OrderID, OrderStatus.Scene5);
}

// 释放完成订单的内存
var releaseResult = integrationService.ProcessScene5Orders();
Console.WriteLine(releaseResult.summary);
```

---

## ?? 关键概念

### 订单状态
- **Scene1**: 新订单，等待分配内存
- **Scene2-4**: 已分配内存，正在处理
- **Scene5**: 处理完成，等待释放内存

### 内存分配
- 系统使用**最佳适应算法**自动为订单分配内存
- 订单的 `Size` 属性决定需要的内存大小
- 高优先级订单优先获得内存资源

### 资源映射
- 每个订单分配内存后会获得一个进程ID（如 P1, P2...）
- 系统自动维护订单ID和进程ID的映射关系
- 释放内存时会自动清理映射关系

---

## ?? 界面功能说明

### 订单-内存集成管理区域

| 功能 | 说明 |
|------|------|
| 订单数量输入框 | 输入要生成的订单数量（1-20） |
| ?? 随机生成订单 | 批量生成随机订单 |
| ?? 处理待分配订单 | 自动为Scene1订单分配内存 |
| ?? 处理待释放订单 | 自动释放Scene5订单的内存 |
| 订单列表 | 显示订单生成和处理的日志 |

### 内存可视化区域

| 元素 | 说明 |
|------|------|
| ?? 绿色包裹 | 空闲内存 |
| ?? 红色包裹 | 已分配给订单的内存 |
| 标签 | 显示进程ID或"空闲" |
| 地址标尺 | 显示内存地址范围 |

---

## ? 常见问题

**Q: 订单生成后在哪里？**
A: 生成的订单在 `OrderManagerModule` 中管理，状态为 Scene1。点击"处理待分配订单"即可看到它们。

**Q: 为什么有些订单分配失败？**
A: 可能原因：
1. 内存不足
2. 内存碎片导致没有足够的连续空间
3. 订单Size超过最大空闲块

解决方案：点击"?? 内存紧凑"按钮整理内存。

**Q: 如何查看订单详情？**
A: 在"内存块详情"区域可以看到集成统计信息，包括各个状态的订单数量。

**Q: 可以手动控制单个订单吗？**
A: 当前版本支持批量自动处理。如需手动控制，可以使用API：
```csharp
integrationService.AllocateMemoryForOrder(order, out string msg);
integrationService.ReleaseMemoryForOrder(orderId, out string msg);
```

---

## ?? 下一步

- 阅读完整文档：`docs/OrderMemoryIntegration.md`
- 查看示例代码：`Examples/OrderMemoryIntegrationExample.cs`
- 探索API：`Services/OrderMemoryIntegrationService.cs`

---

## ?? 小贴士

1. **连续按3次Tab键**可以启动动态演示模式，直观了解系统工作流程
2. 内存不足时，先执行"内存紧凑"再重试分配
3. 订单优先级越高，越优先获得内存资源
4. 定期释放已完成订单（Scene5）的内存，保持系统高效运行

---

祝使用愉快！ ??
