using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Threading;
using System.Threading.Tasks;
using Modbus.Data;
using Modbus.Device;
using Modbus.Message;

namespace WindowsFormsApp1.ModebusRTU
{
    /// <summary>
    /// Modbus RTU 从站类
    /// 用于接收主站（如信捷PLC）发送的数据
    /// </summary>
    public class ModbusRtuSlave
    {
        #region 私有字段

        private SerialPort serialPort;
        private ModbusSlave slave;
        private DataStore dataStore;
        private CancellationTokenSource cancellationTokenSource;
        private Task listenTask;
        private bool isRunning = false;

        #endregion

        #region 公共属性

        /// <summary>
        /// 从站地址（1-247）
        /// 默认值为 1，实际使用时会在 Form1.cs 中根据 PLC 配置设置
        /// </summary>
        public byte SlaveId { get; set; } = 1;

        /// <summary>
        /// 串口名称（如 COM3）
        /// </summary>
        public string PortName { get; set; } = "COM3";

        /// <summary>
        /// 波特率
        /// </summary>
        public int BaudRate { get; set; } = 9600;

        /// <summary>
        /// 数据位
        /// </summary>
        public int DataBits { get; set; } = 8;

        /// <summary>
        /// 校验位
        /// </summary>
        public Parity Parity { get; set; } = Parity.None;

        /// <summary>
        /// 停止位
        /// </summary>
        public StopBits StopBits { get; set; } = StopBits.One;

        /// <summary>
        /// 从站是否正在运行
        /// </summary>
        public bool IsRunning => isRunning;

        #endregion

        #region 事件定义

        /// <summary>
        /// 从站启动事件
        /// </summary>
        public event EventHandler<string> OnSlaveStarted;

        /// <summary>
        /// 从站停止事件
        /// </summary>
        public event EventHandler<string> OnSlaveStopped;

        /// <summary>
        /// 接收到数据事件
        /// </summary>
        public event EventHandler<ModbusDataReceivedEventArgs> OnDataReceived;

        /// <summary>
        /// 发生错误事件
        /// </summary>
        public event EventHandler<string> OnError;

        #endregion

        #region 构造函数

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public ModbusRtuSlave()
        {
            InitializeDataStore();
        }

        /// <summary>
        /// 带参数的构造函数
        /// </summary>
        /// <param name="portName">串口名称</param>
        /// <param name="baudRate">波特率</param>
        /// <param name="slaveId">从站地址</param>
        public ModbusRtuSlave(string portName, int baudRate = 9600, byte slaveId = 1)
        {
            PortName = portName;
            BaudRate = baudRate;
            SlaveId = slaveId;
            InitializeDataStore();
        }

        #endregion

        #region 初始化方法

        /// <summary>
        /// 初始化数据存储区
        /// </summary>
        private void InitializeDataStore()
        {
            dataStore = DataStoreFactory.CreateDefaultDataStore();

            // 初始化保持寄存器（可选，根据需要设置初始值）
            for (ushort i = 0; i < 1000; i++)
            {
                dataStore.HoldingRegisters[i + 1] = 0;
            }
        }

        #endregion

        #region 启动和停止方法

        /// <summary>
        /// 启动 Modbus RTU 从站
        /// </summary>
        /// <returns>是否启动成功</returns>
        public bool Start()
        {
            if (isRunning)
            {
                OnError?.Invoke(this, "从站已经在运行中");
                return false;
            }

            try
            {
                // 1. 配置串口
                serialPort = new SerialPort(PortName)
                {
                    BaudRate = BaudRate,
                    DataBits = DataBits,
                    Parity = Parity,
                    StopBits = StopBits,
                    ReadTimeout = 1000,
                    WriteTimeout = 1000
                };

                // 2. 打开串口
                serialPort.Open();

                // 3. 创建 Modbus RTU 从站
                slave = ModbusSerialSlave.CreateRtu(SlaveId, serialPort);
                slave.DataStore = dataStore;

                // 4. 订阅请求接收事件
                slave.ModbusSlaveRequestReceived += Slave_ModbusSlaveRequestReceived;

                // 5. 创建取消令牌
                cancellationTokenSource = new CancellationTokenSource();

                // 6. 在后台线程启动监听
                listenTask = Task.Run(() => ListenAsync(cancellationTokenSource.Token));

                isRunning = true;
                OnSlaveStarted?.Invoke(this, $"Modbus RTU 从站已启动 - 地址: {SlaveId}, 端口: {PortName}, 波特率: {BaudRate}");
                return true;
            }
            catch (Exception ex)
            {
                OnError?.Invoke(this, $"启动从站失败: {ex.Message}");
                Cleanup();
                return false;
            }
        }

