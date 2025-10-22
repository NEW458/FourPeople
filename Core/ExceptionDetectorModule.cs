using System;

namespace DaemonDemo.Core
{
    public class ExceptionDetectorModule
    {
        private readonly Random rand = new();
        public void Detect()
        {
            if (rand.Next(0, 50) == 1)
                throw new Exception("检测到模拟异常：模块响应超时！");
        }
    }
}
