using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Drawing.Printing;

namespace WindowsFormsApp1.PrintMachineServices
{
    /// <summary>
    /// PrintSettingPage.xaml 的交互逻辑
    /// </summary>
    public partial class PrintSettingPage : UserControl
    {
        // 定义返回事件
        public event EventHandler BackToMainRequested;

        public PrintSettingPage()
        {
            InitializeComponent();

            // 动态生成 1-100 的批量打印数量下拉项
            BatchPrintCountComboBox.Items.Clear();
            for (int i = 1; i <= 100; i++)
            {
                BatchPrintCountComboBox.Items.Add(new ComboBoxItem { Content = i.ToString() });
            }

            // 页面加载时自动搜索打印机
            LoadPrinters();
            
            // 加载保存的配置
            LoadSettings();
        }

        /// <summary>
        /// 加载系统中所有可用的打印机
        /// </summary>
        private void LoadPrinters()
        {
            try
            {
                // 清空 ComboBox
                PrinterComboBox.Items.Clear();

                // 方法1：使用 System.Drawing.Printing.PrinterSettings（推荐）
                // 获取所有已安装的打印机
                foreach (string printerName in PrinterSettings.InstalledPrinters)
                {
                    PrinterComboBox.Items.Add(printerName);
                }

                // 如果有打印机，选中默认打印机
                if (PrinterComboBox.Items.Count > 0)
                {
                    // 获取默认打印机
                    PrinterSettings printerSettings = new PrinterSettings();
                    string defaultPrinter = printerSettings.PrinterName;

                    // 在 ComboBox 中选中默认打印机
                    for (int i = 0; i < PrinterComboBox.Items.Count; i++)
                    {
                        if (PrinterComboBox.Items[i].ToString() == defaultPrinter)
                        {
                            PrinterComboBox.SelectedIndex = i;
                            break;
                        }
                    }

                    // 如果没有找到默认打印机，选中第一个
                    if (PrinterComboBox.SelectedIndex == -1)
                    {
                        PrinterComboBox.SelectedIndex = 0;
                    }
                }
                else
                {
                    // 没有找到打印机，添加提示信息
                    PrinterComboBox.Items.Add("未找到打印机");
                    PrinterComboBox.SelectedIndex = 0;
                    PrinterComboBox.IsEnabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载打印机列表失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                PrinterComboBox.Items.Add("加载失败");
                PrinterComboBox.SelectedIndex = 0;
                PrinterComboBox.IsEnabled = false;
            }
        }

        /// <summary>
        /// 返回按钮点击事件
        /// </summary>
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            // 触发返回事件
            BackToMainRequested?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// 刷新按钮点击事件
        /// </summary>
        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadPrinters();
            MessageBox.Show("打印机列表已刷新！", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        /// <summary>
        /// 获取当前选中的打印机名称
        /// </summary>
        public string GetSelectedPrinter()
        {
            if (PrinterComboBox.SelectedItem != null)
            {
                return PrinterComboBox.SelectedItem.ToString();
            }
            return string.Empty;
        }

        /// <summary>
        /// 刷新打印机列表
        /// </summary>
        public void RefreshPrinters()
        {
            LoadPrinters();
        }

        /// <summary>
        /// 测试打印标签按钮点击事件
        /// </summary>
        private void TestPrintLabelButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // 验证输入
                if (!ValidateTestInputs())
                {
                    return;
                }

                // 创建打印服务
                PrintService printService = new PrintService();

                // 设置打印机
                string selectedPrinter = GetSelectedPrinter();
                if (!string.IsNullOrEmpty(selectedPrinter) && selectedPrinter != "未找到打印机" && selectedPrinter != "加载失败")
                {
                    printService.SetPrinter(selectedPrinter);
                }

                // 设置纸张和边距
                SetPrintSettings(printService);

                // 设置打印数据
                double plcValue = double.Parse(TestPLCDataTextBox.Text);
                printService.SetPrintData(
                    qrCode: TestQRCodeTextBox.Text,
                    product: TestProductNameTextBox.Text,
                    plcValue: plcValue,
                    time: DateTime.Now,
                    remark: TestRemarksTextBox.Text
                );

                // 打印标签
                if (printService.PrintLabel())
                {
                    MessageBox.Show("标签打印成功！", "成功", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"打印失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// 测试打印报告按钮点击事件
        /// </summary>
        private void TestPrintReportButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // 验证输入
                if (!ValidateTestInputs())
                {
                    return;
                }

                // 创建打印服务
                PrintService printService = new PrintService();

                // 设置打印机
                string selectedPrinter = GetSelectedPrinter();
                if (!string.IsNullOrEmpty(selectedPrinter) && selectedPrinter != "未找到打印机" && selectedPrinter != "加载失败")
                {
                    printService.SetPrinter(selectedPrinter);
                }

                // 设置纸张和边距
                SetPrintSettings(printService);

                // 设置打印数据
                double plcValue = double.Parse(TestPLCDataTextBox.Text);
                printService.SetPrintData(
                    qrCode: TestQRCodeTextBox.Text,
                    product: TestProductNameTextBox.Text,
                    plcValue: plcValue,
                    time: DateTime.Now,
                    remark: TestRemarksTextBox.Text
                );

                // 打印报告
                if (printService.PrintReport())
                {
                    MessageBox.Show("报告打印成功！", "成功", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"打印失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// 测试批量打印按钮点击事件 - 根据设置生成多个二维码测试
        /// </summary>
        private void TestBatchPrintButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // 获取批量打印数量
                int batchCount = GetBatchPrintCount();

                // 获取布局模式
                bool isSingleRow = BatchPrintSingleRowCheckBox.IsChecked == true;

                // 创建打印服务
                PrintService printService = new PrintService();

                // 设置打印机
                string selectedPrinter = GetSelectedPrinter();
                if (!string.IsNullOrEmpty(selectedPrinter) && selectedPrinter != "未找到打印机" && selectedPrinter != "加载失败")
                {
                    printService.SetPrinter(selectedPrinter);
                }

                // 设置纸张和边距
                SetPrintSettings(printService);

                // 设置批量打印参数
                printService.SetBatchPrintCount(batchCount);
                printService.SetLayoutMode(isSingleRow);
                printService.SetBatchRowGap(GetBatchRowGap());

                // 生成批量打印测试数据
                List<PrintService.BatchPrintItem> batchItems = new List<PrintService.BatchPrintItem>();
                string baseQRCode = TestQRCodeTextBox.Text;
                for (int i = 1; i <= batchCount; i++)
                {
                    batchItems.Add(new PrintService.BatchPrintItem
                    {
                        QRCode = $"{baseQRCode}-{i:D3}"
                    });
                }
                printService.SetBatchPrintData(batchItems);

                // 打印批量二维码
                if (printService.PrintBatchQRCodes())
                {
                    string mode = isSingleRow ? "单排居中" : $"双排（间隔 {GetBatchRowGap()} 字符）";
                    MessageBox.Show($"批量打印 {batchCount} 个二维码成功！\n布局模式: {mode}", "成功", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"批量打印失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// 获取批量打印数量
        /// </summary>
        private int GetBatchPrintCount()
        {
            // 可编辑 ComboBox：优先读取 Text（用户输入），否则读取 SelectedItem
            string text = BatchPrintCountComboBox.Text;
            if (string.IsNullOrWhiteSpace(text) && BatchPrintCountComboBox.SelectedItem != null)
            {
                text = (BatchPrintCountComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "10";
            }

            if (int.TryParse(text, out int count))
            {
                // 限制在 1-100 范围
                return Math.Max(1, Math.Min(100, count));
            }
            return 10;
        }

        /// <summary>
        /// 获取布局模式
        /// </summary>
        public bool GetSingleRowLayout()
        {
            return BatchPrintSingleRowCheckBox.IsChecked == true;
        }

        /// <summary>
        /// 获取双排间隔字符数
        /// </summary>
        private int GetBatchRowGap()
        {
            // 可编辑 ComboBox：优先读取 Text（用户输入），否则读取 SelectedItem
            string text = BatchRowGapComboBox.Text;
            if (string.IsNullOrWhiteSpace(text) && BatchRowGapComboBox.SelectedItem != null)
            {
                text = (BatchRowGapComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "0";
            }

            if (int.TryParse(text, out int gap))
            {
                // 限制在 0-50 范围
                return Math.Max(0, Math.Min(50, gap));
            }
            return 0;
        }

        /// <summary>
        /// 测试打印预览按钮点击事件
        /// </summary>
        private void TestPrintPreviewButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // 获取批量打印数量和布局模式
                int batchCount = GetBatchPrintCount();
                bool isSingleRow = BatchPrintSingleRowCheckBox.IsChecked == true;

                // 创建打印服务
                PrintService printService = new PrintService();

                // 设置打印机
                string selectedPrinter = GetSelectedPrinter();
                if (!string.IsNullOrEmpty(selectedPrinter) && selectedPrinter != "未找到打印机" && selectedPrinter != "加载失败")
                {
                    printService.SetPrinter(selectedPrinter);
                }

                // 设置纸张和边距
                SetPrintSettings(printService);

                // 设置批量打印参数
                printService.SetBatchPrintCount(batchCount);
                printService.SetLayoutMode(isSingleRow);
                printService.SetBatchRowGap(GetBatchRowGap());

                // 生成随机16位二维码数据
                Random random = new Random();
                List<PrintService.BatchPrintItem> batchItems = new List<PrintService.BatchPrintItem>();
                for (int i = 1; i <= batchCount; i++)
                {
                    // 生成16位随机数（大写字母+数字）
                    string randomQR = GenerateRandomCode(16);
                    batchItems.Add(new PrintService.BatchPrintItem
                    {
                        QRCode = randomQR,
                        ProductName = $"测试产品-{i:D2}",
                        PLCData = Math.Round(random.NextDouble() * 10, 3),
                        ScanTime = DateTime.Now.AddSeconds(i),
                        Remark = "随机预览数据"
                    });
                }
                printService.SetBatchPrintData(batchItems);

                // 显示批量二维码预览
                printService.ShowBatchPrintPreview();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"打印预览失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// 生成指定长度的随机字符码（0-9, A-Z）
        /// </summary>
        private string GenerateRandomCode(int length)
        {
            const string chars = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            Random random = new Random();
            char[] result = new char[length];
            for (int i = 0; i < length; i++)
            {
                result[i] = chars[random.Next(chars.Length)];
            }
            return new string(result);
        }

        /// <summary>
        /// 保存设置按钮点击事件
        /// </summary>
        private void SaveSettingsButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SaveSettings();
                MessageBox.Show("设置已保存！", "成功", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存设置失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// 加载保存的配置
        /// </summary>
        private void LoadSettings()
        {
            try
            {
                // 加载打印机选择
                string savedPrinter = WindowsFormsApp1.Properties.Settings.Default.PrinterName;
                if (!string.IsNullOrEmpty(savedPrinter))
                {
                    for (int i = 0; i < PrinterComboBox.Items.Count; i++)
                    {
                        if (PrinterComboBox.Items[i].ToString() == savedPrinter)
                        {
                            PrinterComboBox.SelectedIndex = i;
                            break;
                        }
                    }
                }

                // 加载纸张设置
                PaperWidthTextBox.Text = WindowsFormsApp1.Properties.Settings.Default.PaperWidth.ToString();
                PaperHeightTextBox.Text = WindowsFormsApp1.Properties.Settings.Default.PaperHeight.ToString();

                // 加载边距设置
                MarginLeftTextBox.Text = WindowsFormsApp1.Properties.Settings.Default.MarginLeft.ToString();
                MarginRightTextBox.Text = WindowsFormsApp1.Properties.Settings.Default.MarginRight.ToString();
                MarginTopTextBox.Text = WindowsFormsApp1.Properties.Settings.Default.MarginTop.ToString();
                MarginBottomTextBox.Text = WindowsFormsApp1.Properties.Settings.Default.MarginBottom.ToString();

                // 加载字体大小设置
                int titleSize = WindowsFormsApp1.Properties.Settings.Default.TitleFontSize;
                int contentSize = WindowsFormsApp1.Properties.Settings.Default.ContentFontSize;
                int smallSize = WindowsFormsApp1.Properties.Settings.Default.SmallFontSize;

                // 设置标题字体大小
                for (int i = 0; i < TitleFontSizeComboBox.Items.Count; i++)
                {
                    if (((ComboBoxItem)TitleFontSizeComboBox.Items[i]).Content.ToString() == titleSize.ToString())
                    {
                        TitleFontSizeComboBox.SelectedIndex = i;
                        break;
                    }
                }

                // 设置内容字体大小
                for (int i = 0; i < ContentFontSizeComboBox.Items.Count; i++)
                {
                    if (((ComboBoxItem)ContentFontSizeComboBox.Items[i]).Content.ToString() == contentSize.ToString())
                    {
                        ContentFontSizeComboBox.SelectedIndex = i;
                        break;
                    }
                }

                // 设置小字体大小
                for (int i = 0; i < SmallFontSizeComboBox.Items.Count; i++)
                {
                    if (((ComboBoxItem)SmallFontSizeComboBox.Items[i]).Content.ToString() == smallSize.ToString())
                    {
                        SmallFontSizeComboBox.SelectedIndex = i;
                        break;
                    }
                }

                // 加载打印选项
                AutoPrintLabelCheckBox.IsChecked = WindowsFormsApp1.Properties.Settings.Default.AutoPrintLabel;
                AutoPrintReportCheckBox.IsChecked = WindowsFormsApp1.Properties.Settings.Default.AutoPrintReport;
                PrintQRCodeCheckBox.IsChecked = WindowsFormsApp1.Properties.Settings.Default.PrintQRCode;

                // 加载批量打印数量（直接设置 Text，兼容任意 1-100 数值）
                int batchCount = WindowsFormsApp1.Properties.Settings.Default.BatchPrintCount;
                batchCount = Math.Max(1, Math.Min(100, batchCount));
                BatchPrintCountComboBox.Text = batchCount.ToString();

                // 加载布局模式
                BatchPrintSingleRowCheckBox.IsChecked = WindowsFormsApp1.Properties.Settings.Default.BatchPrintSingleRow;

                // 加载双排间隔字符数（默认 0=连续不空）
                int batchRowGap = WindowsFormsApp1.Properties.Settings.Default.BatchRowGap;
                batchRowGap = Math.Max(0, Math.Min(100, batchRowGap));
                BatchRowGapComboBox.Text = batchRowGap.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载配置失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// 保存配置
        /// </summary>
        private void SaveSettings()
        {
            try
            {
                // 保存打印机选择
                if (PrinterComboBox.SelectedItem != null)
                {
                    WindowsFormsApp1.Properties.Settings.Default.PrinterName = PrinterComboBox.SelectedItem.ToString();
                }

                // 保存纸张设置
                if (double.TryParse(PaperWidthTextBox.Text, out double width))
                {
                    WindowsFormsApp1.Properties.Settings.Default.PaperWidth = width;
                }
                if (double.TryParse(PaperHeightTextBox.Text, out double height))
                {
                    WindowsFormsApp1.Properties.Settings.Default.PaperHeight = height;
                }

                // 保存边距设置
                if (double.TryParse(MarginLeftTextBox.Text, out double left))
                {
                    WindowsFormsApp1.Properties.Settings.Default.MarginLeft = left;
                }
                if (double.TryParse(MarginRightTextBox.Text, out double right))
                {
                    WindowsFormsApp1.Properties.Settings.Default.MarginRight = right;
                }
                if (double.TryParse(MarginTopTextBox.Text, out double top))
                {
                    WindowsFormsApp1.Properties.Settings.Default.MarginTop = top;
                }
                if (double.TryParse(MarginBottomTextBox.Text, out double bottom))
                {
                    WindowsFormsApp1.Properties.Settings.Default.MarginBottom = bottom;
                }

                // 保存字体大小设置
                if (TitleFontSizeComboBox.SelectedItem != null)
                {
                    string titleText = ((ComboBoxItem)TitleFontSizeComboBox.SelectedItem).Content.ToString();
                    if (int.TryParse(titleText, out int titleSize))
                    {
                        WindowsFormsApp1.Properties.Settings.Default.TitleFontSize = titleSize;
                    }
                }

                if (ContentFontSizeComboBox.SelectedItem != null)
                {
                    string contentText = ((ComboBoxItem)ContentFontSizeComboBox.SelectedItem).Content.ToString();
                    if (int.TryParse(contentText, out int contentSize))
                    {
                        WindowsFormsApp1.Properties.Settings.Default.ContentFontSize = contentSize;
                    }
                }

                if (SmallFontSizeComboBox.SelectedItem != null)
                {
                    string smallText = ((ComboBoxItem)SmallFontSizeComboBox.SelectedItem).Content.ToString();
                    if (int.TryParse(smallText, out int smallSize))
                    {
                        WindowsFormsApp1.Properties.Settings.Default.SmallFontSize = smallSize;
                    }
                }

                // 保存打印选项
                WindowsFormsApp1.Properties.Settings.Default.AutoPrintLabel = AutoPrintLabelCheckBox.IsChecked == true;
                WindowsFormsApp1.Properties.Settings.Default.AutoPrintReport = AutoPrintReportCheckBox.IsChecked == true;
                WindowsFormsApp1.Properties.Settings.Default.PrintQRCode = PrintQRCodeCheckBox.IsChecked == true;

                // 保存批量打印数量
                int batchCount = GetBatchPrintCount();
                WindowsFormsApp1.Properties.Settings.Default.BatchPrintCount = batchCount;

                // 保存布局模式
                WindowsFormsApp1.Properties.Settings.Default.BatchPrintSingleRow = BatchPrintSingleRowCheckBox.IsChecked == true;

                // 保存双排间隔字符数
                WindowsFormsApp1.Properties.Settings.Default.BatchRowGap = GetBatchRowGap();

                // 保存到文件
                WindowsFormsApp1.Properties.Settings.Default.Save();
            }
            catch (Exception ex)
            {
                throw new Exception($"保存配置时出错: {ex.Message}");
            }
        }

        /// <summary>
        /// 验证测试输入数据
        /// </summary>
        private bool ValidateTestInputs()
        {
            // 验证二维码
            if (string.IsNullOrWhiteSpace(TestQRCodeTextBox.Text))
            {
                MessageBox.Show("请输入二维码数据！", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
                TestQRCodeTextBox.Focus();
                return false;
            }

            // 验证产品名称
            if (string.IsNullOrWhiteSpace(TestProductNameTextBox.Text))
            {
                MessageBox.Show("请输入产品名称！", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
                TestProductNameTextBox.Focus();
                return false;
            }

            // 验证游隙值
            if (!double.TryParse(TestPLCDataTextBox.Text, out double plcValue))
            {
                MessageBox.Show("游隙值必须是有效的数字！", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
                TestPLCDataTextBox.Focus();
                return false;
            }

            return true;
        }

        /// <summary>
        /// 设置打印参数（纸张大小和边距）
        /// </summary>
        private void SetPrintSettings(PrintService printService)
        {
            // 获取纸张设置
            if (double.TryParse(PaperWidthTextBox.Text, out double width) &&
                double.TryParse(PaperHeightTextBox.Text, out double height))
            {
                printService.SetPaperSize(width, height);
            }

            // 获取边距设置
            if (double.TryParse(MarginLeftTextBox.Text, out double left) &&
                double.TryParse(MarginRightTextBox.Text, out double right) &&
                double.TryParse(MarginTopTextBox.Text, out double top) &&
                double.TryParse(MarginBottomTextBox.Text, out double bottom))
            {
                printService.SetMargins(left, right, top, bottom);
            }

            // 获取字体大小设置（从ComboBox）
            int titleSize = 16, contentSize = 12, smallSize = 10;
            
            if (TitleFontSizeComboBox.SelectedItem != null)
            {
                string titleText = ((ComboBoxItem)TitleFontSizeComboBox.SelectedItem).Content.ToString();
                if (int.TryParse(titleText, out int tSize))
                    titleSize = tSize;
            }
            
            if (ContentFontSizeComboBox.SelectedItem != null)
            {
                string contentText = ((ComboBoxItem)ContentFontSizeComboBox.SelectedItem).Content.ToString();
                if (int.TryParse(contentText, out int cSize))
                    contentSize = cSize;
            }
            
            if (SmallFontSizeComboBox.SelectedItem != null)
            {
                string smallText = ((ComboBoxItem)SmallFontSizeComboBox.SelectedItem).Content.ToString();
                if (int.TryParse(smallText, out int sSize))
                    smallSize = sSize;
            }
            
            printService.SetFontSizes(titleSize, contentSize, smallSize);

            // 设置是否打印二维码
            printService.SetPrintQRCode(PrintQRCodeCheckBox.IsChecked == true);
        }

        /// <summary>
        /// 获取纸张宽度（毫米）
        /// </summary>
        public double GetPaperWidth()
        {
            if (double.TryParse(PaperWidthTextBox.Text, out double width))
            {
                return width;
            }
            return 210; // 默认A4宽度
        }

        /// <summary>
        /// 获取纸张高度（毫米）
        /// </summary>
        public double GetPaperHeight()
        {
            if (double.TryParse(PaperHeightTextBox.Text, out double height))
            {
                return height;
            }
            return 297; // 默认A4高度
        }
    }
}
