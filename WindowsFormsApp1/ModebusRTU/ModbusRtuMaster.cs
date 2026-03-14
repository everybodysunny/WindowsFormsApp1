using System;
using System.IO.Ports;
using Modbus.Device;

namespace WindowsFormsApp1.ModebusRTU
{
    /// <summary>
    /// Modbus RTU 主站类
    /// 用于主动向从站发送读写请求
    /// </summary>
    public class ModbusRtuMaster
    {
        #region 私有字段

        private SerialPort serialPort;
        private IModbusMaster master;
        private bool isConnected = false;

        #endregion

        #region 公共属性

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
        /// 读取超时时间（毫秒）
        /// </summary>
        public int ReadTimeout { get; set; } = 1000;

        /// <summary>
        /// 写入超时时间（毫秒）
        /// </summary>
        public int WriteTimeout { get; set; } = 1000;

        /// <summary>
        /// 主站是否已连接
        /// </summary>
        public bool IsConnected => isConnected && serialPort != null && serialPort.IsOpen;

        #endregion

        #region 事件定义

        /// <summary>
        /// 主站连接成功事件
        /// </summary>
        public event EventHandler<string> OnMasterConnected;

        /// <summary>
        /// 主站断开连接事件
        /// </summary>
        public event EventHandler<string> OnMasterDisconnected;

        /// <summary>
        /// 读取数据成功事件
        /// </summary>
        public event EventHandler<ModbusReadEventArgs> OnReadSuccess;

        /// <summary>
        /// 写入数据成功事件
        /// </summary>
        public event EventHandler<ModbusWriteEventArgs> OnWriteSuccess;

        /// <summary>
        /// 发生错误事件
        /// </summary>
        public event EventHandler<string> OnError;

        #endregion

        #region 构造函数

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public ModbusRtuMaster()
        {
        }

        /// <summary>
        /// 带参数的构造函数
        /// </summary>
        /// <param name="portName">串口名称</param>
        /// <param name="baudRate">波特率</param>
        public ModbusRtuMaster(string portName, int baudRate = 9600)
        {
            PortName = portName;
            BaudRate = baudRate;
        }

        #endregion

        #region 连接和断开方法

        /// <summary>
        /// 连接到串口并创建 Modbus RTU 主站
        /// </summary>
        /// <returns>是否连接成功</returns>
        public bool Connect()
        {
            if (isConnected)
            {
                OnError?.Invoke(this, "主站已经连接");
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
                    ReadTimeout = ReadTimeout,
                    WriteTimeout = WriteTimeout
                };

                // 2. 打开串口
                serialPort.Open();

                // 3. 创建 Modbus RTU 主站
                master = ModbusSerialMaster.CreateRtu(serialPort);

                isConnected = true;
                OnMasterConnected?.Invoke(this, $"Modbus RTU 主站已连接 - 端口: {PortName}, 波特率: {BaudRate}");
                return true;
            }
            catch (Exception ex)
            {
                OnError?.Invoke(this, $"连接主站失败: {ex.Message}");
                Cleanup();
                return false;
            }
        }

