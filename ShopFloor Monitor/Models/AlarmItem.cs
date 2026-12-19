namespace ShopFloor_Monitor.Models
{
    /// <summary>
    /// 报警项模型，表示一个具体的报警事件，包含报警时间、设备信息及报警详情。
    /// </summary>
    public sealed class AlarmItem
    {
        /// <summary>报警记录的唯一标识，默认为新生成的 GUID。</summary>
        public Guid Id { get; init; } = Guid.NewGuid();
        /// <summary>触发报警的设备标识。</summary>
        public string DeviceId { get; init; } = string.Empty;
        /// <summary>触发报警的参数名称。</summary>
        public string ParameterName { get; init; } = string.Empty;

        /// <summary>报警级别，默认为 Warning（警告）。</summary>
        public AlarmLevel Level { get; init; } = AlarmLevel.Warning;
        /// <summary>触发报警时的参数值。</summary>
        public double Value { get; init; }
        /// <summary>报警详情描述。</summary>
        public string Message { get; init; } = string.Empty;
        /// <summary>报警发生的时间。</summary>
        public DateTime OccurredAt { get; init; } = DateTime.Now;
        /// <summary>报警是否已被确认处理。</summary>
        public bool IsAcknowledged { get; set; }

    }
}
