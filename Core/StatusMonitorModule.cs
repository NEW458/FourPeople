using System;

namespace DaemonDemo.Core
{
    public class StatusMonitorModule
    {
        public string GetSystemStatus(int totalOrders, int activeOrders, int availableCars, int availableWorkers)
        {
            return $"系统状态 - 总订单:{totalOrders} 活跃订单:{activeOrders} 可用车辆:{availableCars} 空闲工人:{availableWorkers} | 时间: {DateTime.Now:T}";
        }
    }
}