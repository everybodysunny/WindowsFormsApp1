using System;
using System.IO;
using System.IO.Ports;
using System.Windows.Forms;
using DataTable = System.Data.DataTable;
using System.Threading.Tasks;
using System.Threading;
using System.Linq;
using System.Data;
using System.Drawing;
using System.Text;
using System.Collections.Generic;
using WindowsFormsApp1.ModebusRTU;
using WindowsFormsApp1.PrintMachineServices;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private SerialPort serialPort = new SerialPort();
        SavaData savaData = new SavaData();

        private string qrCodeData = ""; // 用于存储从扫描枪接收的数据

        // 用于定时检测串口连接状态的计时器
        private System.Windows.Forms.Timer portCheckTimer;

        // 自动重连标志
        private bool autoConnectBodePort = false;

        private static string bodecomboBoxPort = "";
        private static string bodecomboBoxParity = "None";
        private static string bodecomboBoxStopBits = "1";
        private static string bodecomboBoxDataBits = "8";
        private static string bodecomboBoxBaudRate = "9600";

        // Modbus RTU 从站相关
        private ModbusRtuSlave modbusRtuSlave;
        private static string plcComPort = "";
        private static string plcBaudRate = "9600";
        private static string plcParity = "None";
        private static string plcDataBits = "8";
        private static string plcStopBits = "1";

        // 用户控件页面切换相关
        private Panel mainContentPanel; // 主内容面板
        private DataMangerUserControl dataManagementControl; // 数据管理用户控件
        private bool isShowingDataManagement = false; // 是否正在显示数据管理页面
        private DataManager dataManager = new DataManager(); // SQLite 数据库管理
        
        // 打印设置页面相关
        private System.Windows.Forms.Integration.ElementHost printSettingHost; // WPF控件宿主
        private bool isShowingPrintSetting = false; // 是否正在显示打印设置页面

        // PLC数据缓存
        private double? latestPLCData = null; // 最新接收到的PLC数据（null表示没有新数据）
        private DateTime? plcDataReceiveTime = null; // PLC数据接收时间

        // 扫描计数和批量打印相关
        private int scanCount = 0; // 当前扫描计数
        private List<ScanDataItem> batchScanData = new List<ScanDataItem>(); // 批量扫描数据缓存

        // 扫描数据项结构
        private class ScanDataItem
        {
            public string QRCode { get; set; }
            public string ProductName { get; set; }
            public double PLCData { get; set; }
            public DateTime ScanTime { get; set; }
        }

        public Form1()
        {
            InitializeComponent();

            //二维码串口属性填充
            SerialPortComboBoxFill BodeserialPortComboBoxFill = new SerialPortComboBoxFill();
            BodeserialPortComboBoxFill.FillParityComboBox(BodecomboBoxParity);
            BodeserialPortComboBoxFill.FillStopBitsComboBox(BodecomboBoxStopBits);
            BodeserialPortComboBoxFill.FillDataBitsComboBox(BodecomboBoxDataBits);
            BodeserialPortComboBoxFill.FillBaudRateComboBox(BodecomboBoxBaudRate);
            //初始化COMbox
            LoadComboBoxSelections();

            // 从配置文件加载二维码位数
            QRcodeTextbox.Text = Properties.Settings.Default.QRCodeLength.ToString();
            
            // 初始化日志框样式
            if (richTextBoxLog != null)
            {
                richTextBoxLog.Font = new Font("微软雅黑", 11);
                richTextBoxLog.ReadOnly = true;
                LogInfo("系统启动");
            }

            // 初始化主内容面板（用于用户控件切换）
            InitializeMainContentPanel();
            
            // 初始化 Modbus RTU 从站
            InitializeModbusSlave();

            // 初始化扫描计数显示
            UpdateScanCountLabel();
        }

        // 日志显示辅助方法（优化：使用BeginInvoke异步更新，避免阻塞）
        private void AppendLog(string message, Color color, bool bold = false)
        {
            if (richTextBoxLog.InvokeRequired)
            {
                // 使用BeginInvoke异步调用，不阻塞调用线程
                richTextBoxLog.BeginInvoke(new Action(() => AppendLog(message, color, bold)));
                return;
            }
            
            try
            {
                // 添加时间戳
                string timestamp = DateTime.Now.ToString("HH:mm:ss");
                string logMessage = $"[{timestamp}] {message}\n";
                
                // 限制日志长度，防止内存占用过大（保留最近5000行）
                if (richTextBoxLog.Lines.Length > 5000)
                {
                    richTextBoxLog.SuspendLayout(); // 暂停布局更新
                    string[] lines = richTextBoxLog.Lines;
                    richTextBoxLog.Lines = lines.Skip(1000).ToArray(); // 删除前1000行
                    richTextBoxLog.ResumeLayout(); // 恢复布局更新
                }
                
                // 保存当前选择位置
                int startIndex = richTextBoxLog.TextLength;
                richTextBoxLog.AppendText(logMessage);
                
                // 设置刚添加的文本样式
                richTextBoxLog.Select(startIndex, logMessage.Length);
                richTextBoxLog.SelectionColor = color;
                richTextBoxLog.SelectionFont = new Font(richTextBoxLog.Font.FontFamily, 12, bold ? FontStyle.Bold : FontStyle.Regular);
                
                // 滚动到最新内容
                richTextBoxLog.SelectionStart = richTextBoxLog.TextLength;
                richTextBoxLog.ScrollToCaret();
                
                // 取消选择
                richTextBoxLog.Select(richTextBoxLog.TextLength, 0);
            }
            catch
            {
                // 忽略日志显示错误，不影响主流程
            }
        }

        private void LogSuccess(string message)
        {
            AppendLog("✓ " + message, Color.Green, true);
            SaveLogToFile("SUCCESS", message);
        }

        private void LogError(string message)
        {
            AppendLog("✗ " + message, Color.Red, true);
            SaveLogToFile("ERROR", message);
        }

        private void LogWarning(string message)
        {
            AppendLog("⚠ " + message, Color.Orange, false);
            SaveLogToFile("WARNING", message);
        }

        private void LogInfo(string message)
        {
            AppendLog("ℹ " + message, Color.Blue, false);
            SaveLogToFile("INFO", message);
        }

        /// <summary>
        /// 刷新COM端口列表，并尝试保持当前选择
        /// </summary>
        private void RefreshComPorts()
        {
            // 使用Invoke确保在UI线程上执行
            this.Invoke((MethodInvoker)delegate
            {
                string selectedBodePort = BodecomboBoxPort.SelectedItem as string;
                string selectedPLCPort = PLCComportCombox?.SelectedItem as string;

                string[] ports = SerialPort.GetPortNames();
                Array.Sort(ports); // 排序以获得一致的顺序

                // 更新二维码扫描枪的COM口列表
                BodecomboBoxPort.Items.Clear();
                BodecomboBoxPort.Items.AddRange(ports);

                // 更新PLC的COM口列表
                if (PLCComportCombox != null)
                {
                    PLCComportCombox.Items.Clear();
                    PLCComportCombox.Items.AddRange(ports);
                }

                // 尝试恢复之前的选择
                if (!string.IsNullOrEmpty(selectedBodePort) && BodecomboBoxPort.Items.Contains(selectedBodePort))
                {
                    BodecomboBoxPort.SelectedItem = selectedBodePort;
                }

                // 尝试恢复PLC串口的选择
                if (!string.IsNullOrEmpty(selectedPLCPort) && PLCComportCombox != null && PLCComportCombox.Items.Contains(selectedPLCPort))
                {
                    PLCComportCombox.SelectedItem = selectedPLCPort;
                }
            });
        }

        // 保存日志到CSV文件（异步写入，避免阻塞）
        private async void SaveLogToFile(string level, string message)
        {
            await Task.Run(() =>
            {
                try
                {
                    string logFilePath = savaData.GetLogFilePathForToday();
                    if (logFilePath != null)
                    {
                        // 修改日志文件路径，使用operation_log_开头
                        logFilePath = logFilePath.Replace("log_", "operation_log_");
                        
                        string datetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        string csvRow = $"\"{datetime}\",\"{level}\",\"{message}\"";
                        
                        // 如果文件不存在，先创建表头
                        if (!File.Exists(logFilePath))
                        {
                            string header = "\"时间\",\"级别\",\"日志信息\"";
                            File.WriteAllText(logFilePath, header + Environment.NewLine, new UTF8Encoding(true));
                        }
                        
                        File.AppendAllText(logFilePath, csvRow + Environment.NewLine, new UTF8Encoding(true));
                    }
                }
                catch
                {
                    // 日志记录失败不影响主流程
                    Console.WriteLine($"日志文件写入失败: {message}");
                }
            });
        }

        private void LoadComboBoxSelections()
        {
            BodecomboBoxPort.SelectedItem = bodecomboBoxPort;
            BodecomboBoxParity.SelectedItem = bodecomboBoxParity;
            BodecomboBoxStopBits.SelectedItem = bodecomboBoxStopBits;
            BodecomboBoxDataBits.SelectedItem = bodecomboBoxDataBits;
            BodecomboBoxBaudRate.SelectedItem = bodecomboBoxBaudRate;
        }

        private void comboBox_SelectedIndexChanged()
        {
            if (BodecomboBoxPort.SelectedItem != null) bodecomboBoxPort = BodecomboBoxPort.SelectedItem.ToString();
            if (BodecomboBoxParity.SelectedItem != null) bodecomboBoxParity = BodecomboBoxParity.SelectedItem.ToString();
            if (BodecomboBoxStopBits.SelectedItem != null) bodecomboBoxStopBits = BodecomboBoxStopBits.SelectedItem.ToString();
            if (BodecomboBoxDataBits.SelectedItem != null) bodecomboBoxDataBits = BodecomboBoxDataBits.SelectedItem.ToString();
            if (BodecomboBoxBaudRate.SelectedItem != null) bodecomboBoxBaudRate = BodecomboBoxBaudRate.SelectedItem.ToString();
        }

        SerialPort serialClass1 = new SerialPort();

        private void btnOpenSerialPort_Click(object sender, EventArgs e)
        {
            // 此按钮现在作为自动连接功能的开关
            if (!autoConnectBodePort)
            {
                // 启用自动连接
                if (BodecomboBoxPort.SelectedItem == null || string.IsNullOrEmpty(BodecomboBoxPort.SelectedItem.ToString()))
                {
                    LogWarning("请为二维码扫描枪选择一个COM端口再启用自动连接。");
                    return;
                }
                autoConnectBodePort = true;
                btnOpenSerialPort.Text = "禁用自动连接";
                LogInfo("二维码扫描枪自动连接已启用。");
            }
            else
            {
                // 禁用自动连接
                autoConnectBodePort = false;
                btnOpenSerialPort.Text = "启用自动连接";
                if (serialClass1.IsOpen)
                {
                    try
                    {
                        serialClass1.Close();
                        LogInfo("二维码扫描枪串口已手动关闭。");
                    }
                    catch (Exception ex)
                    {
                        LogError($"关闭二维码串口时出错: {ex.Message}");
                    }
                }
                else
                {
                    LogInfo("二维码扫描枪自动连接已禁用。");
                }
            }
        }

        // btnCloseSerialPort_Click_1 方法不再需要，已被合并

        // 当发生底层串口错误时，仅关闭端口。定时器将负责尝试重连。
        private void HandleSerialError(SerialPort sp, SerialError eventType)
        {
            if (sp == null || !sp.IsOpen) return;

            string portName = sp.PortName;
            try
            {
                sp.Close();
                LogError($"串口 ({portName}) 发生错误 ({eventType}) 并已关闭。系统将尝试自动重连。");
            }
            catch (Exception ex)
            {
                LogError($"关闭出错的串口 ({portName}) 时发生异常: {ex.Message}");
            }
        }

        // 二维码扫描枪串口数据接收事件
        private void SerialClass1_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            SerialPort sp = (SerialPort)sender;
            try
            {
                qrCodeData = sp.ReadExisting();

                // 更新UI和保存文件必须在UI线程上进行
                this.Invoke((MethodInvoker)delegate
                {
                    ProcessAndSaveData();
                });
            }
            catch (Exception ex)
            {
                this.Invoke((MethodInvoker)delegate
                {
                    LogError($"处理二维码数据时出错: {ex.Message}");
                });
            }
        }

        // 统一处理数据和保存的逻辑
        private void ProcessAndSaveData()
        {
            // 1. 清理接收到的原始数据
            string cleanedData = qrCodeData.Trim();
            
            // 1.5 只处理第一个二维码（防御性编程，解决连续扫描问题）
            if (cleanedData.Contains("\r") || cleanedData.Contains("\n"))
            {
                string[] codes = cleanedData.Split(new[] { "\r\n", "\r", "\n" }, 
                                                  StringSplitOptions.RemoveEmptyEntries);
                if (codes.Length > 0)
                {
                    cleanedData = codes[0].Trim();
                    LogWarning($"检测到{codes.Length}个二维码，只处理第一个");
                }
            }

            // 2. 严格检查清理后的数据是否为空。如果是，则不进行任何操作。
            if (string.IsNullOrEmpty(cleanedData))
            {
                qrCodeData = ""; // 清空全局变量
                return;
            }

            // 3. 先显示二维码数据到界面（无论是否匹配）
            textBoxReceivedData.Text = cleanedData;

            // 4. 检查二维码位数是否符合配置（仅当勾选了"二维码长度校验"时）
            if (LenthVerCheckbox.Checked && Properties.Settings.Default.QRCodeLength > 0 && cleanedData.Length != Properties.Settings.Default.QRCodeLength)
            {
                LogError($"⚠ 校验失败：二维码位数不匹配 - 二维码: {cleanedData}, 实际位数: {cleanedData.Length}, 预期位数: {Properties.Settings.Default.QRCodeLength}");
                LogWarning($"⚠ 该二维码不计入批量打印计数");
                qrCodeData = ""; // 清空二维码数据，准备下次扫描
                return;
            }

            // 5. 校验二维码字符 - 根据产品校验规则验证（仅当勾选了"产品核对校验"时）
            if (ProductInfoVercheckBox.Checked && !ValidateQRCodeByProductRule(cleanedData))
            {
                LogWarning($"⚠ 该二维码不计入批量打印计数");
                qrCodeData = ""; // 清空二维码数据，准备下次扫描
                return;
            }

            // 6. 数据有效，继续保存逻辑

            // 使用数据库检查是否存在重复的二维码（检查最近7天的数据，仅当勾选了"二维码重复校验"时）
            try
            {
                bool isDuplicate = false;
                DateTime duplicateDate = DateTime.MinValue;
                
                if (ScanRepatVercheckBox.Checked)
                {
                    var searchData = dataManager.SearchData(cleanedData);
                    
                    // 计算7天前的日期
                    DateTime sevenDaysAgo = DateTime.Today.AddDays(-7);
                    
                    if (searchData != null && searchData.Rows.Count > 0)
                    {
                        // 检查是否有最近7天内的重复数据
                        foreach (DataRow row in searchData.Rows)
                        {
                            DateTime testDate = Convert.ToDateTime(row["TestDate"]);
                            // 检查日期是否在最近7天内（包括今天）
                            if (testDate.Date >= sevenDaysAgo && testDate.Date <= DateTime.Today)
                            {
                                isDuplicate = true;
                                duplicateDate = testDate;
                                break;
                            }
                        }
                    }
                }

                if (isDuplicate)
                {
                    // 日志中显示重复的二维码和重复数据的日期
                    LogError($"⚠ 校验失败：重复的二维码 - {cleanedData}（最近7天内已存在，日期: {duplicateDate:yyyy-MM-dd HH:mm:ss}）");
                    LogWarning($"⚠ 该二维码不计入批量打印计数");
                    qrCodeData = ""; // 清空二维码数据，准备下次扫描
                    return; // 不保存数据，不计数
                }
                else
                {
                    // 从ComboBox获取产品名称
                    string productName = "";
                    this.Invoke((MethodInvoker)delegate {
                        productName = ProducsNametSelectCombox.SelectedItem?.ToString() ?? "";
                    });
                    
                    // PLC数据处理逻辑
                    double plcDataToSave = -1; // 默认-1表示未校验
                    
                    // 检查是否勾选了PLC数据校验
                    bool needPLCVerify = false;
                    if (PLCDataVerifyCheckBox != null)
                    {
                        needPLCVerify = PLCDataVerifyCheckBox.Checked;
                    }
                    
                    if (needPLCVerify)
                    {
                        // 需要校验PLC数据
                        if (latestPLCData.HasValue)
                        {
                            // 有新的PLC数据
                            double plcValue = latestPLCData.Value;
                            decimal lowLimit = LowLimitnumericUpDown.Value;
                            decimal highLimit = HighLimitnumericUpDown.Value;
                            
                            // 判断PLC数据是否在范围内
                            if (plcValue >= (double)lowLimit && plcValue <= (double)highLimit)
                            {
                                // 数据合格
                                plcDataToSave = plcValue;
                                LogSuccess($"✓ PLC数据合格 - 值: {plcValue}, 范围: {lowLimit} - {highLimit}");
                            }
                            else
                            {
                                // 数据不合格（超过上限或低于下限）
                                string reason = plcValue < (double)lowLimit ? "低于下限" : "超过上限";
                                LogError($"✗ 检测数据不合格 - PLC值: {plcValue}, 范围: {lowLimit} - {highLimit}，原因: {reason}");
                                qrCodeData = ""; // 清空二维码数据
                                return; // 不保存数据
                            }
                            
                            // 清空PLC数据缓存（已使用）
                            latestPLCData = null;
                            plcDataReceiveTime = null;
                        }
                        else
                        {
                            // 没有新数据进入
                            LogError("✗ 没有新数据进入，无法保存");
                            qrCodeData = ""; // 清空二维码数据
                            return; // 不保存数据
                        }
                    }
                    
                    // 保存到 SQLite 数据库（包含PLC数据）
                    dataManager.InsertData(cleanedData, productName, plcDataToSave);
                    
                    if (needPLCVerify)
                    {
                        LogSuccess($"已保存 - 二维码: {cleanedData}, 产品: {productName}, PLC数据: {plcDataToSave}");
                    }
                    else
                    {
                        LogSuccess($"已保存 - 二维码: {cleanedData}, 产品: {productName}, PLC数据: 未校验(-1)");
                    }

                    // 清空二维码扫描枪串口的输入缓冲区
                    if (serialClass1.IsOpen)
                    {
                        serialClass1.DiscardInBuffer();
                    }

                    // 仅当勾选“是否执行打印”时：计数并添加到批量打印缓存（否则不计数、不打印）
                    if (PrintMachineControl != null && PrintMachineControl.Checked)
                    {
                        AddToBatchPrint(cleanedData, productName, plcDataToSave);
                    }
                }
            }
            catch (Exception ex)
            {
                LogError($"保存数据失败: {ex.Message}");
            }

            // 5. 清空数据，为下次接收做准备
            qrCodeData = "";
        }

        // 窗体关闭事件，确保所有资源被释放
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            // 停止并释放计时器
            if (portCheckTimer != null)
            {
                portCheckTimer.Stop();
                portCheckTimer.Dispose();
            }

            // 关闭二维码扫描枪串口
            if (serialClass1.IsOpen)
            {
                serialClass1.Close();
            }

            // 停止 Modbus RTU 从站
            if (modbusRtuSlave != null && modbusRtuSlave.IsRunning)
            {
                modbusRtuSlave.Stop();
            }
        }

        private void SaveSettingsButton_Click(object sender, EventArgs e)
        {
            // 保存二维码位数配置
            if (int.TryParse(QRcodeTextbox.Text, out int qrCodeLength))
            {
                Properties.Settings.Default.QRCodeLength = qrCodeLength;
            }
            else
            {
                LogError("二维码位数不是有效的数字，将使用默认值或上次保存的值。");
            }

            // 保存产品名称配置
            Properties.Settings.Default.proname = ProducsNametSelectCombox.SelectedItem?.ToString() ?? "";

            // 保存复选框配置
            Properties.Settings.Default.QRCodeLengthVerify = LenthVerCheckbox.Checked;
            Properties.Settings.Default.QRCodeDuplicateVerify = ScanRepatVercheckBox.Checked;
            Properties.Settings.Default.ProductInfoVerify = ProductInfoVercheckBox.Checked;
            
            // 保存PLC数据校验配置
            if (PLCDataVerifyCheckBox != null)
            {
                Properties.Settings.Default.PLCDataVerify = PLCDataVerifyCheckBox.Checked;
            }

            // 保存是否执行打印
            if (PrintMachineControl != null)
            {
                Properties.Settings.Default.ExecutePrint = PrintMachineControl.Checked;
            }

            // 保存上下限（游隙合格范围）
            Properties.Settings.Default.PLCDataLowLimit = LowLimitnumericUpDown.Value;
            Properties.Settings.Default.PLCDataHighLimit = HighLimitnumericUpDown.Value;

            Properties.Settings.Default.Save();
            LogSuccess($"配置已成功保存 - 二维码位数: {Properties.Settings.Default.QRCodeLength}, 产品名称: {Properties.Settings.Default.proname ?? "未设置"}, 下限: {LowLimitnumericUpDown.Value}, 上限: {HighLimitnumericUpDown.Value}");
        }

        // 移除不再需要的按钮和方法
        private void DataAccecpt_Button_Click(object sender, EventArgs e)
        {
            LogInfo("此按钮已停用。请分别打开两个串口，程序将自动开始接收数据");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // 窗体加载完成后，初始加载并开始监控COM口
            RefreshComPorts();

            // 加载配置
            LoadSettings();

            // 加载 PLC 串口参数
            LoadPLCComboBoxSelections();

            // 初始化并启动串口连接状态检测计时器
            portCheckTimer = new System.Windows.Forms.Timer();
            portCheckTimer.Interval = 2000; // 每2秒检查一次
            portCheckTimer.Tick += PortCheckTimer_Tick;
            portCheckTimer.Start();
        }

        /// <summary>
        /// 加载配置
        /// </summary>
        private void LoadSettings()
        {
            try
            {
                // 加载二维码位数
                if (QRcodeTextbox != null)
                {
                    QRcodeTextbox.Text = Properties.Settings.Default.QRCodeLength.ToString();
                }

                // 初始化产品名称 ComboBox（会从配置恢复 proname 选中项）
                InitializeProductComboBox();
                
                // 加载复选框配置
                LenthVerCheckbox.Checked = Properties.Settings.Default.QRCodeLengthVerify;
                ScanRepatVercheckBox.Checked = Properties.Settings.Default.QRCodeDuplicateVerify;
                ProductInfoVercheckBox.Checked = Properties.Settings.Default.ProductInfoVerify;
                
                if (PLCDataVerifyCheckBox != null)
                {
                    PLCDataVerifyCheckBox.Checked = Properties.Settings.Default.PLCDataVerify;
                }

                // 加载是否执行打印
                if (PrintMachineControl != null)
                {
                    PrintMachineControl.CheckedChanged -= PrintMachineControl_CheckedChanged;
                    PrintMachineControl.Checked = Properties.Settings.Default.ExecutePrint;
                    PrintMachineControl.CheckedChanged += PrintMachineControl_CheckedChanged;
                }

                // 加载上下限（暂时取消 ValueChanged 避免触发保存）
                if (LowLimitnumericUpDown != null && HighLimitnumericUpDown != null)
                {
                    LowLimitnumericUpDown.ValueChanged -= NumericUpDown_ValueChanged;
                    HighLimitnumericUpDown.ValueChanged -= NumericUpDown_ValueChanged;
                    decimal low = Properties.Settings.Default.PLCDataLowLimit;
                    decimal high = Properties.Settings.Default.PLCDataHighLimit;
                    if (low >= LowLimitnumericUpDown.Minimum && low <= LowLimitnumericUpDown.Maximum)
                        LowLimitnumericUpDown.Value = low;
                    if (high >= HighLimitnumericUpDown.Minimum && high <= HighLimitnumericUpDown.Maximum)
                        HighLimitnumericUpDown.Value = high;
                    LowLimitnumericUpDown.ValueChanged += NumericUpDown_ValueChanged;
                    HighLimitnumericUpDown.ValueChanged += NumericUpDown_ValueChanged;
                }
                
                LogInfo("配置加载成功");
            }
            catch (Exception ex)
            {
                LogError($"加载配置失败: {ex.Message}");
            }
        }

        // 产品校验规则数据管理器
        private ProductFindUserControl.SanVerDataManger.ScanDataVerifyManger productVerifyDataManager;

        /// <summary>
        /// 初始化产品名称 ComboBox - 从数据库加载所有产品名称
        /// </summary>
        private void InitializeProductComboBox()
        {
            try
            {
                // 初始化数据管理器
                if (productVerifyDataManager == null)
                {
                    productVerifyDataManager = new ProductFindUserControl.SanVerDataManger.ScanDataVerifyManger();
                }

                // 清空现有项
                ProducsNametSelectCombox.Items.Clear();

                // 从数据库获取所有规则
                var dt = productVerifyDataManager.GetAllRules();

                // 添加所有产品名称到 ComboBox（去重）
                var productNames = new System.Collections.Generic.HashSet<string>();
                foreach (System.Data.DataRow row in dt.Rows)
                {
                    string productName = row["ProductName"]?.ToString() ?? "";
                    if (!string.IsNullOrEmpty(productName) && !productNames.Contains(productName))
                    {
                        productNames.Add(productName);
                        ProducsNametSelectCombox.Items.Add(productName);
                    }
                }

                // 加载保存的产品名称并选中
                string savedProductName = Properties.Settings.Default.proname ?? "";
                if (!string.IsNullOrEmpty(savedProductName) && ProducsNametSelectCombox.Items.Contains(savedProductName))
                {
                    ProducsNametSelectCombox.SelectedItem = savedProductName;
                    // 同时更新校验信息显示
                    UpdateVerifyInfoByProductName(savedProductName);
                }

                // 订阅选择变化事件（先取消再订阅，避免重复）
                ProducsNametSelectCombox.SelectedIndexChanged -= ProducsNametSelectCombox_SelectedIndexChanged;
                ProducsNametSelectCombox.SelectedIndexChanged += ProducsNametSelectCombox_SelectedIndexChanged;
            }
            catch (Exception ex)
            {
                LogError($"初始化产品列表失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 产品选择变化事件 - 更新校验信息并保存配置
        /// </summary>
        private void ProducsNametSelectCombox_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedProduct = ProducsNametSelectCombox.SelectedItem?.ToString() ?? "";
            if (!string.IsNullOrEmpty(selectedProduct))
            {
                // 更新校验信息显示
                UpdateVerifyInfoByProductName(selectedProduct);

                // 同步更新 ProductVerifyInfo 的勾选状态
                if (ProductVerifyControl != null)
                {
                    ProductVerifyControl.UpdateSelectionByProductName(selectedProduct);
                }

                // 保存到配置
                Properties.Settings.Default.proname = selectedProduct;
                Properties.Settings.Default.Save();
            }
        }

        /// <summary>
        /// 根据产品名称更新校验信息显示
        /// </summary>
        private void UpdateVerifyInfoByProductName(string productName)
        {
            try
            {
                if (productVerifyDataManager == null) return;

                // 从数据库查询该产品的校验规则
                var dt = productVerifyDataManager.SearchByProductName(productName);
                if (dt.Rows.Count > 0)
                {
                    var row = dt.Rows[0];
                    int startPos = Convert.ToInt32(row["StartPosition"] ?? 0);
                    int endPos = Convert.ToInt32(row["EndPosition"] ?? 0);
                    string expectedValue = row["ExpectedValue"]?.ToString() ?? "";
                    string description = row["Description"]?.ToString() ?? "";

                    VerifyInfoPreviewLable.Text = $"产品: {productName}\n" +
                                                  $"校验位置: {startPos} - {endPos}\n" +
                                                  $"期望值: {expectedValue}\n" +
                                                  $"描述: {description}";
                }
            }
            catch (Exception ex)
            {
                LogError($"更新校验信息失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 根据产品校验规则验证二维码
        /// </summary>
        /// <param name="qrCode">二维码数据</param>
        /// <returns>验证通过返回true，否则返回false</returns>
        private bool ValidateQRCodeByProductRule(string qrCode)
        {
            try
            {
                // 获取当前选中的产品名称
                string productName = Properties.Settings.Default.proname ?? "";
                
                // 如果没有选中产品，跳过校验
                if (string.IsNullOrEmpty(productName))
                {
                    return true;
                }

                // 从数据库获取该产品的校验规则
                if (productVerifyDataManager == null)
                {
                    productVerifyDataManager = new ProductFindUserControl.SanVerDataManger.ScanDataVerifyManger();
                }

                var dt = productVerifyDataManager.SearchByProductName(productName);
                if (dt.Rows.Count == 0)
                {
                    // 没有找到校验规则，跳过校验
                    return true;
                }

                var row = dt.Rows[0];
                int startPos = Convert.ToInt32(row["StartPosition"] ?? 0);
                int endPos = Convert.ToInt32(row["EndPosition"] ?? 0);
                string expectedValue = row["ExpectedValue"]?.ToString() ?? "";

                // 如果没有设置期望值，跳过校验
                if (string.IsNullOrEmpty(expectedValue))
                {
                    return true;
                }

                // 如果位置是 0-0，跳过校验
                if (startPos == 0 && endPos == 0)
                {
                    return true;
                }

                // 用户输入的位置从1开始，转换为索引（从0开始）
                int startIndex = startPos - 1;
                int endIndex = endPos - 1;

                // 检查二维码长度是否足够
                if (qrCode.Length <= endIndex)
                {
                    LogError($"数据不匹配，请重新校验二维码是否正确 - 二维码: {qrCode}, 长度不足({qrCode.Length})，无法提取第{startPos}位到第{endPos}位");
                    return false;
                }

                // 提取二维码指定位置的字符（第startPos位到第endPos位）
                int length = endIndex - startIndex + 1;
                if (length <= 0)
                {
                    length = expectedValue.Length;
                }
                
                string actualValue = qrCode.Substring(startIndex, Math.Min(length, qrCode.Length - startIndex));

                // 比较提取的值与期望值
                if (actualValue == expectedValue)
                {
                    LogInfo($"校验通过 - 产品: {productName}, 位置: {startPos}-{endPos}, 期望值: {expectedValue}, 实际值: {actualValue}");
                    return true;
                }
                else
                {
                    LogError($"⚠ 校验失败：数据不匹配 - 二维码: {qrCode}, 产品: {productName}, 位置: {startPos}-{endPos}, 期望值: {expectedValue}, 实际值: {actualValue}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogError($"校验二维码失败: {ex.Message}");
                return false;
            }
        }

        // 以下是ComboBox事件
        private void BodecomboBoxPort_SelectedIndexChanged(object sender, EventArgs e) { comboBox_SelectedIndexChanged(); }
        private void BodecomboBoxBaudRate_SelectedIndexChanged(object sender, EventArgs e) { comboBox_SelectedIndexChanged(); }
        private void BodecomboBoxParity_SelectedIndexChanged(object sender, EventArgs e) { comboBox_SelectedIndexChanged(); }
        private void BodecomboBoxDataBits_SelectedIndexChanged(object sender, EventArgs e) { comboBox_SelectedIndexChanged(); }
        private void BodecomboBoxStopBits_SelectedIndexChanged(object sender, EventArgs e) { comboBox_SelectedIndexChanged(); }

        /// <summary>
        /// 重写窗口过程以捕获设备更改消息
        /// </summary>
        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            // WM_DEVICECHANGE 消息
            if (m.Msg == 0x219)
            {
                // 检查WParam以确定事件类型
                // DBT_DEVICEARRIVAL: 设备插入并可用
                // DBT_DEVICEREMOVECOMPLETE: 设备已移除
                if (m.WParam.ToInt32() == 0x8000 || m.WParam.ToInt32() == 0x8004)
                {
                    // 静默刷新COM端口列表以响应硬件变更，不记录日志以避免信息过载。
                    // 只有当一个已打开的端口被拔出时，才由PortCheckTimer记录错误日志。
                    RefreshComPorts();
                }
            }
        }

        /// <summary>
        /// 定时器事件，用于维护串口的自动连接状态。
        /// </summary>
        private void PortCheckTimer_Tick(object sender, EventArgs e)
        {
            if (autoConnectBodePort && !serialClass1.IsOpen)
            {
                AttemptConnectBodePort();
            }
        }

        private void AttemptConnectBodePort()
        {
            try
            {
                string portName = "";
                this.Invoke((MethodInvoker)delegate {
                    portName = BodecomboBoxPort.SelectedItem as string;
                });

                if (string.IsNullOrEmpty(portName)) return; // 如果没有选择端口，则不尝试连接

                // 检查端口是否存在
                if (!SerialPort.GetPortNames().Contains(portName))
                {
                    // 不记录日志，避免在设备拔出时刷屏。下次定时器会再次检查。
                    return;
                }

                // 从UI线程获取最新的串口配置
                int baudRate = 0;
                Parity parity = Parity.None;
                StopBits stopBits = StopBits.One;
                int dataBits = 8;
                this.Invoke((MethodInvoker)delegate {
                    baudRate = int.Parse(BodecomboBoxBaudRate.SelectedItem.ToString());
                    parity = (Parity)Enum.Parse(typeof(Parity), BodecomboBoxParity.SelectedItem.ToString(), true);
                    stopBits = (StopBits)Enum.Parse(typeof(StopBits), BodecomboBoxStopBits.SelectedItem.ToString());
                    dataBits = int.Parse(BodecomboBoxDataBits.SelectedItem.ToString());
                });

                serialClass1.PortName = portName;
                serialClass1.BaudRate = baudRate;
                serialClass1.Parity = parity;
                serialClass1.StopBits = stopBits;
                serialClass1.DataBits = dataBits;

                // 确保事件只被注册一次
                serialClass1.DataReceived -= SerialClass1_DataReceived;
                serialClass1.ErrorReceived -= (s, args) => HandleSerialError(s as SerialPort, args.EventType);
                serialClass1.DataReceived += SerialClass1_DataReceived;
                serialClass1.ErrorReceived += (s, args) => HandleSerialError(s as SerialPort, args.EventType);

                serialClass1.Open();
                LogSuccess($"二维码扫描枪串口 ({portName}) 已自动连接。");
            }
            catch (Exception ex)
            {
                LogError($"自动连接二维码串口失败: {ex.Message}");
                // 连接失败后，禁用自动连接，让用户手动处理
                autoConnectBodePort = false;
                this.Invoke((MethodInvoker)delegate {
                    btnOpenSerialPort.Text = "启用自动连接";
                });
            }
        }

        /// <summary>
        /// 初始化主内容面板（在InitializeComponent后调用）
        /// </summary>
        private void InitializeMainContentPanel()
        {
            // 创建主内容面板来承载用户控件
            mainContentPanel = new Panel();
            mainContentPanel.Name = "mainContentPanel";
            mainContentPanel.Dock = DockStyle.Fill;
            mainContentPanel.Visible = false;
            mainContentPanel.BackColor = Color.White;
            this.Controls.Add(mainContentPanel);
            mainContentPanel.BringToFront();
        }

        /// <summary>
        /// 数据管理按钮点击事件 - 切换到数据管理页面
        /// </summary>
        private void DataMangerButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isShowingDataManagement)
                {
                    // 显示数据管理页面
                    ShowDataManagementPage();
                    DataMangerButton.Text = "返回主页面";
                    isShowingDataManagement = true;
                }
                else
                {
                    // 返回主页面
                    HideDataManagementPage();
                    DataMangerButton.Text = "数据管理";
                    isShowingDataManagement = false;
                }
            }
            catch (Exception ex)
            {
                LogError($"切换页面失败: {ex.Message}");
                MessageBox.Show($"无法切换页面：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 显示数据管理页面
        /// </summary>
        private void ShowDataManagementPage()
        {
            if (mainContentPanel == null)
            {
                InitializeMainContentPanel();
            }

            // 隐藏产品校验控件（如果存在）
            if (ProductVerifyControl != null)
            {
                ProductVerifyControl.Visible = false;
                IsshowingVerify = false;
            }

            // 创建数据管理用户控件（如果还没创建）
            if (dataManagementControl == null)
            {
                dataManagementControl = new DataMangerUserControl();
                dataManagementControl.Dock = DockStyle.Fill;
                // 订阅返回事件
                dataManagementControl.BackToMainRequested += (s, e) => 
                {
                    HideDataManagementPage();
                    DataMangerButton.Text = "数据管理";
                    isShowingDataManagement = false;
                };
                mainContentPanel.Controls.Add(dataManagementControl);
            }

            // 显示数据管理控件
            dataManagementControl.Visible = true;

            // 显示面板
            mainContentPanel.Visible = true;
            mainContentPanel.BringToFront();
            
            LogInfo("切换到数据管理页面");
        }

        /// <summary>
        /// 隐藏数据管理页面，返回主页面
        /// </summary>
        private void HideDataManagementPage()
        {
            if (mainContentPanel != null)
            {
                mainContentPanel.Visible = false;
                mainContentPanel.SendToBack();
            }
            
            LogInfo("返回主页面");
        }
        #region 产品二维码配方弹窗

        private ProductFindUserControl.ProductVerifyInfo ProductVerifyControl;
        private bool IsshowingVerify=false;
        private void productNameFindButton_Click(object sender, EventArgs e)
        {// if 判断：如果当前【没有】显示产品校验页面
         // !IsshowingVerify 的意思是 "IsshowingVerify 不是 true"
            if (!IsshowingVerify)
            {  // ===== 这部分代码：显示产品校验页面 =====

                // 检查数据管理控件是否存在（不是null）
                if (dataManagementControl != null)
                    // 把数据管理控件隐藏掉，避免两个控件重叠显示
                   {dataManagementControl.Visible = false;} 
                // 把数据管理的状态标记设为 false（表示没有显示）
                isShowingDataManagement = false;
                // 把数据管理按钮的文字改回"数据管理"
                DataMangerButton.Text = "数据管理";
                // 检查产品校验控件是否还没创建（等于null）
                if (ProductVerifyControl == null)
                {
                    // new 关键字：创建一个新的 ProductVerifyInfo 控件实例
                    ProductVerifyControl = new ProductFindUserControl.ProductVerifyInfo();
                    // 设置控件的 Dock 属性为 Fill
                    // Fill 的意思是：控件会自动填满它所在容器的全部空间
                    ProductVerifyControl.Dock = DockStyle.Fill;
                    //订阅返回事件
                    ProductVerifyControl.BackToMainRequested += (s, args) =>
                    {
                        mainContentPanel.Visible = false;
                        IsshowingVerify = false;
                    };
                    // 订阅校验规则选中事件 - 当勾选启用时，将信息显示到前端
                    ProductVerifyControl.VerifyRuleSelected += (s, ruleArgs) =>
                    {
                        // 将校验规则信息显示到 VerifyInfoPreviewLable
                        VerifyInfoPreviewLable.Text = $"产品: {ruleArgs.ProductName}\n" +
                                                      $"校验位置: {ruleArgs.StartPosition} - {ruleArgs.EndPosition}\n" +
                                                      $"期望值: {ruleArgs.ExpectedValue}\n" +
                                                      $"描述: {ruleArgs.Description}";
                        
                        // 将产品名称添加到 ComboBox 并选中
                        if (!string.IsNullOrEmpty(ruleArgs.ProductName))
                        {
                            // 如果不存在则添加
                            if (!ProducsNametSelectCombox.Items.Contains(ruleArgs.ProductName))
                            {
                                ProducsNametSelectCombox.Items.Add(ruleArgs.ProductName);
                            }
                            // 选中该项
                            ProducsNametSelectCombox.SelectedItem = ruleArgs.ProductName;
                            
                            // 保存到配置，下次打开时保持选择
                            Properties.Settings.Default.proname = ruleArgs.ProductName;
                            Properties.Settings.Default.Save();
                        }
                    };
                    // 订阅数据变更事件 - 当编辑/删除产品时刷新主界面
                    ProductVerifyControl.DataChanged += (s, args) =>
                    {
                        // 重新加载产品列表到 ComboBox
                        InitializeProductComboBox();
                    };
                    // 把这个控件添加到 mainContentPanel 面板的 Controls 集合中
                    // 这样控件就会显示在面板里面
                    mainContentPanel.Controls.Add(ProductVerifyControl);
                }
                // 把产品校验控件设为可见
                ProductVerifyControl.Visible= true;
                // 把内容面板设为可见（面板里面装着控件）
                mainContentPanel.Visible= true;
                // BringToFront() 方法：把面板移到最前面，盖住下面的内容
                mainContentPanel.BringToFront();
                // 更新状态标记：现在正在显示产品校验页面了
                IsshowingVerify = true;
            }
            else
            {  // ===== 这部分代码：返回主页面 =====
               // 如果已经在显示产品校验页面，再点按钮就是想返回
               //返回主界面
               // 把内容面板隐藏掉，这样就能看到主页面了
                mainContentPanel.Visible = false;
                // 更新状态标记：现在没有显示产品校验页面了
                IsshowingVerify = false;
            }

        }
        #endregion

        #region PLC 串口事件处理

        /// <summary>
        /// PLC 打开串口按钮点击事件
        /// </summary>
        private void PLCSPortOpenbutton_Click(object sender, EventArgs e)
        {
            try
            {
                LogInfo("点击了PLC打开串口按钮");

                if (modbusRtuSlave == null || !modbusRtuSlave.IsRunning)
                {
                    // 从界面获取参数
                    if (PLCComportCombox.SelectedItem == null)
                    {
                        LogWarning("请选择PLC串口");
                        MessageBox.Show("请先选择PLC串口！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    plcComPort = PLCComportCombox.SelectedItem.ToString();
                    plcBaudRate = PLCBaudratecomboBox.SelectedItem?.ToString() ?? "9600";
                    plcParity = PLCCheckdigitcombox.SelectedItem?.ToString() ?? "None";
                    plcDataBits = plcDatabitCombox.SelectedItem?.ToString() ?? "8";
                    plcStopBits = PlcStopBitcomboBox.SelectedItem?.ToString() ?? "1";

                    LogInfo($"PLC串口参数 - COM口:{plcComPort}, 波特率:{plcBaudRate}, 校验位:{plcParity}, 数据位:{plcDataBits}, 停止位:{plcStopBits}");

                    // 保存配置
                    SavePLCSettings();

                    // 启动从站
                    StartModbusSlave();

                    if (modbusRtuSlave != null && modbusRtuSlave.IsRunning)
                    {
                        PLCSPortOpenbutton.Text = "关闭串口";
                        PLCSPortOpenbutton.BackColor = Color.Red;
                        LogSuccess("PLC串口已打开，按钮状态已更新");
                    }
                    else
                    {
                        LogError("PLC串口启动失败，从站未运行");
                        MessageBox.Show("PLC串口启动失败，请检查串口参数！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    // 停止从站
                    LogInfo("准备关闭PLC串口");
                    StopModbusSlave();
                    PLCSPortOpenbutton.Text = "打开串口";
                    PLCSPortOpenbutton.BackColor = Color.FromArgb(52, 152, 219);
                    LogSuccess("PLC串口已关闭，按钮状态已更新");
                }
            }
            catch (Exception ex)
            {
                LogError($"PLC串口操作失败: {ex.Message}\n堆栈: {ex.StackTrace}");
                MessageBox.Show($"操作失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// PLC ComboBox 选择变化事件
        /// </summary>
        private void PLCComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (PLCComportCombox.SelectedItem != null)
                plcComPort = PLCComportCombox.SelectedItem.ToString();
            if (PLCBaudratecomboBox.SelectedItem != null)
                plcBaudRate = PLCBaudratecomboBox.SelectedItem.ToString();
            if (PLCCheckdigitcombox.SelectedItem != null)
                plcParity = PLCCheckdigitcombox.SelectedItem.ToString();
            if (plcDatabitCombox.SelectedItem != null)
                plcDataBits = plcDatabitCombox.SelectedItem.ToString();
            if (PlcStopBitcomboBox.SelectedItem != null)
                plcStopBits = PlcStopBitcomboBox.SelectedItem.ToString();
            
            // 自动保存配置
            SavePLCSettings();
        }

        /// <summary>
        /// 刷新 PLC COM 端口列表
        /// </summary>
        private void RefreshPLCComPorts()
        {
            try
            {
                string selectedPort = PLCComportCombox.SelectedItem as string;

                string[] ports = SerialPort.GetPortNames();
                Array.Sort(ports);

                PLCComportCombox.Items.Clear();
                PLCComportCombox.Items.AddRange(ports);

                // 尝试恢复之前的选择
                if (!string.IsNullOrEmpty(selectedPort) && PLCComportCombox.Items.Contains(selectedPort))
                {
                    PLCComportCombox.SelectedItem = selectedPort;
                }
            }
            catch (Exception ex)
            {
                LogError($"刷新PLC串口列表失败: {ex.Message}");
            }
        }

        #endregion

        #region Modbus RTU 从站功能（PLC数据接收）

        /// <summary>
        /// 初始化 Modbus RTU 从站
        /// </summary>
        private void InitializeModbusSlave()
        {
            try
            {
                // 从配置文件加载 PLC 串口参数
                plcComPort = Properties.Settings.Default.PLCComPort ?? "";
                plcBaudRate = Properties.Settings.Default.PLCBaudRate ?? "9600";
                plcParity = Properties.Settings.Default.PLCParity ?? "None";
                plcDataBits = Properties.Settings.Default.PLCDataBits ?? "8";
                plcStopBits = Properties.Settings.Default.PLCStopBits ?? "1";

                // 加载上下限配置（添加详细日志）
                try
                {
                    decimal lowLimit = Properties.Settings.Default.PLCDataLowLimit;
                    decimal highLimit = Properties.Settings.Default.PLCDataHighLimit;
                    
                    LogInfo($"从配置加载上下限 - 下限:{lowLimit}, 上限:{highLimit}");
                    
                    // 暂时移除事件处理，避免在初始化时触发保存
                    LowLimitnumericUpDown.ValueChanged -= NumericUpDown_ValueChanged;
                    HighLimitnumericUpDown.ValueChanged -= NumericUpDown_ValueChanged;
                    
                    // 确保值在 NumericUpDown 的范围内
                    if (lowLimit >= LowLimitnumericUpDown.Minimum && lowLimit <= LowLimitnumericUpDown.Maximum)
                    {
                        LowLimitnumericUpDown.Value = lowLimit;
                    }
                    else
                    {
                        LogWarning($"下限值 {lowLimit} 超出范围，使用默认值 0");
                        LowLimitnumericUpDown.Value = 0;
                    }
                    
                    if (highLimit >= HighLimitnumericUpDown.Minimum && highLimit <= HighLimitnumericUpDown.Maximum)
                    {
                        HighLimitnumericUpDown.Value = highLimit;
                    }
                    else
                    {
                        LogWarning($"上限值 {highLimit} 超出范围，使用默认值 100");
                        HighLimitnumericUpDown.Value = 100;
                    }
                    
                    // 重新添加事件处理
                    LowLimitnumericUpDown.ValueChanged += NumericUpDown_ValueChanged;
                    HighLimitnumericUpDown.ValueChanged += NumericUpDown_ValueChanged;
                }
                catch (Exception ex)
                {
                    LogError($"加载上下限配置失败: {ex.Message}");
                    LowLimitnumericUpDown.Value = 0;
                    HighLimitnumericUpDown.Value = 100;
                }

                LogInfo($"Modbus RTU 从站已初始化 - 下限:{LowLimitnumericUpDown.Value}, 上限:{HighLimitnumericUpDown.Value}");
            }
            catch (Exception ex)
            {
                LogError($"初始化 Modbus 从站失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 填充 PLC 串口参数到 ComboBox
        /// </summary>
        private void LoadPLCComboBoxSelections()
        {
            try
            {
                // 填充 COM 口
                string[] ports = SerialPort.GetPortNames();
                Array.Sort(ports);
                PLCComportCombox.Items.Clear();
                PLCComportCombox.Items.AddRange(ports);

                // 填充其他参数
                SerialPortComboBoxFill fillHelper = new SerialPortComboBoxFill();
                fillHelper.FillBaudRateComboBox(PLCBaudratecomboBox);
                fillHelper.FillParityComboBox(PLCCheckdigitcombox);
                fillHelper.FillDataBitsComboBox(plcDatabitCombox);
                fillHelper.FillStopBitsComboBox(PlcStopBitcomboBox);

                // 选中保存的值
                if (!string.IsNullOrEmpty(plcComPort) && PLCComportCombox.Items.Contains(plcComPort))
                    PLCComportCombox.SelectedItem = plcComPort;
                
                if (PLCBaudratecomboBox.Items.Contains(plcBaudRate))
                    PLCBaudratecomboBox.SelectedItem = plcBaudRate;
                
                if (PLCCheckdigitcombox.Items.Contains(plcParity))
                    PLCCheckdigitcombox.SelectedItem = plcParity;
                
                if (plcDatabitCombox.Items.Contains(plcDataBits))
                    plcDatabitCombox.SelectedItem = plcDataBits;
                
                if (PlcStopBitcomboBox.Items.Contains(plcStopBits))
                    PlcStopBitcomboBox.SelectedItem = plcStopBits;
            }
            catch (Exception ex)
            {
                LogError($"加载PLC串口参数失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 启动 Modbus RTU 从站
        /// </summary>
        private void StartModbusSlave()
        {
            try
            {
                LogInfo("开始启动 Modbus RTU 从站...");

                if (modbusRtuSlave != null && modbusRtuSlave.IsRunning)
                {
                    LogWarning("Modbus 从站已经在运行中");
                    return;
                }

                // 验证串口参数
                if (string.IsNullOrEmpty(plcComPort))
                {
                    LogError("PLC串口参数无效：COM口为空");
                    MessageBox.Show("请先选择PLC串口！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 从界面获取串口参数
                string portName = plcComPort;
                int baudRate = int.Parse(plcBaudRate);
                Parity parity = (Parity)Enum.Parse(typeof(Parity), plcParity, true);
                int dataBits = int.Parse(plcDataBits);
                StopBits stopBits = (StopBits)Enum.Parse(typeof(StopBits), plcStopBits);

                LogInfo($"创建从站实例 - 端口:{portName}, 波特率:{baudRate}, 校验:{parity}, 数据位:{dataBits}, 停止位:{stopBits}");

                // 创建从站实例
                modbusRtuSlave = new ModbusRtuSlave()
                {
                    PortName = portName,
                    BaudRate = baudRate,
                    Parity = parity,
                    DataBits = dataBits,
                    StopBits = stopBits,
                    SlaveId = 2  // 从站地址
                };

                LogInfo("订阅从站事件...");

                // 订阅事件
                modbusRtuSlave.OnSlaveStarted += ModbusSlave_OnSlaveStarted;
                modbusRtuSlave.OnSlaveStopped += ModbusSlave_OnSlaveStopped;
                modbusRtuSlave.OnDataReceived += ModbusSlave_OnDataReceived;
                modbusRtuSlave.OnError += ModbusSlave_OnError;

                LogInfo("调用从站 Start() 方法...");

                // 启动从站
                bool success = modbusRtuSlave.Start();
                
                LogInfo($"从站 Start() 方法返回: {success}");

                if (success)
                {
                    LogSuccess($"Modbus RTU 从站已启动 - 端口:{portName}, 从站地址:1");
                }
                else
                {
                    LogError("Modbus RTU 从站启动失败 - Start() 返回 false");
                    MessageBox.Show("Modbus RTU 从站启动失败！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                LogError($"启动 Modbus 从站失败: {ex.Message}\n堆栈: {ex.StackTrace}");
                MessageBox.Show($"启动失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 停止 Modbus RTU 从站
        /// </summary>
        private void StopModbusSlave()
        {
            try
            {
                if (modbusRtuSlave != null && modbusRtuSlave.IsRunning)
                {
                    modbusRtuSlave.Stop();
                    LogInfo("Modbus RTU 从站已停止");
                    // 更新按钮状态
                    // btnPLCOpenPort.Text = "打开串口";
                    // btnPLCOpenPort.BackColor = Color.Green;
                }
            }
            catch (Exception ex)
            {
                LogError($"停止 Modbus 从站失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 从站启动事件
        /// </summary>
        private void ModbusSlave_OnSlaveStarted(object sender, string message)
        {
            this.Invoke((MethodInvoker)delegate
            {
                LogSuccess(message);
            });
        }

        /// <summary>
        /// 从站停止事件
        /// </summary>
        private void ModbusSlave_OnSlaveStopped(object sender, string message)
        {
            this.Invoke((MethodInvoker)delegate
            {
                LogInfo(message);
            });
        }

        /// <summary>
        /// 从站接收到数据事件（重要！）
        /// </summary>
        private void ModbusSlave_OnDataReceived(object sender, ModbusDataReceivedEventArgs e)
        {
            this.Invoke((MethodInvoker)delegate
            {
                try
                {
                    // 显示接收到的数据
                    LogSuccess($"收到PLC数据: {e.ToString()}");

                    // 如果是写多个寄存器（功能码 0x10）
                    if (e.FunctionCode == 16 && e.Data != null && e.Data.Length > 0)
                    {
                        // 显示详细数据
                        StringBuilder sb = new StringBuilder();
                        sb.AppendLine($"PLC写入数据 - 起始地址: {e.StartAddress}");
                        for (int i = 0; i < e.Data.Length; i++)
                        {
                            sb.AppendLine($"  寄存器 {e.StartAddress + i} = {e.Data[i]}");
                        }
                        LogInfo(sb.ToString());

                        // 处理数据并更新界面（游隙显示在 ProcessPLCData 中用转换后的值更新）
                        ProcessPLCData(e.StartAddress, e.Data);
                    }
                }
                catch (Exception ex)
                {
                    LogError($"处理PLC数据失败: {ex.Message}");
                }
            });
        }

        /// <summary>
        /// 从站错误事件
        /// </summary>
        private void ModbusSlave_OnError(object sender, string message)
        {
            this.Invoke((MethodInvoker)delegate
            {
                LogError($"Modbus从站错误: {message}");
            });
        }

        /// <summary>
        /// 处理接收到的 PLC 数据
        /// </summary>
        private void ProcessPLCData(ushort startAddress, ushort[] data)
        {
            try
            {
                // 获取上下限值
                decimal lowLimit = LowLimitnumericUpDown.Value;
                decimal highLimit = HighLimitnumericUpDown.Value;

                // 更新PLC数据缓存（使用第一个寄存器的值作为PLC数据，除以1000得到真实游隙值）
                if (data.Length > 0)
                {
                    // PLC发送的原始值需要除以1000才是真实的游隙数据
                    double rawValue = data[0];
                    double realValue = rawValue / 1000.0;
                    
                    latestPLCData = realValue; // 缓存转换后的真实游隙数据
                    plcDataReceiveTime = DateTime.Now; // 记录接收时间
                    LogInfo($"PLC数据已缓存 - 原始值: {rawValue}, 真实游隙值: {realValue:F3}, 时间: {plcDataReceiveTime.Value:HH:mm:ss}");

                    // 游隙框显示转换后的值（mm），例如 0.073 而非 "地址4096: 73"
                    if (PLCDatatextBOX != null)
                        PLCDatatextBOX.Text = realValue.ToString("F3");
                }

                // 只对第一个寄存器（游隙值）做合格判定并打日志，其余寄存器可能是状态/预留，不参与判定
                if (data.Length > 0)
                {
                    ushort rawValue = data[0];
                    double realValue = rawValue / 1000.0;
                    ushort address = (ushort)startAddress;

                    if (realValue >= (double)lowLimit && realValue <= (double)highLimit)
                        LogSuccess($"✓ 合格 - 寄存器{address}: 原始值={rawValue}, 游隙值={realValue:F3} (范围: {lowLimit} - {highLimit})");
                    else
                    {
                        string reason = realValue < (double)lowLimit ? "低于下限" : "超过上限";
                        LogError($"✗ 不合格 - 寄存器{address}: 原始值={rawValue}, 游隙值={realValue:F3} (范围: {lowLimit} - {highLimit})，原因: {reason}");
                    }
                }

                // 根据起始地址和数据内容进行不同的处理
                // 这里是示例，您可以根据实际需求修改
                if (startAddress == 500 && data.Length >= 3)
                {
                    // 假设寄存器500-502存储的是：频率、命令、加速时间
                    ushort frequency = data[0];
                    ushort command = data[1];
                    ushort accelTime = data[2];

                    LogInfo($"PLC控制参数 - 频率: {frequency / 100.0:F2}Hz, 命令: {command}, 加速时间: {accelTime / 10.0:F1}秒");

                    // 可以保存到数据库
                    string remarks = $"PLC数据-频率:{frequency},命令:{command},加速:{accelTime}";
                    dataManager.InsertData(
                        qrCode: $"PLC_{DateTime.Now:yyyyMMddHHmmss}",
                        productName: "PLC控制数据",
                        remarks: remarks
                    );
                }
            }
            catch (Exception ex)
            {
                LogError($"处理PLC数据失败: {ex.Message}");
            }
        }

        /// <summary>
        /// NumericUpDown 值变化事件 - 自动保存配置
        /// </summary>
        private void NumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            SavePLCSettings();
        }

        /// <summary>
        /// 保存 PLC 串口配置
        /// </summary>
        private void SavePLCSettings()
        {
            try
            {
                // 保存到配置文件
                Properties.Settings.Default.PLCComPort = plcComPort;
                Properties.Settings.Default.PLCBaudRate = plcBaudRate;
                Properties.Settings.Default.PLCParity = plcParity;
                Properties.Settings.Default.PLCDataBits = plcDataBits;
                Properties.Settings.Default.PLCStopBits = plcStopBits;
                
                // 保存上下限配置
                Properties.Settings.Default.PLCDataLowLimit = LowLimitnumericUpDown.Value;
                Properties.Settings.Default.PLCDataHighLimit = HighLimitnumericUpDown.Value;
                
                Properties.Settings.Default.Save();

                LogSuccess($"PLC串口配置已保存 - COM口:{plcComPort}, 波特率:{plcBaudRate}, 下限:{LowLimitnumericUpDown.Value}, 上限:{HighLimitnumericUpDown.Value}");
            }
            catch (Exception ex)
            {
                LogError($"保存PLC配置失败: {ex.Message}");
            }
        }

        #endregion

        #region 打印设置页面

        /// <summary>
        /// 打印设置按钮点击事件 - 切换到打印设置页面
        /// </summary>
        private void PrintSettingButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isShowingPrintSetting)
                {
                    // 显示打印设置页面
                    ShowPrintSettingPage();
                    PrintSettingButton.Text = "返回主页面";
                    isShowingPrintSetting = true;
                }
                else
                {
                    // 返回主页面
                    HidePrintSettingPage();
                    PrintSettingButton.Text = "打印设置";
                    isShowingPrintSetting = false;
                }
            }
            catch (Exception ex)
            {
                LogError($"切换打印设置页面失败: {ex.Message}");
                MessageBox.Show($"无法切换页面：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 显示打印设置页面（WPF UserControl）
        /// </summary>
        private void ShowPrintSettingPage()
        {
            if (mainContentPanel == null)
            {
                InitializeMainContentPanel();
            }

            // 隐藏数据管理控件（如果存在）
            if (dataManagementControl != null)
            {
                dataManagementControl.Visible = false;
                isShowingDataManagement = false;
                DataMangerButton.Text = "数据管理";
            }

            // 隐藏产品校验控件（如果存在）
            if (ProductVerifyControl != null)
            {
                ProductVerifyControl.Visible = false;
                IsshowingVerify = false;
            }

            // 创建 ElementHost 来承载 WPF 控件（如果还没创建）
            if (printSettingHost == null)
            {
                printSettingHost = new System.Windows.Forms.Integration.ElementHost();
                printSettingHost.Dock = DockStyle.Fill;
                
                // 创建 WPF 打印设置页面
                var printSettingPage = new PrintMachineServices.PrintSettingPage();
                
                // 订阅返回事件
                printSettingPage.BackToMainRequested += (s, e) =>
                {
                    HidePrintSettingPage();
                    PrintSettingButton.Text = "打印设置";
                    isShowingPrintSetting = false;
                };
                
                printSettingHost.Child = printSettingPage;
                
                mainContentPanel.Controls.Add(printSettingHost);
            }

            // 显示打印设置控件
            printSettingHost.Visible = true;

            // 显示面板
            mainContentPanel.Visible = true;
            mainContentPanel.BringToFront();
            
            LogInfo("切换到打印设置页面");
        }

        /// <summary>
        /// 隐藏打印设置页面，返回主页面
        /// </summary>
        private void HidePrintSettingPage()
        {
            if (printSettingHost != null)
            {
                printSettingHost.Visible = false;
            }
            
            if (mainContentPanel != null)
            {
                mainContentPanel.Visible = false;
                mainContentPanel.SendToBack();
            }
            
            LogInfo("返回主页面");
        }

        #endregion

        #region 扫描计数和批量打印功能

        /// <summary>
        /// 更新扫描计数标签显示
        /// </summary>
        private void UpdateScanCountLabel()
        {
            if (ScanCountLabel != null)
            {
                int batchSize = Properties.Settings.Default.BatchPrintCount;
                ScanCountLabel.Text = $"扫描计数: {scanCount}/{batchSize}";

                // 根据计数改变颜色
                if (scanCount >= batchSize)
                {
                    ScanCountLabel.ForeColor = Color.Green;
                }
                else if (scanCount >= batchSize / 2)
                {
                    ScanCountLabel.ForeColor = Color.Orange;
                }
                else
                {
                    ScanCountLabel.ForeColor = Color.FromArgb(231, 76, 60);
                }
            }
        }

        /// <summary>
        /// 添加到批量打印缓存
        /// </summary>
        private void AddToBatchPrint(string qrCode, string productName, double plcData)
        {
            try
            {
                // 添加到缓存列表
                batchScanData.Add(new ScanDataItem
                {
                    QRCode = qrCode,
                    ProductName = productName,
                    PLCData = plcData,
                    ScanTime = DateTime.Now
                });

                // 计数加1
                scanCount++;
                UpdateScanCountLabel();

                int batchSize = Properties.Settings.Default.BatchPrintCount;
                LogInfo($"已添加到批量打印缓存 ({scanCount}/{batchSize})");

                // 检查是否达到批量打印数量
                if (scanCount >= batchSize)
                {
                    // 执行批量打印
                    ExecuteBatchPrint();
                }
            }
            catch (Exception ex)
            {
                LogError($"添加到批量打印缓存失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 执行批量打印（一次性打印10个二维码在一张纸上）
        /// </summary>
        private void ExecuteBatchPrint()
        {
            try
            {
                LogInfo($"开始批量打印 {Properties.Settings.Default.BatchPrintCount} 个产品二维码...");

                // 创建打印服务实例
                PrintMachineServices.PrintService printService = new PrintMachineServices.PrintService();

                // 从配置加载打印设置
                string printerName = Properties.Settings.Default.PrinterName ?? "";
                if (!string.IsNullOrEmpty(printerName))
                {
                    printService.SetPrinter(printerName);
                }

                // 设置页边距
                printService.SetMargins(
                    Properties.Settings.Default.MarginLeft,
                    Properties.Settings.Default.MarginRight,
                    Properties.Settings.Default.MarginTop,
                    Properties.Settings.Default.MarginBottom
                );

                // 设置纸张大小
                printService.SetPaperSize(
                    Properties.Settings.Default.PaperWidth,
                    Properties.Settings.Default.PaperHeight
                );

                // 设置字体大小
                printService.SetFontSizes(
                    Properties.Settings.Default.TitleFontSize,
                    Properties.Settings.Default.ContentFontSize,
                    Properties.Settings.Default.SmallFontSize
                );

                // 设置批量打印参数
                printService.SetBatchPrintCount(Properties.Settings.Default.BatchPrintCount);
                printService.SetLayoutMode(Properties.Settings.Default.BatchPrintSingleRow);
                printService.SetBatchRowGap(Properties.Settings.Default.BatchRowGap);

                // 转换数据格式
                List<PrintMachineServices.PrintService.BatchPrintItem> printItems = 
                    new List<PrintMachineServices.PrintService.BatchPrintItem>();
                
                foreach (var item in batchScanData)
                {
                    printItems.Add(new PrintMachineServices.PrintService.BatchPrintItem
                    {
                        QRCode = item.QRCode,
                        ProductName = item.ProductName,
                        PLCData = item.PLCData,
                        ScanTime = item.ScanTime
                    });
                }

                // 设置批量打印数据
                printService.SetBatchPrintData(printItems);

                // 执行批量打印（一次性打印10个二维码在一张纸上）
                if (printService.PrintBatchQRCodes())
                {
                    LogSuccess($"✓ 批量打印完成 - 已打印 {Properties.Settings.Default.BatchPrintCount} 个产品二维码（打印在一张纸上）");
                    
                    // 在日志中列出所有打印的二维码
                    for (int i = 0; i < batchScanData.Count; i++)
                    {
                        LogInfo($"  [{i + 1}] {batchScanData[i].QRCode}");
                    }
                }
                else
                {
                    LogError($"✗ 批量打印失败");
                }

                // 重置计数和缓存
                ResetBatchPrint();
            }
            catch (Exception ex)
            {
                LogError($"批量打印失败: {ex.Message}");
                MessageBox.Show($"批量打印失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 重置批量打印计数和缓存
        /// </summary>
        private void ResetBatchPrint()
        {
            scanCount = 0;
            batchScanData.Clear();
            UpdateScanCountLabel();
            LogInfo("批量打印计数已重置");
        }

        /// <summary>
        /// “是否执行打印”勾选状态变化：取消勾选时清空计数和打印缓存，不参与打印逻辑
        /// </summary>
        private void PrintMachineControl_CheckedChanged(object sender, EventArgs e)
        {
            if (PrintMachineControl != null && !PrintMachineControl.Checked)
            {
                ResetBatchPrint();
                LogInfo("已关闭打印：不计数、不打印");
            }
        }

        #endregion
   
    }
}
