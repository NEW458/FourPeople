using System;

namespace DaemonDemo.Core
{
    public class MessageBroker
    {
        public event Action<string>? StatusReceived;      // 状态更新
        public event Action<string>? LogReceived;         // 普通日志
        public event Action<string>? OrderEventReceived;  // 订单事件
        public event Action<string>? ResourceEventReceived; // 资源事件
        public event Action<string>? AlgorithmEventReceived; // 算法事件
        public event Action<string>? ErrorEventReceived;  // 错误事件

        public void PublishStatus(string status) => StatusReceived?.Invoke(status);
        public void PublishLog(string log) => LogReceived?.Invoke(log);
        public void PublishOrderEvent(string orderEvent) => OrderEventReceived?.Invoke(orderEvent);
        public void PublishResourceEvent(string resourceEvent) => ResourceEventReceived?.Invoke(resourceEvent);
        public void PublishAlgorithmEvent(string algorithmEvent) => AlgorithmEventReceived?.Invoke(algorithmEvent);
        public void PublishError(string error) => ErrorEventReceived?.Invoke(error);
    }
}