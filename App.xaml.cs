using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using Microsoft.Win32;

namespace DesktopMessageApp
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            SetStartup();
        }

        private void SetStartup()
        {
            try
            {
                string appPath = System.Reflection.Assembly.GetExecutingAssembly().Location;
                string appName = "班主任寄语与倒计时";

                // 打开注册表项
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", true))
                {
                    if (key != null)
                    {
                        // 检查是否已经存在
                        object existingValue = key.GetValue(appName);
                        if (existingValue == null || existingValue.ToString() != appPath)
                        {
                            // 添加或更新开机自启动项
                            key.SetValue(appName, appPath);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // 静默处理异常，避免影响应用启动
            }
        }
    }
}