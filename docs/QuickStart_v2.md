# ?? 订单-内存集成系统 - 快速上手

## ?? 新的状态流转（v2.0）

```
Scene1 (待收货) → Scene2 (已收货) → Scene3 (已释放)
```

---

## ?? 快速开始

### 1. 生成订单

```csharp
var order = orderManager.GenerateOrder();
// order.Status == OrderStatus.Scene1
```

**UI 操作**: 点击 "?? 随机生成订单" 按钮

---

### 2. 收货（分配内存）

```csharp
// 单个订单收货
bool success = integrationService.AllocateMemoryForOrder(order, out string message);

// 批量收货所有 Scene1 订单
var result = integrationService.ProcessScene1Orders();
```

**UI 操作**: 点击 "?? 收货 (Scene1→Scene2)" 按钮

**效果**: 
- 订单状态：Scene1 → Scene2
- 内存状态：分配给订单

---

### 3. 释放（释放内存）

```csharp
// 单个订单释放
bool success = integrationService.ReleaseMemoryForOrder(orderID, out string message);

// 批量释放所有 Scene2 订单
var result = integrationService.ProcessScene2Orders();
```

**UI 操作**: 点击 "?? 释放 (Scene2→Scene3)" 按钮

**效果**:
- 订单状态：Scene2 → Scene3
- 内存状态：已释放

---

## ?? 完整示例

```csharp
// 1. 初始化系统
var orderManager = new OrderManagerModule();
var memoryManager = new MemoryManager(1024);
var allocationService = new MemoryAllocationService(memoryManager);
var integrationService = new OrderMemoryIntegrationService(orderManager, allocationService);

// 2. 生成订单
for (int i = 0; i < 5; i++)
{
    var order = orderManager.GenerateOrder();
    Console.WriteLine($"生成订单 {order.OrderID}, 状态: {order.Status}"); // Scene1
}

// 3. 批量收货
var receiveResult = integrationService.ProcessScene1Orders();
Console.WriteLine(receiveResult.summary);
// 所有订单现在是 Scene2 状态

// 4. 批量释放
var releaseResult = integrationService.ProcessScene2Orders();
Console.WriteLine(releaseResult.summary);
// 所有订单现在是 Scene3 状态
```

---

## ?? UI 功能

### 订单-内存集成管理面板

| 功能 | 按钮 | 说明 |
|------|------|------|
| 生成订单 | ?? 随机生成订单 | 生成指定数量的新订单（Scene1） |
| 收货 | ?? 收货 (Scene1→Scene2) | 处理所有 Scene1 订单，分配内存 |
| 释放 | ?? 释放 (Scene2→Scene3) | 处理所有 Scene2 订单，释放内存 |

### 内存可视化

- **?? 绿色包裹**: 空闲内存
- **?? 红色包裹**: 已分配内存（Scene2 订单）
- **标签**: 显示进程ID
- **大小**: 显示内存大小（KB）

### 统计信息

```
========== 订单状态统计 ==========
[>] Scene1 (待收货): 3 个
[*] Scene2 (已收货/内存已分配): 5 个
[+] Scene3 (已释放): 2 个
====================================
```

---

## ?? 重要约束

### 状态限制

- ? **收货**: 只接受 Scene1 状态的订单
- ? **释放**: 只处理 Scene2 状态的订单
- ? 违反约束会返回错误

### 错误示例

```csharp
// 尝试收货非Scene1订单
var scene2Order = /* Scene2订单 */;
var success = integrationService.AllocateMemoryForOrder(scene2Order, out string msg);
// 返回 false
// msg = "[X] 订单 X 状态不是Scene1，当前状态: Scene2，无法收货"

// 尝试释放非Scene2订单
var scene1Order = /* Scene1订单 */;
success = integrationService.ReleaseMemoryForOrder(scene1Order.OrderID, out msg);
// 返回 false
// msg = "[!] 订单 X 没有分配内存资源，无法释放"
```

---

## ?? 常见场景

### 场景 1: 内存分配失败

**问题**: 收货时提示"没有足够的连续空闲内存"

**解决方案**:
1. 点击 "?? 内存紧凑" 按钮整理内存
2. 释放一些 Scene2 订单
3. 增加总内存大小

### 场景 2: 查看订单状态

```csharp
// 获取指定状态的订单
var scene1Orders = orderManager.GetOrdersByScene(OrderStatus.Scene1);
var scene2Orders = orderManager.GetOrdersByScene(OrderStatus.Scene2);
var scene3Orders = orderManager.GetOrdersByScene(OrderStatus.Scene3);

// 查看单个订单的内存分配状态
string status = integrationService.GetOrderMemoryStatus(orderID);
Console.WriteLine(status);
```

### 场景 3: 获取统计信息

```csharp
string stats = integrationService.GetIntegrationStatistics();
Console.WriteLine(stats);
```

---

## ?? 详细文档

- **`docs/OrderStatusFlow_v2.md`** - 完整的状态流转说明
- **`docs/QuickReference_OrderStatus.md`** - 快速参考卡片
- **`docs/CHANGELOG_OrderStatus.md`** - 更新日志
- **`docs/Implementation_Summary.md`** - 实现总结

---

## ?? 版本信息

**当前版本**: v2.0  
**状态数量**: 3 个（Scene1, Scene2, Scene3）  
**向后兼容**: ? 保留旧方法（标记为废弃）

---

## ?? 动态演示

按 **3次 Tab 键**（2秒内）可启动动态演示，自动展示完整流程！

---

## ? 验证

```bash
# 编译项目
dotnet build

# 运行程序
dotnet run
```

编译应该成功，可能有一些关于废弃方法的警告（预期的）。

---

**开始使用新的简化状态流程吧！** ??

