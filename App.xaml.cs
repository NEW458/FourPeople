using System.Configuration;
using System.Data;
using System.Windows;

namespace MyWpfApp
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            
            // 添加全局异常处理
            this.DispatcherUnhandledException += (sender, args) =>
            {
                MessageBox.Show($"应用程序发生错误: {args.Exception.Message}\n\n详细信息:\n{args.Exception}", 
                               "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                args.Handled = true;
            };
        }
    }
}