        /// <summary>
        /// 断开连接
        /// </summary>
        public void Disconnect()
        {
            if (!isConnected)
            {
                return;
            }

            try
            {
                Cleanup();
                isConnected = false;
                OnMasterDisconnected?.Invoke(this, "Modbus RTU 主站已断开连接");
            }
            catch (Exception ex)
            {
                OnError?.Invoke(this, $"断开连接失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 清理资源
        /// </summary>
        private void Cleanup()
        {
            try
            {
                master?.Dispose();
                master = null;

                if (serialPort != null && serialPort.IsOpen)
                {
                    serialPort.Close();
                }

                serialPort?.Dispose();
                serialPort = null;
            }
            catch (Exception ex)
            {
                OnError?.Invoke(this, $"清理资源失败: {ex.Message}");
            }
        }

        #endregion

        #region 读取方法

        /// <summary>
        /// 读取单个保持寄存器（功能码 0x03）
        /// </summary>
        /// <param name="slaveId">从站地址</param>
        /// <param name="address">寄存器地址</param>
        /// <returns>寄存器的值，失败返回 0</returns>
        public ushort ReadHoldingRegister(byte slaveId, ushort address)
        {
            if (!IsConnected)
            {
                OnError?.Invoke(this, "主站未连接");
                return 0;
            }

            try
            {
                ushort[] result = master.ReadHoldingRegisters(slaveId, address, 1);
                
                OnReadSuccess?.Invoke(this, new ModbusReadEventArgs
                {
                    SlaveId = slaveId,
                    StartAddress = address,
                    Data = result,
                    Timestamp = DateTime.Now
                });

                return result[0];
            }
            catch (Exception ex)
            {
                OnError?.Invoke(this, $"读取寄存器 {address} 失败: {ex.Message}");
                return 0;
            }
        }

        /// <summary>
        /// 读取多个保持寄存器（功能码 0x03）
        /// </summary>
        /// <param name="slaveId">从站地址</param>
        /// <param name="startAddress">起始地址</param>
        /// <param name="count">读取数量</param>
        /// <returns>寄存器值数组，失败返回空数组</returns>
        public ushort[] ReadHoldingRegisters(byte slaveId, ushort startAddress, ushort count)
        {
            if (!IsConnected)
            {
                OnError?.Invoke(this, "主站未连接");
                return new ushort[0];
            }

            try
            {
                ushort[] result = master.ReadHoldingRegisters(slaveId, startAddress, count);
                
                OnReadSuccess?.Invoke(this, new ModbusReadEventArgs
                {
                    SlaveId = slaveId,
                    StartAddress = startAddress,
                    Data = result,
                    Timestamp = DateTime.Now
                });

                return result;
            }
            catch (Exception ex)
            {
                OnError?.Invoke(this, $"读取寄存器 {startAddress}-{startAddress + count - 1} 失败: {ex.Message}");
                return new ushort[0];
            }
        }

        /// <summary>
        /// 读取输入寄存器（功能码 0x04）
        /// </summary>
        /// <param name="slaveId">从站地址</param>
        /// <param name="startAddress">起始地址</param>
        /// <param name="count">读取数量</param>
        /// <returns>寄存器值数组</returns>
        public ushort[] ReadInputRegisters(byte slaveId, ushort startAddress, ushort count)
        {
            if (!IsConnected)
            {
                OnError?.Invoke(this, "主站未连接");
                return new ushort[0];
            }

            try
            {
                ushort[] result = master.ReadInputRegisters(slaveId, startAddress, count);
                
                OnReadSuccess?.Invoke(this, new ModbusReadEventArgs
                {
                    SlaveId = slaveId,
                    StartAddress = startAddress,
                    Data = result,
                    Timestamp = DateTime.Now
                });

                return result;
            }
            catch (Exception ex)
            {
                OnError?.Invoke(this, $"读取输入寄存器 {startAddress}-{startAddress + count - 1} 失败: {ex.Message}");
                return new ushort[0];
            }
        }

        /// <summary>
        /// 读取线圈状态（功能码 0x01）
        /// </summary>
        /// <param name="slaveId">从站地址</param>
        /// <param name="startAddress">起始地址</param>
        /// <param name="count">读取数量</param>
        /// <returns>线圈状态数组</returns>
        public bool[] ReadCoils(byte slaveId, ushort startAddress, ushort count)
        {
            if (!IsConnected)
            {
                OnError?.Invoke(this, "主站未连接");
                return new bool[0];
            }

            try
            {
                bool[] result = master.ReadCoils(slaveId, startAddress, count);
                return result;
            }
            catch (Exception ex)
            {
                OnError?.Invoke(this, $"读取线圈 {startAddress}-{startAddress + count - 1} 失败: {ex.Message}");
                return new bool[0];
            }
        }

        /// <summary>
        /// 读取离散输入（功能码 0x02）
        /// </summary>
        /// <param name="slaveId">从站地址</param>
        /// <param name="startAddress">起始地址</param>
        /// <param name="count">读取数量</param>
        /// <returns>离散输入状态数组</returns>
        public bool[] ReadInputs(byte slaveId, ushort startAddress, ushort count)
        {
            if (!IsConnected)
            {
                OnError?.Invoke(this, "主站未连接");
                return new bool[0];
            }

            try
            {
                bool[] result = master.ReadInputs(slaveId, startAddress, count);
                return result;
            }
            catch (Exception ex)
            {
                OnError?.Invoke(this, $"读取离散输入 {startAddress}-{startAddress + count - 1} 失败: {ex.Message}");
                return new bool[0];
            }
        }

        #endregion

        #region 写入方法

        /// <summary>
        /// 写入单个保持寄存器（功能码 0x06）
        /// </summary>
        /// <param name="slaveId">从站地址</param>
        /// <param name="address">寄存器地址</param>
        /// <param name="value">要写入的值</param>
        /// <returns>是否写入成功</returns>
        public bool WriteSingleRegister(byte slaveId, ushort address, ushort value)
        {
            if (!IsConnected)
            {
                OnError?.Invoke(this, "主站未连接");
                return false;
            }

            try
            {
                master.WriteSingleRegister(slaveId, address, value);
                
                OnWriteSuccess?.Invoke(this, new ModbusWriteEventArgs
                {
                    SlaveId = slaveId,
                    StartAddress = address,
                    Data = new ushort[] { value },
                    Timestamp = DateTime.Now
                });

                return true;
            }
            catch (Exception ex)
            {
                OnError?.Invoke(this, $"写入寄存器 {address} 失败: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 写入多个保持寄存器（功能码 0x10）
        /// 对应信捷PLC的 MRGW 指令
        /// </summary>
        /// <param name="slaveId">从站地址</param>
        /// <param name="startAddress">起始地址</param>
        /// <param name="values">要写入的值数组</param>
        /// <returns>是否写入成功</returns>
        public bool WriteMultipleRegisters(byte slaveId, ushort startAddress, ushort[] values)
        {
            if (!IsConnected)
            {
                OnError?.Invoke(this, "主站未连接");
                return false;
            }

            if (values == null || values.Length == 0)
            {
                OnError?.Invoke(this, "写入数据不能为空");
                return false;
            }

            try
            {
                master.WriteMultipleRegisters(slaveId, startAddress, values);
                
                OnWriteSuccess?.Invoke(this, new ModbusWriteEventArgs
                {
                    SlaveId = slaveId,
                    StartAddress = startAddress,
                    Data = values,
                    Timestamp = DateTime.Now
                });

                return true;
            }
            catch (Exception ex)
            {
                OnError?.Invoke(this, $"写入寄存器 {startAddress}-{startAddress + values.Length - 1} 失败: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 写入单个线圈（功能码 0x05）
        /// </summary>
        /// <param name="slaveId">从站地址</param>
        /// <param name="address">线圈地址</param>
        /// <param name="value">线圈状态</param>
        /// <returns>是否写入成功</returns>
        public bool WriteSingleCoil(byte slaveId, ushort address, bool value)
        {
            if (!IsConnected)
            {
                OnError?.Invoke(this, "主站未连接");
                return false;
            }

            try
            {
                master.WriteSingleCoil(slaveId, address, value);
                return true;
            }
            catch (Exception ex)
            {
                OnError?.Invoke(this, $"写入线圈 {address} 失败: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 写入多个线圈（功能码 0x0F）
        /// </summary>
        /// <param name="slaveId">从站地址</param>
        /// <param name="startAddress">起始地址</param>
        /// <param name="values">线圈状态数组</param>
        /// <returns>是否写入成功</returns>
        public bool WriteMultipleCoils(byte slaveId, ushort startAddress, bool[] values)
        {
            if (!IsConnected)
            {
                OnError?.Invoke(this, "主站未连接");
                return false;
            }

            if (values == null || values.Length == 0)
            {
                OnError?.Invoke(this, "写入数据不能为空");
                return false;
            }

            try
            {
                master.WriteMultipleCoils(slaveId, startAddress, values);
                return true;
            }
            catch (Exception ex)
            {
                OnError?.Invoke(this, $"写入线圈 {startAddress}-{startAddress + values.Length - 1} 失败: {ex.Message}");
                return false;
            }
        }

        #endregion
    }
}

