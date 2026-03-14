using System;

namespace WindowsFormsApp1.ModebusRTU
{
    /// <summary>
    /// Modbus 读取事件参数
    /// 当主站从从站读取数据成功时触发
    /// </summary>
    public class ModbusReadEventArgs : EventArgs
    {
        /// <summary>
        /// 从站地址
        /// </summary>
        public byte SlaveId { get; set; }

        /// <summary>
        /// 起始地址
        /// </summary>
        public ushort StartAddress { get; set; }

        /// <summary>
        /// 读取到的数据
        /// </summary>
        public ushort[] Data { get; set; }

        /// <summary>
        /// 读取时间戳
        /// </summary>
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// 格式化输出
        /// </summary>
        public override string ToString()
        {
            string dataStr = Data != null && Data.Length > 0 
                ? string.Join(", ", Data) 
                : "无数据";
            
            return $"[{Timestamp:HH:mm:ss}] 从站{SlaveId} - 读取地址: {StartAddress}, 数据: [{dataStr}]";
        }

        /// <summary>
        /// 获取详细信息
        /// </summary>
        public string GetDetailedInfo()
        {
            var info = new System.Text.StringBuilder();
            info.AppendLine($"时间: {Timestamp:yyyy-MM-dd HH:mm:ss}");
            info.AppendLine($"从站地址: {SlaveId}");
            info.AppendLine($"起始地址: {StartAddress}");
            
            if (Data != null && Data.Length > 0)
            {
                info.AppendLine($"数据数量: {Data.Length}");
                info.AppendLine("读取数据:");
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

    /// <summary>
    /// Modbus 写入事件参数
    /// 当主站向从站写入数据成功时触发
    /// </summary>
    public class ModbusWriteEventArgs : EventArgs
    {
        /// <summary>
        /// 从站地址
        /// </summary>
        public byte SlaveId { get; set; }

        /// <summary>
        /// 起始地址
        /// </summary>
        public ushort StartAddress { get; set; }

        /// <summary>
        /// 写入的数据
        /// </summary>
        public ushort[] Data { get; set; }

        /// <summary>
        /// 写入时间戳
        /// </summary>
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// 格式化输出
        /// </summary>
        public override string ToString()
        {
            string dataStr = Data != null && Data.Length > 0 
                ? string.Join(", ", Data) 
                : "无数据";
            
            return $"[{Timestamp:HH:mm:ss}] 从站{SlaveId} - 写入地址: {StartAddress}, 数据: [{dataStr}]";
        }

        /// <summary>
        /// 获取详细信息
        /// </summary>
        public string GetDetailedInfo()
        {
            var info = new System.Text.StringBuilder();
            info.AppendLine($"时间: {Timestamp:yyyy-MM-dd HH:mm:ss}");
            info.AppendLine($"从站地址: {SlaveId}");
            info.AppendLine($"起始地址: {StartAddress}");
            
            if (Data != null && Data.Length > 0)
            {
                info.AppendLine($"数据数量: {Data.Length}");
                info.AppendLine("写入数据:");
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

