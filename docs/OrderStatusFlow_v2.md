# 订单状态流转说明文档

## ?? 状态流转概览

系统已更新为简化的三状态流程：

```
Scene1 (待收货) → Scene2 (已收货/已分配内存) → Scene3 (已释放)
```

### ?? 状态定义

| 状态 | 说明 | 对应操作 |
|------|------|---------|
| **Scene1** | 待收货 | 新生成的订单，等待分配内存 |
| **Scene2** | 已收货 | 已收货并分配了内存，货物在货架上 |
| **Scene3** | 已释放 | 货物已取走，内存已释放 |

---

## ?? 使用流程

### 1?? 生成订单（Scene1）

订单初始状态为 **Scene1（待收货）**

```csharp
// 生成新订单
var order = orderManager.GenerateOrder();
// order.Status == OrderStatus.Scene1
```

**UI 操作**：
1. 在"订单-内存集成管理"卡片中
2. 输入订单数量（1-20）
3. 点击"?? 随机生成订单"按钮

**结果**：
- 订单列表中显示新生成的订单
- 订单状态为 Scene1
- 订单详情包括：名称、大小、优先级

---

### 2?? 收货并分配内存（Scene1 → Scene2）

将 Scene1 订单收货，自动分配内存

```csharp
// 单个订单收货
bool success = integrationService.AllocateMemoryForOrder(order, out string message);

// 批量处理所有Scene1订单
var result = integrationService.ProcessScene1Orders();
```

**UI 操作**：
1. 点击"?? 收货 (Scene1→Scene2)"按钮
2. 系统自动按优先级处理所有 Scene1 订单

**状态变化**：
```
订单状态：Scene1 → Scene2
内存状态：空闲 → 已分配
```

**结果消息示例**：
```
========== ?? 收货处理结果 ==========
[+] 成功收货: 5 个订单
[X] 收货失败: 0 个订单
------------------------------
[*] 详细信息:
[+] 订单 1: [+] 成功为进程 P1 分配了 100 KB 内存
[*] 订单 1 收货成功，已分配内存: P1
[>] 状态变更: Scene1 → Scene2
======================================
```

---

### 3?? 释放货物（Scene2 → Scene3）

取走货物，释放内存

```csharp
// 单个订单释放
bool success = integrationService.ReleaseMemoryForOrder(orderID, out string message);

// 批量处理所有Scene2订单
var result = integrationService.ProcessScene2Orders();
```

**UI 操作**：
1. 点击"?? 释放 (Scene2→Scene3)"按钮
2. 系统自动处理所有 Scene2 订单

**状态变化**：
```
订单状态：Scene2 → Scene3
内存状态：已分配 → 空闲
```

**结果消息示例**：
```
========== ?? 释放处理结果 ==========
[+] 成功释放: 5 个订单
[X] 释放失败: 0 个订单
------------------------------
[*] 详细信息:
[+] 订单 1: [+] 成功释放进程 P1 的 100 KB 内存
[*] 订单 1 已释放内存资源
[>] 状态变更: Scene2 → Scene3
====================================
```

---

## ?? 可视化说明

### 内存可视化（货架视图）

- **?? 绿色包裹**：空闲内存
- **?? 红色包裹**：已分配内存（Scene2 订单）
- **标签**：显示进程ID（如 P1, P2...）
- **尺寸**：显示内存大小（KB）
- **地址范围**：显示内存地址 [起始-结束]

### 统计信息

```
========== 订单状态统计 ==========
[>] Scene1 (待收货): 3 个
[*] Scene2 (已收货/内存已分配): 5 个
[+] Scene3 (已释放): 2 个
====================================
```

---

## ?? 完整示例

### 示例 1：基本流程

```csharp
// 1. 生成订单
for (int i = 0; i < 5; i++)
{
    var order = orderManager.GenerateOrder();
    // order.Status == OrderStatus.Scene1
}

// 2. 收货（Scene1 → Scene2）
var receiveResult = integrationService.ProcessScene1Orders();
// 所有订单变为 Scene2，内存已分配

// 3. 释放（Scene2 → Scene3）
var releaseResult = integrationService.ProcessScene2Orders();
// 所有订单变为 Scene3，内存已释放
```

### 示例 2：单个订单操作

```csharp
// 生成单个订单
var order = orderManager.GenerateOrder();
Console.WriteLine($"订单 {order.OrderID} 状态: {order.Status}"); // Scene1

// 收货
bool success = integrationService.AllocateMemoryForOrder(order, out string msg);
if (success)
{
    Console.WriteLine($"订单 {order.OrderID} 状态: {order.Status}"); // Scene2
}

// 释放
success = integrationService.ReleaseMemoryForOrder(order.OrderID, out msg);
if (success)
{
    Console.WriteLine($"订单 {order.OrderID} 状态: {order.Status}"); // Scene3
}
```

