using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows.Media;
using MyWpfApp.Core;

namespace MyWpfApp.ViewModels
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        private string _currentStatus = "系统准备就绪，等待启动...";
        private string _orderEvents = "";
        private string _resourceEvents = "";
        private string _algorithmEvents = "";
        private string _errorEvents = "";
        private string _systemStatusText = "系统运行正常";
        private SolidColorBrush _systemStatusColor = new SolidColorBrush(Colors.Green);

        public string CurrentStatus
        {
            get => _currentStatus;
            set
            {
                _currentStatus = value;
                OnPropertyChanged();
            }
        }

        public string OrderEvents
        {
            get => _orderEvents;
            set
            {
                _orderEvents = value;
                OnPropertyChanged();
            }
        }

        public string ResourceEvents
        {
            get => _resourceEvents;
            set
            {
                _resourceEvents = value;
                OnPropertyChanged();
            }
        }

        public string AlgorithmEvents
        {
            get => _algorithmEvents;
            set
            {
                _algorithmEvents = value;
                OnPropertyChanged();
            }
        }

        public string ErrorEvents
        {
            get => _errorEvents;
            set
            {
                _errorEvents = value;
                OnPropertyChanged();
            }
        }

        public string SystemStatusText
        {
            get => _systemStatusText;
            set
            {
                _systemStatusText = value;
                OnPropertyChanged();
            }
        }

        public SolidColorBrush SystemStatusColor
        {
            get => _systemStatusColor;
            set
            {
                _systemStatusColor = value;
                OnPropertyChanged();
            }
        }

        public ICommand StartCommand { get; }
        public ICommand StopCommand { get; }
        public ICommand ClearLogsCommand { get; }

        public MainWindowViewModel()
        {
            StartCommand = new RelayCommand(_ => StartDaemon());
            StopCommand = new RelayCommand(_ => StopDaemon());
            ClearLogsCommand = new RelayCommand(_ => ClearLogs());

            // 订阅所有类型的事件
            var broker = DaemonProcess.Instance.Broker;

            broker.StatusReceived += msg =>
            {
                CurrentStatus = msg;
            };

            broker.OrderEventReceived += msg =>
            {
                OrderEvents = LimitLogSize(OrderEvents + $"{DateTime.Now:HH:mm:ss} {msg}\n");
            };

            broker.ResourceEventReceived += msg =>
            {
                ResourceEvents = LimitLogSize(ResourceEvents + $"{DateTime.Now:HH:mm:ss} {msg}\n");
            };

            broker.AlgorithmEventReceived += msg =>
            {
                AlgorithmEvents = LimitLogSize(AlgorithmEvents + $"{DateTime.Now:HH:mm:ss} {msg}\n");
            };

            broker.ErrorEventReceived += msg =>
            {
                ErrorEvents = LimitLogSize(ErrorEvents + $"{DateTime.Now:HH:mm:ss} {msg}\n");
            };

            // 订阅普通日志事件，用于系统启动/停止消息
            broker.LogReceived += msg =>
            {
                // 检测系统启动/停止消息
                if (msg.Contains("守护进程启动成功"))
                {
                    SystemStatusText = "系统运行中";
                    SystemStatusColor = new SolidColorBrush(Colors.Green);
                }
                else if (msg.Contains("守护进程已停止"))
                {
                    SystemStatusText = "系统已停止";
                    SystemStatusColor = new SolidColorBrush(Colors.Red);
                    CurrentStatus = "系统已停止";
                }
            };
        }

        private string LimitLogSize(string log, int maxLines = 200)
        {
            var lines = log.Split('\n');
            if (lines.Length > maxLines)
            {
                return string.Join("\n", lines, lines.Length - maxLines, maxLines);
            }
            return log;
        }

        private void ClearLogs()
        {
            OrderEvents = "";
            ResourceEvents = "";
            AlgorithmEvents = "";
            ErrorEvents = "";
        }

        private void StartDaemon()
        {
            DaemonProcess.Instance.Start();
        }

        private void StopDaemon()
        {
            DaemonProcess.Instance.Stop();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class RelayCommand : ICommand
    {
        private readonly Action<object?> _execute;
        private readonly Func<object?, bool>? _canExecute;

        public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;

        public void Execute(object? parameter) => _execute(parameter);

        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
    }
}