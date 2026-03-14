using System;

namespace WindowsFormsApp1.ModebusRTU
{
    /// <summary>
    /// Modbus 数据接收事件参数
    /// 当主站向从站写入数据或读取数据时触发
    /// </summary>
    public class ModbusDataReceivedEventArgs : EventArgs
    {
        /// <summary>
        /// 功能码（Modbus Function Code）
        /// 常用功能码：
        /// - 0x03 (3): 读保持寄存器
        /// - 0x10 (16): 写多个保持寄存器
        /// </summary>
        public byte FunctionCode { get; set; }

        /// <summary>
        /// 功能码名称（中文描述）
        /// </summary>
        public string FunctionName { get; set; }

        /// <summary>
        /// 起始地址
        /// 主站操作的寄存器起始地址
        /// </summary>
        public ushort StartAddress { get; set; }

        /// <summary>
        /// 接收到的数据
        /// 当功能码为写入时，包含主站写入的数据
        /// 当功能码为读取时，数组为空
        /// </summary>
        public ushort[] Data { get; set; }

        /// <summary>
        /// 接收时间戳
        /// </summary>
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// 格式化输出事件信息
        /// </summary>
        /// <returns>格式化的字符串</returns>
        public override string ToString()
        {
            string dataStr = Data != null && Data.Length > 0 
                ? string.Join(", ", Data) 
                : "无数据";
            
            return $"[{Timestamp:HH:mm:ss}] {FunctionName}(0x{FunctionCode:X2}) - 地址: {StartAddress}, 数据: [{dataStr}]";
        }

        /// <summary>
        /// 获取详细的数据信息（多行格式）
        /// </summary>
        /// <returns>详细的数据信息</returns>
        public string GetDetailedInfo()
        {
            var info = new System.Text.StringBuilder();
            info.AppendLine($"时间: {Timestamp:yyyy-MM-dd HH:mm:ss}");
            info.AppendLine($"功能码: 0x{FunctionCode:X2} ({FunctionName})");
            info.AppendLine($"起始地址: {StartAddress}");
            
            if (Data != null && Data.Length > 0)
            {
                info.AppendLine($"数据数量: {Data.Length}");
                info.AppendLine("数据内容:");
                for (int i = 0; i < Data.Length; i++)
                {
                    info.AppendLine($"  寄存器 {StartAddress + i} = {Data[i]} (0x{Data[i]:X4})");
                }
            }
            else
            {
                info.AppendLine("数据: 无");
            }
            
            return info.ToString();
        }
    }
}

