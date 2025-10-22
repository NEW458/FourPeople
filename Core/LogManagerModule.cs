using System;
using System.IO;

namespace DaemonDemo.Core
{
    public class LogManagerModule
    {
        private readonly MessageBroker _broker;
        private readonly string logFilePath = "system_log.txt";

        public LogManagerModule(MessageBroker broker)
        {
            _broker = broker;
        }

        public void Log(string message, LogType type = LogType.Info)
        {
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string logEntry = $"[{timestamp}] {message}";

            // 控制台输出（带颜色）
            ConsoleWriteWithColor(logEntry, type);

            // 文件写入
            try
            {
                File.AppendAllText(logFilePath, logEntry + Environment.NewLine);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] 写入日志文件失败: {ex.Message}");
            }

            // 通过消息总线发布到对应的事件
            switch (type)
            {
                case LogType.Status:
                    _broker.PublishStatus(message);
                    break;
                case LogType.Order:
                    _broker.PublishOrderEvent(message);
                    break;
                case LogType.Resource:
                    _broker.PublishResourceEvent(message);
                    break;
                case LogType.Algorithm:
                    _broker.PublishAlgorithmEvent(message);
                    break;
                case LogType.Error:
                    _broker.PublishError(message);
                    break;
                default:
                    _broker.PublishLog(message);
                    break;
            }
        }

        private void ConsoleWriteWithColor(string message, LogType type)
        {
            ConsoleColor originalColor = Console.ForegroundColor;

            switch (type)
            {
                case LogType.Error:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
                case LogType.Order:
                    Console.ForegroundColor = ConsoleColor.Green;
                    break;
                case LogType.Resource:
                    Console.ForegroundColor = ConsoleColor.Blue;
                    break;
                case LogType.Algorithm:
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    break;
                case LogType.Status:
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.White;
                    break;
            }

            Console.WriteLine(message);
            Console.ForegroundColor = originalColor;
        }
    }

    public enum LogType
    {
        Info,
        Status,
        Order,
        Resource,
        Algorithm,
        Error
    }
}