### 示例 3：错误处理

```csharp
// 尝试对非Scene1订单收货
var scene2Order = orderManager.GetOrdersByScene(OrderStatus.Scene2).First();
bool success = integrationService.AllocateMemoryForOrder(scene2Order, out string msg);
// 返回 false，msg = "[X] 订单 X 状态不是Scene1，当前状态: Scene2，无法收货"

// 尝试对非Scene2订单释放
var scene1Order = orderManager.GetOrdersByScene(OrderStatus.Scene1).First();
success = integrationService.ReleaseMemoryForOrder(scene1Order.OrderID, out msg);
// 返回 false，msg = "[!] 订单 X 没有分配内存资源，无法释放"
```

---

## ?? UI 按钮说明

### 订单-内存集成管理区域

| 按钮 | 功能 | 状态流转 |
|------|------|----------|
| ?? 随机生成订单 | 生成指定数量的新订单 | → Scene1 |
| ?? 收货 (Scene1→Scene2) | 处理所有待收货订单，分配内存 | Scene1 → Scene2 |
| ?? 释放 (Scene2→Scene3) | 处理所有已收货订单，释放内存 | Scene2 → Scene3 |

---

## ?? 注意事项

### 状态约束

1. **只能收货 Scene1 订单**
   - 尝试收货其他状态订单会返回错误

2. **只能释放 Scene2 订单**
   - 尝试释放其他状态订单会返回错误

3. **状态单向流动**
   - Scene1 → Scene2 → Scene3
   - 不支持逆向操作

### 内存分配失败

如果内存分配失败（空间不足或碎片过多）：

1. 订单保持 Scene1 状态
2. 不会建立内存映射关系
3. 错误消息会提示使用"内存紧凑"功能

**解决方案**：
- 点击"?? 内存紧凑"按钮整理内存
- 释放一些 Scene2 订单
- 增加总内存大小

---

## ?? 技术细节

### 内存映射管理

系统维护两个映射表：

```csharp
// 订单ID → 进程ID
Dictionary<int, string> orderToMemoryMap

// 进程ID → 订单ID
Dictionary<string, int> memoryToOrderMap
```

**映射建立**：收货时（Scene1 → Scene2）
**映射移除**：释放时（Scene2 → Scene3）

### 状态检查逻辑

```csharp
// 收货时检查
if (order.Status != OrderStatus.Scene1)
{
    return false; // 只接受 Scene1 订单
}

// 释放时检查
var order = orderManager.GetOrdersByScene(OrderStatus.Scene2)
    .FirstOrDefault(o => o.OrderID == orderID);
if (order == null)
{
    return false; // 只释放 Scene2 订单
}
```

---

## ?? 统计信息

### 集成统计

```
========== 订单-内存集成统计 ==========
[>] Scene1 (待收货): 3 个
[*] Scene2 (已收货/内存已分配): 5 个
[+] Scene3 (已释放): 2 个
[~] 活跃内存映射: 5
==========================================
```

### 获取统计信息

```csharp
string stats = integrationService.GetIntegrationStatistics();
Console.WriteLine(stats);
```

---

## ?? 常见问题

**Q1: 为什么我的订单收货失败？**

A: 可能的原因：
1. 订单不是 Scene1 状态
2. 内存空间不足
3. 内存碎片过多导致无法分配连续空间

**Q2: Scene4 和 Scene5 去哪了？**

A: 新的简化流程只使用三个状态（Scene1、Scene2、Scene3），
原来的 Scene4 和 Scene5 已废弃。

**Q3: 如何查看某个订单的内存分配情况？**

A:
```csharp
string status = integrationService.GetOrderMemoryStatus(orderID);
Console.WriteLine(status);
// 输出: [+] 订单 1 已分配内存: P1 (Scene2状态)
```

**Q4: 旧代码中的 ProcessScene5Orders 怎么办？**

A: 该方法已标记为废弃，但仍可使用（内部调用 ProcessScene2Orders）。
建议更新代码使用新方法：
```csharp
// 旧代码
integrationService.ProcessScene5Orders(); // 已废弃

// 新代码
integrationService.ProcessScene2Orders(); // 推荐
```

---

## ?? 动态演示

按3次 Tab 键可以启动动态演示，自动展示完整流程：
1. 生成订单（Scene1）
2. 收货分配内存（Scene1 → Scene2）
3. 模拟使用（Scene2）
4. 释放内存（Scene2 → Scene3）

---

## ?? 相关文档

- `docs/OrderMemoryIntegration.md` - 原始集成文档
- `docs/QuickStart_OrderMemory.md` - 快速开始指南
- `MEMORY_MANAGEMENT_GUIDE.md` - 内存管理指南

---

**更新日期**: 2024
**版本**: v2.0 - 简化三状态流程
**状态流转**: Scene1 → Scene2 → Scene3

