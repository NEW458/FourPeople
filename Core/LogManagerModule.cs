using System;
using System.IO;

namespace MyWpfApp.Core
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

            // 通过消息总线发布带时间戳的完整条目（保证前端/订阅者可以接收到完整信息）
            switch (type)
            {
                case LogType.Status:
                    _broker.PublishStatus(logEntry);
                    break;
                case LogType.Order:
                    _broker.PublishOrderEvent(logEntry);
                    break;
                case LogType.Resource:
                    _broker.PublishResourceEvent(logEntry);
                    break;
                case LogType.Algorithm:
                    _broker.PublishAlgorithmEvent(logEntry);
                    break;
                case LogType.Error:
                    _broker.PublishError(logEntry);
                    break;
                default:
                    _broker.PublishLog(logEntry);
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