        /// <summary>
        /// 停止 Modbus RTU 从站
        /// </summary>
        public void Stop()
        {
            if (!isRunning)
            {
                return;
            }

            try
            {
                // 1. 取消监听任务
                cancellationTokenSource?.Cancel();

                // 2. 等待任务完成（最多等待2秒）
                if (listenTask != null && !listenTask.Wait(2000))
                {
                    OnError?.Invoke(this, "停止监听任务超时");
                }

                // 3. 清理资源
                Cleanup();

                isRunning = false;
                OnSlaveStopped?.Invoke(this, "Modbus RTU 从站已停止");
            }
            catch (Exception ex)
            {
                OnError?.Invoke(this, $"停止从站失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 异步监听主站请求
        /// </summary>
        private async Task ListenAsync(CancellationToken cancellationToken)
        {
            try
            {
                while (!cancellationToken.IsCancellationRequested)
                {
                    try
                    {
                        // 监听主站请求（阻塞调用）
                        await Task.Run(() => slave.Listen(), cancellationToken);
                    }
                    catch (OperationCanceledException)
                    {
                        // 正常取消，退出循环
                        break;
                    }
                    catch (Exception ex)
                    {
                        if (!cancellationToken.IsCancellationRequested)
                        {
                            OnError?.Invoke(this, $"监听过程中发生错误: {ex.Message}");
                            await Task.Delay(1000, cancellationToken); // 等待1秒后重试
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                OnError?.Invoke(this, $"监听任务异常: {ex.Message}");
            }
        }

        /// <summary>
        /// 清理资源
        /// </summary>
        private void Cleanup()
        {
            try
            {
                if (slave != null)
                {
                    slave.ModbusSlaveRequestReceived -= Slave_ModbusSlaveRequestReceived;
                    slave.Dispose();
                    slave = null;
                }

                if (serialPort != null && serialPort.IsOpen)
                {
                    serialPort.Close();
                }

                serialPort?.Dispose();
                serialPort = null;

                cancellationTokenSource?.Dispose();
                cancellationTokenSource = null;
            }
            catch (Exception ex)
            {
                OnError?.Invoke(this, $"清理资源失败: {ex.Message}");
            }
        }

        #endregion

        #region 从站内部数据存储区访问方法（仅用于准备数据供主站读取）

        /// <summary>
        /// 【内部方法】设置从站数据存储区中保持寄存器的值
        /// 注意：这不是向主站写入数据，而是设置从站自己内存中的数据
        /// 用途：程序内部准备数据，供主站读取
        /// 场景：主站执行读取指令时，会获取这里设置的值
        /// </summary>
        /// <param name="address">寄存器地址</param>
        /// <param name="value">要设置的值</param>
        public void SetHoldingRegister(ushort address, ushort value)
        {
            try
            {
                dataStore.HoldingRegisters[address + 1] = value;
            }
            catch (Exception ex)
            {
                OnError?.Invoke(this, $"设置寄存器 {address} 失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 【内部方法】设置从站数据存储区中多个保持寄存器的值
        /// 注意：这不是向主站写入数据，而是设置从站自己内存中的数据
        /// 用途：程序内部批量准备数据，供主站读取
        /// </summary>
        /// <param name="startAddress">起始地址</param>
        /// <param name="values">要设置的值数组</param>
        public void SetHoldingRegisters(ushort startAddress, ushort[] values)
        {
            try
            {
                for (int i = 0; i < values.Length; i++)
                {
                    dataStore.HoldingRegisters[startAddress + i + 1] = values[i];
                }
            }
            catch (Exception ex)
            {
                OnError?.Invoke(this, $"设置寄存器 {startAddress}-{startAddress + values.Length - 1} 失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 【内部方法】设置从站数据存储区中线圈的状态
        /// 注意：这不是向主站写入数据，而是设置从站自己内存中的数据
        /// 用途：程序内部准备数据，供主站读取
        /// </summary>
        /// <param name="address">线圈地址</param>
        /// <param name="value">线圈状态</param>
        public void SetCoil(ushort address, bool value)
        {
            try
            {
                dataStore.CoilDiscretes[address + 1] = value;
            }
            catch (Exception ex)
            {
                OnError?.Invoke(this, $"设置线圈 {address} 失败: {ex.Message}");
            }
        }

        #endregion

        #region 事件处理

        /// <summary>
        /// 从站接收到请求时的处理
        /// </summary>
        private void Slave_ModbusSlaveRequestReceived(object sender, ModbusSlaveRequestEventArgs e)
        {
            try
            {
                byte functionCode = e.Message.FunctionCode;
                ushort startAddress = 0;

                // 根据功能码解析请求
                string functionName = GetFunctionCodeName(functionCode);

                // 从 PDU 解析（标准 Modbus 写多寄存器：功能码+起始地址2字节+数量2字节+字节数1字节+数据）
                byte[] pdu = e.Message?.ProtocolDataUnit;
                if (pdu != null && pdu.Length >= 5)
                {
                    // 起始地址在 PDU[1]、PDU[2]（大端）
                    startAddress = (ushort)((pdu[1] << 8) | pdu[2]);
                }

                // 功能码 0x10 (16): 写多个保持寄存器 — 从 PDU 直接解析写入的数据
                if (functionCode == 16 && pdu != null && pdu.Length >= 6)
                {
                    // 标准 PDU: [0]=0x10, [1][2]=起始地址, [3][4]=数量, [5]=字节数, [6..]=数据(大端，每寄存器2字节)
                    ushort quantity = (ushort)((pdu[3] << 8) | pdu[4]);
                    int byteCount = pdu[5];
                    int dataStart = 6;
                    int dataLen = Math.Min(quantity * 2, byteCount);
                    List<ushort> receivedData = new List<ushort>();
                    for (int i = 0; i + 1 <= dataLen && (dataStart + i + 1) <= pdu.Length; i += 2)
                    {
                        // 大端: (pdu[6]=0, pdu[7]=71) → 值 71
                        ushort value = (ushort)((pdu[dataStart + i] << 8) | pdu[dataStart + i + 1]);
                        receivedData.Add(value);
                    }

                    OnDataReceived?.Invoke(this, new ModbusDataReceivedEventArgs
                    {
                        FunctionCode = functionCode,
                        FunctionName = functionName,
                        StartAddress = startAddress,
                        Data = receivedData.ToArray(),
                        Timestamp = DateTime.Now
                    });
                }
                // 功能码 0x03 (3): 读保持寄存器
                else if (functionCode == 3)
                {
                    OnDataReceived?.Invoke(this, new ModbusDataReceivedEventArgs
                    {
                        FunctionCode = functionCode,
                        FunctionName = functionName,
                        StartAddress = startAddress,
                        Data = new ushort[0],
                        Timestamp = DateTime.Now
                    });
                }
                // 其他功能码
                else
                {
                    OnDataReceived?.Invoke(this, new ModbusDataReceivedEventArgs
                    {
                        FunctionCode = functionCode,
                        FunctionName = functionName,
                        StartAddress = startAddress,
                        Data = new ushort[0],
                        Timestamp = DateTime.Now
                    });
                }
            }
            catch (Exception ex)
            {
                OnError?.Invoke(this, $"处理请求时发生错误: {ex.Message}");
            }
        }

        /// <summary>
        /// 获取功能码名称
        /// </summary>
        private string GetFunctionCodeName(byte functionCode)
        {
            switch (functionCode)
            {
                case 1: return "读线圈";
                case 2: return "读离散输入";
                case 3: return "读保持寄存器";
                case 4: return "读输入寄存器";
                case 5: return "写单个线圈";
                case 6: return "写单个寄存器";
                case 15: return "写多个线圈";
                case 16: return "写多个寄存器";
                default: return $"未知功能码({functionCode})";
            }
        }

        #endregion
    }
}
