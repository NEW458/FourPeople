# ?? Scene2订单处理 - 快速使用指南

## ?? 核心功能

内存管理模块现在只负责处理 **Scene2 状态** 的订单：
1. **收货**：为Scene2订单分配内存（状态保持Scene2）
2. **发货**：释放Scene2订单的内存（状态改为Scene3）

---

## ?? UI 操作指南

### 步骤1：生成测试订单（调试模式）

```
1. 在"订单数量"框输入数量（1-20）
2. 点击"?? 随机生成订单"按钮
3. 订单会自动生成为 Scene2 状态
```

**示例**：
```
输入: 5
结果: 生成5个Scene2状态的订单，显示在订单列表中
```

---

### 步骤2：收货操作（分配内存）

```
1. 确保有Scene2状态的订单
2. 点击"?? 收货(分配内存)"按钮
3. 系统自动为所有未分配内存的Scene2订单分配内存
```

**结果显示**：
```
========== ?? 收货处理结果 ==========
[+] 成功收货: 5 个订单
[X] 收货失败: 0 个订单
------------------------------
[*] 详细信息:
[+] 订单 1: 收货成功
[+] 订单 2: 收货成功
...
[i] 注意: 订单状态保持为 Scene2
==============================
```

**特点**：
- ? 按优先级自动排序
- ? 只处理未分配内存的订单
- ? 状态保持Scene2
- ? 建立订单与内存的映射关系

---

### 步骤3：发货操作（释放内存）

```
1. 确保有已分配内存的Scene2订单
2. 点击"?? 发货(释放内存)"按钮
3. 系统自动释放所有已分配内存的Scene2订单
```

**结果显示**：
```
========== ?? 发货处理结果 ==========
[+] 成功发货: 5 个订单
[X] 发货失败: 0 个订单
------------------------------
[*] 详细信息:
[+] 订单 1: 释放成功 → Scene3
[+] 订单 2: 释放成功 → Scene3
...
[>] 订单状态已更新: Scene2 → Scene3
==============================
```

**特点**：
- ? 只处理已分配内存的订单
- ? 状态改为Scene3
- ? 释放内存资源
- ? 移除订单与内存的映射关系

---

## ?? 编程接口

### 1. 生成Scene2订单（调试用）

```csharp
var view = new MemoryManagementView();

// 生成5个Scene2状态的订单
var orders = view.GenerateScene2Orders(5);

foreach (var order in orders)
{
    Console.WriteLine($"订单 {order.OrderID}: {order.Name}, 状态={order.Status}");
}
```

---

### 2. 批量收货

```csharp
// 批量为Scene2订单分配内存
var result = view.ReceiveScene2Orders();

Console.WriteLine($"成功: {result.successCount}, 失败: {result.failCount}");
Console.WriteLine(result.summary);
```

---

### 3. 批量发货

```csharp
// 批量释放Scene2订单的内存
var result = view.ReleaseScene2Orders();

Console.WriteLine($"成功: {result.successCount}, 失败: {result.failCount}");
Console.WriteLine(result.summary);
```

---

## ?? 统计信息

系统会实时显示：

```
========== 订单-内存集成统计 ==========
[*] Scene2 (待收货/未分配内存): 3 个
[+] Scene2 (已收货/已分配内存): 5 个
[>] Scene3 (已发货/已释放): 2 个
[~] 活跃内存映射: 5
==========================================
```

**说明**：
- **待收货**：Scene2状态但还没分配内存
- **已收货**：Scene2状态且已分配内存
- **已发货**：Scene3状态（已释放内存）
- **活跃映射**：当前维护的订单-内存映射数量

---

## ?? 完整演示流程

```csharp
// 1. 初始化
var view = new MemoryManagementView();

// 2. 生成5个测试订单（Scene2状态）
var orders = view.GenerateScene2Orders(5);
Console.WriteLine($"? 生成了 {orders.Count} 个订单");

// 3. 批量收货（分配内存）
var receiveResult = view.ReceiveScene2Orders();
Console.WriteLine(receiveResult.summary);
// 订单状态：Scene2 → Scene2（保持）
// 内存状态：空闲 → 已分配

// 4. 批量发货（释放内存）
var releaseResult = view.ReleaseScene2Orders();
Console.WriteLine(releaseResult.summary);
// 订单状态：Scene2 → Scene3
// 内存状态：已分配 → 空闲
```

---

## ?? 常见问题

### Q: 为什么生成的订单直接是Scene2？

**A**: 这是调试模式。因为Scene1模块还未完成，所以提供了直接生成Scene2订单的功能，用于测试Scene2的收货和发货功能。

---

### Q: 收货后订单为什么还是Scene2？

**A**: 这是设计的功能！
- **收货**：分配内存，但订单还在仓库（Scene2）
- **发货**：释放内存，订单离开仓库（Scene3）

---

### Q: 如何知道哪些订单已经收货？

**A**: 查看统计信息：
- **Scene2 (待收货)**：还没分配内存
- **Scene2 (已收货)**：已经分配了内存

---

### Q: 可以单独处理某个订单吗？

**A**: 可以！通过集成服务：
```csharp
// 单个订单收货
integrationService.AllocateMemoryForOrder(order, out string msg);

// 单个订单发货
integrationService.ReleaseMemoryForOrder(orderID, out string msg);
```

---

## ?? 状态流程图

```
[调试模式]
    ↓
生成订单 → Scene2 (待收货)
    ↓
收货操作 → Scene2 (已收货，内存已分配)
    ↓
发货操作 → Scene3 (已发货，内存已释放)
```

---

## ? 检查清单

使用前确认：
- [ ] 内存已初始化
- [ ] 有Scene2状态的订单
- [ ] 收货前订单未分配内存
- [ ] 发货前订单已分配内存

---

## ?? 最佳实践

1. **先收货后发货**：确保订单已经收货（分配了内存）再进行发货
2. **查看统计**：随时查看统计信息了解当前状态
3. **批量操作**：使用批量收货/发货提高效率
4. **单独处理**：对特殊订单使用单独处理方法

---

## ?? 支持

如有问题，请查看：
- `docs/Cleanup_Complete.md` - 完整的清理报告
- `docs/OrderStatusFlow_v3.md` - 详细的状态流程说明

**状态**: 已完成并测试通过 ?
