# 订单状态流转 - 快速参考卡片

## ?? 状态流转图

```
┌──────────┐
│ Scene1   │  新订单生成
│ 待收货   │  
└────┬─────┘
     │
     │ ?? 收货 (分配内存)
     │ AllocateMemoryForOrder()
     │ ProcessScene1Orders()
     ▼
┌──────────┐
│ Scene2   │  货物在货架上
│ 已收货   │  内存已分配
└────┬─────┘
     │
     │ ?? 释放 (释放内存)
     │ ReleaseMemoryForOrder()
     │ ProcessScene2Orders()
     ▼
┌──────────┐
│ Scene3   │  订单完成
│ 已释放   │  内存已回收
└──────────┘
```

---

## ?? 核心 API

### 单个订单操作

```csharp
// 收货（Scene1 → Scene2）
bool success = integrationService.AllocateMemoryForOrder(
    order,              // Order 对象
    out string message  // 结果消息
);

// 释放（Scene2 → Scene3）
bool success = integrationService.ReleaseMemoryForOrder(
    orderID,           // 订单ID
    out string message // 结果消息
);
```

### 批量操作

```csharp
// 批量收货所有 Scene1 订单
var result = integrationService.ProcessScene1Orders();
// result: (successCount, failCount, summary)

// 批量释放所有 Scene2 订单
var result = integrationService.ProcessScene2Orders();
// result: (successCount, failCount, summary)
```

---

## ?? 状态约束

| 操作 | 要求状态 | 结果状态 | 失败原因 |
|------|---------|---------|---------|
| 收货 | Scene1 | Scene2 | ? 状态不是 Scene1<br>? 内存不足<br>? 碎片过多 |
| 释放 | Scene2 | Scene3 | ? 状态不是 Scene2<br>? 无内存映射 |

---

## ?? UI 按钮

| 按钮 | 功能 | 状态流转 |
|------|------|---------|
| ?? 随机生成订单 | 生成新订单 | → Scene1 |
| ?? 收货 (Scene1→Scene2) | 分配内存 | Scene1 → Scene2 |
| ?? 释放 (Scene2→Scene3) | 释放内存 | Scene2 → Scene3 |

---

## ?? 状态查询

```csharp
// 获取指定状态的订单列表
var scene1Orders = orderManager.GetOrdersByScene(OrderStatus.Scene1);
var scene2Orders = orderManager.GetOrdersByScene(OrderStatus.Scene2);
var scene3Orders = orderManager.GetOrdersByScene(OrderStatus.Scene3);

// 获取订单的内存分配状态
string status = integrationService.GetOrderMemoryStatus(orderID);

// 获取所有已分配内存的订单（Scene2）
var ordersWithMemory = integrationService.GetOrdersWithMemory();

// 获取统计信息
string stats = integrationService.GetIntegrationStatistics();
```

---

## ? 典型使用场景

### 场景 1: 新订单处理

```csharp
// 1. 生成订单
var order = orderManager.GenerateOrder();

// 2. 收货
var success = integrationService.AllocateMemoryForOrder(order, out string msg);

// 3. （订单处理中...）

// 4. 释放
success = integrationService.ReleaseMemoryForOrder(order.OrderID, out msg);
```

### 场景 2: 批量处理

```csharp
// 批量收货
var receiveResult = integrationService.ProcessScene1Orders();
Console.WriteLine($"收货: 成功 {receiveResult.successCount}, 失败 {receiveResult.failCount}");

// 批量释放
var releaseResult = integrationService.ProcessScene2Orders();
Console.WriteLine($"释放: 成功 {releaseResult.successCount}, 失败 {releaseResult.failCount}");
```

---

## ?? 错误处理

### 收货失败

```csharp
if (!success)
{
    // 可能的错误消息：
    // "[X] 订单 X 状态不是Scene1，当前状态: Scene2，无法收货"
    // "[X] 订单 X 收货失败（内存分配失败）: 没有足够的连续空闲内存"
    
    // 解决方案：
    // 1. 检查订单状态
    // 2. 使用内存紧凑功能
    // 3. 释放一些 Scene2 订单
}
```

### 释放失败

```csharp
if (!success)
{
    // 可能的错误消息：
    // "[!] 订单 X 没有分配内存资源，无法释放"
    // "[X] 订单 X 不在Scene2状态，无法释放"
    
    // 解决方案：
    // 1. 确认订单已收货（Scene2 状态）
    // 2. 检查内存映射是否存在
}
```

---

## ?? 调试技巧

### 查看订单状态

```csharp
Console.WriteLine($"订单 {order.OrderID} 状态: {order.Status}");
```

### 查看内存映射

```csharp
string status = integrationService.GetOrderMemoryStatus(orderID);
Console.WriteLine(status);
// 输出: [+] 订单 1 已分配内存: P1 (Scene2状态)
```

### 查看统计信息

```csharp
string stats = integrationService.GetIntegrationStatistics();
Console.WriteLine(stats);
```

**输出示例**:
```
========== 订单-内存集成统计 ==========
[>] Scene1 (待收货): 3 个
[*] Scene2 (已收货/内存已分配): 5 个
[+] Scene3 (已释放): 2 个
[~] 活跃内存映射: 5
==========================================
```

---

## ?? 最佳实践

1. **优先级处理**: 系统自动按优先级处理 Scene1 订单
2. **错误处理**: 始终检查返回值和错误消息
3. **状态验证**: 操作前检查订单状态
4. **内存管理**: 及时释放不需要的 Scene2 订单
5. **监控统计**: 定期查看集成统计信息

---

## ?? 学习资源

- ?? `docs/OrderStatusFlow_v2.md` - 完整文档
- ?? `docs/CHANGELOG_OrderStatus.md` - 更新日志
- ?? `docs/QuickStart_OrderMemory.md` - 快速开始

---

## ?? 版本信息

**当前版本**: v2.0  
**状态数量**: 3 个（Scene1, Scene2, Scene3）  
**向后兼容**: ? 是  

---

**打印此卡片作为快速参考！** ??

