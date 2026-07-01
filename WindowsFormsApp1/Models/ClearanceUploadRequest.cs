using System;

namespace WindowsFormsApp1.Models
{
    /// <summary>
    /// 游隙数据上传请求
    /// </summary>
    public class ClearanceUploadRequest
    {
        public string ClientId { get; set; } = string.Empty;
        public string ProductSN { get; set; } = string.Empty;
        public string StationCode { get; set; } = string.Empty;
        public DateTime RecordTime { get; set; } = DateTime.Now;
        public string? Remark { get; set; }
        
        /// <summary>
        /// 游隙值
        /// </summary>
        public decimal ClearanceValue { get; set; }
        
        /// <summary>
        /// 最小值
        /// </summary>
        public decimal? ClearanceMin { get; set; }
        
        /// <summary>
        /// 最大值
        /// </summary>
        public decimal? ClearanceMax { get; set; }
        
        /// <summary>
        /// 状态 OK/NG
        /// </summary>
        public string? ClearanceStatus { get; set; }
        
        /// <summary>
        /// 测量点
        /// </summary>
        public string? MeasurementPoint { get; set; }
        
        /// <summary>
        /// 仪器编码
        /// </summary>
        public string? InstrumentCode { get; set; }
        
        /// <summary>
        /// 操作员编码
        /// </summary>
        public string? OperatorCode { get; set; }
        
        /// <summary>
        /// 追踪ID
        /// </summary>
        public string? TraceId { get; set; }
    }

    /// <summary>
    /// MQTT 响应消息
    /// </summary>
    public class MqttResponse
    {
        public bool Success { get; set; }
        public string ProductSN { get; set; } = string.Empty;
        public string? ErrorCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public long? DataId { get; set; }
        public DateTime ResponseTime { get; set; } = DateTime.Now;
        public string? TraceId { get; set; }
    }
}
