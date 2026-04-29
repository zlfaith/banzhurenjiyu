using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace DesktopMessageApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private DateTime targetDate;
        private List<string> messages;
        private string countdownName;
        private double fontSize;
        private double countdownFontSize;
        private string textAlignment;
        private DispatcherTimer timer;
        private string configPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "班主任寄语与倒计时", "config.txt");

        public MainWindow()
        {
            InitializeComponent();
            messages = new List<string>();
            countdownName = "目标日期";
            fontSize = 18;
            countdownFontSize = 20;
            textAlignment = "Left";
            LoadConfig();
            StartTimer();
            UpdateCountdown();
            UpdateMessage();
        }

        private void StartTimer()
        {
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += (sender, e) => 
            {
                UpdateCountdown();
                UpdateMessage();
            };
            timer.Start();
        }

        private void UpdateCountdown()
        {
            if (targetDate > DateTime.Now)
            {
                TimeSpan timeLeft = targetDate - DateTime.Now;
                CountdownTextBlock.Text = $"距离{countdownName}还有 {timeLeft.Days} 天";
                TargetDateTextBlock.Text = $"{countdownName}：{targetDate.ToString("yyyy年MM月dd日")}";
            }
            else if (targetDate != default)
            {
                CountdownTextBlock.Text = $"{countdownName}已到达！";
                TargetDateTextBlock.Text = $"{countdownName}：{targetDate.ToString("yyyy年MM月dd日")}";
            }
            // 设置倒计时字体大小
            CountdownTextBlock.FontSize = countdownFontSize;
            TargetDateTextBlock.FontSize = countdownFontSize * 0.8; // 目标日期字体稍小
        }

        private void UpdateMessage()
        {
            if (messages.Count > 0)
            {
                // 根据当前星期几计算索引，周一到周日对应不同的寄语
                DayOfWeek dayOfWeek = DateTime.Now.DayOfWeek;
                int index;
                if (dayOfWeek == DayOfWeek.Sunday)
                {
                    // 周日对应索引6
                    index = 6;
                }
                else
                {
                    // 周一到周六对应索引0-5
                    index = (int)dayOfWeek - 1;
                }
                // 确保索引在有效范围内
                index = index % messages.Count;
                MessageTextBlock.Text = messages[index];
            }
            else
            {
                MessageTextBlock.Text = "默认寄语：努力学习，天天向上！";
            }
            // 设置字体大小
            MessageTextBlock.FontSize = fontSize;
            // 设置对齐方式
            switch (textAlignment)
            {
                case "Center":
                    MessageTextBlock.TextAlignment = TextAlignment.Center;
                    break;
                case "Right":
                    MessageTextBlock.TextAlignment = TextAlignment.Right;
                    break;
                default:
                    MessageTextBlock.TextAlignment = TextAlignment.Left;
                    break;
            }
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                DragMove();
            }
        }

        private void SettingsButton_Click(object sender, RoutedEventArgs e)
        {
            SettingsWindow settingsWindow = new SettingsWindow(messages, targetDate, countdownName, fontSize, countdownFontSize, textAlignment);
            settingsWindow.Owner = this;
            if (settingsWindow.ShowDialog() == true)
            {
                messages = settingsWindow.Messages;
                targetDate = settingsWindow.TargetDate;
                countdownName = settingsWindow.CountdownName;
                fontSize = settingsWindow.FontSize;
                countdownFontSize = settingsWindow.CountdownFontSize;
                textAlignment = settingsWindow.TextAlignment;
                UpdateMessage();
                UpdateCountdown();
                SaveConfig();
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void LoadConfig()
        {
            try
            {
                if (File.Exists(configPath))
                {
                    string[] lines = File.ReadAllLines(configPath);
                    if (lines.Length > 0)
                    {
                        // 第一行是倒计时名称
                        countdownName = lines[0];
                        
                        // 检查第二行是否为数字（字号大小）
                        if (lines.Length > 1 && double.TryParse(lines[1], out double size))
                        {
                            fontSize = size;
                            
                            // 检查第三行是否为数字（倒计时字号大小）
                            if (lines.Length > 2 && double.TryParse(lines[2], out double countdownSize))
                            {
                                countdownFontSize = countdownSize;
                                
                                // 检查第四行是否为对齐方式
                                if (lines.Length > 3)
                                {
                                    textAlignment = lines[3];
                                    // 第五行到倒数第二行是寄语
                                    for (int i = 4; i < lines.Length - 1; i++)
                                    {
                                        messages.Add(lines[i]);
                                    }
                                    // 最后一行是目标日期
                                    if (lines.Length > 4 && DateTime.TryParse(lines[lines.Length - 1], out DateTime date))
                                    {
                                        targetDate = date;
                                    }
                                }
                                else
                                {
                                    // 旧格式：第三行是对齐方式，第四行到倒数第二行是寄语，最后一行是目标日期
                                    if (lines.Length > 2)
                                    {
                                        textAlignment = lines[2];
                                        for (int i = 3; i < lines.Length - 1; i++)
                                        {
                                            messages.Add(lines[i]);
                                        }
                                        if (lines.Length > 3 && DateTime.TryParse(lines[lines.Length - 1], out DateTime date))
                                        {
                                            targetDate = date;
                                        }
                                    }
                                }
                            }
                            else
                            {
                                // 旧格式：第二行是字号，第三行是对齐方式，第四行到倒数第二行是寄语，最后一行是目标日期
                                if (lines.Length > 2)
                                {
                                    textAlignment = lines[2];
                                    for (int i = 3; i < lines.Length - 1; i++)
                                    {
                                        messages.Add(lines[i]);
                                    }
                                    if (lines.Length > 3 && DateTime.TryParse(lines[lines.Length - 1], out DateTime date))
                                    {
                                        targetDate = date;
                                    }
                                }
                            }
                        }
                        else
                        {
                            // 旧格式：第二行是寄语，最后一行是目标日期
                            for (int i = 1; i < lines.Length - 1; i++)
                            {
                                messages.Add(lines[i]);
                            }
                            if (lines.Length > 1 && DateTime.TryParse(lines[lines.Length - 1], out DateTime date))
                            {
                                targetDate = date;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载配置失败：{ex.Message}");
            }
        }

        private void SaveConfig()
        {
            try
            {
                // 确保目录存在
                string configDir = Path.GetDirectoryName(configPath);
                if (!Directory.Exists(configDir))
                {
                    Directory.CreateDirectory(configDir);
                }
                
                // 保存配置
                List<string> configLines = new List<string>();
                configLines.Add(countdownName);
                configLines.Add(fontSize.ToString());
                configLines.Add(countdownFontSize.ToString());
                configLines.Add(textAlignment);
                configLines.AddRange(messages);
                configLines.Add(targetDate.ToString());
                
                // 使用更安全的文件写入方式
                using (StreamWriter writer = new StreamWriter(configPath, false))
                {
                    foreach (string line in configLines)
                    {
                        writer.WriteLine(line);
                    }
                }
            }
            catch (Exception ex)
            {
                // 显示更详细的错误信息
                MessageBox.Show($"保存配置失败：{ex.Message}\n路径：{configPath}");
            }
        }
    }
}